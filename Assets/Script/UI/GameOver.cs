using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public void QuiteButton()
    {
        print("leave");

        Application.Quit();
    }
    public void RetryButton()
    {
        SceneManager.LoadScene("Main_Scene");
    }

}
