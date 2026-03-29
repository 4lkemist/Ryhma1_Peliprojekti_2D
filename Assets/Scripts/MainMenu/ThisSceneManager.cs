using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ThisSceneManager : MonoBehaviour
{
    [Header("Background fade | global light")]
    private Light2D light2D;
    private Light2D PlayerLight2D;
    
    [SerializeField] private SpriteRenderer background;
    [SerializeField] private GameObject playerLight;
    [SerializeField] private GameObject globalLight;
    [SerializeField] private float duration = 3f;


    [Header("objects to disable/enable on start (first4 auto enable on start)")]
    [SerializeField]
    private List<GameObject> objects;

    [Header("Second camera \"Cameradisplay\" Here, for smooth camera switch")]
    [SerializeField] private GameObject cameraDisable;


    [Header("MainCamera, Player + light")]
    [SerializeField]
    GameObject player;
    [SerializeField]
    GameObject mainCamera;
    [SerializeField]
    GameObject FollowLight;


    [Header("Trigger areaPet")]
    [SerializeField]
    private GameObject TriggerPet;

    void Start()
    {
        
        // Get lights from player and global light
        light2D = globalLight.GetComponent<Light2D>();
        PlayerLight2D = playerLight.GetComponent<Light2D>();

        // Color "light" settings on start
        //light2D.color = Color.white;
        PlayerLight2D.color = Color.black;


        // objects in scene -> disabling on start
        foreach (GameObject obj in objects)
        {
            obj.SetActive(false);
        }


        StartCoroutine(FadeOutBackground());

    }



    IEnumerator FadeOutBackground()
    {

        Color color = background.color;

        while (color.a > 0)
        {
            color.a -= Time.deltaTime * 0.5f; // fade nopeus
            background.color = color;
            yield return null;

        }
        light2D.color = Color.black;

        background.gameObject.SetActive(false);
        Debug.Log("Background disabled!"); // remove later
        
        




        mainCamera.transform.SetParent(player.transform); // camera transfer to player as a child object

        

        //object enabling ! 
        for (int i = 0; i < 4; i++)
        {
            objects[i].SetActive(true);
            yield return new WaitForSeconds(0.3f);
            Debug.Log(objects[i]);
        }

        cameraDisable.gameObject.SetActive(false); // Here disable second camera. 

        // Light Settings
        float time = 0f;

        while (time < duration)
        {
            float t = time / duration;

            PlayerLight2D.color = Color.Lerp(Color.black, Color.white, t);

            time += Time.deltaTime;
            yield return null;
        }

        // varmistaa että loppuväri on tarkka
        PlayerLight2D.color = Color.white;

    }




}
