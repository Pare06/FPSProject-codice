using System.Collections;
using UnityEngine;

public class Dog : Enemy
{
    public override void MeleeAttack()
    {
        StartCoroutine(MeleeAttackCoroutine());
    }
    private IEnumerator MeleeAttackCoroutine()
    {
        while (!isDead)
        {
            yield return new WaitForSeconds(meleeAttackCooldown);
            if (!isDead && Vector3.Distance(transform.position, target.transform.position) < meleeAttackRange)
            {
                target.gameObject.ToManager().health--;
                Debug.Log(target.gameObject.ToManager().health);
            }
        }
    }

    public override void RangedHitscanAttack()
    {
        throw new System.NotImplementedException();
    }

    public override void RangedProjectileAttack()
    {
        throw new System.NotImplementedException();
    }

    public override void Death()
    {
        throw new System.NotImplementedException();
    }

    public override void Awake()
    {
        base.Awake();
        health = 5;
        moveSpeed = 25;
        detectRange = 20;
        meleeAttackRange = 3f;
        meleeAttackCooldown = 2;
        MeleeAttack();
    }
}
