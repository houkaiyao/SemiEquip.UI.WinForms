using System;
using System.Drawing;
using System.Windows.Forms;
using SemiEquip.UI.WinForms.Controls;

namespace SemiEquip.UI.WinForms.Demo.DemoPages
{
    internal sealed partial class WaferDemoPage : UserControl
    {
        public WaferDemoPage()
        {
            InitializeComponent();
            WireEvents();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
            {
                return;
            }

            ApplyDefaultColors();
            UpdateStatusLabel();
        }

        private void ApplySelectedState()
        {
            if (_stateComboBox.SelectedItem is WaferState)
            {
                _wafer.State = (WaferState)_stateComboBox.SelectedItem;
                UpdateStatusLabel();
            }
        }

        private void ApplyContentPadding()
        {
            _wafer.ContentPadding = (int)_contentPaddingUpDown.Value;
            UpdateStatusLabel();
        }

        private void ApplyBorderWidth()
        {
            _wafer.BorderWidth = (int)_borderWidthUpDown.Value;
            UpdateStatusLabel();
        }

        private void SetState(WaferState state)
        {
            _stateComboBox.SelectedItem = state;
            _wafer.State = state;
            UpdateStatusLabel();
        }

        private void CycleState()
        {
            switch (_wafer.State)
            {
                case WaferState.Empty:
                    SetState(WaferState.BeforeProcess);
                    break;
                case WaferState.BeforeProcess:
                    SetState(WaferState.Processing);
                    break;
                case WaferState.Processing:
                    SetState(WaferState.Completed);
                    break;
                case WaferState.Completed:
                default:
                    SetState(WaferState.Empty);
                    break;
            }
        }

        private void ApplyDefaultColors()
        {
            _wafer.EmptyWaferColor = Color.White;
            _wafer.BeforeProcessWaferColor = Color.FromArgb(55, 137, 255);
            _wafer.ProcessingWaferColor = Color.FromArgb(132, 220, 170);
            _wafer.CompletedWaferColor = Color.FromArgb(46, 184, 92);
            _wafer.BorderColor = Color.FromArgb(80, 104, 132);
            UpdateStatusLabel();
        }

        private void ApplyHighContrastColors()
        {
            _wafer.EmptyWaferColor = Color.FromArgb(245, 247, 250);
            _wafer.BeforeProcessWaferColor = Color.FromArgb(55, 137, 255);
            _wafer.ProcessingWaferColor = Color.FromArgb(255, 176, 48);
            _wafer.CompletedWaferColor = Color.FromArgb(20, 170, 92);
            _wafer.BorderColor = Color.FromArgb(32, 38, 46);
            UpdateStatusLabel();
        }

        private void UpdateStatusLabel()
        {
            _statusLabel.Text = string.Format("State: {0}\r\nContentPadding: {1}\r\nBorderWidth: {2}\r\nEmptyWaferColor: {3}\r\nBeforeProcessWaferColor: {4}\r\nProcessingWaferColor: {5}\r\nCompletedWaferColor: {6}", _wafer.State, _wafer.ContentPadding, _wafer.BorderWidth, _wafer.EmptyWaferColor, _wafer.BeforeProcessWaferColor, _wafer.ProcessingWaferColor, _wafer.CompletedWaferColor);
        }

        private void WireEvents()
        {
            _stateComboBox.SelectedItem = WaferState.Empty;
            _wafer.Click += delegate
            {
                CycleState();
            };
            _stateComboBox.SelectedIndexChanged += delegate
            {
                ApplySelectedState();
            };
            emptyButton.Click += delegate
            {
                SetState(WaferState.Empty);
            };
            processingButton.Click += delegate
            {
                SetState(WaferState.Processing);
            };
            completedButton.Click += delegate
            {
                SetState(WaferState.Completed);
            };
            _contentPaddingUpDown.ValueChanged += delegate
            {
                ApplyContentPadding();
            };
            _borderWidthUpDown.ValueChanged += delegate
            {
                ApplyBorderWidth();
            };
            paletteButton.Click += delegate
            {
                ApplyDefaultColors();
            };
            contrastButton.Click += delegate
            {
                ApplyHighContrastColors();
            };
            cycleButton.Click += delegate
            {
                CycleState();
            };
        }
    }
}
