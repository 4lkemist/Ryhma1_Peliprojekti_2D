using UnityEngine;
using TMPro;// Added This For - TextMeshProUGUI
using System.Collections; 

public class DialogBox : MonoBehaviour
{
    [SerializeField] int letterPerSeconds;
    [SerializeField] TextMeshProUGUI dialogText;

    [TextArea]
    [SerializeField] string Text;



    void Start()
    {
        StartCoroutine(TypeDialog(Text));
    }


    public IEnumerator TypeDialog(string dialog)
    {
        dialogText.text = "";
        foreach (var letter in dialog.ToCharArray())
        {
            dialogText.text += letter;
            yield return new WaitForSeconds(1f / letterPerSeconds);
        }
    }
   
}
