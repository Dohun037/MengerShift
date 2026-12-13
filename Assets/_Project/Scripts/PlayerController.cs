using UnityEngine;
using UnityEngine.InputSystem;

// 1인칭 플레이어. wasd 이동, 마우스 시점, space 점프. shift 중에는 wasd가 큐브 회전용이라 걷지 않는다.
public class PlayerController : MonoBehaviour
{
    public Transform cameraPivot;
    public float moveSpeed = 5f;
    public float jumpSpeed = 7f;
    public float gravity = -20f;
    public float mouseSensitivity = 0.1f;

    CharacterController controller;
    bool frozen;
    float pitch;
    float verticalSpeed;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        Mouse mouse = Mouse.current;

        // esc로 커서 해제, 클릭으로 다시 잠금
        if (kb.escapeKey.wasPressedThisFrame) Cursor.lockState = CursorLockMode.None;
        if (mouse.leftButton.wasPressedThisFrame) Cursor.lockState = CursorLockMode.Locked;
        if (frozen) return;

        // 몸은 좌우, 카메라는 위아래 회전.
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 look = mouse.delta.ReadValue() * mouseSensitivity;
            transform.Rotate(0f, look.x, 0f);
            pitch = Mathf.Clamp(pitch - look.y, -85f, 85f);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        // 이동
        float x = 0f;
        float z = 0f;
        if (!kb.shiftKey.isPressed)
        {
            if (kb.wKey.isPressed) z += 1f;
            if (kb.sKey.isPressed) z -= 1f;
            if (kb.dKey.isPressed) x += 1f;
            if (kb.aKey.isPressed) x -= 1f;
        }
        Vector3 move = (transform.right * x + transform.forward * z).normalized * moveSpeed;

        if (controller.isGrounded && verticalSpeed < 0f) verticalSpeed = -2f; // 바닥에 붙인다.
        if (controller.isGrounded && kb.spaceKey.wasPressedThisFrame) verticalSpeed = jumpSpeed;
        verticalSpeed += gravity * Time.deltaTime;
        move.y = verticalSpeed;

        controller.Move(move * Time.deltaTime);
    }

    // 큐브가 돌거나 순간이동할 때 입력과 충돌 끔.
    public void SetFrozen(bool value)
    {
        frozen = value;
        verticalSpeed = 0f;
        controller.enabled = !value;
    }
}
