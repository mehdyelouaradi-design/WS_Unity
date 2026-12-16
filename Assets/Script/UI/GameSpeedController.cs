//COUSIN Pierre
using System;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.UI;
#endif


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
    [SerializeField] private GameObject MenuPause;
    [SerializeField] private GameObject Hud;
    [SerializeField] private EventSystem _eventSystem;

    [SerializeField] private Button halfClicked;
    [SerializeField] private Button normalClicked;
    [SerializeField] private Button doubleClicked;
    [SerializeField] private Button maxClicked;

    [SerializeField] private Sprite spr_halfClicked;
    [SerializeField] private Sprite spr_normalClicked;
    [SerializeField] private Sprite spr_doubleClicked;
    [SerializeField] private Sprite spr_maxClicked;

    private Sprite halfbaseImage;
    private Sprite normalImage;
    private Sprite doubleImage;
    private Sprite maxImage;
    public bool IsPaused { get; private set; }
    public SpeedPreset CurrentPreset { get; private set; }

   
    public float ElapsedGameTime { get; private set; }

    public event Action Changed;

    private void Awake()
    {
         halfbaseImage = halfClicked.image.sprite;
         normalImage = normalClicked.image.sprite;
         doubleImage = doubleClicked.image.sprite;
         maxImage = maxClicked.image.sprite;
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
       
        if (!IsPaused)
            ElapsedGameTime += Time.deltaTime;

        if (enableSpaceHotkey && SpacePressed())
        {
           TogglePause();
        }
            
    }

    private void OnDestroy()
    {
        if (Instance != this) return;

        Time.timeScale = 1f;
        AudioListener.pause = false;
        Instance = null;
    }

    

    public void TogglePause() => SetPaused(!IsPaused);

    public void SetPaused(bool paused)
    {
        IsPaused = paused;
        
        Apply();
    }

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
            case SpeedPreset.Half:
                halfClicked.image.sprite = spr_halfClicked;
                normalClicked.image.sprite = normalImage;
                doubleClicked.image.sprite = doubleImage;
                maxClicked.image.sprite = maxImage;
                return halfSpeed;
                
            case SpeedPreset.Double: 
                doubleClicked.image.sprite = spr_doubleClicked;
                normalClicked.image.sprite = normalImage;
                halfClicked.image.sprite = halfbaseImage;
                maxClicked.image.sprite = maxImage;
                return doubleSpeed;
            case SpeedPreset.Max:
                maxClicked.image.sprite = spr_maxClicked;
                normalClicked.image.sprite = normalImage;
                halfClicked.image.sprite = halfbaseImage;
                doubleClicked.image.sprite = doubleImage;
                return maxSpeed;
            default:
                normalClicked.image.sprite = spr_normalClicked;
                maxClicked.image.sprite = maxImage;
                halfClicked.image.sprite = halfbaseImage;
                doubleClicked.image.sprite = doubleImage;
                return normalSpeed;
        }
    }

   

    private void Apply()
    {
        Time.timeScale = IsPaused ? 0f : Mathf.Clamp(GetSpeed(CurrentPreset), 0.01f, 100f);

        if (pauseAudioWhenPaused)
            AudioListener.pause = IsPaused;

        Changed?.Invoke();
    }
    public void PauseButton()
    {
        Debug.Log("PauseButton appelé, menu = " + MenuPause, MenuPause);
        TogglePause();
        MenuPause.SetActive(true);
        if (Hud != null) Hud.SetActive(false);
    }
    private static bool SpacePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return InputSystem.actions != null && InputSystem.actions["Pause"].WasPressedThisFrame();
#elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(KeyCode.Space);
#else
        return false;
#endif
    }
}
