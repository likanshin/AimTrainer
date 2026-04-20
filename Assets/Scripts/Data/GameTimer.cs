using UnityEngine;
using System;

public class GameTimer : MonoBehaviour
{
    public static GameTimer Instance { get; private set; }

    public float TimeRemaining { get; private set; }
    public float TotalDuration { get; private set; }
    public bool IsRunning { get; private set; }

    public event Action<float, float> OnTimerUpdated;
    public event Action OnTimerFinished;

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

    public void StartTimer(float duration)
    {
        TotalDuration = duration;
        TimeRemaining = duration;
        IsRunning = true;
    }

    public void StopTimer()
    {
        IsRunning = false;
    }

    public void ResetTimer()
    {
        TimeRemaining = TotalDuration;
        IsRunning = false;
    }

    void Update()
    {
        if (!IsRunning) return;

        TimeRemaining -= Time.deltaTime;

        if (TimeRemaining <= 0f)
        {
            TimeRemaining = 0f;
            IsRunning = false;
            OnTimerFinished?.Invoke();
        }

        OnTimerUpdated?.Invoke(TimeRemaining, TotalDuration);
    }

    public string GetTimeString()
    {
        int minutes = Mathf.FloorToInt(TimeRemaining / 60f);
        int seconds = Mathf.FloorToInt(TimeRemaining % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public float GetProgress()
    {
        if (TotalDuration <= 0) return 0f;
        return TimeRemaining / TotalDuration;
    }
}
