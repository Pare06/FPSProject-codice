using UnityEngine;

[DualType(typeof(DualShotgun))]
[AnimatorController("Animations/Shotgun/shotgunAnimations")]
[Crosshair("Sprites/Crosshairs/crosshair2")]
[Stats(
    damage: "0.3~0.8x10",
    fireRate: "0.6",
    ammoCount: "3",
    accuracy: "5",
    name: "Shotgun",
    description: "(placeholder)"
)]
[AmmoType(AmmoType.Shotgun)]
public class Shotgun : Weapon
{
    public Shotgun() : this(3)
    {

    }

    public Shotgun(int ammo)
    {
        Ammo = ammo;
        MaxAmmo = 3;
        CooldownSeconds = 1.5f;
    }

    public override void Fire(Transform playerTransform)
    {
        CoroutineRunner.Instance.StartCoroutine(RunShootCooldown());
        Animations.Play(this, WeaponAnimation.Shoot, HandType.Right);
        Ammo--;

        int minAngle = -5, maxAngle = 5;
        float minDamage = 0.3f, maxDamage = 0.8f; 

        for (int i = 0; i < 10; i++)
        {
            Vector3 hitDirection = Quaternion.Euler(Random.Range(minAngle, maxAngle), Random.Range(minAngle, maxAngle),0) * playerTransform.TransformDirection(Vector3.forward);
            if (Physics.Raycast(playerTransform.position, hitDirection, out RaycastHit hit, Mathf.Infinity))
            {
                Enemy enemy = hit.collider.gameObject.ToEnemy();
                if (enemy != null && !enemy.isDead)
                {
                    SpawnParticles(hit.point);
                    enemy.Damage(Random.Range(minDamage, maxDamage));
                }
            }
        }
    }
}
