using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SemiEquip.UI.WinForms.Demo.Common;
using SemiEquip.UI.WinForms.Demo.DemoPages;

namespace SemiEquip.UI.WinForms.Demo
{
    public sealed partial class DemoForm : Form
    {
        private List<DemoPageInfo> _demoPages;
        private UserControl _currentPage;
        public DemoForm()
        {
            _demoPages = new List<DemoPageInfo>();
            InitializeComponent();
            WireEvents();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
            {
                return;
            }

            RegisterDemoPages();
            LoadDemoSelectorItems();
        }

        private void RegisterDemoPages()
        {
            _demoPages.Add(new DemoPageInfo("LoadPort / FOUP 工位控件", delegate
            {
                return new LoadPortDemoPage();
            }));
            _demoPages.Add(new DemoPageInfo("内外溢流槽控件", delegate
            {
                return new BathLineDemoPage();
            }));
            _demoPages.Add(new DemoPageInfo("管路与阀件控件", delegate
            {
                return new PipeValveDemoPage();
            }));
            _demoPages.Add(new DemoPageInfo("管路示意图", delegate
            {
                return new PipeLayoutDemoPage();
            }));
            _demoPages.Add(new DemoPageInfo("FOUP Map 控件", delegate
            {
                return new FoupMapDemoPage();
            }));
            _demoPages.Add(new DemoPageInfo("Wafer 控件", delegate
            {
                return new WaferDemoPage();
            }));
            _demoPages.Add(new DemoPageInfo("四色灯控件", delegate
            {
                return new FourColorLightDemoPage();
            }));
            _demoPages.Add(new DemoPageInfo("动作传感器按钮控件", delegate
            {
                return new ActionSensorButtonDemoPage();
            }));
            _demoPages.Add(new DemoPageInfo("Robot Transfer 控件", delegate
            {
                return new RobotTransferDemoPage();
            }));
        }

        private void LoadDemoSelectorItems()
        {
            _demoSelector.Items.Clear();
            for (int index = 0; index < _demoPages.Count; index++)
            {
                _demoSelector.Items.Add(_demoPages[index]);
            }

            if (_demoSelector.Items.Count > 0)
            {
                _demoSelector.SelectedIndex = 0;
            }
        }

        private void OnDemoSelectorSelectedIndexChanged(object sender, EventArgs e)
        {
            DemoPageInfo pageInfo = _demoSelector.SelectedItem as DemoPageInfo;
            if (pageInfo == null)
            {
                return;
            }

            ShowDemoPage(pageInfo);
        }

        private void ShowDemoPage(DemoPageInfo pageInfo)
        {
            if (_currentPage != null)
            {
                _pageHost.Controls.Remove(_currentPage);
                _currentPage.Dispose();
                _currentPage = null;
            }

            _currentPage = pageInfo.CreatePage();
            _currentPage.Dock = DockStyle.Fill;
            _pageHost.Controls.Add(_currentPage);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _currentPage != null)
            {
                _currentPage.Dispose();
                _currentPage = null;
            }

            base.Dispose(disposing);
        }

        private void WireEvents()
        {
            _demoSelector.SelectedIndexChanged += OnDemoSelectorSelectedIndexChanged;
        }
    }
}
