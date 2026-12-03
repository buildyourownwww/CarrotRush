using UnityEngine;
using TMPro;

public class FPSCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text fpsText;

    private float elapsedTime;
    private int frameCount;

    void Update()
    {
        elapsedTime += Time.unscaledDeltaTime;
        frameCount++;

        if (elapsedTime >= 0.5f)
        {
            float fps = frameCount / elapsedTime;

            fpsText.text = "FPS: " + Mathf.RoundToInt(fps);

            elapsedTime = 0f;
            frameCount = 0;
        }
    }
}