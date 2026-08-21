using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using UnityEngine;

public class GroundCheckAuthoring : MonoBehaviour
{
    public float playerRadius = 0.5f;
    
    public float distanceToFeet = 1.0f; 
    public float castDistance = 0.1f; 

    class Baker : Baker<GroundCheckAuthoring>
    {
        public override void Bake(GroundCheckAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);

            var cylinderGeom = new Unity.Physics.CylinderGeometry
            {
                Center = float3.zero,
                Radius = authoring.playerRadius,
                Height = 0.05f, 
                Orientation = quaternion.RotateX(math.radians(90f)),
                BevelRadius = 0f, 
                SideCount = Unity.Physics.CylinderGeometry.MaxSideCount
            };

            var castCollider = Unity.Physics.CylinderCollider.Create(cylinderGeom);

            AddComponent(entity, new GroundCheckData 
            { 
                castShape = castCollider,
                distanceToFeet = authoring.distanceToFeet,
                castDistance = authoring.castDistance
            });
        }
    }

    #if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        // 1. Setup the Gizmo color to Cyan so it stands out from the green physics collider
        var oldColor = UnityEditor.Handles.color;
        UnityEditor.Handles.color = Color.cyan;

        // 2. Calculate exactly where the System will start and end the cast
        // We use transform.position to ensure it follows the GameObject in the editor
        Vector3 startPos = transform.position - new Vector3(0, distanceToFeet, 0);
        Vector3 endPos = startPos - new Vector3(0, castDistance, 0);

        // 3. Draw the "Start" position of the flat cylinder (where the sweep begins)
        UnityEditor.Handles.DrawWireDisc(startPos, Vector3.up, playerRadius);

        // 4. Draw the "End" position of the flat cylinder (where the sweep stops)
        UnityEditor.Handles.DrawWireDisc(endPos, Vector3.up, playerRadius);

        // 5. Connect the top and bottom with lines to show the sweep volume
        UnityEditor.Handles.DrawLine(startPos + Vector3.forward * playerRadius, endPos + Vector3.forward * playerRadius);
        UnityEditor.Handles.DrawLine(startPos - Vector3.forward * playerRadius, endPos - Vector3.forward * playerRadius);
        UnityEditor.Handles.DrawLine(startPos + Vector3.right * playerRadius, endPos + Vector3.right * playerRadius);
        UnityEditor.Handles.DrawLine(startPos - Vector3.right * playerRadius, endPos - Vector3.right * playerRadius);

        // 6. Restore the original color
        UnityEditor.Handles.color = oldColor;
    }
    #endif
}

public struct GroundCheckData : IComponentData
{
    public BlobAssetReference<Unity.Physics.Collider> castShape;
    public float distanceToFeet;
    public float castDistance;

    public bool isGrounded;
}