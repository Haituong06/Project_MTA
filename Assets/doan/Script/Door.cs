using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] float openAngle = 90f;
    [SerializeField] float turnSpeed = 120f;

    Quaternion closed, opened;
    bool isOpen;

    public string Prompt => isOpen ? "Đóng cửa" : "Mở cửa";

    void Awake()
    {
        closed = transform.localRotation;
        opened = closed * Quaternion.Euler(0f, openAngle, 0f);
    }

    public void Interact() => isOpen = !isOpen;

    void Update()
    {
        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation, isOpen ? opened : closed,
            turnSpeed * Time.deltaTime);
    }
}