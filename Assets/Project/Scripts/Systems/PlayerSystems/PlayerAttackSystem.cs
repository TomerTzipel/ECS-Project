using Unity.Burst;
using Unity.Entities;
using Unity.Physics;
using Unity.Transforms;

partial struct PlayerAttackSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<PlayerInput>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        Entity playerEntity = SystemAPI.GetSingletonEntity<PlayerTag>();
        PlayerInput playerInput = SystemAPI.GetComponent<PlayerInput>(playerEntity);
        RefRW<PlayerStats> playerStats = SystemAPI.GetComponentRW<PlayerStats>(playerEntity);
        RefRW<Shooter> shooter = SystemAPI.GetComponentRW<Shooter>(playerEntity);

        playerStats.ValueRW.attackTimer -= SystemAPI.Time.DeltaTime;

        if (playerStats.ValueRO.attackTimer > 0)
        {
            //Attack on cooldown, can't attack
            return;
        }

        if (!playerInput.onAttackInput)
        {
            //Player isn't attacking      
            return;
        }

        playerStats.ValueRW.attackTimer = playerStats.ValueRO.attackCooldown;
        shooter.ValueRW.targetPosition = playerInput.attackPosition;
        shooter.ValueRW.damage = playerStats.ValueRO.damage;
        shooter.ValueRW.projectileDuration = playerStats.ValueRO.projectileDuration;
        shooter.ValueRW.onShoot = true;
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
