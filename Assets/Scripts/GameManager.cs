
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Kill Count")]
    public int killCount = 0;
    public TextMeshProUGUI killCountText;

    [Header("High Score")]
    public int highScore = 0;

    private const string HIGH_SCORE_KEY = "ARGameHighScore";

    private void Start()
    {
        // Load saved high score
        highScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);

        // Start a new gameplay session
        killCount = 0;

        UpdateKillCountUI();
    }

    public void AddKill()
    {
        killCount++;

        // Check whether a new high score is achieved
        if (killCount > highScore)
        {
            highScore = killCount;

            // Save high score
            PlayerPrefs.SetInt(HIGH_SCORE_KEY, highScore);
            PlayerPrefs.Save();
        }

        UpdateKillCountUI();
    }

    private void UpdateKillCountUI()
    {
        if (killCountText != null)
        {
            killCountText.text = "Kills: " + killCount;
        }
    }
}
