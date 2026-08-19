using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;

[UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
public partial struct NetcodePlayerMovementSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        UnityEngine.Debug.Log("sdfadfasdfsdf");
        float moveSpeed = 10f;
        float deltaTime = SystemAPI.Time.DeltaTime;

        foreach (var (netcodePlayerInput, localTransform) 
        in SystemAPI.Query<RefRO<NetcodePlayerInput>, RefRW<LocalTransform>>().WithAll<Simulate>())
        {
            float2 move = netcodePlayerInput.ValueRO.inputVector;
            float yaw = netcodePlayerInput.ValueRO.lookYaw;

            // 1. Rotate the DOTS capsule to match the Camera's Y rotation
            localTransform.ValueRW.Rotation = quaternion.Euler(0f, math.radians(yaw), 0f);

            // 2. Calculate local Forward and Right directions based on the capsule's new rotation
            float3 forward = math.mul(localTransform.ValueRO.Rotation, new float3(0, 0, 1));
            float3 right = math.mul(localTransform.ValueRO.Rotation, new float3(1, 0, 0));

            // 3. Combine them based on the WASD keys
            float3 moveDirection = (forward * move.y) + (right * move.x);

            // 4. Move by directly modifying Position (since there is no Rigidbody)
            localTransform.ValueRW.Position += moveDirection * moveSpeed * deltaTime;
        }
    }
}