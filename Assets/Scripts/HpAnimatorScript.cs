using UnityEngine;

public class HpAnimatorScript : MonoBehaviour
{
    private Animator healthChangeAnimationController;
    //private GameManagerUI gameManagerUI;
    

    private void Awake()
    {
        healthChangeAnimationController = GetComponent<Animator>();
    }

    public void TestAnimation(float hp)
    {
        if (healthChangeAnimationController == null)
        {
            Debug.LogError("Animator puuttuu tai ERROR lis�� Animator samaan objektiin tai assignaa Inspectorissa.");
        }

        healthChangeAnimationController.SetBool("IsFullHp", false);
        healthChangeAnimationController.SetBool("IsAlmostFullHp", false);
        healthChangeAnimationController.SetBool("IsHalfHp", false);
        healthChangeAnimationController.SetBool("IsLessHp", false);
        healthChangeAnimationController.SetBool("IsLowHp", false);


        if (hp >= 90)
        {
            healthChangeAnimationController.SetBool("IsFullHp", true);
            Debug.Log("LIFE_100");
        }
        else if (hp >= 70)
        {
            healthChangeAnimationController.SetBool("IsAlmostFullHp", true);
            Debug.Log("LIFE_75");
        }
        else if (hp >= 30)
        {
            healthChangeAnimationController.SetBool("IsHalfHp", true);
            Debug.Log("LIFE_50");
        }
        else if (hp > 0)
        {
            healthChangeAnimationController.SetBool("IsLessHp", true);
            Debug.Log("LIFE_25");
        }
        else 
        {
            healthChangeAnimationController.SetBool("IsLowHp", true);
            Debug.Log("DEAD_ LIFE=0");
        }
    }

   public void PlayerRespawned()
    {
        healthChangeAnimationController.SetBool("IsLowHp", false);
        healthChangeAnimationController.SetBool("IsFullHp", true);
    }
}
