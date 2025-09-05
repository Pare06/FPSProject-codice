using UnityEngine;

public class CameraBillboard : MonoBehaviour
{
    public Transform playerTransform;

    void Start()
    {
        playerTransform = Instances.CameraTransform;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.forward = playerTransform.forward;
    }
}
