
using System.Collections;
using UnityEngine;

public class SpawnScript : MonoBehaviour
{
    [Header("AR Camera")]
    public Transform arCamera;

    [Header("Enemy Settings")]
    public GameObject[] enemies;

    [Header("Spawn Settings")]
    public float spawnInterval = 4f;
    public int enemiesPerWave = 3;

    [Header("Spawn Distance")]
    public float minSpawnDistance = 6f;
    public float maxSpawnDistance = 15f;

    [Header("Spawn Height")]
    public float minHeightOffset = -1f;
    public float maxHeightOffset = 3f;

    [Header("360 Degree Distribution")]
    public float angleVariation = 30f;

    private void Start()
    {
        // Automatically find the AR Camera if not assigned
        if (arCamera == null && Camera.main != null)
        {
            arCamera = Camera.main.transform;
        }

        if (arCamera == null)
        {
            Debug.LogError("AR Camera not assigned!");
            return;
        }

        StartCoroutine(StartSpawning());
    }

    IEnumerator StartSpawning()
    {
        SpawnEnemies();

        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            SpawnEnemies();
        }
    }

    void SpawnEnemies()
    {
        if (enemies == null || enemies.Length == 0)
        {
            Debug.LogWarning("Please assign enemy prefabs!");
            return;
        }

        if (arCamera == null)
            return;

        // Random starting angle for this wave
        float startingAngle = Random.Range(0f, 360f);

        // Distribute birds around the full 360 degrees
        float angleStep = 360f / enemiesPerWave;

        for (int i = 0; i < enemiesPerWave; i++)
        {
            // Random enemy selection
            int randomEnemy = Random.Range(0, enemies.Length);
            GameObject enemyPrefab = enemies[randomEnemy];

            // Different angle for each bird
            float angle = startingAngle + (angleStep * i) + Random.Range(-angleVariation, angleVariation);

            // Random distance for each bird
            float distance = Random.Range(minSpawnDistance,maxSpawnDistance);

            // Random height relative to the AR Camera
            float height = Random.Range(minHeightOffset,maxHeightOffset);

            // Calculate direction around the camera
            Vector3 direction = Quaternion.AngleAxis(angle,Vector3.up) * Vector3.ProjectOnPlane(arCamera.forward,Vector3.up).normalized;

            // Calculate final spawn position
            Vector3 spawnPosition =arCamera.position +direction * distance +Vector3.up * height;

            // Make the bird initially face the player
            Quaternion spawnRotation = Quaternion.LookRotation(-direction,Vector3.up);

            Instantiate(enemyPrefab,spawnPosition,spawnRotation,transform);
        }

        Debug.Log("360-degree enemy wave spawned!");
    }
}
