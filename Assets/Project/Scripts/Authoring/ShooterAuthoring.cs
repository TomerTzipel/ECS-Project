using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

class ShooterAuthoring : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform projectileSpawnPosition;
    class Baker : Baker<ShooterAuthoring>
    {
        public override void Bake(ShooterAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new Shooter
            {
                projectileEntity = GetEntity(authoring.projectilePrefab, TransformUsageFlags.Dynamic),
                spawnPosition = authoring.projectileSpawnPosition.localPosition,
            });
        }
    }
}

public struct Shooter : IComponentData
{
    public Entity projectileEntity;
    public int damage;
    public float projectileDuration;
    public bool onShoot;
    public float3 spawnPosition;
    public float3 targetPosition;
}
