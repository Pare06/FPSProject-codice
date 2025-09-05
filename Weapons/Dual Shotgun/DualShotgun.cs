using UnityEngine;

[Crosshair("Sprites/Crosshairs/crosshair1")]
[AnimatorController("Animations/Dual Shotgun/dualShotgunAnimations")]
[Stats(
    damage: "0.3~0.8x10",
    fireRate: "0.6",
    ammoCount: "1x2",
    accuracy: "5",
    name: "Dual Shotgun",
    description: "(placeholder)"
)]
[SingleType(typeof(Shotgun), useAnimations: false)]
public class DualShotgun : DualWeapon
{
    public DualShotgun() : this(1, 1)
    {
    }

    public DualShotgun(int leftAmmo)
    {
        MaxAmmo = 1;
        LeftAmmo = leftAmmo;
        RightAmmo = MaxAmmo;
        CooldownSeconds = 1;
    }

    public DualShotgun(int leftAmmo, int rightAmmo) : this(leftAmmo)
    {
        RightAmmo = rightAmmo;
    }

    protected override void FireOne(HandType hand, Transform playerTransform)
    {
        if ((!CanLeftShoot && hand == HandType.Left) || (!CanRightShoot && hand == HandType.Right)) return;

        if (hand == HandType.Left)
        {
            if (LeftAmmo == 0) return;
            LeftAmmo--;
        }
        else
        {
            if (RightAmmo == 0) return;
            RightAmmo--;
        }

        Animations.Play(this, WeaponAnimation.Shoot, hand);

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

        CoroutineRunner.Instance.StartCoroutine(hand == HandType.Left
            ? Instances.PlayerManager.ReloadLeft(this, false)
            : Instances.PlayerManager.ReloadRight(this, false));
    }
}