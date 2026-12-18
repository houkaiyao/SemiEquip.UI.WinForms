using System;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using SemiEquip.UI.WinForms.Controls;

namespace SemiEquip.UI.WinForms.Tests
{
    internal static partial class Program
    {
        private static readonly Color PipeOutline = Color.FromArgb(75, 85, 99);
        private static readonly Color PipeEmpty = Color.FromArgb(229, 231, 235);
        private static readonly Color PipeMedium = Color.FromArgb(59, 156, 255);

        private static void RunPipeValveTests()
        {
            Run("Pipe / Valve 默认值", TestPipeValveDefaults);
            Run("Pipe / Valve 取值限制与非法枚举", TestPipeValveValidation);
            Run("Pipe / Valve 设计器序列化", TestPipeValveSerialization);
            Run("Pipe 形状与介质绘制", TestPipeShapes);
            Run("Pipe 相邻控件无缝拼接", TestPipeSeam);
            Run("Pipe 流动图案跨控件连续", TestPipeFlowContinuity);
            Run("Pipe 跨越绘制", TestPipeCrossover);
            Run("Valve 两通与三通绘制", TestValveDrawing);
            Run("Valve 端口重复提示", TestValvePortError);
            Run("Valve 点击事件不改变状态", TestValveClick);
            Run("Pipe / Valve 动画登记与注销", TestFlowRegistration);
            Run("Pipe / Valve 极小尺寸绘制", TestPipeValveTinySizes);
        }

        private static void TestPipeValveDefaults()
        {
            using (PipeControl pipe = new PipeControl())
            using (ValveControl valve = new ValveControl())
            {
                AssertEqual(new Size(100, 24), pipe.Size, "PipeControl 默认尺寸");
                AssertTrue(pipe.ConnectLeft && pipe.ConnectRight && !pipe.ConnectTop && !pipe.ConnectBottom, "默认水平直管");
                AssertTrue(!pipe.Crossover && !pipe.HasMedium && !pipe.IsFlowing && !pipe.CrossHasMedium && !pipe.CrossIsFlowing, "默认开关");
                AssertEqual(Orientation.Vertical, pipe.CrossoverTop, "CrossoverTop");
                AssertEqual(12, pipe.PipeWidth, "PipeWidth");
                AssertEqual(PipeOutline, pipe.OutlineColor, "OutlineColor");
                AssertEqual(PipeEmpty, pipe.EmptyColor, "EmptyColor");
                AssertEqual(PipeMedium, pipe.MediumColor, "MediumColor");
                AssertEqual(PipeMedium, pipe.CrossMediumColor, "CrossMediumColor");
                AssertEqual(PipeSide.Left, pipe.FlowInlet, "FlowInlet");
                AssertEqual(PipeSide.Top, pipe.CrossFlowInlet, "CrossFlowInlet");
                AssertEqual(PipeFlowStyle.Dash, pipe.FlowStyle, "FlowStyle");
                AssertEqual(30, pipe.FlowSpeed, "FlowSpeed");
                AssertEqual(Color.White, pipe.FlowColor, "FlowColor");

                AssertEqual(new Size(64, 56), valve.Size, "ValveControl 默认尺寸");
                AssertEqual(ValveType.TwoWay, valve.ValveType, "ValveType");
                AssertEqual(Orientation.Horizontal, valve.Orientation, "Orientation");
                AssertEqual(PipeSide.Left, valve.InletSide, "InletSide");
                AssertEqual(PipeSide.Left, valve.CommonPort, "CommonPort");
                AssertEqual(PipeSide.Right, valve.OffPort, "OffPort");
                AssertEqual(PipeSide.Bottom, valve.OnPort, "OnPort");
                AssertTrue(!valve.IsOn && valve.Clickable && !valve.HasMedium && !valve.IsFlowing, "阀默认开关");
                AssertEqual(Color.FromArgb(34, 164, 71), valve.OnColor, "OnColor");
                AssertEqual(Color.FromArgb(160, 168, 178), valve.OffColor, "OffColor");
                AssertEqual(Color.FromArgb(55, 65, 81), valve.BodyOutlineColor, "BodyOutlineColor");
                AssertEqual(string.Empty, valve.ValveText, "ValveText");
                AssertEqual(pipe.PipeWidth, valve.PipeWidth, "两个控件默认管径一致");
                AssertEqual(pipe.OutlineColor, valve.OutlineColor, "两个控件默认管壁颜色一致");
            }
        }

        private static void TestPipeValveValidation()
        {
            using (PipeControl pipe = new PipeControl())
            using (ValveControl valve = new ValveControl())
            {
                pipe.PipeWidth = -5;
                AssertEqual(2, pipe.PipeWidth, "管径下限");
                pipe.PipeWidth = 500;
                AssertEqual(64, pipe.PipeWidth, "管径上限");
                pipe.FlowSpeed = 0;
                AssertEqual(1, pipe.FlowSpeed, "速度下限");
                pipe.FlowSpeed = 5000;
                AssertEqual(1000, pipe.FlowSpeed, "速度上限");
                valve.PipeWidth = 500;
                AssertEqual(64, valve.PipeWidth, "阀管径上限");
                valve.FlowSpeed = 0;
                AssertEqual(1, valve.FlowSpeed, "阀速度下限");
                valve.ValveText = null;
                AssertEqual(string.Empty, valve.ValveText, "null 位号");

                AssertThrows<InvalidEnumArgumentException>(delegate { pipe.FlowInlet = (PipeSide)9; });
                AssertThrows<InvalidEnumArgumentException>(delegate { pipe.CrossFlowInlet = (PipeSide)9; });
                AssertThrows<InvalidEnumArgumentException>(delegate { pipe.CrossoverTop = (Orientation)9; });
                AssertThrows<InvalidEnumArgumentException>(delegate { pipe.FlowStyle = (PipeFlowStyle)9; });
                AssertThrows<InvalidEnumArgumentException>(delegate { valve.ValveType = (ValveType)9; });
                AssertThrows<InvalidEnumArgumentException>(delegate { valve.Orientation = (Orientation)9; });
                AssertThrows<InvalidEnumArgumentException>(delegate { valve.InletSide = (PipeSide)9; });
                AssertThrows<InvalidEnumArgumentException>(delegate { valve.CommonPort = (PipeSide)9; });
                AssertThrows<InvalidEnumArgumentException>(delegate { valve.OffPort = (PipeSide)9; });
                AssertThrows<InvalidEnumArgumentException>(delegate { valve.OnPort = (PipeSide)9; });
                AssertThrows<InvalidEnumArgumentException>(delegate { valve.FlowStyle = (PipeFlowStyle)9; });
                AssertEqual(PipeSide.Left, pipe.FlowInlet, "非法值不覆盖原值");
                AssertEqual(ValveType.TwoWay, valve.ValveType, "非法值不覆盖原阀类型");
            }
        }

        private static void TestPipeValveSerialization()
        {
            using (PipeControl pipe = new PipeControl())
            using (ValveControl valve = new ValveControl())
            {
                AssertPropertiesSerializeOnlyWhenChanged(pipe);
                AssertPropertiesSerializeOnlyWhenChanged(valve);
                valve.Clickable = false;
                valve.Clickable = true;
                AssertTrue(!TypeDescriptor.GetProperties(valve)["Cursor"].ShouldSerializeValue(valve), "Cursor 不得被序列化");
                AssertTrue(!TypeDescriptor.GetProperties(valve)["IsPortConfigurationValid"].IsBrowsable, "端口检查属性不显示在属性窗口");
            }
        }

        private static void AssertPropertiesSerializeOnlyWhenChanged(Control control)
        {
            foreach (PropertyInfo info in control.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly))
            {
                if (!info.CanWrite)
                {
                    continue;
                }

                PropertyDescriptor property = TypeDescriptor.GetProperties(control)[info.Name];
                object original = property.GetValue(control);
                AssertTrue(!property.ShouldSerializeValue(control), info.Name + " 默认值不应序列化");
                AssertTrue(!string.IsNullOrEmpty(property.Description), info.Name + " 缺少说明");
                property.SetValue(control, GetDifferentValue(original));
                AssertTrue(property.ShouldSerializeValue(control), info.Name + " 修改后应序列化");
                property.ResetValue(control);
                AssertTrue(!property.ShouldSerializeValue(control), info.Name + " 重置后不应序列化");
                AssertTrue(Equals(original, property.GetValue(control)), info.Name + " 重置后应恢复默认值");
            }
        }

        private static object GetDifferentValue(object value)
        {
            if (value is bool)
            {
                return !(bool)value;
            }

            if (value is int)
            {
                return (int)value + 2;
            }

            if (value is Color)
            {
                return Color.Magenta;
            }

            if (value is string)
            {
                return "V-99";
            }

            foreach (object candidate in Enum.GetValues(value.GetType()))
            {
                if (!candidate.Equals(value))
                {
                    return candidate;
                }
            }

            throw new InvalidOperationException("没有可用的其他值：" + value.GetType().Name);
        }

        private static void TestPipeShapes()
        {
            // 依次覆盖 16 种开口组合，检查每一侧边缘是否有管、中心是否为管内颜色。
            for (int mask = 0; mask < 16; mask++)
            {
                using (PipeControl pipe = new PipeControl())
                {
                    pipe.BackColor = Color.White;
                    pipe.Size = new Size(48, 48);
                    pipe.ConnectLeft = (mask & 1) != 0;
                    pipe.ConnectTop = (mask & 2) != 0;
                    pipe.ConnectRight = (mask & 4) != 0;
                    pipe.ConnectBottom = (mask & 8) != 0;
                    pipe.HasMedium = true;
                    using (Bitmap bitmap = RenderControl(pipe))
                    {
                        string name = "开口组合 " + mask;
                        AssertPixel(bitmap, 0, 24, pipe.ConnectLeft ? PipeMedium : Color.White, name + " 左");
                        AssertPixel(bitmap, 24, 0, pipe.ConnectTop ? PipeMedium : Color.White, name + " 上");
                        AssertPixel(bitmap, 47, 24, pipe.ConnectRight ? PipeMedium : Color.White, name + " 右");
                        AssertPixel(bitmap, 24, 47, pipe.ConnectBottom ? PipeMedium : Color.White, name + " 下");
                        AssertPixel(bitmap, 24, 24, mask == 0 ? Color.White : PipeMedium, name + " 中心");
                        AssertPixel(bitmap, 0, 18, pipe.ConnectLeft ? PipeOutline : Color.White, name + " 左管壁");
                    }

                    pipe.HasMedium = false;
                    using (Bitmap bitmap = RenderControl(pipe))
                    {
                        AssertPixel(bitmap, 24, 24, mask == 0 ? Color.White : PipeEmpty, "空管颜色 " + mask);
                    }
                }
            }
        }

        private static void TestPipeSeam()
        {
            foreach (int pipeWidth in new[] { 6, 8, 12, 16, 20 })
            {
                using (Panel split = new Panel())
                using (Panel whole = new Panel())
                {
                    AddSeamPipe(split, new Rectangle(0, 10, 60, 24), pipeWidth);
                    AddSeamPipe(split, new Rectangle(60, 10, 5, 24), pipeWidth);
                    AddSeamPipe(split, new Rectangle(65, 10, 35, 24), pipeWidth);

                    // 厚度不同但中心线相同的控件也必须对齐。
                    AddSeamPipe(split, new Rectangle(100, 2, 50, 40), pipeWidth);
                    AddSeamPipe(whole, new Rectangle(0, 10, 150, 24), pipeWidth);
                    AssertPanelsEqual(split, whole, new Size(150, 44), "管径 " + pipeWidth + " 接口处有接缝");
                }
            }
        }

        private static void TestPipeFlowContinuity()
        {
            foreach (PipeSide inlet in new[] { PipeSide.Left, PipeSide.Right })
            {
                using (Panel split = new Panel())
                using (Panel whole = new Panel())
                {
                    PipeControl[] pipes =
                    {
                        AddSeamPipe(split, new Rectangle(0, 10, 70, 24), 12),
                        AddSeamPipe(split, new Rectangle(70, 10, 80, 24), 12),
                        AddSeamPipe(whole, new Rectangle(0, 10, 150, 24), 12)
                    };
                    foreach (PipeControl pipe in pipes)
                    {
                        // 设计时不启动动画，图案固定在 0 秒，便于逐像素比较。
                        pipe.Site = new DesignSite(pipe);
                        pipe.FlowInlet = inlet;
                        pipe.IsFlowing = true;
                    }

                    AssertPanelsEqual(split, whole, new Size(150, 44), "流动虚线在接口处不连续：" + inlet);
                    foreach (PipeControl pipe in pipes)
                    {
                        pipe.Site = null;
                    }
                }
            }
        }

        private static void TestPipeCrossover()
        {
            using (PipeControl pipe = new PipeControl())
            {
                pipe.BackColor = Color.White;
                pipe.Size = new Size(72, 72);
                pipe.Crossover = true;
                pipe.MediumColor = Color.Orange;
                pipe.HasMedium = true;
                pipe.CrossHasMedium = true;
                using (Bitmap bitmap = RenderControl(pipe))
                {
                    AssertPixel(bitmap, 0, 36, Color.Orange, "水平管左端");
                    AssertPixel(bitmap, 71, 36, Color.Orange, "水平管右端");
                    AssertPixel(bitmap, 36, 0, PipeMedium, "竖管上端");
                    AssertPixel(bitmap, 36, 71, PipeMedium, "竖管下端");
                    AssertPixel(bitmap, 36, 36, Color.Orange, "竖管跨越时中心为水平管");
                    AssertPixel(bitmap, 51, 36, PipeMedium, "竖管拱顶位于右侧");
                }

                pipe.CrossoverTop = Orientation.Horizontal;
                using (Bitmap bitmap = RenderControl(pipe))
                {
                    AssertPixel(bitmap, 36, 36, PipeMedium, "水平管跨越时中心为竖管");
                    AssertPixel(bitmap, 36, 20, Color.Orange, "水平管拱顶位于上方");
                }
            }
        }

        private static void TestValveDrawing()
        {
            using (ValveControl valve = new ValveControl())
            {
                valve.BackColor = Color.White;
                valve.HasMedium = true;
                using (Bitmap bitmap = RenderControl(valve))
                {
                    AssertPixel(bitmap, 22, 28, valve.OffColor, "OFF 阀体");
                    AssertPixel(bitmap, 42, 28, valve.OffColor, "OFF 阀体下游侧");
                    AssertPixel(bitmap, 0, 28, PipeMedium, "OFF 上游接管有介质");
                    AssertPixel(bitmap, 63, 28, PipeEmpty, "OFF 下游接管无介质");
                }

                valve.InletSide = PipeSide.Right;
                using (Bitmap bitmap = RenderControl(valve))
                {
                    AssertPixel(bitmap, 63, 28, PipeMedium, "右侧为上游");
                    AssertPixel(bitmap, 0, 28, PipeEmpty, "左侧为下游");
                }

                valve.IsOn = true;
                using (Bitmap bitmap = RenderControl(valve))
                {
                    AssertPixel(bitmap, 22, 28, valve.OnColor, "ON 阀体");
                    AssertPixel(bitmap, 0, 28, PipeMedium, "ON 下游接管有介质");
                }

                valve.Orientation = Orientation.Vertical;
                AssertEqual(new Size(64, 56), valve.Size, "切换方向不改变尺寸");
                using (Bitmap bitmap = RenderControl(valve))
                {
                    AssertPixel(bitmap, 32, 18, valve.OnColor, "垂直阀体");
                    AssertPixel(bitmap, 32, 0, PipeMedium, "垂直阀上端接管");
                    AssertPixel(bitmap, 0, 28, Color.White, "垂直阀左侧无接管");
                }
            }

            using (ValveControl valve = new ValveControl())
            {
                valve.BackColor = Color.White;
                valve.ValveType = ValveType.ThreeWay;
                AssertEqual(new Size(64, 56), valve.Size, "切换阀类型不改变尺寸");
                valve.Size = new Size(72, 72);
                valve.HasMedium = true;
                using (Bitmap bitmap = RenderControl(valve))
                {
                    AssertPixel(bitmap, 46, 36, valve.OffColor, "OFF 时 OffPort 实心");
                    AssertPixel(bitmap, 36, 46, Color.White, "OFF 时 OnPort 空心");
                    AssertPixel(bitmap, 71, 36, PipeMedium, "OFF 时 OffPort 有介质");
                    AssertPixel(bitmap, 36, 71, PipeEmpty, "OFF 时 OnPort 无介质");
                    AssertPixel(bitmap, 36, 0, Color.White, "空余侧无接管");
                }

                valve.IsOn = true;
                using (Bitmap bitmap = RenderControl(valve))
                {
                    AssertPixel(bitmap, 36, 46, valve.OnColor, "ON 时 OnPort 实心");
                    AssertPixel(bitmap, 46, 36, Color.White, "ON 时 OffPort 空心");
                    AssertPixel(bitmap, 36, 71, PipeMedium, "ON 时 OnPort 有介质");
                    AssertPixel(bitmap, 71, 36, PipeEmpty, "ON 时 OffPort 无介质");
                }
            }
        }

        private static void TestValvePortError()
        {
            using (ValveControl valve = new ValveControl())
            {
                valve.BackColor = Color.White;
                valve.Size = new Size(72, 72);
                valve.OnPort = PipeSide.Right;
                AssertTrue(valve.IsPortConfigurationValid, "两通阀不检查三通端口");
                valve.ValveType = ValveType.ThreeWay;
                AssertTrue(!valve.IsPortConfigurationValid, "端口重复应判定为无效");
                using (Bitmap bitmap = RenderControl(valve))
                {
                    Color pixel = bitmap.GetPixel(12, 12);
                    AssertTrue(pixel.R > 200 && pixel.G < 120 && pixel.B < 120, "端口重复应显示红叉");
                }

                valve.OnPort = PipeSide.Top;
                AssertTrue(valve.IsPortConfigurationValid, "端口互不相同应判定为有效");
            }
        }

        private static void TestValveClick()
        {
            using (ValveControl valve = new ValveControl())
            {
                int clicks = 0;
                valve.ValveClick += delegate { clicks++; };
                MethodInfo onClick = typeof(ValveControl).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic);
                onClick.Invoke(valve, new object[] { EventArgs.Empty });
                AssertEqual(1, clicks, "点击触发一次 ValveClick");
                AssertTrue(!valve.IsOn, "点击不得改变 IsOn");
                AssertEqual(Cursors.Hand, valve.Cursor, "可点击时为手形光标");

                valve.Clickable = false;
                onClick.Invoke(valve, new object[] { EventArgs.Empty });
                AssertEqual(1, clicks, "不可点击时不触发");
                AssertEqual(Cursors.Default, valve.Cursor, "不可点击时为默认光标");
            }
        }

        private static void TestFlowRegistration()
        {
            AssertEqual(0, GetAnimatorValue<int>("RegisteredCount"), "此前的控件应已全部注销");
            PipeControl pipe = new PipeControl();
            ValveControl valve = new ValveControl();
            try
            {
                pipe.HasMedium = true;
                pipe.IsFlowing = true;
                AssertEqual(0, GetAnimatorValue<int>("RegisteredCount"), "句柄创建前不登记");
                pipe.CreateControl();
                AssertEqual(1, GetAnimatorValue<int>("RegisteredCount"), "句柄创建后登记");
                AssertTrue(GetAnimatorValue<bool>("IsRunning"), "登记后 Timer 运行");

                valve.CreateControl();
                valve.HasMedium = true;
                valve.IsFlowing = true;
                AssertEqual(1, GetAnimatorValue<int>("RegisteredCount"), "OFF 的两通阀不登记");
                valve.IsOn = true;
                AssertEqual(2, GetAnimatorValue<int>("RegisteredCount"), "ON 后登记");
                valve.FlowStyle = PipeFlowStyle.None;
                AssertEqual(1, GetAnimatorValue<int>("RegisteredCount"), "FlowStyle 为 None 时注销");
                valve.FlowStyle = PipeFlowStyle.Arrow;
                valve.Dispose();
                AssertEqual(1, GetAnimatorValue<int>("RegisteredCount"), "释放后注销");

                pipe.FlowInlet = PipeSide.Top;
                AssertEqual(0, GetAnimatorValue<int>("RegisteredCount"), "流入口未启用时注销");
                pipe.FlowInlet = PipeSide.Right;
                pipe.Visible = false;
                AssertEqual(0, GetAnimatorValue<int>("RegisteredCount"), "隐藏后注销");
                AssertTrue(!GetAnimatorValue<bool>("IsRunning"), "无登记控件时 Timer 停止");
                pipe.Visible = true;
                AssertEqual(1, GetAnimatorValue<int>("RegisteredCount"), "重新显示后登记");
            }
            finally
            {
                pipe.Dispose();
                valve.Dispose();
            }

            AssertEqual(0, GetAnimatorValue<int>("RegisteredCount"), "全部释放后无登记");
            AssertTrue(!GetAnimatorValue<bool>("IsRunning"), "全部释放后 Timer 停止");

            using (PipeControl designed = new PipeControl())
            {
                designed.Site = new DesignSite(designed);
                designed.HasMedium = true;
                designed.IsFlowing = true;
                designed.CreateControl();
                AssertEqual(0, GetAnimatorValue<int>("RegisteredCount"), "设计时不登记");
                designed.Site = null;
            }
        }

        private static void TestPipeValveTinySizes()
        {
            foreach (int edge in new[] { 1, 2, 3, 5, 9 })
            {
                foreach (PipeFlowStyle style in new[] { PipeFlowStyle.Dash, PipeFlowStyle.Arrow })
                {
                    using (PipeControl pipe = new PipeControl())
                    using (ValveControl valve = new ValveControl())
                    {
                        pipe.Size = new Size(edge, edge);
                        pipe.HasMedium = pipe.IsFlowing = pipe.CrossHasMedium = pipe.CrossIsFlowing = true;
                        pipe.FlowStyle = style;
                        RenderControl(pipe).Dispose();
                        pipe.Crossover = true;
                        RenderControl(pipe).Dispose();
                        valve.Size = new Size(edge, edge);
                        valve.ValveText = "V-01";
                        valve.IsOn = valve.HasMedium = valve.IsFlowing = true;
                        valve.FlowStyle = style;
                        RenderControl(valve).Dispose();
                        valve.ValveType = ValveType.ThreeWay;
                        RenderControl(valve).Dispose();
                    }
                }
            }
        }

        private static PipeControl AddSeamPipe(Control parent, Rectangle bounds, int pipeWidth)
        {
            PipeControl pipe = new PipeControl();
            pipe.Bounds = bounds;
            pipe.PipeWidth = pipeWidth;
            pipe.HasMedium = true;
            parent.Controls.Add(pipe);
            return pipe;
        }

        private static void AssertPanelsEqual(Panel actual, Panel expected, Size size, string message)
        {
            actual.BackColor = expected.BackColor = Color.White;
            actual.Size = expected.Size = size;
            actual.CreateControl();
            expected.CreateControl();
            using (Bitmap actualBitmap = RenderControl(actual))
            using (Bitmap expectedBitmap = RenderControl(expected))
            {
                // 防止两张图都为空白而误判通过。
                AssertTrue(expectedBitmap.GetPixel(75, 19).ToArgb() != Color.White.ToArgb(), "对照管道未绘制");
                AssertOnlyRegionChanges(expectedBitmap, actualBitmap, Rectangle.Empty, message, false);
            }
        }

        private static Bitmap RenderControl(Control control)
        {
            Bitmap bitmap = new Bitmap(control.Width, control.Height);
            try
            {
                control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
                return bitmap;
            }
            catch
            {
                bitmap.Dispose();
                throw;
            }
        }

        private static void AssertPixel(Bitmap bitmap, int x, int y, Color expected, string message)
        {
            AssertEqual(
                ColorTranslator.ToHtml(Color.FromArgb(expected.ToArgb())),
                ColorTranslator.ToHtml(bitmap.GetPixel(x, y)),
                message);
        }

        private static T GetAnimatorValue<T>(string propertyName)
        {
            Type animator = typeof(PipeControl).Assembly.GetType("SemiEquip.UI.WinForms.Controls.PipeFlowAnimator", true);
            return (T)animator.GetProperty(propertyName, BindingFlags.Static | BindingFlags.NonPublic).GetValue(null, null);
        }

        private sealed class DesignSite : ISite
        {
            private readonly IComponent _component;

            internal DesignSite(IComponent component)
            {
                _component = component;
            }

            public IComponent Component
            {
                get { return _component; }
            }

            public IContainer Container
            {
                get { return null; }
            }

            public bool DesignMode
            {
                get { return true; }
            }

            public string Name { get; set; }

            public object GetService(Type serviceType)
            {
                return null;
            }
        }
    }
}
