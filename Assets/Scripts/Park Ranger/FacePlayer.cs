using UnityEngine;

public class FacePlayer : MonoBehaviour
{
    public Transform playerCamera;

    void LateUpdate()
    {
        if (!playerCamera) return;

        Vector3 dir = transform.position - playerCamera.position;
        dir.y = 0;

        if (dir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(dir);
    }
}