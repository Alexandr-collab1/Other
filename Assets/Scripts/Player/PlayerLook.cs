using UnityEngine;
using UnityEngine.InputSystem;

// Відповідає лише за огляд мишею: тіло гравця повертається вліво-вправо,
// а камера нахиляється вгору-вниз.
public class PlayerLook : MonoBehaviour
{
    [SerializeField] private Transform _cameraTransform;    // камера — дочірній об'єкт гравця
    [SerializeField] private float _mouseSensitivity = 0.1f; // чутливість миші
    [SerializeField] private float _maxLookAngle = 85f;      // межа нахилу голови вгору/вниз

    private float _cameraPitch;                              // поточний кут нахилу камери

    private void Start()
    {
        // Ховаємо курсор і фіксуємо його по центру екрана
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null)
        {
            return; // миша не підключена
        }

        // Наскільки зсунулась миша за цей кадр
        Vector2 mouseDelta = mouse.delta.ReadValue() * _mouseSensitivity;

        RotateBody(mouseDelta.x);
        RotateCamera(mouseDelta.y);
    }

    // Повертає все тіло гравця навколо осі Y (вліво-вправо)
    private void RotateBody(float amount)
    {
        transform.Rotate(Vector3.up * amount);
    }

    // Нахиляє тільки камеру (вгору-вниз), з обмеженням кута
    private void RotateCamera(float amount)
    {
        _cameraPitch -= amount;
        _cameraPitch = Mathf.Clamp(_cameraPitch, -_maxLookAngle, _maxLookAngle);
        _cameraTransform.localRotation = Quaternion.Euler(_cameraPitch, 0f, 0f);
    }
}
