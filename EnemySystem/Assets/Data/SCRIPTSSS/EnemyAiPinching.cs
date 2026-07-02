using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(NavMeshAgent), typeof(Animator))]
public class EnemyAiPinching : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float chaseRange = 15f;
    [SerializeField] private float lostRange = 20f;
    [SerializeField] private float attackRange = 2.5f;      // Must be > stoppingDistance

    [Header("Movement")]
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float chaseSpeed = 5f;
    [SerializeField] private float patrolWaitTime = 2f;
    [SerializeField] private float stoppingDistance = 1.8f; // Stops this far from player

    [Header("Attack")]
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float attackDuration = 0.6f;
    [SerializeField] private float attackRecoveryTime = 0.3f;

    [Header("Patrol")]
    [SerializeField] private Transform[] patrolPoints;

    private NavMeshAgent agent;
    private Animator animator;
    private Transform player;

    private Vector3 currentPatrolTarget;
    private int currentPatrolIndex = 0;
    private bool isWaiting = false;
    private float waitTimer = 0f;

    private bool isAttacking = false;
    private float nextAttackTime = 0f;
    private Coroutine attackCoroutine = null;
    private bool isMovementLocked = false;

    private enum State { Patrol, Chase, Attack }
    private State currentState = State.Patrol;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
        else Debug.LogError("No object with tag 'Player' found!");

        if (patrolPoints.Length > 0) SetNextPatrolPoint();
        else currentPatrolTarget = transform.position;

        agent.stoppingDistance = stoppingDistance;
        agent.autoBraking = true;
    }

    void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        switch (currentState)
        {
            case State.Patrol:
                PatrolUpdate(distanceToPlayer);
                break;
            case State.Chase:
                ChaseUpdate(distanceToPlayer);
                break;
            case State.Attack:
                // Attack handled by coroutine
                break;
        }

        float speedForAnim = (isMovementLocked || currentState == State.Attack) ? 0f : agent.velocity.magnitude;
        animator.SetFloat("Speed", speedForAnim);
    }

    private void PatrolUpdate(float distanceToPlayer)
    {
        if (distanceToPlayer <= chaseRange)
        {
            currentState = State.Chase;
            isWaiting = false;
            return;
        }

        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                isWaiting = false;
                SetNextPatrolPoint();
            }
            return;
        }

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            isWaiting = true;
            waitTimer = patrolWaitTime;
            StopAgentMovement();
        }
        else
        {
            agent.speed = patrolSpeed;
            agent.isStopped = false;
        }
    }

    private void ChaseUpdate(float distanceToPlayer)
    {
        if (distanceToPlayer > lostRange)
        {
            currentState = State.Patrol;
            return;
        }

        // Attack if within range and cooldown ready
        if (distanceToPlayer <= attackRange && Time.time >= nextAttackTime && !isAttacking && currentState != State.Attack)
        {
            StopAgentMovement(); // Stop before attacking
            StartAttack();
            return;
        }

        // Only move if we are farther than stopping distance
        if (distanceToPlayer > stoppingDistance)
        {
            agent.speed = chaseSpeed;
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            // Within stopping distance: stop moving to avoid pushing
            if (!isAttacking)
                StopAgentMovement();
        }

        RotateTowardsPlayer();
    }

    private void StartAttack()
    {
        if (isAttacking || attackCoroutine != null) return;

        isAttacking = true;
        currentState = State.Attack;
        nextAttackTime = Time.time + attackCooldown;

        LockMovement();
        agent.ResetPath();
        agent.velocity = Vector3.zero;

        animator.SetTrigger("Attack");
        RotateTowardsPlayer();

        attackCoroutine = StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        yield return new WaitForSeconds(attackDuration);
        yield return new WaitForSeconds(attackRecoveryTime);

        isAttacking = false;
        attackCoroutine = null;
        UnlockMovement();

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        if (distanceToPlayer <= attackRange && Time.time >= nextAttackTime)
        {
            StartAttack(); // Immediate second attack if still in range
        }
        else if (distanceToPlayer <= chaseRange)
        {
            currentState = State.Chase;
        }
        else
        {
            currentState = State.Patrol;
        }
    }

    private void LockMovement()
    {
        isMovementLocked = true;
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        agent.ResetPath();
        agent.updatePosition = false;
        agent.updateRotation = false;
    }

    private void UnlockMovement()
    {
        isMovementLocked = false;
        agent.isStopped = false;
        agent.updatePosition = true;
        agent.updateRotation = true;
        // Restore stopping distance
        agent.stoppingDistance = stoppingDistance;
    }

    private void StopAgentMovement()
    {
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        agent.ResetPath();
    }

    private void RotateTowardsPlayer()
    {
        if (player == null) return;
        Vector3 dir = (player.position - transform.position).normalized;
        dir.y = 0;
        if (dir != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 10f);
        }
    }

    private void SetNextPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;
        currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
        currentPatrolTarget = patrolPoints[currentPatrolIndex].position;
        agent.SetDestination(currentPatrolTarget);
        agent.speed = patrolSpeed;
        agent.isStopped = false;
    }

    private void DealDamage()
    {
        if (player == null) return;
        // Connect to your player health system:
        // player.GetComponent<PlayerHealth>().TakeDamage(10);
        Debug.Log("Enemy punched player!");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, lostRange);
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, stoppingDistance);

        if (patrolPoints != null)
        {
            Gizmos.color = Color.green;
            foreach (Transform point in patrolPoints)
                if (point != null) Gizmos.DrawSphere(point.position, 0.3f);
        }
    }
}