using UnityEngine;
using System.Collections;

public class SceneSpawnPoint : MonoBehaviour
{
    [Tooltip("Optional: drag the Player here. if left empty, auto-finds GameObject with Player tag on Start.")]
    [SerializeField] private Transform player;

    [Tooltip("Also set this as the RespawnManager checkpoint so dying before reaching this spawn point will respawn the player here.")]
    [SerializeField] private bool alsoSetAsCheckpoint = true;

    [Tooltip("Zero out the player's velocity on spawn. Disable if you want to preserve velocity (e.g. for moving platforms).")]
    [SerializeField] private bool resetVelocity = true;

    [Tooltip("Refill the player's health on spawn.")]
    [SerializeField] private bool refillHealth = false;

    private void Start()
    {
        StartCoroutine(SpawnNextFrame());
    }

    private IEnumerator SpawnNextFrame()
    {
        yield return null;

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p !=null) player = p.transform;
        }

        if (player == null)
        {
            Debug.LogWarning("[SceneSpawnPoint] No Player found in scene - nothing to move");
            yield break;
        }

        player.position = transform.position;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.position = transform.position;
            if (resetVelocity)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }
        }

        if (alsoSetAsCheckpoint && RespawnManager.Instance != null)
        {
            RespawnManager.Instance.SetRespawnPoint(transform.position);
        }

        if (refillHealth && GameManager.Instance != null)
        {
            GameManager.Instance.Heal(GameManager.Instance.MaxHealth);
        }

        Debug.Log("[SceneSpawnPoint] Spawned player at " + transform.position);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.position, 0.35f);
        Gizmos.DrawLine(transform.position + Vector3.up * 0.5f, transform.position + Vector3.down * 0.5f);
        Gizmos.DrawLine(transform.position + Vector3.right * 0.5f, transform.position - Vector3.right * 0.5f);
    }

    
}
