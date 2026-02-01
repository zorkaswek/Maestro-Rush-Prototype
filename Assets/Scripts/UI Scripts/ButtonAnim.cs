using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
/// <summary>
/// Hover and press animations for the buttons
/// </summary>
public class ButtonAnim : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private TMP_Text buttonText;
    [SerializeField] private RectTransform buttonTransform; // The object we scale

    [Header("Animation Settings")]
    [SerializeField] private float pressScale = 0.9f;
    [SerializeField] private float hoverScale = 1.05f;
    [SerializeField] private float animationSpeed = 10f;

    [Header("Color Settings")]
    [SerializeField] private bool colorStaysToggled;
    [SerializeField] private Color OnColor = new Color(1f, 1f, 0.9f);
    [SerializeField] private Color OffColor = Color.white;
    [SerializeField] private Color hoverTintColor = new Color(1f, 1f, 0.8f);
    
    private Vector3 targetScale = Vector3.one; // The size we want to reach
    private Vector3 normalScale = Vector3.one; // Base size
    private bool isHovering;
    private bool isPressed;
    private bool isToggledOn;

    private void Awake()
    {
        if (buttonTransform == null)
            buttonTransform = GetComponent<RectTransform>();
        
        if (buttonTransform != null)
            normalScale = buttonTransform.localScale;
        
        UpdateAppearance();
    }

    private void Update() // Lerp between the current size and the target size
    {
        if (buttonTransform != null)
        {
            buttonTransform.localScale = Vector3.Lerp(
                buttonTransform.localScale,
                targetScale,
                Time.unscaledDeltaTime * animationSpeed // Use unscaled time so that animations can run in settings menu
            );
        }
    }

    public void OnButtonPress()
    {
        isToggledOn = !isToggledOn;
        UpdateAppearance();
    }

    private void UpdateAppearance() // Change the color based on if we are toggled on or hovering above
    {
        if (buttonText != null)
        {
            Color baseColor = (isToggledOn && colorStaysToggled) ? OnColor : OffColor;
            buttonText.color = isHovering ? baseColor * hoverTintColor : baseColor;
        }
    }

    public void OnPointerEnter(PointerEventData eventData) // Hover
    {
        isHovering = true;
        if (!isPressed)
            targetScale = normalScale * hoverScale;
        UpdateAppearance();
    }

    public void OnPointerExit(PointerEventData eventData) // Exit hover
    {
        isHovering = false;
        if (!isPressed)
            targetScale = normalScale;
        UpdateAppearance();
    }

    public void OnPointerDown(PointerEventData eventData) // Press to toggle on
    {
        isPressed = true;
        targetScale = normalScale * pressScale;
    }

    public void OnPointerUp(PointerEventData eventData) // Press to toggle off
    {
        isPressed = false;
        targetScale = isHovering ? normalScale * hoverScale : normalScale;
    }
}
