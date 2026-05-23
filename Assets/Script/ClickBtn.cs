using UnityEngine;
using UnityEngine.EventSystems;

public class UIHoverClick : MonoBehaviour,
    IPointerClickHandler,
    IPointerEnterHandler
{
    [Header("UI Effects")]
    public GameObject hoverEffect;
    public GameObject clickEffect;

    // ======================================
    // CLICK
    // ======================================
    public void OnPointerClick(PointerEventData eventData)
    {
        if (clickEffect != null)
        {
            clickEffect.SetActive(true);

            Debug.Log("Button Clicked");
        }
    }

    // ======================================
    // HOVER
    // ======================================
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hoverEffect != null)
        {
            hoverEffect.SetActive(true);

            Debug.Log("Hover Enter");
        }
    }
}