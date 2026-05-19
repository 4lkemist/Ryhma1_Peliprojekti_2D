using UnityEngine;
public static class StaticLogger // ei voi liittää gameobjektiin 
{


    public enum LogCategory
    {
        Audio,
        GodMode,
        Collisions
    }

    public static void Log(LogCategory category, string message)
    {
        if (DebugSettings.instance.isCategoryEnabled(category))
        {
            Debug.Log($"[{category}] {message}");
        }

    }




}
