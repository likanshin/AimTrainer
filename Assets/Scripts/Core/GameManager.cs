using UnityEngine;
using System;

public enum GameState
{
    Menu,
    Playing,
    Paused,
    GameOver
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState CurrentState { get; private set; } = GameState.Menu;

    public event Action<GameState> OnGameStateChanged;
    public event Action OnGameStart;
    public event Action OnGameOver;

    [Header("Game Settings")]
    public float gameDuration = 60f;

    private DifficultyConfig currentDifficulty;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        SetGameState(GameState.Menu);
    }

    public void SetDifficulty(DifficultyConfig difficulty)
    {
        currentDifficulty = difficulty;
    }

    public DifficultyConfig GetCurrentDifficulty()
    {
        return currentDifficulty;
    }

    public void StartGame()
    {
        SetGameState(GameState.Playing);
        OnGameStart?.Invoke();
    }

    public void PauseGame()
    {
        if (CurrentState == GameState.Playing)
        {
            SetGameState(GameState.Paused);
            Time.timeScale = 0f;
        }
    }

    public void ResumeGame()
    {
        if (CurrentState == GameState.Paused)
        {
            SetGameState(GameState.Playing);
            Time.timeScale = 1f;
        }
    }

    public void EndGame()
    {
        SetGameState(GameState.GameOver);
        OnGameOver?.Invoke();
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SetGameState(GameState.Menu);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void SetGameState(GameState newState)
    {
        CurrentState = newState;
        OnGameStateChanged?.Invoke(newState);
    }
}
