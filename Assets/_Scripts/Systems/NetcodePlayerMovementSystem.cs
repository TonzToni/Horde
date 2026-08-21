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

        foreach (var (netcodePlayerInput, localTransform, groundCheck) 
        in SystemAPI.Query<RefRO<NetcodePlayerInput>, RefRW<LocalTransform>, RefRW<GroundCheckData>>().WithAll<Simulate>())
        {
            float2 move = netcodePlayerInput.ValueRO.inputVector;
            float yaw = netcodePlayerInput.ValueRO.lookYaw;
            bool jump = netcodePlayerInput.ValueRO.jump;

            // 1. Rotate the DOTS capsule to match the Camera's Y rotation
            localTransform.ValueRW.Rotation = quaternion.Euler(0f, math.radians(yaw), 0f);

            // 2. Calculate local Forward and Right directions based on the capsule's new rotation
            float3 forward = math.mul(localTransform.ValueRO.Rotation, new float3(0, 0, 1));
            float3 right = math.mul(localTransform.ValueRO.Rotation, new float3(1, 0, 0));

            // 3. Combine them based on the WASD keys
            float3 moveDirection = (forward * move.y) + (right * move.x);

            // 4. Move by directly modifying Position (since there is no Rigidbody)
            localTransform.ValueRW.Position += moveDirection * moveSpeed * deltaTime;

            if (jump && groundCheck.ValueRO.isGrounded)
            {
                localTransform.ValueRW.Position += new float3(0, 5, 0);
                groundCheck.ValueRW.isGrounded = false;
                Debug.Log("jump");
            }
            ////////////////////////////////////////
            if (groundCheck.ValueRO.isGrounded) return;

            float distanceToFeet = groundCheck.ValueRO.distanceToFeet;
            float castDistance = groundCheck.ValueRO.castDistance;

            float3 feetPosition = localTransform.ValueRO.Position - new float3(0, distanceToFeet, 0);

            unsafe 
            {
                ColliderCastInput castInput = new ColliderCastInput
                {
                    Collider = (Unity.Physics.Collider*)groundCheck.ValueRO.castShape.GetUnsafePtr(),
                    Start = feetPosition, 
                    End = feetPosition - new float3(0, castDistance, 0) // Use it here too!
                };

                groundCheck.ValueRW.isGrounded = physicsWorld.CastCollider(castInput, out ColliderCastHit hit);
            }
        }

        foreach (var (groundCheck, transform) in SystemAPI.Query<RefRW<GroundCheckData>, RefRO<LocalTransform>>())
        {
            
        }
    }
}