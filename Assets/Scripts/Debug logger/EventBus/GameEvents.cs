using System;
public static class GameEvents
{
    public static event Action OnGameOver; // message channel

    public static void RaiseGameOver()
    {
        OnGameOver?.Invoke();
    }
}