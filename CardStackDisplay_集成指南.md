## 卡牌堆叠显示系统集成指南

### 已完成的代码修改

✅ **创建了 CardStackDisplay.cs**
- 脚本位置：`Assets/Scripts/Systems/CardSystem/CardStackDisplay.cs`
- 职责：监听堆叠数量，自动显示/隐藏角标

✅ **修改了 CardStackSystem.cs**
- 在 `Stack()` 方法后调用 `Refresh()` 更新 UI
- 同时更新拖拽卡牌和目标卡牌的显示

✅ **修改了 Card.cs**
- 在 `Init()` 方法中初始化显示脚本
- 在 `Start()` 方法中确保显示脚本已初始化

---

### 预制体配置步骤（在 Unity 编辑器中操作）

#### 方式一：为现有卡牌预制体添加脚本（推荐）

1. **打开你的卡牌预制体**（例如：`Assets/Prefabs/Card.prefab`）

2. **在卡牌的根物体上添加 CardStackDisplay 脚本**
   - 选中根物体 (Card GameObject)
   - 在 Inspector 点击 "Add Component"
   - 搜索 "CardStackDisplay" 并添加

3. **连线 UI 元素**
   - **Badge Root**：将 StackBadge（红圈）物体从 Hierarchy 拖入这个槽位
   - **Count Text**：将 CountText（数字 UI）从 Hierarchy 拖入这个槽位

#### 方式二：检查你的卡牌结构

确保你的卡牌预制体有这样的结构：
```
Card (根物体)
├── [脚本] DragObject ✓（已有）
├── [脚本] Card ✓（已有）
├── [脚本] CardStackDisplay ← 【新增】
├── SpriteRenderer ✓（显示卡牌图）
└── StackBadge (GameObject) ← 【需要连线】
    ├── CountText (Text) ← 【需要连线】
    └── Image/其他 UI 组件
```

---

### 测试步骤

#### 1️⃣ 启动游戏
```
运行场景 → 查看初始状态
```

**预期结果**：
- 单张卡牌：角标隐藏 ✓
- 卡牌堆叠 ≥ 2 张：角标显示数字 ✓

#### 2️⃣ 测试堆叠逻辑
- 将两张相同类型的卡牌拖拽到一起，使其覆盖率 ≥ 50%
- 松开鼠标时，观察右上角的角标：
  - 应该"啪"地一下显示出来
  - 数字应该正确显示（如 2, 3, 4...）

#### 3️⃣ 测试隐藏逻辑
- 继续测试卡牌拆堆或数量减少的情况
- 当堆叠数 = 1 时，角标应该消失

---

### 调试信息

脚本中已加入 Debug.Log，可以在 Console 窗口查看：

```
[CardStackDisplay] 显示角标：2
[CardStackDisplay] 隐藏角标（数量 = 1）
```

如果没有看到这些消息，说明显示脚本没有被调用，需要检查：
1. 预制体上是否挂载了 CardStackDisplay 脚本
2. 是否正确连线了 Badge Root 和 Count Text

---

### 常见问题排查

| 问题 | 原因 | 解决方案 |
|------|------|--------|
| 角标从不显示 | 没有挂载 CardStackDisplay 脚本 | 按照上面的步骤挂载脚本 |
| 显示错误的数字 | Count Text 组件未正确连线 | 检查 Inspector 中的连线是否正确 |
| 角标不消失 | Badge Root 没有连线 | 检查是否拖入了正确的物体 |
| Console 中有 Warning | UI 组件没有正确连线 | 查看 Console 的错误信息，对应修复 |

---

### 进阶：如果你要自定义显示逻辑

编辑 `CardStackDisplay.cs` 中的 `Refresh()` 方法：

```csharp
public void Refresh(int currentCount)
{
    // 在这里添加自定义逻辑
    // 例如：添加动画、特殊效果等
    
    if (currentCount > 1)
    {
        badgeRoot.SetActive(true);
        // 【新增】: 添加显示动画
        // badgeRoot.GetComponent<Animator>().SetTrigger("Show");
        
        countText.text = currentCount.ToString();
    }
    else
    {
        badgeRoot.SetActive(false);
        // 【新增】: 添加隐藏动画
        // badgeRoot.GetComponent<Animator>().SetTrigger("Hide");
    }
}
```

---

### 完成情况总结

✅ 脚本已创建  
✅ 核心逻辑已集成  
⏳ 等待你在编辑器中完成预制体配置  
⏳ 运行游戏进行测试  

现在你可以去 Unity 编辑器中配置预制体了！
