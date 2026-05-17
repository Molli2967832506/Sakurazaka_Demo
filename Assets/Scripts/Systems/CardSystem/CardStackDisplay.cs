using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 卡牌堆叠显示脚本
/// 职责：确保角标数字永远显示在卡牌图片的最上方
/// </summary>
public class CardStackDisplay : MonoBehaviour
{
    [Header("UI 元素引用")]
    public GameObject badgeRoot;         // 红圈物体 (StackBadge)
    public TextMeshProUGUI countText;    // 数字文本 (CountText)

    private Canvas badgeCanvas;
    private SpriteRenderer cardRenderer;
    private int lastCount = 1;

    void Awake()
    {
        // 1. 获取卡牌的渲染器（用来参考层级）
        cardRenderer = GetComponentInChildren<SpriteRenderer>();

        // 2. 获取角标的画布（用来设置层级）
        if (badgeRoot != null)
        {
            badgeCanvas = badgeRoot.GetComponentInChildren<Canvas>();
            if (badgeCanvas == null)
            {
                badgeCanvas = badgeRoot.GetComponentInParent<Canvas>();
            }
        }
    }

    /// <summary>
    /// 外部调用的刷新接口
    /// </summary>
    public void Refresh(int currentCount)
    {
        if (badgeRoot == null || countText == null) return;

        lastCount = currentCount;
        bool shouldShow = currentCount > 1;

        // 设置显示或隐藏
        if (badgeRoot.activeSelf != shouldShow)
        {
            badgeRoot.SetActive(shouldShow);
        }

        if (shouldShow)
        {
            countText.text = currentCount.ToString();
            // 立即刷新一次层级
            UpdateBadgeSorting();
        }
    }

    /// <summary>
    /// 使用 LateUpdate 确保每一帧角标都粘在卡牌最上层
    /// 哪怕拖拽脚本在 Update 里修改了 cardRenderer.sortingOrder
    /// </summary>
    private void LateUpdate()
    {
        if (badgeRoot != null && badgeRoot.activeSelf)
        {
            UpdateBadgeSorting();
        }
    }

    /// <summary>
    /// 层级同步核心逻辑
    /// </summary>
    private void UpdateBadgeSorting()
    {
        if (cardRenderer == null || badgeCanvas == null) return;

        // 强行开启覆盖排序
        if (!badgeCanvas.overrideSorting) 
            badgeCanvas.overrideSorting = true;

        // 确保层级名字一致
        if (badgeCanvas.sortingLayerID != cardRenderer.sortingLayerID)
            badgeCanvas.sortingLayerID = cardRenderer.sortingLayerID;

        // 永远比图片高 1 层
        // 这样不管拖拽时图片层级变成多少，角标都会自动 +1
        badgeCanvas.sortingOrder = cardRenderer.sortingOrder + 1;
    }
}