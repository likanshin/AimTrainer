using UnityEngine;
using UnityEngine.UI;
using System;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Panels")]
    public GameObject startPanel;
    public GameObject gamePanel;
    public GameObject resultPanel;
    public GameObject settingsPanel;
    public GameObject pausePanel;

    [Header("Start Panel")]
    public Button startButton;
    public Button settingsButtonFromStart;
    public Button quitButton;
    public Dropdown difficultyDropdown;
    public Dropdown comboSoundDropdown;

    [Header("Game Panel")]
    public Text scoreText;
    public Text comboText;
    public Text timerText;
    public Text hitRateText;
    public Image comboBarImage;
    public GameObject comboPanel;

    [Header("Result Panel")]
    public Text finalScoreText;
    public Text finalHitRateText;
    public Text finalMaxComboText;
    public Text finalTotalShotsText;
    public Text finalTotalHitsText;
    public Button restartButton;
    public Button menuButton;

    [Header("Settings Panel")]
    public Slider sensitivitySlider;
    public Text sensitivityValueText;
    public Slider volumeSlider;
    public Text volumeValueText;
    public Slider sfxVolumeSlider;
    public Text sfxVolumeValueText;
    public Button settingsBackButton;

    [Header("Pause Panel")]
    public Button resumeButton;
    public Button settingsButtonFromPause;
    public Button quitToMenuButton;

    [Header("Difficulty Configs")]
    public DifficultyConfig easyDifficulty;
    public DifficultyConfig normalDifficulty;
    public DifficultyConfig hardDifficulty;
    public DifficultyConfig hellDifficulty;

    private DifficultyConfig[] difficulties;
    private int selectedDifficultyIndex = 1;
    private FPSController fpsController;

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
        AutoFindReferences();
        LoadDifficultyConfigs();

        difficulties = new DifficultyConfig[] { easyDifficulty, normalDifficulty, hardDifficulty, hellDifficulty };
        fpsController = FindFirstObjectByType<FPSController>();

        SetupButtons();
        SetupDropdown();
        SetupSettings();
        ShowStartPanel();

        if (GameManager.Instance != null)
            GameManager.Instance.OnGameStateChanged += HandleGameStateChanged;
        if (GameTimer.Instance != null)
        {
            GameTimer.Instance.OnTimerUpdated += UpdateTimerDisplay;
            GameTimer.Instance.OnTimerFinished += HandleTimerFinished;
        }
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged += UpdateScoreDisplay;
            ScoreManager.Instance.OnComboChanged += UpdateComboDisplay;
        }
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
        if (GameTimer.Instance != null)
        {
            GameTimer.Instance.OnTimerUpdated -= UpdateTimerDisplay;
            GameTimer.Instance.OnTimerFinished -= HandleTimerFinished;
        }
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged -= UpdateScoreDisplay;
            ScoreManager.Instance.OnComboChanged -= UpdateComboDisplay;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            HandleEscapeKey();
        }

        if (GameManager.Instance.CurrentState == GameState.Playing)
        {
            UpdateHitRateDisplay();
        }
    }

    void SetupButtons()
    {
        if (startButton != null) startButton.onClick.AddListener(OnStartClicked);
        if (settingsButtonFromStart != null) settingsButtonFromStart.onClick.AddListener(OnSettingsClicked);
        if (quitButton != null) quitButton.onClick.AddListener(GameManager.Instance.QuitGame);
        if (difficultyDropdown != null) difficultyDropdown.onValueChanged.AddListener(OnDifficultyChanged);

        if (comboSoundDropdown != null)
        {
            comboSoundDropdown.ClearOptions();
            var comboOptions = AudioManager.Instance != null
                ? AudioManager.Instance.GetComboPackNames()
                : new System.Collections.Generic.List<string> { "Chaos", "Gaia", "Champion_21" };
            comboSoundDropdown.AddOptions(comboOptions);
            comboSoundDropdown.value = 0;
            comboSoundDropdown.RefreshShownValue();
            comboSoundDropdown.onValueChanged.AddListener(OnComboSoundChanged);
        }

        if (restartButton != null) restartButton.onClick.AddListener(OnRestartClicked);
        if (menuButton != null) menuButton.onClick.AddListener(OnMenuClicked);

        if (settingsBackButton != null) settingsBackButton.onClick.AddListener(OnSettingsBackClicked);

        if (resumeButton != null) resumeButton.onClick.AddListener(OnResumeClicked);
        if (settingsButtonFromPause != null) settingsButtonFromPause.onClick.AddListener(OnSettingsClicked);
        if (quitToMenuButton != null) quitToMenuButton.onClick.AddListener(OnMenuClicked);
    }

    void SetupDropdown()
    {
        if (difficultyDropdown != null)
        {
            difficultyDropdown.ClearOptions();
            var options = new System.Collections.Generic.List<string> { "简单", "普通", "困难", "地狱" };
            difficultyDropdown.AddOptions(options);
            difficultyDropdown.value = selectedDifficultyIndex;
            difficultyDropdown.RefreshShownValue();
        }
    }

    void SetupSettings()
    {
        if (sensitivitySlider != null)
        {
            sensitivitySlider.minValue = 0.1f;
            sensitivitySlider.maxValue = 5f;
            sensitivitySlider.value = fpsController != null ? fpsController.MouseSensitivity : 0.8f;
            sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
            OnSensitivityChanged(sensitivitySlider.value);
        }

        if (volumeSlider != null)
        {
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.value = AudioManager.Instance != null ? AudioManager.Instance.MasterVolume : 0.75f;
            volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
            OnVolumeChanged(volumeSlider.value);
        }

        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.minValue = 0f;
            sfxVolumeSlider.maxValue = 1f;
            sfxVolumeSlider.value = AudioManager.Instance != null ? AudioManager.Instance.SFXVolume : 0.75f;
            sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
            OnSFXVolumeChanged(sfxVolumeSlider.value);
        }
    }

    void HandleGameStateChanged(GameState state)
    {
        switch (state)
        {
            case GameState.Menu:
                ShowStartPanel();
                break;
            case GameState.Playing:
                ShowGamePanel();
                break;
            case GameState.Paused:
                ShowPausePanel();
                break;
            case GameState.GameOver:
                ShowResultPanel();
                break;
        }
    }

    void HandleTimerFinished()
    {
        GameManager.Instance.EndGame();
    }

    void HandleEscapeKey()
    {
        switch (GameManager.Instance.CurrentState)
        {
            case GameState.Playing:
                GameManager.Instance.PauseGame();
                break;
            case GameState.Paused:
                if (settingsPanel.activeSelf)
                {
                    settingsPanel.SetActive(false);
                    pausePanel.SetActive(true);
                }
                else
                {
                    GameManager.Instance.ResumeGame();
                }
                break;
        }
    }

    #region Panel Management

    void HideAllPanels()
    {
        if (startPanel != null) startPanel.SetActive(false);
        if (gamePanel != null) gamePanel.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    void ShowStartPanel()
    {
        HideAllPanels();
        if (startPanel != null) startPanel.SetActive(true);
    }

    void ShowGamePanel()
    {
        HideAllPanels();
        if (gamePanel != null) gamePanel.SetActive(true);
    }

    void ShowResultPanel()
    {
        HideAllPanels();
        if (resultPanel != null)
        {
            resultPanel.SetActive(true);
            UpdateResultDisplay();
        }
    }

    void ShowPausePanel()
    {
        HideAllPanels();
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    void ShowSettingsPanel()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    #endregion

    #region Button Callbacks

    void OnStartClicked()
    {
        DifficultyConfig difficulty = GetSelectedDifficulty();
        GameManager.Instance.SetDifficulty(difficulty);
        ScoreManager.Instance.Initialize(difficulty);
        TargetSpawner.Instance.SetDifficulty(difficulty);
        GameTimer.Instance.StartTimer(GameManager.Instance.gameDuration);
        GameManager.Instance.StartGame();
    }

    void OnSettingsClicked()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Paused)
        {
            if (pausePanel != null) pausePanel.SetActive(false);
        }
        else
        {
            if (startPanel != null) startPanel.SetActive(false);
        }
        ShowSettingsPanel();
    }

    void OnSettingsBackClicked()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);

        if (GameManager.Instance.CurrentState == GameState.Paused)
        {
            if (pausePanel != null) pausePanel.SetActive(true);
        }
        else
        {
            if (startPanel != null) startPanel.SetActive(true);
        }
    }

    void OnRestartClicked()
    {
        OnStartClicked();
    }

    void OnMenuClicked()
    {
        GameManager.Instance.ReturnToMenu();
    }

    void OnResumeClicked()
    {
        GameManager.Instance.ResumeGame();
    }

    void OnDifficultyChanged(int index)
    {
        selectedDifficultyIndex = index;
    }

    void OnComboSoundChanged(int index)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetComboPackIndex(index);
        }
    }

    #endregion

    #region Settings Callbacks

    void OnSensitivityChanged(float value)
    {
        if (fpsController != null)
        {
            fpsController.MouseSensitivity = value;
        }
        if (sensitivityValueText != null)
        {
            sensitivityValueText.text = value.ToString("F1");
        }
    }

    void OnVolumeChanged(float value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.MasterVolume = value;
        }
        if (volumeValueText != null)
        {
            volumeValueText.text = Mathf.RoundToInt(value * 100f) + "%";
        }
    }

    void OnSFXVolumeChanged(float value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SFXVolume = value;
        }
        if (sfxVolumeValueText != null)
        {
            sfxVolumeValueText.text = Mathf.RoundToInt(value * 100f) + "%";
        }
    }

    #endregion

    #region Display Updates

    void UpdateScoreDisplay(int score, int combo)
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString("N0");
        }
    }

    void UpdateComboDisplay(int combo, float multiplier)
    {
        if (comboText != null)
        {
            if (combo > 1)
            {
                comboText.text = combo + "x COMBO (" + multiplier.ToString("F1") + "x)";
                if (comboPanel != null) comboPanel.SetActive(true);
            }
            else
            {
                if (comboPanel != null) comboPanel.SetActive(false);
            }
        }

        if (comboBarImage != null)
        {
            float fillAmount = Mathf.Min(combo / 15f, 1f);
            comboBarImage.fillAmount = fillAmount;
        }
    }

    void UpdateTimerDisplay(float remaining, float total)
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(remaining / 60f);
            int seconds = Mathf.FloorToInt(remaining % 60f);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

            if (remaining <= 10f)
            {
                timerText.color = Color.red;
            }
            else
            {
                timerText.color = Color.white;
            }
        }
    }

    void UpdateHitRateDisplay()
    {
        if (hitRateText != null)
        {
            hitRateText.text = ScoreManager.Instance.GetHitRateString();
        }
    }

    void UpdateResultDisplay()
    {
        if (finalScoreText != null)
            finalScoreText.text = ScoreManager.Instance.GetScoreString();
        if (finalHitRateText != null)
            finalHitRateText.text = ScoreManager.Instance.GetHitRateString();
        if (finalMaxComboText != null)
            finalMaxComboText.text = ScoreManager.Instance.MaxCombo.ToString();
        if (finalTotalShotsText != null)
            finalTotalShotsText.text = ScoreManager.Instance.TotalShots.ToString();
        if (finalTotalHitsText != null)
            finalTotalHitsText.text = ScoreManager.Instance.TotalHits.ToString();
    }

    #endregion

    DifficultyConfig GetSelectedDifficulty()
    {
        if (difficulties != null && selectedDifficultyIndex >= 0 && selectedDifficultyIndex < difficulties.Length)
        {
            if (difficulties[selectedDifficultyIndex] != null)
                return difficulties[selectedDifficultyIndex];
        }
        return normalDifficulty;
    }

    void AutoFindReferences()
    {
        if (startPanel == null) startPanel = FindChildByName("StartPanel");
        if (gamePanel == null) gamePanel = FindChildByName("GamePanel");
        if (resultPanel == null) resultPanel = FindChildByName("ResultPanel");
        if (settingsPanel == null) settingsPanel = FindChildByName("SettingsPanel");
        if (pausePanel == null) pausePanel = FindChildByName("PausePanel");

        if (startPanel != null)
        {
            if (startButton == null) startButton = FindComponentInChild<Button>(startPanel, "StartButton");
            if (settingsButtonFromStart == null) settingsButtonFromStart = FindComponentInChild<Button>(startPanel, "SettingsButton");
            if (quitButton == null) quitButton = FindComponentInChild<Button>(startPanel, "QuitButton");
            if (difficultyDropdown == null) difficultyDropdown = startPanel.GetComponentInChildren<Dropdown>();
            if (comboSoundDropdown == null) comboSoundDropdown = FindComponentInChild<Dropdown>(startPanel, "ComboSoundDropdown");
        }

        if (gamePanel != null)
        {
            if (scoreText == null) scoreText = FindComponentInChild<Text>(gamePanel, "ScoreText");
            if (comboText == null) comboText = FindComponentInChild<Text>(gamePanel, "ComboText");
            if (timerText == null) timerText = FindComponentInChild<Text>(gamePanel, "TimerText");
            if (hitRateText == null) hitRateText = FindComponentInChild<Text>(gamePanel, "HitRateText");
            if (comboPanel == null) comboPanel = FindChildByName("ComboPanel", gamePanel);
        }

        if (resultPanel != null)
        {
            if (finalScoreText == null) finalScoreText = FindComponentInChild<Text>(resultPanel, "FinalScoreText");
            if (finalHitRateText == null) finalHitRateText = FindComponentInChild<Text>(resultPanel, "FinalHitRateText");
            if (finalMaxComboText == null) finalMaxComboText = FindComponentInChild<Text>(resultPanel, "FinalMaxComboText");
            if (finalTotalShotsText == null) finalTotalShotsText = FindComponentInChild<Text>(resultPanel, "FinalTotalShotsText");
            if (finalTotalHitsText == null) finalTotalHitsText = FindComponentInChild<Text>(resultPanel, "FinalTotalHitsText");
            if (restartButton == null) restartButton = FindComponentInChild<Button>(resultPanel, "RestartButton");
            if (menuButton == null) menuButton = FindComponentInChild<Button>(resultPanel, "MenuButton");
        }

        if (settingsPanel != null)
        {
            if (sensitivitySlider == null) sensitivitySlider = FindComponentInChild<Slider>(settingsPanel, "SensitivitySlider");
            if (volumeSlider == null) volumeSlider = FindComponentInChild<Slider>(settingsPanel, "VolumeSlider");
            if (sfxVolumeSlider == null) sfxVolumeSlider = FindComponentInChild<Slider>(settingsPanel, "SFXVolumeSlider");
            if (sensitivityValueText == null) sensitivityValueText = FindComponentInChild<Text>(settingsPanel, "SensitivitySliderValue");
            if (volumeValueText == null) volumeValueText = FindComponentInChild<Text>(settingsPanel, "VolumeSliderValue");
            if (sfxVolumeValueText == null) sfxVolumeValueText = FindComponentInChild<Text>(settingsPanel, "SFXVolumeSliderValue");
            if (settingsBackButton == null) settingsBackButton = FindComponentInChild<Button>(settingsPanel, "SettingsBackButton");
        }

        if (pausePanel != null)
        {
            if (resumeButton == null) resumeButton = FindComponentInChild<Button>(pausePanel, "ResumeButton");
            if (settingsButtonFromPause == null) settingsButtonFromPause = FindComponentInChild<Button>(pausePanel, "SettingsButtonPause");
            if (quitToMenuButton == null) quitToMenuButton = FindComponentInChild<Button>(pausePanel, "QuitToMenuButton");
        }
    }

    void LoadDifficultyConfigs()
    {
        if (easyDifficulty == null) easyDifficulty = Resources.Load<DifficultyConfig>("EasyDifficulty");
        if (normalDifficulty == null) normalDifficulty = Resources.Load<DifficultyConfig>("NormalDifficulty");
        if (hardDifficulty == null) hardDifficulty = Resources.Load<DifficultyConfig>("HardDifficulty");
        if (hellDifficulty == null) hellDifficulty = Resources.Load<DifficultyConfig>("HellDifficulty");
    }

    GameObject FindChildByName(string name, GameObject parent = null)
    {
        Transform searchRoot = parent != null ? parent.transform : transform;
        Transform found = searchRoot.Find(name);
        if (found != null) return found.gameObject;

        foreach (Transform child in searchRoot)
        {
            GameObject result = FindChildByNameRecursive(name, child);
            if (result != null) return result;
        }
        return null;
    }

    GameObject FindChildByNameRecursive(string name, Transform parent)
    {
        if (parent.name == name) return parent.gameObject;
        foreach (Transform child in parent)
        {
            GameObject result = FindChildByNameRecursive(name, child);
            if (result != null) return result;
        }
        return null;
    }

    T FindComponentInChild<T>(GameObject parent, string name) where T : Component
    {
        GameObject obj = FindChildByName(name, parent);
        if (obj != null) return obj.GetComponent<T>();
        return null;
    }
}
