using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewCard", menuName = "Card System/Card Data")]
public class CardData : ScriptableObject
{
    [Header("唯一标识")]
    [Tooltip("卡牌的唯一编号，用于堆叠判断")]
    public int cardID;

    [Header("基础信息")]
    public string cardName;
    [TextArea]
    public string description;

    [Header("类型")]
    public CardTypeEnum cardType;

    [Header("数值属性")]
    public int value;

    [Header("标签")]
    public List<CardTag> tags;

    [Header("显示资源")]
    public Sprite icon;            
}

public enum CardTypeEnum
{
    Resource,
    Character,
    Event,
    Object
}

public enum CardTag
{
    Resource,
    Money,
    Character,
    Information,
    Energy,
    Book
}