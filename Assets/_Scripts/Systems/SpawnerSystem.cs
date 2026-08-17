using Unity.Entities;
using Unity.Transforms;
using Unity.Mathematics;
using UnityEngine;

public partial struct SpawnerSystem : ISystem
{
    private Unity.Mathematics.Random randomSeed;
    private EntityQuery zombieQuery;

    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<SpawnerData>();
        randomSeed = new Unity.Mathematics.Random(3485);

        zombieQuery = SystemAPI.QueryBuilder().WithAll<ZombieTag>().Build();
    }

    public void OnUpdate(ref SystemState state)
    {
        int totalZombies = zombieQuery.CalculateEntityCount();
        Debug.Log($"Current Horde Size: {totalZombies}");

        float deltaTime = SystemAPI.Time.DeltaTime;
        var ecb = new EntityCommandBuffer(Unity.Collections.Allocator.Temp);

        foreach (var (spawner, transform) in SystemAPI.Query<RefRW<SpawnerData>, RefRO<LocalTransform>>())
        {
            spawner.ValueRW.SpawnTimer -= deltaTime;

            while (spawner.ValueRW.SpawnTimer <= 0f)
            {
                spawner.ValueRW.SpawnTimer += spawner.ValueRO.SpawnInterval;

                Entity newZombie = ecb.Instantiate(spawner.ValueRO.ZombiePrefab);
                
                float randomAngle = randomSeed.NextFloat(0f, math.PI * 2f);
                float3 randomDir = new float3(math.cos(randomAngle), 0f, math.sin(randomAngle));

                ecb.SetComponent(newZombie, LocalTransform.FromPosition(transform.ValueRO.Position));

                float prefabSpeed = state.EntityManager.GetComponentData<ZombieMovementData>(spawner.ValueRO.ZombiePrefab).movementSpeed;

                ecb.SetComponent(newZombie, new ZombieMovementData
                {
                    movementSpeed = prefabSpeed,
                    moveDirection = randomDir,
                    startPosition = transform.ValueRO.Position
                });
            }
        }

        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }
}