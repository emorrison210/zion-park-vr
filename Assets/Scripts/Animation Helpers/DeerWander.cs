using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Animator))]
public class DeerWander : MonoBehaviour
{
    [Header("Wander Settings")]
    [Tooltip("How far the deer can wander from its start position.")]
    public float wanderRadius = 5f;
    [Tooltip("Min seconds between wanders.")]
    public float minIdleTime = 3f;
    [Tooltip("Max seconds between wanders.")]
    public float maxIdleTime = 8f;
    [Tooltip("How fast the deer walks when wandering.")]
    public float walkSpeed = 1.2f;

    [Header("Alert")]
    [Tooltip("If player gets closer than this, deer looks at them.")]
    public float alertDistance = 4f;
    [Tooltip("If player gets closer than this, deer runs away.")]
    public float fleeDistance = 2f;
    public float fleeSpeed = 4f;

    [Header("Player Reference")]
    public Transform player;

    private const string VERT  = "Vert";
    private const string STATE = "State";

    private Animator    animator;
    private NavMeshAgent agent;
    private Vector3     startPosition;
    private float       idleTimer;
    private bool        isWandering = false;
    private bool        isFleeing   = false;

    private void Start()
    {
        animator      = GetComponent<Animator>();
        agent         = GetComponent<NavMeshAgent>();
        startPosition = transform.position;

        idleTimer = Random.Range(0f, maxIdleTime);

        if (animator != null)
            animator.Play(animator.GetCurrentAnimatorStateInfo(0).fullPathHash,
                0, Random.Range(0f, 1f));

        // Auto-find player
        if (player == null)
        {
            var go = GameObject.FindWithTag("Player");
            if (go != null) player = go.transform;
        }
        if (agent != null)
        {
            agent.speed            = walkSpeed;
            agent.angularSpeed     = 180f;
            agent.stoppingDistance = 0.5f;
            agent.autoBraking      = true;
        }
    }

    private void Update()
    {
        CheckPlayerDistance();

        if (isFleeing)
        {
            UpdateFlee();
            return;
        }

        if (isWandering)
            UpdateWander();
        else
            UpdateIdle();
    }

    private void CheckPlayerDistance()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist < fleeDistance && !isFleeing)
        {
            isFleeing   = true;
            isWandering = false;
            StartFlee();
        }
        else if (dist > fleeDistance * 2f)
        {
            isFleeing = false;
        }
    }

    private void StartFlee()
    {
        if (agent == null) return;

        // Run away from player
        Vector3 fleeDir = (transform.position - player.position).normalized;
        Vector3 fleeTarget = transform.position + fleeDir * wanderRadius;

        if (NavMesh.SamplePosition(fleeTarget, out NavMeshHit hit, wanderRadius, NavMesh.AllAreas))
            agent.SetDestination(hit.position);

        agent.speed = fleeSpeed;
    }

    private void UpdateFlee()
    {
        SetAnimatorMoving(true, true);

        if (agent != null && agent.remainingDistance < 1f)
        {
            isFleeing  = false;
            agent.speed = walkSpeed;
        }
    }

    private void UpdateIdle()
    {
        SetAnimatorIdle();

        idleTimer -= Time.deltaTime;
        if (idleTimer <= 0f)
        {
            TryWander();
        }
    }

    private void TryWander()
    {
        if (agent == null)
        {
            idleTimer = Random.Range(minIdleTime, maxIdleTime);
            return;
        }

        Vector2 rand2D   = Random.insideUnitCircle * wanderRadius;
        Vector3 target   = startPosition + new Vector3(rand2D.x, 0, rand2D.y);

        if (NavMesh.SamplePosition(target, out NavMeshHit hit, wanderRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
            isWandering = true;
        }
        else
        {
            idleTimer = Random.Range(minIdleTime, maxIdleTime);
        }
    }

    private void UpdateWander()
    {
        if (agent == null) { isWandering = false; return; }

        SetAnimatorMoving(false, false);

        if (!agent.pathPending && agent.remainingDistance < 0.6f)
        {
            isWandering = false;
            idleTimer   = Random.Range(minIdleTime, maxIdleTime);
        }
    }

    private void SetAnimatorIdle()
    {
        animator.SetFloat(VERT,  0f, 0.3f, Time.deltaTime);
        animator.SetFloat(STATE, 0f, 0.3f, Time.deltaTime);
    }

    private void SetAnimatorMoving(bool run, bool flee)
    {
        float vert  = flee ? 1f : 0.5f;
        float state = flee ? 1f : 0f;
        animator.SetFloat(VERT,  vert,  0.2f, Time.deltaTime);
        animator.SetFloat(STATE, state, 0.2f, Time.deltaTime);
    }
}
