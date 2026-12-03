using UnityEngine;

public class FPSCounter : MonoBehaviour
{
    private float deltaTime;

    void Update()
    {
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;

        float fps = 1.0f / deltaTime;

        Debug.Log("FPS: " + Mathf.RoundToInt(fps));
    }
}