using System.Collections;
using UnityEngine;

public class ThrowableWeapon : MonoBehaviour
{
    public float force;
    public float damage;
    public float stunTime;
    public bool goBack;

    public Rigidbody rb;
    public Weapon weapon;
    public Collider _collider;

    void Awake()
    {
        goBack = false;
        _collider = GetComponent<Collider>();
        damage = 2;
        StartCoroutine(ReturnWeapon());
        Physics.IgnoreCollision(_collider, Instances.Player.GetComponent<Collider>(), true);
    }

    void Update()
    {
        if (goBack)
        {
            transform.position = Vector3.MoveTowards(transform.position, Instances.Player.transform.position, 0.1f);
        }
    }

    public virtual void OnCollisionEnter(Collision collision)
    {
        Enemy enemy = collision.gameObject.ToEnemy();
        if (enemy != null)
        {
            enemy.Damage(damage);
        }
        if (!goBack && collision.gameObject.layer == LayerMask.GetMask("Map"))
        {
            StartReturning();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerManager player = other.gameObject.ToManager();
        if (player != null && enabled)
        {
            player.GiveWeapon(weapon);
            Destroy(gameObject);
        }
    }

    private IEnumerator ReturnWeapon()
    {
        yield return new WaitForSeconds(3);
        StartReturning();
    }

    private void StartReturning()
    {
        Physics.IgnoreCollision(_collider, Instances.Player.GetComponent<Collider>(), false);
        goBack = true;
        _collider.isTrigger = true;
    }
}
