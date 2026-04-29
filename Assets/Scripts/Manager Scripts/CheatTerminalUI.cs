using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
public class TerminalUI : MonoBehaviour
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
    }

    public void Hide()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void OnSubmit()
    {
        string entered = inputField.text.Trim().ToLower();

        if (entered == GodModeCode)
        {
            if (CheatManager.Instance != null)
            CheatManager.Instance.ToggleGodMode();

            if (feedbackText != null)
            feedbackText.text = CheatManager.Instance.godModeActive ? "GOD MODE ON" : "GOD MODE OFF";
        }
        else
        {
            if (feedbackText != null)
            feedbackText.text = "Unknown code";
        }

        inputField.text = "";
        inputField.ActivateInputField();
    }

    public void OnClose()
    {
        Hide();
    }
}

