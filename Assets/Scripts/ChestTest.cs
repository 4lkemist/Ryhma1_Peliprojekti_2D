using UnityEngine;

public class ChestTest : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        Debug.Log("Chest opened!");
    }
    
}
