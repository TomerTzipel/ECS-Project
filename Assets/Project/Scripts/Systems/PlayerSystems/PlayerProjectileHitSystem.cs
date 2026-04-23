using UnityEngine;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[UpdateAfter(typeof(ProjectileTriggerDetectionSystem))]
[UpdateAfter(typeof(DeathDetectionSystem))]
partial struct PlayerProjectileHitSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<Projectile>();
        state.RequireForUpdate<EntityReferences>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        EntityReferences entityReferences = SystemAPI.GetSingleton<EntityReferences>();
        EntityCommandBuffer ecb = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>().CreateCommandBuffer(state.WorldUnmanaged);
        foreach (var projectile in SystemAPI.Query<RefRO<Projectile>>().WithPresent<PlayerProjectileTag>())
        {
            if (!projectile.ValueRO.onHit) { continue; }

            Health hitEntitiyHealth = SystemAPI.GetComponent<Health>(projectile.ValueRO.entityHit);
             
            if(!hitEntitiyHealth.isDead) { continue; }

            //Create split projectile
            Entity spawnedProjectileA = ecb.Instantiate(entityReferences.playerProjectilePrefab);
            Entity spawnedProjectileB = ecb.Instantiate(entityReferences.playerProjectilePrefab);

            //float3 hitPosition = projectile.ValueRO.hitPosition;
            float3 hitPosition = SystemAPI.GetComponent<LocalTransform>(projectile.ValueRO.entityHit).Position;
            ecb.SetComponent(spawnedProjectileA, LocalTransform.FromPosition(hitPosition));
            ecb.SetComponent(spawnedProjectileB, LocalTransform.FromPosition(hitPosition));

            Projectile projectileA = new Projectile
            {
                damage = projectile.ValueRO.damage,
                duration = projectile.ValueRO.duration,
                faction = projectile.ValueRO.faction,
                speed = projectile.ValueRO.speed,
                startPosition = hitPosition
            };

            Projectile projectileB = projectileA;

            float3 forwardVector = hitPosition - projectile.ValueRO.startPosition;
            forwardVector = math.normalize(forwardVector);

            float3 directionA = math.cross(math.up(), forwardVector);
            float3 directionB = directionA * -1;

            Debug.Log(directionA);
            Debug.Log(directionB);
            projectileA.direction = directionA;
            projectileB.direction = directionB;

            ecb.SetComponent(spawnedProjectileA, projectileA);
            ecb.SetComponent(spawnedProjectileB, projectileB);
        }
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
