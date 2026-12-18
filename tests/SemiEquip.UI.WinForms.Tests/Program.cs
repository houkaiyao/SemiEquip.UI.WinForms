using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using SemiEquip.UI.WinForms.Controls;

namespace SemiEquip.UI.WinForms.Tests
{
    internal static partial class Program
    {
        private static int _passedCount;

        [STAThread]
        private static int Main()
        {
            try
            {
                Run("LoadPort 状态事件与缩放绘制", TestLoadPortControl);
                Run("LoadPort 工位标注与可视属性", TestLoadPortTextVisibility);
                Run("LoadPort 整体渲染角度", TestLoadPortRotation);
                Run("LoadPort 紧凑布局、内边距和绘图边界", TestLoadPortRenderBounds);
                Run("BathLineControl basic API and drawing", TestBathLineControl);
                Run("RobotTransfer basic API and drawing", TestRobotTransferControl);
                Run("RobotTransfer 行程与整体缩放独立", TestRobotPushDistanceScale);
                Run("FoupMap 创建前可设置 SlotCount", TestInitialSlotCount);
                Run("FoupMap 创建后可设置 SlotCount", TestRuntimeSlotCount);
                Run("FoupMap Slots 为只读集合", TestReadOnlySlots);
                Run("FoupMap ChooseMapData 映射", TestChooseMapData);
                Run("FoupMap SlotText 与 SlotTipText", TestSlotTextData);
                Run("FoupMap 制程中状态与颜色", TestFoupMapProcessingState);
                Run("FoupMap 小尺寸勾选框绘制", TestFoupMapCompactSelectionCheckBox);
                Run("Wafer 基础属性与绘制", TestWaferControl);
                Run("ActionSensorButton 基础属性与绘制", TestActionSensorButton);
                RunPipeValveTests();

                Console.WriteLine("全部验证通过，共 {0} 项。", _passedCount);
                return 0;
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine("验证失败：{0}", exception);
                return 1;
            }
        }

        private static void TestLoadPortControl()
        {
            using (LoadPortControl control = new LoadPortControl())
            {
                AssertEqual(LoadPortState.Empty, control.State, "默认 LoadPort 状态");
                int changes = 0;
                control.StateChanged += delegate { changes++; };
                control.State = LoadPortState.Placed;
                control.State = LoadPortState.Placed;
                control.State = LoadPortState.Loaded;
                AssertEqual(2, changes, "仅实际状态变化触发事件");
                control.IsAlarm = true;
                AssertEqual(LoadPortState.Loaded, control.State, "报警保留已加载状态");
                AssertEqual("已加载", control.StateText, "中文状态");
                AssertThrows<System.ComponentModel.InvalidEnumArgumentException>(delegate { control.State = (LoadPortState)99; });
                AssertEqual(LoadPortState.Loaded, control.State, "非法状态不得覆盖有效状态");
                control.CarrierId = null;
                control.PortName = null;
                AssertEqual(string.Empty, control.CarrierId, "空载具编号");
                AssertEqual(string.Empty, control.PortName, "空工位名");
                control.PortName = "LP1";
                control.CarrierId = "FOUP-0024";
                Size[] sizes = { new Size(70, 75), new Size(140, 150), new Size(280, 300), new Size(640, 420), new Size(320, 700) };
                foreach (Size size in sizes)
                {
                    control.Size = size;
                    using (Bitmap bitmap = new Bitmap(size.Width, size.Height))
                    {
                        foreach (LoadPortState state in Enum.GetValues(typeof(LoadPortState)))
                        {
                            control.State = state;
                            control.IsAlarm = false;
                            control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, size));
                            control.IsAlarm = true;
                            control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, size));
                        }
                    }
                }
                control.Size = new Size(280, 300);
                control.ShowStateText = false;
                using (Bitmap empty = new Bitmap(280, 300))
                using (Bitmap loaded = new Bitmap(280, 300))
                {
                    control.State = LoadPortState.Empty;
                    control.DrawToBitmap(empty, new Rectangle(Point.Empty, empty.Size));
                    control.State = LoadPortState.Loaded;
                    control.DrawToBitmap(loaded, new Rectangle(Point.Empty, loaded.Size));
                    // Compare the fixed plate edge using the compact model-to-client mapping.
                    Rectangle bottomEdge = LoadPortClientRegion(control, new RectangleF(30, 239, 220, 10));
                    for (int y = bottomEdge.Top; y < bottomEdge.Bottom; y++)
                        for (int x = bottomEdge.Left; x < bottomEdge.Right; x++)
                            AssertEqual(empty.GetPixel(x, y), loaded.GetPixel(x, y), "LP 底座在不同状态下保持固定");
                }
            }
        }

        private static void TestLoadPortTextVisibility()
        {
            using (LoadPortControl control = new LoadPortControl())
            {
                control.BackColor = Color.White;
                AssertEqual("LP1", control.FoupText, "默认工位标注");
                control.PortName = "LP2";
                AssertEqual("LP2", control.FoupText, "兼容属性不添加 FOUP 前缀");
                control.FoupText = "LP3";
                AssertEqual("LP3", control.PortName, "兼容属性读取当前工位标注");
                AssertTrue(control.ShowFoupText && control.ShowStateText, "名称和状态默认可视");
                control.FoupText = null;
                AssertEqual(string.Empty, control.FoupText, "空名称");
                control.FoupText = "LP2";
                control.CarrierId = "THIS-ID-MUST-NOT-BE-DRAWN";
                var properties = System.ComponentModel.TypeDescriptor.GetProperties(control);
                AssertTrue(properties["FoupText"].IsBrowsable && properties["ShowFoupText"].IsBrowsable
                    && properties["ShowStateText"].IsBrowsable && properties["RotationAngle"].IsBrowsable,
                    "新增属性须可在设计器编辑");
                AssertTrue(!properties["PortName"].IsBrowsable && !properties["CarrierId"].IsBrowsable
                    && !properties["IsAlarm"].IsBrowsable, "兼容数据不再出现在属性窗口");
                foreach (LoadPortState state in Enum.GetValues(typeof(LoadPortState)))
                {
                    control.State = state;
                    control.ShowFoupText = true;
                    control.ShowStateText = true;
                    using (Bitmap visible = RenderLoadPort(control))
                    {
                        control.CarrierId = "ANOTHER-HIDDEN-ID";
                        control.IsAlarm = true;
                        using (Bitmap compatibilityData = RenderLoadPort(control))
                            AssertOnlyRegionChanges(visible, compatibilityData, Rectangle.Empty, "编号和报警不再参与绘制", false);
                        control.IsAlarm = false;
                        control.ShowFoupText = false;
                        using (Bitmap hiddenName = RenderLoadPort(control))
                            AssertOnlyRegionChanges(visible, hiddenName,
                                LoadPortClientRegion(control, new RectangleF(74, state == LoadPortState.Loaded ? 141 : 181, 132, 25)), "名称可视开关");
                        control.ShowFoupText = true;
                        control.ShowStateText = false;
                        using (Bitmap hiddenState = RenderLoadPort(control))
                        {
                            AssertOnlyRegionChanges(visible, hiddenState, new Rectangle(Point.Empty, control.Size), "隐藏状态同时释放布局空间");
                        }
                    }
                    AssertEqual(state, control.State, "隐藏文字不改变状态");
                    AssertEqual("LP2", control.FoupText, "隐藏文字保留内容");
                }
                control.IsAlarm = true;
                control.ShowFoupText = false;
                control.ShowStateText = false;
                using (Bitmap alarm = RenderLoadPort(control))
                {
                    control.IsAlarm = false;
                    using (Bitmap noAlarm = RenderLoadPort(control))
                        AssertOnlyRegionChanges(alarm, noAlarm, Rectangle.Empty, "不再标注报警", false);
                }
            }
        }

        private static void TestLoadPortRotation()
        {
            using (LoadPortControl control = new LoadPortControl())
            {
                control.BackColor = Color.White;
                control.Size = new Size(600, 600);
                AssertEqual(0f, control.RotationAngle, "默认角度");
                control.RotationAngle = -90;
                AssertEqual(270f, control.RotationAngle, "负角度归一化");
                control.RotationAngle = 450;
                AssertEqual(90f, control.RotationAngle, "超过一周归一化");
                control.RotationAngle = 360;
                AssertEqual(0f, control.RotationAngle, "整周归零");
                AssertThrows<ArgumentOutOfRangeException>(delegate { control.RotationAngle = float.NaN; });
                AssertThrows<ArgumentOutOfRangeException>(delegate { control.RotationAngle = float.PositiveInfinity; });
                AssertThrows<ArgumentOutOfRangeException>(delegate { control.RotationAngle = float.NegativeInfinity; });
                AssertEqual(0f, control.RotationAngle, "非法角度不覆盖当前角度");
                control.RotationAngle = -float.Epsilon;
                AssertTrue(control.RotationAngle >= 0 && control.RotationAngle < 360, "极小负角度归一化不能变成 360");
                foreach (float angle in new[] { 0f, 45f, 90f, 135f, 180f, 270f, 359.5f })
                {
                    control.RotationAngle = angle;
                    using (Bitmap bitmap = RenderLoadPort(control))
                    {
                        double radians = angle * Math.PI / 180;
                        double c = Math.Cos(radians), s = Math.Sin(radians);
                        double scale = Math.Min(596 / (222 * Math.Abs(c) + 213 * Math.Abs(s)),
                            596 / (222 * Math.Abs(s) + 213 * Math.Abs(c)));
                        // Center of the fixed equipment interface (140, 72), rotated clockwise.
                        int x = (int)Math.Round(300 + 101.5 * s * scale);
                        int y = (int)Math.Round(300 - 101.5 * c * scale);
                        AssertEqual(Color.FromArgb(108, 124, 140).ToArgb(), bitmap.GetPixel(x, y).ToArgb(), "接口随整体顺时针旋转");
                        AssertSolidRegion(bitmap, new Rectangle(0, 0, 600, 1), Color.White, "旋转后上边界不裁切");
                        AssertSolidRegion(bitmap, new Rectangle(0, 599, 600, 1), Color.White, "旋转后下边界不裁切");
                    }
                    AssertEqual(new Size(600, 600), control.Size, "渲染角度不改变控件大小");
                    AssertEqual(LoadPortState.Empty, control.State, "渲染角度不改变状态");
                }
            }
        }

        private static Rectangle LoadPortClientRegion(LoadPortControl control, RectangleF modelRegion)
        {
            // Test mapping at zero degrees. Model outline: (29,67)-(251,249/280).
            float modelHeight = control.ShowStateText ? 213 : 182;
            float scale = Math.Min((control.Width - 2f * control.ContentPadding) / 222,
                (control.Height - 2f * control.ContentPadding) / modelHeight);
            float left = control.Width / 2f - 140 * scale;
            float top = control.Height / 2f - (67 + modelHeight / 2) * scale;
            Rectangle result = Rectangle.Ceiling(new RectangleF(left + modelRegion.Left * scale,
                top + modelRegion.Top * scale, modelRegion.Width * scale, modelRegion.Height * scale));
            result.Inflate(2, 2);
            return Rectangle.Intersect(result, new Rectangle(Point.Empty, control.Size));
        }

        private static void TestLoadPortRenderBounds()
        {
            using (LoadPortControl control = new LoadPortControl())
            {
                control.BackColor = Color.White;
                control.ShowStateText = false;
                control.Size = new Size(448, 368);
                AssertEqual(2, control.ContentPadding, "默认最小内边距");
                AssertThrows<ArgumentOutOfRangeException>(delegate { control.ContentPadding = -1; });
                AssertEqual(2, control.ContentPadding, "拒绝负内边距时保留原值");
                using (Bitmap compact = RenderLoadPort(control))
                {
                    // Interface top and plate left/bottom are now within a few pixels of the edge.
                    AssertTrue(compact.GetPixel(224, 4).ToArgb() != Color.White.ToArgb(), "顶部不再保留原来的 68 单位空白");
                    AssertTrue(compact.GetPixel(4, 184).ToArgb() != Color.White.ToArgb(), "左侧不再保留原来的 30 单位空白");
                    AssertTrue(compact.GetPixel(224, 363).ToArgb() != Color.White.ToArgb(), "隐藏状态后释放底部空间");
                }
                control.ContentPadding = 20;
                using (Bitmap padded = RenderLoadPort(control))
                {
                    AssertSolidRegion(padded, new Rectangle(0, 0, control.Width, 20), Color.White, "显式顶部内边距");
                    AssertSolidRegion(padded, new Rectangle(0, 0, 20, control.Height), Color.White, "显式左侧内边距");
                }
                control.ContentPadding = int.MaxValue;
                using (Bitmap hidden = RenderLoadPort(control))
                    AssertSolidRegion(hidden, new Rectangle(Point.Empty, hidden.Size), Color.White, "超大内边距安全跳过绘制");
                control.MinimumSize = Size.Empty;
                foreach (Size size in new[] { new Size(1, 1), new Size(2, 2), new Size(8, 8), new Size(70, 75), new Size(640, 120), new Size(100, 700) })
                    foreach (bool status in new[] { false, true })
                        foreach (float angle in new[] { 0f, 45f, 90f, 180f, 270f, float.MaxValue })
                        {
                            control.Size = size;
                            control.ContentPadding = 2;
                            control.ShowStateText = status;
                            control.RotationAngle = angle;
                            using (Bitmap bitmap = RenderLoadPort(control))
                            {
                                AssertSolidRegion(bitmap, new Rectangle(0, 0, size.Width, 1), Color.White, "各角度上边界安全");
                                AssertSolidRegion(bitmap, new Rectangle(0, size.Height - 1, size.Width, 1), Color.White, "各角度下边界安全");
                                AssertSolidRegion(bitmap, new Rectangle(0, 0, 1, size.Height), Color.White, "各角度左边界安全");
                                AssertSolidRegion(bitmap, new Rectangle(size.Width - 1, 0, 1, size.Height), Color.White, "各角度右边界安全");
                            }
                            control.ContentPadding = 0;
                            using (Bitmap bitmap = RenderLoadPort(control)) { }
                        }
                control.Size = new Size(280, 300);
                control.ContentPadding = 2;
                control.RotationAngle = 37;
                int paintCalls = 0;
                control.Paint += delegate(object sender, System.Windows.Forms.PaintEventArgs e)
                {
                    paintCalls++;
                    using (System.Drawing.Drawing2D.Matrix transform = e.Graphics.Transform)
                        AssertTrue(transform.IsIdentity, "绘制后恢复 Graphics 变换");
                    e.Graphics.FillRectangle(Brushes.Red, 1, 1, 3, 3);
                };
                using (Bitmap overlay = RenderLoadPort(control))
                    AssertEqual(Color.Red.ToArgb(), overlay.GetPixel(2, 2).ToArgb(), "Paint 事件叠加绘制不被覆盖");
                AssertEqual(1, paintCalls, "Paint 事件只触发一次");
            }
        }

        private static Bitmap RenderLoadPort(LoadPortControl control)
        {
            Bitmap bitmap = new Bitmap(control.Width, control.Height);
            try
            {
                control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
                return bitmap;
            }
            catch { bitmap.Dispose(); throw; }
        }

        private static void AssertSolidRegion(Bitmap bitmap, Rectangle region, Color color, string message)
        {
            for (int y = region.Top; y < region.Bottom; y++)
                for (int x = region.Left; x < region.Right; x++)
                    AssertEqual(color.ToArgb(), bitmap.GetPixel(x, y).ToArgb(), message);
        }

        private static void AssertOnlyRegionChanges(Bitmap before, Bitmap after, Rectangle region, string message, bool expectChange = true)
        {
            bool changed = false;
            for (int y = 0; y < before.Height; y++)
                for (int x = 0; x < before.Width; x++)
                    if (before.GetPixel(x, y) != after.GetPixel(x, y))
                    {
                        AssertTrue(region.Contains(x, y), message + " 不应影响其他区域");
                        changed = true;
                    }
            AssertEqual(expectChange, changed, message + " 渲染变化");
        }

        private static void TestInitialSlotCount()
        {
            using (FoupMapControl control = new FoupMapControl())
            {
                control.SlotCount = 10;
                AssertEqual(10, control.SlotCount, "SlotCount");
                AssertEqual(10, control.Slots.Count, "Slots.Count");
            }
        }

        private static void TestRuntimeSlotCount()
        {
            using (FoupMapControl control = new FoupMapControl())
            {
                IntPtr handle = control.Handle;
                control.SlotCount = 20;

                AssertEqual(20, control.SlotCount, "Handle 创建后的 SlotCount");
                AssertEqual(20, control.Slots.Count, "Handle 创建后的 Slots.Count");
                AssertEqual("00000000000000000000", control.ChooseMapData, "Handle 创建后的 ChooseMapData");
            }
        }

        private static void TestReadOnlySlots()
        {
            using (FoupMapControl control = new FoupMapControl())
            {
                AssertThrows<NotSupportedException>(delegate { control.Slots.Add(new FoupSlotInfo(1)); });
            }
        }

        private static void TestChooseMapData()
        {
            using (FoupMapControl control = new FoupMapControl())
            {
                control.SlotCount = 5;
                control.ChooseMapData = "10001";

                AssertTrue(control.GetSlotSelected(1), "Slot 1 应被选中");
                AssertTrue(control.GetSlotSelected(5), "Slot 5 应被选中");
                AssertEqual("10001", control.ChooseMapData, "ChooseMapData");
            }
        }

        private static void TestSlotTextData()
        {
            using (FoupMapControl control = new FoupMapControl())
            {
                control.SetSlotText(1, "SLOT-TEXT-01");
                control.SetSlotTipText(1, "SLOT-TIP-01");

                AssertEqual("SLOT-TEXT-01", control.GetSlotText(1), "SlotText");
                AssertEqual("SLOT-TIP-01", control.GetSlotTipText(1), "SlotTipText");

                control.ClearSlotTexts();
                control.ClearSlotTipTexts();

                AssertEqual(string.Empty, control.GetSlotText(1), "清空后的 SlotText");
                AssertEqual(string.Empty, control.GetSlotTipText(1), "清空后的 SlotTipText");
            }
        }

        private static void TestFoupMapProcessingState()
        {
            using (FoupMapControl control = new FoupMapControl())
            {
                AssertEqual(0, (int)FoupSlotState.Empty, "Empty 枚举值");
                AssertEqual(1, (int)FoupSlotState.BeforeProcess, "BeforeProcess 枚举值");
                AssertEqual(2, (int)FoupSlotState.Processing, "Processing 枚举值");
                AssertEqual(3, (int)FoupSlotState.AfterProcess, "AfterProcess 枚举值");
                AssertEqual(4, (int)FoupSlotState.Abnormal, "Abnormal 枚举值");
                AssertEqual(5, (int)FoupSlotState.Custom, "Custom 枚举值");

                AssertEqual(Color.FromArgb(40, 112, 210), control.BeforeProcessSlotColor, "默认 BeforeProcessSlotColor");
                AssertEqual(Color.FromArgb(132, 220, 170), control.ProcessingSlotColor, "默认 ProcessingSlotColor");
                AssertEqual(Color.FromArgb(20, 132, 72), control.AfterProcessSlotColor, "默认 AfterProcessSlotColor");
                AssertEqual(Color.FromArgb(190, 40, 40), control.AbnormalSlotColor, "默认 AbnormalSlotColor");

                control.SetSlotState(1, FoupSlotState.Processing);
                AssertEqual(FoupSlotState.Processing, control.GetSlotState(1), "Processing SlotState");
                AssertEqual(control.ProcessingSlotColor, control.GetSlotColor(1), "Processing SlotColor");

                control.ProcessingSlotColor = Color.LightGreen;
                AssertEqual(Color.LightGreen, control.GetSlotColor(1), "更新后的 Processing SlotColor");
            }
        }

        private static void TestFoupMapCompactSelectionCheckBox()
        {
            using (FoupMapControl control = new FoupMapControl())
            using (Bitmap bitmap = new Bitmap(80, 120))
            {
                control.Size = new Size(80, 120);
                control.ContentPadding = 2;
                control.SlotCount = 10;
                Rectangle hiddenSlotBounds = control.GetSlotBounds(1);
                control.ShowSelectionCheckBoxes = true;
                control.SetSlotSelected(1, true);

                Rectangle slotBounds = control.GetSlotBounds(1);
                Rectangle adjacentSlotBounds = control.GetSlotBounds(2);
                Rectangle checkBoxBounds = InvokeSelectionCheckBoxBounds(control, 1);
                Rectangle adjacentCheckBoxBounds = InvokeSelectionCheckBoxBounds(control, 2);
                int expectedCheckBoxSize = Math.Max(1, slotBounds.Height * 8 / 10);
                AssertEqual(hiddenSlotBounds, slotBounds, "启用勾选框前后 Slot 位置和大小应保持不变");
                AssertEqual(slotBounds.Height, adjacentSlotBounds.Height, "相邻 Slot 高度应一致");
                AssertEqual(expectedCheckBoxSize, checkBoxBounds.Width, "勾选框宽度应为 Slot 高度的十分之八");
                AssertEqual(expectedCheckBoxSize, checkBoxBounds.Height, "勾选框高度应为 Slot 高度的十分之八");
                AssertEqual(checkBoxBounds.Size, adjacentCheckBoxBounds.Size, "相邻 Slot 的勾选框大小应一致");
                AssertTrue(checkBoxBounds.Left - slotBounds.Right >= 2, "Slot 与勾选框之间应至少保留 2 像素空隙");

                control.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
            }

            using (FoupMapControl control = new FoupMapControl())
            {
                control.Size = new Size(200, 300);
                control.ContentPadding = 5;
                control.SlotCount = 25;
                control.ShowSelectionCheckBoxes = true;

                Rectangle slotBounds = control.GetSlotBounds(1);
                Rectangle adjacentSlotBounds = control.GetSlotBounds(2);
                Rectangle checkBoxBounds = InvokeSelectionCheckBoxBounds(control, 1);
                Rectangle adjacentCheckBoxBounds = InvokeSelectionCheckBoxBounds(control, 2);

                AssertEqual(slotBounds.Height, adjacentSlotBounds.Height, "200x300 下相邻 Slot 高度应一致");
                AssertEqual(checkBoxBounds.Size, adjacentCheckBoxBounds.Size, "200x300 下相邻勾选框大小应一致");
            }
        }

        private static void TestWaferControl()
        {
            using (WaferControl control = new WaferControl())
            using (Bitmap bitmap = new Bitmap(160, 160))
            {
                control.Size = new Size(160, 160);

                AssertEqual(WaferState.Empty, control.State, "默认 State");
                AssertEqual(Color.Transparent, control.BackColor, "默认 BackColor");

                AssertEqual(Color.FromArgb(55, 137, 255), control.BeforeProcessWaferColor, "Default BeforeProcessWaferColor");
                AssertEqual(Color.FromArgb(132, 220, 170), control.ProcessingWaferColor, "Default ProcessingWaferColor");
                AssertEqual(1, (int)WaferState.BeforeProcess, "BeforeProcess enum value");
                AssertEqual(2, (int)WaferState.Processing, "Processing enum value");
                AssertEqual(3, (int)WaferState.Completed, "Completed enum value");

                control.State = WaferState.BeforeProcess;
                AssertEqual(WaferState.BeforeProcess, control.State, "BeforeProcess State");

                control.State = WaferState.Processing;
                AssertEqual(WaferState.Processing, control.State, "Processing State");

                control.State = WaferState.Completed;
                AssertEqual(WaferState.Completed, control.State, "Completed State");

                control.ContentPadding = -10;
                control.BorderWidth = 0;
                AssertEqual(0, control.ContentPadding, "ContentPadding 应被限制到 0");
                AssertEqual(1, control.BorderWidth, "BorderWidth 应被限制到 1");

                control.EmptyWaferColor = Color.GhostWhite;
                control.BeforeProcessWaferColor = Color.RoyalBlue;
                control.ProcessingWaferColor = Color.DeepSkyBlue;
                control.CompletedWaferColor = Color.LimeGreen;
                control.BorderColor = Color.DarkSlateGray;
                AssertEqual(Color.GhostWhite, control.EmptyWaferColor, "EmptyWaferColor");
                AssertEqual(Color.RoyalBlue, control.BeforeProcessWaferColor, "BeforeProcessWaferColor");
                AssertEqual(Color.DeepSkyBlue, control.ProcessingWaferColor, "ProcessingWaferColor");
                AssertEqual(Color.LimeGreen, control.CompletedWaferColor, "CompletedWaferColor");
                AssertEqual(Color.DarkSlateGray, control.BorderColor, "BorderColor");

                control.State = WaferState.Empty;
                control.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
                control.State = WaferState.BeforeProcess;
                control.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
                control.State = WaferState.Processing;
                control.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
                control.State = WaferState.Completed;
                control.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
            }
        }

        private static void TestActionSensorButton()
        {
            using (ActionSensorButtonControl control = new ActionSensorButtonControl())
            using (Bitmap bitmap = new Bitmap(180, 96))
            {
                control.Size = new Size(180, 96);
                control.ButtonText = "顶升气缸";
                control.CommandState = true;
                control.SensorMode = SensorDisplayMode.Two;
                control.Sensor1State = true;
                control.Sensor2State = false;
                AssertEqual(SensorIndicatorShape.Rectangle, control.SensorShape, "默认 SensorShape");
                control.CommandOnBackColor = Color.Purple;
                control.CommandOffBackColor = Color.Gray;
                control.DefaultBack = Color.AliceBlue;
                control.BackHover = Color.SkyBlue;
                control.BackActive = Color.Navy;
                control.ForeHover = Color.White;
                control.SensorShape = SensorIndicatorShape.RoundedRectangle;
                control.SensorLeftPadding = 12;
                control.SensorTextSpacing = 9;
                control.CornerRadius = -1;
                control.Radius = 8;
                control.Shadow = 4;
                control.ShadowOpacity = 2f;

                AssertEqual("顶升气缸", control.ButtonText, "ButtonText");
                AssertTrue(control.CommandState, "CommandState 应为 True");
                AssertEqual(SensorDisplayMode.Two, control.SensorMode, "SensorMode");
                AssertEqual(Color.Purple, control.CommandOnBackColor, "CommandOnBackColor");
                AssertEqual(Color.AliceBlue, control.CommandOffBackColor, "DefaultBack 应映射 CommandOffBackColor");
                AssertEqual(Color.SkyBlue, control.HoverBackColor, "BackHover 应映射 HoverBackColor");
                AssertEqual(Color.Navy, control.PressedBackColor, "BackActive 应映射 PressedBackColor");
                AssertEqual(Color.White, control.ForeHover, "ForeHover");
                AssertEqual(SensorIndicatorShape.RoundedRectangle, control.SensorShape, "SensorShape");
                AssertEqual(12, control.SensorLeftPadding, "SensorLeftPadding");
                AssertEqual(9, control.SensorTextSpacing, "SensorTextSpacing");
                AssertEqual(8, control.CornerRadius, "Radius 应映射 CornerRadius");
                AssertEqual(4, control.Shadow, "Shadow");
                AssertEqual(1f, control.ShadowOpacity, "ShadowOpacity 应被限制到 1");

                control.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
            }
        }

        private static void TestRobotTransferControl()
        {
            using (RobotTransferControl control = new RobotTransferControl())
            using (Bitmap bitmap = new Bitmap(420, 420))
            {
                control.Size = new Size(420, 420);

                AssertTrue(control.IsReady, "RobotTransfer should be ready by default");
                AssertTrue(!control.IsBusy, "RobotTransfer should not be busy by default");
                AssertEqual(0.0, control.BaseAngle, "Default BaseAngle");
                AssertEqual(0.0, control.TargetBaseAngle, "Default TargetBaseAngle");
                AssertEqual(138.0, control.PushDistance, "Default PushDistance");
                AssertEqual(0.82, control.ForkMoveSpeed, "Default ForkMoveSpeed");
                AssertEqual(120.0, control.BaseRotateSpeed, "Default BaseRotateSpeed");

                control.PushDistance = -1.0;
                control.ForkMoveSpeed = -1.0;
                control.BaseRotateSpeed = -1.0;
                AssertEqual(0.0, control.PushDistance, "PushDistance should clamp to zero");
                AssertEqual(0.01, control.ForkMoveSpeed, "ForkMoveSpeed should clamp to minimum");
                AssertEqual(1.0, control.BaseRotateSpeed, "BaseRotateSpeed should clamp to minimum");

                control.PushDistance = 138.0;
                control.ForkMoveSpeed = 0.82;
                control.BaseRotateSpeed = 120.0;
                AssertTrue(control.Start(RobotFork.Fork1, 0.0, RobotTransferAction.None), "Start None should be accepted while ready");
                AssertEqual(0.0, control.TargetBaseAngle, "TargetBaseAngle after Start None");
                AssertTrue(control.Extend(RobotFork.Fork1), "Extend should be accepted when base is settled");
                AssertTrue(!control.Start(RobotFork.Fork2, 90.0, RobotTransferAction.Get), "Start should be rejected while fork target is not settled");
                AssertTrue(control.Retract(RobotFork.Fork1), "Retract should be accepted for idle fork runtime");

                control.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
            }
        }

        private static void TestRobotPushDistanceScale()
        {
            using (RobotTransferControl control = new RobotTransferControl())
            {
                MethodInfo getPose = typeof(RobotTransferControl).GetMethod("GetPose", BindingFlags.Instance | BindingFlags.NonPublic);
                AssertTrue(getPose != null, "应能获取叉臂绘制位置以验证行程");
                Size[] sizes = { new Size(400, 400), new Size(640, 420), new Size(320, 700) };
                foreach (Size size in sizes)
                {
                    control.Size = size;
                    control.PushDistance = 138;
                    double referenceScale = control.RobotScale;
                    using (Bitmap reference = new Bitmap(size.Width, size.Height))
                    using (Bitmap actual = new Bitmap(size.Width, size.Height))
                    {
                        control.DrawToBitmap(reference, new Rectangle(Point.Empty, size));
                        foreach (double distance in new[] { 0.0, 60.0, 138.0, 180.0, 1000.0 })
                        {
                            control.PushDistance = distance;
                            AssertEqual(referenceScale, control.RobotScale, "修改行程不应改变绘制比例");
                            control.DrawToBitmap(actual, new Rectangle(Point.Empty, size));
                            for (int y = 0; y < size.Height; y++)
                                for (int x = 0; x < size.Width; x++)
                                    AssertEqual(reference.GetPixel(x, y), actual.GetPixel(x, y), "缩回状态下修改行程不应改变外观");

                            foreach (RobotFork fork in Enum.GetValues(typeof(RobotFork)))
                            {
                                object retracted = getPose.Invoke(control, new object[] { 0.0, fork, control.RobotScale });
                                object extended = getPose.Invoke(control, new object[] { 1.0, fork, control.RobotScale });
                                double rootStart = GetRobotPoseY(retracted, "ForkRoot");
                                double rootEnd = GetRobotPoseY(extended, "ForkRoot");
                                double tipStart = GetRobotPoseY(retracted, "ForkTip");
                                double tipEnd = GetRobotPoseY(extended, "ForkTip");
                                AssertTrue(Math.Abs(rootStart - rootEnd - distance * referenceScale) < 0.000001, "叉臂应移动所设定的行程");
                                AssertTrue(Math.Abs((rootStart - tipStart) - (rootEnd - tipEnd)) < 0.000001, "伸出时叉子自身长度不变");
                                AssertEqual(GetRobotPoseY(retracted, "Base"), GetRobotPoseY(extended, "Base"), "伸出时底座不移动");
                            }
                        }
                    }
                }
                control.Size = new Size(400, 400);
                double smallScale = control.RobotScale;
                control.Size = new Size(600, 600);
                AssertTrue(control.RobotScale > smallScale, "改变控件尺寸仍应自动缩放");
            }
        }

        private static double GetRobotPoseY(object pose, string pointName)
        {
            object point = pose.GetType().GetField(pointName).GetValue(pose);
            return (double)point.GetType().GetField("Y").GetValue(point);
        }

        private static void TestBathLineControl()
        {
            using (BathLineControl control = new BathLineControl())
            using (Bitmap bitmap = new Bitmap(500, 300))
            {
                control.Size = bitmap.Size;
                AssertTrue(control.OuterBathEnabled, "Outer bath should be enabled by default");
                AssertEqual(Color.FromArgb(24, 103, 150), control.OutlineColor, "Default OutlineColor");
                AssertEqual(2F, control.OutlineWidth, "Default OutlineWidth");
                AssertEqual(Color.LightSkyBlue, control.ChemicalColor, "Default ChemicalColor");
                AssertEqual(Color.Empty, control.ChemicalForeColor, "Default ChemicalForeColor is Empty (automatic contrast)");
                AssertEqual(string.Empty, control.ChemicalText, "Default ChemicalText");
                AssertEqual(0F, control.LevelValue, "Default LevelValue");
                AssertEqual(100F, control.LevelMax, "Default LevelMax");
                AssertEqual(BathLevelSource.None, control.LevelSource, "Default LevelSource");
                AssertEqual(10F, control.SensorLevelLL, "Default SensorLevelLL");
                AssertEqual(30F, control.SensorLevelL, "Default SensorLevelL");
                AssertEqual(80F, control.SensorLevelH, "Default SensorLevelH");
                AssertEqual(95F, control.SensorLevelHH, "Default SensorLevelHH");
                AssertEqual("{0:0}", control.LevelTextFormat, "Default LevelTextFormat");
                AssertEqual(Color.Black, control.LevelForeColor, "Default LevelForeColor");
                AssertEqual(control.Font, control.LevelFont, "LevelFont falls back to the control Font");
                AssertTrue(!InvokeShouldSerialize(control, "ShouldSerializeLevelFont"), "Unset LevelFont should not be serialized");
                AssertEqual(0F, control.LevelRatio, "Default LevelRatio");
                AssertTrue(control.InnerSensorVisible, "InnerSensorVisible should be true by default");
                AssertTrue(control.OuterSensorVisible, "OuterSensorVisible should be true by default");
                AssertTrue(!control.InnerLLSensor, "InnerLLSensor should be false by default");
                AssertTrue(!control.InnerLSensor, "InnerLSensor should be false by default");
                AssertTrue(!control.InnerHSensor, "InnerHSensor should be false by default");
                AssertTrue(!control.InnerHHSensor, "InnerHHSensor should be false by default");
                AssertTrue(!control.OuterLLSensor, "OuterLLSensor should be false by default");
                AssertTrue(!control.OuterLSensor, "OuterLSensor should be false by default");
                AssertTrue(!control.OuterHSensor, "OuterHSensor should be false by default");
                AssertTrue(!control.OuterHHSensor, "OuterHHSensor should be false by default");
                AssertEqual(92, control.SensorPanelWidth, "Default SensorPanelWidth");
                AssertEqual(Color.LimeGreen, control.SensorOnColor, "Default SensorOnColor");
                AssertEqual(Color.DimGray, control.SensorOffColor, "Default SensorOffColor");
                AssertTrue(!InvokeShouldSerialize(control, "ShouldSerializeOutlineColor"), "Default OutlineColor should not be serialized");

                control.OutlineColor = Color.Red;
                AssertTrue(InvokeShouldSerialize(control, "ShouldSerializeOutlineColor"), "Changed OutlineColor should be serialized");
                typeof(BathLineControl).GetMethod("ResetOutlineColor", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(control, null);
                AssertEqual(Color.FromArgb(24, 103, 150), control.OutlineColor, "ResetOutlineColor");

                control.SensorPanelWidth = -5;
                AssertEqual(0, control.SensorPanelWidth, "SensorPanelWidth should clamp to zero");
                control.SensorPanelWidth = 92;
                control.SensorOnColor = Color.Red;
                control.SensorOffColor = Color.Black;
                AssertEqual(Color.Red, control.SensorOnColor, "SensorOnColor");
                AssertEqual(Color.Black, control.SensorOffColor, "SensorOffColor");

                // Narrow controls used to hide the sensor panel below 220px; it is now compressed instead.
                control.Size = new Size(150, 80);
                AssertEqual(75, InvokeSensorPanelWidth(control), "Sensor panel should compress to half width on narrow controls");
                using (Bitmap narrow = new Bitmap(150, 80))
                {
                    control.DrawToBitmap(narrow, new Rectangle(Point.Empty, narrow.Size));
                }

                control.Size = bitmap.Size;
                AssertEqual(92, InvokeSensorPanelWidth(control), "Sensor panel should use full width when space allows");

                control.OutlineWidth = 0F;
                AssertEqual(1F, control.OutlineWidth, "OutlineWidth should clamp to one");
                // Chemical tag text: automatic black / white by background brightness unless set explicitly.
                control.ChemicalColor = Color.Yellow;
                AssertEqual(Color.Black, InvokeChemicalTextColor(control), "Light tag background uses black text");
                control.ChemicalColor = Color.Navy;
                AssertEqual(Color.White, InvokeChemicalTextColor(control), "Dark tag background uses white text");
                control.ChemicalColor = Color.Orange;
                control.ChemicalForeColor = Color.Navy;
                control.ChemicalText = "H2SO4";
                AssertEqual(Color.Orange, control.ChemicalColor, "ChemicalColor");
                AssertEqual(Color.Navy, control.ChemicalForeColor, "ChemicalForeColor");
                AssertEqual(Color.Navy, InvokeChemicalTextColor(control), "Explicit ChemicalForeColor overrides automatic contrast");
                AssertEqual("H2SO4", control.ChemicalText, "ChemicalText");
                control.ChemicalForeColor = Color.Empty;

                // LevelSource None draws no liquid; Sensor fills up to the highest inner sensor that is on.
                AssertEqual(0F, control.LevelRatio, "LevelSource None renders no liquid");
                control.LevelSource = BathLevelSource.Sensor;
                AssertEqual(0F, control.LevelRatio, "All inner sensors off renders an empty bath");
                control.InnerLLSensor = true;
                AssertEqual(0.1F, control.LevelRatio, "LL on fills to SensorLevelLL");
                control.InnerLSensor = true;
                AssertEqual(0.3F, control.LevelRatio, "L on fills to SensorLevelL");
                control.InnerHSensor = true;
                AssertEqual(0.8F, control.LevelRatio, "H on fills to SensorLevelH");
                control.InnerHHSensor = true;
                AssertEqual(0.95F, control.LevelRatio, "HH on fills to SensorLevelHH");
                control.InnerLSensor = false;
                control.InnerHSensor = false;
                AssertEqual(0.95F, control.LevelRatio, "Inconsistent sensors use the highest one that is on");
                control.OuterHHSensor = true;
                control.InnerHHSensor = false;
                AssertEqual(0.1F, control.LevelRatio, "Outer sensors do not affect the inner liquid");
                control.SensorLevelLL = 20F;
                AssertEqual(0.2F, control.LevelRatio, "SensorLevelLL is configurable");
                AssertThrows<ArgumentOutOfRangeException>(delegate { control.SensorLevelL = -1F; });
                AssertThrows<ArgumentOutOfRangeException>(delegate { control.SensorLevelH = 101F; });
                AssertThrows<ArgumentOutOfRangeException>(delegate { control.SensorLevelHH = float.NaN; });
                AssertThrows<System.ComponentModel.InvalidEnumArgumentException>(delegate { control.LevelSource = (BathLevelSource)99; });
                control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
                control.SensorLevelLL = 10F;
                control.InnerLLSensor = false;
                control.OuterHHSensor = false;
                control.LevelSource = BathLevelSource.Analog;

                AssertEqual(50F, control.LevelDisplayStep, "Default LevelDisplayStep");
                AssertEqual(15F, control.LevelDisplayHysteresis, "Default LevelDisplayHysteresis");

                // Ratio math is checked without display rounding; rounding is covered separately below.
                control.LevelDisplayStep = 0F;
                control.LevelDisplayHysteresis = 0F;

                // LevelValue is kept as given by the PLC; only the rendered ratio is clamped to 0..LevelMax.
                control.LevelValue = 50F;
                AssertEqual(0.5F, control.LevelRatio, "LevelRatio at 50 of 100");
                control.LevelMax = 80F;
                AssertEqual(0.625F, control.LevelRatio, "LevelRatio follows LevelMax");
                control.LevelValue = 120F;
                AssertEqual(120F, control.LevelValue, "LevelValue keeps the raw PLC value");
                AssertEqual(1F, control.LevelRatio, "LevelValue above LevelMax should render as full, never overflow");
                control.LevelValue = -5F;
                AssertEqual(0F, control.LevelRatio, "Negative LevelValue should render as empty");
                control.LevelValue = float.NaN;
                AssertEqual(0F, control.LevelValue, "NaN LevelValue should be treated as zero");
                AssertThrows<ArgumentOutOfRangeException>(delegate { control.LevelMax = 0F; });
                AssertThrows<ArgumentOutOfRangeException>(delegate { control.LevelMax = -1F; });
                AssertThrows<ArgumentOutOfRangeException>(delegate { control.LevelMax = float.NaN; });
                AssertThrows<ArgumentOutOfRangeException>(delegate { control.LevelMax = float.PositiveInfinity; });
                AssertEqual(80F, control.LevelMax, "Invalid LevelMax should leave the previous value");

                // Raw PLC units: any positive maximum works, including values below 1 and large counts.
                control.LevelMax = 0.8F;
                control.LevelValue = 0.2F;
                AssertEqual(0.25F, control.LevelRatio, "LevelRatio with fractional LevelMax");
                control.LevelMax = 4000F;
                control.LevelValue = 2600F;
                AssertEqual(0.65F, control.LevelRatio, "LevelRatio with raw counts");

                // Display rounding with hysteresis: UI only, LevelValue keeps the raw value.
                control.LevelValue = 1940F;
                AssertEqual(1940F, control.LevelDisplayValue, "No rounding when LevelDisplayStep is 0");
                control.LevelDisplayStep = 100F;
                AssertEqual(1900F, control.LevelDisplayValue, "1940 rounds to 1900 with step 100");
                control.LevelValue = 770F;
                AssertEqual(800F, control.LevelDisplayValue, "770 rounds to 800 with step 100");
                AssertEqual(770F, control.LevelValue, "LevelValue keeps the raw value when rounded");

                control.LevelDisplayStep = 50F;
                control.LevelDisplayHysteresis = 15F;
                control.LevelValue = 1900F;
                AssertEqual(1900F, control.LevelDisplayValue, "Exact step value");
                control.LevelValue = 1930F;
                AssertEqual(1900F, control.LevelDisplayValue, "Inside hysteresis band keeps the current step");
                control.LevelValue = 1920F;
                control.LevelValue = 1935F;
                AssertEqual(1900F, control.LevelDisplayValue, "Jitter around the 1925 boundary does not flip the display");
                control.LevelValue = 1940F;
                AssertEqual(1950F, control.LevelDisplayValue, "Moving past half step plus hysteresis switches up");
                control.LevelValue = 1915F;
                AssertEqual(1950F, control.LevelDisplayValue, "Coming back inside the band keeps the new step");
                control.LevelValue = 1910F;
                AssertEqual(1900F, control.LevelDisplayValue, "Moving past the band switches down");
                control.LevelValue = 2600F;
                AssertEqual(2600F, control.LevelDisplayValue, "Large jumps round directly");
                AssertEqual(0.65F, control.LevelRatio, "LevelRatio uses the displayed value");

                AssertThrows<ArgumentOutOfRangeException>(delegate { control.LevelDisplayStep = -1F; });
                AssertThrows<ArgumentOutOfRangeException>(delegate { control.LevelDisplayStep = float.NaN; });
                AssertThrows<ArgumentOutOfRangeException>(delegate { control.LevelDisplayHysteresis = -1F; });
                AssertThrows<ArgumentOutOfRangeException>(delegate { control.LevelDisplayHysteresis = float.PositiveInfinity; });
                control.LevelDisplayStep = 0F;
                control.LevelDisplayHysteresis = 0F;
                control.LevelMax = 100F;

                // Level text shows the raw PLC value, while the liquid height uses the rounded value.
                control.LevelTextFormat = "{0:0} Pa";
                AssertEqual("{0:0} Pa", control.LevelTextFormat, "LevelTextFormat");
                control.LevelDisplayStep = 50F;
                control.LevelValue = 37F;
                AssertEqual(50F, control.LevelDisplayValue, "Liquid height uses the rounded value");
                AssertEqual("37 Pa", InvokeLevelText(control), "Level text shows the raw PLC value");
                control.LevelDisplayStep = 0F;
                control.LevelTextFormat = null;
                AssertEqual(string.Empty, control.LevelTextFormat, "Null LevelTextFormat is treated as empty");
                AssertEqual(string.Empty, InvokeLevelText(control), "Empty LevelTextFormat hides the level text");
                AssertThrows<ArgumentException>(delegate { control.LevelTextFormat = "{0:"; });
                AssertThrows<ArgumentException>(delegate { control.LevelTextFormat = "{1}"; });
                AssertEqual(string.Empty, control.LevelTextFormat, "Invalid LevelTextFormat leaves the previous value");
                control.LevelTextFormat = "{0:0}";
                control.LevelForeColor = Color.White;
                AssertEqual(Color.White, control.LevelForeColor, "LevelForeColor");

                // Draw every level source at empty, shallow (text above surface), normal and full levels,
                // with and without the bath name and chemical tag.
                float[] levels = new float[] { 0F, 3F, 65F, 100F, 150F };
                BathLevelSource[] sources = new BathLevelSource[] { BathLevelSource.None, BathLevelSource.Sensor, BathLevelSource.Analog };
                control.InnerLSensor = true;
                foreach (BathLevelSource source in sources)
                {
                    control.LevelSource = source;
                    foreach (float level in levels)
                    {
                        control.LevelValue = level;
                        control.BathText = string.Empty;
                        control.ChemicalText = string.Empty;
                        control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
                        control.BathText = "Bath 01";
                        control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
                        control.ChemicalText = "H2SO4";
                        control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
                    }
                }
                control.InnerLLSensor = true;
                control.InnerLSensor = true;
                control.InnerHSensor = true;
                control.InnerHHSensor = true;
                control.OuterLLSensor = true;
                control.OuterLSensor = true;
                control.OuterHSensor = true;
                control.OuterHHSensor = true;
                AssertTrue(control.InnerHHSensor, "InnerHHSensor");
                AssertTrue(control.OuterHHSensor, "OuterHHSensor");
                control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));

                control.OuterBathEnabled = false;
                AssertTrue(control.OuterSensorVisible, "OuterSensorVisible setting should be preserved when outer bath is hidden");
                AssertTrue(control.OuterLLSensor, "OuterLLSensor value should be preserved when outer bath is hidden");
                AssertTrue(control.OuterHHSensor, "OuterHHSensor value should be preserved when outer bath is hidden");
                control.InnerSensorVisible = false;
                AssertTrue(control.InnerLLSensor, "InnerLLSensor value should be preserved when inner sensors are hidden");
                AssertTrue(control.InnerHHSensor, "InnerHHSensor value should be preserved when inner sensors are hidden");
                control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
            }
        }

        private static bool InvokeShouldSerialize(BathLineControl control, string methodName)
        {
            return (bool)typeof(BathLineControl)
                .GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(control, null);
        }

        private static Color InvokeChemicalTextColor(BathLineControl control)
        {
            return (Color)typeof(BathLineControl)
                .GetMethod("GetChemicalTextColor", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(control, null);
        }

        private static string InvokeLevelText(BathLineControl control)
        {
            return (string)typeof(BathLineControl)
                .GetMethod("GetLevelText", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(control, null);
        }

        private static int InvokeSensorPanelWidth(BathLineControl control)
        {
            return (int)typeof(BathLineControl)
                .GetMethod("GetSensorPanelWidth", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(control, null);
        }

        private static void Run(string name, Action test)
        {
            test();
            _passedCount++;
            Console.WriteLine("[通过] {0}", name);
        }

        private static Rectangle InvokeSelectionCheckBoxBounds(FoupMapControl control, int slotNumber)
        {
            MethodInfo method = typeof(FoupMapControl).GetMethod(
                "CalculateSelectionCheckBoxBounds",
                BindingFlags.Instance | BindingFlags.NonPublic);

            if (method == null)
            {
                throw new InvalidOperationException("未找到 CalculateSelectionCheckBoxBounds。");
            }

            return (Rectangle)method.Invoke(control, new object[] { slotNumber });
        }

        private static void AssertTrue(bool condition, string message)
        {
            if (!condition)
            {
                throw new InvalidOperationException(message);
            }
        }

        private static void AssertEqual<T>(T expected, T actual, string name)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
            {
                throw new InvalidOperationException(string.Format(
                    "{0} 不符合预期。预期：{1}，实际：{2}",
                    name,
                    expected,
                    actual));
            }
        }

        private static void AssertThrows<TException>(Action action)
            where TException : Exception
        {
            try
            {
                action();
            }
            catch (TException)
            {
                return;
            }

            throw new InvalidOperationException("未抛出预期异常：" + typeof(TException).Name);
        }
    }
}
