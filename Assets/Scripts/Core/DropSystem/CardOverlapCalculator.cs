using UnityEngine;

/// <summary>
/// 计算两张卡牌的覆盖比例
/// </summary>
public static class CardOverlapCalculator
{
    public static float CalculateOverlapRatio(DragObject a, DragObject b)
    {
        BoxCollider2D colA = a.GetComponent<BoxCollider2D>();
        BoxCollider2D colB = b.GetComponent<BoxCollider2D>();

        Bounds boundA = colA.bounds;
        Bounds boundB = colB.bounds;

        // 计算重叠宽度
        float overlapX = Mathf.Min(boundA.max.x, boundB.max.x) - Mathf.Max(boundA.min.x, boundB.min.x);

        // 计算重叠高度
        float overlapY = Mathf.Min(boundA.max.y, boundB.max.y) - Mathf.Max(boundA.min.y, boundB.min.y);

        if (overlapX <= 0 || overlapY <= 0)
            return 0f;

        float overlapArea = overlapX * overlapY;
        float cardArea = boundA.size.x * boundA.size.y;

        return overlapArea / cardArea;
    }
}