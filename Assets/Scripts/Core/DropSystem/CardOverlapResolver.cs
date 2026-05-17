using UnityEngine;

/// <summary>
/// CardOverlapResolver
/// 
/// 处理“半覆盖吸附”逻辑。
/// 
/// 触发条件：
/// 覆盖率 > 0 且 < 50%
/// 
/// 或者：
/// 对于不同类型的卡牌，覆盖率 > 50% 时，吸附到半覆盖位置。
/// 
/// 这种情况通常表示：
/// 玩家想把卡牌放在另一张卡牌附近，或试图堆叠但不允许完全重合。
/// 
/// 处理方式：
/// 调用 CardEdgeSnapCalculator 计算一个
/// 合适的吸附位置。
/// </summary>
public static class CardOverlapResolver
{
    /// <summary>
    /// 尝试进行半覆盖吸附
    /// </summary>
    public static bool TryOverlapSnap(DragObject dragged)
    {
        BoxCollider2D dragCol = dragged.GetComponent<BoxCollider2D>();

        Collider2D[] hits = Physics2D.OverlapBoxAll(
            dragCol.bounds.center,
            dragCol.bounds.size * 1.2f,
            0f
        );

        DragObject bestTarget = null;
        float bestDistance = float.MaxValue;

        foreach (var hit in hits)
        {
            DragObject card = hit.GetComponent<DragObject>();

            if (card == null)
                continue;

            if (card == dragged)
                continue;

            float overlap =
                CardOverlapCalculator.CalculateOverlapRatio(
                    dragged,
                    card);

            // 检查是否是不同类型且试图完全重合
            if (overlap > 0.5f && dragged.cardType != card.cardType)
            {
                // 计算半覆盖位置
                Vector3 halfSnapPos = CalculateHalfOverlapPosition(dragged, card);
                dragged.transform.position = halfSnapPos;
                return true;
            }

            // 只处理 0~50% 覆盖
            if (overlap <= 0f || overlap >= 0.5f)
                continue;

            // 计算距离，选择距离最近的卡
            float distance = Vector3.Distance(dragged.transform.position, card.transform.position);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                bestTarget = card;
            }
        }

        if (bestTarget == null)
            return false;

        // 计算半覆盖位置（重叠一半），而不是再次使用边缘吸附
        Vector3 snapPos = CalculateHalfOverlapPosition(dragged, bestTarget);

        dragged.transform.position = snapPos;

        return true;
    }

    /// <summary>
    /// 计算半覆盖位置（重叠一半）
    /// </summary>
    private static Vector3 CalculateHalfOverlapPosition(DragObject dragged, DragObject target)
    {
        BoxCollider2D dragCol = dragged.GetComponent<BoxCollider2D>();
        BoxCollider2D targetCol = target.GetComponent<BoxCollider2D>();

        Bounds dragBounds = dragCol.bounds;
        Bounds targetBounds = targetCol.bounds;

        Vector3 snapPos = dragged.transform.position;

        // 计算中心距离
        Vector3 offset = dragged.transform.position - target.transform.position;

        // 假设主要方向是水平或垂直
        if (Mathf.Abs(offset.x) > Mathf.Abs(offset.y))
        {
            // 水平半覆盖
            float halfWidth = (dragBounds.extents.x + targetBounds.extents.x) / 2;
            float sign = Mathf.Sign(offset.x);
            snapPos.x = targetBounds.center.x + sign * halfWidth;
            snapPos.y = targetBounds.center.y;
        }
        else
        {
            // 垂直半覆盖
            float halfHeight = (dragBounds.extents.y + targetBounds.extents.y) / 2;
            float sign = Mathf.Sign(offset.y);
            snapPos.y = targetBounds.center.y + sign * halfHeight;
            snapPos.x = targetBounds.center.x;
        }

        return snapPos;
    }
}