
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;

[UpdateAfter(typeof(FixedStepSimulationSystemGroup))]
[UpdateBefore(typeof(ProjectileMovementSystem))]
partial struct ProjectileTriggerDetectionSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<Projectile>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = new EntityCommandBuffer(Allocator.Temp);
        TriggerEvents triggerEvents = SystemAPI.GetSingleton<SimulationSingleton>().AsSimulation().TriggerEvents;
        foreach (var triggerEvent in triggerEvents)
        {
            Projectile projectile;
            if (SystemAPI.TryGetComponent(triggerEvent.EntityA,out projectile))
            {
                //A is projectile
                projectile = CheckProjectileCollision(ref state, projectile, triggerEvent.EntityB);
                ecb.SetComponent(triggerEvent.EntityA,projectile);
            }
            else if (SystemAPI.TryGetComponent(triggerEvent.EntityB, out projectile))
            {
                //B is projectile
                projectile = CheckProjectileCollision(ref state, projectile, triggerEvent.EntityA);
                ecb.SetComponent(triggerEvent.EntityB, projectile);
            }
        }

        ecb.Playback(state.EntityManager);
    }

    [BurstCompile]
    private Projectile CheckProjectileCollision(ref SystemState state, Projectile originalProjectile, Entity otherEntity)
    {
        Projectile resultProjectile = originalProjectile;
        switch (originalProjectile.faction)
        {
            case Faction.Player:
                if (SystemAPI.HasComponent<EnemyTag>(otherEntity))
                {
                    //Player Projectile hit an enemy
                    resultProjectile.onHit = true;
                    resultProjectile.entityHit = otherEntity;
                    //resultProjectile.hitPosition = SystemAPI.GetComponent<LocalTransform>(otherEntity).Position;
                }
                break;
            case Faction.Enemy:
                if (SystemAPI.HasComponent<PlayerTag>(otherEntity))
                {
                    //Enemy Projectile hit the player
                    resultProjectile.onHit = true;
                    resultProjectile.entityHit = otherEntity;
                    //resultProjectile.hitPosition = SystemAPI.GetComponent<LocalTransform>(otherEntity).Position;
                }
                break;
        }
        return resultProjectile;
    }

}
