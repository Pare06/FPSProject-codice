using System.Linq;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed;
    public float damage = 0.5f;
    public Weapon weapon;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speed = 5f;
        Destroy(gameObject, 10);
    }

    public virtual void OnCollisionEnter(Collision other)
    {
        Enemy enemy = other.gameObject.ToEnemy();
        if (enemy != null)
        {
            weapon.SpawnParticles(enemy.transform.position);
            enemy.Damage(damage);
        }
        Destroy(gameObject);
    }

    public virtual void Explode(float radius, float exDamage)
    {
        var enemies = Physics.OverlapSphere(transform.position, radius).Select(e => e.GetComponent<Enemy>()).Where(e => e != null);

        enemies.ToList().ForEach(e => e.Damage(exDamage));
    }
}
