using System.Collections;
using UnityEngine;

public class Teleporter : PlayerTriggerable
{
    public Vector3 position;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void TriggerEnter(PlayerManager player)
    {
        StartCoroutine(Teleport(player));
    }

    private IEnumerator Teleport(PlayerManager player)
    {
        player.characterController.enabled = false;
        yield return new WaitForEndOfFrame();

        Instances.Player.transform.position = position;
        player.transform.position = position;
        player.characterController.enabled = true;
    }

    public override void TriggerStay(PlayerManager player)
    {
    }

    public override void TriggerExit(PlayerManager player)
    {
    }
}
