using UnityEngine;

// 这个脚本的作用：
// 标记这个物体是“可以被拖拽的对象”
public class DragObject : MonoBehaviour
{
    public int cardID;
    public CardType cardType;
    public int stackCount = 1;

    [HideInInspector] public int originalStackCount = 1; // 记录拖拽前的堆叠数量

    [HideInInspector] public Transform originalParent;
    [HideInInspector] public Vector3 originalWorldPosition;
    [HideInInspector] public Quaternion originalRotation;
    [HideInInspector] public int originalSiblingIndex;

    [HideInInspector] public Slot currentSlot;

    public void CacheOriginalTransform()
    {
        originalParent = transform.parent;
        originalWorldPosition = transform.position;
        originalRotation = transform.rotation;
        originalSiblingIndex = transform.GetSiblingIndex();
    }

    public void RestoreOriginalTransform()
    {
        transform.SetParent(originalParent);
        transform.position = originalWorldPosition;
        transform.rotation = originalRotation;
        transform.SetSiblingIndex(originalSiblingIndex);
    }
}