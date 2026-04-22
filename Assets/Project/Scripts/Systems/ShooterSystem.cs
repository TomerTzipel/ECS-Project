using UnityEngine;
using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;
using Unity.Mathematics;

partial struct ShooterSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<Shooter>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        Entity projectileEntity;
        foreach (var (localTransform,shooter) in SystemAPI.Query<
            RefRO <LocalTransform>,
            RefRO <Shooter>
        >())
        {
            if (!shooter.ValueRO.onShoot) { continue; }

            Debug.Log("Shoot");

            projectileEntity = state.EntityManager.Instantiate(shooter.ValueRO.projectileEntity);

            float3 projectileSpawnWorldPosition = localTransform.ValueRO.TransformPoint(shooter.ValueRO.spawnPosition);
            Debug.Log($"{localTransform.ValueRO.Position}");
            SystemAPI.SetComponent(projectileEntity, LocalTransform.FromPosition(projectileSpawnWorldPosition));

            RefRW<Projectile> projectile = SystemAPI.GetComponentRW<Projectile>(projectileEntity);
          
            projectile.ValueRW.damage = shooter.ValueRO.damage;
            projectile.ValueRW.duration = shooter.ValueRO.projectileDuration;

            float3 direction = shooter.ValueRO.targetPosition - localTransform.ValueRO.Position;
            direction = math.normalize(direction);
            projectile.ValueRW.direction = direction;        
        }
    }
}
