using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SimpleFPSController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float mouseSensitivity = 120f;
    public Transform cam;

    CharacterController cc;
    float pitch;
    float yVel;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // LOOK (mouse only)
        float mx = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float my = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        transform.Rotate(0f, mx, 0f);                 // yaw on the body
        pitch = Mathf.Clamp(pitch - my, -85f, 85f);   // pitch on the camera
        cam.localEulerAngles = new Vector3(pitch, 0f, 0f);

        // MOVE (keyboard only)
        // MOVE (keyboard only, no Input Manager axes needed)
        int hRaw = (Input.GetKey(KeyCode.D) ? 1 : 0) + (Input.GetKey(KeyCode.A) ? -1 : 0);
        int vRaw = (Input.GetKey(KeyCode.W) ? 1 : 0) + (Input.GetKey(KeyCode.S) ? -1 : 0);
        Vector3 move = (transform.right * hRaw + transform.forward * vRaw).normalized * moveSpeed;

        // Debug: see if keys are read
        if (hRaw != 0 || vRaw != 0) Debug.Log($"Move: {hRaw},{vRaw}");


        // GRAVITY
        if (cc.isGrounded && yVel < 0f) yVel = -1f;
        yVel += Physics.gravity.y * Time.deltaTime;
        move.y = yVel;

        cc.Move(move * Time.deltaTime);
    }
}
