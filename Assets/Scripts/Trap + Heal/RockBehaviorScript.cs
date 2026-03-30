using UnityEngine;

public class RockBehaviorScript : MonoBehaviour
{
    [SerializeField] private GameObject brokenRock; // 

    [Header("Add Tag who trigger this trap")]
    [SerializeField] private string playerTag = "Player";

    [Header("Trap Damage")]
    [SerializeField] private float damageAmount = 100f; // Change damage valua

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {

            SetToBroken();
            Debug.Log("Trap triggered by player!");

            GameManager.Instance.TakeDamage(damageAmount); // Example of taking damage, replace with actual damage value or method call as needed


        }
    }

    public void SetToBroken()
    {
        brokenRock.SetActive(true); // active rock peaces
        gameObject.SetActive(false); // disable original rocl
    }




}
