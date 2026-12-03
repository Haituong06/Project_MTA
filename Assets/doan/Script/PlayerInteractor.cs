using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] Camera cam;
    [SerializeField] TMP_Text promptText;
    [SerializeField] float range = 2.5f;

    void Update()
    {
        promptText.text = "";
        if (Time.timeScale == 0f) return;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, range)) return;

        var target = hit.collider.GetComponentInParent<IInteractable>();
        if (target == null) return;

        promptText.text = "[E] " + target.Prompt;
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            target.Interact();
    }
}