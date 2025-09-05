using System.Collections;
using UnityEngine;

[AnimatorController("Animations/Assault Rifle/assaultRifleAnimations")]
[Crosshair("Sprites/Crosshairs/crosshair4")]
[Stats(
    damage: "0.5",
    fireRate: "6.5",
    ammoCount: "30",
    accuracy: "8",
    name: "Assault Rifle",
    description: "(placeholder)"
)]
[AmmoType(AmmoType.AssaultRifle)]
public class AssaultRifle : Weapon
{
    public float damage = 0.5f;
    private Coroutine fireCoroutine;

    public AssaultRifle() : this(30)
    {

    }

    public AssaultRifle(int ammo)
    {
        MaxAmmo = 30;
        Ammo = ammo;
        CooldownSeconds = 0.15f;
    }

    public override void Fire(Transform playerTransform)
    {
        fireCoroutine = CoroutineRunner.Instance.StartCoroutine(FireCoroutine(playerTransform));
    }

    private IEnumerator FireCoroutine(Transform playerTransform)
    {
        if (fireCoroutine != null) yield break;

        CanShoot = false;
        while (true)
        {
            if (Ammo == 0)
            {
                break;
            }

            Animations.Play(this, WeaponAnimation.Shoot, HandType.Right);

            Ammo--;
            RefreshAmmo();
            Debug.Log(Ammo);

            int minAngle = -5, maxAngle = 5;
            Vector3 hitDirection = Quaternion.Euler(Random.Range(minAngle, maxAngle), Random.Range(minAngle, maxAngle), 0) * playerTransform.TransformDirection(Vector3.forward);

            if (Physics.Raycast(playerTransform.position, hitDirection, out RaycastHit hit, Mathf.Infinity))
            {
                Enemy enemy = hit.collider.gameObject.ToEnemy();
                if (enemy)
                {
                    SpawnParticles(hit.point);
                    enemy.Damage(damage);
                    CoroutineRunner.Instance.StartCoroutine(Instances.PlayerManager.LoadHitmarker());
                }

                yield return new WaitForSeconds(CooldownSeconds);
            }
        }
    }

    public override void StopFire()
    {
        if (fireCoroutine != null)
        {
            CoroutineRunner.Instance.StopCoroutine(fireCoroutine);
        }

        if (!Instances.PlayerManager.reloading)
        {
            Animations.Play(this, WeaponAnimation.Idle, HandType.Right);
        }
        fireCoroutine = null;

        CoroutineRunner.Instance.StartCoroutine(ResumeShooting());
    }

    private IEnumerator ResumeShooting()
    {
        yield return new WaitForSeconds(CooldownSeconds);
        CanShoot = true;
    }
}
