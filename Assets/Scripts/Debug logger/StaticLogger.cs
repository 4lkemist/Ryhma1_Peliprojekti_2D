using UnityEngine;



    public enum LogCategory
    {
        Audio,
        GodMode,
        PlayerHealth,
        GroundCheck
    }

    public static class StaticLogger
    {
        public static void log(LogCategory category, string message)
        {
            if (DebugSettings.instance.isCategoryEnabled(category))
            {
                Debug.Log($"[{category}] {message}");
            }
        }
    }

