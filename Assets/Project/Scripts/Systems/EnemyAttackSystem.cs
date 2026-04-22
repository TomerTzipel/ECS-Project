using UnityEngine;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

partial struct EnemyAttackSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<PlayerTag>();
        state.RequireForUpdate<EnemyAttack>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        Entity playerEntity = SystemAPI.GetSingletonEntity<PlayerTag>();
        LocalTransform playerLocalTransform = SystemAPI.GetComponent<LocalTransform>(playerEntity);

        foreach (var (enemyAttack, enemyMovement, localTransform) in SystemAPI.Query<
            RefRW<EnemyAttack>,
            RefRW<EnemyMovement>,
            RefRO<LocalTransform>
        >())
        {

            enemyAttack.ValueRW.timer -= SystemAPI.Time.DeltaTime;

            float3 playerDirection = playerLocalTransform.Position - localTransform.ValueRO.Position;
            if (math.lengthsq(playerDirection) <= enemyAttack.ValueRO.range)
            {
                //Player in range to attack
                enemyMovement.ValueRW.targetPosition = localTransform.ValueRO.Position;

                if (enemyAttack.ValueRO.timer > 0)
                {
                    //Attack on cooldown, can't attack
                    continue;
                }

                //TODO: Attack event
                enemyAttack.ValueRW.timer = enemyAttack.ValueRO.cooldown;
                Debug.Log("Attack");
            }
            else
            {
                //Player isn't in range, move closer
                enemyMovement.ValueRW.targetPosition = playerLocalTransform.Position;
            }
        }
    }
}
