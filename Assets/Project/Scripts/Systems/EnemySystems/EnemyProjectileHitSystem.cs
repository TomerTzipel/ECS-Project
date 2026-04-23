using UnityEngine;
using Unity.Burst;
using Unity.Entities;

[UpdateAfter(typeof(ProjectileTriggerDetectionSystem))]
partial struct EnemyProjectileHitSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<EnemyProjectileTag>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>().CreateCommandBuffer(state.WorldUnmanaged);

        Entity playerEntity = SystemAPI.GetSingletonEntity<PlayerTag>();
        //TODO: Cache health once made

        foreach (var (projectile,entity) in SystemAPI.Query<
            RefRO<Projectile>
            >().WithPresent<EnemyProjectileTag>().
                WithEntityAccess())
        {
            if(!projectile.ValueRO.onHit) { continue; }

            //Make player take damage
            Debug.Log("Player took damage");

            ecb.DestroyEntity(entity);
        }
    }
}
