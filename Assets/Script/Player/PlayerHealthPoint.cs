using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealthPoint : MonoBehaviour
{
    public float health;
    private GameSpeedController speedController;

    [SerializeField] private Slider healthSlider;
    [SerializeField] private GameObject AliveCanva;
    [SerializeField] private GameObject GameOverScreen;

    void Start()
    {
        speedController = FindFirstObjectByType<GameSpeedController>();

        // La vie de départ (réglée dans l'Inspector) sert de vie maximum
        healthSlider.minValue = 0;
        healthSlider.maxValue = health;
        healthSlider.value = health;
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Ennemis"))
        {
            health--;
            healthSlider.value = health; // met à jour la barre
            print(health);

            if (health <= 0)
            {
                OnDeath();
            }
        }
    }

    public void OnDeath()
    {
        SceneManager.LoadScene("GameOverScene");
        print("dead");
    }
}