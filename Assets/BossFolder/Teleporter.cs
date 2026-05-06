using UnityEngine;

public class Teleporter : MonoBehaviour
{

    [SerializeField] GameObject portalEffectDisable;

    public Transform targetLocation;

    private void OnTriggerEnter2D(Collider2D collision)
    {


        if (collision.CompareTag("Player"))
        {
            collision.transform.position = targetLocation.position;

            if(portalEffectDisable != null )portalEffectDisable.SetActive(false); // Disable portal effect " better performance" ?
        }
    }

}
