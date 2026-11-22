
using UnityEngine;

public class EnemyHitEffect : MonoBehaviour
{
    [Header("Fall Settings")]
    public float downwardForce = 8f;
    public float forwardForce = 2f;
    public float rotationForce = 5f;
    public float destroyDelay = 3f;

    private Rigidbody rb;
    private bool isHit = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    public bool Hit()
    {
        // Prevent multiple hits from registering as multiple kills
        if (isHit)
            return false;

        isHit = true;

        // Stop Enemy AI
        EnemyAI enemyAI = GetComponent<EnemyAI>();

        if (enemyAI != null)
        {
            enemyAI.StopMovement();
        }

        // Stop animation
        Animator animator = GetComponent<Animator>();

        if (animator != null)
        {
            animator.enabled = false;
        }

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;

            rb.constraints = RigidbodyConstraints.None;
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.AddForce(
                Vector3.down * downwardForce,
                ForceMode.Impulse
            );

            rb.AddForce(
                transform.forward * forwardForce,
                ForceMode.Impulse
            );

            Vector3 randomTorque = new Vector3(
                Random.Range(-1f, 1f),
                Random.Range(-1f, 1f),
                Random.Range(-1f, 1f)
            );

            rb.AddTorque(
                randomTorque * rotationForce,
                ForceMode.Impulse
            );
        }

        Destroy(gameObject, destroyDelay);

        // Confirm that this enemy was successfully hit for the first time
        return true;
    }
}
