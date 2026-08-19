using Unity.Entities;
using Unity.Transforms;
using Unity.Burst;
using Unity.Mathematics;
using Unity.Collections;
using Unity.Physics;

[BurstCompile]
[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
public partial struct ZombieMovementSystem : ISystem
{
    private EntityQuery playerQuery;

    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<ZombieMovementData>();
        playerQuery = SystemAPI.QueryBuilder().WithAll<Player, LocalTransform>().Build();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        if (playerQuery.IsEmptyIgnoreFilter) return;

        var ecb = new EntityCommandBuffer(Allocator.TempJob);
        var playerTransforms = playerQuery.ToComponentDataArray<LocalTransform>(Allocator.Temp);
        var playerPositions = new NativeArray<float3>(playerTransforms.Length, Allocator.TempJob);
        
        for (int i = 0; i < playerTransforms.Length; i++)
        {
            playerPositions[i] = playerTransforms[i].Position;
        }
        playerTransforms.Dispose();

        var job = new MoveTowardPlayerJob
        {
            Ecb = ecb.AsParallelWriter(),
            PlayerPositions = playerPositions
        };

        state.Dependency = job.ScheduleParallel(state.Dependency);
        playerPositions.Dispose(state.Dependency);

        state.Dependency.Complete();
        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }
}

[BurstCompile]
public partial struct MoveTowardPlayerJob : IJobEntity
{
    public EntityCommandBuffer.ParallelWriter Ecb;
    [ReadOnly] public NativeArray<float3> PlayerPositions;

    [BurstCompile]
    public void Execute(Entity entity, [ChunkIndexInQuery] int chunkIndex, ref LocalTransform transform, ref PhysicsVelocity velocity, ref ZombieMovementData movementData)
    {
        float3 closestPos = float3.zero;
        float closestDistSq = float.MaxValue;
        bool foundPlayer = false;
        bool playerMoveAfterContact = false;

        for (int i = 0; i < PlayerPositions.Length; i++)
        {
            float distSq = math.distancesq(transform.Position, PlayerPositions[i]);
            
            if (distSq < closestDistSq)
            {
                closestDistSq = distSq;
                closestPos = PlayerPositions[i];
                foundPlayer = true;
            }
        }

        if (foundPlayer)
        {
            float3 offset = closestPos - transform.Position;
            offset.y = 0; 

            if (math.lengthsq(offset) > 2f && !playerMoveAfterContact)
            {
                movementData.moveDirection = math.normalize(offset);
                
                velocity.Linear = movementData.moveDirection * movementData.movementSpeed;
                
                transform.Rotation = quaternion.LookRotationSafe(movementData.moveDirection, math.up());
            }
            else
            {
                velocity.Linear = float3.zero;
                playerMoveAfterContact = true;
            }

            if (math.lengthsq(offset) > 3f && playerMoveAfterContact)
                playerMoveAfterContact = false;
        }

        float distanceTraveled = math.distance(transform.Position, movementData.startPosition);
        if (distanceTraveled >= 1000f)
        {
            Ecb.DestroyEntity(chunkIndex, entity);
        }
    }
}