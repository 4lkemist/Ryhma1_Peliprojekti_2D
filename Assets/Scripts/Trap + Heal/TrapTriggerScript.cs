using UnityEngine;

public class TrapTriggerScript : MonoBehaviour
{


    [Header("Add Tag who trigger this trap")]
<<<<<<< Updated upstream
    [SerializeField] private string playerTag = "Player"; // koodissa määritetty valmiiksi. inspectorissa voi vaihtaa.

    // game manager liitetty jolla päästään toiseen scriptiin.  " triggerin sisällä"
    [Header("Add GameManager")]
    [SerializeField] private GameManagerUI gameManagerUI;
=======
    [SerializeField] private string playerTag = "Player"; // koodissa mï¿½ï¿½ritetty valmiiksi. inspectorissa voi vaihtaa.
    [Header("Add Tag who trigger this trap")]
    [SerializeField] private float damageAmount = 50f;

    // game manager liitetty jolla pï¿½ï¿½stï¿½ï¿½n toiseen scriptiin.  " triggerin sisï¿½llï¿½"
    //[Header("Add GameManager")]
    //[SerializeField] private GameManagerUI gameManagerUI;


>>>>>>> Stashed changes

    //scriptin triggeri osuu mihin ... "playerTag --> player " tagiin. 
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            Debug.Log("Trap triggered by player!");
            
<<<<<<< Updated upstream
            gameManagerUI.TakeDamageTrap1();
=======
            GameManager.Instance.TakeDamage(damageAmount); // Example of taking damage, replace with actual damage value or method call as needed
>>>>>>> Stashed changes


        }
    }
}
