using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public Transform playerTransform;
    public float mouseX;
    public float mouseY;
    public float mouseSensitivity = 2f;
    public float verticalRotation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Awake()
    {
        Instances.CameraTransform = transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (!Instances.PlayerManager.canMove) return;

        mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -90f, 90f);
        transform.localEulerAngles = verticalRotation * Vector3.right;

        playerTransform.Rotate(Vector3.up * mouseX);
    }
}
