using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class PowerBoxScript : MonoBehaviour// ,IDamageable
{
    

    [Header("Box Behaviour")]
    [SerializeField] private bool canBounce = true; // set bounce true on start change on inspector
    [SerializeField] private bool damagedByHit = true; // if true player attack will interact with box, if false player attack will do nothing to box
    
    [SerializeField] private int boxHealth = 1; // how many hits needed to destroy box
    [SerializeField] private int fairyEnergy = 2; // how many energy box will drop when destroyed or bounced
    

    [Header("Box Jump Settings")]
    [SerializeField] private int bouncesToDestroy = 1; // how many bounces needed to destroy box
    [SerializeField] private float bounceForce = 5f; // how strong player will bounce on box

    [Header("Box Break Behaviour")]
    [SerializeField] private bool destroyOnBreak = false; // 
    [SerializeField] private float destroyDelay = 0.5f; // how long after breaking box will be destroyed

    [Header("Player")]
    [SerializeField] private string playerTag = "Player"; // tag of player  

    [Header("Health Potion")]
    [SerializeField] private bool dropHealthPotion; // if true box will drop health potion when destroyed
    [SerializeField] private GameObject healthPotionPrefab; // set health potion prefab in inspector
    [SerializeField] private Transform potionSpawnpoint;


    [Header("FairyEnergy Settings")]
    [SerializeField] private GameObject fairyEnergyPrefab; // set fairy energy prefab in inspector
    [SerializeField] float energyMoveAmount = 1f; // how much fairy energy will move when spawned
    [SerializeField] float energyDelayMovement; // how long after spawning fairy energy will start moving
    [SerializeField] Transform energyFinalLocation; // where fairy energy will move when spawned



    private int currentHp; // i-- when hit  - break when == 0
    private int currentBounces; // i-- when player bounce on box - break when == 0

    [Header("GameManager and UI")]
    private GameManager gameManager; // reference to game manager   
    private GameManagerUI gameManagerUI; // reference to game manager UI


    private void Awake()
    {
        gameManagerUI = FindFirstObjectByType<GameManagerUI>(); //find game manager UI in scene
        gameManager = FindFirstObjectByType<GameManager>(); // find game manager in scene

        currentBounces = bouncesToDestroy; // set current bounces
        currentHp = boxHealth; // set current hp to box health on start

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(playerTag))
        {


            if (canBounce && currentBounces > 0)
            {
                
                currentBounces--;
                

                Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();

                // This prevents "soft" or inconsistent jumps if player is falling or already moving up
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

                // ForceMode2D.Impulse = instant force (like a jump)
                rb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);
                if (currentBounces <= 0)
                {
                    BreakBox();
                }


            }

            else if (damagedByHit)
            {
                TakeDamage(1);
            }

       

        }
    }

    public void TakeDamage(int amount)
    {
        currentHp -= amount;
        if (currentHp <= 0) BreakBox();


    }

    private void HealthPotionDrop()
    {

        Instantiate(healthPotionPrefab, potionSpawnpoint.position, Quaternion.identity);
        dropHealthPotion = false;

    }
    /* do we need this ?? v 
    public void PowerEnergy(int fairyEnergy)
    {
        // gameManagerUI.AddPower(fairyEnergy); // add fairy energy to UI
    }
    */
    private void BreakBox()
    {
        if (dropHealthPotion) HealthPotionDrop(); // drop health potion if true

        
            GiveFairyEnergy(); // give fairy energy to player
        
        for (int i = 0; i < fairyEnergy; i++)
        {
            GameObject energy = Instantiate(fairyEnergyPrefab, transform.position, Quaternion.identity);
            CollectPowerScript collectScript = energy.GetComponent<CollectPowerScript>();
            collectScript.triggeredByBox = true; // set energy to be triggered by box so it will auto collect and despawn after delay

            Vector2 randomDir = Random.insideUnitCircle.normalized;
            energy.transform.position = new Vector2(transform.position.x + randomDir.x * energyMoveAmount, transform.position.y + randomDir.y * energyMoveAmount);



        
            //gameObject.SetActive(false); // disable box after breaking
        }
        if (destroyOnBreak)
        {
            Destroy(gameObject, destroyDelay);
        }
        else
        {
            gameObject.SetActive(false);
        }

    }
    private void GiveFairyEnergy()
    {
        gameManagerUI.AddPower(fairyEnergy);
    }



    }
