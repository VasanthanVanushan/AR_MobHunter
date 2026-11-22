
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 1.5f;

    [Header("Attack")]
    public int damage = 25;

    private Transform player;
    private PlayerHealth playerHealth;

    private bool hasAttacked = false;
    private bool isDead = false;

    private void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;

            playerHealth =
                playerObject.GetComponent<PlayerHealth>();
        }
        else
        {
            Debug.LogError("Player not found!");
        }
    }

    private void Update()
    {
        if (isDead || player == null || hasAttacked)
            return;

        if (playerHealth != null && playerHealth.IsGameOver)
            return;

        MoveTowardsPlayer();
    }

    private void MoveTowardsPlayer()
    {
        Vector3 direction = player.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                5f * Time.deltaTime
            );

            transform.position +=
                direction.normalized * moveSpeed * Time.deltaTime;
        }
    }

    public void StopMovement()
    {
        isDead = true;
        enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isDead || hasAttacked)
            return;

        PlayerHealth health =
            other.GetComponentInParent<PlayerHealth>();

        if (health != null)
        {
            hasAttacked = true;

            health.TakeDamage(damage);

            Debug.Log("Enemy collided with Player!");

            Destroy(gameObject);
        }
    }
}
