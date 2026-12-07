using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// Попап «Проскануйте простір…»: видно, поки немає жодної відстежуваної площини.
/// Якщо площини втрачено (трекінг зламався) – попап з'являється знову.
public class ScanPopup : MonoBehaviour
{
    [SerializeField] ARPlaneManager planeManager;
    [SerializeField] GameObject popup;
    [SerializeField] GameObject selectionScreen;

    public bool PlanesFound { get; private set; }

    void Update()
    {
        PlanesFound = HasTrackedPlane();
        popup.SetActive(!PlanesFound && !selectionScreen.activeSelf);
    }

    bool HasTrackedPlane()
    {
        foreach (var plane in planeManager.trackables)
            if (plane.trackingState == TrackingState.Tracking) return true;
        return false;
    }
}
