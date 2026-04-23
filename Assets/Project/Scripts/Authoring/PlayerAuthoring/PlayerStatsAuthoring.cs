using Unity.Entities;
using UnityEngine;

class PlayerStatsAuthoring : MonoBehaviour
{
    public float MoveSpeed;
    public float TurnSpeed;
    public int Damage;
    public float projectileDuration;

    class Baker : Baker<PlayerStatsAuthoring>
    {
        public override void Bake(PlayerStatsAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new PlayerStats
            {
                moveSpeed = authoring.MoveSpeed,
                turnSpeed = authoring.TurnSpeed,
                damage = authoring.Damage,
                projectileDuration = authoring.projectileDuration,
            });
        }
    }
}

public struct PlayerStats : IComponentData
{
    public float moveSpeed;
    public float turnSpeed;
    public int damage;
    public float projectileDuration;
}


