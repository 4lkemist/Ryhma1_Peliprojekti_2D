using UnityEngine;
using static StaticLogger;

public class DebugSettings : MonoBehaviour
{
    public static DebugSettings instance;

    public bool isAudioOn;
    public bool isGodmodeOn;
    public bool isCollisionsOn;

    
    // uudempi ja lyhyempi tapap
    void Awake()
    {
        if (instance != null && instance != this) 
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this; // Asetetaan tämä olio singletoniksi, joka säilyy koko pelin ajan
        }
        DontDestroyOnLoad(gameObject);
    }
    public bool isCategoryEnabled(LogCategory category)
    {
        return category switch
        {

            LogCategory.Audio => isAudioOn, // '=>' tarkoittaa "paluuarvo", joka palautetaan, jos category on Audio
            LogCategory.GodMode => isGodmodeOn, // '=>' tarkoittaa "paluuarvo", joka palautetaan, jos category on GodMode
            LogCategory.Collisions => isCollisionsOn, // '=>' tarkoittaa "paluuarvo", joka palautetaan, jos category on Collisions
            _ => true // '_' tarkoittaa "mikä tahansa muu arvo", joka ei ole määritetty caseissa
        };
    }





    /*vanha c#-tapa
    public bool isCategoryEnabled(LogCategory category)
    {
        switch (category)
        {
            case LogCategory.Audio:
                return isAudioOn;

            case LogCategory.GodMode:
                return isGodmodeOn;

            case LogCategory.Collisions:
                return isCollisionsOn;
            default: //mikäli jokin muu case
                return true;


        }
    }*/
}
