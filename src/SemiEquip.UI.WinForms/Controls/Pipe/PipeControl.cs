using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SemiEquip.UI.WinForms.Controls
{
    /// <summary>
    /// 管路控件：由四个开口组合出直管、弯头、三通、四通和封头，也可显示两根不连通的跨越管。
    /// </summary>
    /// <remarks>
    /// 管道中心线固定在控件中心，开口延伸到控件边缘。相邻控件中心线对齐、边贴边且 <see cref="PipeWidth"/> 相同即可拼接。
    /// 控件只显示属性值，介质与流动状态由外部代码写入。
    /// </remarks>
    [DefaultProperty("ConnectLeft")]
    [ToolboxItem(true)]
    [DesignerCategory("Code")]
    public sealed class PipeControl : Control
    {
        private bool _connectLeft = true;
        private bool _connectTop;
        private bool _connectRight = true;
        private bool _connectBottom;
        private bool _crossover;
        private Orientation _crossoverTop = Orientation.Vertical;
        private int _pipeWidth = PipeRenderer.DefaultPipeWidth;
        private Color _outlineColor = PipeRenderer.DefaultOutlineColor;
        private Color _emptyColor = PipeRenderer.DefaultEmptyColor;
        private Color _mediumColor = PipeRenderer.DefaultMediumColor;
        private bool _hasMedium;
        private bool _isFlowing;
        private PipeSide _flowInlet = PipeSide.Left;
        private Color _crossMediumColor = PipeRenderer.DefaultMediumColor;
        private bool _crossHasMedium;
        private bool _crossIsFlowing;
        private PipeSide _crossFlowInlet = PipeSide.Top;
        private PipeFlowStyle _flowStyle = PipeFlowStyle.Dash;
        private int _flowSpeed = PipeRenderer.DefaultFlowSpeed;
        private Color _flowColor = PipeRenderer.DefaultFlowColor;

        public PipeControl()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor |
                ControlStyles.UserPaint,
                true);
            SetStyle(ControlStyles.Selectable, false);

            BackColor = Color.Transparent;
        }

        protected override Size DefaultSize
        {
            get { return new Size(100, 24); }
        }

        [Category("形状")]
        [Description("左侧是否有开口。两对边为直管，两相邻边为弯头，三边为三通，四边为四通，一边为封头。")]
        [DefaultValue(true)]
        public bool ConnectLeft
        {
            get { return _connectLeft; }
            set { SetValue(ref _connectLeft, value); }
        }

        [Category("形状")]
        [Description("上侧是否有开口。")]
        [DefaultValue(false)]
        public bool ConnectTop
        {
            get { return _connectTop; }
            set { SetValue(ref _connectTop, value); }
        }

        [Category("形状")]
        [Description("右侧是否有开口。")]
        [DefaultValue(true)]
        public bool ConnectRight
        {
            get { return _connectRight; }
            set { SetValue(ref _connectRight, value); }
        }

        [Category("形状")]
        [Description("下侧是否有开口。")]
        [DefaultValue(false)]
        public bool ConnectBottom
        {
            get { return _connectBottom; }
            set { SetValue(ref _connectBottom, value); }
        }

        [Category("形状")]
        [Description("跨越模式：水平管与竖管交叉但不连通。开启后忽略 Connect 系列属性，水平管使用主属性，竖管使用 Cross 系列属性。")]
        [DefaultValue(false)]
        public bool Crossover
        {
            get { return _crossover; }
            set { SetValue(ref _crossover, value); }
        }

        [Category("形状")]
        [Description("跨越时在上方拱起的管：Vertical 为竖管跨过水平管，Horizontal 为水平管跨过竖管。")]
        [DefaultValue(Orientation.Vertical)]
        public Orientation CrossoverTop
        {
            get { return _crossoverTop; }
            set
            {
                PipeRenderer.ValidateEnum(value, "value");
                SetValue(ref _crossoverTop, value);
            }
        }

        [Category("外观")]
        [Description("管径（像素），范围 2 到 64。相邻控件取相同值才能无缝拼接，建议使用偶数。")]
        [DefaultValue(PipeRenderer.DefaultPipeWidth)]
        public int PipeWidth
        {
            get { return _pipeWidth; }
            set { SetValue(ref _pipeWidth, PipeRenderer.ClampPipeWidth(value)); }
        }

        [Category("外观")]
        [Description("管壁颜色。")]
        public Color OutlineColor
        {
            get { return _outlineColor; }
            set { SetValue(ref _outlineColor, value); }
        }

        private bool ShouldSerializeOutlineColor()
        {
            return _outlineColor != PipeRenderer.DefaultOutlineColor;
        }

        private void ResetOutlineColor()
        {
            OutlineColor = PipeRenderer.DefaultOutlineColor;
        }

        [Category("外观")]
        [Description("无介质时的管内颜色。")]
        public Color EmptyColor
        {
            get { return _emptyColor; }
            set { SetValue(ref _emptyColor, value); }
        }

        private bool ShouldSerializeEmptyColor()
        {
            return _emptyColor != PipeRenderer.DefaultEmptyColor;
        }

        private void ResetEmptyColor()
        {
            EmptyColor = PipeRenderer.DefaultEmptyColor;
        }

        [Category("外观")]
        [Description("有介质时的管内颜色。")]
        public Color MediumColor
        {
            get { return _mediumColor; }
            set { SetValue(ref _mediumColor, value); }
        }

        private bool ShouldSerializeMediumColor()
        {
            return _mediumColor != PipeRenderer.DefaultMediumColor;
        }

        private void ResetMediumColor()
        {
            MediumColor = PipeRenderer.DefaultMediumColor;
        }

        [Category("介质")]
        [Description("管内是否有介质。由外部代码按设备状态设置。")]
        [DefaultValue(false)]
        public bool HasMedium
        {
            get { return _hasMedium; }
            set { SetValue(ref _hasMedium, value); }
        }

        [Category("介质")]
        [Description("介质是否正在流动。仅当 HasMedium 为 true 且 FlowStyle 不为 None 时显示流动动画。")]
        [DefaultValue(false)]
        public bool IsFlowing
        {
            get { return _isFlowing; }
            set { SetValue(ref _isFlowing, value); }
        }

        [Category("介质")]
        [Description("流入口：流动动画从该开口流向其他开口，该开口未启用时不显示动画。跨越模式下表示水平管的流入侧，只认 Left 和 Right。")]
        [DefaultValue(PipeSide.Left)]
        public PipeSide FlowInlet
        {
            get { return _flowInlet; }
            set
            {
                PipeRenderer.ValidateEnum(value, "value");
                SetValue(ref _flowInlet, value);
            }
        }

        [Category("跨越竖管")]
        [Description("跨越模式下竖管有介质时的颜色。")]
        public Color CrossMediumColor
        {
            get { return _crossMediumColor; }
            set { SetValue(ref _crossMediumColor, value); }
        }

        private bool ShouldSerializeCrossMediumColor()
        {
            return _crossMediumColor != PipeRenderer.DefaultMediumColor;
        }

        private void ResetCrossMediumColor()
        {
            CrossMediumColor = PipeRenderer.DefaultMediumColor;
        }

        [Category("跨越竖管")]
        [Description("跨越模式下竖管是否有介质。")]
        [DefaultValue(false)]
        public bool CrossHasMedium
        {
            get { return _crossHasMedium; }
            set { SetValue(ref _crossHasMedium, value); }
        }

        [Category("跨越竖管")]
        [Description("跨越模式下竖管介质是否正在流动。")]
        [DefaultValue(false)]
        public bool CrossIsFlowing
        {
            get { return _crossIsFlowing; }
            set { SetValue(ref _crossIsFlowing, value); }
        }

        [Category("跨越竖管")]
        [Description("跨越模式下竖管的流入侧，只认 Top 和 Bottom。")]
        [DefaultValue(PipeSide.Top)]
        public PipeSide CrossFlowInlet
        {
            get { return _crossFlowInlet; }
            set
            {
                PipeRenderer.ValidateEnum(value, "value");
                SetValue(ref _crossFlowInlet, value);
            }
        }

        [Category("流动动画")]
        [Description("流动动画样式：None 不显示，Dash 流动虚线，Arrow 箭头。")]
        [DefaultValue(PipeFlowStyle.Dash)]
        public PipeFlowStyle FlowStyle
        {
            get { return _flowStyle; }
            set
            {
                PipeRenderer.ValidateEnum(value, "value");
                SetValue(ref _flowStyle, value);
            }
        }

        [Category("流动动画")]
        [Description("流动速度（像素/秒），范围 1 到 1000。")]
        [DefaultValue(PipeRenderer.DefaultFlowSpeed)]
        public int FlowSpeed
        {
            get { return _flowSpeed; }
            set { SetValue(ref _flowSpeed, PipeRenderer.ClampFlowSpeed(value)); }
        }

        [Category("流动动画")]
        [Description("流动图案颜色，以 80% 不透明度绘制。")]
        public Color FlowColor
        {
            get { return _flowColor; }
            set { SetValue(ref _flowColor, value); }
        }

        private bool ShouldSerializeFlowColor()
        {
            return _flowColor != PipeRenderer.DefaultFlowColor;
        }

        private void ResetFlowColor()
        {
            FlowColor = PipeRenderer.DefaultFlowColor;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Size size = ClientSize;
            if (size.Width <= 0 || size.Height <= 0)
            {
                return;
            }

            PipeGeometry geometry = new PipeGeometry(size, _pipeWidth);
            double seconds = PipeFlowAnimator.IsRegistered(this) ? PipeFlowAnimator.ElapsedSeconds : 0D;
            FlowParameters flow = new FlowParameters(_flowStyle, _flowSpeed, _flowColor, Location, seconds);

            if (_crossover)
            {
                DrawCrossover(e.Graphics, geometry, flow);
                return;
            }

            PipeSide[] sides = GetConnectedSides();
            if (sides.Length == 0)
            {
                if (PipeRenderer.IsDesignTime(this))
                {
                    DrawEmptyPlaceholder(e.Graphics, size);
                }

                return;
            }

            if (sides.Length == 2 && sides[1] == PipeRenderer.Opposite(sides[0]))
            {
                // 直管只受厚度方向限制，用作填缝的短管也保持设置的管径。
                bool horizontal = sides[0] == PipeSide.Left || sides[0] == PipeSide.Right;
                geometry = new PipeGeometry(size, _pipeWidth, horizontal ? size.Height : size.Width);
            }

            Color fill = _hasMedium ? _mediumColor : _emptyColor;
            Color[] fills = new Color[sides.Length];
            for (int index = 0; index < fills.Length; index++)
            {
                fills[index] = fill;
            }

            PipeRenderer.DrawArms(e.Graphics, geometry, _outlineColor, sides, fills);
            if (HasConnectedFlow())
            {
                PipeRenderer.DrawFlowPath(e.Graphics, geometry, _flowInlet, GetOutlets(_flowInlet, sides), flow);
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            UpdateAnimationRegistration();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            PipeFlowAnimator.Unregister(this);
            base.OnHandleDestroyed(e);
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            UpdateAnimationRegistration();
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            UpdateAnimationRegistration();
        }

        protected override void OnLocationChanged(EventArgs e)
        {
            base.OnLocationChanged(e);
            if (HasActiveFlow())
            {
                // 图案相位取决于控件位置。
                Invalidate();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                PipeFlowAnimator.Unregister(this);
            }

            base.Dispose(disposing);
        }

        private static PipeSide[] GetOutlets(PipeSide inlet, PipeSide[] sides)
        {
            List<PipeSide> outlets = new List<PipeSide>(sides.Length);
            for (int index = 0; index < sides.Length; index++)
            {
                if (sides[index] != inlet)
                {
                    outlets.Add(sides[index]);
                }
            }

            return outlets.ToArray();
        }

        private static void DrawEmptyPlaceholder(Graphics graphics, Size size)
        {
            using (Pen pen = new Pen(Color.Gray))
            {
                pen.DashStyle = DashStyle.Dash;
                graphics.DrawRectangle(pen, 0, 0, size.Width - 1, size.Height - 1);
            }

            TextRenderer.DrawText(
                graphics,
                "无开口",
                SystemFonts.DefaultFont,
                new Rectangle(Point.Empty, size),
                Color.Gray,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }

        private void DrawCrossover(Graphics graphics, PipeGeometry geometry, FlowParameters flow)
        {
            bool verticalOver = _crossoverTop == Orientation.Vertical;
            Color horizontalFill = _hasMedium ? _mediumColor : _emptyColor;
            Color verticalFill = _crossHasMedium ? _crossMediumColor : _emptyColor;
            bool horizontalFlow = _hasMedium && _isFlowing;
            bool verticalFlow = _crossHasMedium && _crossIsFlowing;
            PipeSide horizontalInlet = _flowInlet == PipeSide.Right ? PipeSide.Right : PipeSide.Left;
            PipeSide verticalInlet = _crossFlowInlet == PipeSide.Bottom ? PipeSide.Bottom : PipeSide.Top;

            Color underFill = verticalOver ? horizontalFill : verticalFill;
            bool underFlow = verticalOver ? horizontalFlow : verticalFlow;
            PipeSide underInlet = verticalOver ? horizontalInlet : verticalInlet;
            PipeSide underOutlet = PipeRenderer.Opposite(underInlet);
            PipeRenderer.DrawArms(
                graphics,
                geometry,
                _outlineColor,
                new[] { underInlet, underOutlet },
                new[] { underFill, underFill });
            if (underFlow)
            {
                PipeRenderer.DrawFlowPath(graphics, geometry, underInlet, new[] { underOutlet }, flow);
            }

            PipeRenderer.DrawHop(graphics, geometry, _outlineColor, verticalOver ? verticalFill : horizontalFill, _crossoverTop);
            if (verticalOver ? verticalFlow : horizontalFlow)
            {
                DrawHopFlow(graphics, geometry, verticalOver ? verticalInlet : horizontalInlet, flow);
            }
        }

        /// <summary>
        /// 拱管只在两端直段上画流动图案，拱弧部分不画。
        /// </summary>
        private static void DrawHopFlow(Graphics graphics, PipeGeometry geometry, PipeSide inlet, FlowParameters flow)
        {
            PipeSide outlet = PipeRenderer.Opposite(inlet);
            PointF center = geometry.Center;
            PointF inletDirection = PipeRenderer.Direction(inlet);
            PointF outletDirection = PipeRenderer.Direction(outlet);
            PointF inletEdge = geometry.GetEdgePoint(inlet);
            PointF outletEdge = geometry.GetEdgePoint(outlet);
            float radius = PipeRenderer.GetHopRadius(geometry);

            if (Distance(inletEdge, center) > radius)
            {
                PointF arcStart = new PointF(center.X + (inletDirection.X * radius), center.Y + (inletDirection.Y * radius));
                PipeRenderer.DrawFlowSegment(graphics, inletEdge, arcStart, geometry.PipeWidth, flow);
            }

            if (Distance(outletEdge, center) > radius)
            {
                PointF arcEnd = new PointF(center.X + (outletDirection.X * radius), center.Y + (outletDirection.Y * radius));
                PipeRenderer.DrawFlowSegment(graphics, arcEnd, outletEdge, geometry.PipeWidth, flow);
            }
        }

        private static float Distance(PointF first, PointF second)
        {
            return Math.Abs(first.X - second.X) + Math.Abs(first.Y - second.Y);
        }

        private PipeSide[] GetConnectedSides()
        {
            List<PipeSide> sides = new List<PipeSide>(4);
            if (_connectLeft)
            {
                sides.Add(PipeSide.Left);
            }

            if (_connectTop)
            {
                sides.Add(PipeSide.Top);
            }

            if (_connectRight)
            {
                sides.Add(PipeSide.Right);
            }

            if (_connectBottom)
            {
                sides.Add(PipeSide.Bottom);
            }

            return sides.ToArray();
        }

        private bool HasConnectedFlow()
        {
            if (!_hasMedium || !_isFlowing)
            {
                return false;
            }

            PipeSide[] sides = GetConnectedSides();
            return sides.Length > 1 && Array.IndexOf(sides, _flowInlet) >= 0;
        }

        private bool HasActiveFlow()
        {
            if (_flowStyle == PipeFlowStyle.None)
            {
                return false;
            }

            return _crossover
                ? (_hasMedium && _isFlowing) || (_crossHasMedium && _crossIsFlowing)
                : HasConnectedFlow();
        }

        private void UpdateAnimationRegistration()
        {
            if (HasActiveFlow() && IsHandleCreated && Visible && !IsDisposed && !Disposing && !PipeRenderer.IsDesignTime(this))
            {
                PipeFlowAnimator.Register(this);
            }
            else
            {
                PipeFlowAnimator.Unregister(this);
            }
        }

        private void SetValue<T>(ref T field, T value)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
            {
                return;
            }

            field = value;
            UpdateAnimationRegistration();
            Invalidate();
        }
    }
}
