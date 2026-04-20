using UnityEngine;
using UnityEngine.UI;

public class CrosshairUI : MonoBehaviour
{
    [Header("Crosshair Settings")]
    public float crosshairSize = 20f;
    public float crosshairThickness = 2f;
    public Color normalColor = Color.white;
    public Color hitColor = Color.red;
    public float hitFeedbackDuration = 0.2f;

    [Header("References")]
    public Image topLine;
    public Image bottomLine;
    public Image leftLine;
    public Image rightLine;
    public Image centerDot;

    private float hitFeedbackTimer;
    private RectTransform topRect;
    private RectTransform bottomRect;
    private RectTransform leftRect;
    private RectTransform rightRect;

    void Start()
    {
        topRect = topLine != null ? topLine.rectTransform : null;
        bottomRect = bottomLine != null ? bottomLine.rectTransform : null;
        leftRect = leftLine != null ? leftLine.rectTransform : null;
        rightRect = rightLine != null ? rightLine.rectTransform : null;

        SetCrosshairColor(normalColor);
        UpdateCrosshairLayout();

        if (ShootingController.Instance != null)
        {
            // Will subscribe via FindObjectOfType if needed
        }

        ShootingController sc = FindFirstObjectByType<ShootingController>();
        if (sc != null)
        {
            sc.OnTargetHit += OnHit;
        }
    }

    void OnDestroy()
    {
        ShootingController sc = FindFirstObjectByType<ShootingController>();
        if (sc != null)
        {
            sc.OnTargetHit -= OnHit;
        }
    }

    void Update()
    {
        if (hitFeedbackTimer > 0)
        {
            hitFeedbackTimer -= Time.deltaTime;
            if (hitFeedbackTimer <= 0)
            {
                SetCrosshairColor(normalColor);
            }
        }
    }

    void OnHit()
    {
        SetCrosshairColor(hitColor);
        hitFeedbackTimer = hitFeedbackDuration;
    }

    void SetCrosshairColor(Color color)
    {
        if (topLine != null) topLine.color = color;
        if (bottomLine != null) bottomLine.color = color;
        if (leftLine != null) leftLine.color = color;
        if (rightLine != null) rightLine.color = color;
        if (centerDot != null) centerDot.color = color;
    }

    void UpdateCrosshairLayout()
    {
        float halfSize = crosshairSize / 2f;
        float thick = crosshairThickness;
        float gap = 4f;

        if (topRect != null)
        {
            topRect.sizeDelta = new Vector2(thick, halfSize);
            topRect.anchoredPosition = new Vector2(0, gap + halfSize / 2f);
        }

        if (bottomRect != null)
        {
            bottomRect.sizeDelta = new Vector2(thick, halfSize);
            bottomRect.anchoredPosition = new Vector2(0, -(gap + halfSize / 2f));
        }

        if (leftRect != null)
        {
            leftRect.sizeDelta = new Vector2(halfSize, thick);
            leftRect.anchoredPosition = new Vector2(-(gap + halfSize / 2f), 0);
        }

        if (rightRect != null)
        {
            rightRect.sizeDelta = new Vector2(halfSize, thick);
            rightRect.anchoredPosition = new Vector2(gap + halfSize / 2f, 0);
        }
    }
}
