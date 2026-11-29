using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Gameplay Settings")]
    [SerializeField] private int startingLives = 3;
    [SerializeField] private int pointsPerCoin = 10;

    [Header("UI References")]
    [SerializeField] private Text scoreText;
    [SerializeField] private Text highScoreText;
    [SerializeField] private Text livesText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Text finalScoreText;

    private const string HighScoreKey = "CoinCatcher_HighScore";

    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public int Lives { get; private set; }
    public bool IsGameOver { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        Score = 0;
        Lives = startingLives;
        IsGameOver = false;
        HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateUI();
    }

    private void Update()
    {
        if (!IsGameOver) return;

        var keyboard = Keyboard.current;
        if (keyboard != null && (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame || keyboard.rKey.wasPressedThisFrame))
        {
            RestartGame();
        }
    }

    public void AddScore()
    {
        if (IsGameOver) return;

        Score += pointsPerCoin;
        if (Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt(HighScoreKey, HighScore);
            PlayerPrefs.Save();
        }
        UpdateUI();
    }

    public void LoseLife()
    {
        if (IsGameOver) return;

        Lives = Mathf.Max(0, Lives - 1);
        UpdateUI();

        if (Lives <= 0)
        {
            TriggerGameOver();
        }
    }

    private void TriggerGameOver()
    {
        IsGameOver = true;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (finalScoreText != null)
        {
            finalScoreText.text = $"Final Score: {Score}\nHigh Score: {HighScore}";
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void UpdateUI()
    {
        if (scoreText != null) scoreText.text = $"Score: {Score}";
        if (highScoreText != null) highScoreText.text = $"Best: {HighScore}";
        if (livesText != null) livesText.text = $"Lives: {Lives}";
    }
}
