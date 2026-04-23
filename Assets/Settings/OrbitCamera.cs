using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class OrbitCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 5f;
    public float sensitivity = 0.2f;
    public float zoomSpeed = 2f;

    float xRotation = 0f;
    float yRotation = 0f;

    bool isDraggingUI = false;

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                isDraggingUI = true;
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isDraggingUI = false;
        }
    }

    void LateUpdate()
    {
        if (isDraggingUI)
            return;

        if (Mouse.current.leftButton.isPressed)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();

            xRotation += delta.x * sensitivity;
            yRotation -= delta.y * sensitivity;
        }

        yRotation = Mathf.Clamp(yRotation, -80f, 80f);

        distance -= Mouse.current.scroll.ReadValue().y * zoomSpeed * 0.1f;
        distance = Mathf.Clamp(distance, 2f, 20f);

        Quaternion rotation = Quaternion.Euler(yRotation, xRotation, 0);
        Vector3 position = target.position - rotation * Vector3.forward * distance;

        transform.position = position;
        transform.LookAt(target);
    }
}