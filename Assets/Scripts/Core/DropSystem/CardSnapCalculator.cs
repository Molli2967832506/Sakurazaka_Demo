using UnityEngine;

/// <summary>
/// 计算卡牌半覆盖吸附位置
/// </summary>
public static class CardSnapCalculator
{
    public static Vector3 CalculateSnapPosition(DragObject dragged, DragObject target)
    {
        Vector2 dir = dragged.transform.position - target.transform.position;

        BoxCollider2D targetCol = target.GetComponent<BoxCollider2D>();

        float offsetX = targetCol.bounds.size.x / 2f;
        float offsetY = targetCol.bounds.size.y / 2f;

        Vector3 newPos = target.transform.position;

        // 判断主要方向（左右 or 上下）
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            if (dir.x > 0)
                newPos.x += offsetX;
            else
                newPos.x -= offsetX;
        }
        else
        {
            if (dir.y > 0)
                newPos.y += offsetY;
            else
                newPos.y -= offsetY;
        }

        return newPos;
    }
}