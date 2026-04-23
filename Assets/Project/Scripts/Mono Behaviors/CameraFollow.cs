using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    private Transform _cameraTransform;
    private EntityManager _entityManager;

    private float _cameraY;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        _cameraTransform = Camera.main.transform;
        _cameraY = _cameraTransform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        EntityQuery entityQuery = new EntityQueryBuilder(Allocator.Temp)
                   .WithPresent<PlayerInput>()
                   .Build(_entityManager);

        if (entityQuery.IsEmpty) { return; }
        Entity playerEntity = entityQuery.GetSingletonEntity();
        LocalTransform playerLocalTransform = _entityManager.GetComponentData<LocalTransform>(playerEntity);

        _cameraTransform.position = Vector3.Lerp(_cameraTransform.position, new Vector3(playerLocalTransform.Position.x, _cameraY, playerLocalTransform.Position.z),Time.deltaTime * moveSpeed);
    }
}
