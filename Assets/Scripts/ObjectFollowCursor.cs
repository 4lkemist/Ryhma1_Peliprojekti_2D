using UnityEngine;
using System.Collections.Generic;

public class ObjectFollowCursor : MonoBehaviour
{

    // pyysin chatgpt tässä 
    [Header("Particle Settings")]
    [SerializeField] private GameObject particlePrefab;
    [SerializeField] private int maxParticles = 5;
    [SerializeField] private float spawnDelay = 0.1f;

    private List<GameObject> particlePool = new List<GameObject>();
    private int currentIndex = 0;

    private float timer;

    void Start()
    {
        // Create Items in Hierarchu... how many
        for (int i = 0; i < maxParticles; i++)
        {
            GameObject obj = Instantiate(particlePrefab);
           
            particlePool.Add(obj);
        }
    }

    void Update()
    {

        // timer for per spawn
        timer += Time.deltaTime;

        if (timer >= spawnDelay)
        {
            SpawnParticle();
            timer = 0f;
        }
    }

    void SpawnParticle()
    {
        Vector3 mousePosition = Input.mousePosition;
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
        worldPosition.z = 0f; // 2D game.. particles not behind camera etc. 

        GameObject particle = particlePool[currentIndex];

        particle.transform.position = worldPosition;
        
        // for pool inside ^
        currentIndex++;

        if (currentIndex >= maxParticles)
            currentIndex = 0;
    }
}