using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject firstButton;
    [SerializeField] private GameObject Codex;
    [SerializeField] private GameObject hud;

    private InputAction navigate;
    private InputAction pointerMove;
    private InputActionReference navigateRef;
    private InputActionReference submitRef;
    public bool InPauseMenu;

    private void Awake()
    {
        navigate = InputSystem.actions["UI/Navigate"];
        pointerMove = InputSystem.actions["UI/PointerMove"];
        navigateRef = InputActionReference.Create(navigate);
        submitRef = InputActionReference.Create(InputSystem.actions["UI/Submit"]);

    }
    private void OnEnable()
    {
        if (EventSystem.current.TryGetComponent(out InputSystemUIInputModule module))
        {
            module.move = navigateRef;
            module.submit = submitRef;
        }
        InPauseMenu = true;
        GameSpeedController.Instance.SetPaused(true);
    }
    private void OnDisable()
    {
        Debug.Log("Fermé par :\n" + System.Environment.StackTrace, this);
        if (EventSystem.current == null) return;

        if (EventSystem.current.TryGetComponent(out InputSystemUIInputModule module))
        {
            module.move = null;
            module.submit = null;

        }
        EventSystem.current.SetSelectedGameObject(null);
        InPauseMenu = false;
    }
    private void Update()
    {
        if (navigate.WasPressedThisFrame())
        {
            if (EventSystem.current.currentSelectedGameObject == null)
                EventSystem.current.SetSelectedGameObject(firstButton);
        }
        else if (pointerMove.ReadValue<Vector2>().sqrMagnitude > 0.01f)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

    }
    public void Retry()
    {
        GameSpeedController.Instance.SetPaused(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void QuitButton()
    {
        Application.Quit();
    }


    public void CodexButton()
    {
        Codex.SetActive(true);
        gameObject.SetActive(false);
    }
    public void ContinueButton()
    {
        GameSpeedController.Instance.SetPaused(false);
        hud.SetActive(true);
        gameObject.SetActive(false);
    }
}