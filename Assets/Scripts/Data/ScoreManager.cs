using UnityEngine;
using System;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    public int TotalScore { get; private set; }
    public int CurrentCombo { get; private set; }
    public int MaxCombo { get; private set; }
    public int TotalShots { get; private set; }
    public int TotalHits { get; private set; }
    public int TotalMisses { get; private set; }
    public float ComboMultiplier { get; private set; }

    public float HitRate => TotalShots > 0 ? (float)TotalHits / TotalShots * 100f : 0f;

    public event Action<int, int> OnScoreChanged;
    public event Action<int, float> OnComboChanged;
    public event Action OnShotFired;
    public event Action OnTargetHit;
    public event Action OnTargetMissed;

    private DifficultyConfig difficulty;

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

    public void Initialize(DifficultyConfig config)
    {
        difficulty = config;
        ResetStats();
    }

    public void ResetStats()
    {
        TotalScore = 0;
        CurrentCombo = 0;
        MaxCombo = 0;
        TotalShots = 0;
        TotalHits = 0;
        TotalMisses = 0;
        ComboMultiplier = 1f;
        OnScoreChanged?.Invoke(TotalScore, CurrentCombo);
        OnComboChanged?.Invoke(CurrentCombo, ComboMultiplier);
    }

    public void RegisterShot()
    {
        TotalShots++;
        OnShotFired?.Invoke();
    }

    public void RegisterHit()
    {
        TotalHits++;
        CurrentCombo++;
        if (CurrentCombo > MaxCombo)
            MaxCombo = CurrentCombo;

        UpdateComboMultiplier();

        int points = CalculatePoints();
        TotalScore += points;

        OnTargetHit?.Invoke();
        OnScoreChanged?.Invoke(TotalScore, CurrentCombo);
        OnComboChanged?.Invoke(CurrentCombo, ComboMultiplier);
    }

    public void RegisterMiss()
    {
        TotalMisses++;
        CurrentCombo = 0;
        ComboMultiplier = 1f;

        OnTargetMissed?.Invoke();
        OnComboChanged?.Invoke(CurrentCombo, ComboMultiplier);
    }

    void UpdateComboMultiplier()
    {
        if (difficulty != null)
        {
            int comboStep = Mathf.FloorToInt(CurrentCombo / 3f);
            ComboMultiplier = 1f + comboStep * difficulty.comboMultiplierStep;
            ComboMultiplier = Mathf.Min(ComboMultiplier, difficulty.maxComboMultiplier);
        }
        else
        {
            ComboMultiplier = 1f + (CurrentCombo / 3) * 0.5f;
            ComboMultiplier = Mathf.Min(ComboMultiplier, 5f);
        }
    }

    int CalculatePoints()
    {
        int basePoints = difficulty != null ? difficulty.baseScore : 100;
        return Mathf.RoundToInt(basePoints * ComboMultiplier);
    }

    public string GetHitRateString()
    {
        return HitRate.ToString("F1") + "%";
    }

    public string GetScoreString()
    {
        return TotalScore.ToString("N0");
    }
}
