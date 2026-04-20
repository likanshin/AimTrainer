using UnityEngine;

public class HitEffect : MonoBehaviour
{
    [Header("Effect Settings")]
    public float effectDuration = 0.3f;
    public float maxScale = 2f;
    public AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0f, 0.5f, 1f, 1.5f);

    private float timer;
    private Vector3 initialScale;

    void Start()
    {
        initialScale = transform.localScale;
        timer = 0f;
    }

    void Update()
    {
        timer += Time.deltaTime;
        float progress = timer / effectDuration;

        if (progress >= 1f)
        {
            Destroy(gameObject);
            return;
        }

        float scale = scaleCurve.Evaluate(progress) * maxScale;
        transform.localScale = initialScale * scale;

        Color currentColor = GetComponent<Renderer>()?.material.color ?? Color.white;
        currentColor.a = 1f - progress;
        if (GetComponent<Renderer>() != null)
        {
            GetComponent<Renderer>().material.color = currentColor;
        }
    }
}
