using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float maxHealth = 20f;
    [SerializeField] private float movementSpeed = 2;
    [SerializeField] private InputActionReference movementActionsReference;

    private Rigidbody2D rb;
    private Vector2 movementInput;
    private SpriteRenderer sprite;
    private float currentHealth;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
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
    }

    private void OnDisable()
    {
        movementActionsReference.action.performed -= OnMovePerformed;
        movementActionsReference.action.canceled -= OnMoveCanceled;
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
}
