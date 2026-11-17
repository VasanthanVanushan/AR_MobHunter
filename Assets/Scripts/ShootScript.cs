
using UnityEngine;

public class ShootScript : MonoBehaviour
{
    public GameObject arCamera;

    [Header("Bullet Settings")]
    public float bulletSpawnDistance = 0.5f;
    public float shootDistance = 100f;

    [Header("Trail Effect")]
    public BulletTrailEffect trailEffect;

    public void Shoot()
    {
        Vector3 startPosition = arCamera.transform.position + arCamera.transform.forward * bulletSpawnDistance;

        Vector3 endPosition = startPosition + arCamera.transform.forward * shootDistance;

        RaycastHit hit;

        if (Physics.Raycast(arCamera.transform.position,arCamera.transform.forward,out hit,shootDistance))
        {
            endPosition = hit.point;

            if (hit.transform.name == "Enemy1(Clone)" || hit.transform.name == "Enemy2(Clone)" || hit.transform.name == "Enemy3(Clone)")
            {
                GameManager manager = FindFirstObjectByType<GameManager>();

                if (manager != null)
                {
                    manager.AddKill();
                }

                Destroy(hit.transform.gameObject);
            }
        }

        if (trailEffect != null)
        {
            trailEffect.ShowTrail(startPosition, endPosition);
        }
    }
}
