using UnityEngine;

public class RockBehaviorScript : MonoBehaviour
{
    [SerializeField] private GameObject brokenRock; // 

    [Header("Add Tag who trigger this trap")]
    [SerializeField] private string playerTag = "Player";

    [Header("Trap Damage")]
    [SerializeField] private float damageAmount = 100f; // Damage dealt to player
    [SerializeField] float destroyDelay = 3f; // Time before broken rock is destroyed


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag)) // Check If PlayerTag
        {

            SetToBroken();
            Debug.Log("Trap triggered by player!");

            GameManager.Instance.TakeDamage(damageAmount, transform.position); // Deal Damage

        }

        else if (other.gameObject.layer == LayerMask.NameToLayer("Ground")) // check if Ground layer
        {
            Debug.Log("Hit ground");

            SetToBroken();

        }
    }

    public void SetToBroken()
    {
        // Copy Position for CrackRock. So impact position is same
        // Pivot point is Fucked so thats why Only Y - position
        Vector3 pos = brokenRock.transform.position;
        pos.y = transform.position.y;
        brokenRock.transform.position = pos;

        brokenRock.SetActive(true); // Active rock peaces
        
        gameObject.SetActive(false); // Disable original rocl
        Destroy(transform.parent.gameObject, destroyDelay); // Activate timer
    }




}
