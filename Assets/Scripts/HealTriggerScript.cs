using UnityEngine;

public class HealTriggerScript : MonoBehaviour
{

    [Header("Add Tag who trigger this Heal")]
    [SerializeField] private string playerTag = "Player";
    [Header("Add GameManager")]
    [SerializeField] private GameManagerUI gameManagerUI;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            Debug.Log("Heal triggered by player!");
            
            gameManagerUI.HealOrb1();


        }
    }
}
