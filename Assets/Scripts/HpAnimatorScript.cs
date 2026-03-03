using UnityEngine;

public class HpAnimatorScript : MonoBehaviour
{
    private Animator healthChangeAnimationController;
    private GameManagerUI gameManagerUI;
    

    private void Awake()
    {
        healthChangeAnimationController = GetComponent<Animator>();
    }

    public void TestAnimation(float hp)
    {
        if (healthChangeAnimationController == null)
        {
            Debug.LogError("Animator puuttuu tai ERROR lisää Animator samaan objektiin tai assignaa Inspectorissa.");
        }

        healthChangeAnimationController.SetBool("IsFullHp", false);
        healthChangeAnimationController.SetBool("IsAlmostFullHp", false);
        healthChangeAnimationController.SetBool("IsHalfHp", false);
        healthChangeAnimationController.SetBool("IsLessHp", false);
        healthChangeAnimationController.SetBool("IsLowHp", false);


        if (hp >= 100)
        {
            healthChangeAnimationController.SetBool("IsFullHp", true);
            Debug.Log("LIFE_100");
        }
        else if (hp >= 75)
        {
            healthChangeAnimationController.SetBool("IsAlmostFullHp", true);
            Debug.Log("LIFE_75");
        }
        else if (hp >= 50)
        {
            healthChangeAnimationController.SetBool("IsHalfHp", true);
            Debug.Log("LIFE_50");
        }
        else if (hp >= 25)
        {
            healthChangeAnimationController.SetBool("IsLessHp", true);
            Debug.Log("LIFE_25");
        }
        else 
        {
            healthChangeAnimationController.SetBool("IsLowHp", true);
            Debug.Log("LIFE_Low");
        }
    }

   
}
