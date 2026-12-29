using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public Transform playerCamera;
    public float walkSpeed = 4f;
    public float crouchSpeed = 2f;
    public float jumpHeight = 1f;
    public float gravity = -15f;
    public float mouseSensitivity = 0.1f;

    CharacterController controller;
    float verticalSpeed, cameraPitch;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        Keyboard k = Keyboard.current;

        // Olhar
        Vector2 mouse = Mouse.current.delta.ReadValue() * mouseSensitivity;
        transform.Rotate(0f, mouse.x, 0f);
        cameraPitch = Mathf.Clamp(cameraPitch - mouse.y, -85f, 85f);
        playerCamera.localEulerAngles = new Vector3(cameraPitch, 0f, 0f);

        // Agachar
        bool crouch = k.leftCtrlKey.isPressed;
        controller.height = crouch ? 1f : 1.8f;
        controller.center = Vector3.up * (controller.height / 2f);
        playerCamera.localPosition = Vector3.up * (controller.height - 0.2f);

        // Andar
        float x = k.dKey.ReadValue() - k.aKey.ReadValue();
        float z = k.wKey.ReadValue() - k.sKey.ReadValue();
        Vector3 move = Vector3.ClampMagnitude(transform.right * x + transform.forward * z, 1f);
        move *= crouch ? crouchSpeed : walkSpeed;

        // Saltar e gravidade
        if (controller.isGrounded)
            verticalSpeed = k.spaceKey.wasPressedThisFrame && !crouch ? Mathf.Sqrt(-2f * gravity * jumpHeight) : -2f;
        verticalSpeed += gravity * Time.deltaTime;

        controller.Move((move + Vector3.up * verticalSpeed) * Time.deltaTime);
    }
}