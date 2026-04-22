using Unity.Entities;
using UnityEngine;

class EnemyAttackAuthoring : MonoBehaviour
{
    public int Damage;
    public int Range;
    public float Cooldown;
    class Baker : Baker<EnemyAttackAuthoring>
    {
        public override void Bake(EnemyAttackAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new EnemyAttack
            {
                damage = authoring.Damage,
                range = authoring.Range,
                cooldown = authoring.Cooldown,
            });
        }
    }
}


public struct EnemyAttack : IComponentData
{
    public int damage;  
    public int range;
    public float cooldown;
    public float timer;
}