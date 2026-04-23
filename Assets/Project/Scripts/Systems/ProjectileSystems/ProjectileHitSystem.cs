using UnityEngine;
using Unity.Burst;
using Unity.Entities;

[UpdateAfter(typeof(ProjectileTriggerDetectionSystem))]
[UpdateBefore(typeof(DeathDetectionSystem))]
partial struct ProjectileHitSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<Projectile>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>().CreateCommandBuffer(state.WorldUnmanaged);

        foreach (var (projectile,entity) in SystemAPI.Query<
            RefRO<Projectile>
            >().WithEntityAccess())
        {
            if(!projectile.ValueRO.onHit) { continue; }

            RefRW<Health> entityHitHealth = SystemAPI.GetComponentRW<Health>(projectile.ValueRO.entityHit);
            entityHitHealth.ValueRW.healthAmount -= projectile.ValueRO.damage;
            entityHitHealth.ValueRW.onHealthChanged = true;

            ecb.DestroyEntity(entity);
        }
    }
}
