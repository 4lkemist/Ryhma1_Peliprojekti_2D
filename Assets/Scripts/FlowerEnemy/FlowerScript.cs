using UnityEngine;

public class FlowerScript : MonoBehaviour
{

    [SerializeField] private GameObject FlowerBullet;
    [SerializeField] private GameObject SpawnPoint;

    [Header("Speed and Delay for correct animation position for attack>")]
    [SerializeField] private float SpawnTimer;
    [SerializeField] private float SpawnDelay = 1f; 


    private Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>();

        
        InvokeRepeating("SpawnBall", SpawnDelay, SpawnTimer);
    }


    void SpawnBall()
    {

        animator.SetTrigger("IsAttackFlower");
        
        //var newBall = GameObject.Instantiate(FlowerBullet);
    }

    public void ShootBullet()
    {

        Instantiate(FlowerBullet, SpawnPoint.transform.position, Quaternion.identity);
    }
}
