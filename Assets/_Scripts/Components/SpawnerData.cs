using Unity.Entities;

public struct SpawnerData : IComponentData
{
    public Entity ZombiePrefab;
    public float SpawnTimer;
    public float SpawnInterval;
}