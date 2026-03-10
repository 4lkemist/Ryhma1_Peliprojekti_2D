using UnityEngine;

public class FlowerBallScript : MonoBehaviour
{
    [SerializeField]
    public float speed = 5f;


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);


       
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "TriggerDestroy")
        {
            Debug.Log("FLOWERBALL HIT WALL");
            Destroy (gameObject);
        }
        
    }

}
