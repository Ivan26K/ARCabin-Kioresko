using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

/// Виводить поточний стан AR-сесії (ARSession.state) у текстове поле.
public class ARSessionStatus : MonoBehaviour
{
    [SerializeField] Text statusText;

    void OnEnable()
    {
        ARSession.stateChanged += OnStateChanged;
        Show(ARSession.state);
    }

    void OnDisable() => ARSession.stateChanged -= OnStateChanged;

    void OnStateChanged(ARSessionStateChangedEventArgs args) => Show(args.state);

    void Show(ARSessionState state) => statusText.text = "Сесія: " + state;
}
