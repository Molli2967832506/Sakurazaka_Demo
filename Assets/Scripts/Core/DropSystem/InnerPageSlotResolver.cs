using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

/// <summary>
/// InnerPageSlotResolver
/// 
/// 拖拽结束时检测是否落入内页槽位或内页区域。
/// 如果落在槽位上且条件满足，则吸附到槽位。
/// 如果落在内页上且内页正在等待卡牌且卡牌匹配，则尝试将卡牌放入槽位。
/// </summary>
public static class InnerPageSlotResolver
{
    public static bool TryDropToSlot(DragObject dragged)
    {
        if (dragged == null)
            return false;

        BoxCollider2D dragCollider = dragged.GetComponent<BoxCollider2D>();
        if (dragCollider == null)
            return false;

        Bounds bounds = dragCollider.bounds;
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            bounds.center,
            bounds.size * 1.2f,
            0f
        );

        Slot bestSlot = null;
        float bestScore = float.MaxValue;

        foreach (var hit in hits)
        {
            if (hit == null || hit.transform == dragged.transform)
                continue;

            Slot slot = hit.GetComponentInParent<Slot>();
            if (slot == null || !slot.IsEmpty())
                continue;

            ActionProcessor candidateProcessor = FindProcessorForSlot(slot);
            if (candidateProcessor == null || !candidateProcessor.CanDropIntoSlot(slot, dragged.gameObject))
                continue;

            float distance = Vector2.Distance(bounds.center, hit.bounds.center);
            if (distance < bestScore)
            {
                bestScore = distance;
                bestSlot = slot;
            }
        }

        if (bestSlot != null)
        {
            ActionProcessor processor = FindProcessorForSlot(bestSlot);
            return processor.TryAcceptCardIntoSlot(dragged.gameObject);
        }

        // 如果没有落在槽位上，检查是否落在内页上（UI检测）
        if (IsPointerOverInnerPage())
        {
            InnerPage innerPage = FindAwaitingInnerPage();
            if (innerPage != null)
            {
                ActionProcessor processor = FindProcessorForInnerPage(innerPage);
                if (processor != null && processor.IsAwaitingCard())
                {
                    if (processor.CanAcceptCard(dragged.gameObject))
                    {
                        return processor.TryAcceptCardIntoSlot(dragged.gameObject);
                    }

                    processor.RejectCard(dragged);
                    return true;
                }
            }
        }

        return false;
    }

    private static bool IsPointerOverInnerPage()
    {
        if (EventSystem.current == null)
            return false;

        PointerEventData pointerData = new PointerEventData(EventSystem.current);
        pointerData.position = Input.mousePosition;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);

        foreach (var result in results)
        {
            if (result.gameObject.GetComponent<InnerPage>() != null)
            {
                return true;
            }
        }

        return false;
    }

    private static InnerPage FindAwaitingInnerPage()
    {
        ActionProcessor[] processors = Object.FindObjectsOfType<ActionProcessor>();
        foreach (ActionProcessor processor in processors)
        {
            if (processor != null && processor.IsAwaitingCard() && processor.uiPage != null && processor.uiPage.gameObject.activeSelf)
            {
                return processor.uiPage;
            }
        }

        return null;
    }

    private static ActionProcessor FindProcessorForSlot(Slot slot)
    {
        if (slot == null)
            return null;

        ActionProcessor[] processors = Object.FindObjectsOfType<ActionProcessor>();
        foreach (ActionProcessor processor in processors)
        {
            if (processor != null && processor.targetSlot == slot)
                return processor;
        }

        return null;
    }

    private static ActionProcessor FindProcessorForInnerPage(InnerPage innerPage)
    {
        if (innerPage == null)
            return null;

        ActionProcessor[] processors = Object.FindObjectsOfType<ActionProcessor>();
        foreach (ActionProcessor processor in processors)
        {
            if (processor != null && processor.uiPage == innerPage)
                return processor;
        }

        return null;
    }
}
