using UnityEngine;
using System.Collections.Generic;

public class TargetSpawner : MonoBehaviour
{
    public static TargetSpawner Instance { get; private set; }

    [Header("Prefab")]
    public GameObject targetBallPrefab;

    [Header("Spawn Points")]
    public Transform[] spawnPoints;

    [Header("Fallback Spawn Area")]
    public float spawnMinX = -8f;
    public float spawnMaxX = 8f;
    public float spawnMinY = 1f;
    public float spawnMaxY = 5f;
    public float spawnDistance = 15f;

    private DifficultyConfig currentDifficulty;
    private List<GameObject> activeTargets = new List<GameObject>();
    private float spawnTimer;
    private bool isSpawning;

    public int ActiveTargetCount => activeTargets.Count;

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

    void OnEnable()
    {
        GameManager.Instance.OnGameStart += StartSpawning;
        GameManager.Instance.OnGameStateChanged += HandleGameStateChanged;
    }

    void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStart -= StartSpawning;
            GameManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
        }
    }

    void HandleGameStateChanged(GameState state)
    {
        if (state == GameState.Menu || state == GameState.GameOver)
        {
            StopSpawning();
            ClearAllTargets();
        }
    }

    void Update()
    {
        if (!isSpawning) return;

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            TrySpawnTarget();
            spawnTimer = currentDifficulty != null ? currentDifficulty.spawnInterval : 1.5f;
        }
    }

    public void SetDifficulty(DifficultyConfig difficulty)
    {
        currentDifficulty = difficulty;
    }

    public void StartSpawning()
    {
        currentDifficulty = GameManager.Instance.GetCurrentDifficulty();
        isSpawning = true;
        spawnTimer = 0.5f;
    }

    public void StopSpawning()
    {
        isSpawning = false;
    }

    void TrySpawnTarget()
    {
        if (currentDifficulty == null)
        {
            currentDifficulty = CreateDefaultDifficulty();
            if (currentDifficulty == null) return;
        }

        if (activeTargets.Count >= 1) return;

        Vector3 position = GetSpawnPosition();
        SpawnTarget(position);
    }

    DifficultyConfig CreateDefaultDifficulty()
    {
        DifficultyConfig config = ScriptableObject.CreateInstance<DifficultyConfig>();
        config.difficultyName = "Default";
        config.targetBallRadius = 0.5f;
        config.targetLifetime = 3f;
        config.maxTargets = 5;
        config.spawnInterval = 1.5f;
        config.spawnMinX = -8f;
        config.spawnMaxX = 8f;
        config.spawnMinY = 1f;
        config.spawnMaxY = 5f;
        config.spawnDistance = 15f;
        config.baseScore = 100;
        config.comboMultiplierStep = 0.5f;
        config.maxComboMultiplier = 5;
        config.targetColor = Color.red;
        config.targetHighlightColor = Color.yellow;
        config.targetsMove = false;
        config.targetMoveSpeed = 1f;
        config.targetMoveRange = 2f;
        Debug.Log("TargetSpawner: Created default difficulty config");
        return config;
    }

    Vector3 GetSpawnPosition()
    {
        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
            return point.position;
        }

        float x = Random.Range(spawnMinX, spawnMaxX);
        float y = Random.Range(spawnMinY, spawnMaxY);
        float dist = currentDifficulty != null ? currentDifficulty.spawnDistance : spawnDistance;

        Camera cam = Camera.main;
        if (cam != null)
        {
            Vector3 forward = cam.transform.forward;
            Vector3 right = cam.transform.right;
            Vector3 up = cam.transform.up;

            return cam.transform.position + forward * dist + right * x + up * y;
        }

        return new Vector3(x, y, dist);
    }

    void SpawnTarget(Vector3 position)
    {
        GameObject targetObj;

        if (targetBallPrefab != null)
        {
            targetObj = Instantiate(targetBallPrefab, position, Quaternion.identity);
        }
        else
        {
            targetObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            targetObj.transform.position = position;
            targetObj.name = "TargetBall";
            targetObj.layer = LayerMask.NameToLayer("Target");
            if (targetObj.layer == 0) targetObj.layer = 8;
            Debug.LogWarning("TargetSpawner: targetBallPrefab is null, created primitive sphere");
        }

        targetObj.transform.SetParent(transform);

        TargetBall targetBall = targetObj.GetComponent<TargetBall>();
        if (targetBall == null)
        {
            targetBall = targetObj.AddComponent<TargetBall>();
        }

        if (currentDifficulty != null)
        {
            targetBall.Initialize(currentDifficulty);
        }

        activeTargets.Add(targetObj);
    }

    public void OnTargetDestroyed(TargetBall target)
    {
        if (target != null && activeTargets.Contains(target.gameObject))
        {
            activeTargets.Remove(target.gameObject);
        }
    }

    public void ClearAllTargets()
    {
        foreach (GameObject target in activeTargets)
        {
            if (target != null)
            {
                Destroy(target);
            }
        }
        activeTargets.Clear();
    }
}
