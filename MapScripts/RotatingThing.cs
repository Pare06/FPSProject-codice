using UnityEngine;

public class RotatingThing : MonoBehaviour
{
    public bool isRotatingThing;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (isRotatingThing) transform.Rotate(0f, 0.2f, 0f);
        else transform.Rotate(0f, 0.01f, 0.01f);
    }
}
