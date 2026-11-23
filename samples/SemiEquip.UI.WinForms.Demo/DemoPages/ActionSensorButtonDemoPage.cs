using System;
using System.Drawing;
using System.Windows.Forms;
using SemiEquip.UI.WinForms.Controls;

namespace SemiEquip.UI.WinForms.Demo.DemoPages
{
    internal sealed partial class ActionSensorButtonDemoPage : UserControl
    {
        private int _clickCount;
        public ActionSensorButtonDemoPage()
        {
            InitializeComponent();
            WireEvents();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
            {
                return;
            }

            ResetDemo();
        }

        private void OnPreviewButtonClick(object sender, System.EventArgs e)
        {
            _clickCount++;
            UpdateStatusLabel();
        }

        private void ResetDemo()
        {
            _commandCheckBox.Checked = false;
            _sensor1CheckBox.Checked = false;
            _sensor2CheckBox.Checked = true;
            _sensorModeComboBox.SelectedItem = SensorDisplayMode.Two;
            _sensorShapeComboBox.SelectedItem = SensorIndicatorShape.Rectangle;
            _leftPaddingUpDown.Value = 10;
            _textSpacingUpDown.Value = 8;
            _radiusUpDown.Value = 8;
            _shadowUpDown.Value = 4;
            _shadowOffsetXUpDown.Value = 0;
            _shadowOffsetYUpDown.Value = 1;
            _shadowOpacityUpDown.Value = 18;
            ApplyBluePalette();
            ApplyStates();
            ApplyModeAndLayout();
            ApplyShadow();
        }

        private void SetNoSensorMode()
        {
            _sensorModeComboBox.SelectedItem = SensorDisplayMode.None;
            ApplyModeAndLayout();
        }

        private void ApplyStates()
        {
            for (int index = 0; index < _buttons.Length; index++)
            {
                _buttons[index].CommandState = _commandCheckBox.Checked;
                _buttons[index].Sensor1State = _sensor1CheckBox.Checked;
                _buttons[index].Sensor2State = _sensor2CheckBox.Checked;
            }

            _oneSensorButton.Sensor2State = false;
            UpdateStatusLabel();
        }

        private void ApplyModeAndLayout()
        {
            SensorDisplayMode selectedMode = _sensorModeComboBox.SelectedItem is SensorDisplayMode ? (SensorDisplayMode)_sensorModeComboBox.SelectedItem : SensorDisplayMode.Two;
            SensorIndicatorShape selectedShape = _sensorShapeComboBox.SelectedItem is SensorIndicatorShape ? (SensorIndicatorShape)_sensorShapeComboBox.SelectedItem : SensorIndicatorShape.Rectangle;
            _twoSensorButton.SensorMode = selectedMode;
            _oneSensorButton.SensorMode = SensorDisplayMode.One;
            _noSensorButton.SensorMode = SensorDisplayMode.None;
            for (int index = 0; index < _buttons.Length; index++)
            {
                _buttons[index].SensorShape = selectedShape;
                _buttons[index].SensorLeftPadding = (int)_leftPaddingUpDown.Value;
                _buttons[index].SensorTextSpacing = (int)_textSpacingUpDown.Value;
                _buttons[index].Radius = (int)_radiusUpDown.Value;
            }

            UpdateStatusLabel();
        }

        private void ApplyShadow()
        {
            for (int index = 0; index < _buttons.Length; index++)
            {
                _buttons[index].Shadow = (int)_shadowUpDown.Value;
                _buttons[index].ShadowOffsetX = (int)_shadowOffsetXUpDown.Value;
                _buttons[index].ShadowOffsetY = (int)_shadowOffsetYUpDown.Value;
                _buttons[index].ShadowOpacity = (float)_shadowOpacityUpDown.Value / 100f;
            }

            UpdateStatusLabel();
        }

        private void ApplyBluePalette()
        {
            ApplyPalette(Color.FromArgb(226, 64, 64), Color.FromArgb(213, 229, 248), Color.FromArgb(40, 112, 210), Color.White, Color.FromArgb(40, 112, 210), Color.White, Color.Black);
        }

        private void ApplyAmberPalette()
        {
            ApplyPalette(Color.FromArgb(218, 142, 40), Color.FromArgb(128, 118, 102), Color.FromArgb(245, 190, 58), Color.FromArgb(90, 92, 96), Color.FromArgb(96, 82, 62), Color.White, Color.White);
        }

        private void ApplyDarkPalette()
        {
            ApplyPalette(Color.FromArgb(58, 173, 182), Color.FromArgb(55, 62, 70), Color.FromArgb(132, 220, 170), Color.FromArgb(70, 78, 88), Color.FromArgb(28, 34, 42), Color.White, Color.White);
        }

        private void ApplyPalette(Color commandOn, Color commandOff, Color sensorOn, Color sensorOff, Color border, Color commandOnFore, Color commandOffFore)
        {
            for (int index = 0; index < _buttons.Length; index++)
            {
                ActionSensorButtonControl control = _buttons[index];
                control.CommandOnBackColor = commandOn;
                control.CommandOffBackColor = commandOff;
                control.BackHover = Color.FromArgb(232, 241, 252);
                control.BackActive = Color.FromArgb(32, 104, 184);
                control.CommandOnForeColor = commandOnFore;
                control.CommandOffForeColor = commandOffFore;
                control.ForeHover = Color.FromArgb(35, 55, 75);
                control.SensorOnColor = sensorOn;
                control.SensorOffColor = sensorOff;
                control.SensorBorderColor = border;
                control.BorderColor = border;
            }

            UpdateStatusLabel();
        }

        private void UpdateStatusLabel()
        {
            _statusLabel.Text = string.Format("ButtonText: {0}\r\nCommandState: {1}\r\nSensor1State: {2}  Sensor2State: {3}\r\nSensorMode: {4}\r\nSensorShape: {5}\r\nSensorLeftPadding: {6}  SensorTextSpacing: {7}\r\nRadius: {8}  Shadow: {9}  Offset: {10},{11}  Opacity: {12}%\r\nClick Count: {13}", _twoSensorButton.ButtonText, _twoSensorButton.CommandState, _twoSensorButton.Sensor1State, _twoSensorButton.Sensor2State, _twoSensorButton.SensorMode, _twoSensorButton.SensorShape, _twoSensorButton.SensorLeftPadding, _twoSensorButton.SensorTextSpacing, _twoSensorButton.Radius, _twoSensorButton.Shadow, _twoSensorButton.ShadowOffsetX, _twoSensorButton.ShadowOffsetY, (int)(_twoSensorButton.ShadowOpacity * 100f), _clickCount);
        }

        private ActionSensorButtonControl[] _buttons;
        private void WireEvents()
        {
            _buttons = new[]
            {
                _twoSensorButton,
                _oneSensorButton,
                _noSensorButton
            };
            _sensorModeComboBox.SelectedItem = SensorDisplayMode.Two;
            _sensorShapeComboBox.SelectedItem = SensorIndicatorShape.Rectangle;
            _twoSensorButton.Click += OnPreviewButtonClick;
            _oneSensorButton.Click += OnPreviewButtonClick;
            _noSensorButton.Click += OnPreviewButtonClick;
            _commandCheckBox.CheckedChanged += delegate
            {
                ApplyStates();
            };
            _sensor1CheckBox.CheckedChanged += delegate
            {
                ApplyStates();
            };
            _sensor2CheckBox.CheckedChanged += delegate
            {
                ApplyStates();
            };
            _sensorModeComboBox.SelectedIndexChanged += delegate
            {
                ApplyModeAndLayout();
            };
            _sensorShapeComboBox.SelectedIndexChanged += delegate
            {
                ApplyModeAndLayout();
            };
            _leftPaddingUpDown.ValueChanged += delegate
            {
                ApplyModeAndLayout();
            };
            _textSpacingUpDown.ValueChanged += delegate
            {
                ApplyModeAndLayout();
            };
            _radiusUpDown.ValueChanged += delegate
            {
                ApplyModeAndLayout();
            };
            _shadowUpDown.ValueChanged += delegate
            {
                ApplyShadow();
            };
            _shadowOffsetXUpDown.ValueChanged += delegate
            {
                ApplyShadow();
            };
            _shadowOffsetYUpDown.ValueChanged += delegate
            {
                ApplyShadow();
            };
            _shadowOpacityUpDown.ValueChanged += delegate
            {
                ApplyShadow();
            };
            blueButton.Click += delegate
            {
                ApplyBluePalette();
            };
            amberButton.Click += delegate
            {
                ApplyAmberPalette();
            };
            darkButton.Click += delegate
            {
                ApplyDarkPalette();
            };
            resetButton.Click += delegate
            {
                ResetDemo();
            };
            noneButton.Click += delegate
            {
                SetNoSensorMode();
            };
        }
    }
}
