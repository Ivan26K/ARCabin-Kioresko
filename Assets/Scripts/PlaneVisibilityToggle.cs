using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

/// Кнопка «Показати/сховати площини». Raycast працює і з прихованими площинами.
public class PlaneVisibilityToggle : MonoBehaviour
{
    [SerializeField] ARPlaneManager planeManager;
    [SerializeField] Text buttonLabel;
    bool planesVisible = true;

    void OnEnable() => planeManager.trackablesChanged.AddListener(OnPlanesChanged);
    void OnDisable() => planeManager.trackablesChanged.RemoveListener(OnPlanesChanged);

    void OnPlanesChanged(ARTrackablesChangedEventArgs<ARPlane> args)
    {
        foreach (var plane in args.added) plane.gameObject.SetActive(planesVisible);
    }

    public void Toggle()
    {
        planesVisible = !planesVisible;
        foreach (var plane in planeManager.trackables) plane.gameObject.SetActive(planesVisible);
        buttonLabel.text = planesVisible ? "Сховати площини" : "Показати площини";
    }
}
