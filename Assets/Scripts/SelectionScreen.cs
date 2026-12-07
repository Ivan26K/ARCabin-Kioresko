using UnityEngine;

/// Екран вибору об'єкта: картки з превʼю. Після вибору повертає на екран камери.
public class SelectionScreen : MonoBehaviour
{
    [SerializeField] GameObject screen;
    [SerializeField] GameObject cameraScreenUI;
    [SerializeField] PlacementController placement;

    public void Open() => SetOpen(true);
    public void Close() => SetOpen(false);

    public void ChooseAndClose(int index)
    {
        placement.Choose(index);
        Close();
    }

    void SetOpen(bool open)
    {
        screen.SetActive(open);
        cameraScreenUI.SetActive(!open);
    }
}
