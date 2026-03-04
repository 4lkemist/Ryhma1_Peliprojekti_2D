using UnityEngine;

public class TrapTriggerScript : MonoBehaviour
{
    

    [Header("Add Tag who trigger this trap")]
    [SerializeField] private string playerTag = "Player";
    [Header("Add GameManager")]
    [SerializeField] private GameManagerUI gameManagerUI;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            Debug.Log("Trap triggered by player!");
            
            gameManagerUI.TakeDamageTrap1();


        }
    }
}
