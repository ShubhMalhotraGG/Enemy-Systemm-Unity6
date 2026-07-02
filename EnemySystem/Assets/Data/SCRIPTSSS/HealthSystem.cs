using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class HealthSystem : MonoBehaviour
{
    [Header("Enemy Health Settings")]
    public int EnemyHealth = 5; // Health Of Enemy

    public Animator EnemyAnimator;
    public NavMeshAgent EnemyNavmeshAgent;
    public EnemyAiPinching EnemyAiScript;
    private void Start()
    {
        // Automatically Assigns the animator
       EnemyAnimator = GetComponent<Animator>();
       EnemyNavmeshAgent = GetComponent<NavMeshAgent>();
       EnemyAiScript = GetComponent<EnemyAiPinching>();
    }

    private void Update()
    {
        if(EnemyHealth <= 0) // If player damages the enemy enough kill the enemy
        {
            EnemyAnimator.enabled = false; // triggers the ragdoll
            EnemyNavmeshAgent.enabled = false; // Enemy AI features Disabled
            EnemyAiScript.enabled = false; // Enemy Movement Disabled
            Destroy(gameObject, 11); // Destroy the Whole Gameobject after 10 secs
        }
    }
}
