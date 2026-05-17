using UnityEngine;

/// <summary>
/// DropResolver
/// 
/// 拖拽结束时的“总控制器”。
/// 
/// 这个脚本的职责非常简单：
/// 只负责按照优先级调用不同的解析器（Resolver）。
/// 
/// 逻辑优先级：
/// 1. 堆叠检测（Stack）
/// 2. 半覆盖吸附（Overlap Snap）
/// 3. 边缘吸附（Edge Snap）
/// 
/// 该脚本不包含任何具体算法，
/// 所有逻辑由各个 Resolver 完成。
/// </summary>
public class DropResolver : MonoBehaviour
{
    /// <summary>
    /// 解析拖拽结束后的落点
    /// </summary>
    /// <param name="dragged">被拖动的卡牌</param>
    public void ResolveDrop(DragObject dragged)
    {
        // 安全检查
        if (dragged == null)
            return;

        // ==============================
        // 0 先检测是否落在内页槽位或内页区域上
        // ==============================

        if (InnerPageSlotResolver.TryDropToSlot(dragged))
            return;

        // ==============================
        // 1 检测是否落在卡槽封面上，打开内页
        // ==============================

        if (CoverDropResolver.TryDropOnCover(dragged))
            return;

        // ==============================
        // 2 优先检测是否可以堆叠
        // ==============================

        if (CardStackResolver.TryStack(dragged))
            return;

        // ==============================
        // 2 检测是否存在半覆盖
        // ==============================

        if (CardOverlapResolver.TryOverlapSnap(dragged))
            return;

        // ==============================
        // 3 最后检测边缘吸附
        // ==============================

        CardEdgeSnapResolver.TryEdgeSnap(dragged);
    }

    private ActionProcessor FindAwaitingProcessor()
    {
        ActionProcessor[] processors = Object.FindObjectsOfType<ActionProcessor>();
        foreach (ActionProcessor processor in processors)
        {
            if (processor != null && processor.IsAwaitingCard())
                return processor;
        }

        return null;
    }
}
