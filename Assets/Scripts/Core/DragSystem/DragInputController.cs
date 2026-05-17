using UnityEngine;

public class DragInputController : MonoBehaviour
{
    // 移动控制脚本
    public DragMovement movement;

    // 拖拽视觉效果脚本（例如放大、阴影等）
    public DragVisualEffect visual;

    // 层级管理脚本（防止拖拽时被遮挡）
    public DragLayerController layer;

    // Drop决策器
    public DropResolver resolver;

    // 目标检测器
    public DragTargetDetector detector;

    // 当前被拖拽的卡牌
    private Transform currentTarget;

    // 标记是否已初始化
    private static bool initialized = false;

    private void Start()
    {
        // 在游戏启动时初始化所有卡牌的层级
        // 使用 Start 而不是 Awake，确保所有对象都已存在
        if (!initialized)
        {
            DragLayerController.InitializeAllCards();
            initialized = true;
        }
    }

    void Update()
    {
        // =========================
        // 鼠标按下
        // =========================
        if (Input.GetMouseButtonDown(0))
        {
            DetectCard();
        }

        // =========================
        // 鼠标按住 → 拖拽移动
        // =========================
        if (Input.GetMouseButton(0) && currentTarget != null)
        {
            // 卡牌跟随鼠标
            movement.Move();

            // 拖拽过程中实时检测附近目标
            if (detector != null)
                detector.Detect();
        }

        // =========================
        // 鼠标松开 → 结束拖拽
        // =========================
        if (Input.GetMouseButtonUp(0))
        {
            // 停止移动
            movement.EndMove();

            // DropSystem 判断最终落点
            if (currentTarget != null && resolver != null)
            {
                resolver.ResolveDrop(
                    currentTarget.GetComponent<DragObject>()
                    );
            }

            // 结束视觉效果
            if (visual != null)
                visual.EndDrag();

            // 恢复卡牌层级
            if (layer != null)
                layer.EndDrag();

            // 清除当前目标
            currentTarget = null;
        }
    }

    /// <summary>
    /// 检测鼠标点击到的卡牌
    /// 会自动选择最上层卡牌
    /// </summary>
    void DetectCard()
    {
        // 鼠标屏幕坐标 → 世界坐标
        Vector3 mouseWorld =
            Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector2 mousePos =
            new Vector2(mouseWorld.x, mouseWorld.y);

        // 获取鼠标位置所有碰撞体
        Collider2D[] hits =
            Physics2D.OverlapPointAll(mousePos);

        // 如果没有检测到任何物体
        if (hits.Length == 0)
            return;

        DragObject topCard = null;
        int highestOrder = int.MinValue;

        // 遍历所有检测到的碰撞体
        foreach (var hit in hits)
        {
            if (!hit.CompareTag("Card"))
                continue;

            DragObject card =
                hit.GetComponent<DragObject>();

            if (card == null)
                continue;

            // 获取卡牌层级
            int order =
                card.GetComponentInChildren<SpriteRenderer>().sortingOrder;

            // 找到 sortingOrder 最大的卡牌
            if (order > highestOrder)
            {
                highestOrder = order;
                topCard = card;
            }
        }

        // 如果没有找到卡牌
        if (topCard == null)
            return;

        // 如果是堆叠的牌，开始拖拽时重置计数
        if (topCard.stackCount > 1)
        {
            topCard.originalStackCount = topCard.stackCount; // 记录原来的数量
            topCard.stackCount = 1;
            // 拖拽开始时，刷新角标显示（隐藏角标，因为现在只拖拽一张牌）
            CardStackDisplay display = topCard.GetComponent<CardStackDisplay>();
            if (display != null)
            {
                display.Refresh(1);
                Debug.Log($"[DragInputController] 开始拖拽堆叠牌，隐藏角标，originalStackCount={topCard.originalStackCount}");
            }
        }

        // 设置当前拖拽目标
        currentTarget = topCard.transform;

        // 开始移动
        movement.StartMove(currentTarget);

        // 告诉检测器当前拖拽物体
        if (detector != null)
            detector.SetDragTarget(currentTarget);

        // 开始视觉效果
        if (visual != null)
            visual.StartDrag(currentTarget);

        // 提升层级
        if (layer != null)
            layer.StartDrag(currentTarget);
    }
}
