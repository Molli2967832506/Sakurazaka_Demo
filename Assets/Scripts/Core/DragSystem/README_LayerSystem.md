# 卡牌图层管理系统 - 配置指南

## 问题描述
TestCard2在拖拽时总是在TestCard1下面，无法显示在最上层。

## 解决方案
已更新图层管理系统，使其能正确支持所有卡牌。

## 关键改进

### 1. DragLayerController.cs - 改进版本
- 添加了 `InitializeAllCards()` 静态方法，在场景启动时初始化所有卡牌的层级
- 添加了 `GetNextOrder()` 方法供外部使用
- 改进了排序逻辑，确保每个卡牌都有正确的基础 sortingOrder

### 2. DragVisualEffect.cs - 改进版本
- 移除了 `SetAsLastSibling()`，避免与 `sortingOrder` 冲突
- 层级管理现在完全由 `DragLayerController` 负责

### 3. DragInputController.cs - 改进版本
- 添加了自动初始化机制
- 在第一次使用时自动调用 `DragLayerController.InitializeAllCards()`

### 4. CardLayerInitializer.cs - 新增脚本
- 可选的显式初始化脚本
- 如果需要更早初始化（场景启动时立即），可在场景中添加此脚本

## 必要的Unity配置

### ✅ 检查清单

1. **两个卡牌都有"Card" Tag**
   - 选中 TestCard1 prefab，在Inspector中添加"Card" tag
   - 选中 TestCard2 prefab，在Inspector中添加"Card" tag

2. **两个卡牌都有以下组件**
   - DragObject
   - SpriteRenderer
   - Collider2D（BoxCollider2D 或其他2D碰撞体）

3. **初始化方式选择（二选一）**

   **方式A（推荐）：自动初始化**
   - 什么都不需要做，DragInputController 在第一次使用时会自动初始化所有卡牌
   
   **方式B：显式初始化**
   - 在MainScene中找一个空的GameObject
   - 添加 CardLayerInitializer 脚本
   - 确保此对象在场景启动时执行

4. **确保DragInputController正确配置**
   - DragInputController 必须有 DragLayerController 的引用
   - 根据你的场景结构，这可能在场景中或 prefab 中

## 工作原理

**初始化阶段：**
1. 场景启动时，DragInputController.Awake() 调用
2. 自动调用 `DragLayerController.InitializeAllCards()`
3. 扫描所有标记为"Card"的对象
4. 为每个卡牌设置初始 sortingOrder（0, 1, 2, ...）
5. 设置全局最高层级为卡牌数量

**拖拽阶段：**
1. 点击卡牌时，选择最高层级的卡牌（通过 sortingOrder 比较）
2. 提升卡牌层级：topOrder++，设置为新的最高值
3. 松开时保持该层级（不恢复）

**结果：**
- TestCard1 和 TestCard2 都能正确工作
- 拖拽时的卡牌始终显示在最上层
- 最后拖拽的卡牌会显示在之前拖拽的卡牌上方

## 常见问题排查

### Q: TestCard2 仍然在下面？
**A:** 
- 检查 Tag 是否正确设置为 "Card"
- 检查 SpriteRenderer 组件是否存在
- 在Console检查是否有错误信息
- 可以添加日志：修改 InitializeAllCards() 添加 Debug.Log

### Q: 卡牌不跟随鼠标？
**A:** 
- 确保 DragMovement 脚本正确配置
- 检查 Camera.main 是否存在于场景中

### Q: 点击不了卡牌？
**A:** 
- 检查卡牌是否都有 Collider2D 组件
- 检查 Physics2D 设置是否正确
- 确保 DragTargetDetector 配置正确

## 测试建议

1. 在Unity编辑器中运行游戏
2. 同时显示两个卡牌（TestCard1 和 TestCard2）
3. 拖拽 TestCard1 - 应该显示在最上面
4. 拖拽 TestCard2 - 应该显示在 TestCard1 上面
5. 再拖拽 TestCard1 - 应该显示在最上面
6. 确认层级动态切换正常工作
