using UnityEngine;
using System.Collections;


public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    public int minEnemiesPerBatch = 4;
    public int maxEnemiesPerBatch = 8;

    public float minSpawnInterval = 3f;
    public float maxSpawnInterval = 5f;

    public float spawnRadius = 2f;


    void Start()
    {
        StartCoroutine(SpawnEnemies());
    }

    private IEnumerator SpawnEnemies()
    {
        while (true)
        {
            float interval = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(interval);

            if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameManager.Gamestate.Playing) continue; // Only spawn enemies if the game is in the playing state

            int enemiesBatchSize = Random.Range(minEnemiesPerBatch, maxEnemiesPerBatch );
            for(int i = 0; i< enemiesBatchSize; i++)
            {
                Vector2 spawnOffset = Random.insideUnitCircle * spawnRadius;
                Vector2 spawnPosition = (Vector2)transform.position + spawnOffset;

                Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            }
        }
    }

}
