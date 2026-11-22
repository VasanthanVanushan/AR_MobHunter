
using UnityEngine;

public class ShootScript : MonoBehaviour
{
    public GameObject arCamera;

    [Header("Bullet Settings")]
    public GameObject bulletPrefab;
    public float bulletSpawnDistance = 0.5f;

    public void Shoot()
    {
        Vector3 startPosition = arCamera.transform.position +
                                arCamera.transform.forward * bulletSpawnDistance;

        Instantiate(
            bulletPrefab,
            startPosition,
            arCamera.transform.rotation
        );
    }
}
