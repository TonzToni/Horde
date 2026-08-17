using UnityEngine;
using Unity.Entities;
using Unity.Mathematics;

public struct ZombieTag : IComponentData { }

public struct ZombieMovementData : IComponentData
{
    public float movementSpeed;
    public float3 moveDirection;
    public float3 startPosition;
}