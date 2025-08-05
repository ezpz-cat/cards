// CardDraggable.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class CardDraggable : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;
    private Transform originalParent;
    private GameObject placeholder;
    private LayoutElement layoutElement;
    private Vector3 originalScale;
    public CardData cardData;

    public bool IsDragging { get; private set; }
    public bool JustDropped { get; private set; }

    IEnumerator ResetJustDropped()
    {
        yield return null; // wait one frame
        JustDropped = false;
    }

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        rectTransform = GetComponent<RectTransform>();
        layoutElement = GetComponent<LayoutElement>();
        originalScale = transform.localScale;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        IsDragging = true;
        transform.localScale = originalScale * 1.1f;

        originalParent = transform.parent;

        // Create placeholder object to keep spacing
        placeholder = new GameObject("Placeholder");
        placeholder.transform.SetParent(originalParent);

        var le = placeholder.AddComponent<LayoutElement>();
        LayoutElement originalLE = GetComponent<LayoutElement>();
        le.preferredWidth = originalLE.preferredWidth;
        le.preferredHeight = originalLE.preferredHeight;
        le.flexibleWidth = 0;
        le.flexibleHeight = 0;

        placeholder.transform.SetSiblingIndex(transform.GetSiblingIndex());

        layoutElement.ignoreLayout = true;

        // Move card out of layout group so it can be dragged freely
        transform.SetParent(originalParent.parent);
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / GetCanvasScaleFactor();

        if (originalParent == null || placeholder == null) return;

        // ⛔ Stop rearranging if dragged too far from hand
        float maxVerticalDistance = 50f; // You can tweak this value
        float verticalDistance = Mathf.Abs(transform.position.y - originalParent.position.y);

        if (verticalDistance > maxVerticalDistance) return;

        // ✅ Rearranging logic (only if close enough to hand)
        int newIndex = originalParent.childCount;
        for (int i = 0; i < originalParent.childCount; i++)
        {
            if (originalParent.GetChild(i) == placeholder) continue;

            if (transform.position.x < originalParent.GetChild(i).position.x)
            {
                newIndex = i;
                break;
            }
        }

        placeholder.transform.SetSiblingIndex(newIndex);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        IsDragging = false;
        transform.localScale = originalScale;

        layoutElement.ignoreLayout = false;
        canvasGroup.blocksRaycasts = true;

        // Reparent to layout and restore order
        transform.SetParent(originalParent);
        if (placeholder != null)
        {
            transform.SetSiblingIndex(placeholder.transform.GetSiblingIndex());
            Destroy(placeholder);
        }

        JustDropped = true;
        StartCoroutine(ResetJustDropped());
    }

    private float GetCanvasScaleFactor()
    {
        return GetComponentInParent<Canvas>().scaleFactor;
    }

    void OnDestroy()
    {
        if (placeholder != null)
        {
            Destroy(placeholder);
        }
    }
}