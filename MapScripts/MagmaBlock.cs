using System.Collections;
using UnityEngine;

public class MagmaBlock : PlayerTriggerable
{
    private bool isSteppedOn;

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
        isSteppedOn = true;
        StartCoroutine(DamagePlayer(player));
    }

    public override void TriggerStay(PlayerManager player)
    {
    }

    public override void TriggerExit(PlayerManager player)
    {
        isSteppedOn = false;
    }

    private IEnumerator DamagePlayer(PlayerManager player)
    {
        while (isSteppedOn)
        {
            player.health -= 2;
            Debug.Log(player.health);
            yield return new WaitForSeconds(1);
        }
    }
}
