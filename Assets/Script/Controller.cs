using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class Controller : MonoBehaviour
{
    public InputSystem_Actions inputs;


    public WeaponBase SelectedWeapon;

    public Vector2 MoveInput;

    public UnityEvent OnAttackFBX;
    public UnityEvent OnDeadFBX;
    public UnityEvent OnJumpFBX;

    private void Awake()
    {
        inputs = new();
    }
    private void OnEnable()
    {
        inputs.Enable();

        inputs.CustomMap.Movement.performed += OnMovement;
        inputs.CustomMap.Movement.canceled += OnMovementStop;


        inputs.CustomMap.Attack.performed += OnAttack;
    }

    private void OnMovementStop(InputAction.CallbackContext context)
    {
        MoveInput = Vector2.zero; 
    }

    private void OnMovement(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
    }

    private void OnAttack(InputAction.CallbackContext context)
    {
        print("Hola");
        //SelectedWeapon.Excecute();
        OnAttackFBX?.Invoke();
    }

    void Start()
    {
        
    }

    
    void Update()
    {
        
    }
}
