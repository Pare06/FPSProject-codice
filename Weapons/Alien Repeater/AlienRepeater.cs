using System.Collections;
using UnityEngine;

[Stats(
    damage: "0.5",
    fireRate: "10",
    ammoCount: "40",
    accuracy: "10",
    name: "Alien Repeater",
    description: "(placeholder)"
)]
[AnimatorController("Animations/Projectile Gun/projectileGunAnimations")]
[Crosshair("Sprites/Crosshairs/crosshair4")]
[AmmoType(AmmoType.SMG)]
public class AlienRepeater : Weapon
{
    public float speed;
    public Coroutine fireCoroutine;
    public Coroutine resumeCoroutine;

    public AlienRepeater() : this(40)
    {

    }

    public AlienRepeater(int ammo)
    {
        speed = 30f;
        // TODO - dual type
        Ammo = ammo;
        MaxAmmo = 40;
        CooldownSeconds = 0.1f;
    }

    public override void Fire(Transform playerTransform)
    {
        fireCoroutine = CoroutineRunner.Instance.StartCoroutine(FireCoroutine(playerTransform));
    }

    private IEnumerator FireCoroutine(Transform playerTransform)
    {
        CanShoot = false;
        while (true)
        {
            if (Ammo == 0)
            {
                break;
            }

            Animations.Play(this, WeaponAnimation.Shoot, HandType.Right);
            Ammo--;
            Vector3 newPos = playerTransform.position + playerTransform.forward * 1.5f + playerTransform.up * -0.1f;
            GameObject newObject = Object.Instantiate(WeaponSpawner.homingProjectilePrefab, newPos, playerTransform.rotation);
            newObject.GetComponent<HomingProjectile>().weapon = this;
            RefreshAmmo();
            yield return new WaitForSeconds(CooldownSeconds);
        }
    }

    public override void StopFire()
    {
        if (fireCoroutine != null)
        {
            CoroutineRunner.Instance.StopCoroutine(fireCoroutine);
        }

        if (resumeCoroutine == null)
        {
            resumeCoroutine = CoroutineRunner.Instance.StartCoroutine(ResumeShooting());
        }
    }

    private IEnumerator ResumeShooting()
    {
        yield return new WaitForSeconds(CooldownSeconds);
        CanShoot = true;
        resumeCoroutine = null;
    }
}
