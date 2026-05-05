using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class KeyManager : MonoBehaviour
{
    public int keyCount; // the amount of keys player needs to collect. Can be changed in the inspector

    public Text keysLeftText; // this generates a slot where the number of keys needing to collected number is referenced

    bool eventTrigger = false; // this is for the ending once player has collected enough keys so that it only triggers once instead of every frame upon completion of minigame

    public GameObject net; // this is so we can access the net hitbox on the fairy, which will be disabled when keys left count reaches 0

    public GameObject fairyBox; // and this is for accessing fairy's hitbox for the hazards, which will also be disabled upon completion of the minigame

    void Update()
    {
        keysLeftText.text = keyCount.ToString(); // this turns the keys left text part to the set numerical value of keyCount
        // the logic that makes this number go down as keys are collected is located in the Fairy script

        // this function below is triggered once player has made the required key count reach 0.
        // it triggers a countdown which is set to couple of seconds for now
        // once this countdown reaches 0, the scene change happens
        // for now instead of scene change there is Debug.Logs just pretending that the scene will change in couple of seconds
        // this event triggers only once in the scene
        if(keyCount == 0 && !eventTrigger)
        {
            StartCoroutine(MinigameCompleteCountdown()); // jump to MinigameCompleteCountdown()
            eventTrigger = true; // set the eventTrigger to true so that the countdown and scene change won't repeat itself again
            DisableNet(); // go to DisableNet function where net hitbox will be disabled
            DisableFairyHitBox();
        }
    }

    IEnumerator MinigameCompleteCountdown()
    {
        Debug.Log("Player completed minigame! Changing scene in a couple of seconds..."); // scene change countdown start message for the Debug.Log
        yield return new WaitForSeconds(2); // Duration of the countdown (2 seconds)
        Debug.Log("Scene change complete!"); // scene changes
        MinigameReturn.FairyMinigameCompleted = true; // remember the minigame is done so the door disables itself
        string sceneToLoad = !string.IsNullOrEmpty(MinigameReturn.ReturnScene) ? MinigameReturn.ReturnScene : "MainMenu"; // if there is a valid return scene, load it; otherwise, load MainMenu
        SceneManager.LoadScene(sceneToLoad);
    }
    // Fairy_Minigame
    void DisableNet()
    {
        net.SetActive(false); // setting the net hitbox to false so we can't go to negatives with the keys left counter
    }

    void DisableFairyHitBox()
    {
        fairyBox.SetActive(false);
    }
}
