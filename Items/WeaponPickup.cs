using System;
using UnityEngine;

public class WeaponPickup : Interactable
{
    public Collider itemCollider;
    public Weapon grabbedWeapon;
    public WeaponType weaponType;
    public bool isDropped = false;

    void Start()
    {
        interactText = "E: Grab weapon";
        itemCollider = GetComponent<Collider>();

        if (grabbedWeapon == null)
        {
            grabbedWeapon = weaponType switch
            {
                WeaponType.Gun => new Gun(),
                WeaponType.Shotgun => new Shotgun(),
                WeaponType.Assault => new AssaultRifle(),
                WeaponType.Projectile => new ProjectileGun(),
                WeaponType.DualShotgun => new DualShotgun(),
                WeaponType.AlienRepeater => new AlienRepeater(),
                WeaponType.RocketLauncher => new RocketLauncher(),
                _ => throw new ArgumentException("Tipo arma non impostato.")
            };
        }
    }

    public override void Interact()
    {
        if (Instances.PlayerManager.GiveWeapon(grabbedWeapon))
        {
            Destroy(gameObject);
        }
    }

    public override void FailInteract()
    {
    }
}

public enum WeaponType
{
    [SingleType(typeof(Gun))] Gun,
    [SingleType(typeof(Shotgun))] Shotgun,
    [SingleType(typeof(AssaultRifle))] Assault,
    [SingleType(typeof(ProjectileGun))] Projectile,
    [SingleType(typeof(Shotgun))] DualShotgun,
    [SingleType(typeof(AlienRepeater))] AlienRepeater,
    [SingleType(typeof(RocketLauncher))] RocketLauncher,
}