using System;
using System.Drawing;
using System.Windows.Forms;

namespace SemiEquip.UI.WinForms.Demo.DemoPages
{
    internal sealed partial class BathLineDemoPage : UserControl
    {
        public BathLineDemoPage()
        {
            InitializeComponent();
            WireEvents();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
            {
                return;
            }

            SyncSensorControls();
            levelSource.SelectedIndex = (int)_bath.LevelSource;
        }

        private void ApplyLevelSource()
        {
            // Combo items are listed in the same order as the BathLevelSource values.
            if (levelSource.SelectedIndex >= 0)
            {
                _bath.LevelSource = (SemiEquip.UI.WinForms.Controls.BathLevelSource)levelSource.SelectedIndex;
            }
        }

        private void SetOutlineWidth(decimal value)
        {
            _bath.OutlineWidth = (float)value;
        }

        private void SetBathText(string value)
        {
            _bath.BathText = value;
        }

        private void SetChemicalText(string value)
        {
            _bath.ChemicalText = value;
        }

        private void SetLevelValue(decimal value)
        {
            _bath.LevelValue = (float)value;
            ShowLevelDisplayValue();
        }

        private void SetLevelMax(decimal value)
        {
            _bath.LevelMax = (float)value;
        }

        private void SetLevelDisplayStep(decimal value)
        {
            _bath.LevelDisplayStep = (float)value;
            ShowLevelDisplayValue();
        }

        private void SetLevelDisplayHysteresis(decimal value)
        {
            _bath.LevelDisplayHysteresis = (float)value;
            ShowLevelDisplayValue();
        }

        private void ShowLevelDisplayValue()
        {
            levelDisplayValueLabel.Text = "LevelDisplayValue: " + _bath.LevelDisplayValue.ToString("0.#");
        }

        private void SetLevelTextFormat(string value)
        {
            // Half-typed formats such as "{0:" are rejected by the control; mark the box instead of crashing.
            try
            {
                _bath.LevelTextFormat = value;
                levelTextFormat.BackColor = SystemColors.Window;
            }
            catch (ArgumentException)
            {
                levelTextFormat.BackColor = Color.MistyRose;
            }
        }

        private void SelectChemicalColor(Button button)
        {
            using (ColorDialog dialog = new ColorDialog())
            {
                dialog.Color = _bath.ChemicalColor;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _bath.ChemicalColor = dialog.Color;
                    button.BackColor = dialog.Color;
                }
            }
        }

        private void SelectFont(Func<Font> getter, Action<Font> setter)
        {
            using (FontDialog dialog = new FontDialog())
            {
                dialog.Font = getter();
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    setter(dialog.Font);
                }
            }
        }

        private void SelectColor(Func<Color> getter, Action<Color> setter)
        {
            using (ColorDialog dialog = new ColorDialog())
            {
                dialog.Color = getter();
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    setter(dialog.Color);
                }
            }
        }

        private void ApplyOuterBathEnabled()
        {
            _bath.OuterBathEnabled = _outerBathEnabled.Checked;
            SyncSensorControls();
        }

        private void ApplyInnerSensorVisible()
        {
            _bath.InnerSensorVisible = _innerSensorVisible.Checked;
            SyncSensorControls();
        }

        private void ApplyOuterSensorVisible()
        {
            _bath.OuterSensorVisible = _outerSensorVisible.Checked;
            SyncSensorControls();
        }

        private void SetInnerLLSensor(bool value)
        {
            _bath.InnerLLSensor = value;
        }

        private void SetInnerLSensor(bool value)
        {
            _bath.InnerLSensor = value;
        }

        private void SetInnerHSensor(bool value)
        {
            _bath.InnerHSensor = value;
        }

        private void SetInnerHHSensor(bool value)
        {
            _bath.InnerHHSensor = value;
        }

        private void SetOuterLLSensor(bool value)
        {
            _bath.OuterLLSensor = value;
        }

        private void SetOuterLSensor(bool value)
        {
            _bath.OuterLSensor = value;
        }

        private void SetOuterHSensor(bool value)
        {
            _bath.OuterHSensor = value;
        }

        private void SetOuterHHSensor(bool value)
        {
            _bath.OuterHHSensor = value;
        }

        private void BindSensor(CheckBox checkBox, Action<bool> setter)
        {
            checkBox.CheckedChanged += delegate
            {
                setter(checkBox.Checked);
            };
        }

        private void SyncSensorControls()
        {
            _outerBathEnabled.Checked = _bath.OuterBathEnabled;
            _innerSensorVisible.Checked = _bath.InnerSensorVisible;
            _outerSensorVisible.Checked = _bath.OuterSensorVisible;
            _innerHH.Checked = _bath.InnerHHSensor;
            _innerH.Checked = _bath.InnerHSensor;
            _innerL.Checked = _bath.InnerLSensor;
            _innerLL.Checked = _bath.InnerLLSensor;
            _outerHH.Checked = _bath.OuterHHSensor;
            _outerH.Checked = _bath.OuterHSensor;
            _outerL.Checked = _bath.OuterLSensor;
            _outerLL.Checked = _bath.OuterLLSensor;
        }

        private void WireEvents()
        {
            bathFontButton.Click += delegate
            {
                SelectFont(delegate
                {
                    return _bath.BathFont;
                }, delegate (Font font)
                {
                    _bath.BathFont = font;
                });
            };
            bathForeColorButton.Click += delegate
            {
                SelectColor(delegate
                {
                    return _bath.BathForeColor;
                }, delegate (Color color)
                {
                    _bath.BathForeColor = color;
                });
            };
            chemicalFontButton.Click += delegate
            {
                SelectFont(delegate
                {
                    return _bath.ChemicalFont;
                }, delegate (Font font)
                {
                    _bath.ChemicalFont = font;
                });
            };
            chemicalForeColorButton.Click += delegate
            {
                SelectColor(delegate
                {
                    return _bath.ChemicalForeColor;
                }, delegate (Color color)
                {
                    _bath.ChemicalForeColor = color;
                });
            };
            BindSensor(_innerLL, SetInnerLLSensor);
            BindSensor(_innerL, SetInnerLSensor);
            BindSensor(_innerH, SetInnerHSensor);
            BindSensor(_innerHH, SetInnerHHSensor);
            BindSensor(_outerLL, SetOuterLLSensor);
            BindSensor(_outerL, SetOuterLSensor);
            BindSensor(_outerH, SetOuterHSensor);
            BindSensor(_outerHH, SetOuterHHSensor);
            outlineWidth.ValueChanged += delegate
            {
                SetOutlineWidth(outlineWidth.Value);
            };
            bathText.TextChanged += delegate
            {
                SetBathText(bathText.Text);
            };
            chemicalText.TextChanged += delegate
            {
                SetChemicalText(chemicalText.Text);
            };
            levelValue.ValueChanged += delegate
            {
                SetLevelValue(levelValue.Value);
            };
            levelDisplayStep.ValueChanged += delegate
            {
                SetLevelDisplayStep(levelDisplayStep.Value);
            };
            levelDisplayHysteresis.ValueChanged += delegate
            {
                SetLevelDisplayHysteresis(levelDisplayHysteresis.Value);
            };
            levelMax.ValueChanged += delegate
            {
                SetLevelMax(levelMax.Value);
            };
            levelSource.SelectedIndexChanged += delegate
            {
                ApplyLevelSource();
            };
            levelTextFormat.TextChanged += delegate
            {
                SetLevelTextFormat(levelTextFormat.Text);
            };
            levelFontButton.Click += delegate
            {
                SelectFont(delegate
                {
                    return _bath.LevelFont;
                }, delegate (Font font)
                {
                    _bath.LevelFont = font;
                });
            };
            levelForeColorButton.Click += delegate
            {
                SelectColor(delegate
                {
                    return _bath.LevelForeColor;
                }, delegate (Color color)
                {
                    _bath.LevelForeColor = color;
                });
            };
            chemicalColor.Click += delegate
            {
                SelectChemicalColor(chemicalColor);
            };
            _outerBathEnabled.CheckedChanged += delegate
            {
                ApplyOuterBathEnabled();
            };
            _innerSensorVisible.CheckedChanged += delegate
            {
                ApplyInnerSensorVisible();
            };
            _outerSensorVisible.CheckedChanged += delegate
            {
                ApplyOuterSensorVisible();
            };
            sensorPanelWidth.ValueChanged += delegate
            {
                _bath.SensorPanelWidth = (int)sensorPanelWidth.Value;
            };
            sensorOnColorButton.Click += delegate
            {
                SelectColor(delegate
                {
                    return _bath.SensorOnColor;
                }, delegate (Color color)
                {
                    _bath.SensorOnColor = color;
                    sensorOnColorButton.BackColor = color;
                });
            };
            sensorOffColorButton.Click += delegate
            {
                SelectColor(delegate
                {
                    return _bath.SensorOffColor;
                }, delegate (Color color)
                {
                    _bath.SensorOffColor = color;
                    sensorOffColorButton.BackColor = color;
                });
            };
        }
    }
}
