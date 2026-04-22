using Unity.Entities;
using UnityEngine;

class EnemyAttackDetectionAuthoring : MonoBehaviour
{
    public int Range;
    public float Cooldown;
    class Baker : Baker<EnemyAttackDetectionAuthoring>
    {
        public override void Bake(EnemyAttackDetectionAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new EnemyAttackDetection
            {
                range = authoring.Range,
                cooldown = authoring.Cooldown,
            });
        }
    }
}

public struct EnemyAttackDetection : IComponentData
{
    public int range;
    public float cooldown;
    public float timer;
    public bool onAttack;
}