using UnityEngine;
using UnityEngine.AI;

public class NavMeshAnimatorBridge : MonoBehaviour
{
    [Header("Refs")]
    public NavMeshAgent agent;
    public Animator animator;

    [Header("Animator Params (match your controller)")]
    public string horParam = "Hor";
    public string vertParam = "Vert";
    public string stateParam = "State";
    public string jumpParam = "IsJump";

    [Header("Tuning")]
    public float maxWalkSpeed = 2.0f;
    public float dampTime = 0.15f;

    void Awake()
    {
        if (!agent) agent = GetComponent<NavMeshAgent>();
        if (!animator) animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!agent || !animator) return;

        // Use desiredVelocity instead of velocity — works even when CharacterMover
        // or CreatureMover is driving the actual movement, bypassing agent.velocity.
        Vector3 localVel = transform.InverseTransformDirection(agent.desiredVelocity);

        float hor  = Mathf.Clamp(localVel.x / maxWalkSpeed, -1f, 1f);
        float vert = Mathf.Clamp(localVel.z / maxWalkSpeed, -1f, 1f);

        float speed01 = Mathf.Clamp01(agent.desiredVelocity.magnitude / maxWalkSpeed);
        float state   = speed01 > 0.8f ? 1f : 0f;

        animator.SetFloat(horParam,   hor,   dampTime, Time.deltaTime);
        animator.SetFloat(vertParam,  vert,  dampTime, Time.deltaTime);
        animator.SetFloat(stateParam, state, dampTime, Time.deltaTime);

        animator.SetBool(jumpParam, false);
    }
}
