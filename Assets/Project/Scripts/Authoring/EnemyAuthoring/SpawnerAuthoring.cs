using Unity.Collections;
using Unity.Entities;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

class SpawnerAuthoring : MonoBehaviour
{
    public float spawnDistanceMin;
    public float spawnDistanceMax;
    public GameObject[] enemyGameObjectPrefabs;
    public int spawnAmount;
    public float spawnCooldown;
    class Baker : Baker<SpawnerAuthoring>
    {
        public override void Bake(SpawnerAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new Spawner
            {
                spawnDistanceMin = authoring.spawnDistanceMin,
                spawnDistanceMax = authoring.spawnDistanceMax,
                spawnAmount = authoring.spawnAmount,
                spawnCooldown = authoring.spawnCooldown,
            });

            AddBuffer<SpawnPrefab>(entity);

            foreach (var prefab in authoring.enemyGameObjectPrefabs)
            {
                AppendToBuffer(entity, new SpawnPrefab { prefab = GetEntity(prefab, TransformUsageFlags.Dynamic) });
            }       
            
        }
    }
}

public struct Spawner : IComponentData
{
    public float spawnDistanceMin;
    public float spawnDistanceMax;
    public int spawnAmount;
    public float spawnCooldown;
    public float timer;
}
public struct SpawnPrefab : IBufferElementData
{
    public Entity prefab;
}

