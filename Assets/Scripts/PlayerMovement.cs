using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float maxHealth = 20f;
    [SerializeField] private float movementSpeed = 2;
    [SerializeField] private float dashSpeed = 8;
    [SerializeField] private float slowdownTime = 0.1f;
    [SerializeField] private float multiAttackCost = 20f;
    [SerializeField] private float attackEndlag = 0.1f;

    [SerializeField] private InputActionReference movementActionsReference;
    [SerializeField] private InputActionReference attackActionReference;
    [SerializeField] private InputActionReference specialAttackActionReference;

    [SerializeField] private Bar healthbar;
    [SerializeField] private Bar specialAttackBar;

    [SerializeField] private GameObject attackRange;
    private Transform crosshair;
    private Rigidbody2D rb;

    private Vector2 movementInput;
    private Vector2 dashTarget;
    private List<Vector2> attackTargets = new List<Vector2>();

    private SpriteRenderer sprite;

    private float currentHealth;
    private float currentSpecialCharge = 0f;
    private float maxSpecialCharge = 100f; 

    private bool isAttacking = false;
    private bool canMove = true;
    private bool targeting = false;
    private bool endingDash = false;

    public bool IsAttacking()
    {
        return isAttacking;
    }
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        crosshair = attackRange.transform.GetChild(0);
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

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        float zRotation = Mathf.Atan2(transform.position.y - mousePos.y, transform.position.x - mousePos.x) * Mathf.Rad2Deg;
        attackRange.transform.eulerAngles = new Vector3(0, 0, zRotation);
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
        canMove = false;
        sprite.color = Color.red;

        PointsSystem.instance.DeathScreen();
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
        else if(currentHealth > 0)
        {
            transform.position = Vector2.MoveTowards(transform.position, dashTarget, dashSpeed * Time.fixedDeltaTime);

            if(Vector3.Distance(transform.position, new Vector3(dashTarget.x, dashTarget.y, 0)) < 0.05 && !endingDash){
                endingDash = true;
                StartCoroutine(DashEnd());
            }
        }
    }

    private IEnumerator DashEnd()
    {
        yield return new WaitForSeconds(attackEndlag);
        if (attackTargets.Count > 0) 
            attackTargets.RemoveAt(0);
        if (attackTargets.Count == 0)
        {
            PointsSystem.instance.ResetMultiplier();
            isAttacking = false;
            canMove = true;
        }
        else
        {
            PointsSystem.instance.IncreaseMultiplier();
            PerformAttack();
        }
        endingDash = false;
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
        if (!isAttacking && canMove)
        {
            Vector2 targetPos = new Vector2(crosshair.position.x, crosshair.position.y);
            if (targeting)
            {
                if (currentSpecialCharge >= multiAttackCost)
                {
                    AddCharge(-multiAttackCost);
                    attackRange.transform.position = targetPos;
                    attackTargets.Add(targetPos);
                }

            }
            else
            {
                attackTargets.Add(targetPos);
                PerformAttack();
            }
        }
    }

    private void PerformAttack()
    {
        if (attackTargets.Count > 0)
        {
            dashTarget = attackTargets[0];
            isAttacking = true;
            canMove = false;

            if (dashTarget.x < transform.position.x)
                sprite.flipX = true;
        }
    }

    

    private void OnAttackCancelled(InputAction.CallbackContext context)
    {
        //isAttacking = false;
    }

    private void OnSpecialMovePerformed(InputAction.CallbackContext context)
    {
        if (currentSpecialCharge == maxSpecialCharge)
        {
            attackRange.GetComponent<SpriteRenderer>().enabled = true;
            targeting = true;
            Time.timeScale = slowdownTime;
        }
    }

    private void OnSpecialMoveCancelled(InputAction.CallbackContext context)
    {
        attackRange.GetComponent<SpriteRenderer>().enabled = false;
        targeting = false;
        Time.timeScale = 1f;
        attackRange.transform.localPosition = Vector3.zero;
        PerformAttack();
    }
}
