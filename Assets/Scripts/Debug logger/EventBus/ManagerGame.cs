using UnityEngine;
using System;

public class ManagerGame : MonoBehaviour
{
   [SerializeField] Player1 player;


   private void OnEnable()
    {
        player.OnPlayerCrashed += GameOver;
    }

    private void OnDisable()
    {
        player.OnPlayerCrashed -= GameOver;
    }

    void GameOver() // Publisher
    {
       GameEvents.RaiseGameOver(); 
    }

}
