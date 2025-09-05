using System;
using System.Collections;
using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public delegate bool ItemDelegate(PlayerManager manager);

    public Collider itemCollider;
    public ItemDelegate onPickup;
    public ItemType itemType;
    
    public AudioClip pickupSound;

    void Start()
    {
        itemCollider = GetComponent<Collider>();
        pickupSound = Resources.Load<AudioClip>("Sounds/SFX/marathonTermSFX"); 

        onPickup = itemType switch
        {
            ItemType.MiniHealth => CreateHeal(5),
            ItemType.SmallHealth => CreateHeal(25),
            ItemType.BigHealth => CreateHeal(50),
            ItemType.UltraHealth => UltraHeal,
            ItemType.GodMode => GodMode,
            ItemType.Explosive => (manager) => false, // TODO
            ItemType.Magazine => Magazine,
            ItemType.Key => (manager) => GiveItem(manager, Items.Key, false),
            _ => (manager) => false
        };
    }

    static bool UltraHeal(PlayerManager manager)
    {
        manager.health = PlayerManager.maxHealth;
        Debug.Log($"health: {manager.health}");
        return true;
    }

    static ItemDelegate CreateHeal(float amount)
    {
        return manager =>
        {
            if (manager.health < PlayerManager.maxHealth)
            {
                manager.health = Math.Min(PlayerManager.maxHealth, manager.health + amount);
            }

            Debug.Log($"health: {manager.health}");
            return true;
        };
    }

    bool Magazine(PlayerManager manager)
    {
        SpecificAmmo specific = GetComponent<SpecificAmmo>();
        if (specific != null)
        {
            manager.ammo[specific.Type] += specific.Count;
            return true;
        }

        Weapon inHand = manager.currentWeapon;
        if (inHand == null) return false;

        manager.ammo[inHand.AmmoType()] += ((Weapon)Activator.CreateInstance(inHand.GetType())).MaxAmmo;
        inHand.RefreshAmmo();
        return true;
    }

    static bool GodMode(PlayerManager manager)
    {
        if (manager.isInvincible) return false;
        CoroutineRunner.Instance.StartCoroutine(GodModeCoroutine(manager));
        return true;
    }

    public static IEnumerator GodModeCoroutine(PlayerManager manager)
    {
        manager.isInvincible = true;
        yield return new WaitForSeconds(10);
        manager.isInvincible = false;
    }

    static bool GiveItem(PlayerManager manager, string item, bool canBeDuplicate)
    {
        if (canBeDuplicate && manager.collectedItems.Contains(item)) return false;

        manager.collectedItems.Add(item);
        return true;
    }

    public enum ItemType
    {
        MiniHealth,
        SmallHealth,
        BigHealth,
        UltraHealth,
        GodMode,
        Explosive,
        Magazine,
        Key
    }
}