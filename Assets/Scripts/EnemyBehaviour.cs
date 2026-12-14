using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 3f;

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
        if (target) {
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
        Destroy(this.gameObject);
    }
}
