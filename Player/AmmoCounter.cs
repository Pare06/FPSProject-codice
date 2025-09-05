using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AmmoCounter : MonoBehaviour
{
    public TMP_Text leftAmmoText;
    public TMP_Text rightAmmoText;
    public TMP_Text remainingAmmoText;
    public TMP_Text interactText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Instances.LeftAmmoCounter = leftAmmoText;
        Instances.RightAmmoCounter = rightAmmoText;
        Instances.RemainingAmmoCounter = remainingAmmoText;
        Instances.InteractText = interactText;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
