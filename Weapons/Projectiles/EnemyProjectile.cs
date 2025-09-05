using UnityEngine;

public class EnemyProjectile : PlayerTriggerable
{
    public float damage = 0.5f;

    void OnTriggerEnter(Collider other)
    {
        Enemy enemy = other.gameObject.ToEnemy();
        EnemyProjectile projectile = other.gameObject.GetComponent<EnemyProjectile>();

        if (enemy == null && projectile == null)
        {
            Destroy(gameObject);
        }
    }

    public override void TriggerEnter(PlayerManager player)
    {
        player.health -= damage;
        Destroy(gameObject);
    }

    public override void TriggerStay(PlayerManager player)
    {
    }

    public override void TriggerExit(PlayerManager player)
    {
    }
}