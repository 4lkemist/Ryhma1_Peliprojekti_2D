using UnityEngine;

public class CheatTerminalInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private CheatTerminalUI terminalUI;

    public void Interact()
    {
        terminalUI.Show();
    }
}
