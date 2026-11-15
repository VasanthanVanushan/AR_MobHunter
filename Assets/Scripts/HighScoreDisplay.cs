
using UnityEngine;
using TMPro;

public class HighScoreDisplay : MonoBehaviour
{
    public TextMeshProUGUI highScoreText;

    private const string HIGH_SCORE_KEY = "ARGameHighScore";

    private void Start()
    {
        int savedHighScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);

        highScoreText.text = "High Score: " + savedHighScore;
    }
}
