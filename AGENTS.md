# Repository Rules

## WinForms DEMO UI 与逻辑分离

- DEMO 项目使用 `net48`，以适配当前 Visual Studio 设计器；控件库与兼容性测试继续使用 `net40`。不得为修复 DEMO 设计器而提高控件库的最低运行框架要求。DEMO 构建输出目录为 `bin/<配置>/net48`，验证时不要误用旧的 `net40` 输出。
- `samples/SemiEquip.UI.WinForms.Demo` 中的每个 `Form` 或 `UserControl` 必须使用 partial class，并按 `Xxx.cs` 与 `Xxx.Designer.cs` 成对组织。
- `Xxx.Designer.cs` 只负责 UI：控件字段、`InitializeComponent()`、控件创建、布局、尺寸、颜色、字体、默认显示属性，以及事件订阅。
- `InitializeComponent()` 必须使用传统 WinForms 拖拽设计器生成的写法：所有可视控件声明为字段，先用显式类型和无初始化器的 `new` 创建控件，再逐条写 `this.control.Property = value;`，最后通过 `Controls.Add` / `AddRange` 组织实际控件树。类型使用完整命名空间，设置 `Name`，成对使用 `SuspendLayout` / `ResumeLayout`，需要时使用 `BeginInit` / `EndInit`。
- Designer 中禁止控件工厂/辅助创建方法、局部控件变量、对象初始化器、隐式类型、循环、条件分支、lambda、匿名委托、运行时属性计算和业务逻辑。重复控件必须显式展开；初始属性使用确定的设计值。禁止用空 `InitializeComponent()` 加构造函数调用 `BuildUi()` 的方式规避解析错误，这会导致设计页空白。
- `WireEvents()` 及全部事件订阅、处理函数放在 `Xxx.cs`；Designer 中不保留 `WireEvents()`。若由 Visual Studio 自动生成命名事件订阅，可以保留该订阅语句，但处理实现必须在 `Xxx.cs`。不得在 Designer 中修改运行状态、执行业务流程、启动定时器或打开对话框。
- `Xxx.cs` 只负责运行逻辑：构造函数、构造后的运行时初始化、事件处理、状态切换、数据处理、控件行为和资源释放。构造函数必须依次调用 `InitializeComponent()`、`WireEvents()`，再执行依赖控件的运行时初始化逻辑；定时器、数据加载等运行逻辑必须避开设计时环境。
- 可视控件字段放在 `Xxx.Designer.cs`；纯运行状态字段放在 `Xxx.cs`。
- DEMO 示例控件直接放在所属页面上，不使用 `Panel`、`TableLayoutPanel` 或 `FlowLayoutPanel` 包裹或限制测试尺寸。每个示例显式设置独立的 `Location`、`Size`、`Dock = None`、`AutoSize = false` 和左上锚定；页面改变大小时不得自动拉伸示例。属性操作区可以保留固定位置和尺寸的 `GroupBox`，主窗体的导航/页面承载容器不受此限制。允许页面滚动，不在运行逻辑中覆盖用户在 Designer 设置的示例大小（用户主动触发尺寸测试操作除外）。
- 图片、图标、本地化文本等设计资源放在对应 `.resx` 中，不把大段资源数据写入代码。
- 修改 DEMO 时保持上述边界；不要把为了省事而新增的布局代码或匿名事件实现重新写回普通文件或 Designer 的错误一侧。
- 编译通过和运行时构造成功不能证明 Visual Studio 设计器可加载。验证必须检查 Designer 的 CodeDOM 兼容结构；没有实际打开 Visual Studio 验证时，交付说明必须明确这一限制，不得把仍存在的源码解析错误直接归因于缓存。
