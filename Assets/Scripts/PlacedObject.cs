using UnityEngine;

/// Розміщений AR-об'єкт: виділення, зміна матеріалу (по колу), запуск/зупинка анімації.
public class PlacedObject : MonoBehaviour
{
    public enum AnimationType { Rock, Swing, Spin }

    [SerializeField] string displayName;
    [SerializeField] Renderer[] texturedRenderers;
    [SerializeField] Material[] materialVariants;
    [SerializeField] GameObject selectionMarker;
    [SerializeField] Transform animatedPart;
    [SerializeField] AnimationType animationType;
    [SerializeField] float animationSpeed = 2f;
    [SerializeField] float animationAngle = 12f;

    int materialIndex;
    bool isAnimating;
    float animationTime;
    Quaternion restRotation;

    public string DisplayName => displayName;
    public Vector3 BaseScale { get; private set; }
    public bool IsFollowingCamera { get; set; }

    void Awake()
    {
        BaseScale = transform.localScale;
        restRotation = animatedPart.localRotation;
        SetSelected(false);
    }

    public void SetSelected(bool selected) => selectionMarker.SetActive(selected);

    public void NextMaterial()
    {
        materialIndex = (materialIndex + 1) % materialVariants.Length;
        foreach (var r in texturedRenderers) r.sharedMaterial = materialVariants[materialIndex];
    }

    public void ToggleAnimation()
    {
        isAnimating = !isAnimating;
        if (!isAnimating) animatedPart.localRotation = restRotation;
    }

    void Update()
    {
        if (!isAnimating) return;
        animationTime += Time.deltaTime * animationSpeed;
        float wave = Mathf.Sin(animationTime) * animationAngle;
        animatedPart.localRotation = restRotation * animationType switch
        {
            AnimationType.Rock => Quaternion.Euler(wave, 0, 0),
            AnimationType.Swing => Quaternion.Euler(0, 0, wave),
            _ => Quaternion.Euler(0, animationTime * 45f, 0),
        };
    }
}
