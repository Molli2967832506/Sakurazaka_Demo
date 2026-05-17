using UnityEngine;

/// <summary>
/// CardStackResolver
/// 
/// 负责处理“卡牌堆叠”逻辑。
/// 
/// 堆叠触发条件：
/// 1. 两张卡牌的覆盖率 ≥ 50%
/// 2. 两张卡牌的Card组件判断可以堆叠（通常是相同cardID）
/// 
/// 覆盖率计算由 CardOverlapCalculator 完成。
/// 堆叠规则判断由 Card.CanStackWith() 方法完成。
/// 
/// 如果找到多个候选卡牌：
/// 选择覆盖率最大的那一张。
/// </summary>
public static class CardStackResolver
{
    /// <summary>
    /// 尝试进行卡牌堆叠
    /// </summary>
    /// <param name="dragged">被拖动的卡牌</param>
    /// <returns>
    /// true = 成功堆叠  
    /// false = 没有发生堆叠
    /// </returns>
    public static bool TryStack(DragObject dragged)
    {
        // 获取拖拽卡牌的碰撞盒
        BoxCollider2D dragCol = dragged.GetComponent<BoxCollider2D>();

        // 在拖拽卡牌附近搜索可能的目标卡牌
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            dragCol.bounds.center,
            dragCol.bounds.size * 1.2f,
            0f
        );

        DragObject bestTarget = null;
        float bestOverlap = 0f;

        foreach (var hit in hits)
        {
            DragObject card = hit.GetComponent<DragObject>();

            // 不是卡牌
            if (card == null)
                continue;

            // 排除自己
            if (card == dragged)
                continue;

            // 计算覆盖率
            float overlap =
                CardOverlapCalculator.CalculateOverlapRatio(
                    dragged,
                    card);

            // 覆盖率不足 50%
            if (overlap < 0.5f)
                continue;

            // 检查是否允许堆叠
            if (!CardStackSystem.CanStack(dragged, card))
                continue;

            // 选择覆盖率最高的目标
            if (overlap > bestOverlap)
            {
                bestOverlap = overlap;
                bestTarget = card;
            }
        }

        // 没有找到可堆叠对象
        if (bestTarget == null)
            return false;

        // 执行堆叠
        CardStackSystem.Stack(dragged, bestTarget);

        return true;
    }
}