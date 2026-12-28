using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
    [SerializeField] private Transform cam; // 카메라
    [SerializeField] private float sensitivity = 0.1f; // 마우스 감도
    private float pitch = 0f; // 위아래 각도

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // 커서를 가운데 고정하고 숨김
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 mouse = Mouse.current.delta.ReadValue(); // 마우스가 움직인 양
        pitch -= mouse.y * sensitivity;
        pitch = Mathf.Clamp(pitch, -80f, 80f);
        transform.Rotate(0f, mouse.x * sensitivity, 0f); // 몸을 좌우로 회전
        cam.localRotation = Quaternion.Euler(pitch, 0f, 0f); // 카메라를 상하로 회전
    }
}
