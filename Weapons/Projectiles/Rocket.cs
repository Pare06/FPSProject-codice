using UnityEngine;

public class Rocket : Projectile
{
    void Start()
    {
        speed = 2f;
    }

    public override void OnCollisionEnter(Collision other)
    {
        Enemy enemy = other.gameObject.ToEnemy();
        if (enemy != null)
        {
            weapon.SpawnParticles(enemy.transform.position);
            enemy.Damage(damage);
        }

        Explode(10, 10);
        Destroy(gameObject);
    }
}