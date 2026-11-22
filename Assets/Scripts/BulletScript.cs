
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    [Header("Bullet Settings")]
    public float bulletSpeed = 150f;
    public float destroyTime = 3f;

    private Rigidbody rb;
    private SphereCollider bulletCollider;

    private float bulletRadius;
    private bool hasHit = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        bulletCollider = GetComponent<SphereCollider>();

        if (bulletCollider != null)
        {
            Vector3 scale = transform.lossyScale;

            bulletRadius = bulletCollider.radius *
                Mathf.Max(
                    Mathf.Abs(scale.x),
                    Mathf.Abs(scale.y),
                    Mathf.Abs(scale.z)
                );
        }
        else
        {
            bulletRadius = 0.05f;
        }
    }

    private void Start()
    {
        rb.useGravity = false;

        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;

        rb.linearVelocity = transform.forward * bulletSpeed;

        Destroy(gameObject, destroyTime);
    }

    private void FixedUpdate()
    {
        if (hasHit || rb == null)
            return;

        Vector3 movement =
            rb.linearVelocity * Time.fixedDeltaTime;

        float distance = movement.magnitude;

        if (distance <= 0f)
            return;

        Vector3 direction = movement.normalized;

        RaycastHit hit;

        // Check the entire bullet movement path
        if (Physics.SphereCast(
            transform.position,
            bulletRadius,
            direction,
            out hit,
            distance,
            Physics.AllLayers,
            QueryTriggerInteraction.Collide))
        {
            EnemyHitEffect enemyEffect =
                hit.collider.GetComponentInParent<EnemyHitEffect>();

            if (enemyEffect != null)
            {
                hasHit = true;

                bool killed = enemyEffect.Hit();

                if (killed)
                {
                    GameManager manager = FindFirstObjectByType<GameManager>();

                    if (manager != null)
                    {
                        manager.AddKill();
                    }
                }

                Destroy(gameObject);
            }
        }
    }
}
