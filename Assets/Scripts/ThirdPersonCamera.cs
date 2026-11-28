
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

    void Start()
    {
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

        cameraPivot.Rotate(Vector3.up * mouse.x *  sensivity, Space.World);

        pitch -= mouse.x * sensivity;
        pitch -= Mathf.Clamp(pitch, minPitch, maxPitch);

        cameraPitch.localEulerAngles = new Vector3(pitch, 0f, 0f);
    }
}
