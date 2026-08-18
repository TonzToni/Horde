using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;
using UnityEngine;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
[UpdateInGroup(typeof(PresentationSystemGroup))]
partial struct CameraFollowSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        var camera = Camera.main;
        if (camera == null) return;

        foreach (var transform in SystemAPI.Query<RefRO<LocalTransform>>().WithAll<Player, GhostOwnerIsLocal>())
        {
            float3 eyeOffset = new float3(0f, 0.75f, 0f); 
            camera.transform.position = transform.ValueRO.Position + eyeOffset;
        }
    }
}
