using UnityEngine;
using UnityEngine.InputSystem;

public class GameManagerUI : MonoBehaviour
{

    public float Health, MaxHealth;

    [SerializeField]
    private HealthBarUI healthBar;


    [Header("HealthBarFace")]
    public InputAction TakeDamageTest;
    public InputAction GiveHealthTest;


    void Start()
    {
        healthBar.SetHealth(MaxHealth);
    }


    void Update()
    {
        
            

    }

    public void SetHealth(float healthChange)
    {
        Health += healthChange;
        Health = Mathf.Clamp(Health, 0, MaxHealth);

        healthBar.SetHealth(Health);

    }
}
