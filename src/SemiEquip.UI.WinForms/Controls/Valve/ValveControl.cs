using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SemiEquip.UI.WinForms.Controls
{
    /// <summary>
    /// 阀件控件：两通阀（水平或垂直）与三通阀，以颜色显示 ON / OFF。
    /// </summary>
    /// <remarks>
    /// 点击只触发 <see cref="ValveClick"/>，不改变 <see cref="IsOn"/>，阀状态以外部代码回写为准。
    /// 接管与 <see cref="PipeControl"/> 使用相同的拼接约定。
    /// </remarks>
    [DefaultProperty("IsOn")]
    [DefaultEvent("ValveClick")]
    [ToolboxItem(true)]
    [DesignerCategory("Code")]
    public sealed class ValveControl : Control
    {
        private static readonly Color DefaultOnColor = Color.FromArgb(34, 164, 71);
        private static readonly Color DefaultOffColor = Color.FromArgb(160, 168, 178);
        private static readonly Color DefaultBodyOutlineColor = Color.FromArgb(55, 65, 81);

        private ValveType _valveType = ValveType.TwoWay;
        private Orientation _orientation = Orientation.Horizontal;
        private PipeSide _inletSide = PipeSide.Left;
        private PipeSide _commonPort = PipeSide.Left;
        private PipeSide _offPort = PipeSide.Right;
        private PipeSide _onPort = PipeSide.Bottom;
        private bool _isOn;
        private bool _clickable = true;
        private Color _onColor = DefaultOnColor;
        private Color _offColor = DefaultOffColor;
        private Color _bodyOutlineColor = DefaultBodyOutlineColor;
        private string _valveText = string.Empty;
        private int _pipeWidth = PipeRenderer.DefaultPipeWidth;
        private Color _outlineColor = PipeRenderer.DefaultOutlineColor;
        private Color _emptyColor = PipeRenderer.DefaultEmptyColor;
        private Color _mediumColor = PipeRenderer.DefaultMediumColor;
        private bool _hasMedium;
        private bool _isFlowing;
        private PipeFlowStyle _flowStyle = PipeFlowStyle.Dash;
        private int _flowSpeed = PipeRenderer.DefaultFlowSpeed;
        private Color _flowColor = PipeRenderer.DefaultFlowColor;

        public ValveControl()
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

        /// <summary>
        /// 点击阀件时触发。控件不会自行改变 <see cref="IsOn"/>。
        /// </summary>
        [Category("阀")]
        [Description("Clickable 为 true 时点击阀件触发。控件不会自行改变 IsOn。")]
        public event EventHandler ValveClick;

        protected override Size DefaultSize
        {
            get { return new Size(64, 56); }
        }

        protected override Cursor DefaultCursor
        {
            // 不写入 Cursor 属性，避免被设计器序列化。
            get { return _clickable ? Cursors.Hand : base.DefaultCursor; }
        }

        [Category("阀")]
        [Description("阀类型：TwoWay 两通，ThreeWay 三通。切换类型不改变控件尺寸。")]
        [DefaultValue(ValveType.TwoWay)]
        public ValveType ValveType
        {
            get { return _valveType; }
            set
            {
                PipeRenderer.ValidateEnum(value, "value");
                SetValue(ref _valveType, value);
            }
        }

        [Category("阀")]
        [Description("两通阀方向。三通阀忽略此属性。")]
        [DefaultValue(Orientation.Horizontal)]
        public Orientation Orientation
        {
            get { return _orientation; }
            set
            {
                PipeRenderer.ValidateEnum(value, "value");
                SetValue(ref _orientation, value);
            }
        }

        [Category("阀")]
        [Description("两通阀的上游侧，OFF 时只有上游侧接管显示介质。水平阀取 Left 或 Right，垂直阀取 Top 或 Bottom，不匹配时按 Left 或 Top 处理。")]
        [DefaultValue(PipeSide.Left)]
        public PipeSide InletSide
        {
            get { return _inletSide; }
            set
            {
                PipeRenderer.ValidateEnum(value, "value");
                SetValue(ref _inletSide, value);
            }
        }

        // 三个端口的 setter 不检查重复：设计器逐条赋值时必然经过短暂重复的状态，抛异常会导致页面无法加载。
        [Category("阀")]
        [Description("三通阀的公共口。三个端口必须互不相同，否则显示红叉。")]
        [DefaultValue(PipeSide.Left)]
        public PipeSide CommonPort
        {
            get { return _commonPort; }
            set
            {
                PipeRenderer.ValidateEnum(value, "value");
                SetValue(ref _commonPort, value);
            }
        }

        [Category("阀")]
        [Description("三通阀 OFF 时与公共口导通的端口。")]
        [DefaultValue(PipeSide.Right)]
        public PipeSide OffPort
        {
            get { return _offPort; }
            set
            {
                PipeRenderer.ValidateEnum(value, "value");
                SetValue(ref _offPort, value);
            }
        }

        [Category("阀")]
        [Description("三通阀 ON 时与公共口导通的端口。")]
        [DefaultValue(PipeSide.Bottom)]
        public PipeSide OnPort
        {
            get { return _onPort; }
            set
            {
                PipeRenderer.ValidateEnum(value, "value");
                SetValue(ref _onPort, value);
            }
        }

        /// <summary>
        /// 获取端口配置是否有效。两通阀始终有效，三通阀要求三个端口互不相同。
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsPortConfigurationValid
        {
            get
            {
                return _valveType == ValveType.TwoWay
                    || (_commonPort != _offPort && _commonPort != _onPort && _offPort != _onPort);
            }
        }

        [Category("阀")]
        [Description("阀状态：true 为 ON，false 为 OFF。由外部代码按设备回写设置。")]
        [DefaultValue(false)]
        public bool IsOn
        {
            get { return _isOn; }
            set { SetValue(ref _isOn, value); }
        }

        [Category("阀")]
        [Description("是否响应点击。为 true 时显示手形光标并触发 ValveClick。")]
        [DefaultValue(true)]
        public bool Clickable
        {
            get { return _clickable; }
            set { SetValue(ref _clickable, value); }
        }

        [Category("外观")]
        [Description("ON 时的阀体颜色。")]
        public Color OnColor
        {
            get { return _onColor; }
            set { SetValue(ref _onColor, value); }
        }

        private bool ShouldSerializeOnColor()
        {
            return _onColor != DefaultOnColor;
        }

        private void ResetOnColor()
        {
            OnColor = DefaultOnColor;
        }

        [Category("外观")]
        [Description("OFF 时的阀体颜色。三通阀未导通的端口始终为空心。")]
        public Color OffColor
        {
            get { return _offColor; }
            set { SetValue(ref _offColor, value); }
        }

        private bool ShouldSerializeOffColor()
        {
            return _offColor != DefaultOffColor;
        }

        private void ResetOffColor()
        {
            OffColor = DefaultOffColor;
        }

        [Category("外观")]
        [Description("阀体轮廓颜色。")]
        public Color BodyOutlineColor
        {
            get { return _bodyOutlineColor; }
            set { SetValue(ref _bodyOutlineColor, value); }
        }

        private bool ShouldSerializeBodyOutlineColor()
        {
            return _bodyOutlineColor != DefaultBodyOutlineColor;
        }

        private void ResetBodyOutlineColor()
        {
            BodyOutlineColor = DefaultBodyOutlineColor;
        }

        [Category("外观")]
        [Description("位号文字，为空则不显示。颜色和字体使用 ForeColor 与 Font。")]
        [DefaultValue("")]
        public string ValveText
        {
            get { return _valveText; }
            set { SetValue(ref _valveText, value ?? string.Empty); }
        }

        [Category("接管")]
        [Description("接管管径（像素），范围 2 到 64，应与相邻 PipeControl 一致，建议使用偶数。")]
        [DefaultValue(PipeRenderer.DefaultPipeWidth)]
        public int PipeWidth
        {
            get { return _pipeWidth; }
            set { SetValue(ref _pipeWidth, PipeRenderer.ClampPipeWidth(value)); }
        }

        [Category("接管")]
        [Description("接管管壁颜色。")]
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

        [Category("接管")]
        [Description("接管无介质时的管内颜色。")]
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

        [Category("接管")]
        [Description("接管有介质时的管内颜色。")]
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

        [Category("接管")]
        [Description("上游是否有介质。")]
        [DefaultValue(false)]
        public bool HasMedium
        {
            get { return _hasMedium; }
            set { SetValue(ref _hasMedium, value); }
        }

        [Category("接管")]
        [Description("上游介质是否正在流动。只有导通时显示流动动画。")]
        [DefaultValue(false)]
        public bool IsFlowing
        {
            get { return _isFlowing; }
            set { SetValue(ref _isFlowing, value); }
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

            if (!IsPortConfigurationValid)
            {
                DrawPortError(e.Graphics, size);
                return;
            }

            PipeGeometry geometry = new PipeGeometry(size, _pipeWidth);
            PipeSide inlet = GetInlet();
            PipeSide[] ports = GetPorts(inlet);
            PipeSide? outlet = GetActiveOutlet(inlet);

            Color[] fills = new Color[ports.Length];
            for (int index = 0; index < ports.Length; index++)
            {
                bool filled = _hasMedium && (ports[index] == inlet || ports[index] == outlet);
                fills[index] = filled ? _mediumColor : _emptyColor;
            }

            PipeRenderer.DrawArms(e.Graphics, geometry, _outlineColor, ports, fills);
            if (_hasMedium && _isFlowing && outlet.HasValue)
            {
                double seconds = PipeFlowAnimator.IsRegistered(this) ? PipeFlowAnimator.ElapsedSeconds : 0D;
                FlowParameters flow = new FlowParameters(_flowStyle, _flowSpeed, _flowColor, Location, seconds);
                PipeRenderer.DrawFlowPath(e.Graphics, geometry, inlet, new[] { outlet.Value }, flow);
            }

            DrawBody(e.Graphics, geometry, ports, inlet, outlet);
            DrawValveText(e.Graphics, geometry, ports);
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            if (!_clickable)
            {
                return;
            }

            EventHandler handler = ValveClick;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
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

        private static void DrawPortError(Graphics graphics, Size size)
        {
            SmoothingMode oldMode = graphics.SmoothingMode;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen pen = new Pen(Color.Red, 2F))
            {
                graphics.DrawLine(pen, 4, 4, size.Width - 5, size.Height - 5);
                graphics.DrawLine(pen, size.Width - 5, 4, 4, size.Height - 5);
            }

            graphics.SmoothingMode = oldMode;
            TextRenderer.DrawText(
                graphics,
                "端口重复",
                SystemFonts.DefaultFont,
                new Rectangle(Point.Empty, size),
                Color.Red,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }

        private static float GetBodyHalfWidth(PipeGeometry geometry)
        {
            return (geometry.PipeWidth * 0.5F) + 6F;
        }

        private PipeSide GetInlet()
        {
            if (_valveType == ValveType.ThreeWay)
            {
                return _commonPort;
            }

            if (_orientation == Orientation.Vertical)
            {
                return _inletSide == PipeSide.Bottom ? PipeSide.Bottom : PipeSide.Top;
            }

            return _inletSide == PipeSide.Right ? PipeSide.Right : PipeSide.Left;
        }

        private PipeSide[] GetPorts(PipeSide inlet)
        {
            return _valveType == ValveType.ThreeWay
                ? new[] { _commonPort, _offPort, _onPort }
                : new[] { inlet, PipeRenderer.Opposite(inlet) };
        }

        private PipeSide? GetActiveOutlet(PipeSide inlet)
        {
            if (_valveType == ValveType.ThreeWay)
            {
                return _isOn ? _onPort : _offPort;
            }

            return _isOn ? PipeRenderer.Opposite(inlet) : (PipeSide?)null;
        }

        private void DrawBody(Graphics graphics, PipeGeometry geometry, PipeSide[] ports, PipeSide inlet, PipeSide? outlet)
        {
            float halfWidth = GetBodyHalfWidth(geometry);
            float length = halfWidth * 1.25F;
            PointF center = geometry.Center;
            SmoothingMode oldMode = graphics.SmoothingMode;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush bodyBrush = new SolidBrush(_isOn ? _onColor : _offColor))
            using (Pen outlinePen = new Pen(_bodyOutlineColor, 1.5F))
            {
                outlinePen.LineJoin = LineJoin.Round;
                for (int index = 0; index < ports.Length; index++)
                {
                    PointF direction = PipeRenderer.Direction(ports[index]);
                    float baseX = center.X + (direction.X * length);
                    float baseY = center.Y + (direction.Y * length);
                    PointF[] triangle =
                    {
                        center,
                        new PointF(baseX - (direction.Y * halfWidth), baseY + (direction.X * halfWidth)),
                        new PointF(baseX + (direction.Y * halfWidth), baseY - (direction.X * halfWidth))
                    };

                    // 三通阀未导通的端口画成空心；两通阀两侧始终同色。
                    bool hollow = _valveType == ValveType.ThreeWay && ports[index] != inlet && ports[index] != outlet;
                    graphics.FillPolygon(hollow ? Brushes.White : bodyBrush, triangle);
                    graphics.DrawPolygon(outlinePen, triangle);
                }
            }

            graphics.SmoothingMode = oldMode;
        }

        private void DrawValveText(Graphics graphics, PipeGeometry geometry, PipeSide[] ports)
        {
            if (_valveText.Length == 0)
            {
                return;
            }

            int bodyExtent = (int)Math.Ceiling(GetBodyHalfWidth(geometry)) + 3;
            int centerX = (int)geometry.CenterX;
            int centerY = (int)geometry.CenterY;
            TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
            Rectangle bounds;

            PipeSide textSide = GetTextSide(ports);
            bool threeWay = _valveType == ValveType.ThreeWay;
            if (textSide == PipeSide.Bottom)
            {
                // 高度不足时先压缩文字与阀体的间距，再由控件边缘裁剪。
                int top = Math.Max(centerY + bodyExtent - 2, Math.Min(centerY + bodyExtent, geometry.Height - Font.Height));
                bounds = new Rectangle(0, top, geometry.Width, geometry.Height - top);
                flags |= TextFormatFlags.HorizontalCenter | TextFormatFlags.Top;
            }
            else if (textSide == PipeSide.Top)
            {
                bounds = new Rectangle(0, 0, geometry.Width, Math.Min(centerY - bodyExtent + 2, Math.Max(centerY - bodyExtent, Font.Height)));
                flags |= TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom;
            }
            else if (threeWay)
            {
                // 左右空余时空间较窄，放在该侧上角，避免文字被截断。
                int pipeExtent = (geometry.PipeWidth / 2) + 2;
                bounds = textSide == PipeSide.Right
                    ? new Rectangle(centerX + pipeExtent, 0, geometry.Width - centerX - pipeExtent, centerY)
                    : new Rectangle(0, 0, centerX - pipeExtent, centerY);
                flags |= TextFormatFlags.Top | (textSide == PipeSide.Right ? TextFormatFlags.Right : TextFormatFlags.Left);
            }
            else
            {
                int left = centerX + bodyExtent;
                bounds = new Rectangle(left, 0, geometry.Width - left, geometry.Height);
                flags |= TextFormatFlags.Left | TextFormatFlags.VerticalCenter;
            }

            if (bounds.Width > 0 && bounds.Height > 0)
            {
                TextRenderer.DrawText(graphics, _valveText, Font, bounds, ForeColor, flags);
            }
        }

        private PipeSide GetTextSide(PipeSide[] ports)
        {
            if (_valveType == ValveType.TwoWay)
            {
                return _orientation == Orientation.Vertical ? PipeSide.Right : PipeSide.Bottom;
            }

            for (PipeSide side = PipeSide.Left; side <= PipeSide.Bottom; side++)
            {
                if (Array.IndexOf(ports, side) < 0)
                {
                    return side;
                }
            }

            return PipeSide.Bottom;
        }

        private bool HasActiveFlow()
        {
            return _flowStyle != PipeFlowStyle.None
                && _hasMedium
                && _isFlowing
                && IsPortConfigurationValid
                && GetActiveOutlet(GetInlet()).HasValue;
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
