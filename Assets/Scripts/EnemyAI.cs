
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

    private void Start()
    {
        // Find the Player (AR Camera)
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
        if (player == null || hasAttacked)
            return;

        if (playerHealth != null && playerHealth.IsGameOver)
            return;

        MoveTowardsPlayer();
    }

    private void MoveTowardsPlayer()
    {
        // Get direction towards player
        Vector3 direction = player.position - transform.position;

        // Prevent vertical movement
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            // Rotate towards player
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                5f * Time.deltaTime
            );

            // Move towards player
            transform.position +=
                direction.normalized * moveSpeed * Time.deltaTime;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasAttacked)
            return;

        PlayerHealth health =
            other.GetComponentInParent<PlayerHealth>();

        if (health != null)
        {
            hasAttacked = true;

            health.TakeDamage(damage);

            Debug.Log("Enemy collided with Player! Damage: " + damage);

            // Destroy enemy after attacking
            Destroy(gameObject);
        }
    }
}
