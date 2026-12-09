using UnityEngine;
using UnityEngine.UI;

/// Розміщення через індикатор і кнопку «Розмістити».
/// Перший об'єкт каталогу вибрано одразу. Якщо площину ще не знайдено, об'єкт ставиться
/// на 1.2 м перед камерою на 0.6 м нижче неї, щоб розміщення працювало завжди.
public class PlacementController : MonoBehaviour
{
    [SerializeField] PlacedObject[] catalog;
    [SerializeField] PlacementIndicator indicator;
    [SerializeField] SelectionManager selection;
    [SerializeField] Button placeButton;
    [SerializeField] Text chosenLabel;

    int chosenIndex = -1;

    void Start()
    {
        if (catalog.Length > 0 && chosenIndex < 0) Choose(0);
    }

    public void Choose(int index)
    {
        chosenIndex = index;
        chosenLabel.text = "Обрано: " + catalog[index].DisplayName;
    }

    void Update() => placeButton.interactable = chosenIndex >= 0;

    public void Place()
    {
        if (chosenIndex < 0) return;
        PlaceAt(indicator.IsValid ? indicator.CurrentPose : FallbackPose());
    }

    /// Тап по порожньому місцю екрана: ставимо в точку, куди тапнули.
    public void PlaceAtScreen(Vector2 screenPosition)
    {
        if (chosenIndex < 0) return;
        if (indicator.TryRaycastPlane(screenPosition, out var pose))
        {
            pose.rotation = indicator.IsValid ? indicator.CurrentPose.rotation : FallbackPose().rotation;
            PlaceAt(pose);
        }
        else PlaceAt(FallbackPose());
    }

    void PlaceAt(Pose pose)
    {
        var placed = Instantiate(catalog[chosenIndex], pose.position, pose.rotation);
        selection.Select(placed);
    }

    Pose FallbackPose()
    {
        var cam = Camera.main.transform;
        var forward = cam.forward; forward.y = 0;
        if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
        forward.Normalize();
        return new Pose(cam.position + forward * 1.2f + Vector3.down * 0.6f, Quaternion.LookRotation(-forward));
    }
}
