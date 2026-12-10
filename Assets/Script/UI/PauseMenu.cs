using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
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
    public void ContinueButton()
    {
        GameSpeedController.Instance.SetPaused(false);
    }
}