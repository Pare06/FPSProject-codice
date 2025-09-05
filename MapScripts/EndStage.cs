using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndStage : PlayerTriggerable
{
    public string Scene;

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
        SceneManager.LoadSceneAsync(Scene, LoadSceneMode.Single);
    }

    public override void TriggerStay(PlayerManager player)
    {
        
    }

    public override void TriggerExit(PlayerManager player)
    {
        
    }
}
