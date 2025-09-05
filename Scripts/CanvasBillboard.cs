using UnityEngine;

public class CanvasBillboard : MonoBehaviour
{
    private Vector3 angles;
    private RectTransform rt;

    void Start()
    {
        rt = GetComponent<RectTransform>();
        angles = rt.localEulerAngles;
    }

    void Update()
    {
        rt.localEulerAngles = angles;
    }
}