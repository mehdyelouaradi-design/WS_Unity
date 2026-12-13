using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioSource MusicSource;
    [SerializeField] private Slider volumeSlideBar;
    void Start()
    {
        volumeSlideBar.value = 0.5f;
    }

    void Update()
    {
       MusicSource.volume =  volumeSlideBar.value;
    }

    public void MuteVolume()
    {
        volumeSlideBar.value = 0;
    }
}
