using UnityEngine;

/// <summary>
/// 模块名称：卡槽交互入口（Cover）
/// 职能描述：负责物理空间的交互检测，并作为信号中继器将交互数据传递至 ActionProcessor 控制层。
/// 必须挂载于带有 BoxCollider2D 的 2D 实体对象上。
/// </summary>
public class Cover : MonoBehaviour
{
    [Header("系统枢纽引用")]
    [Tooltip("关联的逻辑处理器模块（ActionProcessor）")]
    public ActionProcessor coreProcessor;

    /// <summary>
    /// 当玩家在桌面上点击封面物体时触发
    /// </summary>
    private void OnMouseDown()
    {
        if (coreProcessor != null)
        {
            // 通知处理器打开对应的内页UI，但不进行任何卡牌逻辑操作
            coreProcessor.OpenInnerPageOnly();
            Debug.Log("[Cover] 玩家点击封面，通知处理器开启UI视角。");
        }
        else
        {
            Debug.LogWarning("[Cover] 未关联 ActionProcessor，交互无效。");
        }
    }

    /// <summary>
    /// 当玩家拖拽卡牌经过封面时触发。
    /// 目前不再通过悬停自动打开内页，仅作为候选检测点。
    /// </summary>
    /// <param name="draggedCard">正在拖拽的卡牌</param>
    public void OnCardDraggedOver(DragObject draggedCard)
    {
        // 不再在悬停阶段打开内页，让真正的判断发生在释放阶段。
    }

    /// <summary>
    /// 当玩家拖拽卡牌并在此物体范围内松开时触发。
    /// 该方法会打开内页，但不会直接将卡牌塞进槽位。
    /// </summary>
    /// <param name="droppedCard">被拖入的卡牌实例 GameObject</param>
    public void OnCardDroppedOnCover(GameObject droppedCard)
    {
        if (coreProcessor == null) return;

        Debug.Log($"[Cover] 检测到卡牌 {droppedCard.name} 拖入封面，打开内页并等待槽位落点。");
        coreProcessor.OpenInnerPageOnly();
    }
}
