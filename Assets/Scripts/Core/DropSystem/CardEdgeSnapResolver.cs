using UnityEngine;

/// <summary>
/// CardEdgeSnapResolver
/// 
/// 处理“边缘吸附”逻辑。
/// 
/// 当卡牌既没有堆叠，也没有覆盖时，
/// 会检测附近卡牌并进行边缘对齐。
/// 
/// 作用：
/// 让卡牌排列更整齐。
/// 
/// 吸附规则：
/// - 在一定范围内搜索卡牌
/// - 计算拖拽卡牌与目标卡牌的边缘距离
/// - 选择最近的吸附点进行对齐
/// - 支持水平和垂直方向的对齐
/// </summary>
public static class CardEdgeSnapResolver
{
    /// <summary>
    /// 尝试进行边缘吸附
    /// </summary>
    public static bool TryEdgeSnap(DragObject dragged)
    {
        BoxCollider2D dragCol = dragged.GetComponent<BoxCollider2D>();

        // 吸附检测范围
        float snapRange = 1.5f;

        // 吸附阈值，只有距离小于此值才吸附
        float snapThreshold = 0.5f;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            dragCol.bounds.center,
            snapRange
        );

        Vector3 bestSnapPosition = dragged.transform.position;
        float minDistance = float.MaxValue;
        bool foundSnap = false;

        foreach (var hit in hits)
        {
            DragObject card = hit.GetComponent<DragObject>();

            if (card == null || card == dragged)
                continue;

            // 使用CardEdgeSnapCalculator计算吸附位置
            Vector3 potentialSnapPosition = CardEdgeSnapCalculator.CalculateEdgeSnap(dragged, card);

            // 计算当前位置到计算吸附位置的距离
            float distance = Vector3.Distance(dragged.transform.position, potentialSnapPosition);

            if (distance < minDistance && distance < snapThreshold)
            {
                bestSnapPosition = potentialSnapPosition;
                minDistance = distance;
                foundSnap = true;
            }
        }

        if (foundSnap)
        {
            dragged.transform.position = bestSnapPosition;
            return true;
        }

        return false;
    }
}