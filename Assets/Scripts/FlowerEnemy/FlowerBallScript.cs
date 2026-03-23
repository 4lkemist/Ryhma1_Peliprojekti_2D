using UnityEngine;

public class FlowerBallScript : MonoBehaviour
{
    [SerializeField]
    public float speed = 5f;

    private string playerTag = "Player";

    private GameManagerUI gameManagerUI;
    private bool bulletType;

    private Rigidbody2D rb;




    void Start()
    {

        gameManagerUI = FindFirstObjectByType<GameManagerUI>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // bullet type if / else -- change bullet bahivour 
        if (bulletType)
        {
            // fire bullet
            transform.Translate(Vector3.left * speed * Time.deltaTime);
            rb.gravityScale = 0;


        }
        else
        {
            // normal bullet
            transform.Translate(Vector3.left * speed * Time.deltaTime);

        }


    }


    private void OnCollisionEnter2D(Collision2D collision)
    {

        //object hit player tag -- PLAYEE
        if (collision.gameObject.CompareTag(playerTag))
        {

            gameManagerUI.TakeDamageTrap1();
            Destroy(gameObject);

        }

        // object hit specific object to destroy -- WALL
        if (collision.gameObject.name == "TriggerDestroy")
        {

            Destroy(gameObject);
        }

    }

    public void SetBulletType(bool type)
    {
        bulletType = type;
    }

}
