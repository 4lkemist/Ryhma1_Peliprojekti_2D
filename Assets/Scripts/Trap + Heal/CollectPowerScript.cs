using System.Collections.Generic;
using UnityEngine;

public class CollectPowerScript : MonoBehaviour
{

    [SerializeField] private string PlayerTag = "Player";
    [SerializeField] private GameManagerUI gameManager;
    [SerializeField] private ParticleSystem particlesPrefab;
 


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(PlayerTag))
        {
            gameManager.AddObject(gameObject);
            Instantiate(particlesPrefab, transform.position, Quaternion.identity);

            gameObject.SetActive(false);
        }
        
    }
}
