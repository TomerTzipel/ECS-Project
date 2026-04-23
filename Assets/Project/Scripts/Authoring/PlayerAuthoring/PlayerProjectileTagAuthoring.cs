using Unity.Entities;
using UnityEngine;

class PlayerProjectileTagAuthoring : MonoBehaviour
{
    class Baker : Baker<PlayerProjectileTagAuthoring>
    {
        public override void Bake(PlayerProjectileTagAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new PlayerProjectileTag());

        }
    }
}

public struct PlayerProjectileTag : IComponentData
{
    
}
