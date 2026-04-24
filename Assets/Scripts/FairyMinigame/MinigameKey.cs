using System.Xml.Serialization;
using UnityEngine;

public class MinigameKey : MonoBehaviour
{
    // This code is literally the same stuff that the EnemyProjectile has
    // except for now it only has the lifetime setting and destroy function when lifetime timer reaches zero
    private float timer;
    public float lifetime; // lifetime for the keys before they disappear. Can be adjusted
    // lifetime value should be high enough that the keys have time to pass through the whole camera view and disappear once they are out of sight


    void Update()
    {
        timer += Time.deltaTime;

        if (timer > lifetime)
        {
            Destroy(gameObject); // destroy the key when time runs out
        }
    }

    //private void OnTriggerEnter2D(Collider2D collision)
    //{
        //if(collision.gameObject.CompareTag("Player"))
        //{
            //Debug.Log("Player collected a key!");
            //Destroy(gameObject);
        //}
    //}
}
