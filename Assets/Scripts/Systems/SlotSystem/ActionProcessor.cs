using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 核心处理器：负责管理卡槽的运行逻辑。
/// 它连接了物理卡槽(Slot)、UI内页(InnerPage)和配方数据(RecipeData)。
/// </summary>
public class ActionProcessor : MonoBehaviour
{
    // 定义卡槽的操作阶段（对应论文中的状态管理）
    public enum ActionState { Idle, WaitingForCard, Ready, Processing }

    [Header("当前阶段")]
    public ActionState currentState = ActionState.Idle;

    [Header("关联组件")]
    public Slot targetSlot;           // 物理槽位
    public InnerPage uiPage;          // UI内页管家
    public RecipeData currentRecipe;  // 当前正在使用的配方数据

    [Header("生成配置")]
    [Tooltip("通用的卡牌预制体（那个挂载了Card.cs的物体）")]
    public GameObject genericCardPrefab; 

    private void Start()
    {
        // 给内页的“开始”按钮绑定点击事件
        if (uiPage != null && uiPage.startButton != null)
        {
            uiPage.startButton.onClick.AddListener(ExecuteRecipe);
        }

        // 绑定内页的关闭事件
        if (uiPage != null && uiPage.onRequestClose != null)
        {
            uiPage.onRequestClose.AddListener(CloseInnerPage);
        }
        
        ResetProcessor();
    }

    /// <summary>
    /// 被 Cover 调用：仅仅点击封面时，打开内页查看信息
    /// </summary>
    public void OpenInnerPageOnly()
    {
        if (uiPage == null) return;

        uiPage.OpenPanel();
        currentState = ActionState.WaitingForCard;

        uiPage.UpdateUI(GetCoverHint(), false);
    }

    public void UpdateUI(string message, bool isButtonInteractable)
    {
        if (uiPage != null)
            uiPage.UpdateUI(message, isButtonInteractable);
    }

    private string GetCoverHint()
    {
        if (currentRecipe != null && !string.IsNullOrWhiteSpace(currentRecipe.coverHint))
            return currentRecipe.coverHint;

        return "或许你可以花钱买些东西。";
    }

    private string GetMatchDescription()
    {
        if (currentRecipe != null && !string.IsNullOrWhiteSpace(currentRecipe.matchDescription))
            return currentRecipe.matchDescription;

        return "这次交易会获得什么呢？";
    }

    /// <summary>
    /// 被 Cover 调用：当一张卡牌被扔到封面上时执行此逻辑。
    /// 该流程只负责打开内页，并等待玩家将卡牌拖入内页槽位。
    /// </summary>
    /// <param name="cardObject">拖入的卡牌游戏物体</param>
    /// <returns>当前是否已进入内页预备状态</returns>
    public bool TryProcessCard(GameObject cardObject)
    {
        if (currentState == ActionState.Idle && targetSlot.IsEmpty())
        {
            OpenInnerPageOnly();
            return true;
        }

        return false;
    }

    /// <summary>
    /// 检查卡牌是否符合配方要求
    /// </summary>
    public bool CanAcceptCard(GameObject cardObject)
    {
        if (cardObject == null || targetSlot == null || !targetSlot.IsEmpty() || currentRecipe == null)
            return false;

        Card cardScript = cardObject.GetComponent<Card>();
        if (cardScript == null || cardScript.data == null)
            return false;

        return cardScript.data.tags.Contains(currentRecipe.requiredTag);
    }

    public bool CanDropIntoSlot(Slot slot, GameObject cardObject)
    {
        if (slot == null || slot != targetSlot)
            return false;

        if (currentState != ActionState.Idle && currentState != ActionState.WaitingForCard)
            return false;

        return CanAcceptCard(cardObject);
    }

    /// <summary>
    /// 尝试在内页槽位上接收卡牌。
    /// </summary>
    /// <param name="cardObject">被拖拽到槽位的卡牌</param>
    /// <returns>是否成功吸附并进入就绪状态</returns>
    public bool TryAcceptCardIntoSlot(GameObject cardObject)
    {
        if ((currentState != ActionState.Idle && currentState != ActionState.WaitingForCard)
            || targetSlot == null || !targetSlot.IsEmpty() || currentRecipe == null)
            return false;

        Card cardScript = cardObject.GetComponent<Card>();
        if (cardScript == null || cardScript.data == null)
        {
            return false;
        }

        if (!cardScript.data.tags.Contains(currentRecipe.requiredTag))
        {
            return false;
        }

        if (uiPage != null)
            uiPage.OpenPanel();

        targetSlot.ReceiveCard(cardObject);
        currentState = ActionState.Ready;

        if (uiPage != null)
            uiPage.UpdateUI(GetMatchDescription(), true);

        return true;
    }

    public bool IsAwaitingCard()
    {
        return currentState == ActionState.WaitingForCard;
    }

    /// <summary>
    /// 当卡牌从槽位被拖走时调用
    /// </summary>
    public void OnCardDraggedOutOfSlot(Slot slot)
    {
        if (slot != targetSlot || currentState != ActionState.Ready)
            return;

        currentState = ActionState.WaitingForCard;

        if (uiPage != null)
            uiPage.UpdateUI(GetCoverHint(), false);
    }

    public void RejectCard(DragObject dragged)
    {
        if (dragged != null)
        {
            // 非有效落点时恢复卡牌到原始位置
            dragged.RestoreOriginalTransform();
        }
    }

    /// <summary>
    /// 关闭内页并处理槽位卡牌
    /// </summary>
    public void CloseInnerPage()
    {
        if (uiPage == null) return;

        uiPage.ClosePanel();

        // 如果关闭时槽位有卡，将其吐出到下方安全位置
        if (targetSlot != null && !targetSlot.IsEmpty())
        {
            GameObject cardInSlot = targetSlot.currentCard;
            targetSlot.RemoveCard();

            Vector3 safePosition = transform.position + new Vector3(0, -2f, 0);
            cardInSlot.transform.position = safePosition;

            DragObject dragObj = cardInSlot.GetComponent<DragObject>();
            if (dragObj != null)
            {
                dragObj.CacheOriginalTransform();
            }
        }

        ResetProcessor();
    }

    /// <summary>
    /// 执行配方转换（由UI按钮触发）
    /// </summary>
    public void ExecuteRecipe()
    {
        if (currentState != ActionState.Ready) return;

        // 1. 进入处理阶段，锁定所有操作
        currentState = ActionState.Processing;
        uiPage.UpdateUI("正在转换中...", false);

        // 2. 消耗过程：把槽位里的旧卡牌删掉
        GameObject oldCard = targetSlot.currentCard;
        targetSlot.RemoveCard();
        Destroy(oldCard);

        // 3. 产出过程：生成新卡牌
        // 第一步：先实例化那个通用的卡牌预制体外壳
        Vector3 spawnPos = transform.position + new Vector3(1.5f, 0, 0);
        GameObject newCard = Instantiate(genericCardPrefab, spawnPos, Quaternion.identity);
        
        // 第二步：给新卡牌注入“灵魂”（初始化数据）
        Card newCardScript = newCard.GetComponent<Card>();
        if (newCardScript != null)
        {
            newCardScript.Init(currentRecipe.resultCardData);
        }

        // 4. 完成后恢复等待状态，允许继续放入新卡牌
        uiPage.UpdateUI(GetCoverHint(), false);
        currentState = ActionState.WaitingForCard;
    }

    /// <summary>
    /// 重置处理器到初始状态
    /// </summary>
    private void ResetProcessor()
    {
        currentState = ActionState.Idle;
        if(uiPage != null) uiPage.UpdateUI("等待放入卡牌...", false);
    }
}
