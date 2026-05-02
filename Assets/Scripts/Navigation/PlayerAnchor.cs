using UnityEngine;

public class PlayerAnchor : MonoBehaviour
{
    public Transform head; // assign Main Camera

    void LateUpdate()
    {
        Vector3 p = head.position;
        p.y = transform.position.y; // keep anchor on ground plane
        transform.position = p;
    }
}
