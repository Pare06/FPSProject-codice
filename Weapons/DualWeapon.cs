using System.Collections;
using UnityEngine;

public abstract class DualWeapon : Weapon
{
    public int LeftAmmo;
    public int RightAmmo;
    public bool CanLeftShoot { get; set; } = true;
    public bool CanRightShoot { get; set; } = true;
    public bool ReloadingLeft = false;
    public bool ReloadingRight = false;

    public override void Fire(Transform playerTransform)
    {
        if (CanLeftShoot)
        {
            FireOne(HandType.Left, playerTransform);
            CoroutineRunner.Instance.StartCoroutine(RunLeftShootCooldown());
        }
    }

    public override void SecondFire(Transform playerTransform)
    {
        if (CanRightShoot)
        {
            FireOne(HandType.Right, playerTransform);
            CoroutineRunner.Instance.StartCoroutine(RunRightShootCooldown());
        }
    }

    public IEnumerator RunLeftShootCooldown()
    {
        CanLeftShoot = false;
        yield return new WaitForSeconds(CooldownSeconds);
        CanLeftShoot = true;
    }

    public IEnumerator RunRightShootCooldown()
    {
        CanRightShoot = false;
        yield return new WaitForSeconds(CooldownSeconds);
        CanRightShoot = true;
    }

    protected abstract void FireOne(HandType hand, Transform playerTransform);
}
