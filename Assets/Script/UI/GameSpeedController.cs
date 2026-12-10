using System;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Gère la vitesse du jeu (×0.5 / ×1 / ×2 / Max), la pause et le chrono de partie.
/// À placer sur un objet unique de la scène (le générateur d'UI le fait pour toi).
/// </summary>
public class GameSpeedController : MonoBehaviour
{
    public enum SpeedPreset { Half, Normal, Double, Max }

    public static GameSpeedController Instance { get; private set; }

    [Header("Valeurs des vitesses")]
    [SerializeField] private float halfSpeed = 0.5f;
    [SerializeField] private float normalSpeed = 1f;
    [SerializeField] private float doubleSpeed = 2f;
    [Tooltip("Vitesse du bouton « Max » (Unity limite Time.timeScale à 100).")]
    [SerializeField, Min(1f)] private float maxSpeed = 5f;

    [Header("Options")]
    [SerializeField] private SpeedPreset startPreset = SpeedPreset.Normal;
    [SerializeField] private bool pauseAudioWhenPaused = true;
    [SerializeField] private bool enableSpaceHotkey = true;

    public bool IsPaused { get; private set; }
    public SpeedPreset CurrentPreset { get; private set; }

    /// <summary>Temps de jeu écoulé (tient compte de la vitesse, figé en pause).</summary>
    public float ElapsedGameTime { get; private set; }

    /// <summary>Déclenché à chaque changement de pause ou de vitesse.</summary>
    public event Action Changed;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        CurrentPreset = startPreset;
        Apply();
    }

    private void Update()
    {
        // Time.deltaTime est déjà multiplié par Time.timeScale
        if (!IsPaused)
            ElapsedGameTime += Time.deltaTime;

        if (enableSpaceHotkey && SpacePressed())
            TogglePause();
    }

    private void OnDestroy()
    {
        if (Instance != this) return;

        Time.timeScale = 1f;
        AudioListener.pause = false;
        Instance = null;
    }

    // ---------- API publique ----------

    public void TogglePause() => SetPaused(!IsPaused);

    public void SetPaused(bool paused)
    {
        IsPaused = paused;
        Apply();
    }

    /// <summary>Choisit une vitesse (et reprend la partie si elle était en pause).</summary>
    public void SetPreset(SpeedPreset preset)
    {
        CurrentPreset = preset;
        IsPaused = false;
        Apply();
    }

    public void ResetTimer() => ElapsedGameTime = 0f;

    public float GetSpeed(SpeedPreset preset)
    {
        switch (preset)
        {
            case SpeedPreset.Half:   return halfSpeed;
            case SpeedPreset.Double: return doubleSpeed;
            case SpeedPreset.Max:    return maxSpeed;
            default:                 return normalSpeed;
        }
    }

    // ---------- Interne ----------

    private void Apply()
    {
        Time.timeScale = IsPaused ? 0f : Mathf.Clamp(GetSpeed(CurrentPreset), 0.01f, 100f);

        if (pauseAudioWhenPaused)
            AudioListener.pause = IsPaused;

        Changed?.Invoke();
    }

    private static bool SpacePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(KeyCode.Space);
#else
        return false;
#endif
    }
}
