using Unity.Entities;
using UnityEngine;

class EnemyProjectileTagAuthoring : MonoBehaviour
{
    class Baker : Baker<EnemyProjectileTagAuthoring>
    {
        public override void Bake(EnemyProjectileTagAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new EnemyProjectileTag());
        }
    }
}


public struct EnemyProjectileTag : IComponentData
{

}