using UnityEngine;
using Unity.Burst;
using Unity.Entities;

[UpdateAfter(typeof(EnemyAttackDetectionSystem))]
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
        //TODO: Cache health once made

        foreach (var (enemyAttackDetection, enemyMeleeAttack) in SystemAPI.Query<
            RefRO<EnemyAttackDetection>,
            RefRO<EnemyMeleeAttack>
        >())
        {
            if(!enemyAttackDetection.ValueRO.onAttack) { continue; }

            Debug.Log("Melee");
            //TODO: lower player health by damage amount from enemyMeleeAttack
        }
    }
}
