using UnityEngine;

[DualType(typeof(DualGun))]
[AnimatorController("Animations/Gun/gunAnimations")]
[Crosshair("Sprites/Crosshairs/crosshair3")]
[Stats(
    damage: "1",
    fireRate: "1.25",
    ammoCount: "15",
    accuracy: "10",
    name: "Gun",
    description: "(placeholder)"
)]
[AmmoType(AmmoType.Pistol)]
public class Gun : Weapon
{
    public float damage = 1;

    public Gun() : this(15)
    {

    }

    public Gun(int ammo)
    {
        MaxAmmo = 15;
        Ammo = ammo;
        CooldownSeconds = 0.8f;
    }

    public override void Fire(Transform playerTransform)
    {
        CoroutineRunner.Instance.StartCoroutine(RunShootCooldown());
        Animations.Play(this, WeaponAnimation.Shoot, HandType.Right);
        Ammo--;

        if (Physics.Raycast(playerTransform.position, playerTransform.TransformDirection(Vector3.forward), out RaycastHit hit, Mathf.Infinity))
        {
            Vector3 location = hit.point;

            Enemy enemy = hit.collider.gameObject.GetComponent<Enemy>();
            if (enemy != null)
            {
                SpawnParticles(location);
                enemy.Damage(damage);
                CoroutineRunner.Instance.StartCoroutine(Instances.PlayerManager.LoadHitmarker());
            }
        }
    }
}
