using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public enum Faction
{
    Player,Enemy
}

class ProjectileAuthoring : MonoBehaviour
{
    public int Speed;
    public Faction Faction;
    class Baker : Baker<ProjectileAuthoring>
    {
        public override void Bake(ProjectileAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new Projectile
            {
                speed = authoring.Speed,
                faction = authoring.Faction,
            });
        }
    }
}

public struct Projectile : IComponentData
{
    public int speed;
    public int damage;
    public float duration;
    public float timer;
    public float3 direction;
    public float3 startPosition;
    //public float3 hitPosition;
    public Faction faction;
    public bool onHit;
    public Entity entityHit;
}


