using UnityEngine;
using Unity.Burst;
using Unity.Entities;

[UpdateAfter(typeof(ProjectileTriggerDetectionSystem))]
[UpdateBefore(typeof(DeathDetectionSystem))]
partial struct EnemyProjectileHitSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<PlayerTag>();
        state.RequireForUpdate<EnemyProjectileTag>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>().CreateCommandBuffer(state.WorldUnmanaged);

        Entity playerEntity = SystemAPI.GetSingletonEntity<PlayerTag>();
        RefRW<Health> playerHealth = SystemAPI.GetComponentRW<Health>(playerEntity);

        foreach (var (projectile,entity) in SystemAPI.Query<
            RefRO<Projectile>
            >().WithPresent<EnemyProjectileTag>().
                WithEntityAccess())
        {
            if(!projectile.ValueRO.onHit) { continue; }

            playerHealth.ValueRW.healthAmount -= projectile.ValueRO.damage;
            playerHealth.ValueRW.onHealthChanged = true;

            ecb.DestroyEntity(entity);
        }
    }
}
