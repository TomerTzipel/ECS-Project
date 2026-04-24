using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;
using static EnemyMovementSystem;


partial struct ProjectileMovementSystem : ISystem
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
        EntityCommandBuffer ecb = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>().CreateCommandBuffer(state.WorldUnmanaged);
        EntityCommandBuffer.ParallelWriter parallelWriter = ecb.AsParallelWriter();

        ProjectileMovementJob job = new ProjectileMovementJob { ecbParallel = parallelWriter, DeltaTime = SystemAPI.Time.DeltaTime };

        state.Dependency = job.ScheduleParallel(state.Dependency);

        /*foreach (var (localTransform, physicsVelocity, projectile, entity) in SystemAPI.Query<
            RefRW<LocalTransform>,
            RefRW<PhysicsVelocity>,
            RefRW<Projectile>>().WithEntityAccess())
        {


              projectile.ValueRW.timer += SystemAPI.Time.DeltaTime;

              if(projectile.ValueRO.timer >= projectile.ValueRO.duration)
              {
                  //Duration ended, queue projectile destroy
                  entityCommandBuffer.DestroyEntity(entity);
                  continue;
              }

              physicsVelocity.ValueRW.Linear = projectile.ValueRO.direction * projectile.ValueRO.speed;
              physicsVelocity.ValueRW.Angular = float3.zero;
        }*/
    }
    [BurstCompile]
    public partial struct ProjectileMovementJob : IJobEntity
    {
        public float DeltaTime;
        internal EntityCommandBuffer.ParallelWriter ecbParallel;

        public void Execute(Entity entity, [ChunkIndexInQuery] int sortKey, ref LocalTransform localTransform, ref Projectile projectile, ref PhysicsVelocity physicsVelocity)
        {

            projectile.timer += DeltaTime;

            if (projectile.timer >= projectile.duration)
            {
                //Duration ended, queue projectile destroy
                ecbParallel.DestroyEntity(sortKey,entity);
                return;
            }

            physicsVelocity.Linear = projectile.direction * projectile.speed;
            physicsVelocity.Angular = float3.zero;
        }
    }

}
