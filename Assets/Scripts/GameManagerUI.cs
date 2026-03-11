using UnityEngine;

public class GameManagerUI : MonoBehaviour
{
    

    [Header("Health")]
    public float Health, MaxHealth; 

    [SerializeField]
    private HealthBarUI healthBar;

    [SerializeField]
    private HpAnimatorScript _HpAnimatorScript;

    [Header("Particle spawn point")]
    [SerializeField]
    private ParticleSystem system;
    [SerializeField]
    private GameObject ParticleSpawnPoint;
    void Start()
    {
        healthBar.SetHealth(MaxHealth);
        _HpAnimatorScript.TestAnimation(Health);
    }


    public void SetHealth(float healthChange)
    {
        // health , minimum, maximum, muuttuu health lukujen välissä.
        Health += healthChange;
        Health = Mathf.Clamp(Health, 0, MaxHealth);

        healthBar.SetHealth(Health);

    }

    public void TakeDamageTrap1()
    {
        SetHealth(-20f);
       // SpawnParticles();
        _HpAnimatorScript.TestAnimation(Health);

    }

    public void HealOrb1()
    {
        SetHealth(+20f);
        _HpAnimatorScript.TestAnimation(Health);

    }

    public void DieFreeze()
    {
        Debug.Log("DIe");
    }

    void SpawnParticles()
    {
        Instantiate(system, ParticleSpawnPoint.transform.position, Quaternion.identity);
    }

   
}
