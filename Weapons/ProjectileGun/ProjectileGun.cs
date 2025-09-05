using System.Collections;
using UnityEngine;

[Stats(
    damage: "0.5",
    fireRate: "5",
    ammoCount: "40",
    accuracy: "9",
    name: "Projectile Gun",
    description: "spawn spawn fn"
)]
[AnimatorController("Animations/Projectile Gun/projectileGunAnimations")]
[Crosshair("Sprites/Crosshairs/crosshair4")]
[AmmoType(AmmoType.SMG)]
public class ProjectileGun : Weapon
{
    public float speed;
    public Coroutine fireCoroutine;
    public Coroutine resumeCoroutine;

    public ProjectileGun() : this(40)
    {

    }

    public ProjectileGun(int ammo)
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
            GameObject newObject = Object.Instantiate(WeaponSpawner.projectilePrefab, newPos, playerTransform.rotation);
            newObject.GetComponent<Rigidbody>().AddForce(playerTransform.forward * speed, ForceMode.Impulse);
            newObject.GetComponent<Projectile>().weapon = this;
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
