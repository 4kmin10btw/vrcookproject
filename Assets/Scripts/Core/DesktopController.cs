using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Режим для проверки без шлема: WASD + мышь, захват — левая кнопка мыши (луч из камеры).
/// </summary>
public class DesktopController : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float lookSensitivity = 2f;
    public float grabDistance = 2.5f;

    private Camera cam;
    private Grabbable current;
    private float pitch;

    private void Awake()
    {
        cam = GetComponentInChildren<Camera>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        // мышь
        Vector2 delta = Mouse.current.delta.ReadValue();
        transform.Rotate(Vector3.up, delta.x * lookSensitivity * 0.05f);
        pitch = Mathf.Clamp(pitch - delta.y * lookSensitivity * 0.05f, -80f, 80f);
        cam.transform.localRotation = Quaternion.Euler(pitch, 0, 0);

        // WASD
        Vector2 wasd = Keyboard.current.wKey.ReadValue() * Vector2.up
                     + Keyboard.current.sKey.ReadValue() * Vector2.down
                     + Keyboard.current.aKey.ReadValue() * Vector2.left
                     + Keyboard.current.dKey.ReadValue() * Vector2.right;
        Vector3 move = (cam.transform.forward * wasd.y + cam.transform.right * wasd.x);
        move.y = 0;
        transform.position += move * moveSpeed * Time.deltaTime;

        // захват
        if (Mouse.current.leftButton.wasPressedThisFrame) TryGrab();
        if (current != null)
        {
            current.transform.position = cam.transform.position + cam.transform.forward * 1.0f;
            current.transform.rotation = cam.transform.rotation;
            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                current.Release();
                current = null;
            }
        }
    }

    private void TryGrab()
    {
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, grabDistance))
        {
            var g = hit.collider.GetComponentInParent<Grabbable>();
            if (g != null && !g.IsGrabbed)
            {
                current = g;
                g.Grab(null); // позицию задаём сами каждый кадр
            }
        }
    }
}
