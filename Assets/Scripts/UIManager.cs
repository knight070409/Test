using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text cubeCountText;

    [Header("Panels")]
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject winPanel;

    [Header("Game Over Details")]
    [SerializeField] private TMP_Text gameOverReasonText;

    private void OnDestroy()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnTimerUpdated -= UpdateTimer;
        GameManager.Instance.OnCubeCollected -= UpdateCubeCount;
        GameManager.Instance.OnGameOver -= ShowGameOver;
        GameManager.Instance.OnGameWon -= ShowWin;
    }

    private void Start()
    {
        GameManager.Instance.OnTimerUpdated += UpdateTimer;
        GameManager.Instance.OnCubeCollected += UpdateCubeCount;
        GameManager.Instance.OnGameOver += ShowGameOver;
        GameManager.Instance.OnGameWon += ShowWin;

        if (GameManager.Instance != null && GameManager.Instance.IsGameActive)
        {
            startPanel.SetActive(false);
        }
        else
        {
            startPanel.SetActive(true);
        }

        gameOverPanel?.SetActive(false);
        winPanel?.SetActive(false);
        UpdateCubeCount(0, GameManager.Instance?.TotalCubes ?? 0);
        UpdateTimer(GameManager.Instance.TimeRemaining);
    }

    private void UpdateTimer(float seconds)
    {
        if (timerText == null) return;
        int m = Mathf.FloorToInt(seconds / 60f);
        int s = Mathf.FloorToInt(seconds % 60f);
        timerText.text = $"{m:00}:{s:00}";
        timerText.color = seconds < 30f ? Color.red : Color.white;
    }

    private void UpdateCubeCount(int collected, int total)
    {
        if (cubeCountText != null)
            cubeCountText.text = $"Cubes: {collected} / {total}";
    }

    private void ShowGameOver(GameOverReason reason)
    {
        gameOverPanel?.SetActive(true);
        if (gameOverReasonText != null)
            gameOverReasonText.text = reason == GameOverReason.Freefall
                ? "You fell into the void!"
                : "Time's up!";
    }

    private void ShowWin() => winPanel?.SetActive(true);

    public void OnRestartButton() => GameManager.Instance?.RestartGame();
    public void OnQuitButton() => GameManager.Instance?.QuitGame();

    public void OnStartButton()
    {
        startPanel.SetActive(false);
        GameManager.Instance?.StartGame();
    }
}