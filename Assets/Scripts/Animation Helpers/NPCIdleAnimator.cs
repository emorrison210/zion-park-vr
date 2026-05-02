using UnityEngine;

public class NPCIdleAnimator : MonoBehaviour
{
    [Header("Animator Params — must match Character_Movement controller")]
    public string horParam   = "Hor";
    public string vertParam  = "Vert";
    public string stateParam = "State";
    public string jumpParam  = "IsJump";

    [Header("Idle Sway")]
    [Tooltip("Adds a subtle random look-around motion to the idle.")]
    public bool enableIdleSway = true;
    public float swaySpeed  = 0.3f;
    public float swayAmount = 0.08f;

    [Header("Face Player")]
    [Tooltip("Slowly turns to face the player when nearby.")]
    public bool facePlayer = true;
    public Transform playerTarget;
    public float lookSpeed = 2f;
    public float lookRange = 4f;

    private Animator animator;
    private float swayTimer;

    private void Start()
    {
        animator = GetComponent<Animator>();

        if (animator == null)
            Debug.LogWarning("[NPCIdle] No Animator found on " + gameObject.name);

        if (playerTarget == null)
        {
            var go = GameObject.FindWithTag("Player");
            if (go != null) playerTarget = go.transform;
        }
    }

    private void Update()
    {
        if (animator == null) return;

        animator.SetFloat(horParam,   0f, 0.2f, Time.deltaTime);
        animator.SetFloat(vertParam,  0f, 0.2f, Time.deltaTime);
        animator.SetFloat(stateParam, 0f, 0.2f, Time.deltaTime);
        animator.SetBool(jumpParam,   false);

        if (enableIdleSway)
        {
            swayTimer += Time.deltaTime * swaySpeed;
            float sway = Mathf.Sin(swayTimer) * swayAmount;
            animator.SetFloat(vertParam, sway, 0.5f, Time.deltaTime);
        }

        // Face player if nearby
        if (facePlayer && playerTarget != null)
        {
            float dist = Vector3.Distance(transform.position, playerTarget.position);
            if (dist < lookRange)
            {
                Vector3 dir = playerTarget.position - transform.position;
                dir.y = 0f;
                if (dir != Vector3.zero)
                {
                    Quaternion target = Quaternion.LookRotation(dir);
                    transform.rotation = Quaternion.Slerp(transform.rotation, target,
                        Time.deltaTime * lookSpeed);
                }
            }
        }
    }
}
