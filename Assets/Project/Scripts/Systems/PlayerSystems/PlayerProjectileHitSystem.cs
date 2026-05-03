using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

[UpdateAfter(typeof(ProjectileTriggerDetectionSystem))]
[UpdateAfter(typeof(DeathDetectionSystem))]
partial struct PlayerProjectileHitSystem : ISystem
{

    [ReadOnly] private ComponentLookup<LocalTransform> entityLocalTransform;
    [ReadOnly] private ComponentLookup<Health> entityHealth;

    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<Projectile>();
        state.RequireForUpdate<EntityReferences>();

        entityLocalTransform = state.GetComponentLookup<LocalTransform>(true);
        entityHealth = state.GetComponentLookup<Health>(true);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {

        entityLocalTransform.Update(ref state);
        entityHealth.Update(ref state);
        EntityReferences entityReferences = SystemAPI.GetSingleton<EntityReferences>();
        EntityCommandBuffer ecb = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>().CreateCommandBuffer(state.WorldUnmanaged);
        EntityCommandBuffer.ParallelWriter parallelWriter = ecb.AsParallelWriter();

        PlayerProjectileHitJob job = new PlayerProjectileHitJob
        {
            ecbParallel = parallelWriter,
            DeltaTime = SystemAPI.Time.DeltaTime,
            entityLocalTransform = entityLocalTransform,
            entityHealth = entityHealth,
            entityReferences = entityReferences
        };

       
        state.Dependency = job.ScheduleParallel(state.Dependency);
       
        /*foreach (var projectile in SystemAPI.Query<RefRO<Projectile>>().WithPresent<PlayerProjectileTag>())
        {
            if (!projectile.ValueRO.onHit) { continue; }

            Health hitEntityHealth = SystemAPI.GetComponent<Health>(projectile.ValueRO.entityHit);
             
            if(!hitEntityHealth.isDead) { continue; }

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
                timer = 0,
                faction = projectile.ValueRO.faction,
                speed = projectile.ValueRO.speed,
                startPosition = hitPosition
            };

            Projectile projectileB = projectileA;

            float3 forwardVector = hitPosition - projectile.ValueRO.startPosition;
            forwardVector = math.normalize(forwardVector);

            float3 directionA = math.cross(math.up(), forwardVector);
            float3 directionB = directionA * -1;

            projectileA.direction = directionA;
            projectileB.direction = directionB;

            ecb.SetComponent(spawnedProjectileA, projectileA);
            ecb.SetComponent(spawnedProjectileB, projectileB);
        }*/
    }

    [BurstCompile]
    [WithPresent(typeof(PlayerProjectileTag))]
    public partial struct PlayerProjectileHitJob : IJobEntity
    {
        public float DeltaTime;

        [ReadOnly] public ComponentLookup<LocalTransform> entityLocalTransform;
        [ReadOnly] public ComponentLookup<Health> entityHealth;
        [ReadOnly] public EntityReferences entityReferences;
        internal EntityCommandBuffer.ParallelWriter ecbParallel;

        public void Execute(Entity entity, [ChunkIndexInQuery] int sortKey,in Projectile projectile)
        {
            if (!projectile.onHit) { return; }

            Health hitEntityHealth = entityHealth[projectile.entityHit];

            if (!hitEntityHealth.isDead) { return; }
            
            //Create split projectile
            Entity spawnedProjectileA = ecbParallel.Instantiate(sortKey,entityReferences.playerProjectilePrefab);
            Entity spawnedProjectileB = ecbParallel.Instantiate(sortKey,entityReferences.playerProjectilePrefab);

            //float3 hitPosition = projectile.ValueRO.hitPosition;
            float3 hitPosition = entityLocalTransform[projectile.entityHit].Position;
            ecbParallel.SetComponent(sortKey, spawnedProjectileA, LocalTransform.FromPosition(hitPosition));
            ecbParallel.SetComponent(sortKey, spawnedProjectileB, LocalTransform.FromPosition(hitPosition));

            Projectile projectileA = new Projectile
            {
                damage = projectile.damage,
                duration = projectile.duration,
                timer = 0,
                faction = projectile.faction,
                speed = projectile.speed,
                startPosition = hitPosition
            };

            Projectile projectileB = projectileA;

            float3 forwardVector = hitPosition - projectile.startPosition;
            forwardVector = math.normalize(forwardVector);

            float3 directionA = math.cross(math.up(), forwardVector);
            float3 directionB = directionA * -1;

            projectileA.direction = directionA;
            projectileB.direction = directionB;

            ecbParallel.SetComponent(sortKey, spawnedProjectileA, projectileA);
            ecbParallel.SetComponent(sortKey, spawnedProjectileB, projectileB);
        }
    }
}
