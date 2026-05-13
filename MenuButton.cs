using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class MenuButton : MonoBehaviour,
IPointerEnterHandler,
IPointerExitHandler
{
    public TextMeshProUGUI buttonText;

    Vector3 originalScale;

    Color normalColor =
        new Color(0.8f, 0.8f, 0.7f);

    Color hoverColor =
        Color.white;

    void Start()
    {
        originalScale = transform.localScale;
    }

    public void OnPointerEnter(
        PointerEventData eventData)
    {
        buttonText.color = hoverColor;

        transform.localScale =
            originalScale * 1.05f;
    }

    public void OnPointerExit(
        PointerEventData eventData)
    {
        buttonText.color = normalColor;

        transform.localScale =
            originalScale;
    }
}