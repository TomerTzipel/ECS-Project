using TMPro;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;

partial struct PlayerMovementSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<PlayerInput>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        Entity playerEntity = SystemAPI.GetSingletonEntity<PlayerTag>();
        PlayerInput playerInput = SystemAPI.GetComponent<PlayerInput>(playerEntity);
        PlayerStats playerStats = SystemAPI.GetComponent<PlayerStats>(playerEntity);
        RefRW<LocalTransform> localTransform = SystemAPI.GetComponentRW<LocalTransform>(playerEntity);
        RefRW<PhysicsVelocity> physicsVelocity = SystemAPI.GetComponentRW<PhysicsVelocity>(playerEntity);
  
        float3 moveDirection = playerInput.moveDirection;
        if (moveDirection.Equals(float3.zero))
        {
            //Reached target position. Stop moving
            physicsVelocity.ValueRW.Linear = float3.zero;
            physicsVelocity.ValueRW.Angular = float3.zero;
            return;
        }

        localTransform.ValueRW.Rotation = math.slerp(localTransform.ValueRO.Rotation, quaternion.LookRotation(moveDirection, math.up()), SystemAPI.Time.DeltaTime * playerStats.turnSpeed);

        physicsVelocity.ValueRW.Linear = moveDirection * playerStats.moveSpeed;
        physicsVelocity.ValueRW.Angular = float3.zero;
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
