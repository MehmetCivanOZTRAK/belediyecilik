using UnityEngine;
using UnityEngine.InputSystem;

// Bileşen kapatılınca (enabled = false) oyuncu durur ve fare serbest kalır; masa/evrak ekranı için bunu kullanın.
[RequireComponent(typeof(CharacterController))]
public class FpsController : MonoBehaviour
{
    [SerializeField] Transform cameraTransform;

    [Header("Hareket")]
    [SerializeField] float walkSpeed = 4f;
    [SerializeField] float sprintSpeed = 7f;
    [SerializeField] float jumpHeight = 1f;
    [SerializeField] float gravity = -20f;

    [Header("Uçma (UÇAN gücü)")]
    [SerializeField] float flySpeed = 6f;
    [SerializeField] float glideSpeed = 1.5f;
    [Tooltip("Oyuncu bu yükseklikten (dünya Y'si) yukarı çıkamaz")]
    [SerializeField] float maxFlyHeight = 20f;

    [Header("Bakış")]
    // shortcut: fare için ayarlı, gamepad desteği istenirse sağ çubuk deltaTime ile çarpılmalı
    [SerializeField] float mouseSensitivity = 0.1f;
    [SerializeField] float maxPitch = 85f;

    CharacterController controller;
    InputAction move, look, jump, sprint;
    float pitch;
    float verticalSpeed;

    public float SpeedMultiplier { get; set; } = 1f;
    public float JumpMultiplier { get; set; } = 1f;
    public bool CanFly { get; set; }

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        var actions = InputSystem.actions;
        move = actions.FindAction("Player/Move", true);
        look = actions.FindAction("Player/Look", true);
        jump = actions.FindAction("Player/Jump", true);
        sprint = actions.FindAction("Player/Sprint", true);
    }

    void OnEnable() => SetCursorLocked(true);
    void OnDisable() => SetCursorLocked(false);

    void Update()
    {
        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            SetCursorLocked(false);
        else if (Cursor.lockState != CursorLockMode.Locked && Mouse.current?.leftButton.wasPressedThisFrame == true)
            SetCursorLocked(true);
        else if (Cursor.lockState == CursorLockMode.Locked)
            Look();

        Move();
    }

    void Look()
    {
        Vector2 delta = look.ReadValue<Vector2>() * mouseSensitivity;
        transform.Rotate(0f, delta.x, 0f);
        pitch = Mathf.Clamp(pitch - delta.y, -maxPitch, maxPitch);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void Move()
    {
        if (CanFly)
        {
            if (jump.IsPressed())
                verticalSpeed = transform.position.y < maxFlyHeight ? flySpeed : 0f;
            else
                verticalSpeed = controller.isGrounded ? -2f : -glideSpeed;
        }
        else if (controller.isGrounded)
        {
            // Sıfır yerine küçük bir eksi değer, yokuş inerken yerden kopmayı önler.
            verticalSpeed = jump.WasPressedThisFrame() ? Mathf.Sqrt(jumpHeight * JumpMultiplier * -2f * gravity) : -2f;
        }
        if (!CanFly)
            verticalSpeed += gravity * Time.deltaTime;

        Vector2 input = Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f);
        float speed = (sprint.IsPressed() ? sprintSpeed : walkSpeed) * SpeedMultiplier;
        Vector3 velocity = (transform.right * input.x + transform.forward * input.y) * speed;
        velocity.y = verticalSpeed;

        CollisionFlags hit = controller.Move(velocity * Time.deltaTime);
        if ((hit & CollisionFlags.Above) != 0 && verticalSpeed > 0f)
            verticalSpeed = 0f;
    }

    static void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
