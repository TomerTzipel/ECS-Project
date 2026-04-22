using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

[UpdateBefore(typeof(ShooterSystem))]
[UpdateAfter(typeof(EnemyAttackDetectionSystem))]
partial struct EnemyRangedAttackSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<PlayerTag>();
        state.RequireForUpdate<EnemyAttackDetection>();
        state.RequireForUpdate<EnemyRangedAttack>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        Entity playerEntity = SystemAPI.GetSingletonEntity<PlayerTag>();
        LocalTransform playerLocalTransform = SystemAPI.GetComponent<LocalTransform>(playerEntity);

        foreach (var (localTransform,enemyAttackDetection, enemyRangedAttack,shooter, enemyMovement) in SystemAPI.Query<
            RefRW<LocalTransform>,
            RefRO<EnemyAttackDetection>,
            RefRO<EnemyRangedAttack>,
            RefRW<Shooter>,
            RefRO<EnemyMovement>
        >())
        {
            //Rotate to player
            if (!enemyMovement.ValueRO.isMoving)
            {
                float3 aimDirection = playerLocalTransform.Position - localTransform.ValueRO.Position;
                quaternion targetRotation = quaternion.LookRotation(aimDirection, math.up());

                localTransform.ValueRW.Rotation = math.slerp(
                    localTransform.ValueRO.Rotation,
                    targetRotation,
                    SystemAPI.Time.DeltaTime * enemyMovement.ValueRO.turnSpeed);
            }
    
            if (!enemyAttackDetection.ValueRO.onAttack) { continue; }

            shooter.ValueRW.targetPosition = playerLocalTransform.Position;
            shooter.ValueRW.damage = enemyRangedAttack.ValueRO.damage;
            shooter.ValueRW.projectileDuration = enemyRangedAttack.ValueRO.projectileDuration;
            shooter.ValueRW.onShoot = true;
        }
    }
}
