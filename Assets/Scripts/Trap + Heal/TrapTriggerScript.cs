using UnityEngine;

public class TrapTriggerScript : MonoBehaviour
{


    [Header("Add Tag who trigger this trap")]
    [SerializeField] private string playerTag = "Player"; // koodissa m��ritetty valmiiksi. inspectorissa voi vaihtaa.

    [Header("Add Damaage Amount")]
    [SerializeField] private float damageAmount = 50f; // koodissa m��ritetty valmiiksi. inspectorissa voi vaihtaa.

    // game manager liitetty jolla p��st��n toiseen scriptiin.  " triggerin sis�ll�"
    //[Header("Add GameManager")]
    //[SerializeField] private GameManagerUI gameManagerUI;



    //scriptin triggeri osuu mihin ... "playerTag --> player " tagiin. 
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            Debug.Log("Trap triggered by player!");
            
            GameManager.Instance.TakeDamage(damageAmount); // Example of taking damage, replace with actual damage value or method call as needed


        }
    }
}
