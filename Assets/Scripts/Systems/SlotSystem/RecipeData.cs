using UnityEngine;

[CreateAssetMenu(fileName = "New Recipe", menuName = "Card System/Recipe Data")]
public class RecipeData : ScriptableObject
{
    [Header("Rule Match")]
    public CardTag requiredTag;

    [Header("Narrative Text")]
    [TextArea]
    public string coverHint = "\u6216\u8bb8\u4f60\u53ef\u4ee5\u82b1\u94b1\u4e70\u4e9b\u4e1c\u897f\u3002";

    [TextArea]
    public string matchDescription = "\u8fd9\u6b21\u4ea4\u6613\u4f1a\u83b7\u5f97\u4ec0\u4e48\u5462\uff1f";

    [Header("Result")]
    public CardData resultCardData;
}
