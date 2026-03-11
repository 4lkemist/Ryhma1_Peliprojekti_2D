using UnityEngine;

public class FlowerScript : MonoBehaviour
{

    [SerializeField] private GameObject FlowerBullet;
    [SerializeField] private GameObject SpawnPoint;

    [SerializeField] private float SpawnTimer;
    
    void Start()
    {
        InvokeRepeating("SpawnBall", SpawnTimer, SpawnTimer);
    }


    void SpawnBall()
    {
        Instantiate(FlowerBullet, SpawnPoint.transform.position, Quaternion.identity);
        //var newBall = GameObject.Instantiate(FlowerBullet);
    }
}
