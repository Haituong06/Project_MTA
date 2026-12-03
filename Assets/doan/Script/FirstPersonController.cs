using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [SerializeField] Transform cam;
    [SerializeField] float speed = 2.5f;
    [SerializeField] float sensitivity = 0.1f;

    CharacterController body;
    float pitch, fallSpeed;

    void Awake() => body = GetComponent<CharacterController>();
    void Start() => Cursor.lockState = CursorLockMode.Locked;

    void Update()
    {
        var kb = Keyboard.current;
        var mouse = Mouse.current;
        if (kb == null || mouse == null || Time.timeScale == 0f) return;

        Vector2 look = mouse.delta.ReadValue() * sensitivity;
        transform.Rotate(0f, look.x, 0f);
        pitch = Mathf.Clamp(pitch - look.y, -80f, 80f);
        cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        float x = (kb.dKey.isPressed ? 1 : 0) - (kb.aKey.isPressed ? 1 : 0);
        float z = (kb.wKey.isPressed ? 1 : 0) - (kb.sKey.isPressed ? 1 : 0);
        Vector3 move = Vector3.ClampMagnitude(
            transform.right * x + transform.forward * z, 1f) * speed;

        if (body.isGrounded && fallSpeed < 0f) fallSpeed = -1f;
        fallSpeed += Physics.gravity.y * Time.deltaTime;
        move.y = fallSpeed;
        body.Move(move * Time.deltaTime);
    }
}