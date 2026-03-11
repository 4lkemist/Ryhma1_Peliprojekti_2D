using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    // inspectorissa liitet‰‰n n‰m‰ --- huono tapa, jos vaihat sceness‰, niin muista vaihtaa inspectorissa luvut, 
    public float Health, MaxHealth, Width, Height;

    //manuaalisesti liitet‰‰n health
    [SerializeField]
    private RectTransform healthBar;

    

    public void SetMaxHealth(float maxHealth)
    {
        MaxHealth = maxHealth;
    }

    public void SetHealth(float health)
    {
        // muista asettaa inspectorissa rect position. jos haluat ett‰ baari liikkuu oikealta vasemmalle esim. 
        Health = health;
        float newWidth = (Health / MaxHealth) * Width;

        healthBar.sizeDelta = new Vector2(newWidth, Height);
    } 





}
