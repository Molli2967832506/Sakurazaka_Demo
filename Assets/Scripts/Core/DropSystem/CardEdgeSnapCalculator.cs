using UnityEngine;

/// <summary>
/// CardEdgeSnapCalculator
/// 用于计算卡牌之间的边缘吸附位置
/// 当拖拽卡牌与目标卡牌没有发生覆盖，但距离较近时，
/// 会将拖拽卡牌吸附到目标卡牌的最近边缘。
/// </summary>
public static class CardEdgeSnapCalculator
{
    /// <summary>
    /// 计算拖拽卡牌吸附到目标卡牌边缘的位置
    /// </summary>
    /// <param name="dragged">当前拖拽的卡牌</param>
    /// <param name="target">目标卡牌</param>
    /// <returns>计算后的吸附位置</returns>
    public static Vector3 CalculateEdgeSnap(
        DragObject dragged,
        DragObject target)
    {
        // 获取两张卡牌的碰撞盒
        BoxCollider2D draggedCollider =
            dragged.GetComponent<BoxCollider2D>();

        BoxCollider2D targetCollider =
            target.GetComponent<BoxCollider2D>();

        // 获取碰撞盒边界信息
        Bounds aBounds = draggedCollider.bounds;
        Bounds bBounds = targetCollider.bounds;

        // 当前拖拽卡牌的位置
        Vector3 snapPosition = dragged.transform.position;

        // 计算拖拽卡牌四个方向与目标卡牌边缘的距离
        float leftDistance =
            Mathf.Abs(aBounds.max.x - bBounds.min.x);

        float rightDistance =
            Mathf.Abs(aBounds.min.x - bBounds.max.x);

        float topDistance =
            Mathf.Abs(aBounds.min.y - bBounds.max.y);

        float bottomDistance =
            Mathf.Abs(aBounds.max.y - bBounds.min.y);

        // 找到距离最小的方向
        float minDistance =
            Mathf.Min(leftDistance, rightDistance,
                      topDistance, bottomDistance);

        // 根据最小距离确定吸附方向
        if (minDistance == leftDistance)
        {
            // 吸附到目标卡牌左侧，并垂直居中对齐
            snapPosition.x = bBounds.min.x - aBounds.extents.x;
            snapPosition.y = bBounds.center.y;
        }
        else if (minDistance == rightDistance)
        {
            // 吸附到目标卡牌右侧，并垂直居中对齐
            snapPosition.x = bBounds.max.x + aBounds.extents.x;
            snapPosition.y = bBounds.center.y;
        }
        else if (minDistance == topDistance)
        {
            // 吸附到目标卡牌上方，并水平居中对齐
            snapPosition.y = bBounds.max.y + aBounds.extents.y;
            snapPosition.x = bBounds.center.x;
        }
        else
        {
            // 吸附到目标卡牌下方，并水平居中对齐
            snapPosition.y = bBounds.min.y - aBounds.extents.y;
            snapPosition.x = bBounds.center.x;
        }

        // 返回最终计算好的吸附位置
        return snapPosition;
    }
}