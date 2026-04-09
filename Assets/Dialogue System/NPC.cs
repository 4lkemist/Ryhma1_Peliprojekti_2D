using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
public abstract class NPC : MonoBehaviour, IIntecatable_2 // abstract allows blank methods
{

    [SerializeField] private SpriteRenderer interactSprite;
    [SerializeField] private GameObject PixieQuestMark;

    private Transform playerTransform;

    private const float Interact_Distance = 5f;


    private void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        
    }

    private void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame && IsWithinInteractDistance()) 
        {
            // Interact npc
            Interact();
        }  

        if (interactSprite.gameObject.activeSelf && !IsWithinInteractDistance())
        {
            //Turn off the sprite
            interactSprite.gameObject.SetActive(false);
            PixieQuestMark.SetActive(false);

        }
        else if (!interactSprite.gameObject.activeSelf && IsWithinInteractDistance())
        {
            //Turn on the sprite
            interactSprite.gameObject.SetActive(true);
            PixieQuestMark.SetActive(true);

        }


    }

    public abstract void Interact();


    private bool IsWithinInteractDistance()
    {
        if (Vector2.Distance(playerTransform.position, transform.position) < Interact_Distance)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    
        //throw new System.NotImplementedException();


    

    // This script for any npc





}
