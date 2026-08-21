using UnityEngine;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;

public class CylinderColliderAuthoring : MonoBehaviour
{
    public float radius = 0.5f;
    public float height = 2f;

    public bool renderOutline = true;

    class Baker : Baker<CylinderColliderAuthoring>
    {
        public override void Bake(CylinderColliderAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);

            var cylinderGeomatry = new CylinderGeometry
            {
                Center = float3.zero,
                Radius = authoring.radius,
                Height = authoring.height,
                Orientation = quaternion.RotateX(math.radians(90f)),
                BevelRadius = 0f,
                SideCount = CylinderGeometry.MaxSideCount
            };

            var collider = CylinderCollider.Create(cylinderGeomatry);

            AddComponent(entity, new PhysicsCollider 
            { 
                Value = collider 
            });
        }
    }

    #if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (!renderOutline) return;
        
        var oldColor = UnityEditor.Handles.color;
        var oldMatrix = UnityEditor.Handles.matrix;

        UnityEditor.Handles.matrix = transform.localToWorldMatrix;
        
        UnityEditor.Handles.color = new Color(0.5f, 1f, 0.5f, 1f); 

        Vector3 top = new Vector3(0, height / 2f, 0);
        Vector3 bottom = new Vector3(0, -height / 2f, 0);

        UnityEditor.Handles.DrawWireDisc(top, Vector3.up, radius);
        UnityEditor.Handles.DrawWireDisc(bottom, Vector3.up, radius);

        UnityEditor.Handles.DrawLine(top + Vector3.forward * radius, bottom + Vector3.forward * radius);
        UnityEditor.Handles.DrawLine(top - Vector3.forward * radius, bottom - Vector3.forward * radius);
        UnityEditor.Handles.DrawLine(top + Vector3.right * radius, bottom + Vector3.right * radius);
        UnityEditor.Handles.DrawLine(top - Vector3.right * radius, bottom - Vector3.right * radius);

        // 7. Clean up
        UnityEditor.Handles.color = oldColor;
        UnityEditor.Handles.matrix = oldMatrix;
    }
    #endif
}
