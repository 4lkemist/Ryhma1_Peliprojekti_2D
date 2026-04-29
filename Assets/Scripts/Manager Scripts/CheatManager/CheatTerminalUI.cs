using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class CheatTerminalUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private TextMeshProUGUI feedbackText;


    private const string GodModeCode = "iddqd";

    public void Show()
    {
        panel.SetActive(true);
        inputField.text = "";
        inputField.ActivateInputField();
        Time.timeScale = 0f;
        if (GameManager.Instance?.Player?.playerInput != null)
        {
            GameManager.Instance.Player.playerInput.enabled = false;
            Debug.Log("[CheatTerminal] PlayerInput disabled, timeScale=0");
        }
        else
            Debug.LogWarning("[CheatTerminal] playerInput is NULL — player will keep moving!");
    }

    public void Hide()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
        if (GameManager.Instance?.Player?.playerInput != null)
            GameManager.Instance.Player.playerInput.enabled = true;
    }


    public void OnSubmit()
    {
        string entered = inputField.text.Trim().ToLower();

        if (entered == GodModeCode)
        {
            if (CheatManager.Instance != null)
            CheatManager.Instance.ToggleGodMode();

            if(feedbackText != null)
            feedbackText.text = CheatManager.Instance.godModeActive ? "GOD MODE ON" : "GOD MODE OFF";
        }
        else
        {
            if(feedbackText != null)
            feedbackText.text = "Unknown code.";
        }

        inputField.text = "";
        Hide();
    }

     public void OnClose()
    {
        Hide();
    }
}
