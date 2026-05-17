using UnityEngine;

// DragVisualEffect
// 控制拖拽时的视觉效果
public class DragVisualEffect : MonoBehaviour
{
    private Transform dragTarget;

    // 原始缩放
    private Vector3 originalScale;

    // 缩放倍数
    public float scaleMultiplier = 1.1f;

    // =============================
    // 开始拖拽
    // =============================
    public void StartDrag(Transform target)
    {
        dragTarget = target;

        originalScale = target.localScale;

        // 放大卡牌
        target.localScale = originalScale * scaleMultiplier;

        // 注：层级管理由 DragLayerController 负责
        // 这里不使用 SetAsLastSibling() 以避免与 sortingOrder 冲突
    }

    // =============================
    // 结束拖拽
    // =============================
    public void EndDrag()
    {
        if (dragTarget == null)
            return;

        // 恢复缩放
        dragTarget.localScale = originalScale;

        dragTarget = null;
    }
}
