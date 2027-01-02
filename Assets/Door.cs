using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private float openAngle = 90f; // 열리는 각도
    [SerializeField] private AudioSource audioSource;  // 스피커
    [SerializeField] private AudioClip openSound;      // 여는 소리
    [SerializeField] private AudioClip closeSound;     // 닫는 소리

    private bool isOpen = false; // 문이 열려 있는지 여부

    public void Toggle()
    {
        isOpen = !isOpen;
        float angle = 0f; // 문을 닫을 때의 각도

        if (isOpen)
        {
            angle = openAngle; // 문을 열 때의 각도
            audioSource.PlayOneShot(openSound); // 여는 소리 재생
        }
        else
        {
            audioSource.PlayOneShot(closeSound); // 닫는 소리 재생
        }

        transform.localRotation = Quaternion.Euler(0f, angle, 0f);
    }
}