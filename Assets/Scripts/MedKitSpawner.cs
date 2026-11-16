
using System.Collections;
using UnityEngine;

public class MedKitSpawner : MonoBehaviour
{
    [Header("AR Camera")]
    public Transform arCamera;

    [Header("MedKit Settings")]
    public GameObject medKitPrefab;

    [Header("Spawn Interval")]
    public float minSpawnInterval = 30f;
    public float maxSpawnInterval = 50f;

    [Header("Spawn Distance")]
    public float minSpawnDistance = 5f;
    public float maxSpawnDistance = 10f;

    [Header("Spawn Height")]
    public float heightOffset = -1f;

    private void Start()
    {
        // Automatically find AR Camera
        if (arCamera == null && Camera.main != null)
        {
            arCamera = Camera.main.transform;
        }

        if (arCamera == null || medKitPrefab == null)
        {
            Debug.LogError("Assign AR Camera and MedKit Prefab!");
            return;
        }

        StartCoroutine(SpawnMedKits());
    }

    IEnumerator SpawnMedKits()
    {
        // Spawn first MedKit immediately
        SpawnMedKit();

        while (true)
        {
            // Wait for a random duration
            float waitTime = Random.Range(
                minSpawnInterval,
                maxSpawnInterval
            );

            yield return new WaitForSeconds(waitTime);

            SpawnMedKit();
        }
    }

    void SpawnMedKit()
    {
        if (arCamera == null || medKitPrefab == null)
            return;

        // Random direction around the player (360 degrees)
        float randomAngle = Random.Range(0f, 360f);

        float distance = Random.Range(
            minSpawnDistance,
            maxSpawnDistance
        );

        Vector3 forward = Vector3.ProjectOnPlane(
            arCamera.forward,
            Vector3.up
        ).normalized;

        Vector3 direction = Quaternion.Euler(
            0f,
            randomAngle,
            0f
        ) * forward;

        // Calculate spawn position
        Vector3 spawnPosition =
            arCamera.position +
            direction * distance +
            Vector3.up * heightOffset;

        // Spawn MedKit
        GameObject medKit = Instantiate(
            medKitPrefab,
            spawnPosition,
            Quaternion.identity,
            transform
        );

        Debug.Log("MedKit Spawned at: " + spawnPosition);
    }
}
