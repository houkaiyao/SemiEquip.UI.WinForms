using System;
using System.Drawing;
using System.Windows.Forms;
using SemiEquip.UI.WinForms.Controls;

namespace SemiEquip.UI.WinForms.Demo.DemoPages
{
    internal sealed partial class RobotTransferDemoPage : UserControl
    {
        private string _lastCompletedAction = "None";
        public RobotTransferDemoPage()
        {
            InitializeComponent();
            WireEvents();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
            {
                return;
            }

            _statusTimer.Start();
            UpdateStatus();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_statusTimer != null)
                {
                    _statusTimer.Stop();
                    _statusTimer.Dispose();
                }
                if (_robotControl != null)
                {
                    _robotControl.ActionCompleted -= OnRobotActionCompleted;
                }
            }

            base.Dispose(disposing);
        }

        private void StartSelectedAction()
        {
            _robotControl.Start(GetSelectedFork(), (double)_angleInput.Value, GetSelectedAction());
            UpdateStatus();
        }

        private void SetPushDistance(decimal value)
        {
            _robotControl.PushDistance = (double)value;
            UpdateStatus();
        }

        private void ExtendSelectedFork()
        {
            _robotControl.Extend(GetSelectedFork());
            UpdateStatus();
        }

        private void RetractSelectedFork()
        {
            _robotControl.Retract(GetSelectedFork());
            UpdateStatus();
        }

        private void StartSimpleGet()
        {
            _robotControl.Start(RobotFork.Fork1, 90.0, RobotTransferAction.Get);
            UpdateStatus();
        }

        private RobotFork GetSelectedFork()
        {
            return _forkComboBox.SelectedItem is RobotFork ? (RobotFork)_forkComboBox.SelectedItem : RobotFork.Fork1;
        }

        private RobotTransferAction GetSelectedAction()
        {
            return _actionComboBox.SelectedItem is RobotTransferAction ? (RobotTransferAction)_actionComboBox.SelectedItem : RobotTransferAction.None;
        }

        private void OnRobotActionCompleted(object sender, RobotTransferActionCompletedEventArgs e)
        {
            _lastCompletedAction = string.Format("{0} {1} at {2:0.0} deg", e.Fork, e.Action, e.BaseAngle);
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            _statusLabel.Text = string.Format("IsReady: {0}\r\nIsBusy: {1}\r\nBaseAngle: {2:0.0}\r\nTargetBaseAngle: {3:0.0}\r\nPushDistance: {4:0.0}\r\nForkMoveSpeed: {5:0.00}\r\nBaseRotateSpeed: {6:0.0}\r\nLast Completed: {7}", _robotControl.IsReady, _robotControl.IsBusy, _robotControl.BaseAngle, _robotControl.TargetBaseAngle, _robotControl.PushDistance, _robotControl.ForkMoveSpeed, _robotControl.BaseRotateSpeed, _lastCompletedAction);
        }

        private void WireEvents()
        {
            _forkComboBox.SelectedIndex = 0;
            _actionComboBox.SelectedIndex = 1;
            _robotControl.ActionCompleted += OnRobotActionCompleted;
            pushDistanceInput.ValueChanged += delegate
            {
                SetPushDistance(pushDistanceInput.Value);
            };
            startButton.Click += delegate
            {
                StartSelectedAction();
            };
            extendButton.Click += delegate
            {
                ExtendSelectedFork();
            };
            retractButton.Click += delegate
            {
                RetractSelectedFork();
            };
            simpleGetButton.Click += delegate
            {
                StartSimpleGet();
            };
            _statusTimer.Tick += delegate
            {
                UpdateStatus();
            };
        }
    }
}
