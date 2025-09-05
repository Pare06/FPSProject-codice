using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using Vector3 = UnityEngine.Vector3;

[DeathSprite("Sprites/placeholder")]
public abstract class Enemy : MonoBehaviour
{
    [SerializeField] protected float health;

    public float moveSpeed;
    public float detectRange;
    public float minDistance;

    public bool isAttacking = false;
    public bool knowsPosition = false;
    public float rangedAttackRange;
    public float meleeAttackRange;

    public float rangedAttackCooldown;
    public float meleeAttackCooldown;

    public GameObject[] drops;
    private GameObject actualDrop;

    public bool isDead = false;

    public Transform target;
    public NavMeshAgent navMeshAgent;
    public SpriteRenderer childRenderer;
    public Animator childAnimator;

    public float speedModifier = 1f;

    public bool burning = false;
    public bool bleeding = false;
    public bool stunned = false;
    public bool canShoot = false;
    public bool canMove = true;

    public abstract void MeleeAttack();
    public abstract void RangedHitscanAttack();
    public abstract void RangedProjectileAttack();

    private float animationAngle = 0;

    public virtual void Awake()
    {
    }

    public virtual void Update()
    {
        if (isDead) return;

        ChasePlayer();

        Vector3 targetPositionFlat = new Vector3(
            target.transform.position.x,
            transform.position.y,
            target.transform.position.z
        );

        Vector3 directionToTarget = (targetPositionFlat - transform.position).normalized;

        float targetAngle = Mathf.Atan2(directionToTarget.x, directionToTarget.z) * Mathf.Rad2Deg;

        float rotationSpeed = 90f;
        animationAngle = Mathf.MoveTowardsAngle(animationAngle, targetAngle, rotationSpeed * Time.deltaTime);

        float relativeAngle = Mathf.DeltaAngle(animationAngle, targetAngle);

        EntityAnimation animType = relativeAngle switch
        {
            >= -22.5f and <= 22.5f   => EntityAnimation.Front,
            > 22.5f and <= 67.5f     => EntityAnimation.FrontRight,
            > 67.5f and <= 112.5f    => EntityAnimation.Right,
            > 112.5f and <= 157.5f   => EntityAnimation.BackRight,
            < -22.5f and >= -67.5f   => EntityAnimation.FrontLeft,
            < -67.5f and >= -112.5f  => EntityAnimation.Left,
            < -112.5f and >= -157.5f => EntityAnimation.BackLeft,
            _                        => EntityAnimation.Back
        };

        canShoot = animType == EntityAnimation.Front;

        string animName = childAnimator.AnimationName();

        if (!animName.EndsWith(animType.ToString()) && !animName.EndsWith("Shoot"))
        {
            Animations.Play(childAnimator, animType);
        }
    }

    public virtual void Death()
    {
        StartCoroutine(Instances.PlayerManager.LoadHitmarker(Instances.DeadHitmarkerSprite));

        isDead = true;

        if (actualDrop != null)
        {
            Vector3 itemPosition = transform.position;
            itemPosition.y -= navMeshAgent.baseOffset - 0.5f;
            Instantiate(actualDrop, itemPosition, Quaternion.identity);
        }

        Animations.Play(childAnimator, EntityAnimation.Death);
    }

    public virtual void Start()
    {
        target = Instances.Player.transform;

        actualDrop = drops.Length == 0 ? null : drops.RandomElement(GameManager.Run.Random);
    }

    public void ChasePlayer()
    {
        if (!canMove) return;

        if (stunned)
        {
            navMeshAgent.updateRotation = false;
            navMeshAgent.isStopped = true;
            return;
        }

        float distance = Vector3.Distance(gameObject.transform.position, target.position);
        navMeshAgent.speed = moveSpeed * speedModifier;

        if (distance < 10)
        {
            Collider[] colliding = Physics.OverlapSphere(transform.position, 2, LayerMask.GetMask("Map"));
            foreach (GameObject go in colliding.Select(c => c.gameObject))
            {
                VerticalDoor door = go.GetComponent<VerticalDoor>();
                if (door != null)
                {
                    door.Interact();
                }
            }
        }

        if (detectRange > distance && distance > minDistance)
        {
            if (knowsPosition || !Physics.Linecast(gameObject.transform.position, target.position, LayerMask.GetMask("Map")))
            {
                navMeshAgent.isStopped = false;
                navMeshAgent.SetDestination(target.position);
            }
        }
        else
        {
            navMeshAgent.isStopped = true;
        }
    }

    public void Damage(float damage)
    {
        if (isDead) return;

        health -= damage;
        if (health <= 0)
        {
            Destroy(GetComponent<Collider>());
            Death();
        }
        else
        {
            Animations.Play(childAnimator, EntityAnimation.Damage);
        }
    }

    public void Burn(float dps, int seconds)
    {
        StartCoroutine(BurnCoroutine(dps, seconds));
    }

    private IEnumerator BurnCoroutine(float dps, int seconds)
    {
        burning = true;
        for (int i = 0; i < seconds; i++)
        {
            if (isDead || !burning) break;

            yield return new WaitForSeconds(1);
            Damage(dps);
            ParticleSystem ps = Instantiate(Instances.BurnParticles, transform.position, Quaternion.Euler(-90, 0, 0));
            ps.Play();
            Destroy(ps, 5);

            Collider[] colliding = Physics.OverlapSphere(transform.position, 2, LayerMask.GetMask("Map"));
            foreach (var enemy in colliding.Select(g => g.gameObject.GetComponent<Enemy>()).Where(e => e != null))
            {
                if (Random.value > 0.5f && !enemy.burning)
                {
                    enemy.Burn(dps, seconds - i);
                }
            }
        }

        burning = false;
    }

    public void Bleed(float dps, int seconds)
    {
        StartCoroutine(BleedCoroutine(dps, seconds));
    }

    private IEnumerator BleedCoroutine(float dps, int seconds)
    {
        bleeding = true;
        speedModifier -= 0.2f;

        for (int i = 0; i < seconds; i++)
        {
            if (isDead || !bleeding) break;

            yield return new WaitForSeconds(1);
            Damage(dps);
            ParticleSystem ps = Instantiate(Instances.BleedParticles, transform.position, Quaternion.Euler(-90, 0, 0));
            ps.Play();
            Destroy(ps, 5);
        }

        speedModifier += 0.2f;
        bleeding = false;
    }

    public void Stun(float seconds)
    {
        StartCoroutine(StunCoroutine(seconds));
    }

    private IEnumerator StunCoroutine(float seconds)
    {
        stunned = true;
        navMeshAgent.isStopped = true;
        yield return new WaitForSeconds(seconds);
        stunned = false;
    }
}
