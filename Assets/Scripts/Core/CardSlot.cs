using UnityEngine;
using UnityEngine.EventSystems;

public class CardSlot : MonoBehaviour, IDropHandler
{
    public bool isOccupied = false;

    public void OnDrop(PointerEventData eventData)
    {
        Debug.Log("卡牌被放入卡槽");

        isOccupied = true;
    }
}