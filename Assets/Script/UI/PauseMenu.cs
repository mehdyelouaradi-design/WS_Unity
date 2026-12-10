using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    private GameOver Ui;
    private GameSpeedController speedController;
    [SerializeField] private GameObject pauseMenuUi;
    [SerializeField] private GameObject Hud;

    private void Start()
    {
        speedController = FindFirstObjectByType<GameSpeedController>();
        Ui = FindFirstObjectByType<GameOver>();
        pauseMenuUi.SetActive(false);
    }
    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void QuitButton()
    {
        Application.Quit();
    }
    public void OptionButton()
    {

    }
    public void ContinueButton()
    {
        speedController.SetPaused(false);
        pauseMenuUi.SetActive(false);
        Hud.SetActive(true);
    }
}