using UnityEngine;

// Interface for all objects that can be "talked to"
// Example: NPC, sign, object, etc.
public interface ITalkable
{
    // Method that is called when player interacts with the object
    // DialogueText contains all the dialogue data (ScriptableObject)
    public void Talk(DialogueText dialogueText);
}
