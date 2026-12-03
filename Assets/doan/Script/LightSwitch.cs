using UnityEngine;

public class LightSwitch : MonoBehaviour, IInteractable
{
    [SerializeField] Light targetLight;

    public string Prompt => targetLight.enabled ? "Tắt đèn" : "Bật đèn";

    public void Interact() => targetLight.enabled = !targetLight.enabled;
}   
