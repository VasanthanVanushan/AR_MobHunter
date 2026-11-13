
using TMPro;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Player Health")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Health UI")]
    public TextMeshProUGUI healthText;

    [Header("Game Over")]
    public GameObject gameOverUI;

    private bool isGameOver = false;

    public bool IsGameOver => isGameOver;


     [Header("MedKit Settings")]
    public int medKitHealth = 50;

    private void Start()
    {
        currentHealth = maxHealth;

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(false);
        }

        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        if (isGameOver)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        Debug.Log("Player HP: " + currentHealth);

        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            GameOver();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("MedKit"))
        {
            CollectMedKit(other.gameObject);
        }
    }


    private void CollectMedKit(GameObject medKit)
    {
        // Cannot collect MedKit if HP is already full
        if (currentHealth >= maxHealth)
            return;

        // Increase HP by 50, but never exceed maximum HP
        currentHealth = Mathf.Min(currentHealth + medKitHealth, maxHealth);

        Debug.Log("MedKit Collected! Player HP: " + currentHealth);

        UpdateHealthUI();

        // Destroy collected MedKit
        Destroy(medKit);
    }


    private void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = "HP: " + currentHealth;
        }
    }

    private void GameOver()
    {
        isGameOver = true;

        Debug.Log("GAME OVER!");

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
        }

        Time.timeScale = 0f;
    }
}
