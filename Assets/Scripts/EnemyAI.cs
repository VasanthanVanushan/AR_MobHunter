
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 1.5f;

    [Header("Attack")]
    public int damage = 25;

    [Header("Bird Sound Settings")]
    public float soundDistance = 5f;

    private Transform player;
    private PlayerHealth playerHealth;

    private bool hasAttacked = false;
    private bool isDead = false;

    private bool isBirdSoundPlaying = false;

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;

            playerHealth = playerObject.GetComponent<PlayerHealth>();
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
        {
            StopBirdAudio();
            return;
        }

        CheckBirdSoundDistance();

        MoveTowardsPlayer();
    }

     private void CheckBirdSoundDistance()
    {
        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= soundDistance)
        {
            if (!isBirdSoundPlaying)
            {
                AudioManager.Instance.PlayBirdSound();
                isBirdSoundPlaying = true;
            }
        }
        else
        {
            StopBirdAudio();
        }
    }

    private void StopBirdAudio()
    {
        if (isBirdSoundPlaying)
        {
            AudioManager.Instance.StopBirdSound();
            isBirdSoundPlaying = false;
        }
    }

    private void MoveTowardsPlayer()
    {
        Vector3 direction = player.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(transform.rotation,targetRotation,5f * Time.deltaTime);

            transform.position += direction.normalized * moveSpeed * Time.deltaTime;
        }
    }

    public void StopMovement()
    {
        isDead = true;
        StopBirdAudio();
        enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isDead || hasAttacked)
            return;

        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();

        if (health != null)
        {
            hasAttacked = true;

            StopBirdAudio();

            health.TakeDamage(damage);

            Debug.Log("Enemy collided with Player!");

            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        StopBirdAudio();
    }
}
