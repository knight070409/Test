using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Settings")]
    [SerializeField] private float timeLimit = 120f; 

    public float TimeRemaining { get; private set; }
    public int TotalCubes { get; private set; }
    public int CollectedCubes { get; private set; }
    public bool IsGameActive { get; private set; } = false;

    private static bool isFirstStart = true;

    public event Action<float> OnTimerUpdated;
    public event Action<int, int> OnCubeCollected;
    public event Action<GameOverReason> OnGameOver;
    public event Action OnGameWon;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        TotalCubes = FindObjectsByType<CollectibleCube>(FindObjectsSortMode.None).Length;
        CollectedCubes = 0;
        TimeRemaining = timeLimit;

        if(!isFirstStart) StartGame();
    }

    private void Update()
    {
        if (!IsGameActive) return;

        TimeRemaining -= Time.deltaTime;
        OnTimerUpdated?.Invoke(TimeRemaining);

        if (TimeRemaining <= 0f)
            TriggerGameOver(GameOverReason.TimeUp);
    }

    public void StartGame()
    {
        isFirstStart = false;
        IsGameActive = true;
        OnTimerUpdated?.Invoke(TimeRemaining);
    }

    public void RegisterCubeCollected()
    {
        if (!IsGameActive) return;
        CollectedCubes++;
        OnCubeCollected?.Invoke(CollectedCubes, TotalCubes);

        if (CollectedCubes >= TotalCubes) TriggerWin();
    }

    public void TriggerGameOver(GameOverReason reason)
    {
        if (!IsGameActive) return;
        IsGameActive = false;
        OnGameOver?.Invoke(reason);
    }

    private void TriggerWin()
    {
        IsGameActive = false;
        OnGameWon?.Invoke();
    }

    public void RestartGame() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    public void QuitGame() => Application.Quit();
}

public enum GameOverReason { TimeUp, Freefall }