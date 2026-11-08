
using System.Collections;
using UnityEngine;

public class SpawnScript : MonoBehaviour
{
    [Header("Spawn Settings")]
    public Transform[] spawnPoints;
    public GameObject[] enemies;

    public float spawnInterval = 4f;
    public int enemiesPerWave = 3;

    private void Start()
    {
        StartCoroutine(StartSpawning());
    }

    IEnumerator StartSpawning()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            SpawnEnemies();
        }
    }

    void SpawnEnemies()
    {
        if (spawnPoints.Length == 0 || enemies.Length == 0)
        {
            Debug.LogWarning("Please assign spawn points and enemies!");
            return;
        }

        int spawnCount = Mathf.Min(
            enemiesPerWave,
            spawnPoints.Length
        );

        for (int i = 0; i < spawnCount; i++)
        {
            int randomEnemy = Random.Range(0, enemies.Length);

            GameObject enemyPrefab = enemies[randomEnemy];

            Transform spawnPoint = spawnPoints[i];

            Instantiate(
                enemyPrefab,
                spawnPoint.position,
                spawnPoint.rotation
            );
        }

        Debug.Log("Enemy wave spawned!");
    }
}
