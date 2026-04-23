using Unity.Entities;
using UnityEngine;

class HealthAuthoring : MonoBehaviour
{
    public int MaxHealthAmount;
    class Baker : Baker<HealthAuthoring>
    {
        public override void Bake(HealthAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new Health
            {
                healthAmount = authoring.MaxHealthAmount,
                maxHealthAmount = authoring.MaxHealthAmount,
                onHealthChanged = true,
            });
        }
    }
}


public struct Health : IComponentData
{
    public int healthAmount;
    public int maxHealthAmount;
    public bool onHealthChanged;
    public bool isDead;
}
