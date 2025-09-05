using UnityEngine;

public class HomingProjectile : Projectile
{
    public Enemy target;
    public Rigidbody rb;
    public Transform visual;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speed = 15f;
        rb = GetComponent<Rigidbody>();
        Destroy(gameObject, 10);
        rb.AddForce(rb.transform.forward * (speed * 70));
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Debug.DrawRay(transform.position, transform.forward * 2f, Color.red, 0.1f);

        if (target && target.isDead)
        {
            target = null;
        }

        Collider[] hits = Physics.OverlapSphere(transform.position, 10);

        foreach (Collider c in hits)
        {
            Enemy enemy = c.GetComponent<Enemy>();
            if (enemy && !enemy.isDead)
            {
                Vector3 dirToEnemy = (enemy.transform.position - transform.position).normalized;

                if (Vector3.Angle(transform.forward, dirToEnemy) < 30)
                {
                    target = enemy;
                    break;
                }
            }
        }


        float turnSpeed = 180f;
        
        if (target != null)
        {
            Vector3 lookPos = target.transform.position - transform.position;
            Quaternion targetRotation = Quaternion.LookRotation(lookPos);
            rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, targetRotation, turnSpeed * Time.fixedDeltaTime));
            rb.linearVelocity = rb.transform.forward * speed;
        }

        visual.forward = Instances.CameraTransform.forward;
    }
}