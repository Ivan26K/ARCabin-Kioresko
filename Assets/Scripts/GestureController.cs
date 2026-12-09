using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

/// Жести для вибраного об'єкта:
/// тап – вибір, подвійний тап – матеріал, потрійний тап – анімація,
/// один палець – перетягування по площині, pinch – масштаб (0.2×–3×), два пальці по колу – обертання навколо Y.
public class GestureController : MonoBehaviour
{
    enum TwoFingerMode { Undecided, Pinch, Rotate }

    [SerializeField] Camera arCamera;
    [SerializeField] PlacementIndicator planeRaycaster;
    [SerializeField] SelectionManager selection;
    [SerializeField] PlacementController placement;
    [SerializeField] float minScale = 0.2f;
    [SerializeField] float maxScale = 3f;
    [SerializeField] float multiTapDelay = 0.3f;
    [SerializeField] float tapMaxMovePixels = 25f;
    [SerializeField] float gestureStartPixels = 6f;

    readonly List<RaycastResult> uiHits = new();
    bool touchStartedOverUI;
    bool isDragging;
    Vector2 touchStartPosition;
    int pendingTaps;
    float lastTapTime;
    PlacedObject tapTarget;
    TwoFingerMode twoFingerMode;

    void OnEnable() => EnhancedTouchSupport.Enable();
    void OnDisable() => EnhancedTouchSupport.Disable();

    void Update()
    {
        // чекаємо, чи не буде наступного тапу: так потрійний тап не спрацьовує як подвійний
        if (pendingTaps > 0 && Time.time - lastTapTime > multiTapDelay) ResolveTaps();

        var touches = Touch.activeTouches;
        if (touches.Count == 1) HandleOneFinger(touches[0]);
        else if (touches.Count == 2) HandleTwoFingers(touches[0], touches[1]);
        if (touches.Count < 2) twoFingerMode = TwoFingerMode.Undecided;
    }

    // ---------- один палець: тапи і перетягування
    void HandleOneFinger(Touch touch)
    {
        if (touch.phase == TouchPhase.Began)
        {
            touchStartedOverUI = IsOverUI(touch.screenPosition);
            touchStartPosition = touch.screenPosition;
            var selected = selection.Selected;
            isDragging = !touchStartedOverUI && selected && !selected.IsFollowingCamera && ObjectAt(touch.screenPosition) == selected;
        }
        if (touchStartedOverUI) return;

        bool movedFar = (touch.screenPosition - touchStartPosition).magnitude > tapMaxMovePixels;
        if (touch.phase == TouchPhase.Moved && isDragging && movedFar &&
            planeRaycaster.TryRaycastPlane(touch.screenPosition, out var pose))
        {
            selection.Selected.transform.position = pose.position;
        }
        if (touch.phase == TouchPhase.Ended && !movedFar) RegisterTap(touch.screenPosition);
    }

    void RegisterTap(Vector2 screenPosition)
    {
        var target = ObjectAt(screenPosition);
        if (!target)
        {
            pendingTaps = 0;
            // тап по порожньому місцю – розмістити вибраний об'єкт
            if (!placement) placement = FindAnyObjectByType<PlacementController>();
            if (placement) placement.PlaceAtScreen(screenPosition);
            return;
        }
        if (target != tapTarget) pendingTaps = 0;
        tapTarget = target;
        pendingTaps++;
        lastTapTime = Time.time;
        if (pendingTaps >= 3) ResolveTaps();
    }

    void ResolveTaps()
    {
        bool alreadySelected = tapTarget == selection.Selected;
        if (pendingTaps == 1 || !alreadySelected) selection.Select(tapTarget);
        else if (pendingTaps == 2) tapTarget.NextMaterial();
        else tapTarget.ToggleAnimation();
        pendingTaps = 0;
    }

    // ---------- два пальці: pinch або обертання (не одночасно)
    void HandleTwoFingers(Touch a, Touch b)
    {
        var selected = selection.Selected;
        if (!selected) return;
        if (a.phase == TouchPhase.Began || b.phase == TouchPhase.Began)
        {
            touchStartedOverUI = IsOverUI(a.screenPosition) || IsOverUI(b.screenPosition);
            twoFingerMode = TwoFingerMode.Undecided;
            pendingTaps = 0;
            return;
        }
        if (touchStartedOverUI) return;

        Vector2 previousA = a.screenPosition - a.delta, previousB = b.screenPosition - b.delta;
        Vector2 previousSpan = previousB - previousA, currentSpan = b.screenPosition - a.screenPosition;

        if (twoFingerMode == TwoFingerMode.Undecided)
        {
            Vector2 relativeMove = b.delta - a.delta;
            if (relativeMove.magnitude < gestureStartPixels) return;
            Vector2 along = previousSpan.normalized;
            Vector2 across = new Vector2(-along.y, along.x);
            // рух уздовж лінії між пальцями = pinch, поперек неї = обертання
            float radial = Mathf.Abs(Vector2.Dot(relativeMove, along));
            float tangential = Mathf.Abs(Vector2.Dot(relativeMove, across));
            twoFingerMode = radial >= tangential ? TwoFingerMode.Pinch : TwoFingerMode.Rotate;
        }

        if (twoFingerMode == TwoFingerMode.Pinch && previousSpan.magnitude > 1f)
        {
            float factor = currentSpan.magnitude / previousSpan.magnitude;
            float current = selected.transform.localScale.x / selected.BaseScale.x;
            float clamped = Mathf.Clamp(current * factor, minScale, maxScale);
            selected.transform.localScale = selected.BaseScale * clamped;
        }
        else if (twoFingerMode == TwoFingerMode.Rotate)
        {
            float angle = Vector2.SignedAngle(previousSpan, currentSpan);
            selected.transform.Rotate(0f, -angle, 0f, Space.World);
        }
    }

    // ---------- допоміжне
    PlacedObject ObjectAt(Vector2 screenPosition)
    {
        var ray = arCamera.ScreenPointToRay(screenPosition);
        return Physics.Raycast(ray, out var hit, 30f) ? hit.collider.GetComponentInParent<PlacedObject>() : null;
    }

    bool IsOverUI(Vector2 screenPosition)
    {
        if (!EventSystem.current) return false;
        var data = new PointerEventData(EventSystem.current) { position = screenPosition };
        uiHits.Clear();
        EventSystem.current.RaycastAll(data, uiHits);
        return uiHits.Count > 0;
    }
}
