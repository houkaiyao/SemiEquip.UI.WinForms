using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SemiEquip.UI.WinForms.Controls
{
    /// <summary>A simplified top-view load port. Loaded represents docked with the door open.</summary>
    [ToolboxItem(true)]
    [DefaultProperty("State")]
    [DefaultEvent("StateChanged")]
    [DesignerCategory("Code")]
    public class LoadPortControl : Control
    {
        private LoadPortState _state;
        private string _foupText = "LP1";
        private bool _showFoupText = true;
        private bool _showStateText = true;
        private float _rotationAngle;
        private int _contentPadding = 2;
        private string _carrierId = string.Empty;
        private bool _isAlarm;
        private Color _foupColor = Color.FromArgb(223, 169, 70);
        private static readonly Color Ink = Color.FromArgb(43, 61, 78);
        private static readonly Color Muted = Color.FromArgb(111, 129, 145);
        private static readonly RectangleF PlateBounds = new RectangleF(30, 68, 220, 180);
        // Include the plate outline; removed headings/IDs must not reserve canvas space.
        private static readonly RectangleF BodyBounds = new RectangleF(29, 67, 222, 182);
        private static readonly RectangleF StatusBounds = new RectangleF(100, 252, 110, 28);

        public LoadPortControl()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
                | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(280, 300);
            MinimumSize = new Size(70, 75);
            UpdateAccessibleDescription();
        }

        [Category("LoadPort"), DefaultValue(LoadPortState.Empty)]
        [Description("Empty：未放置；Placed：已放置、门关闭；Loaded：已对接、门打开。")]
        public LoadPortState State
        {
            get { return _state; }
            set
            {
                if (!Enum.IsDefined(typeof(LoadPortState), value))
                    throw new InvalidEnumArgumentException("value", (int)value, typeof(LoadPortState));
                if (_state == value) return;
                _state = value;
                UpdateAccessibleDescription();
                Invalidate();
                OnStateChanged(EventArgs.Empty);
            }
        }

        [Category("LoadPort"), DefaultValue("LP1")]
        [Description("工位标注，例如 LP1、LP2，按原文显示，不添加 FOUP 前缀。空工位也显示在虚线框内。")]
        public string FoupText
        {
            get { return _foupText; }
            set
            {
                string text = value ?? string.Empty;
                if (_foupText == text) return;
                _foupText = text;
                Invalidate();
            }
        }

        [Category("LoadPort"), DefaultValue(true)]
        [Description("是否显示工位标注 FoupText，不影响 FOUP 图形。")]
        public bool ShowFoupText
        {
            get { return _showFoupText; }
            set { if (_showFoupText == value) return; _showFoupText = value; Invalidate(); }
        }

        [Category("LoadPort"), DefaultValue(true)]
        [Description("是否显示底部状态文字（未放置、已放置、已加载）及状态圆点。隐藏后释放其绘制空间，不改变实际状态。")]
        public bool ShowStateText
        {
            get { return _showStateText; }
            set { if (_showStateText == value) return; _showStateText = value; Invalidate(); }
        }

        [Category("LoadPort"), DefaultValue(2)]
        [Description("实际渲染范围与控件边缘之间的最小内边距，单位为像素，默认 2。保持等比缩放；宽高比不同或旋转后可产生额外留白。")]
        public int ContentPadding
        {
            get { return _contentPadding; }
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException("value", "内边距不能小于 0。");
                if (_contentPadding == value) return;
                _contentPadding = value;
                Invalidate();
            }
        }

        [Category("LoadPort"), DefaultValue(0f), DisplayName("渲染角度 (RotationAngle)")]
        [Description("整体顺时针渲染角度，包含图形和文字。0 朝上、90 朝右、180 朝下、270 朝左；支持任意有限角度，自动归一化至 [0, 360)。不修改控件尺寸。")]
        public float RotationAngle
        {
            get { return _rotationAngle; }
            set
            {
                if (float.IsNaN(value) || float.IsInfinity(value))
                    throw new ArgumentOutOfRangeException("value", "渲染角度必须为有限数值。");
                float normalized = value % 360f;
                if (normalized < 0) normalized += 360f;
                // A tiny negative float can round to exactly 360 when adding a turn.
                if (normalized >= 360f) normalized = 0;
                if (_rotationAngle == normalized) return;
                _rotationAngle = normalized;
                Invalidate();
            }
        }

        // Keep existing callers and saved designers source-compatible, but expose only
        // the single combined text property in the property grid and new serialization.
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PortName
        {
            get { return _foupText; }
            set { FoupText = value; }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Description("仅为兼容旧代码保留载具编号数据，不再绘制或在设计器中保存。")]
        public string CarrierId
        {
            get { return _carrierId; }
            set { _carrierId = value ?? string.Empty; }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Description("仅为兼容旧代码保留报警数据，不再绘制报警标注或在设计器中保存。")]
        public bool IsAlarm
        {
            get { return _isAlarm; }
            set { _isAlarm = value; }
        }

        [Category("LoadPort"), DefaultValue(typeof(Color), "223, 169, 70")]
        public Color FoupColor
        {
            get { return _foupColor; }
            set { if (_foupColor == value) return; _foupColor = value; Invalidate(); }
        }

        [Browsable(false)]
        public string StateText
        {
            get { return _state == LoadPortState.Empty ? "未放置" : _state == LoadPortState.Placed ? "已放置" : "已加载"; }
        }

        [Category("LoadPort")]
        public event EventHandler StateChanged;

        protected virtual void OnStateChanged(EventArgs e)
        {
            EventHandler handler = StateChanged;
            if (handler != null) handler(this, e);
        }

        private void UpdateAccessibleDescription()
        {
            AccessibleDescription = StateText;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // Use doubles for subtraction: int.MaxValue padding must not overflow.
            double width = ClientSize.Width - 2d * _contentPadding;
            double height = ClientSize.Height - 2d * _contentPadding;
            if (width >= 2 && height >= 2)
            {
                Graphics g = e.Graphics;
                GraphicsState saved = g.Save();
                try
                {
                    float scale = ApplyRenderTransform(g, width, height);
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                    DrawContent(g, scale);
                }
                finally { g.Restore(saved); }
            }
            // Paint subscribers draw overlays in normal client coordinates.
            base.OnPaint(e);
        }

        private float ApplyRenderTransform(Graphics g, double width, double height)
        {
            RectangleF content = _showStateText ? RectangleF.Union(BodyBounds, StatusBounds) : BodyBounds;
            double radians = _rotationAngle * Math.PI / 180;
            double cosine = Math.Abs(Math.Cos(radians));
            double sine = Math.Abs(Math.Sin(radians));
            double rotatedWidth = content.Width * cosine + content.Height * sine;
            double rotatedHeight = content.Width * sine + content.Height * cosine;
            float scale = (float)Math.Min(width / rotatedWidth, height / rotatedHeight);
            g.TranslateTransform(ClientSize.Width / 2f, ClientSize.Height / 2f);
            g.RotateTransform(_rotationAngle);
            g.ScaleTransform(scale, scale);
            g.TranslateTransform(-(content.Left + content.Width / 2), -(content.Top + content.Height / 2));
            return scale;
        }

        private void DrawContent(Graphics g, float scale)
        {
            DrawLoadPort(g);
            if (_state != LoadPortState.Empty) DrawFoup(g);
            else
            {
                using (Pen pen = new Pen(Color.FromArgb(171, 185, 197), 1.4f))
                {
                    // Subpixel rotated dash segments can stall GDI+ at extreme zoom-out.
                    pen.DashStyle = pen.Width * scale >= 1 ? DashStyle.Dash : DashStyle.Solid;
                    g.DrawRectangle(pen, 66, 118, 148, 116);
                }
            }

            if (_showFoupText && 15 * scale >= 1)
            {
                float textTop = _state == LoadPortState.Loaded ? 141 : 181;
                TextAt(g, _foupText, 74, textTop, 132, 25, 15, FontStyle.Bold, Ink, true);
            }
            if (_showStateText && 14 * scale >= 1) DrawStatus(g);
        }

        private void DrawStatus(Graphics g)
        {
            Color accent = _state == LoadPortState.Empty ? Muted
                : _state == LoadPortState.Placed ? Color.FromArgb(45, 115, 199) : Color.FromArgb(25, 139, 111);
            using (SolidBrush brush = new SolidBrush(accent)) g.FillEllipse(brush, 106, 263, 7, 7);
            TextAt(g, StateText, 119, 252, 78, 28, 14, FontStyle.Bold, accent);
        }

        private void DrawLoadPort(Graphics g)
        {
            // Top view: the equipment side is at the top. The plate and interface stay fixed.
            Box(g, PlateBounds, Color.FromArgb(243, 246, 249), Color.FromArgb(161, 175, 188), 6);
            Box(g, new RectangleF(75, 68, 130, 8), Color.FromArgb(108, 124, 140), Color.FromArgb(108, 124, 140), 2);
        }

        private void DrawFoup(Graphics g)
        {
            bool loaded = _state == LoadPortState.Loaded;
            float top = loaded ? 78 : 118;
            Color edge = ControlPaint.Dark(_foupColor, .15f);
            Box(g, new RectangleF(66, top, 148, 116), ControlPaint.Light(_foupColor, .7f), edge, 12);
            // A single top handle identifies the carrier, without perspective or wafer detail.
            Box(g, new RectangleF(118, top + 32, 44, 13), _foupColor, edge, 3);
            Color interfaceColor = loaded ? Color.FromArgb(25, 139, 111) : edge;
            using (Pen pen = new Pen(interfaceColor, 4))
                g.DrawLine(pen, 83, top + 2, 197, top + 2);
        }

        private static void Box(Graphics g, RectangleF rect, Color fill, Color border, float radius)
        {
            using (GraphicsPath path = new GraphicsPath())
            using (SolidBrush brush = new SolidBrush(fill))
            using (Pen pen = new Pen(border))
            {
                float d = radius * 2;
                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }
        }

        private void TextAt(Graphics g, string text, float x, float y, float width, float height,
            float size, FontStyle style, Color color, bool centered = false)
        {
            if (string.IsNullOrEmpty(text)) return;
            using (Font font = new Font(Font.FontFamily, size, style, GraphicsUnit.Pixel))
            using (SolidBrush brush = new SolidBrush(color))
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = centered ? StringAlignment.Center : StringAlignment.Near;
                format.LineAlignment = StringAlignment.Center;
                format.Trimming = StringTrimming.EllipsisCharacter;
                format.FormatFlags = StringFormatFlags.NoWrap;
                g.DrawString(text, font, brush, new RectangleF(x, y, width, height), format);
            }
        }
    }
}
