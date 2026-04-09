using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DialogueController : MonoBehaviour
{
    // UI references for NPC name and dialogue text
    [SerializeField] private TextMeshProUGUI NPCNameText;
    [SerializeField] private TextMeshProUGUI NPCDialogueText;

    // Typing speed multiplier(higher = faster typing)
    [SerializeField] private float TypeSpeed = 5f;

    // Queue to store dialogue paragraphs in order
    private Queue<string> paragraphs = new Queue<string>();

    // Tracks if the conversation has ended
    // Tracks if text is currently being typed letter-by-letter
    private bool conversationEnded;
    private bool IsTyping;

    // Current paragraph being displayed
    private string p;

    private Coroutine typeDialogueCoroutine;

    // HTML tag used to hide text (for typewriter effect)
    private const string HTML_ALPHA = "<color=#00000000>";
    private const float Max_Type_Time = 0.1f;

    public void DisplayNextParagraph(DialogueText dialogueText)
    {
        // if there is nothing in the queue
        if (paragraphs.Count == 0)
        {
            if (!conversationEnded)
            {
                // Start Conversation
                StartConversation(dialogueText);

            }
            else if (conversationEnded && !IsTyping)
            {
                // End conversation when everything is finished
                EndConversation();
                return;
            }

        }

        //if there is soemthing in the queue
        if (!IsTyping)
        {
            p = paragraphs.Dequeue();

            typeDialogueCoroutine = StartCoroutine(TypeDialogueText(p));

        }
        //conversation IS being typed out
        else
        {
            FinishParagraphEarly();
        }


        //update text
        // NPCDialogueText.text = p;

        if (paragraphs.Count == 0)
        {
            conversationEnded = true;
        }


    }

    private void StartConversation(DialogueText dialogueText)
    {
        //actiba gameObject
        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
        }

        //update the speaker name
        NPCNameText.text = dialogueText.speakerName;

        //add all text to the queue
        for (int i = 0; i < dialogueText.paragraphs.Length; i++)
        {
            paragraphs.Enqueue(dialogueText.paragraphs[i]);

        }
    }
    private void EndConversation()
    {
        // clear the que
        paragraphs.Clear();

        //return bool to false
        conversationEnded = false;

        //deactivate gameobject
        if (gameObject.activeSelf)
        {
            gameObject.SetActive(false);
        }

    }

    private IEnumerator TypeDialogueText(string p)
    {
        IsTyping = true;

        NPCDialogueText.text = "";
        string originalText = p;
        string displayedText = "";
        int alphaIndex = 0;

        // Loop through each character
        foreach (char c in p.ToCharArray())
        {
            alphaIndex++;

            // Set full text first
            NPCDialogueText.text = originalText;

            // Hide remaining text using alpha trick
            displayedText = NPCDialogueText.text.Insert(alphaIndex, HTML_ALPHA);
            NPCDialogueText.text = displayedText;

            // Wait based on typing speed
            yield return new WaitForSeconds(Max_Type_Time / TypeSpeed);
        }
        IsTyping = false;
    }



    // Instantly finishes current paragraph
    private void FinishParagraphEarly()
    {
        // stop the coroutine
        StopCoroutine(typeDialogueCoroutine);

        // finish displaying text
        NPCDialogueText.text = p;

        // update istyping bool
        IsTyping = false;
    }




}
