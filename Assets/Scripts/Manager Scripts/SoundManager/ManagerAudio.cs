using UnityEngine;

public class ManagerAudio : MonoBehaviour //observer
{
    [SerializeField] AudioClip gameOverClip;
    
    AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        GameEvents.OnGameOver += PlaygameOverSound;
    }

    private void OnDisable()
    {
        GameEvents.OnGameOver -= PlaygameOverSound;
        
    }

    void PlaygameOverSound()
    {
        audioSource.PlayOneShot(gameOverClip);
    }
}
