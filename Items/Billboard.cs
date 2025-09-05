using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Transform playerTransform;

    void Start()
    {
        playerTransform = Instances.Player.transform;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.forward = playerTransform.forward;
    }
}
