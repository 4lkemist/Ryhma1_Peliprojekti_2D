using UnityEngine;

public class HealTriggerScript : MonoBehaviour
{

    [Header("Add Tag who trigger this Heal")]
    [SerializeField] private string playerTag = "Player";
    //[Header("Add GameManager")]
    //[SerializeField] private GameManagerUI gameManagerUI;
     // Example of taking damage, replace with actual damage value or method call as needed

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            Debug.Log("Heal triggered by player!");
            
            GameManager.Instance.Heal(20f); // Example of healing, replace with actual heal value or method call as needed
            gameObject.SetActive(false);

        }
    }
}
