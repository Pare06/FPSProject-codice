using UnityEngine;

public abstract class PlayerTriggerable : MonoBehaviour
{
    public abstract void TriggerEnter(PlayerManager player);
    public abstract void TriggerStay(PlayerManager player);
    public abstract void TriggerExit(PlayerManager player);
}
