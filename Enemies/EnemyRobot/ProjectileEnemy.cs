using System.Collections;
using UnityEngine;

public class ProjectileEnemy : Enemy
{
    public float projectileSpeed;

    public override void Awake()
    {
        base.Awake();
        RangedProjectileAttack();
    }

    public override void MeleeAttack()
    {
    }

    public override void RangedHitscanAttack()
    {
    }

    public override void RangedProjectileAttack()
    {
        StartCoroutine(RangedProjectileCoroutine());
    }

    private IEnumerator RangedProjectileCoroutine()
    {
        while (!isDead)
        {
            yield return new WaitForSeconds(rangedAttackCooldown);
            if (!isDead && Vector3.Distance(transform.position, target.transform.position) <= rangedAttackRange && !stunned && canShoot)
            {
                Vector3 direction = (target.transform.position - transform.position).normalized;

                if (!Physics.Raycast(transform.position, direction, out RaycastHit hit, rangedAttackRange)) continue;
                if (Physics.Raycast(transform.position, direction, hit.distance, LayerMask.GetMask("Map"))) continue;

                Quaternion rotation = Quaternion.LookRotation(direction);
                GameObject newObject = Instantiate(WeaponSpawner.enemyProjectilePrefab, transform.position, rotation);
                newObject.GetComponent<Rigidbody>().AddForce(direction * projectileSpeed, ForceMode.Impulse);
                Animations.Play(childAnimator, EntityAnimation.Shoot);
            }
        }
    }
}
