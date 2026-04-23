using Unity.Burst;
using Unity.Entities;
using UnityEngine;


[UpdateInGroup(typeof(LateSimulationSystemGroup),OrderLast = true)]
partial struct EventsResetSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {

        /*foreach (var enemyAttackDetection in SystemAPI.Query<RefRW<EnemyAttackDetection>>())
        {
            enemyAttackDetection.ValueRW.onAttack = false;
        }*/

        new EnemyAttackEventResetJob().ScheduleParallel();
        new ShooterEventResetJob().ScheduleParallel();
        new ProjectileEventResetJob().ScheduleParallel();
        new HealthEventResetJob().ScheduleParallel();
    }

    #region Event Reset Jobs
    [BurstCompile]
    public partial struct EnemyAttackEventResetJob : IJobEntity
    {
        public void Execute(ref EnemyAttackDetection enemyAttack)
        {
            enemyAttack.onAttack = false;
        }
    }
    [BurstCompile]
    public partial struct ShooterEventResetJob : IJobEntity
    {
        public void Execute(ref Shooter shooter)
        {
            shooter.onShoot = false;
        }
    }

    [BurstCompile]
    public partial struct ProjectileEventResetJob : IJobEntity
    {
        public void Execute(ref Projectile projectile)
        {
            projectile.onHit = false;
        }
    }
    [BurstCompile]
    public partial struct HealthEventResetJob : IJobEntity
    {
        public void Execute(ref Health health)
        {
            health.onHealthChanged = false;
        }
    }
    #endregion



}
