using Unity.Entities;
using Unity.Transforms;
using Unity.Burst;
using Unity.Mathematics;

[BurstCompile]
public partial struct ZombieMovementSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<ZombieMovementData>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        float deltaTime = SystemAPI.Time.DeltaTime;
        
        var ecb = new EntityCommandBuffer(Unity.Collections.Allocator.TempJob);

        state.Dependency = new MoveAndCleanupJob
        {
            DeltaTime = deltaTime,
            Ecb = ecb.AsParallelWriter()
        }.ScheduleParallel(state.Dependency);

        state.Dependency.Complete();
        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }
}

[BurstCompile]
public partial struct MoveAndCleanupJob : IJobEntity
{
    public float DeltaTime;
    public EntityCommandBuffer.ParallelWriter Ecb;

    public void Execute(Entity entity, [ChunkIndexInQuery] int chunkIndex, ref LocalTransform transform, in ZombieMovementData movementData)
    {
        transform.Position += movementData.moveDirection * movementData.movementSpeed * DeltaTime;

        if (math.lengthsq(movementData.moveDirection) > 0.01f)
            transform.Rotation = quaternion.LookRotationSafe(movementData.moveDirection, math.up());

        float distanceTraveled = math.distance(transform.Position, movementData.startPosition);

        if (distanceTraveled >= 1000f)
            Ecb.DestroyEntity(chunkIndex, entity);
    }
}