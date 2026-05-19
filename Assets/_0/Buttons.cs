using UnityEngine;
using static StaticLogger;

public class Buttons : MonoBehaviour
{

    public LogCategory category;

    public void OnButtonClick1()
    {
        // Tapa 1
        StaticLogger.Log(category, "Audio button was clicked!");

        // Tapa 2
       // StaticLogger.Log(LogCategory.Audio, "Audio button was clicked!"); // Log a message to the console using the StaticLogger with the Audio category
    }

    public void GodModeButton()
    {
        DebugSettings.instance.isGodmodeOn = !DebugSettings.instance.isGodmodeOn; // Toggle the GodMode setting on or off

    }

    public void CButton()
    {
        StaticLogger.Log(LogCategory.Audio, "Collision button was clicked!"); // Log a message to the console using the StaticLogger with the Collisions category
    }

    public void ToggleAudio() => DebugSettings.instance.isAudioOn = !DebugSettings.instance.isAudioOn; // Toggle the Audio setting on or off

}
