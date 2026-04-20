using UnityEngine;

public class SoundGenerator : MonoBehaviour
{
    public static SoundGenerator Instance { get; private set; }

    private int sampleRate = 44100;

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

    public AudioClip GenerateShootSound()
    {
        int samples = sampleRate / 10;
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = Mathf.Exp(-t * 40f);
            float noise = Random.Range(-1f, 1f);
            float lowFreq = Mathf.Sin(2f * Mathf.PI * 150f * t) * 0.5f;
            data[i] = (noise * 0.7f + lowFreq * 0.3f) * envelope * 0.5f;
        }
        AudioClip clip = AudioClip.Create("ShootSound", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    public AudioClip GenerateHitSound()
    {
        int samples = sampleRate / 5;
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = Mathf.Exp(-t * 15f);
            float freq = 800f - t * 2000f;
            freq = Mathf.Max(freq, 200f);
            float sine = Mathf.Sin(2f * Mathf.PI * freq * t);
            float noise = Random.Range(-1f, 1f) * 0.2f;
            data[i] = (sine * 0.8f + noise) * envelope * 0.6f;
        }
        AudioClip clip = AudioClip.Create("HitSound", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    public AudioClip GenerateMissSound()
    {
        int samples = sampleRate / 8;
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = Mathf.Exp(-t * 20f);
            float freq = 200f + t * 100f;
            float sine = Mathf.Sin(2f * Mathf.PI * freq * t);
            data[i] = sine * envelope * 0.3f;
        }
        AudioClip clip = AudioClip.Create("MissSound", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    public AudioClip GenerateCountdownSound()
    {
        int samples = sampleRate / 4;
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = Mathf.Exp(-t * 10f);
            float sine = Mathf.Sin(2f * Mathf.PI * 880f * t);
            data[i] = sine * envelope * 0.4f;
        }
        AudioClip clip = AudioClip.Create("CountdownSound", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    public AudioClip GenerateGameOverSound()
    {
        int samples = sampleRate;
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = Mathf.Exp(-t * 3f);
            float freq = 440f - t * 200f;
            freq = Mathf.Max(freq, 100f);
            float sine = Mathf.Sin(2f * Mathf.PI * freq * t);
            float sine2 = Mathf.Sin(2f * Mathf.PI * (freq * 0.5f) * t);
            data[i] = (sine * 0.6f + sine2 * 0.4f) * envelope * 0.4f;
        }
        AudioClip clip = AudioClip.Create("GameOverSound", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    public AudioClip GenerateButtonClickSound()
    {
        int samples = sampleRate / 15;
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = Mathf.Exp(-t * 30f);
            float sine = Mathf.Sin(2f * Mathf.PI * 600f * t);
            data[i] = sine * envelope * 0.3f;
        }
        AudioClip clip = AudioClip.Create("ButtonClickSound", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    public void InitializeAudioManager()
    {
        AudioManager am = AudioManager.Instance;
        if (am == null)
        {
            Debug.LogError("SoundGenerator: AudioManager.Instance is null! Cannot initialize audio clips.");
            return;
        }

        if (am.shootSound == null) am.shootSound = GenerateShootSound();
        if (am.hitSound == null) am.hitSound = GenerateHitSound();
        if (am.missSound == null) am.missSound = GenerateMissSound();

        if (am.countdownSound == null) am.countdownSound = GenerateCountdownSound();
        if (am.gameOverSound == null) am.gameOverSound = GenerateGameOverSound();
        if (am.buttonClickSound == null) am.buttonClickSound = GenerateButtonClickSound();

        Debug.Log($"SoundGenerator: Audio clips initialized - Shoot:{am.shootSound != null}, Hit:{am.hitSound != null}, Miss:{am.missSound != null}");
    }
}
