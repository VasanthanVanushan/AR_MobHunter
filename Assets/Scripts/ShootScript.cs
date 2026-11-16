using UnityEngine;

public class ShootScript : MonoBehaviour
{
    public GameObject arCamera;
    public GameObject bulletPrefab;

    [Header("Bullet Settings")]
    public float bulletSpawnDistance = 0.5f;

    public void Shoot()
    {
        Vector3 spawnPosition = arCamera.transform.position +
                                arCamera.transform.forward * bulletSpawnDistance;

        GameObject bullet = Instantiate(
            bulletPrefab,
            spawnPosition,
            arCamera.transform.rotation,
            transform
        );
    }


}
