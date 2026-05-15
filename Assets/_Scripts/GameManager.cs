using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Scoring")]
    public TextMeshProUGUI killCountText; // In-game UI
    private int killCount = 0;

    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI endScoreText; // Score on game over screen
    public TextMeshProUGUI endHighScoreText; // Highscore on game over screen

    private const string HighScoreKey = "HighScore"; // PlayerPrefs key

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        UpdateKillUI();
    }

    public void AddKill()
    {
        killCount++;
        UpdateKillUI();
    }

    private void UpdateKillUI()
    {
        if (killCountText != null)
            killCountText.text = "KILLS: " + killCount;
    }

    public void TriggerGameOver()
    {
        if (gameOverPanel != null)
        {
            Time.timeScale = 0; // Pause game

            gameOverPanel.SetActive(true);

            // Handle High Score
            int currentHighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
            if (killCount > currentHighScore)
            {
                PlayerPrefs.SetInt(HighScoreKey, killCount);
                PlayerPrefs.Save();
                currentHighScore = killCount; // Update the display value
            }

            // Update End Screens Texts
            if (endScoreText != null) endScoreText.text = "SCORE: " + killCount;
            if (endHighScoreText != null) endHighScoreText.text = "HIGHSCORE: " + currentHighScore;
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1; // Resume time
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}