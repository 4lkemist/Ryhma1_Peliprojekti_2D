using System.Collections;
using UnityEngine;

public class RockPlatform : MonoBehaviour
{
    [SerializeField] private float moveDistance = 3f;     // How far platform rises
    [SerializeField] private float moveSpeed = 5f;        // How fast platform rises
    [SerializeField] private float sideMoveDist = 1f;     // How far side platform rises (less)
    [SerializeField] private float sideSpawnOffset = 2f;  // How far to the side second platform spawns
    [SerializeField] private GameObject sidePrefab;       // Side platform prefab

    // Prevent side platform from spawning another side platform
    private bool isSidePlatform = false;

    
    private Vector3 spawnPosition;
    private float sideOffset;
    private bool hasSideSpawn = false;

    private void Start()
    {
        // Start rising movement
        StartCoroutine(RiseRoutine());
    }

    public void SetSideSpawn(GameObject prefab, Vector3 originPos, float offset)
    {
        // Store side spawn info for use after reaching target
        sidePrefab = prefab;
        spawnPosition = originPos;
        sideOffset = offset;
        hasSideSpawn = true;
    }

 

    private IEnumerator RiseRoutine()
    {
        // Save ground position before moving
        Vector3 groundPos = transform.position;
        Vector3 targetPos = groundPos + Vector3.up * moveDistance;

        // Move platform upward
        while (Vector3.Distance(transform.position, targetPos) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPos,
                moveSpeed * Time.deltaTime
            );
            yield return null;
        }

        // Snap to target
        transform.position = targetPos;

        if (!isSidePlatform && sidePrefab != null)
        {
            SpawnSidePlatform(groundPos);
        }
    }

    private void SpawnSidePlatform(Vector3 groundPos)
    {
        // Spawn side platform next to main platform at ground level
        Vector3 sidePos = new Vector3(
            groundPos.x + sideSpawnOffset,
            groundPos.y,
            0f
        );

        GameObject side = Instantiate(sidePrefab, sidePos, Quaternion.identity);

        // Set side platform to rise less and prevent infinite chain
        RockPlatform sideRock = side.GetComponent<RockPlatform>();
        if (sideRock != null)
        {
            sideRock.moveDistance = sideMoveDist;
            sideRock.isSidePlatform = true;
        }
    }
}