using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemyBehaviour enemyPrefab;
    [SerializeField] private int enemiesInWave = 2;

    [SerializeField] private float spawnTimer = 2f;
    private float currentTimer = 0.0f;
    private int wavesCounter = 0;
    [SerializeField] private int increaseEnemyAfterWaves = 2;
    private GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        SpawnEnemies(enemiesInWave);
    }

    // Update is called once per frame
    void Update()
    {
        currentTimer += Time.deltaTime;

        if (currentTimer >= spawnTimer)
        {
            SpawnEnemies(enemiesInWave);
            currentTimer = 0f;
            wavesCounter++;
            if (wavesCounter > increaseEnemyAfterWaves)
                enemiesInWave++;
        }
    }

    private void SpawnEnemies(int numberOfEnemies)
    {
        for (int i = 0; i < numberOfEnemies; i++)
        {
            Vector3 spawnPosition = NewEnemyPosition();
            EnemyBehaviour enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            enemy.SetTarget(player);
        }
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
