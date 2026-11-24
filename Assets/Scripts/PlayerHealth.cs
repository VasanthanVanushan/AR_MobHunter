using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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

    [Header("Screen Effects")]
    public Image bloodScreen;
    public float fadeInDuration = 0.2f;
    public float fadeOutDuration = 0.8f;
    private Coroutine currentEffect;

    private void Start()
    {
        currentHealth = maxHealth;

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(false);
        }

        SetOverlayAlpha(bloodScreen, 0);

        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        if (isGameOver)
            return;

        AudioManager.Instance.PlayPlayerHurtSound();

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        Debug.Log("Player HP: " + currentHealth);

        UpdateHealthUI();

        PlayScreenEffect(bloodScreen);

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

        AudioManager.Instance.PlayHealUpSound();

        Debug.Log("MedKit Collected! Player HP: " + currentHealth);

        UpdateHealthUI();

        // Destroy collected MedKit
        Destroy(medKit);
    }

    private void PlayScreenEffect(Image screen)
    {
        if (screen == null)
            return;

        if (currentEffect != null)
            StopCoroutine(currentEffect);

        currentEffect = StartCoroutine(FadeEffect(screen));
    }


     private IEnumerator FadeEffect(Image screen)
    {
        Color color = screen.color;

        // Fade IN
        float timer = 0f;

        while (timer < fadeInDuration)
        {
            timer += Time.unscaledDeltaTime;

            color.a = Mathf.Lerp(
                0f,
                0.45f,
                timer / fadeInDuration
            );

            screen.color = color;
            yield return null;
        }

        color.a = 0.45f;
        screen.color = color;

        // Fade OUT
        timer = 0f;

        while (timer < fadeOutDuration)
        {
            timer += Time.unscaledDeltaTime;

            color.a = Mathf.Lerp(
                0.45f,
                0f,
                timer / fadeOutDuration
            );

            screen.color = color;
            yield return null;
        }

        color.a = 0f;
        screen.color = color;

        currentEffect = null;
    }

    private void SetOverlayAlpha(Image screen, float alpha)
    {
        if (screen == null)
            return;

        Color color = screen.color;
        color.a = alpha;
        screen.color = color;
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

        AudioManager.Instance.PlayGameOverSound();

        Debug.Log("GAME OVER!");

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
        }

        Time.timeScale = 0f;
    }
}
