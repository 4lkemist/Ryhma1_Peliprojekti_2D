using System;
using UnityEngine;

public class Publisher : MonoBehaviour
{
    public event Action OnPlayerCrashed; // event sana rajoittaa invoke tähän luokkaan, mutta muut luokat voivat tilata tapahtuman

    [SerializeField] private float _Speed = 5f;
    private void Update()
    {
        transform.Translate(Vector2.right * Time.deltaTime * _Speed);
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        OnPlayerCrashed?.Invoke();  // Invoke the event to notify subscribers that the player has crashed
        gameObject.SetActive(false);

    }
}
