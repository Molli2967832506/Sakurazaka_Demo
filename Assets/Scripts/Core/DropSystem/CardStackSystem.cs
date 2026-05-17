using UnityEngine;

/// <summary>
/// Card stack rules and data merge.
/// </summary>
public static class CardStackSystem
{
    /// <summary>
    /// Current rule: cards can stack if their Card components allow it.
    /// The actual stacking logic is implemented in the Card class.
    /// </summary>
    public static bool CanStack(DragObject a, DragObject b)
    {
        if (a == null || b == null)
            return false;

        // 获取两张卡牌的Card组件
        Card cardA = a.GetComponent<Card>();
        Card cardB = b.GetComponent<Card>();

        // 如果任一卡牌没有Card组件，则不能堆叠
        if (cardA == null || cardB == null)
            return false;

        // 让Card组件自己判断是否可以堆叠
        return cardA.CanStackWith(cardB);
    }

    /// <summary>
    /// Stack the dragged card onto the target card.
    /// </summary>
    public static void Stack(DragObject dragged, DragObject target)
    {
        if (dragged == null || target == null)
            return;

        dragged.transform.position = target.transform.position;

        SpriteRenderer draggedRenderer = dragged.GetComponentInChildren<SpriteRenderer>();
        SpriteRenderer targetRenderer = target.GetComponentInChildren<SpriteRenderer>();

        if (draggedRenderer != null && targetRenderer != null)
        {
            draggedRenderer.sortingOrder = DragLayerController.GetNextOrder();
        }

        int combinedCount = dragged.stackCount + target.stackCount;
        target.stackCount = 1;
        dragged.stackCount = combinedCount;

        // 【关键一步】堆叠后，通知显示脚本刷新 UI
        CardStackDisplay draggedDisplay = dragged.GetComponent<CardStackDisplay>();
        if (draggedDisplay != null)
        {
            draggedDisplay.Refresh(dragged.stackCount);
        }

        CardStackDisplay targetDisplay = target.GetComponent<CardStackDisplay>();
        if (targetDisplay != null)
        {
            targetDisplay.Refresh(target.stackCount);
        }
    }
}
