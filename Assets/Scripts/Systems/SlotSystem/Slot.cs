using UnityEngine;

/// <summary>
/// Slot system. Holds one card and snaps it to an anchor point.
/// </summary>
public class Slot : MonoBehaviour
{
    [Header("Snap Anchor")]
    [Tooltip("The world-space point where the accepted card should be placed.")]
    public Transform cardAnchor;

    [Header("State")]
    [Tooltip("The card currently stored in this slot.")]
    public GameObject currentCard;

    public bool IsEmpty()
    {
        return currentCard == null;
    }

    public void ReceiveCard(GameObject card)
    {
        if (card == null)
            return;

        Transform anchor = cardAnchor != null ? cardAnchor : transform;
        currentCard = card;

        var dragged = card.GetComponent<DragObject>();
        if (dragged != null)
        {
            if (dragged.currentSlot != null && dragged.currentSlot != this)
            {
                dragged.currentSlot.RemoveCard();
            }

            dragged.currentSlot = this;
        }

        Transform safeParent = dragged != null ? dragged.originalParent : null;
        card.transform.SetParent(safeParent, true);
        card.transform.position = anchor.position;
        card.transform.rotation = anchor.rotation;

        RaiseCardAboveSlot(card);

        Debug.Log("Slot: card received and snapped to anchor.");
    }

    public void RemoveCard()
    {
        if (currentCard != null)
        {
            DragObject dragged = currentCard.GetComponent<DragObject>();
            if (dragged != null && dragged.currentSlot == this)
            {
                dragged.currentSlot = null;
            }
        }

        currentCard = null;
        Debug.Log("Slot: card removed.");
    }

    private void RaiseCardAboveSlot(GameObject card)
    {
        // 获取所有的渲染器（包括背景和Icon）
        SpriteRenderer[] renderers = card.GetComponentsInChildren<SpriteRenderer>();
        
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null) return;

        foreach (var renderer in renderers)
        {
            renderer.sortingLayerID = canvas.sortingLayerID;
            
            // 如果是背景图，设为 UI 层级 + 1
            if (renderer.gameObject.name == "CardBackground")
            {
                renderer.sortingOrder = canvas.sortingOrder + 1;
            }
            // 如果是图片(Visual)，设为 UI 层级 + 2，确保盖在背景上
            else if (renderer.gameObject.name == "Visual")
            {
                renderer.sortingOrder = canvas.sortingOrder + 2;
            }
        }
    }
}
