using UnityEngine;

public class EliteVillager : NPC, ITalkable // EliteVillager inherits base NPC behavior AND can be talked to
{
  
    [SerializeField] private DialogueText DialogueText; // Dialogue data (ScriptableObject)
    [SerializeField] private DialogueController dialogueController; // Reference to DialogueController (handles UI + typing)
    public override void Interact()  // Called when player interacts with this NPC
    {
        // Start dialogue using this NPC's dialogue data
        Talk(DialogueText); 
    }

    public void Talk(DialogueText dialogueText)
    {
        // Pass dialogue to controller to display it
        dialogueController.DisplayNextParagraph(dialogueText);
    }
}
