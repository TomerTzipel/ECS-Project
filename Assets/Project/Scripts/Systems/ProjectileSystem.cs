using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine.EventSystems;


partial struct ProjectileSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<Projectile>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {

        EntityCommandBuffer entityCommandBuffer = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>().CreateCommandBuffer(state.WorldUnmanaged);

        foreach (var (localTransform, physicsVelocity, projectile, entity) in SystemAPI.Query<
            RefRW<LocalTransform>,
            RefRW<PhysicsVelocity>,
            RefRW<Projectile>>().WithEntityAccess())
        {
            //TODO: Check if any collisions happened

            projectile.ValueRW.timer += SystemAPI.Time.DeltaTime;

            if(projectile.ValueRO.timer >= projectile.ValueRO.duration)
            {
                //Duration ended, queue projectile destroy
                entityCommandBuffer.DestroyEntity(entity);
                continue;
            }

            physicsVelocity.ValueRW.Linear = projectile.ValueRO.direction * projectile.ValueRO.speed;
            physicsVelocity.ValueRW.Angular = float3.zero;
        }
    }

}
