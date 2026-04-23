using System;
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

        Unity.Mathematics.Random random = new ((uint)SystemAPI.Time.ElapsedTime + 1);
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
        }


    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
