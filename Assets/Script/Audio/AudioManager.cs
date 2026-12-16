// Julien DI BIN //

using System.Collections.Generic;
using UnityEngine;
using static Tower;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Music")]
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.4f;

    [Header("UI")]
    [SerializeField] private AudioClip uiClick;
    [SerializeField] private AudioClip uiHover;

    [Header("Towers")]
    [SerializeField] private AudioClip missileShoot;
    [SerializeField] private AudioClip laserShoot;

    [Header("Enemies")]
    [SerializeField] private AudioClip enemyDeath;

    [Header("Settings")]
    [Tooltip("Same clip can't play again within this time (seconds)")]
    [SerializeField] private float minInterval = 0.05f;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private Dictionary<AudioClip, float> lastPlayed = new();

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = musicVolume;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
    }

    private void Start() => PlayMusic();

    public void PlayMusic()
    {
        if (backgroundMusic == null) return;
        musicSource.clip = backgroundMusic;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        Debug.Log("PlaySFX: " + (clip ? clip.name : "NULL"));
        if (clip == null) return;

        // Blocks the same clip from playing twice in a very short time
        if (lastPlayed.TryGetValue(clip, out float last) && Time.unscaledTime - last < minInterval)
            return;

        lastPlayed[clip] = Time.unscaledTime;
        sfxSource.PlayOneShot(clip, volume);

    }

    // UI
    public void PlayClick() => PlaySFX(uiClick);
    public void PlayHover() => PlaySFX(uiHover, 0.5f);

    // Towers
    public void PlayMissileShoot() => PlaySFX(missileShoot, 0.6f);
    public void PlayLaserShoot() => PlaySFX(laserShoot, 0.4f);

    // Enemies
    public void PlayEnemyDeath() => PlaySFX(enemyDeath, 0.5f);

}
