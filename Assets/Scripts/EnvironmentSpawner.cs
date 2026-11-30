
using UnityEngine;

public class EnvironmentSpawner : MonoBehaviour
{
    [Header("Tree Prefabs")]
    public GameObject[] treePrefabs;

    [Header("Spawn Settings")]
    public int treeCount = 100;

    [Header("Spawn Area - X")]
    public float minX = -50f;
    public float maxX = 50f;

    [Header("Spawn Area - Z")]
    public float minZ = -50f;
    public float maxZ = 50f;

    [Header("Tree Spacing")]
    public float minDistance = 8f;

    [Header("Player Safe Zone")]
    public Vector3 playerSpawnPosition = Vector3.zero;
    public float safeZoneRadius = 10f;

    [Header("Position")]
    public float spawnY = 0f;

    private void Start()
    {
        SpawnTrees();
    }

    public void SpawnTrees()
    {
        if (treePrefabs == null || treePrefabs.Length == 0)
        {
            Debug.LogError("Please assign tree prefabs!");
            return;
        }

        int spawnedCount = 0;
        int attempts = 0;
        int maxAttempts = treeCount * 100;

        while (spawnedCount < treeCount && attempts < maxAttempts)
        {
            attempts++;

            float randomX = Random.Range(minX, maxX);
            float randomZ = Random.Range(minZ, maxZ);

            Vector3 spawnPosition = new Vector3(
                randomX,
                spawnY,
                randomZ
            );

            // Check player safe zone
            float distanceFromPlayer = Vector2.Distance(
                new Vector2(spawnPosition.x, spawnPosition.z),
                new Vector2(playerSpawnPosition.x, playerSpawnPosition.z)
            );

            if (distanceFromPlayer < safeZoneRadius)
                continue;

            // Check distance from other trees
            bool tooClose = false;

            foreach (Transform child in transform)
            {
                if (Vector3.Distance(spawnPosition, child.position) < minDistance)
                {
                    tooClose = true;
                    break;
                }
            }

            if (tooClose)
                continue;

            // Select random tree prefab
            int randomIndex = Random.Range(0, treePrefabs.Length);

            GameObject selectedTree = treePrefabs[randomIndex];

            GameObject spawnedTree = Instantiate(
                selectedTree,
                spawnPosition,
                Quaternion.Euler(0, Random.Range(0f, 360f), 0),
                transform
            );

            spawnedTree.name = selectedTree.name + "_" + spawnedCount;

            spawnedCount++;
        }

        Debug.Log("Trees Spawned: " + spawnedCount);
    }
}
