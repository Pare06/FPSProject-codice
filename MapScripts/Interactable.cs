using System.Collections.Generic;
using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public List<UnityItem> ItemsNeeded;
    public string interactText;

    public abstract void Interact();
    public abstract void FailInteract();
}
