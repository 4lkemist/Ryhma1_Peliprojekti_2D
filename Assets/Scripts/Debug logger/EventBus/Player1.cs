using UnityEngine;
using System;

public class Player1 : MonoBehaviour
{
   public event Action OnPlayerCrashed;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        OnPlayerCrashed?.Invoke();
        gameObject.SetActive(false);
    }
}
