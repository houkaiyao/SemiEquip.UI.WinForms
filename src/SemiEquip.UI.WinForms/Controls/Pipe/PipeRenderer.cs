using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SemiEquip.UI.WinForms.Controls
{
    /// <summary>
    /// <see cref="PipeControl"/> 与 <see cref="ValveControl"/> 共用的绘制方法与默认值。
    /// </summary>
    /// <remarks>
    /// 拼接约定：管道中心线固定在控件中心，每个开口延伸到控件边缘。
    /// 直的管段用整数坐标矩形填充并关闭抗锯齿，避免相邻控件接口处出现半透明接缝。
    /// </remarks>
    internal static class PipeRenderer
    {
        internal const int MinPipeWidth = 2;
        internal const int MaxPipeWidth = 64;
        internal const int DefaultPipeWidth = 12;
        internal const int MinFlowSpeed = 1;
        internal const int MaxFlowSpeed = 1000;
        internal const int DefaultFlowSpeed = 30;

        /// <summary>流动图案以 80% 不透明度绘制。</summary>
        internal const int FlowColorAlpha = 204;

        internal static readonly Color DefaultOutlineColor = Color.FromArgb(75, 85, 99);
        internal static readonly Color DefaultEmptyColor = Color.FromArgb(229, 231, 235);
        internal static readonly Color DefaultMediumColor = Color.FromArgb(59, 156, 255);
        internal static readonly Color DefaultFlowColor = Color.White;

        internal static int ClampPipeWidth(int value)
        {
            return Math.Max(MinPipeWidth, Math.Min(MaxPipeWidth, value));
        }

        internal static int ClampFlowSpeed(int value)
        {
            return Math.Max(MinFlowSpeed, Math.Min(MaxFlowSpeed, value));
        }

        internal static void ValidateEnum<TEnum>(TEnum value, string propertyName)
            where TEnum : struct
        {
            if (!Enum.IsDefined(typeof(TEnum), value))
            {
                throw new InvalidEnumArgumentException(propertyName, Convert.ToInt32(value), typeof(TEnum));
            }
        }

        /// <summary>
        /// 判断控件是否处于 Visual Studio 设计器中（含嵌套在设计中的父容器）。
        /// </summary>
        internal static bool IsDesignTime(Control control)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return true;
            }

            for (Control current = control; current != null; current = current.Parent)
            {
                ISite site = current.Site;
                if (site != null && site.DesignMode)
                {
                    return true;
                }
            }

            return false;
        }

        internal static PipeSide Opposite(PipeSide side)
        {
            switch (side)
            {
                case PipeSide.Left:
                    return PipeSide.Right;
                case PipeSide.Right:
                    return PipeSide.Left;
                case PipeSide.Top:
                    return PipeSide.Bottom;
                default:
                    return PipeSide.Top;
            }
        }

        /// <summary>
        /// 以端口方向为单位向量：Left = (-1, 0)，Top = (0, -1)，以此类推。
        /// </summary>
        internal static PointF Direction(PipeSide side)
        {
            switch (side)
            {
                case PipeSide.Left:
                    return new PointF(-1F, 0F);
                case PipeSide.Right:
                    return new PointF(1F, 0F);
                case PipeSide.Top:
                    return new PointF(0F, -1F);
                default:
                    return new PointF(0F, 1F);
            }
        }

        /// <summary>
        /// 绘制一组开口。只有一个开口时画封头（圆头）。
        /// </summary>
        internal static void DrawArms(Graphics graphics, PipeGeometry geometry, Color outlineColor, PipeSide[] sides, Color[] fills)
        {
            if (sides.Length == 0)
            {
                return;
            }

            if (sides.Length == 1)
            {
                DrawCap(graphics, geometry, outlineColor, sides[0], fills[0]);
                return;
            }

            SmoothingMode oldMode = graphics.SmoothingMode;
            graphics.SmoothingMode = SmoothingMode.None;
            using (SolidBrush outlineBrush = new SolidBrush(outlineColor))
            {
                for (int index = 0; index < sides.Length; index++)
                {
                    FillIfVisible(graphics, outlineBrush, GetArmRectangle(geometry, sides[index], 0));
                }
            }

            if (geometry.Inner > 0)
            {
                for (int index = 0; index < sides.Length; index++)
                {
                    using (SolidBrush fillBrush = new SolidBrush(fills[index]))
                    {
                        FillIfVisible(graphics, fillBrush, GetArmRectangle(geometry, sides[index], geometry.Wall));
                    }
                }
            }

            graphics.SmoothingMode = oldMode;
        }

        /// <summary>
        /// 绘制跨越时在上方拱起的那根管。
        /// </summary>
        internal static void DrawHop(Graphics graphics, PipeGeometry geometry, Color outlineColor, Color fillColor, Orientation over)
        {
            DrawHopPass(graphics, geometry, outlineColor, 0, geometry.PipeWidth, over);
            if (geometry.Inner > 0)
            {
                DrawHopPass(graphics, geometry, fillColor, geometry.Wall, geometry.Inner, over);
            }
        }

        /// <summary>跨越拱的半径。</summary>
        internal static float GetHopRadius(PipeGeometry geometry)
        {
            return geometry.PipeWidth * 1.15F + 2F;
        }

        /// <summary>
        /// 绘制从流入口经中心流向各出口的流动图案。
        /// </summary>
        internal static void DrawFlowPath(
            Graphics graphics,
            PipeGeometry geometry,
            PipeSide inlet,
            PipeSide[] outlets,
            FlowParameters flow)
        {
            PointF center = geometry.Center;
            DrawFlowSegment(graphics, geometry.GetEdgePoint(inlet), center, geometry.PipeWidth, flow);
            for (int index = 0; index < outlets.Length; index++)
            {
                DrawFlowSegment(graphics, center, geometry.GetEdgePoint(outlets[index]), geometry.PipeWidth, flow);
            }
        }

        /// <summary>
        /// 在一段轴向直线上绘制流动图案。图案相位按父容器坐标计算，使相邻控件首尾连续。
        /// </summary>
        internal static void DrawFlowSegment(Graphics graphics, PointF from, PointF to, int pipeWidth, FlowParameters flow)
        {
            if (flow.Style == PipeFlowStyle.None)
            {
                return;
            }

            float dx = to.X - from.X;
            float dy = to.Y - from.Y;
            double length = Math.Sqrt((dx * dx) + (dy * dy));
            if (length < 1D)
            {
                return;
            }

            float ux = (float)(dx / length);
            float uy = (float)(dy / length);
            double start = ((flow.Origin.X + from.X) * ux) + ((flow.Origin.Y + from.Y) * uy);
            double shift = flow.Seconds * flow.Speed;
            Color color = Color.FromArgb(FlowColorAlpha, flow.Color);
            SmoothingMode oldMode = graphics.SmoothingMode;

            if (flow.Style == PipeFlowStyle.Dash)
            {
                double dash = Math.Max(2, pipeWidth);
                double period = dash * 2D;
                float thickness = Math.Max(2F, pipeWidth * 0.32F);
                bool horizontal = Math.Abs(ux) > 0.5F;
                graphics.SmoothingMode = SmoothingMode.None;
                using (SolidBrush brush = new SolidBrush(color))
                {
                    for (long k = (long)Math.Floor((start - shift - dash) / period) + 1L; ; k++)
                    {
                        double offset = shift + (k * period) - start;
                        if (offset >= length)
                        {
                            break;
                        }

                        double a = Math.Max(0D, offset);
                        double b = Math.Min(length, offset + dash);
                        if (b <= a)
                        {
                            continue;
                        }

                        float x1 = from.X + (float)(ux * a);
                        float y1 = from.Y + (float)(uy * a);
                        float x2 = from.X + (float)(ux * b);
                        float y2 = from.Y + (float)(uy * b);
                        RectangleF rectangle = horizontal
                            ? new RectangleF(Math.Min(x1, x2), from.Y - (thickness / 2F), Math.Abs(x2 - x1), thickness)
                            : new RectangleF(from.X - (thickness / 2F), Math.Min(y1, y2), thickness, Math.Abs(y2 - y1));
                        graphics.FillRectangle(brush, rectangle);
                    }
                }
            }
            else
            {
                double spacing = pipeWidth * 2.6D;
                float arm = pipeWidth * 0.28F;
                float px = -uy;
                float py = ux;
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen pen = new Pen(color, Math.Max(1.5F, pipeWidth * 0.14F)))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    pen.LineJoin = LineJoin.Miter;
                    for (long k = (long)Math.Ceiling((start - shift - arm) / spacing); ; k++)
                    {
                        double offset = shift + (k * spacing) - start;
                        if (offset > length + arm)
                        {
                            break;
                        }

                        float cx = from.X + (float)(ux * offset);
                        float cy = from.Y + (float)(uy * offset);
                        PointF[] chevron =
                        {
                            new PointF(cx - (ux * arm) + (px * arm), cy - (uy * arm) + (py * arm)),
                            new PointF(cx, cy),
                            new PointF(cx - (ux * arm) - (px * arm), cy - (uy * arm) - (py * arm))
                        };
                        graphics.DrawLines(pen, chevron);
                    }
                }
            }

            graphics.SmoothingMode = oldMode;
        }

        private static void DrawCap(Graphics graphics, PipeGeometry geometry, Color outlineColor, PipeSide side, Color fillColor)
        {
            SmoothingMode oldMode = graphics.SmoothingMode;
            PixelOffsetMode oldOffset = graphics.PixelOffsetMode;
            using (SolidBrush outlineBrush = new SolidBrush(outlineColor))
            using (SolidBrush fillBrush = new SolidBrush(fillColor))
            {
                graphics.SmoothingMode = SmoothingMode.None;
                FillIfVisible(graphics, outlineBrush, GetCapRectangle(geometry, side, 0));
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.PixelOffsetMode = PixelOffsetMode.Half;
                graphics.FillEllipse(outlineBrush, geometry.BandLeft, geometry.BandTop, geometry.PipeWidth, geometry.PipeWidth);
                graphics.PixelOffsetMode = oldOffset;
                if (geometry.Inner > 0)
                {
                    graphics.SmoothingMode = SmoothingMode.None;
                    FillIfVisible(graphics, fillBrush, GetCapRectangle(geometry, side, geometry.Wall));
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.PixelOffsetMode = PixelOffsetMode.Half;
                    graphics.FillEllipse(
                        fillBrush,
                        geometry.BandLeft + geometry.Wall,
                        geometry.BandTop + geometry.Wall,
                        geometry.Inner,
                        geometry.Inner);
                    graphics.PixelOffsetMode = oldOffset;
                }
            }

            graphics.SmoothingMode = oldMode;
        }

        private static void DrawHopPass(Graphics graphics, PipeGeometry geometry, Color color, int inset, int penWidth, Orientation over)
        {
            float radius = GetHopRadius(geometry);
            float cx = geometry.CenterX;
            float cy = geometry.CenterY;
            int thickness = geometry.PipeWidth - (2 * inset);
            SmoothingMode oldMode = graphics.SmoothingMode;
            PixelOffsetMode oldOffset = graphics.PixelOffsetMode;
            using (SolidBrush brush = new SolidBrush(color))
            using (Pen pen = new Pen(color, penWidth))
            {
                graphics.SmoothingMode = SmoothingMode.None;
                if (over == Orientation.Vertical)
                {
                    int topEnd = (int)Math.Round(cy - radius);
                    int bottomStart = (int)Math.Round(cy + radius);
                    FillIfVisible(graphics, brush, new Rectangle(geometry.BandLeft + inset, 0, thickness, topEnd));
                    FillIfVisible(graphics, brush, new Rectangle(geometry.BandLeft + inset, bottomStart, thickness, geometry.Height - bottomStart));
                }
                else
                {
                    int leftEnd = (int)Math.Round(cx - radius);
                    int rightStart = (int)Math.Round(cx + radius);
                    FillIfVisible(graphics, brush, new Rectangle(0, geometry.BandTop + inset, leftEnd, thickness));
                    FillIfVisible(graphics, brush, new Rectangle(rightStart, geometry.BandTop + inset, geometry.Width - rightStart, thickness));
                }

                // 拱弧与直段垂直相接，连同一小段直管作为一条路径绘制，由圆角连接补齐转角。
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.PixelOffsetMode = PixelOffsetMode.Half;
                RectangleF arcBounds = new RectangleF(cx - radius, cy - radius, radius * 2F, radius * 2F);
                float lead = radius + (geometry.PipeWidth / 2F);
                using (GraphicsPath path = new GraphicsPath())
                {
                    if (over == Orientation.Vertical)
                    {
                        path.AddLine(cx, cy - lead, cx, cy - radius);
                        path.AddArc(arcBounds, -90F, 180F);
                        path.AddLine(cx, cy + radius, cx, cy + lead);
                    }
                    else
                    {
                        path.AddLine(cx - lead, cy, cx - radius, cy);
                        path.AddArc(arcBounds, 180F, 180F);
                        path.AddLine(cx + radius, cy, cx + lead, cy);
                    }

                    pen.LineJoin = LineJoin.Round;
                    graphics.DrawPath(pen, path);
                }

                graphics.PixelOffsetMode = oldOffset;
            }

            graphics.SmoothingMode = oldMode;
        }

        private static Rectangle GetArmRectangle(PipeGeometry geometry, PipeSide side, int inset)
        {
            int thickness = geometry.PipeWidth - (2 * inset);
            int left = geometry.BandLeft;
            int top = geometry.BandTop;
            int pipeWidth = geometry.PipeWidth;
            switch (side)
            {
                case PipeSide.Left:
                    return new Rectangle(0, top + inset, left + pipeWidth - inset, thickness);
                case PipeSide.Right:
                    return new Rectangle(left + inset, top + inset, geometry.Width - (left + inset), thickness);
                case PipeSide.Top:
                    return new Rectangle(left + inset, 0, thickness, top + pipeWidth - inset);
                default:
                    return new Rectangle(left + inset, top + inset, thickness, geometry.Height - (top + inset));
            }
        }

        private static Rectangle GetCapRectangle(PipeGeometry geometry, PipeSide side, int inset)
        {
            int thickness = geometry.PipeWidth - (2 * inset);
            int middleX = geometry.BandLeft + (geometry.PipeWidth / 2);
            int middleY = geometry.BandTop + (geometry.PipeWidth / 2);
            switch (side)
            {
                case PipeSide.Left:
                    return new Rectangle(0, geometry.BandTop + inset, middleX, thickness);
                case PipeSide.Right:
                    return new Rectangle(middleX, geometry.BandTop + inset, geometry.Width - middleX, thickness);
                case PipeSide.Top:
                    return new Rectangle(geometry.BandLeft + inset, 0, thickness, middleY);
                default:
                    return new Rectangle(geometry.BandLeft + inset, middleY, thickness, geometry.Height - middleY);
            }
        }

        private static void FillIfVisible(Graphics graphics, Brush brush, Rectangle rectangle)
        {
            if (rectangle.Width > 0 && rectangle.Height > 0)
            {
                graphics.FillRectangle(brush, rectangle);
            }
        }
    }

    /// <summary>
    /// 一次绘制所用的管道几何：管径、壁厚和管带位置，全部为整数像素。
    /// </summary>
    internal struct PipeGeometry
    {
        internal PipeGeometry(Size size, int pipeWidth)
            : this(size, pipeWidth, Math.Min(size.Width, size.Height))
        {
        }

        /// <param name="size">控件尺寸。</param>
        /// <param name="pipeWidth">设置的管径。</param>
        /// <param name="availableThickness">管径可用的最大厚度。直管只受厚度方向限制，长度小于管径时管径不变。</param>
        internal PipeGeometry(Size size, int pipeWidth, int availableThickness)
        {
            Width = size.Width;
            Height = size.Height;
            PipeWidth = Math.Max(1, Math.Min(pipeWidth, availableThickness));
            Wall = PipeWidth <= 3 ? 1 : Math.Max(1, (int)Math.Round(PipeWidth * 0.14D, MidpointRounding.AwayFromZero));
            BandLeft = (size.Width - PipeWidth) / 2;
            BandTop = (size.Height - PipeWidth) / 2;
        }

        internal int Width { get; }

        internal int Height { get; }

        /// <summary>实际绘制的管径：不超过控件可用的厚度。</summary>
        internal int PipeWidth { get; }

        internal int Wall { get; }

        /// <summary>竖向管带左边缘 X。</summary>
        internal int BandLeft { get; }

        /// <summary>横向管带上边缘 Y。</summary>
        internal int BandTop { get; }

        internal int Inner
        {
            get { return Math.Max(0, PipeWidth - (2 * Wall)); }
        }

        internal float CenterX
        {
            get { return BandLeft + (PipeWidth / 2F); }
        }

        internal float CenterY
        {
            get { return BandTop + (PipeWidth / 2F); }
        }

        internal PointF Center
        {
            get { return new PointF(CenterX, CenterY); }
        }

        internal PointF GetEdgePoint(PipeSide side)
        {
            switch (side)
            {
                case PipeSide.Left:
                    return new PointF(0F, CenterY);
                case PipeSide.Right:
                    return new PointF(Width, CenterY);
                case PipeSide.Top:
                    return new PointF(CenterX, 0F);
                default:
                    return new PointF(CenterX, Height);
            }
        }
    }

    /// <summary>
    /// 一次流动图案绘制所需的参数。
    /// </summary>
    internal struct FlowParameters
    {
        internal FlowParameters(PipeFlowStyle style, int speed, Color color, Point origin, double seconds)
        {
            Style = style;
            Speed = speed;
            Color = color;
            Origin = origin;
            Seconds = seconds;
        }

        internal PipeFlowStyle Style { get; }

        internal int Speed { get; }

        internal Color Color { get; }

        /// <summary>控件在父容器中的位置，用于计算跨控件连续的图案相位。</summary>
        internal Point Origin { get; }

        internal double Seconds { get; }
    }
}
