using UnityEngine;
using BNG;

public class ChainLinkReactor : MonoBehaviour
{
    public float reactForce = 3f;
    private Climbable climbable;
    private Rigidbody rb;
    private bool wasHeld = false;

    void Start()
    {
        climbable = GetComponent<Climbable>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (climbable == null || rb == null) return;

        bool isHeld = climbable.BeingHeld;

        if (isHeld && !wasHeld)
        {
            // Just grabbed — give chain a little jolt
            rb.AddForce(Vector3.down * reactForce, ForceMode.Impulse);

            // Also push nearby rigidbodies (neighboring links)
            Rigidbody[] nearby = GetComponentsInParent<Rigidbody>();
            foreach (Rigidbody r in nearby)
            {
                if (r != rb)
                    r.AddForce(Vector3.down * reactForce * 0.5f, ForceMode.Impulse);
            }
        }

        wasHeld = isHeld;
    }
}