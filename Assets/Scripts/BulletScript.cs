
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    public float speed = 30f;
    public float lifeTime = 3f;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            GameManager manager = FindFirstObjectByType<GameManager>();

            if (manager != null)
            {
                manager.AddKill();
            }

            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}
