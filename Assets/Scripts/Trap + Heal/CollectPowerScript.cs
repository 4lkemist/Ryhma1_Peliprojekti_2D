using UnityEngine;

public class CollectPowerScript : MonoBehaviour
{

    [SerializeField] private string PlayerTag = "Player";  // Tag used to identify the player
    [SerializeField] private GameManagerUI gameManagerUI;  // Reference to UI manager script
    //[SerializeField] private ParticleSystem particlesPrefab;
    [Header("Destroy after collect")]
    [SerializeField] private bool destroyOnCollect = true;

    private bool collected = false; // Prevents multiple triggers



    //script find trigger


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        if (other.CompareTag(PlayerTag))
        {
            collected = true; // Mark as collected so it doesn't trigger again

            // Inform GameManager to add a power icon to the UI
            gameManagerUI.AddPower();

            // Remove or hide the object from the scene
            if (destroyOnCollect)
            {
                Destroy(gameObject); // Completely remove object
            }
            else
            {
                gameObject.SetActive(false); // Just disable it
            }
        }

        /* --------------- Particle effect disabled ! 
        {
            
            Instantiate(particlesPrefab, transform.position, Quaternion.identity);

            gameObject.SetActive(false);
        // Add remove gameobject,, ---> no ghost objects


        }
        */ 

    }
}
