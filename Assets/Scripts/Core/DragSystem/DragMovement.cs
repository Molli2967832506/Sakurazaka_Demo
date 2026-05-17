using UnityEngine;

// DragMovement
// 负责卡牌位置移动
// 不处理输入、不处理检测
public class DragMovement : MonoBehaviour
{
    // 当前拖拽对象
    private Transform dragTarget;

    // 目标位置
    private Vector3 targetPosition;

    // 相机与物体距离
    private float dragDistance;

    // 鼠标点击偏移
    private Vector3 dragOffset;

    // SmoothDamp速度缓存
    private Vector3 velocity;

    // 平滑时间（越小越跟手）
    public float smoothTime = 0.03f;

    // =============================
    // 开始拖拽
    // =============================
    public void StartMove(Transform target)
    {
        dragTarget = target;

        // 如果正在从槽位中拖出卡牌，先释放槽位状态
        var dragObject = target.GetComponent<DragObject>();
        if (dragObject != null)
        {
            if (dragObject.currentSlot != null)
            {
                Slot releasedSlot = dragObject.currentSlot;
                releasedSlot.RemoveCard();
                dragObject.currentSlot = null;
                NotifyCardDraggedOutOfSlot(releasedSlot);
            }

            // 缓存拖拽物体的起始位置/父级，用于无效投放时回退
            dragObject.CacheOriginalTransform();
        }

        // 计算深度
        dragDistance = Mathf.Abs(
            Camera.main.transform.position.z - target.position.z
        );

        // 鼠标世界坐标
        Vector3 mouse = Input.mousePosition;
        mouse.z = dragDistance;

        Vector3 mouseWorld =
            Camera.main.ScreenToWorldPoint(mouse);

        // 记录点击偏移
        dragOffset = dragTarget.position - mouseWorld;

        // 初始化目标位置
        targetPosition = dragTarget.position;
    }

    // =============================
    // 更新鼠标位置
    // =============================
    public void Move()
    {
        if (dragTarget == null)
            return;

        Vector3 mouse = Input.mousePosition;

        mouse.z = dragDistance;

        Vector3 mouseWorld =
            Camera.main.ScreenToWorldPoint(mouse);

        // 计算目标位置
        targetPosition = mouseWorld + dragOffset;
    }

    // =============================
    // 平滑移动
    // =============================
    void LateUpdate()
    {
        if (dragTarget == null)
            return;

        dragTarget.position = Vector3.SmoothDamp(
            dragTarget.position,
            targetPosition,
            ref velocity,
            smoothTime
        );
    }

    // =============================
    // 结束拖拽
    // =============================
    public void EndMove()
    {
        dragTarget = null;
    }

    private void NotifyCardDraggedOutOfSlot(Slot releasedSlot)
    {
        if (releasedSlot == null)
            return;

        ActionProcessor[] processors = FindObjectsOfType<ActionProcessor>();
        foreach (ActionProcessor processor in processors)
        {
            if (processor != null && processor.targetSlot == releasedSlot)
            {
                processor.OnCardDraggedOutOfSlot(releasedSlot);
                return;
            }
        }
    }
}
