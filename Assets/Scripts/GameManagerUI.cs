using System.Collections.Generic;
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
    private ParticleSystem system; // ei tarvita tehd‰‰n parempi :) 
    [SerializeField]
    private GameObject ParticleSpawnPoint; // ei tarvita tehd‰‰n parempi :) 

    // List For Powers + UI
    [Header("Collected Objects")]
    [SerializeField]
    private List<GameObject> objects = new List<GameObject>();


    void Start()
    {
        healthBar.SetHealth(MaxHealth);
        _HpAnimatorScript.TestAnimation(Health);
    }




    public void SetHealth(float healthChange)
    {
        // health , minimum, maximum, muuttuu health lukujen v‰liss‰.
        Health += healthChange;
        Health = Mathf.Clamp(Health, 0, MaxHealth);

        healthBar.SetHealth(Health);

    }

    public void TakeDamageTrap1() // jyrille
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
    public void AddObject(GameObject obj)
    {
        objects.Add(obj);
        Debug.Log("Object added: " + obj.name);


    }

    /* REMOVE ?=
    void SpawnParticles()
    {
        Instantiate(system, ParticleSpawnPoint.transform.position, Quaternion.identity);
    }
    */


   
}
