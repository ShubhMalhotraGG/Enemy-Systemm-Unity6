using UnityEngine;
using UnityEngine.AI;

public class HealthSystemForShooter : MonoBehaviour
{
    [Header("Enemy Health Settings")]
    public int EnemyHealth = 5; // Health Of Enemy

    public Animator EnemyAnimator;
    public NavMeshAgent EnemyNavmeshAgent;
    public EnemyShooterAi GunEnemyAiScript;
    public FootstepSystem FootstepSounds;
    private void Start()
    {
        // Automatically Assigns the animator
        EnemyAnimator = GetComponent<Animator>();
        EnemyNavmeshAgent = GetComponent<NavMeshAgent>();
        GunEnemyAiScript = GetComponent<EnemyShooterAi>();
        FootstepSounds = GetComponent<FootstepSystem>();
    }

    private void Update()
    {
        if (EnemyHealth <= 0) // If player damages the enemy enough kill the enemy
        {
            EnemyAnimator.enabled = false; // triggers the ragdoll
            EnemyNavmeshAgent.enabled = false; // Disables Ai Features Of enemy
            GunEnemyAiScript.enabled = false; // Disables The Enemy Movement script
            FootstepSounds.enabled = false; // Stops Footsteps Sound when enemy Dies

            Destroy(gameObject, 11); // Destroy the Whole Gameobject after 10 secs
        }
    }
}
