using UnityEngine;

public class GameManagerUI : MonoBehaviour
{


    public float Health, MaxHealth; 

    [SerializeField]
    private HealthBarUI healthBar;

    [SerializeField]
    private HpAnimatorScript _HpAnimatorScript;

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

    /*  Tässä Ensimmäiset scriptit jossa toimivat kuvat onnistui mutta animaattorit ei.,.. if, ja case.. 
    public void HealthCheck()
    {
        if (_animator != null)
        {
            _animator.SetBool("IsFullHp", false);
        }
        else
        {
            Debug.LogError("Animator puuttuu: lisää Animator samaan objektiin tai assignaa Inspectorissa.");
        }

        _animator.SetBool("IsFullHp", false);
        _animator.SetBool("IsAlmostFullHp", false);
        _animator.SetBool("IsHalfHp", false);
        _animator.SetBool("IsLessHp", false);
        _animator.SetBool("IsLowHp", false);


        /*
        fullHp.SetActive(false);
        almostFull.SetActive(false);
        halfHp.SetActive(false);
        lessHp.SetActive(false);
        lowHp.SetActive(false);


         SWITCH
         * 
        switch (Health)
        {



            case >= 100:
                //fullHp.SetActive(true);
                _animator.SetBool("IsFullHp", true);


                break;

            case <100 and >= 75:
                //almostFull.SetActive(true);
                _animator.SetBool("IsAlmostFullHp", true);

                // .......tai tyrkkäsee animaation......
                break;

            case < 75 and >= 50:
                //halfHp.SetActive(true);
                _animator.SetBool("IsHalfHp", true);
                break;

            case < 50 and >= 25:
                //lessHp.SetActive(true);
                _animator.SetBool("IsLessHp", true);
                break;

            case < 25:
                //lowHp.SetActive(true);
                _animator.SetBool("IsLowHp", true);
                break;

        }


        if (Health >= 100)
        {
            _animator.SetBool("IsFullHp", true);
             Debug.Log("LIFE_100");
        }
        if (Health >= 75 && Health < 100)
        {
            _animator.SetBool("IsAlmostFullHp", true);
            Debug.Log("LIFE_75");
        }
        if (Health >= 50 && Health < 75)
        {
            _animator.SetBool("IsHalfHp", true);
            Debug.Log("LIFE_50");
        }
        if (Health >= 25 && Health < 50)
        {
            _animator.SetBool("IsLessHp", true);
            Debug.Log("LIFE_25");
        }
        if (Health < 25)
        {
            _animator.SetBool("IsLowHp", true);
            Debug.Log("LIFE_Low");
        }


    }


        */
}
