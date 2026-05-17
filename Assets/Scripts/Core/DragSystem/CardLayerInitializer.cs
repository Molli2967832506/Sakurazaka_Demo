using UnityEngine;

// CardLayerInitializer
// 在场景启动时初始化所有卡牌的层级
public class CardLayerInitializer : MonoBehaviour
{
    private void Awake()
    {
        // 在场景启动时初始化所有卡牌的层级
        DragLayerController.InitializeAllCards();
    }
}
