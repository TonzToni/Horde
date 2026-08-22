using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using UnityEngine;

public class PlayerAuthoring : MonoBehaviour
{
    class Baker : Baker<PlayerAuthoring>
    {
        public override void Bake(PlayerAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);

            AddComponent<Player>(entity);
            AddComponent(entity, new NetcodePlayerInput());
        }
    }
}

public struct Player : IComponentData { }

public struct NetcodePlayerInput : IInputComponentData
{
    public float2 inputVector;
    public float lookYaw;
    public InputEvent jump;
}