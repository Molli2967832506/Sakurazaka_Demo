using UnityEngine;
using UnityEditor;
using System.IO;

/// <summary>
/// 卡牌ID管理工具
/// 用于为CardData自动分配唯一ID
/// </summary>
public class CardIDManager : EditorWindow
{
    private int nextID = 1;

    [MenuItem("Tools/卡牌系统/卡牌ID管理器")]
    static void ShowWindow()
    {
        GetWindow<CardIDManager>("卡牌ID管理器");
    }

    void OnGUI()
    {
        GUILayout.Label("卡牌ID管理工具", EditorStyles.boldLabel);
        GUILayout.Space(10);

        if (GUILayout.Button("为所有CardData分配唯一ID"))
        {
            AssignUniqueIDs();
        }

        GUILayout.Space(10);
        GUILayout.Label("说明：", EditorStyles.boldLabel);
        GUILayout.Label("1. 此工具会自动为项目中所有的CardData分配唯一的ID");
        GUILayout.Label("2. ID从1开始递增，确保每张卡牌都有不同的ID");
        GUILayout.Label("3. 只有ID相同的卡牌才能堆叠");
        GUILayout.Label("4. Recipe产出的卡牌会继承resultCardData的ID");
    }

    void AssignUniqueIDs()
    {
        // 查找所有CardData资源
        string[] guids = AssetDatabase.FindAssets("t:CardData");
        int assignedCount = 0;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            CardData cardData = AssetDatabase.LoadAssetAtPath<CardData>(path);

            if (cardData != null)
            {
                // 检查是否已经有ID，如果没有则分配新ID
                if (cardData.cardID == 0)
                {
                    cardData.cardID = nextID++;
                    assignedCount++;
                    Debug.Log($"为卡牌 '{cardData.cardName}' 分配ID: {cardData.cardID}");
                }
            }
        }

        // 保存所有更改
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"完成！为 {assignedCount} 张卡牌分配了新的ID。下一个可用ID: {nextID}");
        ShowNotification(new GUIContent($"完成！分配了 {assignedCount} 个ID"));
    }
}