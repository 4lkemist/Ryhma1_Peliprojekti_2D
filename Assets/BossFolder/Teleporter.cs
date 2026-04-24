using UnityEngine;

public class Teleporter : MonoBehaviour
{

    public Transform targetLocation;

    private void OnTriggerEnter2D(Collider2D collision)
    {


        if (collision.CompareTag("Player"))
        {
            collision.transform.position = targetLocation.position;
        }
    }

}
