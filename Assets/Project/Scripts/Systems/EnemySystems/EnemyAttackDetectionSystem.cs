
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Collections;
using Unity.Transforms;
using UnityEngine;

partial struct EnemyAttackDetectionSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<PlayerTag>();
        state.RequireForUpdate<EnemyAttackDetection>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        Entity playerEntity = SystemAPI.GetSingletonEntity<PlayerTag>();
        LocalTransform playerLocalTransform = SystemAPI.GetComponent<LocalTransform>(playerEntity);

        EnemyAttackDetectionJob job = new EnemyAttackDetectionJob { 
            DeltaTime = SystemAPI.Time.DeltaTime,
            PlayerPosition = playerLocalTransform.Position 
        };

        job.ScheduleParallel();
    }

    [BurstCompile]
    public partial struct EnemyAttackDetectionJob : IJobEntity
    {
        [ReadOnly]
        public float DeltaTime;
        [ReadOnly]
        public float3 PlayerPosition;

        public void Execute(ref EnemyAttackDetection enemyAttackDetection, ref EnemyMovement enemyMovement, in LocalTransform localTransform)
        {
            enemyAttackDetection.timer -= DeltaTime;

            float3 playerDirection = PlayerPosition - localTransform.Position;
            if (math.lengthsq(playerDirection) <= enemyAttackDetection.range)
            {
                //Player in range to attack
                enemyMovement.targetPosition = localTransform.Position;

                if (enemyAttackDetection.timer > 0)
                {
                    //Attack on cooldown, can't attack
                    return;
                }
                enemyAttackDetection.timer = enemyAttackDetection.cooldown;
                enemyAttackDetection.onAttack = true;
            }
            else
            {
                //Player isn't in range, move closer
                enemyMovement.targetPosition = PlayerPosition;
            }
        }
    }
}
