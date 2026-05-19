using UnityEngine;
using System;
public static class GameEvents
{

    public static event Action OnGameOverEvent; // Message channel for game over events

    public static void RaiseGameOver()
    {
        OnGameOverEvent?.Invoke(); // Invoke the event to notify subscribers that the game is over

    }
}
