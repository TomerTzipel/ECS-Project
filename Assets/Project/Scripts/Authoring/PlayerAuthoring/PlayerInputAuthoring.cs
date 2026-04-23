using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

class PlayerInputAuthoring : MonoBehaviour
{
    class Baker : Baker<PlayerInputAuthoring>
    {
        public override void Bake(PlayerInputAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new PlayerInput
            {
                
            });
        }
    }
}

public struct PlayerInput : IComponentData
{
    public float3 moveDirection;
    public float3 attackDirection;
    public bool onAttackInput;
}

