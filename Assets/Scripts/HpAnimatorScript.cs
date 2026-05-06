using UnityEngine;

public class HpAnimatorScript : MonoBehaviour
{
    private Animator healthChangeAnimationController;
    

    // Set to true to enable GodMode, player cannot die
    public bool GGodmode = false;

    private static readonly (float threshold, string boolName)[] hpStates =
    {
         (81f, "Is10081"), // HP 100-81
        (71f, "Is8071"),  // HP 80-71
        (61f, "Is7061"),  // HP 70-61
        (51f, "Is6051"),  // HP 60-51
        (41f, "Is5041"),  // HP 50-41
        (31f, "Is4031"),  // HP 40-31
        (21f, "Is3021"),  // HP 30-21
        (1f,  "Is2001"),  // HP 20-1
    };

    private void Awake()
    {
        healthChangeAnimationController = GetComponent<Animator>();

        if (healthChangeAnimationController == null)
            Debug.LogError("Animator puuttuu tästä objektista!", this);
        else
            Debug.Log("Animator löytyi!", this);
    }

    // Call this every time HP changes
    public void TestAnimation(float hp)
    {
        
        if (healthChangeAnimationController == null)
        {
            Debug.LogError("Animator puuttuu tai ERROR lisaa Animator samaan objektiin tai assignaa Inspectorissa.");
        }

        // Reset all HP states before setting the new one
        foreach (var state in hpStates)
            healthChangeAnimationController.SetBool(state.boolName, false);

        healthChangeAnimationController.SetBool("IsDead", false);
        healthChangeAnimationController.SetBool("GodModeToggle", GGodmode); 

        // GodMode bypasses HP logic entirely
        if (GGodmode) return;

        // Set the first state that matches current HP
        foreach (var state in hpStates)
        {
            if (hp > state.threshold)
            {
                healthChangeAnimationController.SetBool(state.boolName, true);
                return;
            }
        }
        healthChangeAnimationController.SetBool("IsDead", true);
        Debug.Log("DEAD");

       
        /*
         *  -- Numbers means life amount between
         *  10081 means hp between 100 - 81 --- etc etc
         
        healthChangeAnimationController.SetBool("Is10081", false); 
        healthChangeAnimationController.SetBool("Is8071", false);
        healthChangeAnimationController.SetBool("Is7061", false);
        healthChangeAnimationController.SetBool("Is6051", false);
        healthChangeAnimationController.SetBool("Is5041", false);
        healthChangeAnimationController.SetBool("Is4031", false);
        healthChangeAnimationController.SetBool("Is3021", false);
        healthChangeAnimationController.SetBool("Is2001", false);
        healthChangeAnimationController.SetBool("IsDead", false);
        healthChangeAnimationController.SetBool("GodModeToggle", false);


        if (hp >= 81)
        {
            healthChangeAnimationController.SetBool("Is10081", true);
            Debug.Log("LIFE_100-81");
        }
        else if (hp >= 71)
        {
            healthChangeAnimationController.SetBool("Is8071", true);
            Debug.Log("");
        }
        else if (hp >= 61)
        {
            healthChangeAnimationController.SetBool("Is7061", true);
            Debug.Log("LIFE_50");
        }
        else if (hp > 51)
        {
            healthChangeAnimationController.SetBool("Is6051", true);
            Debug.Log("LIFE_25");
        }
        else if (hp > 41)
        {
            healthChangeAnimationController.SetBool("Is5041", true);
            Debug.Log("LIFE_25");
        }
        else if (hp > 31)
        {
            healthChangeAnimationController.SetBool("Is4031", true);
            Debug.Log("LIFE_25");
        }
        else if (hp > 21)
        {
            healthChangeAnimationController.SetBool("Is3021", true);
            Debug.Log("LIFE_25");
        }
        else if (hp > 1)
        {
            healthChangeAnimationController.SetBool("Is2001", true);
            Debug.Log("LIFE_25");
        }
        else
        {
            healthChangeAnimationController.SetBool("IsDead", true);
            Debug.Log("DEAD_ LIFE=0");
        }
        */
    }

    public void PlayerRespawned()
    {
        healthChangeAnimationController.SetBool("IsDead", false);
        healthChangeAnimationController.SetBool("Is10081", true);
    }
}
