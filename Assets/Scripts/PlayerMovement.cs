using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float maxHealth = 20f;
    [SerializeField] private float movementSpeed = 2;
    [SerializeField] private float dashSpeed = 2;
    [SerializeField] private float slowdownTime = 0.1f;
    [SerializeField] private float multiAttackCost = 20f;

    [SerializeField] private InputActionReference movementActionsReference;
    [SerializeField] private InputActionReference attackActionReference;
    [SerializeField] private InputActionReference specialAttackActionReference;

    [SerializeField] private Bar healthbar;
    [SerializeField] private Bar specialAttackBar;

    private Rigidbody2D rb;

    private Vector2 movementInput;
    private Vector2 dashDirection;
    private List<Vector2> attackTargets = new List<Vector2>();

    private SpriteRenderer sprite;

    private float currentHealth;
    private float currentSpecialCharge = 0f;
    private float maxSpecialCharge = 100f; 

    private bool isAttacking = true;
    private bool canMove = true;
    private bool targeting = false;

    public bool IsAttacking()
    {
        return isAttacking;
    }
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        currentHealth = maxHealth;
        healthbar.SetMaxValue(maxHealth, true);
        specialAttackBar.SetMaxValue(maxSpecialCharge, false);
    }

    private void Update()
    {
        if(currentSpecialCharge < maxSpecialCharge)
        {
            AddCharge(Time.deltaTime);
        }
        
    }

    public void AddCharge(float charge)
    {
        currentSpecialCharge += charge;
        if (currentSpecialCharge > maxSpecialCharge)
            currentSpecialCharge = maxSpecialCharge;
        if (currentSpecialCharge < 0)
            currentSpecialCharge=0;

        specialAttackBar.SetCurrentValue(currentSpecialCharge);
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        healthbar.SetCurrentValue(currentHealth);
        if (currentHealth <= 0)
            Death();
    }

    public void Death()
    {
        Debug.Log("Dead!");
    }

    void FixedUpdate()
    {
        if (canMove)
        {
            rb.MovePosition(rb.position + movementInput.normalized * movementSpeed * Time.fixedDeltaTime);
            if (movementInput.x < 0)
                sprite.flipX = true;
            else if (movementInput.x > 0)
                sprite.flipX = false;
        }
    }

    private void OnEnable()
    {
        movementActionsReference.action.Enable();
        movementActionsReference.action.performed += OnMovePerformed;
        movementActionsReference.action.canceled += OnMoveCanceled;

        specialAttackActionReference.action.performed += OnSpecialMovePerformed;
        specialAttackActionReference.action.canceled += OnSpecialMoveCancelled;

        attackActionReference.action.performed += OnAttackPerformed;
        attackActionReference.action.canceled += OnAttackCancelled;
    }

    private void OnDisable()
    {
        movementActionsReference.action.performed -= OnMovePerformed;
        movementActionsReference.action.canceled -= OnMoveCanceled;

        specialAttackActionReference.action.performed -= OnSpecialMovePerformed;
        specialAttackActionReference.action.canceled -= OnSpecialMoveCancelled;

        attackActionReference.action.performed -= OnAttackPerformed;
        attackActionReference.action.canceled -= OnAttackCancelled;

        movementActionsReference.action.Disable();
    }

    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
    }

    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        movementInput = Vector2.zero;
    }

    private void OnAttackPerformed(InputAction.CallbackContext context)
    {

    }

    private void OnAttackCancelled(InputAction.CallbackContext context)
    {

    }

    private void OnSpecialMovePerformed(InputAction.CallbackContext context)
    {
        if (currentSpecialCharge == maxSpecialCharge)
        {
            targeting = true;
            Time.timeScale = slowdownTime;
            AddCharge(-maxSpecialCharge);
        }
    }

    private void OnSpecialMoveCancelled(InputAction.CallbackContext context)
    {
        targeting = false;
        Time.timeScale = 1f;
    }
}
