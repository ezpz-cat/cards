using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Outline))]
public class EnemyTarget : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    private Outline outline;

    private void Awake()
    {
        outline = GetComponent<Outline>();
        outline.enabled = false;
    }

    public void OnDrop(PointerEventData eventData)
    {
        var card = eventData.pointerDrag?.GetComponent<CardDraggable>();

        if (card != null)
        {
            Debug.Log("Card dropped on enemy: " + name);
            outline.enabled = false;

            EnemyUI enemy = GetComponent<EnemyUI>();
            if (enemy != null)
            {
                enemy.TakeDamage(card.cardData.damage); // Apply real damage from card data
            }

            Destroy(card.gameObject);
            FindObjectOfType<CardManager>().DrawReplacementCard();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        var card = eventData.pointerDrag?.GetComponent<CardDraggable>();
        if (card != null)
        {
            outline.enabled = true;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        var card = eventData.pointerDrag?.GetComponent<CardDraggable>();
        if (card != null)
        {
            outline.enabled = false;
        }
    }
}
