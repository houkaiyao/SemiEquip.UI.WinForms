using System;
using System.Drawing;
using System.Windows.Forms;
using SemiEquip.UI.WinForms.Controls;

namespace SemiEquip.UI.WinForms.Demo.DemoPages
{
    internal sealed partial class FoupMapDemoPage : UserControl
    {
        private int _timerSlot;
        public FoupMapDemoPage()
        {
            InitializeComponent();
            WireEvents();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
            {
                return;
            }

            LoadSampleSlots();
            _demoTimer.Start();
        }

        private void SetShowSlotNumbers(bool value)
        {
            _foupMap.ShowSlotNumbers = value;
        }

        private void SetShowSlotText(bool value)
        {
            _foupMap.ShowSlotText = value;
        }

        private void SetShowSelectionCheckBoxes(bool value)
        {
            _foupMap.ShowSelectionCheckBoxes = value;
        }

        private void SetShowSlotTip(bool value)
        {
            _foupMap.ShowSlotTip = value;
        }

        private void SetAutoScaleSlotTextFont(bool value)
        {
            _foupMap.AutoScaleSlotTextFont = value;
        }

        private void SetContentPadding(int value)
        {
            _foupMap.ContentPadding = value;
        }

        private void SetSlotTextPadding(int value)
        {
            _foupMap.SlotTextPadding = value;
        }

        private void SetFoupMapWidth(int value)
        {
            _foupMap.Width = value;
        }

        private void SetFoupMapHeight(int value)
        {
            _foupMap.Height = value;
        }

        private void ClearSlots()
        {
            _foupMap.ClearSlots();
            UpdateStatus("ClearSlots 已执行。");
        }

        private void ClearSlotTexts()
        {
            _foupMap.ClearSlotTexts();
            UpdateStatus("ClearSlotTexts 已执行。");
        }

        private void ClearSlotTipTexts()
        {
            _foupMap.ClearSlotTipTexts();
            UpdateStatus("ClearSlotTipTexts 已执行。");
        }

        private void SelectEndSlots()
        {
            _foupMap.ChooseMapData = "1000000000000000000000001";
        }

        private void ClearSlotSelections()
        {
            _foupMap.ClearSlotSelections();
        }

        private void SetGoldSlot()
        {
            _foupMap.SetSlotColor(5, Color.Gold);
            _foupMap.SetSlotText(5, "GOLD");
            UpdateStatus("SetSlotColor(5, Color.Gold) 已执行。");
        }

        private void SetAbnormalSlot()
        {
            _foupMap.SetSlotState(9, FoupSlotState.Abnormal);
            _foupMap.SetSlotTipText(9, "手动设置为 Abnormal");
            UpdateStatus("SetSlotState(9, Abnormal) 已执行。");
        }

        private void UpdateSelectionStatus()
        {
            UpdateStatus(string.Format("ChooseMapData: {0}", _foupMap.ChooseMapData));
        }

        private void LoadSampleSlots()
        {
            _foupMap.ClearSlots();
            _timerSlot = 0;
            for (int slot = 1; slot <= _foupMap.SlotCount; slot++)
            {
                _foupMap.SetSlotText(slot, string.Format("S{0:00}", slot));
                _foupMap.SetSlotTipText(slot, string.Format("Slot {0:00} 示例提示文本", slot));
                if (slot % 11 == 0)
                {
                    _foupMap.SetSlotState(slot, FoupSlotState.Abnormal);
                }
                else if (slot % 5 == 0)
                {
                    _foupMap.SetSlotState(slot, FoupSlotState.AfterProcess);
                }
                else if (slot % 4 == 0)
                {
                    _foupMap.SetSlotState(slot, FoupSlotState.Processing);
                }
                else if (slot % 3 == 0)
                {
                    _foupMap.SetSlotState(slot, FoupSlotState.BeforeProcess);
                }
                else
                {
                    _foupMap.SetSlotState(slot, FoupSlotState.Empty);
                }
            }

            UpdateStatus("Load Sample 已执行。");
        }

        private void OnDemoTimerTick(object sender, EventArgs e)
        {
            if (_foupMap.SlotCount <= 0)
            {
                return;
            }

            _timerSlot++;
            if (_timerSlot > _foupMap.SlotCount)
            {
                _timerSlot = 1;
            }

            FoupSlotState nextState = GetNextState(_foupMap.GetSlotState(_timerSlot));
            _foupMap.SetSlotState(_timerSlot, nextState);
            _foupMap.SetSlotText(_timerSlot, nextState == FoupSlotState.Empty ? string.Empty : string.Format("S{0:00}", _timerSlot));
            _foupMap.SetSlotTipText(_timerSlot, string.Format("Slot {0:00} -> {1}", _timerSlot, nextState));
            _timerLabel.Text = string.Format("Timer：Slot {0:00} -> {1}", _timerSlot, nextState);
            _foupMap.SetSlotText(1, "0000 999");
            _foupMap.SetSlotText(2, "0000  00");
            _foupMap.SetSlotTipText(1, "ASDFGHJKL123456789");
        }

        private static FoupSlotState GetNextState(FoupSlotState state)
        {
            switch (state)
            {
                case FoupSlotState.Empty:
                    return FoupSlotState.BeforeProcess;
                case FoupSlotState.BeforeProcess:
                    return FoupSlotState.Processing;
                case FoupSlotState.Processing:
                    return FoupSlotState.AfterProcess;
                case FoupSlotState.AfterProcess:
                    return FoupSlotState.Abnormal;
                case FoupSlotState.Abnormal:
                case FoupSlotState.Custom:
                default:
                    return FoupSlotState.Empty;
            }
        }

        private void OnFoupSlotClick(object sender, FoupSlotClickEventArgs e)
        {
            string message = string.Format("Slot {0:00}\r\n状态: {1}\r\n颜色: {2}\r\nSlotText: {3}\r\nSlotTipText: {4}\r\nBounds: {5}", e.SlotNumber, _foupMap.GetSlotState(e.SlotNumber), _foupMap.GetSlotColor(e.SlotNumber).Name, _foupMap.GetSlotText(e.SlotNumber), _foupMap.GetSlotTipText(e.SlotNumber), _foupMap.GetSlotBounds(e.SlotNumber));
            UpdateStatus(message);
            _foupMap.SetSlotState(e.SlotNumber, PLCStateToSlotState(900));
        }

        private void UpdateStatus(string text)
        {
            _statusLabel.Text = text;
        }

        /// <summary>
        /// 模拟 PLC 状态转换为 Slot 状态的逻辑
        /// </summary>
        private static FoupSlotState PLCStateToSlotState(int state)
        {
            if (state == 900)
            {
                return FoupSlotState.BeforeProcess;
            }

            if (state == 800)
            {
                return FoupSlotState.Processing;
            }

            if (state == 700)
            {
                return FoupSlotState.AfterProcess;
            }

            if (state == 0)
            {
                return FoupSlotState.Empty;
            }

            if (state == 402)
            {
                return FoupSlotState.Abnormal;
            }

            return FoupSlotState.Empty;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _demoTimer != null)
            {
                _demoTimer.Dispose();
            }

            base.Dispose(disposing);
        }

        private void WireEvents()
        {
            _foupMap.SlotClick += OnFoupSlotClick;
            showNumbersCheckBox.CheckedChanged += delegate
            {
                SetShowSlotNumbers(showNumbersCheckBox.Checked);
            };
            showSlotTextCheckBox.CheckedChanged += delegate
            {
                SetShowSlotText(showSlotTextCheckBox.Checked);
            };
            showSelectionCheckBox.CheckedChanged += delegate
            {
                SetShowSelectionCheckBoxes(showSelectionCheckBox.Checked);
            };
            showSlotTipCheckBox.CheckedChanged += delegate
            {
                SetShowSlotTip(showSlotTipCheckBox.Checked);
            };
            autoTextCheckBox.CheckedChanged += delegate
            {
                SetAutoScaleSlotTextFont(autoTextCheckBox.Checked);
            };
            contentPaddingUpDown.ValueChanged += delegate
            {
                SetContentPadding((int)contentPaddingUpDown.Value);
            };
            textPaddingUpDown.ValueChanged += delegate
            {
                SetSlotTextPadding((int)textPaddingUpDown.Value);
            };
            widthUpDown.ValueChanged += delegate
            {
                SetFoupMapWidth((int)widthUpDown.Value);
            };
            heightUpDown.ValueChanged += delegate
            {
                SetFoupMapHeight((int)heightUpDown.Value);
            };
            resetButton.Click += delegate
            {
                LoadSampleSlots();
            };
            clearSlotsButton.Click += delegate
            {
                ClearSlots();
            };
            clearTextsButton.Click += delegate
            {
                ClearSlotTexts();
            };
            clearTipsButton.Click += delegate
            {
                ClearSlotTipTexts();
            };
            selectEndsButton.Click += delegate
            {
                SelectEndSlots();
            };
            clearSelectButton.Click += delegate
            {
                ClearSlotSelections();
            };
            customColorButton.Click += delegate
            {
                SetGoldSlot();
            };
            abnormalButton.Click += delegate
            {
                SetAbnormalSlot();
            };
            _foupMap.ChooseMapDataChanged += delegate
            {
                UpdateSelectionStatus();
            };
            _demoTimer.Tick += OnDemoTimerTick;
        }
    }
}
