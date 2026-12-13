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

    private InputAction navigate;
    private InputAction pointerMove;
    private InputActionReference navigateRef;
    private InputActionReference submitRef;

    private void Awake()
    {
        navigate = InputSystem.actions["UI/Navigate"];
        pointerMove = InputSystem.actions["UI/PointerMove"];
        navigateRef = InputActionReference.Create(navigate);
        submitRef = InputActionReference.Create(InputSystem.actions["UI/Submit"]);

    }
    private void OnEnable()
    {
        if(EventSystem.current.TryGetComponent(out InputSystemUIInputModule module))
        {
            module.move = navigateRef;
            module.submit = submitRef;
        }
    }
    private void OnDisable()
    {
        if (EventSystem.current == null) return;

        if (EventSystem.current.TryGetComponent(out InputSystemUIInputModule module))
        {
            module.move = null;
            module.submit = null;

        }
        EventSystem.current.SetSelectedGameObject(null);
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
    public void OptionButton()
    {

    }

    public void CodexButton()
    {

    }
    public void ContinueButton()
    {
        GameSpeedController.Instance.SetPaused(false);
    }
}