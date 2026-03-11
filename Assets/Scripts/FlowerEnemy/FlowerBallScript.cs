using UnityEngine;

public class FlowerBallScript : MonoBehaviour
{
    [SerializeField]
    public float speed = 5f;


     private string playerTag = "Player";

    [SerializeField] private GameManagerUI gameManagerUI;
    
    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);


       
    }

     void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag)) 
        {
            Debug.Log("HIT PLAYER");
            gameManagerUI.TakeDamageTrap1();
        }
    }
     void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "TriggerDestroy")
        {
            Debug.Log("FLOWERBALL HIT WALL");
            Destroy (gameObject);
        }
        
    }

}
