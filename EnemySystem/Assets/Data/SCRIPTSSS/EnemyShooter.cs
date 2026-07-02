using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;          // Player transform
    [SerializeField] private Transform firePoint;       // Where bullets spawn
    [SerializeField] private GameObject bulletPrefab;   // Projectile prefab
    [SerializeField] private Animator animator;         // Enemy Animator
    [SerializeField] private AudioSource ShootSound;    // Gunshot Sound Object

    [Header("Shooting Settings")]
    [SerializeField] private float fireRate = 1f;       // Shots per second
    [SerializeField] private float bulletSpeed = 20f;   // Speed of projectile
    [SerializeField] private float accuracySpread = 2f; // Random inaccuracy (degrees)

    private float nextFireTime;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        animator = GetComponent<Animator>();

        ShootSound = GetComponentInChildren<AudioSource>();
    }

    private void Update()
    {
        // Only fire if the animator says we're shooting AND cooldown is ready
        if (animator != null && animator.GetBool("IsShooting") && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + 1f / fireRate;
        }
    }

    private void Shoot()
    {
        ShootSound.Play();
        if (bulletPrefab == null || firePoint == null || player == null)
            return;

        // Direction to player with slight inaccuracy
        Vector3 direction = (player.position - firePoint.position).normalized;
        Vector3 spread = Random.insideUnitSphere * accuracySpread * 0.01f;
        Vector3 finalDir = (direction + spread).normalized;

        // Spawn bullet
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.LookRotation(finalDir));

        // Apply velocity (requires Rigidbody on bullet)
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
            rb.linearVelocity = finalDir * bulletSpeed;
        else
            bullet.transform.Translate(finalDir * bulletSpeed * Time.deltaTime, Space.World);

        // Cleanup after 5 seconds
        Destroy(bullet, 5f);
    }
}