using UnityEngine;
using UnityEngine.AI;

public class EnemyShooterAi : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Animator animator;
    public NavMeshAgent agent;

    [Header("Waypoints")]
    public Transform[] waypoints;
    private int currentWaypointIndex = 0;

    [Header("Detection Settings")]
    public float detectionRange = 15f;
    public float attackRange = 8f;
    public float loseSightRange = 20f;

    [Header("Patrol Settings")]
    public float idleTimeAtWaypoint = 2f;
    private float idleTimer = 0f;

    [Header("Movement Speeds")]
    public float walkSpeed = 1.5f;
    public float runSpeed = 3.5f;

    private enum EnemyState { Idle, Patrol, Chase, Attack }
    private EnemyState currentState;

    void Start()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (animator == null) animator = GetComponent<Animator>();
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj) player = playerObj.transform;
        }

        if (waypoints.Length > 0)
        {
            currentState = EnemyState.Patrol;
            SetNextWaypoint();
        }
        else
        {
            currentState = EnemyState.Idle;
        }
    }

    void Update()
    {
        // Update animation bools based on current state
        UpdateAnimatorBools();

        // State machine
        switch (currentState)
        {
            case EnemyState.Idle:
                HandleIdle();
                break;
            case EnemyState.Patrol:
                HandlePatrol();
                break;
            case EnemyState.Chase:
                HandleChase();
                break;
            case EnemyState.Attack:
                HandleAttack();
                break;
        }

        animator.SetFloat("Speed", agent.velocity.magnitude);
    }

    void UpdateAnimatorBools()
    {
        // Only one movement bool is true at a time
        bool walking = (currentState == EnemyState.Patrol);
        bool running = (currentState == EnemyState.Chase);
        bool shooting = (currentState == EnemyState.Attack);

        animator.SetBool("IsWalking", walking);
        animator.SetBool("IsRunning", running);
        animator.SetBool("IsShooting", shooting);
    }

    void HandleIdle()
    {
        agent.isStopped = true;

        // Always check for the player first
        if (PlayerInRange(detectionRange))
        {
            TransitionToState(EnemyState.Chase);
            return;
        }

        // Only wait if we have waypoints to patrol
        if (waypoints.Length > 0)
        {
            idleTimer -= Time.deltaTime;
            if (idleTimer <= 0f)
            {
                TransitionToState(EnemyState.Patrol);
            }
        }
    }

    void HandlePatrol()
    {
        agent.isStopped = false;
        agent.speed = walkSpeed;

        if (PlayerInRange(detectionRange))
        {
            TransitionToState(EnemyState.Chase);
            return;
        }

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            TransitionToState(EnemyState.Idle);
            idleTimer = idleTimeAtWaypoint;
        }
    }

    void HandleChase()
    {
        agent.isStopped = false;
        agent.speed = runSpeed;

        if (PlayerInRange(attackRange))
        {
            TransitionToState(EnemyState.Attack);
            return;
        }

        if (!PlayerInRange(loseSightRange))
        {
            TransitionToState(EnemyState.Patrol);
            return;
        }

        agent.SetDestination(player.position);
    }

    void HandleAttack()
    {
        agent.isStopped = true;
        FacePlayer();

        if (!PlayerInRange(attackRange) && PlayerInRange(detectionRange))
        {
            TransitionToState(EnemyState.Chase);
            return;
        }

        if (!PlayerInRange(detectionRange))
        {
            TransitionToState(EnemyState.Patrol);
            return;
        }
    }

    bool PlayerInRange(float range)
    {
        if (player == null) return false;
        return Vector3.Distance(transform.position, player.position) <= range;
    }

    void FacePlayer()
    {
        if (player == null) return;
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0;
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
        }
    }

    void TransitionToState(EnemyState newState)
    {
        // Exit Attack state – no need to manually reset bools because UpdateAnimatorBools overwrites every frame
        currentState = newState;

        if (newState == EnemyState.Patrol && waypoints.Length > 0)
            SetNextWaypoint();
    }

    void SetNextWaypoint()
    {
        if (waypoints.Length == 0) return;
        agent.SetDestination(waypoints[currentWaypointIndex].position);
        currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, loseSightRange);
    }
}