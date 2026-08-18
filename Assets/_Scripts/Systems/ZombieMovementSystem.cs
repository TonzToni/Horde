using Unity.Entities;
using Unity.Transforms;
using Unity.Burst;
using Unity.Mathematics;
using Unity.Collections;
using Unity.Physics;

[UpdateInGroup(typeof(SimulationSystemGroup))]
[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[BurstCompile]
public partial struct ZombieMovementSystem : ISystem
{
    private EntityQuery playerQuery;

    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<ZombieMovementData>();
        playerQuery = SystemAPI.QueryBuilder().WithAll<PlayerTag, LocalTransform>().Build();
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

    // Notice we added 'ref PhysicsVelocity velocity' here
    public void Execute(Entity entity, [ChunkIndexInQuery] int chunkIndex, ref LocalTransform transform, ref PhysicsVelocity velocity, ref ZombieMovementData movementData)
    {
        float3 closestPos = float3.zero;
        float closestDistSq = float.MaxValue;
        bool foundPlayer = false;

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
            // Ignore the Y axis so they don't try to fly up or dig into the floor
            offset.y = 0; 

            if (math.lengthsq(offset) > 0.01f)
            {
                movementData.moveDirection = math.normalize(offset);
                
                // 1. INSTEAD of modifying position, we set the physics velocity directly
                velocity.Linear = movementData.moveDirection * movementData.movementSpeed;
                
                // 2. We can still set rotation manually so they look at the player
                transform.Rotation = quaternion.LookRotationSafe(movementData.moveDirection, math.up());
            }
            else
            {
                // If they reach the player exactly, stop moving
                velocity.Linear = float3.zero;
            }
        }

        float distanceTraveled = math.distance(transform.Position, movementData.startPosition);
        if (distanceTraveled >= 1000f)
        {
            Ecb.DestroyEntity(chunkIndex, entity);
        }
    }
}