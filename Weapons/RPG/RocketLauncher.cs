using UnityEngine;

[Stats(
    damage: "0.5",
    fireRate: "5",
    ammoCount: "40",
    accuracy: "9",
    name: "Rocket Launcher",
    description: "(placeholder)"
)]
[AnimatorController("Animations/Rocket Launcher/rocketLauncherAnimations")]
[Crosshair("Sprites/Crosshairs/crosshair4")]
[AmmoType(AmmoType.Rocket)]
public class RocketLauncher : Weapon
{
    public float speed;

    public RocketLauncher() : this(1)
    {

    }

    public RocketLauncher(int ammo)
    {
        speed = 2f;
        Ammo = ammo;
        MaxAmmo = 1;
        CooldownSeconds = 4f;
    }

    public override void Fire(Transform playerTransform)
    {
        Animations.Play(this, WeaponAnimation.Shoot, HandType.Right);
        Ammo--;
        Vector3 newPos = playerTransform.position + playerTransform.forward * 1.5f + playerTransform.up * -0.1f;
        GameObject newObject = Object.Instantiate(WeaponSpawner.rocketPrefab, newPos, playerTransform.rotation);
        newObject.GetComponent<Rigidbody>().AddForce(playerTransform.forward * speed, ForceMode.Impulse);
        newObject.GetComponent<Rocket>().weapon = this;
        RefreshAmmo();
    }
}
