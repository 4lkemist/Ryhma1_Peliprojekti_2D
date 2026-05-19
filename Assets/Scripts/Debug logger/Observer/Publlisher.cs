using UnityEngine;
using System;

public class Publisher : MonoBehaviour
{
    public Action OnPlayerCrashed;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        OnPlayerCrashed?.Invoke();
        gameObject.SetActive(false);
    }
}
