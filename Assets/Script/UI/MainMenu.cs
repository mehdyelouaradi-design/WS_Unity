//Mehdy EL OUARADI
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public Canvas mainMenu;
    public Canvas OptionMenu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OptionMenu.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayButton()
    {
        SceneManager.LoadScene("Scene_Ennemy_Test");
    }
    public static void QuitButton()
    {

    }
    public void OptionButton()
    {
        mainMenu.enabled = false;
        OptionMenu.enabled = true;
    }

}
