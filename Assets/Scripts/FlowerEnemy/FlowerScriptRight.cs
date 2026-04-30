using UnityEngine;

public class FlowerScriptRight : MonoBehaviour, IDamageable
{

    [SerializeField] private GameObject FlowerBullet;
    [SerializeField] private GameObject SpawnPoint;

    [Header("Speed and Delay for correct animation position for attack>")]
    [SerializeField] private float SpawnTimer; // toimiva on 2.5 sec
    [SerializeField] private float SpawnDelay = 1f; // toimiva on 1 sec.

    [Header("Here Ball Types, false : normal | true : fire")]
    [SerializeField] public bool bulletType = false;

    [Header("Health")]
    public int MaxHealth = 3;
    private int currentHealth;


    private Animator animator;
    private DamageFlash damageFlash;
    void Start()
    {
        animator = GetComponent<Animator>();
        damageFlash = GetComponentInChildren<DamageFlash>();
        currentHealth = MaxHealth;

        InvokeRepeating("SpawnBall", SpawnDelay, SpawnTimer);
        
       
    }


    void SpawnBall()
    {

        animator.SetTrigger("IsAttackFlower");

    }

    public void ShootBullet()
    {

        //Instantiate(FlowerBullet, SpawnPoint.transform.position, Quaternion.identity);
        GameObject bullet = Instantiate(FlowerBullet, SpawnPoint.transform.position, Quaternion.identity);

        FlowerBallScriptRight bulletScript = bullet.GetComponent<FlowerBallScriptRight>();
        bulletScript.SetBulletType(bulletType);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log($"{gameObject.name} took {damage} damage. Health: {currentHealth}/{MaxHealth}");
        damageFlash?.CallDamageFlash();
        // Destroy the enemy when health reaches zero
        if (currentHealth <= 0) Destroy(gameObject);
    }







    public void BulletType()
    {
        bulletType = false;
    }




}
