using UnityEngine;
using System;

public class TargetBall : MonoBehaviour
{
    [Header("Visual Settings")]
    public Material normalMaterial;
    public Material highlightMaterial;
    public float highlightPulseSpeed = 2f;

    private float lifetime;
    private float spawnTime;
    private bool isHit = false;
    private MeshRenderer meshRenderer;
    private SphereCollider sphereCollider;
    private DifficultyConfig difficulty;
    private Vector3 basePosition;
    private float moveOffset;

    public event Action<TargetBall> OnTimeout;
    public event Action<TargetBall> OnHitEvent;

    public bool IsHit => isHit;

    void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        sphereCollider = GetComponent<SphereCollider>();

        if (meshRenderer == null)
            meshRenderer = GetComponentInChildren<MeshRenderer>();
        if (sphereCollider == null)
            sphereCollider = GetComponentInChildren<SphereCollider>();
    }

    public void Initialize(DifficultyConfig config)
    {
        difficulty = config;
        lifetime = config.targetLifetime;
        spawnTime = Time.time;
        isHit = false;
        basePosition = transform.position;
        moveOffset = UnityEngine.Random.Range(0f, Mathf.PI * 2f);

        if (sphereCollider != null)
        {
            sphereCollider.radius = config.targetBallRadius;
        }

        transform.localScale = Vector3.one * config.targetBallRadius * 2f;

        if (meshRenderer != null)
        {
            if (normalMaterial == null)
            {
                normalMaterial = new Material(Shader.Find("Standard"));
                normalMaterial.SetFloat("_Metallic", 0.1f);
                normalMaterial.SetFloat("_Glossiness", 0.8f);
            }
            if (highlightMaterial == null)
            {
                highlightMaterial = new Material(Shader.Find("Standard"));
                highlightMaterial.SetFloat("_Metallic", 0.3f);
                highlightMaterial.SetFloat("_Glossiness", 0.9f);
            }
            meshRenderer.material = normalMaterial;
        }

        ApplyColor(config.targetColor);
    }

    void Update()
    {
        if (isHit) return;

        float elapsed = Time.time - spawnTime;
        float remaining = lifetime - elapsed;

        if (remaining <= 0f)
        {
            Timeout();
            return;
        }

        if (remaining < 1f && meshRenderer != null && highlightMaterial != null)
        {
            float pulse = Mathf.Sin(Time.time * highlightPulseSpeed * 3f) * 0.5f + 0.5f;
            meshRenderer.material.Lerp(normalMaterial, highlightMaterial, pulse);
        }

        if (difficulty != null && difficulty.targetsMove)
        {
            float moveX = Mathf.Sin(Time.time * difficulty.targetMoveSpeed + moveOffset) * difficulty.targetMoveRange;
            float moveY = Mathf.Cos(Time.time * difficulty.targetMoveSpeed * 0.7f + moveOffset) * difficulty.targetMoveRange * 0.5f;
            transform.position = basePosition + new Vector3(moveX, moveY, 0f);
        }
    }

    void Timeout()
    {
        OnTimeout?.Invoke(this);
        ScoreManager.Instance?.RegisterMiss();
        DestroyTarget();
    }

    public void OnHit()
    {
        if (isHit) return;
        isHit = true;

        OnHitEvent?.Invoke(this);
        DestroyTarget();
    }

    void DestroyTarget()
    {
        if (TargetSpawner.Instance != null)
        {
            TargetSpawner.Instance.OnTargetDestroyed(this);
        }
        Destroy(gameObject);
    }

    void ApplyColor(Color color)
    {
        if (meshRenderer != null)
        {
            meshRenderer.material.color = color;
        }
    }

    public float GetRemainingTime()
    {
        return Mathf.Max(0f, lifetime - (Time.time - spawnTime));
    }
}
