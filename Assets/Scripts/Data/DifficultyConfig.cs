using UnityEngine;

[CreateAssetMenu(fileName = "DifficultyConfig", menuName = "AimTrainer/Difficulty Config")]
public class DifficultyConfig : ScriptableObject
{
    public string difficultyName = "Normal";

    [Header("Target Settings")]
    public float targetBallRadius = 0.5f;
    public float targetLifetime = 3f;
    public int maxTargets = 5;
    public float spawnInterval = 1.5f;

    [Header("Spawn Area")]
    public float spawnMinX = -8f;
    public float spawnMaxX = 8f;
    public float spawnMinY = 1f;
    public float spawnMaxY = 5f;
    public float spawnDistance = 15f;

    [Header("Scoring")]
    public int baseScore = 100;
    public float comboMultiplierStep = 0.5f;
    public int maxComboMultiplier = 5;

    [Header("Target Colors")]
    public Color targetColor = Color.red;
    public Color targetHighlightColor = Color.yellow;

    [Header("Movement")]
    public bool targetsMove = false;
    public float targetMoveSpeed = 1f;
    public float targetMoveRange = 2f;
}
