using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ThisSceneManager : MonoBehaviour
{
    [SerializeField] private SpriteRenderer background;

    [Header("objects to disable/enable on start (first4 auto enable on start)")]
    [SerializeField]
    private List<GameObject> objects;

    [Header("MainCamera, Player + light")]
    [SerializeField]
    GameObject player;
    [SerializeField]
    GameObject mainCamera;
    [SerializeField]
    GameObject FollowLight;

    Light2D light2D;

    [Header("Trigger areaPet")]
    [SerializeField]
    private GameObject TriggerPet;

    void Start()
    {
        foreach (GameObject obj in objects)
        {
            obj.SetActive(false);
        }


        StartCoroutine(FadeOutBackground());
    }

    IEnumerator FadeOutBackground()
    {
        Debug.Log("COROUTINE ENABLED"); // remove later
        Color color = background.color;
        while (color.a > 0)
        {
            color.a -= Time.deltaTime * 0.5f; // fade nopeus
            background.color = color;
            yield return null;

        }
        background.gameObject.SetActive(false);
        Debug.Log("Background disabled!"); // remove later

     
        mainCamera.transform.SetParent(player.transform); // camera transfer to player as a child object

        //object enabling ! 
        for(int i = 0; i < 4; i++)
        {
            objects[i].SetActive(true);
            yield return new WaitForSeconds(0.3f);
            Debug.Log(objects[i]);
        }

       
    }

   


}
