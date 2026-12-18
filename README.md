# SemiEquip.UI.WinForms

面向半导体自动化设备软件的 WinForms 自定义控件库。

项目目标为 **C# / .NET Framework 4.0+ / WinForms**，当前包含 `FoupMapControl`、`WaferControl`、`FourColorLightControl`、`ActionSensorButtonControl`、`RobotTransferControl`、`BathLineControl`、`LoadPortControl`、`PipeControl`、`ValveControl` 九个控件。控件说明、属性和使用实例统一维护在本文档中。

控件库和兼容性测试保持 `net40`；DEMO 单独使用 **.NET Framework 4.8（`net48`）**，用于当前 Visual Studio 的 WinForms 设计器。开发 DEMO 需要安装 4.8 Targeting Pack，运行 DEMO 需要 4.8 或兼容的更高版本运行时；这不改变控件库的 4.0 最低要求。DEMO 输出目录为 `samples/SemiEquip.UI.WinForms.Demo/bin/<配置>/net48`。

DEMO 的九个示例页不使用 Panel、表格或流式布局约束示例控件。可在页面设计器中直接选中示例，拖动边缘或修改 `Location` / `Size` 来测试任意位置和大小；各示例保持 `Dock = None`、`AutoSize = false` 和左上锚定，不随页面拉伸。属性操作区的 GroupBox 仅用于分组，超出页面范围时可滚动查看。布局回归检查：构建后运行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -STA -File scripts/Test-DemoLayout.ps1`。

## 项目结构

- `src/SemiEquip.UI.WinForms`：可复用自定义控件库。
- `src/SemiEquip.UI.WinForms/Controls/FoupMap`：FOUP Map 控件及其辅助类型。
- `src/SemiEquip.UI.WinForms/Controls/Wafer`：单片 Wafer 状态控件。
- `src/SemiEquip.UI.WinForms/Controls/FourColorLight`：四色灯控件。
- `src/SemiEquip.UI.WinForms/Controls/ActionSensorButton`：动作传感器按钮控件。
- `src/SemiEquip.UI.WinForms/Controls/RobotTransfer`：双叉机械手取放片动画控件。
- `src/SemiEquip.UI.WinForms/Controls/BathLine`：槽体液位与传感器显示控件。
- `src/SemiEquip.UI.WinForms/Controls/LoadPort`：LoadPort 工位状态俯视图控件。
- `src/SemiEquip.UI.WinForms/Controls/Pipe`：管路控件，以及与阀件共用的绘制和动画辅助类型。
- `src/SemiEquip.UI.WinForms/Controls/Valve`：两通、三通阀件控件。
- `samples/SemiEquip.UI.WinForms.Demo`：WinForms Demo 示例程序。
- `dist/net40`：编译好的控件库 DLL 与说明文件，供直接下载引用。
- `tests/SemiEquip.UI.WinForms.Tests`：兼容 `net40` 的自动化验证程序。

## 安装和引用

当前项目以源码方式维护，其他 WinForms 项目可引用构建输出的 DLL，也可在同一解决方案中使用项目引用。

编译好的文件随仓库提供，在其他电脑上可直接从 GitHub 下载 [`dist/net40`](dist/net40) 中的 `SemiEquip.UI.WinForms.dll` 和 `SemiEquip.UI.WinForms.xml`（代码提示说明），两个文件放在同一目录后引用 DLL。

维护时，每次以 Release 配置编译都会自动更新 `dist/net40`，需与源码一起提交并推送；Debug 编译不会更新该目录。

```csharp
using SemiEquip.UI.WinForms.Controls;
```

## LoadPortControl

`LoadPortControl` 用简洁俯视图表现工位状态：固定矩形 LP 底板、FOUP 顶部轮廓和把手，默认接口朝上。使用 GDI+ 自绘，无图片资源依赖；默认透明背景，按实际内容（含轮廓线）的旋转范围等比居中缩放，不修改控件的 `Size`。已去掉旧画布为标题、设备侧、编号和报警预留的空白。建议尺寸为 `280 × 300`，紧凑展示可使用 `140 × 150`。不再绘制单独 LP 标题、“设备侧”、载具编号或报警标注。

| 属性 / 事件 | 说明 |
| --- | --- |
| `State` | `LoadPortState.Empty`（默认）：虚线空位；`Placed`：FOUP 与设备接口留有间隙；`Loaded`：FOUP 上移靠近接口，并显示绿色对接标记。非法枚举值抛出异常。 |
| `FoupText` | 工位标注，默认 `LP1`；直接设置 `LP2` 等文字，不添加 FOUP 前缀。显示在载具内，空工位显示在虚线框内。`null` 按空字符串处理。属性名保留以兼容已有代码。 |
| `ShowFoupText` | 是否显示工位标注，默认 `true`；隐藏不影响图形和保存的文字。 |
| `ShowStateText` | 是否显示底部“未放置 / 已放置 / 已加载”及状态圆点，默认 `true`；不改变状态。隐藏时释放状态区，重新适配大小。 |
| `ContentPadding` | 渲染最小内边距，默认 `2` 像素，可设置 `0` 以尽量贴边；负值抛出异常，内边距占满可用区域时安全跳过绘制。等比缩放或斜向旋转造成的额外留白不属于此内边距。 |
| `RotationAngle` | 整体顺时针渲染角度，默认 `0`；属性窗口显示为“渲染角度 (RotationAngle)”。`90` 接口朝右，`180` 朝下，`270` 朝左；支持任意有限角度，归一化至 `[0, 360)`。图形、名称和状态一起旋转；设计器矩形选框不旋转。 |
| `FoupColor` | FOUP 外壳颜色，默认琥珀色。 |
| `StateText` | 只读中文状态文字。 |
| `StateChanged` | `State` 实际变化时触发。 |

旧 `PortName`、`CarrierId`、`IsAlarm` 仅为兼容已有代码保留，已从属性窗口隐藏且不再由设计器保存。旧代码设置 `PortName = "LP2"` 等同于 `FoupText = "LP2"`，不再自动添加前缀；`CarrierId` 和 `IsAlarm` 仅保存数据，不参与绘制。新代码使用上表属性。

```csharp
var loadPort = new LoadPortControl
{
    Location = new Point(24, 24),
    Size = new Size(280, 300),
    FoupText = "LP1",
    ShowFoupText = true,
    ShowStateText = false,
    ContentPadding = 2,
    RotationAngle = 90f,
    State = LoadPortState.Placed
};
Controls.Add(loadPort);

// 由业务层将设备反馈映射到显示状态，并在 UI 线程更新。
loadPort.State = LoadPortState.Loaded;
```

本控件的 `Loaded` 定义为对接完成且门已打开，俯视图用位置和对接标记表达该状态，不绘制开门过程或内部晶圆；详细槽位仍使用 `FoupMapControl`。控件不下发设备命令，也不会因点击自动改变状态。Demo 默认打开 LoadPort 页面，提供三态并排对照、独立状态切换、工位标注编辑、名称/状态显示开关、内边距和角度调节；这些操作只控制左下方交互预览，不覆盖其他实例的独立设置。点击循环仅为 Demo 行为。构建后可运行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -STA -File scripts/Test-LoadPortDemo.ps1` 检查示例事件。

绘制边界保护：非法状态、非有限角度、负内边距会被拒绝；过小的可用画布不绘制，极度缩小时省略不足 1 像素的文字并用实线替代亚像素虚线，避免 GDI+ 极小尺寸旋转绘制停滞。绘制使用的画笔、画刷、字体和路径均及时释放，Graphics 状态在结束时恢复，`Paint` 事件可在正常客户区坐标中叠加内容。此控件只负责 UI 展示，不负责设备联锁或安全控制。

## FoupMapControl

`FoupMapControl` 用于绘制 FOUP / Cassette 的 Slot Map，通过颜色、文字和选片状态展示每个槽位的 wafer 状态。

### 核心行为

- 最大 Slot 数量为 `25`。
- `SlotCount` 范围为 `1` 到 `25`；运行时可调整，调整后会按新的槽位数量重建 Slot 数据。
- 控件宽高可自由设置，内部 Slot 会按可用空间自动布局。
- 扣除 `ContentPadding` 后，横向区域按 Slot 编号、Slot 主体、选片勾选框约 `1:8:1` 分配。
- Slot 高度按可用内容总高度除以 `SlotCount` 计算。
- `Slots` 提供只读槽位快照，槽位数据应通过公开方法修改。
- Slot 内文字统一使用 `SlotText`，提示文字统一使用 `SlotTipText`。
- Slot 内文字字体可通过 `SlotTextFont` 设置；默认 `AutoScaleSlotTextFont = true`，空间不足时自动缩小。
- 默认字体为 `Times New Roman`。
- 默认不填充控件底色，背景跟随父容器。
- 默认不绘制控件外边框，仅绘制 Slot 自身边框。
- 左侧 Slot 编号默认黑色显示。

### Slot 状态

| 枚举值 | 默认颜色 | 含义 |
| --- | --- | --- |
| `FoupSlotState.Empty` | White | 无片 / 空槽 |
| `FoupSlotState.BeforeProcess` | DeepBlue | 制程前 / 待加工 |
| `FoupSlotState.Processing` | LightGreen | 制程中 |
| `FoupSlotState.AfterProcess` | DarkGreen | 制成后 / 已完成 |
| `FoupSlotState.Abnormal` | DeepRed | 异常 / 需要关注 |
| `FoupSlotState.Custom` | 自定义颜色 | 由 `SetSlotColor` 指定 |

### 主要属性

| 属性 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `SlotCount` | `int` | `25` | 实际绘制的 Slot 数量，运行时可调整。 |
| `ShowSlotNumbers` | `bool` | `false` | 是否在左侧直接绘制 Slot 编号。 |
| `ShowSelectionCheckBoxes` | `bool` | `false` | 是否在右侧显示选片勾选框。 |
| `ChooseMapData` | `string` | 空字符串 | 按 Slot 编号顺序映射选片结果，Slot 1 对应第 1 位。 |
| `ShowSlotText` | `bool` | `false` | 是否在 Slot 内显示 `SlotText`。 |
| `ShowSlotTip` | `bool` | `true` | 鼠标悬浮到 Slot 上时，是否显示 `SlotTipText`。 |
| `AutoScaleSlotNumberFont` | `bool` | `true` | 左侧 Slot 编号是否自动缩小字号避免裁剪。 |
| `AutoScaleSlotTextFont` | `bool` | `true` | Slot 内文字是否根据空间自动缩小。 |
| `SlotTextPadding` | `int` | `4` | Slot 内文字与 Slot 边缘的间距。 |
| `SlotTextFont` | `Font` | `Times New Roman 7pt` | Slot 内文字基准字体。 |
| `ContentPadding` | `int` | `8` | 控件内容区域边距。 |
| `AbnormalSlotColor` | `Color` | DeepRed | 异常状态颜色。 |
| `BeforeProcessSlotColor` | `Color` | DeepBlue | 制程前状态颜色。 |
| `ProcessingSlotColor` | `Color` | LightGreen | 制程中状态颜色。 |
| `AfterProcessSlotColor` | `Color` | DarkGreen | 制成后状态颜色。 |
| `EmptySlotColor` | `Color` | White | 空槽状态颜色。 |
| `SlotBorderColor` | `Color` | Gray | Slot 边框颜色。 |
| `FrameColor` | `Color` | LightGray | 兼容保留属性；当前默认不绘制控件外框。 |
| `SlotNumberColor` | `Color` | Black | 左侧 Slot 编号文字颜色。 |
| `SlotTextColor` | `Color` | Dark | Slot 内文字颜色。 |

### 方法

| 方法 | 说明 |
| --- | --- |
| `SetSlotColor(int slotNumber, Color color)` | 设置指定 Slot 的自定义颜色，并将状态标记为 `Custom`。 |
| `GetSlotColor(int slotNumber)` | 获取指定 Slot 当前颜色。 |
| `SetSlotState(int slotNumber, FoupSlotState state)` | 设置指定 Slot 状态，并使用对应状态颜色。 |
| `GetSlotState(int slotNumber)` | 获取指定 Slot 当前状态。 |
| `SetSlotText(int slotNumber, string slotText)` | 设置指定 Slot 内显示的通用文本。 |
| `GetSlotText(int slotNumber)` | 获取指定 Slot 的通用显示文本。 |
| `ClearSlotTexts()` | 清空所有 SlotText。 |
| `SetSlotTipText(int slotNumber, string slotTipText)` | 设置指定 Slot 的悬浮提示文本。 |
| `GetSlotTipText(int slotNumber)` | 获取指定 Slot 的悬浮提示文本。 |
| `ClearSlotTipTexts()` | 清空所有 SlotTipText。 |
| `SetSlotSelected(int slotNumber, bool selected)` | 设置指定 Slot 是否被选中。 |
| `GetSlotSelected(int slotNumber)` | 获取指定 Slot 是否被选中。 |
| `ClearSlotSelections()` | 清空所有选片状态。 |
| `GetSlotBounds(int slotNumber)` | 获取指定 Slot 在控件内的绘制矩形。 |
| `ClearSlots()` | 重置全部 Slot 状态、文字和选片状态。 |

### 事件

| 事件 | 参数 | 说明 |
| --- | --- | --- |
| `SlotClick` | `FoupSlotClickEventArgs` | 点击 Slot 时触发，参数包含 `SlotNumber`、`Button`、`Location`。 |
| `ChooseMapDataChanged` | `EventArgs` | 选片状态或 `ChooseMapData` 变化时触发。 |

### 基本示例

```csharp
var foupMap = new FoupMapControl();
foupMap.Location = new Point(32, 32);
foupMap.Size = new Size(180, 360);
foupMap.SlotCount = 25;
foupMap.ShowSlotNumbers = true;
foupMap.ShowSelectionCheckBoxes = true;
foupMap.ShowSlotText = true;
foupMap.ShowSlotTip = true;

foupMap.SetSlotState(1, FoupSlotState.Empty);
foupMap.SetSlotState(2, FoupSlotState.BeforeProcess);
foupMap.SetSlotState(3, FoupSlotState.Processing);
foupMap.SetSlotState(4, FoupSlotState.AfterProcess);
foupMap.SetSlotState(5, FoupSlotState.Abnormal);
foupMap.SetSlotColor(6, Color.Gold);
foupMap.SetSlotText(2, "S02");
foupMap.SetSlotTipText(2, "Slot 02 当前为制程前状态。");
foupMap.SetSlotSelected(25, true);

Controls.Add(foupMap);
```

### Slot 内字体示例

固定字体大小：

```csharp
foupMap.SlotTextFont = new Font("Times New Roman", 9f, FontStyle.Regular);
foupMap.AutoScaleSlotTextFont = false;
```

以 9pt 为基准，空间不足时自动缩小：

```csharp
foupMap.SlotTextFont = new Font("Times New Roman", 9f, FontStyle.Regular);
foupMap.AutoScaleSlotTextFont = true;
```

### 选片数据示例

```csharp
foupMap.ChooseMapData = "1000000000000000000000001";

bool slot1Selected = foupMap.GetSlotSelected(1);
bool slot25Selected = foupMap.GetSlotSelected(25);
string chooseMapData = foupMap.ChooseMapData;
```

### 点击事件示例

```csharp
foupMap.SlotClick += delegate(object sender, FoupSlotClickEventArgs e)
{
    int slotNumber = e.SlotNumber;
    FoupSlotState state = foupMap.GetSlotState(slotNumber);
    string slotText = foupMap.GetSlotText(slotNumber);
    string slotTipText = foupMap.GetSlotTipText(slotNumber);
};
```

## WaferControl

`WaferControl` 用于绘制单片 Wafer，通过颜色表达无料、制程前、制程中、制成结束四种状态。控件适合在设备腔体、机械手取放片点位、对位台等界面位置显示单片晶圆状态。

### 核心行为

- 控件绘制一个居中的圆形 Wafer。
- 使用抗锯齿和 45 度线性渐变，保留浅色高光与深色阴影质感。
- 控件宽高可自由设置，Wafer 会按可用区域自动取较小边居中绘制。
- `ContentPadding` 小于 0 时按 0 处理。
- `BorderWidth` 小于 1 时按 1 处理。
- 默认背景透明，Wafer 以外区域显示父容器背景。

### Wafer 状态

| 枚举值 | 默认颜色 | 含义 |
| --- | --- | --- |
| `WaferState.Empty` | White | 无料 |
| `WaferState.BeforeProcess` | RGB(55, 137, 255) | 制程前 / 待加工 |
| `WaferState.Processing` | RGB(132, 220, 170) | 制程中 |
| `WaferState.Completed` | Green | 制成结束 / 已完成 |

### 主要属性

| 属性 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `State` | `WaferState` | `Empty` | 当前 Wafer 状态。 |
| `ContentPadding` | `int` | `8` | 控件内容区域边距。 |
| `BorderWidth` | `int` | `2` | Wafer 外圈边框宽度。 |
| `EmptyWaferColor` | `Color` | White | 无料状态颜色。 |
| `BeforeProcessWaferColor` | `Color` | RGB(55, 137, 255) | 制程前状态颜色。 |
| `ProcessingWaferColor` | `Color` | RGB(132, 220, 170) | 制程中状态颜色。 |
| `CompletedWaferColor` | `Color` | Green | 制成结束状态颜色。 |
| `BorderColor` | `Color` | Gray | Wafer 外圈边框颜色。 |

### 基本示例

```csharp
var wafer = new WaferControl();
wafer.Location = new Point(32, 32);
wafer.Size = new Size(120, 120);
wafer.State = WaferState.Processing;
wafer.ContentPadding = 8;
wafer.BorderWidth = 2;

Controls.Add(wafer);
```

## ActionSensorButtonControl

`ActionSensorButtonControl` 是一个左侧带状态灯的 Button 控件，用于同时显示 PLC 动作 BOOL 状态和 0/1/2 个 IO Sensor 状态，适合气缸、夹爪、挡停、门锁、轴定位等设备动作点位。

控件不绑定固定业务颜色。动作状态、传感器状态、边框和阴影均通过属性配置，Demo 中的颜色只作为预览示例。

### 核心行为

- 按钮主体显示 `ButtonText`。
- 按钮底色通过 `CommandState` 和配置颜色表达 PLC 动作 BOOL。
- 左侧按 `SensorMode` 显示 0、1 或 2 个传感器状态灯。
- 状态灯固定上下排列；单灯时垂直居中。
- 状态灯形状、左边距、与文字距离和按钮圆角均可配置。
- 控件继承 `Control` 并复用标准 `Click` 事件，第一版不区分点击区域。
- 控件支持缩放绘制，小尺寸下文字使用省略和自动缩小避免明显重叠。

### 属性

| 属性 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `ButtonText` | `string` | `Action` | 顶部动作名称。 |
| `CommandState` | `bool` | `false` | PLC 动作 BOOL 状态。 |
| `SensorMode` | `SensorDisplayMode` | `Two` | 传感器显示模式：`None`、`One`、`Two`。 |
| `Sensor1State` / `Sensor2State` | `bool` | `false` | 两个传感器状态。 |
| `CommandOnBackColor` / `CommandOffBackColor` | `Color` | 示例色 | 动作 True / False 的主体背景色。 |
| `HoverBackColor` | `Color` | 示例色 | 鼠标悬浮且动作为 False 时的背景色。 |
| `PressedBackColor` | `Color` | 示例色 | 鼠标按下且动作为 False 时的背景色。 |
| `DefaultBack` | `Color` | 示例色 | `CommandOffBackColor` 的兼容别名，贴近 `AntdUI.Button` 命名。 |
| `BackHover` | `Color` | 示例色 | `HoverBackColor` 的兼容别名，贴近 `AntdUI.Button` 命名。 |
| `BackActive` | `Color` | 示例色 | `PressedBackColor` 的兼容别名，贴近 `AntdUI.Button` 命名。 |
| `CommandOnForeColor` / `CommandOffForeColor` | `Color` | `White` / `Black` | 动作 True / False 的主体文字色。 |
| `ForeHover` | `Color` | `RGB(35, 55, 75)` | 鼠标悬浮且动作为 False 时的文字色，贴近 `AntdUI.Button` 命名。 |
| `SensorOnColor` / `SensorOffColor` | `Color` | 示例色 | 传感器 True / False 的指示颜色。 |
| `SensorBorderColor` | `Color` | 示例色 | 传感器边框颜色。 |
| `BorderColor` | `Color` | 示例色 | 控件外框颜色。 |
| `CornerRadius` | `int` | `8` | 控件圆角半径。 |
| `Radius` | `int` | `8` | `CornerRadius` 的兼容别名，贴近 `AntdUI.Button` 命名。 |
| `SensorLeftPadding` | `int` | `10` | 状态灯距离按钮左边界的距离。 |
| `SensorTextSpacing` | `int` | `8` | 状态灯右侧到按钮文字区域的距离。 |
| `SensorShape` | `SensorIndicatorShape` | `Rectangle` | 传感器形状：`Circle`、`Rectangle`、`RoundedRectangle`。 |
| `Shadow` | `int` | `0` | 阴影大小，默认不绘制阴影。 |
| `ShadowColor` | `Color` | `Black` | 阴影颜色。 |
| `ShadowOffsetX` / `ShadowOffsetY` | `int` | `0` / `1` | 阴影偏移。 |
| `ShadowOpacity` | `float` | `0.18` | 阴影透明度，范围为 0 到 1。 |

### 基本示例

```csharp
var actionButton = new ActionSensorButtonControl();
actionButton.Location = new Point(32, 32);
actionButton.Size = new Size(180, 58);
actionButton.ButtonText = "顶升气缸";
actionButton.CommandState = plcLiftCommand;
actionButton.SensorMode = SensorDisplayMode.Two;
actionButton.Sensor1State = ioLiftUpSensor;
actionButton.Sensor2State = ioLiftDownSensor;

actionButton.CommandOnBackColor = Color.FromArgb(226, 64, 64);      // CommandState = true
actionButton.DefaultBack = Color.FromArgb(213, 229, 248);           // 默认底色
actionButton.BackHover = Color.FromArgb(232, 241, 252);              // 鼠标悬浮
actionButton.BackActive = Color.FromArgb(32, 104, 184);             // 鼠标按下 / CommandState = true
actionButton.CommandOnForeColor = Color.White;
actionButton.CommandOffForeColor = Color.Black;
actionButton.ForeHover = Color.FromArgb(35, 55, 75);
actionButton.SensorOnColor = Color.FromArgb(40, 112, 210);
actionButton.SensorOffColor = Color.White;
actionButton.SensorBorderColor = Color.FromArgb(40, 112, 210);
actionButton.Radius = 8;
actionButton.SensorShape = SensorIndicatorShape.Rectangle;
actionButton.SensorLeftPadding = 10;
actionButton.SensorTextSpacing = 8;
actionButton.Shadow = 4;
actionButton.ShadowOffsetY = 1;
actionButton.ShadowOpacity = 0.18f;

actionButton.Click += delegate
{
    // 在业务代码中下发 PLC 动作或打开操作确认。
};

Controls.Add(actionButton);
```

### 单传感器示例

```csharp
var axisButton = new ActionSensorButtonControl();
axisButton.ButtonText = "X 轴定位";
axisButton.SensorMode = SensorDisplayMode.One;
axisButton.SensorShape = SensorIndicatorShape.RoundedRectangle;
```

## FourColorLightControl

`FourColorLightControl` 用于绘制竖向四色灯，从上到下依次为红、黄、绿、蓝四个相连灯段。控件适合设备运行、等待、报警、人工介入等状态提示。

### 核心行为

- 每个灯段通过独立 `bool` 属性控制亮暗。
- `true` 显示亮色，`false` 显示暗色。
- 默认保持高度:宽度为 `4:1`。
- 默认四段相连，`LightGap = 0`。
- 支持横向细纹，模拟磨砂或棱纹塑料效果。
- 支持配置每个灯段的亮色、暗色、阴影色和高光色。

### 属性

| 属性 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `RedLightOn` | `bool` | `false` | 红灯是否点亮。 |
| `YellowLightOn` | `bool` | `false` | 黄灯是否点亮。 |
| `GreenLightOn` | `bool` | `false` | 绿灯是否点亮。 |
| `BlueLightOn` | `bool` | `false` | 蓝灯是否点亮。 |
| `MaintainAspectRatio` | `bool` | `true` | 调整大小时保持高度:宽度为 `4:1`。 |
| `LightGap` | `int` | `0` | 相邻灯段间距，单位为像素。 |
| `RedOnColor` / `RedOffColor` | `Color` | 红色亮色 / 暗色 | 红灯点亮和熄灭颜色。 |
| `YellowOnColor` / `YellowOffColor` | `Color` | 黄色亮色 / 暗色 | 黄灯点亮和熄灭颜色。 |
| `GreenOnColor` / `GreenOffColor` | `Color` | 绿色亮色 / 暗色 | 绿灯点亮和熄灭颜色。 |
| `BlueOnColor` / `BlueOffColor` | `Color` | 蓝色亮色 / 暗色 | 蓝灯点亮和熄灭颜色。 |
| `ShadowColor` | `Color` | 半透明黑色 | 灯段暗部阴影颜色。 |
| `HighlightColor` | `Color` | 半透明白色 | 灯段中间柔光颜色。 |
| `ShowFrostedLines` | `bool` | `true` | 是否显示横向磨砂细纹。 |
| `FrostedLineSpacing` | `int` | `3` | 横向磨砂细纹间距，单位为像素。 |

### 方法

| 方法 | 说明 |
| --- | --- |
| `SetLightStates(bool redOn, bool yellowOn, bool greenOn, bool blueOn)` | 一次性设置红、黄、绿、蓝四个灯段状态。 |

### 基本示例

```csharp
var fourColorLight = new FourColorLightControl();
fourColorLight.Location = new Point(32, 32);
fourColorLight.Size = new Size(80, 320);
fourColorLight.RedLightOn = false;
fourColorLight.YellowLightOn = false;
fourColorLight.GreenLightOn = true;
fourColorLight.BlueLightOn = false;
fourColorLight.ShowFrostedLines = true;

Controls.Add(fourColorLight);
```

### 状态切换示例

```csharp
// 运行中：绿灯亮
fourColorLight.SetLightStates(false, false, true, false);

// 报警：红灯和黄灯亮
fourColorLight.SetLightStates(true, true, false, false);

// 全部关闭
fourColorLight.SetLightStates(false, false, false, false);
```

### 自定义颜色示例

```csharp
fourColorLight.RedOnColor = Color.FromArgb(255, 70, 70);
fourColorLight.RedOffColor = Color.FromArgb(80, 24, 24);
fourColorLight.LightGap = 2;
fourColorLight.FrostedLineSpacing = 4;
```

## RobotTransferControl

`RobotTransferControl` 用于绘制双叉机械手的旋转、伸出、缩回和取放片动画。控件适合在半导体设备界面中展示 Robot / Transfer 模块的动作状态。

### 核心行为

- 控件绘制机械手底座、两组 ARM1 / ARM2、叉臂和 wafer。
- `Start` 只在底座角度到位、两组叉臂已缩回且无动作运行时接受新动作。
- `RobotTransferAction.None` 只旋转底座，不触发 `ActionCompleted`。
- `RobotTransferAction.Get` 会先旋转到底座目标角度，再伸出指定叉臂，显示 wafer，然后缩回。
- `RobotTransferAction.Put` 会先旋转到底座目标角度，再带 wafer 伸出指定叉臂，放片后隐藏 wafer，然后缩回。
- `Extend` / `Retract` 可手动控制指定叉臂伸出或缩回。
- 默认背景透明，跟随父容器背景。
- 控件根据当前宽高和固定参考范围自动缩放绘制比例；修改 `PushDistance` 只改变叉臂行程，不改变底座、叉子和晶圆的绘制尺寸。参考范围沿用默认行程 `138`，行程过大时超出控件边界的部分会被裁切，不会自动缩小机器人。

### 枚举

| 枚举值 | 说明 |
| --- | --- |
| `RobotFork.Fork1` | 第一组叉臂。 |
| `RobotFork.Fork2` | 第二组叉臂。 |
| `RobotTransferAction.None` | 仅旋转底座。 |
| `RobotTransferAction.Get` | 取片动作。 |
| `RobotTransferAction.Put` | 放片动作。 |

### 属性

| 属性 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `BaseAngle` | `double` | `0` | 机械手底座当前角度，单位为度。 |
| `TargetBaseAngle` | `double` | `0` | 机械手底座目标角度，单位为度。 |
| `IsReady` | `bool` | `true` | 机械手是否已空闲、定位完成，并可开始新的取放动作。 |
| `IsBusy` | `bool` | `false` | 机械手是否正在旋转或移动叉臂。 |
| `PushDistance` | `double` | `138` | 两组叉臂共用的伸出行程，使用控件内部模型单位；小于 `0` 时按 `0` 处理，不影响整体缩放。 |
| `ForkMoveSpeed` | `double` | `0.82` | 叉臂伸出和缩回速度；小于 `0.01` 时按 `0.01` 处理。 |
| `BaseRotateSpeed` | `double` | `120` | 底座旋转速度，单位为度/秒；小于 `1` 时按 `1` 处理。 |
| `RobotScale` | `double` | 自动计算 | 根据控件尺寸和固定参考范围计算，不随 `PushDistance` 改变。 |

### 方法

| 方法 | 说明 |
| --- | --- |
| `Start(RobotFork fork, double angle, RobotTransferAction action)` | 启动一次旋转或取放片动作；接受动作时返回 `true`。 |
| `Extend(RobotFork fork)` | 手动伸出指定叉臂；接受动作时返回 `true`。 |
| `Retract(RobotFork fork)` | 手动缩回指定叉臂；接受动作时返回 `true`。 |

### 事件

| 事件 | 参数 | 说明 |
| --- | --- | --- |
| `ActionCompleted` | `RobotTransferActionCompletedEventArgs` | `Get` 或 `Put` 动作缩回完成后触发，参数包含 `Fork`、`Action` 和 `BaseAngle`。 |

### 基本示例

```csharp
var robot = new RobotTransferControl();
robot.Location = new Point(32, 32);
robot.Size = new Size(420, 420);
robot.BackColor = Color.Transparent;
robot.BaseRotateSpeed = 120.0;
robot.ForkMoveSpeed = 0.82;
robot.ActionCompleted += delegate(object sender, RobotTransferActionCompletedEventArgs e)
{
    // e.Fork、e.Action、e.BaseAngle
};

Controls.Add(robot);

robot.Start(RobotFork.Fork1, 90.0, RobotTransferAction.Get);
```

## BathLineControl

`BathLineControl` 绘制内槽、可选外槽、内槽液位和液位传感器，只负责显示。槽名称居中显示在槽体上方，药液名称以 `ChemicalColor` 为底色的色块标签居中显示在槽体下方；内槽液体可按静电容传感器分档填充，或按 N2 模拟量连续填充。

### 文字属性

| 属性 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `BathText` | `string` | 空字符串 | 槽名称，居中显示在槽体上方，单行显示，过长时显示省略号。 |
| `BathForeColor` | `Color` | `Black` | 槽名称文字颜色。 |
| `BathFont` | `Font` | 沿用控件 `Font` | 独立设置槽名称字体、字号和样式。 |
| `ChemicalText` | `string` | 空字符串 | 药液名称，以色块标签居中显示在槽体下方，单行显示，过长时显示省略号。 |
| `ChemicalColor` | `Color` | `LightSkyBlue` | 药液种类颜色：药液标签底色，以及 `LevelSource` 为 `Sensor` / `Analog` 时的液体颜色。设为 `Transparent` 时不绘制色块和液体。 |
| `ChemicalForeColor` | `Color` | `Empty`（自动） | 药液名称文字颜色。为空时按 `ChemicalColor` 亮度自动选择黑色或白色。 |
| `ChemicalFont` | `Font` | 沿用控件 `Font` | 独立设置药液名称字体、字号和样式。 |

槽体上方和下方只在对应文字非空时预留高度，两段文字都为空时槽体占满高度。药液标签在三种液位来源下都显示，即使没有液位数据或槽内为空，也能靠颜色直接识别药液种类。

### 液位来源

| 属性 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `LevelSource` | `BathLevelSource` | `None` | `None`：不绘制液体；`Sensor`：按内槽静电容传感器分档填充；`Analog`：按 N2 模拟量连续填充，并显示液位值。 |
| `SensorLevelLL` / `SensorLevelL` / `SensorLevelH` / `SensorLevelHH` | `float` | `10` / `30` / `80` / `95` | 内槽 LL / L / H / HH 传感器的安装高度，占内槽高度的百分比（0~100），超出范围抛出 `ArgumentOutOfRangeException`。仅 `Sensor` 模式使用。 |

`Sensor` 模式下液面画到亮着的最高内槽传感器对应的高度，全部熄灭时为空槽。传感器组合异常时（例如 HH 亮、L 灭）仍按最高亮灯绘制，控件不做判断。外槽传感器不影响内槽液体。

### N2 液位属性（`LevelSource = Analog`）

| 属性 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `LevelTextFormat` | `string` | `"{0:0}"` | 液位值文字的格式，`{0}` 为 PLC 原值 `LevelValue`，例如 `"{0:0} Pa"`。设为空字符串时不显示文字；格式无效时抛出 `ArgumentException`。 |
| `LevelForeColor` | `Color` | `Black` | 液位值文字颜色。 |
| `LevelFont` | `Font` | 沿用控件 `Font` | 液位值文字字体。 |
| `LevelValue` | `float` | `0` | PLC 给出的内槽模拟量原始值（counts、mm 等，单位与 `LevelMax` 一致）。原值保存，不做修改；`NaN` 按 0 处理。 |
| `LevelMax` | `float` | `100` | 内槽满液时对应的 PLC 值。渲染比例 = `LevelDisplayValue / LevelMax`，渲染高度 = 比例 × 内槽高度。必须为大于 0 的有限值，否则抛出 `ArgumentOutOfRangeException`。 |
| `LevelDisplayStep` | `float` | `50` | 显示取整步长，例如 `50` 时 1940 显示为 1950，`100` 时 1940 显示为 1900、770 显示为 800。设为 `0` 表示不取整。 |
| `LevelDisplayHysteresis` | `float` | `15` | 显示滞回。原始值偏离当前显示值达到 `步长/2 + 滞回` 才切换档位，避免液位停在取整边界时来回跳。建议不超过步长的一半，例如步长 50 配滞回 15。 |
| `LevelDisplayValue` | `float` | 只读 | 取整和滞回后实际渲染的值。 |
| `LevelRatio` | `float` | 只读 | 当前 `LevelSource` 下实际渲染的比例，范围 0~1。`Analog` 时显示值超过 `LevelMax` 按满液绘制，液体不会溢出到外槽，小于 0 按空槽绘制；`None` 时为 0。 |

液位值文字居中显示在液体中，液位过低时显示在液面上方。文字显示 PLC 原值，液面高度使用取整和滞回后的 `LevelDisplayValue`；取整和滞回只影响液面高度，液面高度和文字都不变时不重绘。建议数据波动先在 PLC 侧做移动平均，控件再用取整和滞回让静止液面保持不动。

只有内槽绘制液体，外槽仅通过传感器指示。PLC 通讯线程更新 `LevelValue` 时需通过 `Control.Invoke` / `BeginInvoke` 切换到 UI 线程。

### 液位传感器属性

| 属性 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `InnerSensorVisible` / `OuterSensorVisible` | `bool` | `true` | 是否显示内槽 / 外槽传感器列；外槽列仅在 `OuterBathEnabled` 时显示。 |
| `InnerLLSensor` … `OuterHHSensor` | `bool` | `false` | 内槽、外槽各 LL / L / H / HH 四个传感器状态。 |
| `SensorPanelWidth` | `int` | `92` | 右侧传感器面板的最大宽度（像素）。控件较窄时按比例压缩，最多占内容宽度的一半；设为 `0` 隐藏面板。 |
| `SensorOnColor` | `Color` | `LimeGreen` | 传感器 ON 时的指示灯颜色。 |
| `SensorOffColor` | `Color` | `DimGray` | 传感器 OFF 时的指示灯颜色。 |

修改属性后自动重绘。文字设为 `null` 按空字符串处理；字体设为 `null` 或在设计器中重置后恢复沿用控件 `Font`。槽名称、药液名称和液位值字体互不影响，传感器标签仍使用控件 `Font`。

### 基本示例

```csharp
var bath = new BathLineControl
{
    Size = new Size(560, 340),
    BathText = "清洗槽 01",
    BathForeColor = Color.Black,
    BathFont = new Font("微软雅黑", 18F, FontStyle.Bold),
    ChemicalText = "H2SO4",
    ChemicalFont = new Font("Arial", 12F, FontStyle.Regular),
    ChemicalColor = Color.Gold,               // 药液标签底色和液体颜色
    LevelSource = BathLevelSource.Analog,     // 只有静电容传感器时用 BathLevelSource.Sensor
    LevelTextFormat = "{0:0} Pa",
    LevelMax = 4000F,   // 内槽满液时 PLC 的读数
    LevelValue = 2600F  // 当前 PLC 读数，渲染为 2600 / 4000 = 65%
};
Controls.Add(bath);

// PLC 通讯线程中更新液位（直接传 PLC 原始值）
bath.BeginInvoke((MethodInvoker)delegate { bath.LevelValue = plcLevelRaw; });
```

Demo 的 BathLine 页面支持实时编辑槽名称和药液名称、分别选择字体和文字颜色，并调整液位来源（None / Sensor / Analog）、液位值、LevelMax、取整步长和滞回、液位文字格式、液体颜色、槽体和传感器状态。

## PipeControl

`PipeControl` 绘制一段管路，多个控件在设计器中摆放拼接成管路图。控件只显示属性值，不识别相邻控件，也不推算流向；介质和流动状态由程序按设备状态写入。

### 拼接约定

- 管道中心线固定在控件中心，开口延伸到控件边缘。相邻控件**边贴边、中心线对齐、`PipeWidth` 相同**即可无缝拼接。
- `PipeWidth` 和控件尺寸建议取偶数（默认管径 `12`、厚度 `24`），避免取整造成 1 像素偏差。
- 控件背景默认透明，但 WinForms 的透明只显示父容器，不显示被压住的兄弟控件，因此控件之间不要重叠。`BathLineControl` 的槽壁距控件边缘有空白，需要接到槽壁时，可让管路置于上层并只盖住这段空白。

### 属性

| 分类 | 属性 | 默认值 | 说明 |
| --- | --- | --- | --- |
| 形状 | `ConnectLeft` / `ConnectTop` / `ConnectRight` / `ConnectBottom` | 左右为 `true` | 四侧开口。两对边为直管，两相邻边为弯头，三边为三通，四边为四通，一边为封头。全部关闭时运行时不绘制，设计器中显示占位框。 |
| 形状 | `Crossover` | `false` | 跨越模式：水平管与竖管交叉但不连通。开启后忽略四个开口属性，水平管使用主属性，竖管使用 `Cross` 开头的属性。宽和高建议不小于 `PipeWidth × 3.3 + 4`。 |
| 形状 | `CrossoverTop` | `Vertical` | 在上方拱起的管：`Vertical` 为竖管，`Horizontal` 为水平管。 |
| 外观 | `PipeWidth` | `12` | 管径，限制在 `2` 到 `64` 像素，每个控件单独设置。绘制时不超过控件厚度；弯头、三通、四通和跨越不超过宽和高中的较小值。 |
| 外观 | `OutlineColor` / `EmptyColor` / `MediumColor` | 深灰 / 浅灰 / 蓝 | 管壁、无介质、有介质的颜色。 |
| 介质 | `HasMedium` / `IsFlowing` | `false` | 是否有介质、是否流动。两者都为 `true` 时显示流动动画。 |
| 介质 | `FlowInlet` | `Left` | 流入口，图案从此处流向其他开口；该开口未启用时不显示动画。跨越模式下只认 `Left` / `Right`。 |
| 跨越竖管 | `CrossMediumColor` / `CrossHasMedium` / `CrossIsFlowing` / `CrossFlowInlet` | 蓝 / `false` / `false` / `Top` | 跨越模式下竖管的对应设置，流入口只认 `Top` / `Bottom`。 |
| 流动动画 | `FlowStyle` | `Dash` | `None` 不显示，`Dash` 流动虚线，`Arrow` 箭头。 |
| 流动动画 | `FlowSpeed` | `30` | 像素/秒，限制在 `1` 到 `1000`。 |
| 流动动画 | `FlowColor` | `White` | 图案颜色，以 80% 不透明度绘制。 |

所有管路与阀件共用一个 UI 线程 Timer，只刷新可见且正在流动的控件，没有流动控件时停止；设计器中不启动动画。图案按控件在父容器中的位置计算，同一直线上同向流动的相邻控件首尾连续。

## ValveControl

`ValveControl` 绘制两通阀或三通阀，以颜色显示 ON / OFF，两侧接管与 `PipeControl` 使用相同的拼接约定。

推荐尺寸（`PipeWidth = 12`）：两通水平 `64 × 56`，两通垂直 `88 × 56`，三通 `72 × 72`。切换阀类型或方向不会改变控件尺寸；加大管径时应相应加大控件，否则位号可能被裁剪。

| 分类 | 属性 / 事件 | 默认值 | 说明 |
| --- | --- | --- | --- |
| 阀 | `ValveType` | `TwoWay` | `TwoWay` 两通，`ThreeWay` 三通。 |
| 阀 | `Orientation` | `Horizontal` | 两通阀方向，三通阀忽略。 |
| 阀 | `InletSide` | `Left` | 两通阀上游侧，OFF 时只有该侧接管显示介质。与方向不匹配时按 `Left` / `Top` 处理。 |
| 阀 | `CommonPort` / `OffPort` / `OnPort` | `Left` / `Right` / `Bottom` | 三通阀公共口、OFF 时导通口、ON 时导通口。未导通口画成空心。三者必须互不相同，否则显示红叉；可用只读属性 `IsPortConfigurationValid` 检查。 |
| 阀 | `IsOn` | `false` | 阀状态，由程序按设备回写设置。 |
| 阀 | `Clickable` | `true` | 是否响应点击并显示手形光标。 |
| 阀 | `ValveClick` | — | 点击阀件时触发，**不会自动改变 `IsOn`**。 |
| 外观 | `OnColor` / `OffColor` / `BodyOutlineColor` | 绿 / 灰 / 深灰 | 阀体颜色与轮廓颜色。 |
| 外观 | `ValveText` | 空字符串 | 位号，颜色和字体使用控件自带的 `ForeColor` / `Font`。 |
| 接管 | `PipeWidth` / `OutlineColor` / `EmptyColor` / `MediumColor` | 同 `PipeControl` | 接管外观，`PipeWidth` 应与相邻管路一致。 |
| 接管 | `HasMedium` / `IsFlowing` | `false` | 上游是否有介质、是否流动；只有导通时显示流动动画。 |
| 流动动画 | `FlowStyle` / `FlowSpeed` / `FlowColor` | 同 `PipeControl` | 同 `PipeControl`。 |

### 使用实例

```csharp
// 点击只发送请求，不直接改变显示状态。
valve.ValveClick += delegate { RequestValveToggle("V-01"); };

// 收到设备状态后在 UI 线程更新显示。
private void UpdateDiwLine(bool isOpen)
{
    valve.IsOn = isOpen;
    downstreamPipe.HasMedium = isOpen;
    downstreamPipe.IsFlowing = isOpen;
}
```

DEMO 的“管路与阀件控件”页展示槽体周围的完整管路和全部管件；“管路示意图”页提供九组可直接参考的布局：歧管分配、过滤器旁路、药液切换、三通阀切换、排液汇集、交叉管排、循环回路、管径与动画样式、多槽供液与排液。汇流处的三通只有一个 `FlowInlet`，需由程序按实际来流方向设置。

## 自动化验证

在 `SemiEquip.UI.WinForms` 目录执行：

```powershell
dotnet build SemiEquip.UI.WinForms.sln -c Release
.\tests\SemiEquip.UI.WinForms.Tests\bin\Release\net40\SemiEquip.UI.WinForms.Tests.exe
```

当前验证覆盖 `FoupMapControl` 的运行时 `SlotCount` 调整、只读 Slots、`ChooseMapData`、`SlotText` 与 `SlotTipText` 等核心行为；覆盖 `WaferControl` 的基础属性、状态颜色和绘制路径；覆盖 `ActionSensorButtonControl` 的基础属性、颜色配置和绘制路径；覆盖 `RobotTransferControl` 的基础属性、动作入口和绘制路径；覆盖 `PipeControl` 与 `ValveControl` 的默认值、设计器序列化、形状绘制、拼接接缝、流动图案连续性、点击事件和动画登记；`FourColorLightControl` 通过解决方案构建覆盖编译验证。
