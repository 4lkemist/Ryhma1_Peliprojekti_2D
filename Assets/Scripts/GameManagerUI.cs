using UnityEngine;
using UnityEngine.InputSystem;

public class GameManagerUI : MonoBehaviour
{

    public float Health, MaxHealth;

    [SerializeField]
    private HealthBarUI healthBar;
    
    
    [Header("HealthBar Icons")]
    [SerializeField]
    private GameObject fullHp;
    [SerializeField]
    private GameObject almostFull;
    [SerializeField]
    private GameObject halfHp;
    [SerializeField]
    private GameObject lessHp;
    [SerializeField]
    private GameObject lowHp;

   /* Anim?
   [Header("Animator")]
    [SerializeField]
    public Animator animator;
    */
    void Start()
    {
        healthBar.SetHealth(MaxHealth);
        HealthCheck();
        //animator = GetComponent<Animator>();
    }


    void Update()
    {
        if (Input.GetKeyDown("d"))
        {
            SetHealth(-20f);
            HealthCheck();
        }
        if (Input.GetKeyDown("f"))
        {
            SetHealth(+20f);
            HealthCheck();
        }


    }

    public void SetHealth(float healthChange)
    {
        Health += healthChange;
        Health = Mathf.Clamp(Health, 0, MaxHealth);

        healthBar.SetHealth(Health);

    }


    public void HealthCheck()
    {
        fullHp.SetActive(false);
        almostFull.SetActive(false);
        halfHp.SetActive(false);
        lessHp.SetActive(false);
        lowHp.SetActive(false);

        switch (Health)
        {


            case >= 100:
                fullHp.SetActive(true);
                //animator.SetBool("IsFull", true);
                // .......tai tyrkkäsee animaation......
                break;

            case <100 and >= 75:
                almostFull.SetActive(true);
                // .......tai tyrkkäsee animaation......
                break;

            case < 75 and >= 50:
                halfHp.SetActive(true);
                // .......tai tyrkkäsee animaation......
                break;

            case < 50 and >= 25:
                lessHp.SetActive(true);
                // .......tai tyrkkäsee animaation......
                break;

            case < 25:
                lowHp.SetActive(true);
                // .......tai tyrkkäsee animaation......
                break;

        }
    }

    
}
