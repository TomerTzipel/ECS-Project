using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;

[UpdateBefore(typeof(EnemyAttackDetectionSystem))]
partial struct EnemyMovementSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<EnemyMovement>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        EnemyMovementJob job = new EnemyMovementJob { DeltaTime = SystemAPI.Time.DeltaTime };

        state.Dependency = job.ScheduleParallel(state.Dependency);
    }

    [BurstCompile]
    public partial struct EnemyMovementJob : IJobEntity
    {
        public float DeltaTime;

        public void Execute(ref LocalTransform localTransform, ref EnemyMovement enemyMovement, ref PhysicsVelocity physicsVelocity)
        {
            float3 targetPosition = enemyMovement.targetPosition;

            float3 moveDirection = targetPosition - localTransform.Position;
            if (math.lengthsq(moveDirection) <= GameSettings.REACHED_TARGET_POSITION_DISTANCE_SQ)
            {
                //Reached target position. Stop moving
                physicsVelocity.Linear = float3.zero;
                physicsVelocity.Angular = float3.zero;
                enemyMovement.isMoving = false;
                return;
            }

            enemyMovement.isMoving = true;

            moveDirection = math.normalize(moveDirection);

            localTransform.Rotation = math.slerp(localTransform.Rotation, quaternion.LookRotation(moveDirection, math.up()), DeltaTime * enemyMovement.turnSpeed);

            physicsVelocity.Linear = moveDirection * enemyMovement.moveSpeed;
            physicsVelocity.Angular = float3.zero;
        }
    }
}


