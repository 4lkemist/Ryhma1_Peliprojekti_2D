using UnityEngine;

public class Enemy : MonoBehaviour
{

    public Transform Player;

    public float ChaseSpeed;
    public float AggroDistance;
    public float StopDistance;


    
    void Start()
    {
        // Auto-find the player if not assigned (needed for spawned enemies)
        if (Player == null)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null) Player = playerObj.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector2.Distance(transform.position, Player.position);

        if (distance > AggroDistance || distance <= StopDistance) return;

        transform.position = Vector2.MoveTowards(transform.position, Player.position, ChaseSpeed * Time.deltaTime);
    }
}
