
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

partial struct SpawnerSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<Spawner>();
        state.RequireForUpdate<PlayerTag>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        RefRW<Spawner> spawner = SystemAPI.GetSingletonRW<Spawner>();
        Entity spawnerEntity = SystemAPI.GetSingletonEntity<Spawner>();
        DynamicBuffer<SpawnPrefab> SpawnPrefabs = SystemAPI.GetBuffer<SpawnPrefab>(spawnerEntity);

        spawner.ValueRW.timer -= SystemAPI.Time.DeltaTime;
        if(spawner.ValueRO.timer > 0)
        {
            //spawn cooldown hasn't finished
            return;
        }

        spawner.ValueRW.timer = spawner.ValueRO.spawnCooldown;



        //Spawn Logic

        /*Unity.Mathematics.Random random = new ((uint)SystemAPI.Time.ElapsedTime + 1);
        Entity entityToSpawn,spawnedEntity;
        int randomIndex;
        float3 randomDirection, spawnPosition;
        Entity playerEntity = SystemAPI.GetSingletonEntity<PlayerTag>();
        LocalTransform playerLocalTransform = SystemAPI.GetComponent<LocalTransform>(playerEntity);
        for (int i = 0; i < spawner.ValueRO.spawnAmount; i++)
        {
            //Random Enemy
            randomIndex = random.NextInt(0, SpawnPrefabs.Length);
            entityToSpawn = SpawnPrefabs[randomIndex].prefab;

            spawnedEntity = state.EntityManager.Instantiate(entityToSpawn);

            //Random Position
            randomDirection = new float3(random.NextFloat(-1f, 1f), 0, random.NextFloat(-1f, 1f));
            randomDirection = math.normalize(randomDirection);
            spawnPosition = playerLocalTransform.Position + randomDirection * random.NextFloat(spawner.ValueRO.spawnDistanceMin, spawner.ValueRO.spawnDistanceMax);

            SystemAPI.SetComponent(spawnedEntity, LocalTransform.FromPosition(spawnPosition));
        }*/
    }

    [BurstCompile]
    public partial struct SpawnerJob : IJobEntity
    {
        public float ElapsedTime;
        public float3 PlayerPosition;
        DynamicBuffer<SpawnPrefab> SpawnPrefabs;
        internal EntityCommandBuffer.ParallelWriter ecbParallel;

        public void Execute(Entity entity, [ChunkIndexInQuery] int sortKey, ref Spawner spawner)
        {
            if (spawner.timer > 0)
            {
                //spawn cooldown hasn't finished
                return;
            }

            spawner.timer = spawner.spawnCooldown;

            Unity.Mathematics.Random random = new((uint)ElapsedTime + 1);
            //Random Enemy
            int randomIndex = random.NextInt(0, SpawnPrefabs.Length);
            Entity entityToSpawn = SpawnPrefabs[randomIndex].prefab;

            Entity spawnedEntity = ecbParallel.Instantiate(sortKey,entityToSpawn);

            //Random Position
            float3 randomDirection = new float3(random.NextFloat(-1f, 1f), 0, random.NextFloat(-1f, 1f));
            randomDirection = math.normalize(randomDirection);
            float3 spawnPosition = PlayerPosition + randomDirection * random.NextFloat(spawner.spawnDistanceMin, spawner.spawnDistanceMax);

            ecbParallel.SetComponent(sortKey,spawnedEntity, LocalTransform.FromPosition(spawnPosition));
        }
    }


}
