using UnityEngine;
using BNG;

public class ChainSetup : MonoBehaviour
{
    public Rigidbody postLeft;
    public Rigidbody postRight;

    [Tooltip("How much the chain reacts when grabbed")]
    public float ChainReactForce = 3f;

    void Awake()
    {
        Rigidbody[] links = GetComponentsInChildren<Rigidbody>();

        for (int i = 0; i < links.Length; i++)
        {
            links[i].isKinematic = false;
            links[i].linearDamping = 1f;
            links[i].angularDamping = 1f;

            Grabbable existing = links[i].GetComponent<Grabbable>();
            if (existing != null)
                Destroy(existing);

            if (links[i].GetComponent<Climbable>() == null)
            {
                Climbable c = links[i].gameObject.AddComponent<Climbable>();
                c.GrabMechanic = GrabType.Precise;
                c.CanBeDropped = true;
                c.ParentToHands = false;
                c.SnapHandModel = false;
            }

            // Add chain reaction component
            ChainLinkReactor reactor = links[i].gameObject.AddComponent<ChainLinkReactor>();
            reactor.reactForce = ChainReactForce;

            // Chain links together with hinge joints
            HingeJoint hinge = links[i].gameObject.AddComponent<HingeJoint>();
            hinge.axis = new Vector3(1, 0, 0);

            if (i == 0)
                hinge.connectedBody = postLeft;
            else
                hinge.connectedBody = links[i - 1];
        }

        // Connect last link to right post
        if (links.Length > 0)
        {
            HingeJoint lastHinge = links[links.Length - 1].gameObject.AddComponent<HingeJoint>();
            lastHinge.connectedBody = postRight;
        }
    }
}