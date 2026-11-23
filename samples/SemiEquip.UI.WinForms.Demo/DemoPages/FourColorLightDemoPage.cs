using System.Drawing;
using System.Windows.Forms;
using SemiEquip.UI.WinForms.Controls;

namespace SemiEquip.UI.WinForms.Demo.DemoPages
{
    internal sealed partial class FourColorLightDemoPage : UserControl
    {
        public FourColorLightDemoPage()
        {
            InitializeComponent();
            WireEvents();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
            {
                return;
            }

            SetDemoStates(false, false, true, false);
        }

        private void ApplyLightStatesFromChecks()
        {
            _fourColorLight.SetLightStates(_redCheckBox.Checked, _yellowCheckBox.Checked, _greenCheckBox.Checked, _blueCheckBox.Checked);
            UpdateStatusLabel();
        }

        private void ApplyMaintainAspectRatio()
        {
            _fourColorLight.MaintainAspectRatio = _maintainAspectCheckBox.Checked;
            UpdateStatusLabel();
        }

        private void ApplyFrostedLines()
        {
            _fourColorLight.ShowFrostedLines = _frostedCheckBox.Checked;
            UpdateStatusLabel();
        }

        private void ApplyLightGap()
        {
            _fourColorLight.LightGap = (int)_gapUpDown.Value;
            UpdateStatusLabel();
        }

        private void ApplyFrostedLineSpacing()
        {
            _fourColorLight.FrostedLineSpacing = (int)_lineSpacingUpDown.Value;
            UpdateStatusLabel();
        }

        private void SetDemoStates(bool redOn, bool yellowOn, bool greenOn, bool blueOn)
        {
            _redCheckBox.Checked = redOn;
            _yellowCheckBox.Checked = yellowOn;
            _greenCheckBox.Checked = greenOn;
            _blueCheckBox.Checked = blueOn;
            _fourColorLight.SetLightStates(redOn, yellowOn, greenOn, blueOn);
            UpdateStatusLabel();
        }

        private void ApplyHighContrastColors()
        {
            _fourColorLight.RedOnColor = Color.FromArgb(255, 42, 42);
            _fourColorLight.YellowOnColor = Color.FromArgb(255, 210, 48);
            _fourColorLight.GreenOnColor = Color.FromArgb(28, 210, 96);
            _fourColorLight.BlueOnColor = Color.FromArgb(40, 130, 255);
            UpdateStatusLabel();
        }

        private void ApplyDefaultColors()
        {
            _fourColorLight.RedOnColor = Color.FromArgb(226, 64, 64);
            _fourColorLight.YellowOnColor = Color.FromArgb(245, 190, 58);
            _fourColorLight.GreenOnColor = Color.FromArgb(46, 184, 92);
            _fourColorLight.BlueOnColor = Color.FromArgb(55, 137, 255);
            UpdateStatusLabel();
        }

        private void UpdateStatusLabel()
        {
            _statusLabel.Text = string.Format("Red: {0}  Yellow: {1}\r\nGreen: {2}  Blue: {3}\r\nMaintainAspectRatio: {4}\r\nLightGap: {5}  FrostedLineSpacing: {6}\r\nShowFrostedLines: {7}", _fourColorLight.RedLightOn, _fourColorLight.YellowLightOn, _fourColorLight.GreenLightOn, _fourColorLight.BlueLightOn, _fourColorLight.MaintainAspectRatio, _fourColorLight.LightGap, _fourColorLight.FrostedLineSpacing, _fourColorLight.ShowFrostedLines);
        }

        private void WireEvents()
        {
            _redCheckBox.CheckedChanged += delegate
            {
                ApplyLightStatesFromChecks();
            };
            _yellowCheckBox.CheckedChanged += delegate
            {
                ApplyLightStatesFromChecks();
            };
            _greenCheckBox.CheckedChanged += delegate
            {
                ApplyLightStatesFromChecks();
            };
            _blueCheckBox.CheckedChanged += delegate
            {
                ApplyLightStatesFromChecks();
            };
            _maintainAspectCheckBox.CheckedChanged += delegate
            {
                ApplyMaintainAspectRatio();
            };
            _frostedCheckBox.CheckedChanged += delegate
            {
                ApplyFrostedLines();
            };
            _gapUpDown.ValueChanged += delegate
            {
                ApplyLightGap();
            };
            _lineSpacingUpDown.ValueChanged += delegate
            {
                ApplyFrostedLineSpacing();
            };
            runningButton.Click += delegate
            {
                SetDemoStates(false, false, true, false);
            };
            alarmButton.Click += delegate
            {
                SetDemoStates(true, true, false, false);
            };
            manualButton.Click += delegate
            {
                SetDemoStates(false, true, false, true);
            };
            resetButton.Click += delegate
            {
                SetDemoStates(false, false, false, false);
            };
            colorButton.Click += delegate
            {
                ApplyHighContrastColors();
            };
            defaultColorButton.Click += delegate
            {
                ApplyDefaultColors();
            };
        }
    }
}
