using UnityEngine;
using Unity.Burst;
using Unity.Entities;

[UpdateAfter(typeof(EnemyAttackDetectionSystem))]
[UpdateBefore(typeof(DeathDetectionSystem))]
partial struct EnemyMeleeAttackSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<PlayerTag>();
        state.RequireForUpdate<EnemyAttackDetection>();
        state.RequireForUpdate<EnemyMeleeAttack>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        Entity playerEntity = SystemAPI.GetSingletonEntity<PlayerTag>();
        RefRW<Health> playerHealth = SystemAPI.GetComponentRW<Health>(playerEntity);

        foreach (var (enemyAttackDetection, enemyMeleeAttack) in SystemAPI.Query<
            RefRO<EnemyAttackDetection>,
            RefRO<EnemyMeleeAttack>
        >())
        {
            if(!enemyAttackDetection.ValueRO.onAttack) { continue; }
            playerHealth.ValueRW.healthAmount -= enemyMeleeAttack.ValueRO.damage;
            playerHealth.ValueRW.onHealthChanged = true;
        }
    }
}
