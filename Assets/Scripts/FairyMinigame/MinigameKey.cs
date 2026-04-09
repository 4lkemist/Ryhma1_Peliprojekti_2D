using UnityEngine;

public class MinigameKey : MonoBehaviour
{
    // This code is literally the same stuff that the EnemyProjectile has
    // except for now it only has the lifetime setting and destroy function when lifetime timer reaches zero
    private float timer;
    public float lifetime;


    void Update()
    {
        timer += Time.deltaTime;

        if (timer > lifetime)
        {
            Destroy(gameObject);
        }
    }
}
