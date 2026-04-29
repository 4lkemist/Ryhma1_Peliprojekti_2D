using UnityEngine;

public class SoulCage : MonoBehaviour
{

    [Header("Cage Settings")]
    [SerializeField] private int monstersNeededToBreak = 5; // How many monster kills are needed to open the cage
    [SerializeField] private GameObject cageObject;  // Visual cage object
    [SerializeField] private GameObject soulObject; // Soul object (vulnerable state)
    [SerializeField] private BossControl bossControl;  // Reference to boss (to enable damage phase)

    private int currentMonsterKills = 0; // Current kill counter
    private bool soulOpen = false;  // Is soul currently open?

   

    private void Start()
    {
        
        // Initialize cage state at start
        cageObject.SetActive(true);
        soulObject.SetActive(false);
    }
    public void TakeCageDamage(int amount)
    {
        if (soulOpen) return;  // Do nothing if soul is already open
       
        currentMonsterKills += amount; // Increase kill counter

        Debug.Log("Cage counter: " + currentMonsterKills + "/" + monstersNeededToBreak);

        // If enough kills -> open soul
        if (currentMonsterKills >= monstersNeededToBreak)
        {
            OpenSoul();
        }

    }


    private void OpenSoul()
    {
        // Enable soul vulnerability
        soulOpen = true;

        // Hide cage and show soul
        cageObject.SetActive(false);
        soulObject.SetActive(true);

        // Notify boss that it can now take damage
        bossControl.SetSoulState(true);
        Debug.Log("Soul is now vulnerable");
    }

    public void CloseSoul()
    {
        // Reset state
        soulOpen = false;
        currentMonsterKills = 0;

        // Show cage again and hide soul
        cageObject.SetActive(true);
        soulObject.SetActive(false);
        //bossControl?.SetSoulState(false);

        Debug.Log("Cage is active again");
    }

}
