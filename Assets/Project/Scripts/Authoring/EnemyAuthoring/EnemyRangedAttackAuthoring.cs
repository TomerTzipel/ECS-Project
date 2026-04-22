using Unity.Entities;
using UnityEngine;

class EnemyRangedAttackAuthoring : MonoBehaviour
{
    public int Damage;
    public float ProjectileDuration;

    class Baker : Baker<EnemyRangedAttackAuthoring>
    {
        public override void Bake(EnemyRangedAttackAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new EnemyRangedAttack 
            {
                damage = authoring.Damage,
                projectileDuration = authoring.ProjectileDuration,
            });
        }
    }
}

public struct EnemyRangedAttack : IComponentData
{
    public int damage; 
    public float projectileDuration;
}
