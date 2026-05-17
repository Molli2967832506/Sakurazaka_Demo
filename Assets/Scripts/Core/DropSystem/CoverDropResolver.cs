using UnityEngine;

/// <summary>
/// CoverDropResolver
/// 
/// 用于检测拖拽卡牌落点是否在卡槽封面上，
/// 如果命中则将卡牌交给 Cover 处理器处理。
/// </summary>
public static class CoverDropResolver
{
    public static bool TryDropOnCover(DragObject dragged)
    {
        if (dragged == null)
            return false;

        BoxCollider2D dragCollider = dragged.GetComponent<BoxCollider2D>();
        if (dragCollider == null)
            return false;

        Bounds bounds = dragCollider.bounds;
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            bounds.center,
            bounds.size * 1.2f,
            0f
        );

        Cover bestCover = null;
        float bestScore = float.MaxValue;
        Vector2 draggedCenter = bounds.center;

        foreach (var hit in hits)
        {
            if (hit == null || hit.transform == dragged.transform)
                continue;

            Cover cover = hit.GetComponent<Cover>();
            if (cover == null)
                continue;

            float distance = Vector2.Distance(draggedCenter, hit.bounds.center);
            if (distance < bestScore)
            {
                bestScore = distance;
                bestCover = cover;
            }
        }

        if (bestCover == null)
            return false;

        if (bestCover.coreProcessor != null)
        {
            if (bestCover.coreProcessor.TryAcceptCardIntoSlot(dragged.gameObject))
                return true;

            // 落在封面上但未满足配方时，直接弹回卡牌，不再继续其他吸附逻辑
            bestCover.coreProcessor.RejectCard(dragged);
            return true;
        }

        return false;
    }
}
