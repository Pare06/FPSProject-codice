using System.Collections;
using UnityEngine;

public class TestDummy : Enemy
{
    public override void Awake()
    {
        base.Awake();
        MeleeAttack();
        RangedHitscanAttack();
    }

    public override void MeleeAttack()
    {
        StartCoroutine(MeleeAttackCoroutine());
    }
        
    private IEnumerator MeleeAttackCoroutine()
    {
        while (!isDead)
        {
            yield return new WaitForSeconds(meleeAttackCooldown);
            if (!isDead && Vector3.Distance(transform.position, target.transform.position) < meleeAttackRange && !stunned)
            {
                target.gameObject.ToManager().health--;
                Debug.Log(target.gameObject.ToManager().health);
            }
        }
    }

    public override void RangedHitscanAttack()
    {
        StartCoroutine(RangedHitscanCoroutine());
    }

    private IEnumerator RangedHitscanCoroutine()
    {
        while (!isDead)
        {
            yield return new WaitForSeconds(rangedAttackCooldown);
            if (!isDead && Vector3.Distance(gameObject.transform.position, target.transform.position) <= rangedAttackRange && !stunned)
            {
                Vector3 direction = (target.transform.position - transform.position).normalized;
                if (!Physics.Raycast(transform.position, direction, out RaycastHit hit, rangedAttackRange)) continue;
                PlayerManager player = hit.collider.gameObject.GetComponentInParent<PlayerManager>();
                if (player != null && new System.Random().NextDouble() > 0.2)
                {
                    player.health--;
                }
            }
        }
    } 

    public override void RangedProjectileAttack()
    {
        throw new System.NotImplementedException();
    }
}
