
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

class EnemyMovementAuthoring : MonoBehaviour
{
    public float MoveSpeed;
    public float TurnSpeed;
    class Baker : Baker<EnemyMovementAuthoring>
    {
        public override void Bake(EnemyMovementAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new EnemyMovement
            {
                isMoving = true,
                moveSpeed = authoring.MoveSpeed,
                turnSpeed = authoring.TurnSpeed,
                targetPosition = authoring.transform.position,
            });
        }
    }
}

public struct EnemyMovement : IComponentData
{
    public bool isMoving;
    public float moveSpeed;
    public float turnSpeed;
    public float3 targetPosition;
}
