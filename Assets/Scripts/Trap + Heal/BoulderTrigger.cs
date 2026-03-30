using UnityEngine;
using System.Collections;
public class BoulderTrigger : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";

    [Header("Boulders to activate")]
    [SerializeField] private Rigidbody2D[] bouldersToRelease; // boulder 
    [SerializeField] float newGravityScale = 1f; // gravity value after trigger
    [SerializeField] float destroyDelay = 3f; // destroy objects after x time

    private bool triggered = false;


    private void OnTriggerEnter2D(Collider2D collision)
    {

        // If already triggered once, do nothing
        if (triggered) return;

        // Check if the object entering the trigger is the player
        if (collision.CompareTag(playerTag))
        {
            triggered = true; // Mark trigger as used

            // Loop through all assigned rigidbodies
            for (int i = 0; i < bouldersToRelease.Length; i++)
            {
                if (bouldersToRelease[i] != null)
                {
                    // Remove position freeze so the object can fall
                    // Keep rotation frozen so it doesn't spin (good for 2D games)
                    bouldersToRelease[i].gravityScale = newGravityScale;

                    // Destroy each boulder after delay
                    Destroy(bouldersToRelease[i].gameObject, destroyDelay);
                }

            }
        }
    }
}


