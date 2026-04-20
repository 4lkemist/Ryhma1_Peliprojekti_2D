using UnityEngine;

public class Obstacle : MonoBehaviour
{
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
