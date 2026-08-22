using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;

[UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
public partial struct NetcodePlayerMovementSystem : ISystem
{
    //[BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        float moveSpeed = 10f;
        float deltaTime = SystemAPI.Time.DeltaTime;

        PhysicsWorld physicsWorld = SystemAPI.GetSingleton<PhysicsWorldSingleton>().PhysicsWorld;

        foreach (var (netcodePlayerInput, localTransform, velocity, groundCheck) 
        in SystemAPI.Query<RefRO<NetcodePlayerInput>, RefRW<LocalTransform>, RefRW<PhysicsVelocity>, RefRW<GroundCheckData>>().WithAll<Simulate>())
        {
            float2 move = netcodePlayerInput.ValueRO.inputVector;
            float yaw = netcodePlayerInput.ValueRO.lookYaw;

            localTransform.ValueRW.Rotation = quaternion.Euler(0f, math.radians(yaw), 0f);

            float3 forward = math.mul(localTransform.ValueRO.Rotation, new float3(0, 0, 1));
            float3 right = math.mul(localTransform.ValueRO.Rotation, new float3(1, 0, 0));
            float3 moveDirection = (forward * move.y) + (right * move.x);

            ///////////////////////////////////////////////////////////////////////////////////////////////////
            float distanceToFeet = groundCheck.ValueRO.distanceToFeet;
            float castDistance = groundCheck.ValueRO.castDistance;

            float3 feetPosition = localTransform.ValueRO.Position - new float3(0, distanceToFeet, 0);

            bool isGrounded = false;
            unsafe 
            {
                ColliderCastInput castInput = new ColliderCastInput
                {
                    Collider = (Unity.Physics.Collider*)groundCheck.ValueRO.castShape.GetUnsafePtr(),
                    Start = feetPosition, 
                    End = feetPosition - new float3(0, castDistance, 0)
                };

                isGrounded = physicsWorld.CastCollider(castInput, out ColliderCastHit hit);
            }

            float3 curVelocity = velocity.ValueRO.Linear;
            float newYVelocity = curVelocity.y;

            if (netcodePlayerInput.ValueRO.jump.IsSet && isGrounded)
            {
                newYVelocity = 7f;
                Debug.Log("testttt");
            }

            velocity.ValueRW.Linear = new float3(
                moveDirection.x * moveSpeed,
                newYVelocity,
                moveDirection.z * moveSpeed
            );

            Debug.Log(localTransform.ValueRO.Position);
        }
    }
}