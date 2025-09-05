using UnityEngine;

public class PassiveItemPickup : Interactable
{
    public Collider itemCollider;
    public PassiveItem grabbedItem;

    void Start()
    {
        interactText = "E: Grab item";
        itemCollider = GetComponent<Collider>();

        grabbedItem = GameManager.RandomItem();
    }

    public override void Interact()
    {
        grabbedItem.Add(Instances.PlayerManager);
        Destroy(gameObject);
    }

    public override void FailInteract()
    {
    }
}