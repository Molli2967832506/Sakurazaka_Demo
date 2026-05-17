using UnityEngine;

// DragLayerController
// 负责拖拽时的卡牌渲染层级管理
public class DragLayerController : MonoBehaviour
{
    // 当前拖拽卡牌的渲染器
    private SpriteRenderer currentRenderer;

    // 全局最高层级
    private static int topOrder = 0;

    // 所有卡牌的初始基础层级（用于初始化）
    private const int BASE_ORDER = 0;

    // 默认排序层级，用于将所有卡牌统一到同一渲染层
    private static int defaultSortingLayerID = 0;

    // =============================
    // 初始化- 确保所有卡牌都有基础层级
    // =============================
    public static void InitializeAllCards()
    {
        // 如果已经初始化过，则跳过
        if (topOrder > 0)
            return;

        // 查找所有标记为"Card"的对象
        DragObject[] allCards = FindObjectsOfType<DragObject>();
        
        if (allCards.Length == 0)
        {
            // 如果没有找到卡牌，设置 topOrder 为 0
            topOrder = 0;
            return;
        }

        int initialOrder = BASE_ORDER;
        bool layerInitialized = false;

        foreach (DragObject card in allCards)
        {
            SpriteRenderer renderer = card.GetComponentInChildren<SpriteRenderer>();
            if (renderer == null)
                continue;

            if (!layerInitialized)
            {
                defaultSortingLayerID = renderer.sortingLayerID;
                layerInitialized = true;
            }

            renderer.sortingLayerID = defaultSortingLayerID;
            renderer.sortingOrder = initialOrder;
            initialOrder++;
        }

        // 设置topOrder为最高的初始层级
        topOrder = initialOrder;
    }

    // =============================
    // 开始拖拽
    // =============================
    public void StartDrag(Transform target)
    {
        currentRenderer = target.GetComponentInChildren<SpriteRenderer>();

        if (currentRenderer == null)
            return;

        // 如果卡牌当前不在默认排序层，则先统一到默认层
        if (currentRenderer.sortingLayerID != defaultSortingLayerID)
        {
            currentRenderer.sortingLayerID = defaultSortingLayerID;
        }

        // 每次拖拽都提升到新的最高层
        topOrder++;

        currentRenderer.sortingOrder = topOrder;
    }

    // =============================
    // 结束拖拽
    // =============================
    public void EndDrag()
    {
        // 不再恢复层级
        // 保持当前层级

        currentRenderer = null;
    }

    // =============================
    // 获取下一个可用的层级（外部调用）
    // =============================
    public static int GetNextOrder()
    {
        topOrder++;
        return topOrder;
    }
}