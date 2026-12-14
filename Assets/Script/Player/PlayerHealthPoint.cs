using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealthPoint : MonoBehaviour
{
    public float health;
    private GameSpeedController speedController;

    [SerializeField] private GameObject AliveCanva;
    [SerializeField] private GameObject GameOverScreen;
    void Start()
    {
        speedController = FindFirstObjectByType<GameSpeedController>();
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Ennemis"))
        {
            health--; 
            print(health); 
            if (health <= 0)
            {
                OnDeath();
            }
        }
    }
    public void OnDeath()
    {
        
        speedController.SetPaused(true);
        AliveCanva.SetActive(false);
        print("dead");
        SceneManager.LoadScene("GameOverScene");
    }
    
}
