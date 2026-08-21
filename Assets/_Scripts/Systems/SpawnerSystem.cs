using Unity.Entities;
using Unity.Transforms;
using Unity.Mathematics;
using UnityEngine;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
public partial struct SpawnerSystem : ISystem
{
    private EntityQuery zombieQuery;

    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<SpawnerData>();

        zombieQuery = SystemAPI.QueryBuilder().WithAll<ZombieTag>().Build();
    }

    public void OnUpdate(ref SystemState state)
    {
        int totalZombies = zombieQuery.CalculateEntityCount();
        //Debug.Log($"Current Horde Size: {totalZombies}");

        float deltaTime = SystemAPI.Time.DeltaTime;
        var ecb = new EntityCommandBuffer(Unity.Collections.Allocator.Temp);

        foreach (var (spawner, transform) in SystemAPI.Query<RefRW<SpawnerData>, RefRO<LocalTransform>>())
        {
            spawner.ValueRW.SpawnTimer -= deltaTime;

            while (spawner.ValueRW.SpawnTimer <= 0f && totalZombies < 500)
            {
                spawner.ValueRW.SpawnTimer += spawner.ValueRO.SpawnInterval;

                Entity newZombie = ecb.Instantiate(spawner.ValueRO.ZombiePrefab);

                ecb.SetComponent(newZombie, LocalTransform.FromPosition(transform.ValueRO.Position));

                float prefabSpeed = state.EntityManager.GetComponentData<ZombieMovementData>(spawner.ValueRO.ZombiePrefab).movementSpeed;

                ecb.SetComponent(newZombie, new ZombieMovementData
                {
                    movementSpeed = prefabSpeed,
                    moveDirection = float3.zero, // The movement system will overwrite this anyway
                    startPosition = transform.ValueRO.Position
                });
            }
        }

        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }
}