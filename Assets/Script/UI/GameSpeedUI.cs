//COUSIN Pierre
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;
using SpeedPreset = GameSpeedController.SpeedPreset;


public class GameSpeedUI : MonoBehaviour
{
    [Header("Barre du haut")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private Button pauseButton;
    [SerializeField] private TMP_Text pauseLabel;
    [Tooltip("Ce bouton affiche / cache le panneau de vitesse.")]
    [FormerlySerializedAs("settingsButton")]
    [SerializeField] private Button speedPanelButton;
    [SerializeField] private Button exitButton;

    [Header("Symboles pause / lecture (remplace par des sprites si tu veux)")]
    [SerializeField] private string pauseSymbol = "II";
    [SerializeField] private string playSymbol = ">";

    [Header("Panneau « Vitesse de jeu »")]
    [SerializeField] private GameObject speedPanel;
    [SerializeField] private Button halfButton;
    [SerializeField] private Button normalButton;
    [SerializeField] private Button doubleButton;
    [SerializeField] private Button maxButton;

    [SerializeField] private GameObject SoundPannel;
    

    [Header("Couleurs")]
    [SerializeField] private Color idleColor = new Color(0.16f, 0.20f, 0.27f, 1f);
    [SerializeField] private Color selectedColor = new Color(0.00f, 0.53f, 0.80f, 1f);

    [Header("Événements")]
    [Tooltip("Appelé en plus de la fermeture du jeu (ex. retour au menu).")]
    [SerializeField] private UnityEvent onExitClicked;

    private GameSpeedController controller;
    private int lastShownSecond = -1;

    private void Start()
    {
        controller = GameSpeedController.Instance;
        if (controller == null)
        {
            Debug.LogError("GameSpeedUI : aucun GameSpeedController dans la scène.", this);
            enabled = false;
            return;
        }

        Bind(pauseButton, controller.TogglePause);
        Bind(speedPanelButton, ToggleSpeedPanel);
        Bind(exitButton, Quit);

        Bind(halfButton,   () => controller.SetPreset(SpeedPreset.Half));
        Bind(normalButton, () => controller.SetPreset(SpeedPreset.Normal));
        Bind(doubleButton, () => controller.SetPreset(SpeedPreset.Double));
        Bind(maxButton,    () => controller.SetPreset(SpeedPreset.Max));

        // Le panneau reste caché tant qu'on n'a pas cliqué sur son bouton
        if (speedPanel != null) speedPanel.SetActive(false);

        controller.Changed += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        if (controller != null) controller.Changed -= Refresh;
    }

    private void Update()
    {
        int seconds = Mathf.FloorToInt(controller.ElapsedGameTime);
        if (seconds == lastShownSecond) return;

        lastShownSecond = seconds;
        if (timerText != null) timerText.text = FormatTime(seconds);
    }

    private void Refresh()
    {
        if (pauseLabel != null)
            pauseLabel.text = controller.IsPaused ? playSymbol : pauseSymbol;

        Highlight(halfButton,   controller.CurrentPreset == SpeedPreset.Half);
        Highlight(normalButton, controller.CurrentPreset == SpeedPreset.Normal);
        Highlight(doubleButton, controller.CurrentPreset == SpeedPreset.Double);
        Highlight(maxButton,    controller.CurrentPreset == SpeedPreset.Max);
    }

    private void Highlight(Button button, bool selected)
    {
        if (button != null && button.image != null)
            button.image.color = selected ? selectedColor : idleColor;
    }

    private void ToggleSpeedPanel()
    {
        if (speedPanel != null)
        {
            speedPanel.SetActive(!speedPanel.activeSelf);
            SoundPannel.SetActive(false);
        }
    }

    private void Quit()
    {
        onExitClicked?.Invoke();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private static void Bind(Button button, UnityAction action)
    {
        if (button != null) button.onClick.AddListener(action);
    }

    private static string FormatTime(int totalSeconds)
    {
        int h = totalSeconds / 3600;
        int m = totalSeconds % 3600 / 60;
        int s = totalSeconds % 60;
        return h > 0 ? $"{h:00}:{m:00}:{s:00}" : $"{m:00}:{s:00}";
    }

    public void SoundButton()
    {
        SoundPannel.SetActive(true);
        speedPanel.SetActive(false);
    }

}
