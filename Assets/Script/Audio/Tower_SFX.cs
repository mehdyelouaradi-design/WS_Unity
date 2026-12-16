//Julien DI BIN

using UnityEngine;

public class TowerSFX : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] protected AudioClip shootSound;
    [SerializeField, Range(0f, 1f)] protected float shootVolume = 0.5f;

    protected void PlayShootSound()
    {
        AudioManager.Instance.PlaySFX(shootSound, shootVolume);
    }
}