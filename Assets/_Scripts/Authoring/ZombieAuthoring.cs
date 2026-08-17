using UnityEngine;
using Unity.Entities;
using Unity.Mathematics;

public class ZombieAuthoring : MonoBehaviour
{
    public float speed = 3.5f;

    class Baker : Baker<ZombieAuthoring>
    {
        public override void Bake(ZombieAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.Dynamic);

            AddComponent<ZombieTag>(entity);
            AddComponent(entity, new ZombieMovementData
            {
               movementSpeed = authoring.speed,
               moveDirection = float3.zero,
               startPosition = float3.zero
            });
        }
    }
}
