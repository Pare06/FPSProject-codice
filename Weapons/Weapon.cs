using System.Collections;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;

[HitParticles("Particle Systems/HitParticles")] // placeholder
public abstract class Weapon
{
    public int MaxAmmo { get; protected set; }
    public int Ammo { get; set; }
    public float CooldownSeconds { get; set; }
    public bool CanShoot { get; set; }

    // throw
    public float ThrowForce { get; set; } = 20f;
    public float StunTime { get; set; } = 2f;
    public float ThrowDamage { get; set; } = 3f;

    protected Weapon()
    {
        CanShoot = true;
        Ammo = MaxAmmo;
    }

    public abstract void Fire(Transform playerTransform);

    public virtual void SecondFire(Transform playerTransform)
    {
    }

    public virtual void Reload()
    {
    }

    public virtual void Throw(Transform cameraTransform)
    {
        Vector3 newPos = cameraTransform.position + cameraTransform.forward * 1.5f;
        GameObject newObject = Object.Instantiate(WeaponSpawner.gunPrefab, newPos, cameraTransform.rotation);
        ThrowableWeapon weapon = newObject.GetComponent<ThrowableGun>();
        weapon.force = ThrowForce;
        weapon.weapon = this;
        weapon.stunTime = StunTime;
        weapon.damage = ThrowDamage;

        newObject.GetComponent<Rigidbody>().AddForce(cameraTransform.forward * weapon.force, ForceMode.Impulse);

        Instances.PlayerManager.currentWeapon = null;
        Instances.RightAnimator.EmptyAnimation();
        Instances.Crosshair.sprite = null;
    }

    public virtual void StopFire()
    {
    }

    public virtual IEnumerator RunShootCooldown()
    {
        CanShoot = false;
        yield return new WaitForSeconds(CooldownSeconds);
        CanShoot = true;
    }

    public void RefreshVisuals()
    {
        RuntimeAnimatorController controller;
        Sprite crosshair;

        if (this is DualWeapon dual)
        {
            AnimatorControllerAttribute controllerAttr = dual.GetType().GetCustomAttribute<AnimatorControllerAttribute>();
            controller = controllerAttr != null
                ? controllerAttr.Controller
                : this.GetSingleType().GetCustomAttribute<AnimatorControllerAttribute>().Controller;

            CrosshairAttribute crosshairAttr = dual.GetType().GetCustomAttribute<CrosshairAttribute>();
            crosshair = crosshairAttr != null
                ? crosshairAttr.Sprite
                : this.GetSingleType().GetCustomAttribute<CrosshairAttribute>().Sprite;
        }
        else
        {
            controller = GetType().GetCustomAttribute<AnimatorControllerAttribute>().Controller;
            crosshair = GetType().GetCustomAttribute<CrosshairAttribute>().Sprite;
        }

        Instances.RightAnimator.runtimeAnimatorController = controller;
        Instances.LeftAnimator.runtimeAnimatorController = this is DualWeapon ? controller : null;
        Instances.Crosshair.sprite = crosshair;

        RefreshAmmo();
    }

    public void RefreshAmmo()
    {
        int remaining = Instances.PlayerManager.ammo[this.AmmoType()];
        
        if (this is DualWeapon dual)
        {
            Instances.LeftAmmoCounter.text = dual.LeftAmmo.ToString();
            Instances.LeftAmmoCounter.color = RatioColor((float)dual.LeftAmmo / MaxAmmo);
            Instances.RightAmmoCounter.text = dual.RightAmmo.ToString();
            Instances.RightAmmoCounter.color = RatioColor((float)dual.RightAmmo / MaxAmmo); 
        }
        else
        {
            Instances.RightAmmoCounter.text = Ammo.ToString();
            Instances.RightAmmoCounter.color = RatioColor((float)Ammo / MaxAmmo);

            Instances.LeftAmmoCounter.text = string.Empty;
        }

        Instances.RemainingAmmoCounter.text = remaining.ToString();
    }

    public void SpawnParticles(Vector3 position)
    {
        var particles = Object.Instantiate(WeaponSpawner.hitParticlesPrefab, position, Quaternion.identity).GetComponent<ParticleSystem>();
        var renderer = particles.GetComponent<ParticleSystemRenderer>();
        renderer.material = GetType().GetCustomAttribute<HitParticlesAttribute>().Particles;
        Object.Destroy(particles.gameObject, 5);
    }

    public string GetPreview()
    {
        StatsAttribute stats = GetType().GetCustomAttribute<StatsAttribute>()
                               ?? this.GetSingleType().GetCustomAttribute<StatsAttribute>();

        return
            $"{stats.Name}\n" +
            $"Damage: {stats.Damage}\n" +
            $"Fire rate: {stats.FireRate}\n" +
            $"Ammo count: {stats.AmmoCount}\n" +
            $"Accuracy: {stats.Accuracy}\n\n" +
            $"{stats.Description}";

    }

    private static Color RatioColor(float ratio)
    {
        return ratio switch
        {
            >= 0.4f => Color.green,
            >= 0.2f => Color.yellow,
            _ => Color.red
        };
    }
}