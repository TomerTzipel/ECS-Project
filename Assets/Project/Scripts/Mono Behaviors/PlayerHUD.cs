using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

public class PlayerHUD : MonoBehaviour
{
    [SerializeField] BarHandler healthBar;
    private EntityManager _entityManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
    }

    // Update is called once per frame
    void Update()
    {
        EntityQuery entityQuery = new EntityQueryBuilder(Allocator.Temp)
                   .WithPresent<PlayerInput>()
                   .Build(_entityManager);

        if (entityQuery.IsEmpty) 
        {
            healthBar.UpdateSlider(0, 1);
            return; 
        }
        Entity playerEntity = entityQuery.GetSingletonEntity();
        Health health = _entityManager.GetComponentData<Health>(playerEntity);

        healthBar.UpdateSlider(health.healthAmount, health.maxHealthAmount);
    }
}
