
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Background Music")]
    public AudioClip menuBGM;
    public AudioClip gameplayBGM;

    [Header("Sound Effects")]
    public AudioClip shootSound;
    public AudioClip enemyHitSound;
    public AudioClip birdSound;
    public AudioClip healUpSound;

    public AudioClip playerHurtSound;
    public AudioClip gameOverSound;

    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;
    public AudioSource birdSource;

    private bool isGameOver = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        PlaySceneBGM(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isGameOver = false;
        StopBirdSound();
        PlaySceneBGM(scene.buildIndex);
    }

    private void PlaySceneBGM(int sceneIndex)
    {
        AudioClip newClip = null;

        if (sceneIndex == 0)
            newClip = menuBGM;
        else if (sceneIndex == 1)
            newClip = gameplayBGM;

        if (bgmSource.clip == newClip)
            return;

        bgmSource.Stop();
        bgmSource.clip = newClip;

        if (newClip != null)
        {
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }

    // Shoot button
    public void PlayShootSound()
    {
        PlaySFX(shootSound);
    }

    // Bullet hits enemy
    public void PlayEnemyHitSound()
    {
        PlaySFX(enemyHitSound);
    }

    // Enemy comes near player
    public void PlayBirdSound()
    {
        if (!isGameOver && !birdSource.isPlaying && birdSound != null)
        {
            birdSource.clip = birdSound;
            birdSource.loop = true;
            birdSource.Play();
        }
    }

    // Enemy moves away from player
    public void StopBirdSound()
    {
        if (birdSource != null)
            birdSource.Stop();
    }

    // Enemy hits player
    public void PlayPlayerHurtSound()
    {
        if (!isGameOver)
            PlaySFX(playerHurtSound);
    }

    public void PlayHealUpSound()
    {
        PlaySFX(healUpSound);
    }

    // Game over
    public void PlayGameOverSound()
    {
        if (isGameOver)
            return;

        isGameOver = true;
        StopBirdSound();
        PlaySFX(gameOverSound);
    }

    private void PlaySFX(AudioClip clip)
    {
        if (clip != null)
            sfxSource.PlayOneShot(clip);
    }
}
