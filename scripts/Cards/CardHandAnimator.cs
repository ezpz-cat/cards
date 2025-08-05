using UnityEngine;
using UnityEngine.UI;

public class CardHandAnimator : MonoBehaviour
{
    public float animationSpeed = 8f;

    private HorizontalLayoutGroup layoutGroup;

    private void Awake()
    {
        layoutGroup = GetComponent<HorizontalLayoutGroup>();
        if (layoutGroup != null)
        {
            layoutGroup.enabled = false; // We'll position manually
        }
    }

    private void LateUpdate()
    {
        float spacing = 20f;
        float offset = 0f;

        for (int i = 0; i < transform.childCount; i++)
        {
            Transform card = transform.GetChild(i);
            CardDraggable draggable = card.GetComponent<CardDraggable>();

            if (draggable != null && draggable.IsDragging) continue;

            RectTransform rt = card.GetComponent<RectTransform>();
            LayoutElement layout = card.GetComponent<LayoutElement>();
            if (rt != null && layout != null)
            {
                Vector2 targetPos = new Vector2(offset, 0);
                rt.anchoredPosition = Vector2.Lerp(rt.anchoredPosition, targetPos, Time.deltaTime * animationSpeed);

                offset += layout.preferredWidth + spacing;
            }
        }
    }
}
