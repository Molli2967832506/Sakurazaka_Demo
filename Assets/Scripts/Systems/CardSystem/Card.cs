using UnityEngine;

public class Card : MonoBehaviour
{
    [Header("卡牌数据（ScriptableObject）")]
    public CardData data;

    [Header("Sprite渲染组件")]
    public SpriteRenderer sr; // 建议：在预制体内把 SpriteRenderer 挪到名为 "Visual" 的子物体上，并拖到这里

    [Header("标准尺寸（用于统一大小）")]
    public float targetWidth = 1.8f;   // 对应你截图里的理想宽度
    public float targetHeight = 2.55f;  // 对应你截图里的理想高度

    private void Awake()
    {
        if (sr == null)
        {
            sr = GetComponentInChildren<SpriteRenderer>();
        }
    }

    void Start()
    {
        if (data != null)
        {
            Init(data);
        }
        else
        {
            RefreshDisplayOnly();
        }
    }

    public void Init(CardData cardData)
    {
        data = cardData;

        // 同步DragObject数据
        DragObject dragObj = GetComponent<DragObject>();
        if (dragObj != null && data != null)
        {
            dragObj.cardID = data.cardID;
            dragObj.cardType = ConvertCardType(data.cardType);
        }

        // 更新外观（包含缩放逻辑）
        UpdateView();

        // 刷新角标
        RefreshDisplayOnly();
    }

    /// <summary>
    /// 仅刷新角标显示
    /// </summary>
    private void RefreshDisplayOnly()
    {
        CardStackDisplay displayScript = GetComponent<CardStackDisplay>();
        DragObject dragObj = GetComponent<DragObject>();
        if (displayScript != null)
        {
            displayScript.Refresh(dragObj != null ? dragObj.stackCount : 1);
        }
    }

    private CardType ConvertCardType(CardTypeEnum cardTypeEnum)
    {
        switch (cardTypeEnum)
        {
            case CardTypeEnum.Resource: return CardType.Credit;
            case CardTypeEnum.Character: return CardType.Identity;
            case CardTypeEnum.Event: return CardType.Evidence;
            case CardTypeEnum.Object: return CardType.Location;
            default: return CardType.None;
        }
    }

    /// <summary>
    /// 更新卡牌外观 - 核心修改点
    /// </summary>
    void UpdateView()
    {
        if (data == null || sr == null || data.icon == null) return;

        // 1. 设置图片
        sr.sprite = data.icon;

        // 2. 执行自适应缩放（解决角标错位的关键）
        // 获取图片的原始边界大小
        Vector2 spriteSize = sr.sprite.bounds.size;

        // 计算缩放比例：目标尺寸 / 原始尺寸
        float scaleX = targetWidth / spriteSize.x;
        float scaleY = targetHeight / spriteSize.y;

        // 【关键】：这里缩放的是 sr 所在的物体
        // 如果你的 sr 在子物体 "Visual" 上，那么缩放就不会影响到 "CardUI" (Canvas)
        sr.transform.localScale = new Vector3(scaleX, scaleY, 1);
        
        // 确保显示在中心
        sr.transform.localPosition = Vector3.zero;
        
        sr.transform.localPosition = new Vector3(0, 0, -0.1f); 
    }

    public bool CanStackWith(Card otherCard)
    {
        if (otherCard == null || otherCard.data == null || this.data == null) return false;
        return this.data.cardID == otherCard.data.cardID;
    }

    public int GetStackID()
    {
        return data != null ? data.cardID : 0;
    }
}