using System;
using System.Drawing;
using System.Windows.Forms;
using SemiEquip.UI.WinForms.Controls;

namespace SemiEquip.UI.WinForms.Demo.DemoPages
{
    internal sealed partial class LoadPortDemoPage : UserControl
    {
        public LoadPortDemoPage()
        {
            InitializeComponent();
            WireEvents();
        }

        private void OnStateButtonClick(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button != null && button.Tag is LoadPortState)
            {
                _preview.State = (LoadPortState)button.Tag;
            }
        }

        private void OnContentPaddingChanged(object sender, EventArgs e)
        {
            _preview.ContentPadding = (int)_contentPaddingInput.Value;
        }

        private void OnPreviewStateChanged(object sender, EventArgs e)
        {
            _statusLabel.Text = "State = " + _preview.State + "  /  " + _preview.StateText;
        }

        private void OnPreviewClick(object sender, EventArgs e)
        {
            _preview.State = (LoadPortState)(((int)_preview.State + 1) % 3);
        }

        private void WireEvents()
        {
            emptyButton.Tag = LoadPortState.Empty;
            placedButton.Tag = LoadPortState.Placed;
            loadedButton.Tag = LoadPortState.Loaded;
            emptyButton.Click += OnStateButtonClick;
            placedButton.Click += OnStateButtonClick;
            loadedButton.Click += OnStateButtonClick;
            _contentPaddingInput.ValueChanged += OnContentPaddingChanged;
            _preview.StateChanged += OnPreviewStateChanged;
            _preview.Click += OnPreviewClick;
            _foupTextBox.TextChanged += OnFoupTextChanged;
            _showFoupTextCheckBox.CheckedChanged += OnFoupTextVisibilityChanged;
            _showStateTextCheckBox.CheckedChanged += OnStateTextVisibilityChanged;
            _rotationAngleInput.ValueChanged += OnRotationAngleChanged;
        }

        private void OnFoupTextChanged(object sender, EventArgs e)
        {
            _preview.FoupText = _foupTextBox.Text;
        }

        private void OnFoupTextVisibilityChanged(object sender, EventArgs e)
        {
            _preview.ShowFoupText = _showFoupTextCheckBox.Checked;
        }

        private void OnStateTextVisibilityChanged(object sender, EventArgs e)
        {
            _preview.ShowStateText = _showStateTextCheckBox.Checked;
        }

        private void OnRotationAngleChanged(object sender, EventArgs e)
        {
            _preview.RotationAngle = (float)_rotationAngleInput.Value;
        }
    }
}
