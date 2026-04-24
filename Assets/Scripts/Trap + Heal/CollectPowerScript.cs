using UnityEngine;

public class CollectPowerScript : MonoBehaviour
{

    [SerializeField] private string PlayerTag = "Player";  // Tag used to identify the player
    private GameManagerUI gameManagerUI;  // Reference to UI manager script
    //[SerializeField] private ParticleSystem particlesPrefab;
    [Header("Destroy after collect")]
    [SerializeField] private bool destroyOnCollect = true;
    [SerializeField] private int powerAmount = 1; // How many power icons to add when collected
    [SerializeField] public bool triggeredByBox = false; // If true, cannot collect by touching, auto collect when box is destroyed also despawn after delay

    [Header("Bezier Points")]
    [SerializeField] private Transform pointA; // Start point
    [SerializeField] private Transform pointB; // Control point
    [SerializeField] private Transform pointC; // End point
    private Vector3 pointAPosition;
    private Vector3 pointBPosition;
    private Vector3 pointCPosition;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 0.5f; // Movement speed along curve
    [SerializeField] private float startDelay = 1f; // Delay before movement starts
    //[SerializeField] private bool moveOnStart = true; // Start moving automatically

    private bool collected = false; // Prevents multiple triggers
    private bool isMoivng = false; // Flag to control movement along the curve
    private float t = 0f; // Parameter for Bezier curve (0 to 1)


    private void Awake()
    {
        if (gameManagerUI == null)
        {
            gameManagerUI = FindFirstObjectByType<GameManagerUI>(); // Find GameManagerUI in the scene if not set in inspector
        }


    }

    private void Start()
    {
        pointAPosition = pointA.position;
        pointBPosition = pointB.position;
        pointCPosition = pointB.position;





        if (triggeredByBox)
        {
            StartCollectedMovement();
        }
    }



    private void Update()
    {
        if (!isMoivng) return;

        t += Time.deltaTime / moveSpeed;
        float curveTime = Mathf.Clamp01(t);

        transform.position = QuadraticBezier(pointAPosition, pointBPosition, pointCPosition, curveTime);

        if (t >= 1f)
        {
            isMoivng = false; // Stop moving when we reach the end of the curve
            FinishCollectedMovement();
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {

        if (collected) return;
        if (!triggeredByBox) // if not triggered by box, collect on player collision
        {
            // If this power-up is meant to be triggered by a box, ignore player collisions
            if (other.CompareTag(PlayerTag))
            {
                collected = true; // Mark as collected so it doesn't trigger again

                // Inform GameManager to add a power icon to the UI
                gameManagerUI.AddPower(powerAmount);

                StartCollectedMovement();


            }
        }

        /* --------------- Particle effect disabled ! 
        {
            
            Instantiate(particlesPrefab, transform.position, Quaternion.identity);

            gameObject.SetActive(false);
        // Add remove gameobject,, ---> no ghost objects


        }
        */

    }
    private void StartCollectedMovement()
    {
        StartCoroutine(StartMovementWithDelay());

    }

    private System.Collections.IEnumerator StartMovementWithDelay()
    {
        yield return new WaitForSeconds(startDelay);

        t = 0f;
        isMoivng = true;

        transform.position = pointAPosition;
    }
    private void FinishCollectedMovement()
    {
        if (destroyOnCollect)
        {
            Destroy(gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
    private Vector3 QuadraticBezier(Vector3 a, Vector3 b, Vector3 c, float time)
    {
        float u = 1f - time;
        return (u * u * a) + (2f * u * time * b) + (time * time * c);
    }



}
