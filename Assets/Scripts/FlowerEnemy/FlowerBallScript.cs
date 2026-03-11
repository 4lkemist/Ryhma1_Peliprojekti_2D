using UnityEngine;

public class FlowerBallScript : MonoBehaviour
{
    [SerializeField]
    public float speed = 5f;


     private string playerTag = "Player";

    private GameManagerUI gameManagerUI;
    
    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);


       
    }

    void Start()
    {
        gameManagerUI = FindFirstObjectByType<GameManagerUI>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(playerTag))
        {
            if (gameManagerUI != null)
            {
                gameManagerUI.TakeDamageTrap1();
                Destroy(gameObject);
            }

            Debug.Log("Trap triggered by player!");

            gameManagerUI.TakeDamageTrap1();
            
        }
        if (collision.gameObject.name == "TriggerDestroy")
        {
            Debug.Log("FLOWERBALL HIT WALL");
            Destroy (gameObject);
        }
        
    }

}
