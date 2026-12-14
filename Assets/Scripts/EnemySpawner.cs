using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemyBehaviour enemyPrefab;
    private GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        Vector3 spawnPosition = NewEnemyPosition();
        EnemyBehaviour enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        enemy.SetTarget(player);

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private Vector3 NewEnemyPosition()
    {
        Vector3 position = Vector3.zero;
        float x, y;
        int spawnSide = Random.Range(0, 4);
        switch (spawnSide)
        {
            case 0:
                y = 6f;
                x = Random.Range(-10f, 10f);
                break;
            case 1:
                y = -6f;
                x = Random.Range(-10f, 10f);
                break;
            case 2:
                x = 10f;
                y = Random.Range(-6f, 6f);
                break;
            case 3:
                x = -10f;
                y = Random.Range(-6f, 6f);
                break;
            default:
                x = -10f;
                y = Random.Range(-6f, 6f);
                break;
        }

        position.x = x;
        position.y = y;
            
        return position;
    }
}
