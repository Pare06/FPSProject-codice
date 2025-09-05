using UnityEngine;

public class TerminalInteraction : Interactable
{
    public GameObject termUI;
    public Terminal terminal;

    public bool isReadonly;
    public string initialText = string.Empty;

    public override void Interact()
    {
        termUI.SetActive(true);
        terminal.isReadonly = isReadonly;
        terminal.terminalText.text = initialText + "\n";
        if (!isReadonly)
        {
            terminal.terminalText.text += ">";
        }

        Instances.PlayerManager.canMove = false;
        Instances.PlayerManager.onTerminal = true; 
    }

    public override void FailInteract() {}
}
