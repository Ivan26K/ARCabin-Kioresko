using UnityEngine;
using UnityEngine.UI;

/// Зберігає вибраний розміщений об'єкт. Жести діють тільки на нього; він підсвічений маркером.
public class SelectionManager : MonoBehaviour
{
    [SerializeField] Text selectedLabel;

    public PlacedObject Selected { get; private set; }

    public void Select(PlacedObject placedObject)
    {
        if (Selected) Selected.SetSelected(false);
        Selected = placedObject;
        if (Selected) Selected.SetSelected(true);
        selectedLabel.text = Selected ? "Виділено: " + Selected.DisplayName : "Тапни по об'єкту, щоб виділити";
    }
}
