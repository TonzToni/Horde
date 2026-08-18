using UnityEngine;
using UnityEngine.InputSystem; 

public class CameraController : MonoBehaviour
{
    public float mouseSensitivity = 0.1f; 
    private float pitch = 0f;
    private float yaw = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Mouse.current == null) return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        yaw += mouseDelta.x * mouseSensitivity;
        pitch -= mouseDelta.y * mouseSensitivity;

        // Custom pitch rotation clamp (so you can't snap your neck)
        pitch = Mathf.Clamp(pitch, -89f, 89f);

        // Applies both axes to the Camera natively
        transform.eulerAngles = new Vector3(pitch, yaw, 0f);
    }
}