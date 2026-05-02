using UnityEngine;
using UnityEngine.AI;

public class RangerFollow : MonoBehaviour
{
    [Header("References")]
    public Transform player;

    [Header("Distance Settings")]
    public float followDistance = 2.0f;
    public float startChaseBuffer = 1.0f;

    [Header("Timing")]
    public float followDelay = 1.2f;
    public float repathRate = 0.25f;

    [Header("Look Settings")]
    public float lookRotationSpeed = 5f;

    [Header("Task Gate")]
    [Tooltip("Ranger won't move until this task index has been passed.")]
    public int followUnlockedAfterTask = 1;

    [Header("Teleport")]
    [Tooltip("If ranger is further than this from the player he teleports instead of walking.")]
    public float teleportDistance = 15f;
    [Tooltip("How far behind the player the ranger teleports to.")]
    public float teleportBehindOffset = 2f;

    private NavMeshAgent agent;
    private float moveTimer = 0f;
    private float nextRepath = 0f;
    private bool waitingToChase = false;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.autoBraking = false;
        agent.stoppingDistance = 0.1f;
    }

    void Update()
    {
        if (!player) return;

        bool followUnlocked = ToDoListManager.Instance == null ||
                              ToDoListManager.Instance.CurrentTaskIndex >= followUnlockedAfterTask;

        if (!followUnlocked)
        {
            agent.isStopped = true;
            Vector3 flatTarget = player.position;
            flatTarget.y = transform.position.y;
            LookAtPlayer(flatTarget);
            return;
        }

        Vector3 target = player.position;
        target.y = transform.position.y;

        float distance = Vector3.Distance(transform.position, target);

        // Teleport if too far away or stuck
        if (distance > teleportDistance)
        {
            TeleportToPlayer();
            return;
        }

        if (distance > followDistance + startChaseBuffer)
        {
            if (!waitingToChase)
            {
                waitingToChase = true;
                moveTimer = 0f;
            }

            moveTimer += Time.deltaTime;

            if (moveTimer >= followDelay)
            {
                if (Time.time >= nextRepath)
                {
                    nextRepath = Time.time + repathRate;

                    Vector3 direction = (target - transform.position).normalized;
                    Vector3 destination = target - direction * followDistance;

                    agent.isStopped = false;
                    agent.SetDestination(destination);
                }
            }
        }
        else
        {
            waitingToChase = false;
            moveTimer = 0f;
            agent.isStopped = true;
        }

        LookAtPlayer(target);
    }

    private void TeleportToPlayer()
    {
        // Find a spot just behind the player on NavMesh
        Vector3 playerForward = player.forward;
        Vector3 behindPlayer  = player.position - playerForward * teleportBehindOffset;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(behindPlayer, out hit, 3f, NavMesh.AllAreas))
        {
            agent.isStopped = true;
            agent.Warp(hit.position);
            waitingToChase = false;
            moveTimer = 0f;
            Debug.Log("[RangerFollow] Teleported to player.");
        }
    }

    void LookAtPlayer(Vector3 target)
    {
        Vector3 direction = target - transform.position;

        if (direction.sqrMagnitude < 0.5f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * lookRotationSpeed
        );
    }
}
