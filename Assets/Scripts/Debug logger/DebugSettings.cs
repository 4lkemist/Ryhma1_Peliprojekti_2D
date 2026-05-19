using UnityEngine;

public class DebugSettings : MonoBehaviour
{
    public static DebugSettings instance;

    public bool isGodmodeOn;
    public bool isAudioOn;
    public bool isPlayerHealthOn;
    public bool isGroundCheckOn;

    private void Awake()
    {
        if (instance!=null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            
        
        }
        DontDestroyOnLoad(gameObject);
    }


    public bool isCategoryEnabled(LogCategory category)
    {
        return category switch
        {
            LogCategory.Audio => isAudioOn,
            LogCategory.GodMode => isGodmodeOn,
            LogCategory.PlayerHealth => isPlayerHealthOn,
            LogCategory.GroundCheck => isGroundCheckOn,
            _ => false
        };
    }
}
