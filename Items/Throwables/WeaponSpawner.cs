using UnityEngine;

public class WeaponSpawner : MonoBehaviour
{
    public GameObject gun;
    public GameObject projectile;
    public GameObject shotgun;
    public GameObject rpg;
    public GameObject hitParticles;
    public GameObject enemyProjectile;
    public GameObject homingProjectile;
    public GameObject rocket;

    public static GameObject projectilePrefab;
    public static GameObject homingProjectilePrefab;
    public static GameObject gunPrefab;
    public static GameObject shotgunPrefab;
    public static GameObject rpgPrefab;
    public static GameObject hitParticlesPrefab;
    public static GameObject enemyProjectilePrefab;
    public static GameObject rocketPrefab;

    void Start()
    {
        projectilePrefab = projectile;
        homingProjectilePrefab = homingProjectile;
        gunPrefab = gun;
        shotgunPrefab = shotgun;
        hitParticlesPrefab = hitParticles;
        enemyProjectilePrefab = enemyProjectile;
        rocketPrefab = rocket;
        rpgPrefab = rpg;
    }
}