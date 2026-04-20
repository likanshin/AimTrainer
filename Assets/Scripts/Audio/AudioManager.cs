using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class ComboSoundPack
{
    public string packName = "New Pack";
    public AudioClip[] killSounds = new AudioClip[5];
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    public AudioSource sfxAudioSource;
    public AudioSource musicAudioSource;

    [Header("Sound Clips")]
    public AudioClip shootSound;
    public AudioClip hitSound;
    public AudioClip missSound;
    [Header("Combo Sound Packs")]
    public List<ComboSoundPack> comboSoundPacks = new List<ComboSoundPack>
    {
        new ComboSoundPack { packName = "Chaos" },
        new ComboSoundPack { packName = "Gaia" },
        new ComboSoundPack { packName = "Champion_21" }
    };
    public int currentComboPackIndex = 0;
    public AudioClip countdownSound;
    public AudioClip gameOverSound;
    public AudioClip buttonClickSound;

    [Header("Volume")]
    [Range(0f, 1f)]
    private float masterVolume = 0.75f;
    [Range(0f, 1f)]
    private float sfxVolume = 0.75f;
    [Range(0f, 1f)]
    private float musicVolume = 0.5f;

    public float MasterVolume
    {
        get => masterVolume;
        set
        {
            masterVolume = Mathf.Clamp01(value);
            UpdateVolumes();
        }
    }

    public float SFXVolume
    {
        get => sfxVolume;
        set
        {
            sfxVolume = Mathf.Clamp01(value);
            UpdateVolumes();
        }
    }

    public float MusicVolume
    {
        get => musicVolume;
        set
        {
            musicVolume = Mathf.Clamp01(value);
            UpdateVolumes();
        }
    }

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

        if (sfxAudioSource == null)
        {
            sfxAudioSource = gameObject.AddComponent<AudioSource>();
        }

        if (musicAudioSource == null)
        {
            GameObject musicObj = new GameObject("MusicSource");
            musicObj.transform.SetParent(transform);
            musicAudioSource = musicObj.AddComponent<AudioSource>();
            musicAudioSource.loop = true;
        }
    }

    void Start()
    {
        UpdateVolumes();
    }

    void UpdateVolumes()
    {
        if (sfxAudioSource != null)
            sfxAudioSource.volume = masterVolume * sfxVolume;
        if (musicAudioSource != null)
            musicAudioSource.volume = masterVolume * musicVolume;
    }

    void PlaySFX(AudioClip clip)
    {
        if (sfxAudioSource == null)
        {
            Debug.LogWarning("AudioManager: sfxAudioSource is null!");
            return;
        }

        if (clip == null)
        {
            Debug.LogWarning("AudioManager: Attempted to play null SFX clip");
            return;
        }

        sfxAudioSource.PlayOneShot(clip);
    }

    public void PlayShootSound()
    {
        EnsureClip(ref shootSound, () => SoundGenerator.Instance?.GenerateShootSound());
        PlaySFX(shootSound);
    }

    public void PlayHitSound()
    {
        EnsureClip(ref hitSound, () => SoundGenerator.Instance?.GenerateHitSound());
        PlaySFX(hitSound);
    }

    public void PlayMissSound()
    {
        EnsureClip(ref missSound, () => SoundGenerator.Instance?.GenerateMissSound());
        PlaySFX(missSound);
    }

    public void PlayComboKillSound(int comboCount)
    {
        if (comboCount <= 0) return;

        int killLevel = comboCount % 5;
        if (killLevel == 0) killLevel = 5;

        if (comboSoundPacks == null || comboSoundPacks.Count == 0) return;
        int packIdx = Mathf.Clamp(currentComboPackIndex, 0, comboSoundPacks.Count - 1);
        ComboSoundPack pack = comboSoundPacks[packIdx];
        int index = killLevel - 1;

        if (pack.killSounds != null && index >= 0 && index < pack.killSounds.Length && pack.killSounds[index] != null)
        {
            PlaySFX(pack.killSounds[index]);
        }
    }

    public void SetComboPackIndex(int index)
    {
        currentComboPackIndex = index;
    }

    public List<string> GetComboPackNames()
    {
        List<string> names = new List<string>();
        if (comboSoundPacks != null)
        {
            foreach (var pack in comboSoundPacks)
                names.Add(pack.packName);
        }
        return names;
    }

    public void PlayCountdownSound()
    {
        EnsureClip(ref countdownSound, () => SoundGenerator.Instance?.GenerateCountdownSound());
        PlaySFX(countdownSound);
    }

    public void PlayGameOverSound()
    {
        EnsureClip(ref gameOverSound, () => SoundGenerator.Instance?.GenerateGameOverSound());
        PlaySFX(gameOverSound);
    }

    public void PlayButtonClickSound()
    {
        EnsureClip(ref buttonClickSound, () => SoundGenerator.Instance?.GenerateButtonClickSound());
        PlaySFX(buttonClickSound);
    }

    void EnsureClip(ref AudioClip clip, System.Func<AudioClip> generator)
    {
        if (clip == null)
        {
            if (SoundGenerator.Instance == null)
            {
                Debug.LogWarning("AudioManager: SoundGenerator not found, creating one...");
                new GameObject("SoundGenerator").AddComponent<SoundGenerator>();
            }

            clip = generator?.Invoke();
            if (clip != null)
            {
                Debug.Log($"AudioManager: Auto-generated missing audio clip: {clip.name}");
            }
            else
            {
                Debug.LogError($"AudioManager: Failed to generate audio clip!");
            }
        }
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip != null && musicAudioSource != null)
        {
            musicAudioSource.clip = clip;
            musicAudioSource.Play();
        }
    }

    public void StopMusic()
    {
        if (musicAudioSource != null)
        {
            musicAudioSource.Stop();
        }
    }
}
