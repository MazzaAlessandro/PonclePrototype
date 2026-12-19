using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 3f;
    [SerializeField] private float damage = 1f;
    [SerializeField] private float damageCooldown = 0.5f;
    [SerializeField] private float deathDelay = 0.25f;

    [SerializeField] private int chargeGiven = 1;
    [SerializeField] private int pointsGiven = 10;

    [SerializeField] private GameObject bloodstain;

    private float damageTimer = 0f;
    private bool dead = false;

    
    private GameObject target;
    private SpriteRenderer sprite;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (target && !dead) {
            transform.position = Vector3.MoveTowards(transform.position, target.transform.position, movementSpeed * Time.deltaTime);
            if (transform.position.x > target.transform.position.x)
                sprite.flipX = true;
            else
                sprite.flipX = false;
        }
    }

    public void SetTarget(GameObject newTarget)
    {
        target = newTarget;
    }

    public void Death()
    {
        dead = true;
        sprite.color = Color.yellow;
        GetComponent<BoxCollider2D>().enabled = false;
        PointsSystem.instance.AddPoints(pointsGiven);
        GameObject bloodstainInstance = Instantiate(bloodstain, this.transform.position, Quaternion.identity);
        bloodstainInstance.transform.SetParent(null);
        Destroy(this.gameObject, deathDelay);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();
            if (player)
            {
                if (player.IsAttacking())
                {
                    player.AddCharge(chargeGiven);
                    Death();
                }
                else
                {
                    damageTimer -= Time.deltaTime;

                    if (damageTimer <= 0)
                    {
                        player.TakeDamage(damage);
                        damageTimer = damageCooldown;
                    }
                }
            }
            
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            damageTimer = 0f;
        }
    }

}
