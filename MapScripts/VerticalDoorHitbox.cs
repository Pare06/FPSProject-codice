using System;
using UnityEngine;

public class VerticalDoorHitbox : MonoBehaviour
{
    private VerticalDoor parent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        parent = GetComponentInParent<VerticalDoor>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter(Collider other)
    {
        if (parent.goingDown)
        {
            PlayerManager player = other.GetComponent<PlayerManager>();
            if (player != null)
            {
                player.health = 0;
            }
        }
    }
}
