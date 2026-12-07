using UnityEngine;
using UnityEngine.UI;

/// Розміщення через індикатор і кнопку «Розмістити».
/// Кнопка неактивна, поки не знайдено площину (індикатор невалідний) або не вибрано об'єкт.
public class PlacementController : MonoBehaviour
{
    [SerializeField] PlacedObject[] catalog;
    [SerializeField] PlacementIndicator indicator;
    [SerializeField] SelectionManager selection;
    [SerializeField] Button placeButton;
    [SerializeField] Text chosenLabel;

    int chosenIndex = -1;

    public void Choose(int index)
    {
        chosenIndex = index;
        chosenLabel.text = "Обрано: " + catalog[index].DisplayName;
    }

    void Update() => placeButton.interactable = chosenIndex >= 0 && indicator.IsValid;

    public void Place()
    {
        if (chosenIndex < 0 || !indicator.IsValid) return;
        var pose = indicator.CurrentPose;
        var placed = Instantiate(catalog[chosenIndex], pose.position, pose.rotation);
        selection.Select(placed);
    }
}
