using UnityEngine;

public class TrapTriggerScript : MonoBehaviour
{


    [Header("Add Tag who trigger this trap")]
    [SerializeField] private string playerTag = "Player"; // koodissa määritetty valmiiksi. inspectorissa voi vaihtaa.

    // game manager liitetty jolla päästään toiseen scriptiin.  " triggerin sisällä"
    [Header("Add GameManager")]
    [SerializeField] private GameManagerUI gameManagerUI;

    //scriptin triggeri osuu mihin ... "playerTag --> player " tagiin. 
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            Debug.Log("Trap triggered by player!");
            
            gameManagerUI.TakeDamageTrap1();


        }
    }
}
