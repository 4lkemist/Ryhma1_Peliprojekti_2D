using System;
using UnityEngine;

public class _GameManager : MonoBehaviour
{
    [SerializeField] _Player player;
   

    private void OnEnable()
    {
        player.OnPlayerCrashed += GameOver;
    }
    private void OnDisable()
    {
        player.OnPlayerCrashed -= GameOver;
    }
   


    void GameOver()
    {
        GameEvents.RaiseGameOver();
    }
}
