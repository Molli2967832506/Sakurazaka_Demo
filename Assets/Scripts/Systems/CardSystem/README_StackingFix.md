# 卡牌堆叠系统修复说明

## 问题描述
之前的卡牌堆叠逻辑有缺陷：不同类型的卡牌也能堆叠，因为所有卡牌的ID都是默认值0。

## 解决方案

### 1. 添加了卡牌唯一ID字段
- 在 `CardData.cs` 中添加了 `cardID` 字段
- 每张卡牌现在都有唯一的编号

### 2. 更新了卡牌初始化逻辑
- `Card.cs` 的 `Init()` 方法现在会自动设置 `DragObject.cardID`
- 确保堆叠判断基于正确的ID

### 3. 提供了ID管理工具
- 创建了 `CardIDManager` 编辑器工具
- 可以自动为所有CardData分配唯一ID

## 使用方法

### 为现有卡牌分配ID
1. 打开Unity编辑器
2. 点击菜单 `Tools/卡牌系统/卡牌ID管理器`
3. 点击"为所有CardData分配唯一ID"按钮
4. 工具会自动为所有没有ID的卡牌分配唯一编号

### 创建新卡牌
1. 创建新的CardData资源
2. 在Inspector中手动设置唯一的cardID
3. 或者使用ID管理工具自动分配

### Recipe产出的卡牌
- Recipe产出的卡牌会自动继承 `resultCardData` 的ID
- 只有ID相同的卡牌才能堆叠

## 堆叠规则
- 堆叠判断现在由 `Card.CanStackWith()` 方法负责
- 默认规则：只有 `cardID` 完全相同的卡牌才能堆叠
- 可以扩展 `CanStackWith()` 方法来实现更复杂的堆叠逻辑
- 例如：可以根据卡牌类型、标签或其他属性来决定是否可以堆叠

## 注意事项
- ID为0的卡牌不会与其他卡牌堆叠（0是默认值）
- 建议为所有卡牌分配从1开始的唯一ID
- Recipe的resultCardData必须有有效的ID