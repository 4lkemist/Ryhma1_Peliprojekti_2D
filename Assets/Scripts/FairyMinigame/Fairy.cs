using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Fairy : MonoBehaviour
{
    [Header("Fairy components")]
    [SerializeField] Rigidbody2D rb;
    //public PlayerInput playerInput;

    [Header("Fairy speed")]
    [SerializeField] float speed;

    private float horizontal;

    public KeyManager km; // referencing the KeyManager that is in the scene

    public Image[] lives;
    public int livesRemaining;
    // 3 lives - 3 heart images (0, 1, 2)
    // 2 lives - 2 heart images (0, 1, [2])
    // 1 life - 1 heart image (0, [1], [2])
    // 0 lives 0 heart images ([0], [1], [2]) Game Over

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }


    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontal * speed, rb.linearVelocity.y);
    }

    public void Move(InputAction.CallbackContext context)
    {
        horizontal = context.ReadValue<Vector2>().x;
    }

    public void LoseLife()
    {
        // decrease lives remaining
        livesRemaining--;
        // hide hearts as lives are lost
        lives[livesRemaining].enabled = false;
        // when all lives are lost, lose minigame
        if (livesRemaining == 0)
        {
            Debug.Log("You lost haha too bad");
            Destroy(gameObject);
        }

    }

    // below is the logic for key collection and making the number in the UI go down as keys are collected
    private void OnTriggerEnter2D(Collider2D other)
    {
        // when player touches a key, this will happen below
        if(other.gameObject.CompareTag("Key"))
        {
            km.keyCount--; // make the key count in the UI go down by 1
            Debug.Log("Player collected a key!"); // Debug.Log message saying that player has collected a key
            Destroy(other.gameObject); // Destroy the key gameObject aka "collect it"
        }

        if (other.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("OUCHIEEEEEEE THAT FUCKIN HURT");
            LoseLife();
            Destroy(other.gameObject);
        }
    }
}
