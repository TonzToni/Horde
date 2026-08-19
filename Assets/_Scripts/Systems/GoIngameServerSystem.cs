using Unity.Entities;
using Unity.NetCode;
using Unity.Transforms;
using Unity.Mathematics;
using Unity.VisualScripting;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
public partial struct GoInGameServerSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<EntitiesReferences>();
        state.RequireForUpdate<NetworkId>();
    }

    public void OnUpdate(ref SystemState state)
    {
        var ecb = new EntityCommandBuffer(Unity.Collections.Allocator.Temp);

        EntitiesReferences entitiesReferences = SystemAPI.GetSingleton<EntitiesReferences>();

        UnityEngine.Debug.Log("hey chud");

        foreach (var (id, entity) in SystemAPI.Query<RefRO<NetworkId>>().WithEntityAccess().WithNone<NetworkStreamInGame>())
        {
            ecb.AddComponent<NetworkStreamInGame>(entity);

            Entity playerEntity = ecb.Instantiate(entitiesReferences.playerPrefabEntity);

            ecb.SetComponent(playerEntity, LocalTransform.FromPosition(new float3(
                UnityEngine.Random.Range(-10, +10), 0, UnityEngine.Random.Range(-10, +10))));
            
            ecb.AddComponent(playerEntity, new GhostOwner
            {
                NetworkId = id.ValueRO.Value 
            });

            ecb.AppendToBuffer(entity, new LinkedEntityGroup 
            { 
                Value = playerEntity 
            });
        }

        ecb.Playback(state.EntityManager);
    }
}