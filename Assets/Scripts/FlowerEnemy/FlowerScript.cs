using UnityEngine;

public class FlowerScript : MonoBehaviour
{

    [SerializeField] private GameObject FlowerBullet;
    [SerializeField] private GameObject SpawnPoint;

    [Header("Speed and Delay for correct animation position for attack>")]
    [SerializeField] private float SpawnTimer; // toimiva on 2.5 sec
    [SerializeField] private float SpawnDelay = 1f; // toimiva on 1 sec.

    [Header("Here Ball Types, false : normal | true : fire")]
    [SerializeField] public bool bulletType = false;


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

        //Instantiate(FlowerBullet, SpawnPoint.transform.position, Quaternion.identity);
        GameObject bullet = Instantiate(FlowerBullet, SpawnPoint.transform.position, Quaternion.identity);

        FlowerBallScript bulletScript = bullet.GetComponent<FlowerBallScript>();
        bulletScript.SetBulletType(bulletType);
    }

    public void BulletType()
    {
        bulletType = false;
    }

}
