using UnityEngine;

public class FlowerScript : MonoBehaviour
{

    [SerializeField] private GameObject FlowerBullet;

    [SerializeField] private float SpawnTimer;
    
    void Start()
    {
        InvokeRepeating("SpawnBall", SpawnTimer, SpawnTimer);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnBall()
    {
        var newBall = GameObject.Instantiate(FlowerBullet);
    }
}
