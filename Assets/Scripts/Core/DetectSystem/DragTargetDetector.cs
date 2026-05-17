using UnityEngine;

/// <summary>
/// DragTargetDetector
/// 用于在拖拽过程中检测当前卡牌与其他卡牌是否发生覆盖
/// 该类只负责检测目标卡牌，不处理堆叠或吸附逻辑
/// </summary>
public class DragTargetDetector : MonoBehaviour
{
    // 当前正在被拖拽的卡牌
    private Transform dragTarget;

    // 当前检测到的目标卡牌
    private Transform currentSlot;

    // 当前拖拽卡牌的碰撞盒，用于计算覆盖区域
    private BoxCollider2D dragCollider;

    // 当前检测到的封面对象
    private Cover currentCover;

    /// <summary>
    /// 设置当前拖拽对象
    /// 在拖拽开始时由 DragInputController 调用
    /// </summary>
    public void SetDragTarget(Transform target)
    {
        dragTarget = target;

        // 获取拖拽卡牌的 BoxCollider
        if (dragTarget != null)
        {
            dragCollider = dragTarget.GetComponent<BoxCollider2D>();
        }
    }

    /// <summary>
    /// 拖拽过程中实时检测卡牌覆盖
    /// 每一帧由 DragInputController.Update() 调用
    /// </summary>
    public void Detect()
    {
        // 如果没有拖拽对象或碰撞盒则不检测
        if (dragTarget == null || dragCollider == null)
            return;

        // 每帧先清空检测结果
        currentSlot = null;

        // 获取拖拽卡牌碰撞盒范围
        Bounds bounds = dragCollider.bounds;

        // 在该区域检测所有碰撞体
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            bounds.center,
            bounds.size * 1.4f,
            0f
        );

        // 记录最高层级
        int highestOrder = int.MinValue;
        Vector2 dragCenter = bounds.center;
        Cover nearestCover = null;
        float nearestCoverDistance = float.MaxValue;

        // 遍历所有检测到的对象
        foreach (var hit in hits)
        {
            // 找到最近的封面用于提前打开内页
            if (hit.transform != dragTarget)
            {
                Cover cover = hit.GetComponent<Cover>();
                if (cover != null)
                {
                    float coverDistance = Vector2.Distance(dragCenter, hit.bounds.center);
                    if (coverDistance < nearestCoverDistance)
                    {
                        nearestCoverDistance = coverDistance;
                        nearestCover = cover;
                    }
                }
            }

            // 只处理卡牌覆盖
            if (!hit.CompareTag("Card"))
                continue;

            // 排除自己
            if (hit.transform == dragTarget)
                continue;

            SpriteRenderer sr = hit.GetComponentInChildren<SpriteRenderer>();

            if (sr == null)
                continue;

            // 选择 sortingOrder 最大的卡牌
            if (sr.sortingOrder > highestOrder)
            {
                highestOrder = sr.sortingOrder;
                currentSlot = hit.transform;
            }
        }

        if (nearestCover != null && nearestCover != currentCover)
        {
            currentCover = nearestCover;
            currentCover.OnCardDraggedOver(dragTarget.GetComponent<DragObject>());
        }
        else if (nearestCover == null)
        {
            currentCover = null;
        }
    }

    /// <summary>
    /// 获取当前检测到的目标卡牌
    /// 供 DropResolver 在拖拽结束时使用
    /// </summary>
    public Transform GetCurrentSlot()
    {
        return currentSlot;
    }
}