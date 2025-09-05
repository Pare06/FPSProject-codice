using UnityEngine;

public class RandomItem : MonoBehaviour
{
    public GameObject[] drops;

    private GameObject actualDrop;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        actualDrop = drops?.RandomElement(GameManager.Run.Random);
        if (actualDrop != null)
        {
            Instantiate(actualDrop, transform.position, Quaternion.identity);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
