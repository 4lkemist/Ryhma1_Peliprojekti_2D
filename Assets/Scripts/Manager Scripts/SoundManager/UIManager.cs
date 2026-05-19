using UnityEngine;
using TMPro;        

public class UIManager : MonoBehaviour
{
    [SerializeField] Publisher publisher; //Player
    [SerializeField] TextMeshProUGUI gameOverText;      

    private void Awake()
    {
        gameOverText.enabled = false;
    }

    private void OnEnable()
    {
        if(publisher != null)
        publisher.OnPlayerCrashed += ShowGameOverText;
    }

    private void OnDisable()
    {
        if(publisher != null)
        publisher.OnPlayerCrashed -= ShowGameOverText;
    }

    void ShowGameOverText()
    {
        gameOverText.enabled = true;
    }
}
