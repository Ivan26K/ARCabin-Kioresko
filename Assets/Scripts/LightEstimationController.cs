using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

/// Light Estimation: яскравість і колір реального освітлення застосовуються
/// до основного світла і ambient сцени – тобто до ВСІХ розміщених об'єктів.
/// Значення виводяться в Debug-панель (кнопка «Debug»).
public class LightEstimationController : MonoBehaviour
{
    [SerializeField] ARCameraManager cameraManager;
    [SerializeField] Light mainLight;
    [SerializeField] GameObject debugPanel;
    [SerializeField] Text debugText;
    [SerializeField] float lightIntensityMultiplier = 2f;

    void OnEnable() => cameraManager.frameReceived += OnFrameReceived;
    void OnDisable() => cameraManager.frameReceived -= OnFrameReceived;

    public void ToggleDebug() => debugPanel.SetActive(!debugPanel.activeSelf);

    void OnFrameReceived(ARCameraFrameEventArgs args)
    {
        var estimate = args.lightEstimation;
        float brightness = estimate.averageBrightness ?? 1f;
        Color color = estimate.colorCorrection ?? Color.white;

        mainLight.intensity = brightness * lightIntensityMultiplier;
        mainLight.color = color;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = color * brightness;

        debugText.text =
            $"Ambient Intensity: {(estimate.averageBrightness.HasValue ? brightness.ToString("F2") : "—")}\n" +
            $"Ambient Color: {(estimate.colorCorrection.HasValue ? $"R{color.r:F2} G{color.g:F2} B{color.b:F2}" : "—")}\n" +
            $"Світло: {mainLight.intensity:F2}";
    }
}
