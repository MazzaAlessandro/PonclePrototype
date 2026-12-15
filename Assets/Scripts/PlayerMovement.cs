using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float maxHealth = 20f;
    [SerializeField] private float movementSpeed = 2;
    [SerializeField] private float slowdownTime = 0.1f;

    [SerializeField] private InputActionReference movementActionsReference;
    [SerializeField] private InputActionReference attackActionReference;
    [SerializeField] private InputActionReference specialAttackActionReference;

    [SerializeField] private Bar healthbar;
    [SerializeField] private Bar specialAttackBar;

    private Rigidbody2D rb;
    private Vector2 movementInput;
    private SpriteRenderer sprite;
    private float currentHealth;
    private float currentSpecialCharge = 0f;
    private float maxSpecialCharge = 100f;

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
            currentSpecialCharge += Time.deltaTime;
            if (currentSpecialCharge > maxSpecialCharge)
                currentSpecialCharge = maxSpecialCharge;

            specialAttackBar.SetCurrentValue(currentSpecialCharge);
        }
        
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
        rb.MovePosition(rb.position + movementInput.normalized * movementSpeed * Time.fixedDeltaTime);
        if (movementInput.x < 0)
            sprite.flipX = true;
        else if (movementInput.x > 0)
            sprite.flipX = false;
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
        Time.timeScale = slowdownTime;
    }

    private void OnSpecialMoveCancelled(InputAction.CallbackContext context)
    {
        Time.timeScale = 1f;
    }
}
