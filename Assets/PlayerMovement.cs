using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    void Update()
    {
        Vector3 dir = Vector3.zero;
        if (Keyboard.current.wKey.isPressed)
        {
            dir += Vector3.forward;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            dir += Vector3.left;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            dir += Vector3.back;
        }
        if (Keyboard.current.dKey.isPressed)
        {
            dir += Vector3.right;
        }
        transform.Translate(dir.normalized * speed * Time.deltaTime);
    }
}
