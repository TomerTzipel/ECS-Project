using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private Camera _camera;
    private InputSystem_Actions _inputActions;
    private EntityManager _entityManager;
    private Vector2 _moveDirection;
    private bool _isAttacking;
 
    void Awake()
    {
        _inputActions = new InputSystem_Actions();
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        _camera = Camera.main;
    }

    private void OnEnable()
    {
        _inputActions.Player.Enable();
        _inputActions.Player.Move.performed += HandleMoveInput;
        _inputActions.Player.Move.canceled += HandleMoveInput;
        _inputActions.Player.Attack.started += HandleAttackStartedInput;
        _inputActions.Player.Attack.canceled += HandleAttackCanceledInput;
    }

    private void OnDisable()
    {
        _inputActions.Player.Disable();
        _inputActions.Player.Move.performed -= HandleMoveInput;
        _inputActions.Player.Move.canceled -= HandleMoveInput;
        _inputActions.Player.Attack.started -= HandleAttackStartedInput;
        _inputActions.Player.Attack.canceled -= HandleAttackCanceledInput;
    }

    void Update()
    {
        EntityQuery entityQuery = new EntityQueryBuilder(Allocator.Temp)
                    .WithPresent<PlayerInput>()
                    .Build(_entityManager);

        if(entityQuery.IsEmpty) { return; }
        Entity playerEntity = entityQuery.GetSingletonEntity();

        float3 attackDirection = float3.zero;

        if (_isAttacking)
        {
            LocalTransform playerLocalTransform = _entityManager.GetComponentData<LocalTransform>(playerEntity);
            float3 mouseWorldPosition = GetMouseWorldPosition();
            attackDirection = mouseWorldPosition - playerLocalTransform.Position;
            attackDirection = math.normalize(attackDirection);
        }

        PlayerInput playerInput = new PlayerInput
        {
            moveDirection = new float3(_moveDirection.x, 0f, _moveDirection.y),
            attackDirection = attackDirection,
            onAttackInput = _isAttacking
        };
     
        _entityManager.SetComponentData(playerEntity, playerInput);
    }

    private void HandleMoveInput(InputAction.CallbackContext context)
    {
        _moveDirection = context.ReadValue<Vector2>();
    }
    private void HandleAttackStartedInput(InputAction.CallbackContext context)
    {
        _isAttacking = true;
    }
    private void HandleAttackCanceledInput(InputAction.CallbackContext context)
    {
        _isAttacking = false;
    }

    private float3 GetMouseWorldPosition()
    {
        Ray mouseCameraRay = _camera.ScreenPointToRay(Mouse.current.position.value);

        Plane plane = new Plane(Vector3.up, Vector3.zero);

        if (plane.Raycast(mouseCameraRay, out float distance))
        {
            return mouseCameraRay.GetPoint(distance);
        }
        else
        {
            return float3.zero;
        }
    }
}
