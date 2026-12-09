using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// Індикатор розміщення: щокадровий raycast з центру екрана на площини.
/// Індикатор видно тільки тоді, коли камера дивиться на площину.
public class PlacementIndicator : MonoBehaviour
{
    [SerializeField] ARRaycastManager raycastManager;
    [SerializeField] Camera arCamera;
    [SerializeField] Transform indicatorVisual;

    static readonly List<ARRaycastHit> hits = new();

    public bool IsValid { get; private set; }
    public Pose CurrentPose { get; private set; }

    void Update()
    {
        var screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        IsValid = TryRaycastPlane(screenCenter, out var pose);
        if (IsValid)
        {
            // індикатор (і майбутній об'єкт) повернутий «обличчям» до користувача
            var forward = arCamera.transform.forward;
            forward.y = 0;
            if (forward.sqrMagnitude > 0.001f) pose.rotation = Quaternion.LookRotation(-forward.normalized);
            CurrentPose = pose;
            indicatorVisual.SetPositionAndRotation(pose.position, pose.rotation);
        }
        indicatorVisual.gameObject.SetActive(IsValid);
    }

    public bool TryRaycastPlane(Vector2 screenPosition, out Pose pose)
    {
        // спершу точні межі площини, потім оцінені/нескінченні площини, потім feature points –
        // так розміщення працює і на слабших камерах, де площина ще не «добудована»
        if (raycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon) ||
            raycastManager.Raycast(screenPosition, hits, TrackableType.PlaneEstimated | TrackableType.PlaneWithinInfinity) ||
            raycastManager.Raycast(screenPosition, hits, TrackableType.FeaturePoint))
        {
            pose = hits[0].pose;
            return true;
        }
        pose = default;
        return false;
    }
}
