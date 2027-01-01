using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    [SerializeField] private Transform cam;
    [SerializeField] private float distance = 3f; // 상호작용 거리

    void Update()
    {
        if (!Keyboard.current.eKey.wasPressedThisFrame) // E 키를 눌렀는지 확인
        {
            return;
        }

        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, distance)) // 카메라 앞에 있는 오브젝트를 감지
        {
            Door door = hit.collider.GetComponentInParent<Door>(); // 상호작용할 수 있는 문을 찾음
            if (door != null)
            {
                door.Toggle();
            }
        }
    }
}