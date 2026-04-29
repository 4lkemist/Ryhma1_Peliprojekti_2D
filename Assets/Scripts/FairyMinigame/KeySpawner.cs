using UnityEngine;

public class KeySpawner : MonoBehaviour
{
    //The line below this comment adds a slot in Unity inspector, where you can place the object you want the spawner to spawn
    public GameObject[] collectibles;

    public GameObject[] obstacle;

    // The spawnInterval determines the how long of a break the spawner has before it spawns another object. Can be adjusted in the inspector
    public float spawnInterval;

    public float spawnIntervalObstacle;

    // spawnAmount determines how many objects will be spawned at the same time upon spawn event triggering
    public int spawnAmount;

    // this is for how many falling hazards will be spawned upon activation of the spawn event
    public int spawnAmountObstacle;

    // This is just fetching the boxcollider of the spawner, which is set to trigger
    private BoxCollider2D box;


    void Start()
    {
        box = GetComponent<BoxCollider2D>();

        // The line below is calling the void spawn method repeatedly in a set interval. This is determined by what value you have given to the spawnInterval
        InvokeRepeating(nameof(Spawn), 0f, spawnInterval);

        // spawnInterval for the falling hazards
        InvokeRepeating(nameof(SpawnObstacle), 0f, spawnIntervalObstacle);

        //Ignore the comment below, it was me just trying to make some extra randomness to the spawning
        //Invoke(nameof(Spawn), Random.Range(0.5f, 5f), spawnInterval);
    }

    void Spawn()
    {
        // the for function below makes it so that the spawning of the objects will be picked at random
        // the first line inside for section calls for the Vector2 GetRandomPointInBounds function below this void Spawn function
        for (int i = 0; i < spawnAmount; i++)
        {
            // Call for the spawn position pick function
            Vector2 spawnPos = GetRandomPointInBounds();

            // Spawn the object
            GameObject obj = Instantiate(collectibles[Random.Range(0, collectibles.Length)], spawnPos, Quaternion.identity);
        }
    }

    void SpawnObstacle()
    {
        for (int i = 0; i < spawnAmountObstacle; i++)
        {
            // Call for the spawn position pick function
            Vector2 spawnPos = GetRandomPointInBounds();

            // Spawn the object
            GameObject obj = Instantiate(obstacle[Random.Range(0, obstacle.Length)], spawnPos, Quaternion.identity);
        }
    }


    // This function when called upon, chooses spawn points for the objects inside the spawner borders
    Vector2 GetRandomPointInBounds()
    {
        Bounds bounds = box.bounds;

        float x = Random.Range(bounds.min.x, bounds.max.x);
        //float y = bounds.max.y;
        float y = Random.Range(bounds.min.y, bounds.max.y);

        return new Vector2(x, y);
    }
}
