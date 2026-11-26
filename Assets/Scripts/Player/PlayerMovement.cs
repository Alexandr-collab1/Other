using UnityEngine;
using UnityEngine.InputSystem;

// Відповідає лише за переміщення гравця: ходьба (WASD), стрибок (Space) і гравітація.
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Рух")]
    [SerializeField] private float _moveSpeed = 5f;      // швидкість ходьби (м/с)

    [Header("Стрибок і гравітація")]
    [SerializeField] private float _jumpHeight = 1.2f;   // висота стрибка (м)
    [SerializeField] private float _gravity = -9.81f;    // сила тяжіння

    private CharacterController _controller;
    private float _verticalVelocity;                     // поточна швидкість по осі Y

    private void Awake()
    {
        // Кешуємо компонент один раз, щоб не шукати його кожен кадр
        _controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return; // клавіатура не підключена
        }

        Vector3 horizontalMove = GetHorizontalMove(keyboard);
        UpdateVerticalVelocity(keyboard);

        // Збираємо підсумковий рух і передаємо його контролеру
        Vector3 velocity = horizontalMove * _moveSpeed;
        velocity.y = _verticalVelocity;
        _controller.Move(velocity * Time.deltaTime);
    }

    // Читає WASD і повертає напрямок руху відносно того, куди дивиться гравець
    private Vector3 GetHorizontalMove(Keyboard keyboard)
    {
        float x = 0f;
        float z = 0f;

        if (keyboard.wKey.isPressed) z += 1f;
        if (keyboard.sKey.isPressed) z -= 1f;
        if (keyboard.dKey.isPressed) x += 1f;
        if (keyboard.aKey.isPressed) x -= 1f;

        Vector3 direction = transform.right * x + transform.forward * z;

        // Нормалізуємо, щоб по діагоналі гравець не бігав швидше
        return Vector3.ClampMagnitude(direction, 1f);
    }

    // Рахує вертикальну швидкість: стрибок і падіння
    private void UpdateVerticalVelocity(Keyboard keyboard)
    {
        bool isGrounded = _controller.isGrounded;

        // На землі тримаємо невелику силу вниз, щоб гравець "прилипав" до поверхні
        if (isGrounded && _verticalVelocity < 0f)
        {
            _verticalVelocity = -2f;
        }

        // Стрибок: швидкість, потрібна щоб піднятися на _jumpHeight
        if (isGrounded && keyboard.spaceKey.wasPressedThisFrame)
        {
            _verticalVelocity = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
        }

        // Гравітація постійно тягне гравця вниз
        _verticalVelocity += _gravity * Time.deltaTime;
    }
}
