
using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform cameraPivot;
    public Transform cameraPitch;

    public float sensivity = 0.15f;
    public float minPitch = -30f;
    public float maxPitch = 65f;

    private float pitch = 15f;
    private float yaw;

    void Start()
    {
        yaw = cameraPivot.eulerAngles.y;

        pitch = cameraPitch.localEulerAngles.x;

        if (pitch > 180f)
        {
            pitch -= 360f;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Mouse.current == null)
        {
            return;
        }

        Vector2 mouse = Mouse.current.delta.ReadValue();

        yaw += mouse.x * sensivity;

        pitch -= mouse.x * sensivity;
        pitch -= Mathf.Clamp(pitch, minPitch, maxPitch);

        cameraPivot.rotation = Quaternion.Euler(0f, yaw, 0f);

        cameraPitch.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
