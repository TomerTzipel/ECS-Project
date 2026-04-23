using Unity.Entities;
using UnityEngine;

class EntitiesReferenceAuthoring : MonoBehaviour
{
    public GameObject playerProjectilePrefab;
    class Baker : Baker<EntitiesReferenceAuthoring>
    {
        public override void Bake(EntitiesReferenceAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new EntityReferences
            {
                playerProjectilePrefab = GetEntity(authoring.playerProjectilePrefab,TransformUsageFlags.Dynamic) ,
            });
        }
    }
}

public struct EntityReferences : IComponentData
{
    public Entity playerProjectilePrefab;
}

