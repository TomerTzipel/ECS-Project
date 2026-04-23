using Unity.Entities;
using UnityEngine;

class EnemyTagAuthoring : MonoBehaviour
{
    class Baker : Baker<EnemyTagAuthoring>
    {
        public override void Bake(EnemyTagAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new EnemyTag());
        }
    }
}

public struct EnemyTag : IComponentData
{

}

