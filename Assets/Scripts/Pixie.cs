using UnityEngine;

public class Pixie : MonoBehaviour
{

    [Header("Pixie settings")]

    public Transform player;
    public Vector2 offset = new Vector2(-0.5f, 0.5f);
    public float maxDistance = 5f;
    public float moveSpeed = 2f;
    public float bobAmplitude = 0.5f;
    public float bobSpeed = 2f;

    private Player playerScript;
    private Vector3 velocity;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    { 
        playerScript = player.GetComponent<Player>();
        
        
    }

    // Update is called once per frame
    void Update()
    {
        int facing = playerScript.FacingDirection;
        Vector3 targetPosition = player.position + new Vector3(offset.x * facing, offset.y, 0);

        targetPosition.y += Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;

        float distance = Vector3.Distance(transform.position, targetPosition);
        if (distance > maxDistance)
        {
            transform.position = targetPosition;
        }
        else
        {
            transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, 1f / moveSpeed);
        }

    }
}
