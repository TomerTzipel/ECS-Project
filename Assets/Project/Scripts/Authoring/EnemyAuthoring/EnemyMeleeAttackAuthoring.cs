using Unity.Entities;
using UnityEngine;

class EnemyMeleeAttackAuthoring : MonoBehaviour
{
    public int Damage;

    class Baker : Baker<EnemyMeleeAttackAuthoring>
    {
        public override void Bake(EnemyMeleeAttackAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new EnemyMeleeAttack
            {
                damage = authoring.Damage,
            });
        }
    }
}

public struct EnemyMeleeAttack : IComponentData
{
    public int damage;
}
