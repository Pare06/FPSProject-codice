using UnityEngine;

[SingleType(typeof(Gun))]
public class DualGun : DualWeapon
{
    public float damage = 1;

    public DualGun(int leftAmmo)
    {
        MaxAmmo = 15;
        LeftAmmo = leftAmmo;
        RightAmmo = MaxAmmo;
        CooldownSeconds = 0.8f;
    }

    public DualGun(int leftAmmo, int rightAmmo) : this(leftAmmo)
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
        Debug.Log($"{LeftAmmo}, {RightAmmo}");

        if (Physics.Raycast(playerTransform.position, playerTransform.TransformDirection(Vector3.forward), out RaycastHit hit, Mathf.Infinity))
        {
            Vector3 location = hit.point;

            Enemy enemy = hit.collider.gameObject.GetComponent<Enemy>();
            if (enemy != null)
            {
                SpawnParticles(location);
                enemy.Damage(damage);
            }
        }
    }

    public override void Throw(Transform cameraTransform)
    {
        throw new System.NotImplementedException();
    }
}
