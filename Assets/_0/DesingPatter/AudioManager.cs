using UnityEngine;
public class AudioManager : MonoBehaviour // OBSERVER 
{
   
    [SerializeField] AudioClip gameOverClip;

    AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        GameEvents.OnGameOverEvent += PlayerGameOverSound; // Subscribe to the event when the script is enabled
    }

    void OnDisable()
    {
        GameEvents.OnGameOverEvent -= PlayerGameOverSound; // Unsubscribe from the event when the script is disabled to prevent memory leaks
    }
    void PlayerGameOverSound()
    {
        audioSource.PlayOneShot(gameOverClip);
    }
}





/* VERSIO 1
public class AudioManager : MonoBehaviour // OBSERVER 
{
    [SerializeField] Publisher publisher; // Reference to Player
    [SerializeField] AudioClip gameOverClip;

    AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        if(audioSource != null) publisher.OnPlayerCrashed += PlayerGameOverSound; // Subscribe to the event when the script is enabled
    }

    void OnDisable()
    {
        if (audioSource != null) publisher.OnPlayerCrashed += PlayerGameOverSound; // Unsubscribe from the event when the script is disabled to prevent memory leaks
    }
    void PlayerGameOverSound()
    {
        audioSource.PlayOneShot(gameOverClip);
    }
}
*/