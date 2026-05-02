using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class TMPUnderlineOnHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField] private TextMeshProUGUI targetText;

    private FontStyles originalStyle;

    private void Awake()
    {
        if (targetText == null)
            targetText = GetComponentInChildren<TextMeshProUGUI>();

        if (targetText != null)
            originalStyle = targetText.fontStyle;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (targetText != null)
            targetText.fontStyle = originalStyle | FontStyles.Underline;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (targetText != null)
            targetText.fontStyle = originalStyle;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (targetText != null)
            targetText.fontStyle = originalStyle | FontStyles.Underline;
    }
}
