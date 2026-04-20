using UnityEngine;

public class GameInitializer : MonoBehaviour
{
    [Header("Auto-Initialize on Start")]
    public bool autoInitialize = true;

    [Header("Difficulty Configs")]
    public DifficultyConfig easyDifficulty;
    public DifficultyConfig normalDifficulty;
    public DifficultyConfig hardDifficulty;

    void Start()
    {
        if (autoInitialize)
        {
            Initialize();
        }
    }

    public void Initialize()
    {
        EnsureSingletons();
        EnsureSoundGenerator();
        EnsureDifficultyConfigs();
        EnsureTargetLayer();
        EnsureCursorState();

        Debug.Log("GameInitializer: All systems initialized.");
    }

    void EnsureSingletons()
    {
        if (GameManager.Instance == null)
        {
            GameObject gm = new GameObject("GameManager");
            gm.AddComponent<GameManager>();
            Debug.LogWarning("GameInitializer: Auto-created GameManager");
        }

        if (ScoreManager.Instance == null)
        {
            GameObject sm = new GameObject("ScoreManager");
            sm.AddComponent<ScoreManager>();
            Debug.LogWarning("GameInitializer: Auto-created ScoreManager");
        }

        if (GameTimer.Instance == null)
        {
            GameObject gt = new GameObject("GameTimer");
            gt.AddComponent<GameTimer>();
            Debug.LogWarning("GameInitializer: Auto-created GameTimer");
        }

        if (AudioManager.Instance == null)
        {
            GameObject am = new GameObject("AudioManager");
            am.AddComponent<AudioManager>();
            Debug.LogWarning("GameInitializer: Auto-created AudioManager");
        }
    }

    void EnsureDifficultyConfigs()
    {
        if (easyDifficulty == null)
        {
            easyDifficulty = Resources.Load<DifficultyConfig>("EasyDifficulty");
        }
        if (normalDifficulty == null)
        {
            normalDifficulty = Resources.Load<DifficultyConfig>("NormalDifficulty");
        }
        if (hardDifficulty == null)
        {
            hardDifficulty = Resources.Load<DifficultyConfig>("HardDifficulty");
        }

        if (UIManager.Instance != null)
        {
            UIManager uiManager = FindFirstObjectByType<UIManager>();
            if (uiManager != null)
            {
                if (uiManager.easyDifficulty == null) uiManager.easyDifficulty = easyDifficulty;
                if (uiManager.normalDifficulty == null) uiManager.normalDifficulty = normalDifficulty;
                if (uiManager.hardDifficulty == null) uiManager.hardDifficulty = hardDifficulty;
            }
        }
    }

    void EnsureTargetLayer()
    {
        int layerIndex = LayerMask.NameToLayer("Target");
        if (layerIndex == -1)
        {
            Debug.LogWarning("GameInitializer: 'Target' layer not found. Please add it in Edit > Project Settings > Tags and Layers.");
        }
    }

    void EnsureSoundGenerator()
    {
        if (SoundGenerator.Instance == null)
        {
            GameObject sg = new GameObject("SoundGenerator");
            sg.AddComponent<SoundGenerator>();
            Debug.LogWarning("GameInitializer: Auto-created SoundGenerator");
        }

        SoundGenerator.Instance.InitializeAudioManager();
    }

    void EnsureCursorState()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
