using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SemiEquip.UI.WinForms.Controls
{
    /// <summary>
    /// Displays an inner process bath with optional outer overflow baths.
    /// </summary>
    [DefaultProperty("OuterBathEnabled")]
    [ToolboxItem(true)]
    [DesignerCategory("Code")]
    public sealed class BathLineControl : Control
    {
        private const int DefaultSensorPanelWidth = 92;
        private const int BathTextGap = 4;
        private const string DefaultLevelTextFormat = "{0:0}";
        private const int ChemicalTagPaddingX = 8;
        private const int ChemicalTagPaddingY = 2;
        private static readonly Color DefaultOutlineColor = Color.FromArgb(24, 103, 150);

        private bool _outerBathEnabled = true;
        private Color _outlineColor = DefaultOutlineColor;
        private float _outlineWidth = 2F;
        private Color _chemicalColor = Color.LightSkyBlue;
        private Color _chemicalForeColor = Color.Empty;
        private string _chemicalText = string.Empty;
        private string _bathText = string.Empty;
        private Color _bathForeColor = Color.Black;
        private Font _bathFont;
        private Font _chemicalFont;
        private BathLevelSource _levelSource = BathLevelSource.None;
        private float _sensorLevelLL = 10F;
        private float _sensorLevelL = 30F;
        private float _sensorLevelH = 80F;
        private float _sensorLevelHH = 95F;
        private string _levelTextFormat = DefaultLevelTextFormat;
        private Font _levelFont;
        private Color _levelForeColor = Color.Black;
        private float _levelValue;
        private float _levelMax = 100F;
        private float _levelDisplayStep = 50F;
        private float _levelDisplayHysteresis = 15F;
        private float _levelDisplayValue;
        private bool _innerSensorVisible = true;
        private bool _outerSensorVisible = true;
        private int _sensorPanelWidth = DefaultSensorPanelWidth;
        private Color _sensorOnColor = Color.LimeGreen;
        private Color _sensorOffColor = Color.DimGray;
        private bool _innerLLSensor;
        private bool _innerLSensor;
        private bool _innerHSensor;
        private bool _innerHHSensor;
        private bool _outerLLSensor;
        private bool _outerLSensor;
        private bool _outerHSensor;
        private bool _outerHHSensor;

        public BathLineControl()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor |
                ControlStyles.UserPaint,
                true);

            BackColor = Color.Transparent;
            MinimumSize = new Size(80, 50);
            Size = new Size(500, 300);
        }

        [Category("Appearance")]
        [Description("Determines whether the outer overflow baths are drawn.")]
        [DefaultValue(true)]
        public bool OuterBathEnabled
        {
            get { return _outerBathEnabled; }
            set
            {
                if (_outerBathEnabled == value)
                {
                    return;
                }

                _outerBathEnabled = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [Description("Color used to draw the bath outline.")]
        public Color OutlineColor
        {
            get { return _outlineColor; }
            set
            {
                if (_outlineColor == value)
                {
                    return;
                }

                _outlineColor = value;
                Invalidate();
            }
        }

        private bool ShouldSerializeOutlineColor()
        {
            return _outlineColor != DefaultOutlineColor;
        }

        private void ResetOutlineColor()
        {
            OutlineColor = DefaultOutlineColor;
        }

        [Category("Appearance")]
        [Description("Width of the bath outline in pixels.")]
        [DefaultValue(2F)]
        public float OutlineWidth
        {
            get { return _outlineWidth; }
            set
            {
                float normalizedValue = value < 1F ? 1F : value;
                if (_outlineWidth == normalizedValue)
                {
                    return;
                }

                _outlineWidth = normalizedValue;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [Description("Color of the chemical type: background of the chemical name tag below the bath, and the liquid color when LevelSource is Sensor or Analog.")]
        [DefaultValue(typeof(Color), "LightSkyBlue")]
        public Color ChemicalColor
        {
            get { return _chemicalColor; }
            set
            {
                if (_chemicalColor == value)
                {
                    return;
                }

                _chemicalColor = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [Description("Chemical name displayed as a colored tag centered below the bath.")]
        [DefaultValue("")]
        public string ChemicalText
        {
            get { return _chemicalText; }
            set
            {
                string normalizedValue = value ?? string.Empty;
                if (_chemicalText == normalizedValue)
                {
                    return;
                }

                _chemicalText = normalizedValue;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [Description("Bath name displayed centered above the bath.")]
        [DefaultValue("")]
        public string BathText
        {
            get { return _bathText; }
            set
            {
                string normalizedValue = value ?? string.Empty;
                if (_bathText == normalizedValue)
                {
                    return;
                }

                _bathText = normalizedValue;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [Description("Color of the bath name text.")]
        [DefaultValue(typeof(Color), "Black")]
        public Color BathForeColor
        {
            get { return _bathForeColor; }
            set
            {
                if (_bathForeColor == value)
                {
                    return;
                }

                _bathForeColor = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [Description("Font of the bath name text. Uses the control Font when not set.")]
        public Font BathFont
        {
            get { return _bathFont ?? Font; }
            set
            {
                if (object.Equals(_bathFont, value))
                {
                    return;
                }

                _bathFont = value;
                Invalidate();
            }
        }

        private bool ShouldSerializeBathFont()
        {
            return _bathFont != null;
        }

        private void ResetBathFont()
        {
            BathFont = null;
        }

        [Category("Appearance")]
        [Description("Font of the chemical description text. Uses the control Font when not set.")]
        public Font ChemicalFont
        {
            get { return _chemicalFont ?? Font; }
            set
            {
                if (object.Equals(_chemicalFont, value))
                {
                    return;
                }

                _chemicalFont = value;
                Invalidate();
            }
        }

        private bool ShouldSerializeChemicalFont()
        {
            return _chemicalFont != null;
        }

        private void ResetChemicalFont()
        {
            ChemicalFont = null;
        }

        [Category("Appearance")]
        [Description("Color of the chemical name text. Empty selects black or white automatically for contrast with ChemicalColor.")]
        [DefaultValue(typeof(Color), "")]
        public Color ChemicalForeColor
        {
            get { return _chemicalForeColor; }
            set
            {
                if (_chemicalForeColor == value)
                {
                    return;
                }

                _chemicalForeColor = value;
                Invalidate();
            }
        }

        [Category("Level")]
        [Description("Source of the liquid drawn in the inner bath. None: no liquid. Sensor: filled up to the highest inner capacitive sensor that is on. Analog: filled from the N2 analog LevelValue, with the level value text.")]
        [DefaultValue(BathLevelSource.None)]
        public BathLevelSource LevelSource
        {
            get { return _levelSource; }
            set
            {
                if (!System.Enum.IsDefined(typeof(BathLevelSource), value))
                {
                    throw new InvalidEnumArgumentException("value", (int)value, typeof(BathLevelSource));
                }

                if (_levelSource == value)
                {
                    return;
                }

                _levelSource = value;
                Invalidate();
            }
        }

        [Category("Level")]
        [Description("Height of the inner LL sensor as a percentage of the inner bath height (0-100). Used when LevelSource is Sensor.")]
        [DefaultValue(10F)]
        public float SensorLevelLL
        {
            get { return _sensorLevelLL; }
            set { SetSensorLevel(ref _sensorLevelLL, value, "SensorLevelLL"); }
        }

        [Category("Level")]
        [Description("Height of the inner L sensor as a percentage of the inner bath height (0-100). Used when LevelSource is Sensor.")]
        [DefaultValue(30F)]
        public float SensorLevelL
        {
            get { return _sensorLevelL; }
            set { SetSensorLevel(ref _sensorLevelL, value, "SensorLevelL"); }
        }

        [Category("Level")]
        [Description("Height of the inner H sensor as a percentage of the inner bath height (0-100). Used when LevelSource is Sensor.")]
        [DefaultValue(80F)]
        public float SensorLevelH
        {
            get { return _sensorLevelH; }
            set { SetSensorLevel(ref _sensorLevelH, value, "SensorLevelH"); }
        }

        [Category("Level")]
        [Description("Height of the inner HH sensor as a percentage of the inner bath height (0-100). Used when LevelSource is Sensor.")]
        [DefaultValue(95F)]
        public float SensorLevelHH
        {
            get { return _sensorLevelHH; }
            set { SetSensorLevel(ref _sensorLevelHH, value, "SensorLevelHH"); }
        }

        private void SetSensorLevel(ref float field, float value, string propertyName)
        {
            if (float.IsNaN(value) || value < 0F || value > 100F)
            {
                throw new System.ArgumentOutOfRangeException("value", value, propertyName + " must be between 0 and 100.");
            }

            if (field == value)
            {
                return;
            }

            field = value;
            if (_levelSource == BathLevelSource.Sensor)
            {
                Invalidate();
            }
        }

        [Category("Level")]
        [Description("Composite format for the level value shown in the liquid, e.g. \"{0:0} Pa\". {0} is the raw LevelValue from the PLC. Empty hides the text.")]
        [DefaultValue(DefaultLevelTextFormat)]
        public string LevelTextFormat
        {
            get { return _levelTextFormat; }
            set
            {
                string normalizedValue = value ?? string.Empty;
                if (_levelTextFormat == normalizedValue)
                {
                    return;
                }

                if (normalizedValue.Length > 0)
                {
                    try
                    {
                        string.Format(System.Globalization.CultureInfo.CurrentCulture, normalizedValue, 0F);
                    }
                    catch (System.FormatException ex)
                    {
                        throw new System.ArgumentException("LevelTextFormat is not a valid composite format string.", "value", ex);
                    }
                }

                _levelTextFormat = normalizedValue;
                Invalidate();
            }
        }

        [Category("Level")]
        [Description("Font of the level value text. Uses the control Font when not set.")]
        public Font LevelFont
        {
            get { return _levelFont ?? Font; }
            set
            {
                if (object.Equals(_levelFont, value))
                {
                    return;
                }

                _levelFont = value;
                Invalidate();
            }
        }

        private bool ShouldSerializeLevelFont()
        {
            return _levelFont != null;
        }

        private void ResetLevelFont()
        {
            LevelFont = null;
        }

        [Category("Level")]
        [Description("Color of the level value text.")]
        [DefaultValue(typeof(Color), "Black")]
        public Color LevelForeColor
        {
            get { return _levelForeColor; }
            set
            {
                if (_levelForeColor == value)
                {
                    return;
                }

                _levelForeColor = value;
                Invalidate();
            }
        }

        [Category("Level")]
        [Description("Raw analog liquid level of the inner bath from the PLC. Rendered as LevelDisplayValue / LevelMax of the inner bath height; values above LevelMax are drawn as full and values below 0 as empty.")]
        [DefaultValue(0F)]
        public float LevelValue
        {
            get { return _levelValue; }
            set
            {
                float normalizedValue = float.IsNaN(value) ? 0F : value;
                if (_levelValue == normalizedValue)
                {
                    return;
                }

                bool analog = _levelSource == BathLevelSource.Analog;
                string oldText = analog ? GetLevelText() : string.Empty;
                _levelValue = normalizedValue;
                UpdateLevelDisplayValue(false);

                // The level text shows the raw value, so repaint when the formatted text changes even if the liquid height does not.
                if (analog && GetLevelText() != oldText)
                {
                    Invalidate();
                }
            }
        }

        [Category("Level")]
        [Description("Step used to round LevelValue for display, e.g. 50 shows 1940 as 1950. 0 disables rounding. Display only; LevelValue keeps the raw PLC value.")]
        [DefaultValue(50F)]
        public float LevelDisplayStep
        {
            get { return _levelDisplayStep; }
            set
            {
                ValidateNonNegativeFinite(value, "LevelDisplayStep");
                if (_levelDisplayStep == value)
                {
                    return;
                }

                _levelDisplayStep = value;
                UpdateLevelDisplayValue(true);
            }
        }

        [Category("Level")]
        [Description("Extra distance beyond half a step that LevelValue must move before the displayed step changes. Prevents flicker when the level rests on a rounding boundary. Recommended to stay at or below half of LevelDisplayStep.")]
        [DefaultValue(15F)]
        public float LevelDisplayHysteresis
        {
            get { return _levelDisplayHysteresis; }
            set
            {
                ValidateNonNegativeFinite(value, "LevelDisplayHysteresis");
                if (_levelDisplayHysteresis == value)
                {
                    return;
                }

                _levelDisplayHysteresis = value;
                UpdateLevelDisplayValue(true);
            }
        }

        /// <summary>
        /// Gets the level value actually rendered after rounding and hysteresis.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float LevelDisplayValue
        {
            get { return _levelDisplayValue; }
        }

        [Category("Level")]
        [Description("PLC value that corresponds to a full inner bath, in the same unit as LevelValue. Must be a finite value greater than 0.")]
        [DefaultValue(100F)]
        public float LevelMax
        {
            get { return _levelMax; }
            set
            {
                // The PLC range can be in any unit (counts, mm, m), so any positive maximum is valid.
                if (float.IsNaN(value) || float.IsInfinity(value) || value <= 0F)
                {
                    throw new System.ArgumentOutOfRangeException("value", value, "LevelMax must be a finite value greater than 0.");
                }

                if (_levelMax == value)
                {
                    return;
                }

                _levelMax = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets the rendered fill ratio of the inner bath in the range 0 to 1 for the current <see cref="LevelSource"/>.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float LevelRatio
        {
            get
            {
                switch (_levelSource)
                {
                    case BathLevelSource.Analog:
                        return GetAnalogRatio();
                    case BathLevelSource.Sensor:
                        return GetSensorRatio();
                    default:
                        return 0F;
                }
            }
        }

        private float GetAnalogRatio()
        {
            float ratio = _levelDisplayValue / _levelMax;
            if (ratio <= 0F)
            {
                return 0F;
            }

            return ratio >= 1F ? 1F : ratio;
        }

        /// <summary>
        /// Uses the height of the highest inner sensor that is on; all off means an empty bath.
        /// </summary>
        private float GetSensorRatio()
        {
            float percent = 0F;
            if (_innerLLSensor && _sensorLevelLL > percent)
            {
                percent = _sensorLevelLL;
            }

            if (_innerLSensor && _sensorLevelL > percent)
            {
                percent = _sensorLevelL;
            }

            if (_innerHSensor && _sensorLevelH > percent)
            {
                percent = _sensorLevelH;
            }

            if (_innerHHSensor && _sensorLevelHH > percent)
            {
                percent = _sensorLevelHH;
            }

            return percent / 100F;
        }

        private static void ValidateNonNegativeFinite(float value, string propertyName)
        {
            if (float.IsNaN(value) || float.IsInfinity(value) || value < 0F)
            {
                throw new System.ArgumentOutOfRangeException("value", value, propertyName + " must be a finite value greater than or equal to 0.");
            }
        }

        /// <summary>
        /// Rounds LevelValue to LevelDisplayStep with hysteresis and repaints only when the displayed value changes.
        /// </summary>
        /// <param name="reset">True to round directly without hysteresis, used when the rounding settings change.</param>
        private void UpdateLevelDisplayValue(bool reset)
        {
            float newValue;
            if (_levelDisplayStep <= 0F)
            {
                newValue = _levelValue;
            }
            else
            {
                // Keep the current step until the raw value moves past half a step plus the hysteresis band.
                float switchDistance = _levelDisplayStep / 2F + _levelDisplayHysteresis;
                if (!reset && System.Math.Abs(_levelValue - _levelDisplayValue) < switchDistance)
                {
                    return;
                }

                newValue = (float)(System.Math.Round(_levelValue / (double)_levelDisplayStep, System.MidpointRounding.AwayFromZero) * _levelDisplayStep);
            }

            if (_levelDisplayValue == newValue)
            {
                return;
            }

            _levelDisplayValue = newValue;
            Invalidate();
        }

        [Category("Level Sensors")]
        [DefaultValue(true)]
        public bool InnerSensorVisible
        {
            get { return _innerSensorVisible; }
            set
            {
                if (_innerSensorVisible == value)
                {
                    return;
                }

                _innerSensorVisible = value;
                Invalidate();
            }
        }

        [Category("Level Sensors")]
        [DefaultValue(true)]
        public bool OuterSensorVisible
        {
            get { return _outerSensorVisible; }
            set
            {
                if (_outerSensorVisible == value)
                {
                    return;
                }

                _outerSensorVisible = value;
                Invalidate();
            }
        }

        [Category("Level Sensors")]
        [Description("Maximum width of the sensor panel in pixels. The panel is compressed to at most half of the content width; 0 hides the panel.")]
        [DefaultValue(DefaultSensorPanelWidth)]
        public int SensorPanelWidth
        {
            get { return _sensorPanelWidth; }
            set
            {
                int normalizedValue = value < 0 ? 0 : value;
                if (_sensorPanelWidth == normalizedValue)
                {
                    return;
                }

                _sensorPanelWidth = normalizedValue;
                Invalidate();
            }
        }

        [Category("Level Sensors")]
        [Description("Color of a sensor lamp when the sensor is on.")]
        [DefaultValue(typeof(Color), "LimeGreen")]
        public Color SensorOnColor
        {
            get { return _sensorOnColor; }
            set
            {
                if (_sensorOnColor == value)
                {
                    return;
                }

                _sensorOnColor = value;
                Invalidate();
            }
        }

        [Category("Level Sensors")]
        [Description("Color of a sensor lamp when the sensor is off.")]
        [DefaultValue(typeof(Color), "DimGray")]
        public Color SensorOffColor
        {
            get { return _sensorOffColor; }
            set
            {
                if (_sensorOffColor == value)
                {
                    return;
                }

                _sensorOffColor = value;
                Invalidate();
            }
        }

        [Category("Level Sensors")]
        [DefaultValue(false)]
        public bool InnerLLSensor
        {
            get { return _innerLLSensor; }
            set { SetSensorValue(ref _innerLLSensor, value); }
        }

        [Category("Level Sensors")]
        [DefaultValue(false)]
        public bool InnerLSensor
        {
            get { return _innerLSensor; }
            set { SetSensorValue(ref _innerLSensor, value); }
        }

        [Category("Level Sensors")]
        [DefaultValue(false)]
        public bool InnerHSensor
        {
            get { return _innerHSensor; }
            set { SetSensorValue(ref _innerHSensor, value); }
        }

        [Category("Level Sensors")]
        [DefaultValue(false)]
        public bool InnerHHSensor
        {
            get { return _innerHHSensor; }
            set { SetSensorValue(ref _innerHHSensor, value); }
        }

        [Category("Level Sensors")]
        [DefaultValue(false)]
        public bool OuterLLSensor
        {
            get { return _outerLLSensor; }
            set { SetSensorValue(ref _outerLLSensor, value); }
        }

        [Category("Level Sensors")]
        [DefaultValue(false)]
        public bool OuterLSensor
        {
            get { return _outerLSensor; }
            set { SetSensorValue(ref _outerLSensor, value); }
        }

        [Category("Level Sensors")]
        [DefaultValue(false)]
        public bool OuterHSensor
        {
            get { return _outerHSensor; }
            set { SetSensorValue(ref _outerHSensor, value); }
        }

        [Category("Level Sensors")]
        [DefaultValue(false)]
        public bool OuterHHSensor
        {
            get { return _outerHHSensor; }
            set { SetSensorValue(ref _outerHHSensor, value); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Rectangle drawingBounds = GetDrawingBounds();
            Rectangle bathBounds = GetBathBounds(drawingBounds);
            if (bathBounds.Width <= 1 || bathBounds.Height <= 1)
            {
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float left = bathBounds.Left;
            float right = bathBounds.Right;
            float top = bathBounds.Top;
            float shoulderY = bathBounds.Top + bathBounds.Height * 0.22F;
            float bottom = bathBounds.Bottom;
            float innerLeft = bathBounds.Left + bathBounds.Width * 0.15F;
            float innerRight = bathBounds.Right - bathBounds.Width * 0.15F;

            // Liquid is drawn first so the bath outline stays on top of it.
            float surfaceY = 0F;
            if (_levelSource != BathLevelSource.None)
            {
                surfaceY = DrawLiquid(e.Graphics, innerLeft, innerRight, top, bottom);
            }

            using (Pen pen = new Pen(_outlineColor, _outlineWidth))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;

                DrawInnerBath(e.Graphics, pen, innerLeft, innerRight, top, bottom);

                if (_outerBathEnabled)
                {
                    DrawOuterBaths(e.Graphics, pen, left, right, top, shoulderY, innerLeft, innerRight);
                }
            }

            if (_levelSource == BathLevelSource.Analog)
            {
                DrawLevelText(e.Graphics, innerLeft, innerRight, top, bottom, surfaceY);
            }

            DrawBathTexts(e.Graphics, drawingBounds, bathBounds);
            DrawLevelSensors(e.Graphics, bathBounds);
        }

        /// <summary>
        /// Removes the bath name band above the bath and the chemical name band below it from the drawing bounds.
        /// </summary>
        private Rectangle GetBathBounds(Rectangle drawingBounds)
        {
            int topBand = GetTextBandHeight(_bathText, BathFont);
            int bottomBand = _chemicalText.Length == 0 ? 0 : GetChemicalTagHeight() + BathTextGap;
            if (topBand + bottomBand >= drawingBounds.Height)
            {
                return drawingBounds;
            }

            return new Rectangle(drawingBounds.Left, drawingBounds.Top + topBand, drawingBounds.Width, drawingBounds.Height - topBand - bottomBand);
        }

        private static int GetTextBandHeight(string text, Font font)
        {
            return text.Length == 0 ? 0 : font.Height + BathTextGap;
        }

        private int GetChemicalTagHeight()
        {
            return ChemicalFont.Height + ChemicalTagPaddingY * 2;
        }

        /// <summary>
        /// Gets the chemical name text color: the explicit ChemicalForeColor, or black / white by the tag background brightness.
        /// </summary>
        private Color GetChemicalTextColor()
        {
            if (!_chemicalForeColor.IsEmpty)
            {
                return _chemicalForeColor;
            }

            if (_chemicalColor.A < 128)
            {
                return ForeColor;
            }

            // Perceived brightness (ITU-R BT.601).
            double brightness = _chemicalColor.R * 0.299 + _chemicalColor.G * 0.587 + _chemicalColor.B * 0.114;
            return brightness >= 150 ? Color.Black : Color.White;
        }

        private Rectangle GetDrawingBounds()
        {
            Rectangle bounds = ClientRectangle;
            bounds = Rectangle.FromLTRB(
                bounds.Left + Padding.Left,
                bounds.Top + Padding.Top,
                bounds.Right - Padding.Right - GetSensorPanelWidth(),
                bounds.Bottom - Padding.Bottom);

            int inset = (int)(_outlineWidth / 2F) + 1;
            bounds.Inflate(-inset, -inset);
            return bounds;
        }

        private int GetSensorPanelWidth()
        {
            bool showAnySensor = _innerSensorVisible || (_outerSensorVisible && _outerBathEnabled);
            if (!showAnySensor || _sensorPanelWidth == 0)
            {
                return 0;
            }

            int contentWidth = ClientRectangle.Width - Padding.Horizontal;
            if (contentWidth <= 0)
            {
                return 0;
            }

            return System.Math.Min(_sensorPanelWidth, contentWidth / 2);
        }

        private void SetSensorValue(ref bool field, bool value)
        {
            if (field == value)
            {
                return;
            }

            field = value;
            Invalidate();
        }

        private void DrawLevelSensors(Graphics graphics, Rectangle bathBounds)
        {
            int panelWidth = GetSensorPanelWidth();
            if (panelWidth == 0 || bathBounds.Height <= 0)
            {
                return;
            }

            // The layout is designed for the default width and scaled proportionally when compressed.
            float scale = panelWidth / (float)DefaultSensorPanelWidth;
            float panelLeft = bathBounds.Right + 12F * scale;
            float innerX = panelLeft + 38F * scale;
            float outerX = panelLeft + 68F * scale;
            float rowHeight = bathBounds.Height / 4F;
            float top = bathBounds.Top + rowHeight / 2F;
            float lampDiameter = System.Math.Min(12F, System.Math.Min(rowHeight - 2F, 28F * scale));
            float labelWidth = System.Math.Max(0F, innerX - panelLeft - lampDiameter / 2F - 2F * scale);

            using (SolidBrush textBrush = new SolidBrush(ForeColor))
            using (StringFormat labelFormat = new StringFormat())
            {
                labelFormat.Alignment = StringAlignment.Near;
                labelFormat.LineAlignment = StringAlignment.Center;
                labelFormat.FormatFlags = StringFormatFlags.NoWrap;
                labelFormat.Trimming = StringTrimming.None;

                DrawSensorRow(graphics, textBrush, labelFormat, "HH", panelLeft, labelWidth, top, innerX, outerX, lampDiameter, _innerHHSensor, _outerHHSensor);
                DrawSensorRow(graphics, textBrush, labelFormat, "H", panelLeft, labelWidth, top + rowHeight, innerX, outerX, lampDiameter, _innerHSensor, _outerHSensor);
                DrawSensorRow(graphics, textBrush, labelFormat, "L", panelLeft, labelWidth, top + rowHeight * 2F, innerX, outerX, lampDiameter, _innerLSensor, _outerLSensor);
                DrawSensorRow(graphics, textBrush, labelFormat, "LL", panelLeft, labelWidth, top + rowHeight * 3F, innerX, outerX, lampDiameter, _innerLLSensor, _outerLLSensor);
            }
        }

        private void DrawSensorRow(
            Graphics graphics,
            Brush textBrush,
            StringFormat labelFormat,
            string label,
            float labelLeft,
            float labelWidth,
            float y,
            float innerX,
            float outerX,
            float lampDiameter,
            bool innerValue,
            bool outerValue)
        {
            if (labelWidth > 0F)
            {
                float labelHeight = Font.Height;
                graphics.DrawString(label, Font, textBrush, new RectangleF(labelLeft, y - labelHeight / 2F, labelWidth, labelHeight), labelFormat);
            }

            if (_innerSensorVisible)
            {
                DrawSensorLamp(graphics, innerX, y, lampDiameter, innerValue ? _sensorOnColor : _sensorOffColor);
            }

            if (_outerSensorVisible && _outerBathEnabled)
            {
                DrawSensorLamp(graphics, outerX, y, lampDiameter, outerValue ? _sensorOnColor : _sensorOffColor);
            }
        }

        private static void DrawSensorLamp(Graphics graphics, float x, float y, float diameter, Color color)
        {
            if (diameter <= 0F)
            {
                return;
            }

            using (SolidBrush brush = new SolidBrush(color))
            {
                graphics.FillEllipse(brush, x - diameter / 2F, y - diameter / 2F, diameter, diameter);
            }
        }

        /// <summary>
        /// Draws the bath name in the band above the bath and the chemical name in the band below it.
        /// </summary>
        private void DrawBathTexts(Graphics graphics, Rectangle drawingBounds, Rectangle bathBounds)
        {
            if (drawingBounds.Width <= 0)
            {
                return;
            }

            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                format.Trimming = StringTrimming.EllipsisCharacter;
                format.FormatFlags = StringFormatFlags.NoWrap;

                if (_bathText.Length > 0 && bathBounds.Top > drawingBounds.Top)
                {
                    Font bathFont = BathFont;
                    using (SolidBrush brush = new SolidBrush(_bathForeColor))
                    {
                        graphics.DrawString(_bathText, bathFont, brush, new RectangleF(drawingBounds.Left, drawingBounds.Top, drawingBounds.Width, bathFont.Height), format);
                    }
                }

                if (_chemicalText.Length > 0 && bathBounds.Bottom < drawingBounds.Bottom)
                {
                    DrawChemicalTag(graphics, format, drawingBounds, bathBounds.Bottom + _outlineWidth / 2F + BathTextGap / 2F);
                }
            }
        }

        /// <summary>
        /// Draws the chemical name as a rounded tag filled with ChemicalColor, so the chemical type is visible
        /// by color even when no liquid is drawn.
        /// </summary>
        private void DrawChemicalTag(Graphics graphics, StringFormat format, Rectangle drawingBounds, float tagTop)
        {
            Font font = ChemicalFont;
            SizeF textSize = graphics.MeasureString(_chemicalText, font);
            float tagHeight = GetChemicalTagHeight();
            float tagWidth = System.Math.Min(textSize.Width + ChemicalTagPaddingX * 2F, drawingBounds.Width);
            RectangleF tag = new RectangleF(
                drawingBounds.Left + (drawingBounds.Width - tagWidth) / 2F,
                tagTop,
                tagWidth,
                tagHeight);

            if (_chemicalColor.A > 0)
            {
                using (GraphicsPath path = CreateRoundedRectangle(tag, 3F))
                {
                    using (SolidBrush fill = new SolidBrush(_chemicalColor))
                    {
                        graphics.FillPath(fill, path);
                    }

                    using (Pen border = new Pen(Darken(_chemicalColor), 1F))
                    {
                        graphics.DrawPath(border, path);
                    }
                }
            }

            using (SolidBrush textBrush = new SolidBrush(GetChemicalTextColor()))
            {
                RectangleF textBounds = RectangleF.Inflate(tag, -ChemicalTagPaddingX / 2F, 0F);
                graphics.DrawString(_chemicalText, font, textBrush, textBounds, format);
            }
        }

        private static GraphicsPath CreateRoundedRectangle(RectangleF bounds, float radius)
        {
            float diameter = System.Math.Min(radius * 2F, System.Math.Min(bounds.Width, bounds.Height));
            GraphicsPath path = new GraphicsPath();
            if (diameter <= 0F)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180F, 90F);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270F, 90F);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0F, 90F);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90F, 90F);
            path.CloseFigure();
            return path;
        }

        /// <summary>
        /// Fills the inner bath from its floor up to the clamped level and returns the liquid surface Y.
        /// The liquid never rises above the inner bath top, so it does not overflow into the outer baths.
        /// </summary>
        private float DrawLiquid(Graphics graphics, float innerLeft, float innerRight, float top, float bottom)
        {
            float halfOutline = _outlineWidth / 2F;
            float liquidLeft = innerLeft + halfOutline;
            float liquidRight = innerRight - halfOutline;
            float floor = bottom - halfOutline;
            float fullHeight = floor - top;
            if (liquidRight <= liquidLeft || fullHeight <= 0F)
            {
                return floor;
            }

            float surfaceY = floor - fullHeight * LevelRatio;
            if (surfaceY >= floor || _chemicalColor.A == 0)
            {
                return surfaceY;
            }

            RectangleF liquid = RectangleF.FromLTRB(liquidLeft, surfaceY, liquidRight, floor);
            using (SolidBrush brush = new SolidBrush(_chemicalColor))
            {
                graphics.FillRectangle(brush, liquid);
            }

            using (Pen surfacePen = new Pen(Darken(_chemicalColor), 1F))
            {
                graphics.DrawLine(surfacePen, liquidLeft, surfaceY, liquidRight, surfaceY);
            }

            return surfaceY;
        }

        /// <summary>
        /// Gets the level text that is drawn in the liquid, or an empty string when no text is shown.
        /// </summary>
        private string GetLevelText()
        {
            if (_levelTextFormat.Length == 0)
            {
                return string.Empty;
            }

            // The text shows the raw PLC value; only the liquid height uses the rounded display value.
            return string.Format(System.Globalization.CultureInfo.CurrentCulture, _levelTextFormat, _levelValue);
        }

        private void DrawLevelText(Graphics graphics, float innerLeft, float innerRight, float top, float bottom, float surfaceY)
        {
            string text = GetLevelText();
            if (text.Length == 0)
            {
                return;
            }

            const float gap = 2F;
            float halfOutline = _outlineWidth / 2F;
            float textLeft = innerLeft + halfOutline + gap;
            float textRight = innerRight - halfOutline - gap;
            float floor = bottom - halfOutline;
            Font font = LevelFont;
            float textHeight = font.Height;
            if (textRight <= textLeft || floor - top < textHeight)
            {
                return;
            }

            // Centered in the liquid when it is deep enough, otherwise placed just above the surface.
            float textTop;
            if (floor - surfaceY >= textHeight + gap * 2F)
            {
                textTop = surfaceY + (floor - surfaceY - textHeight) / 2F;
            }
            else
            {
                textTop = surfaceY - gap - textHeight;
                if (textTop < top)
                {
                    textTop = top;
                }
            }

            using (SolidBrush textBrush = new SolidBrush(_levelForeColor))
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                format.Trimming = StringTrimming.EllipsisCharacter;
                format.FormatFlags = StringFormatFlags.NoWrap;
                graphics.DrawString(text, font, textBrush, RectangleF.FromLTRB(textLeft, textTop, textRight, textTop + textHeight), format);
            }
        }

        private static Color Darken(Color color)
        {
            const float factor = 0.7F;
            return Color.FromArgb(
                color.A,
                (int)(color.R * factor),
                (int)(color.G * factor),
                (int)(color.B * factor));
        }

        private static void DrawInnerBath(Graphics graphics, Pen pen, float innerLeft, float innerRight, float top, float bottom)
        {
            graphics.DrawLines(
                pen,
                new[]
                {
                    new PointF(innerLeft, top),
                    new PointF(innerLeft, bottom),
                    new PointF(innerRight, bottom),
                    new PointF(innerRight, top)
                });
        }

        private static void DrawOuterBaths(
            Graphics graphics,
            Pen pen,
            float left,
            float right,
            float top,
            float shoulderY,
            float innerLeft,
            float innerRight)
        {
            graphics.DrawLines(
                pen,
                new[]
                {
                    new PointF(left, top),
                    new PointF(left, shoulderY),
                    new PointF(innerLeft, shoulderY)
                });

            graphics.DrawLines(
                pen,
                new[]
                {
                    new PointF(innerRight, shoulderY),
                    new PointF(right, shoulderY),
                    new PointF(right, top)
                });
        }
    }
}
