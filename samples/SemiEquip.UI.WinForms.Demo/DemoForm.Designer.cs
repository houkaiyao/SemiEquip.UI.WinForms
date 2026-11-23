namespace SemiEquip.UI.WinForms.Demo
{
    public sealed partial class DemoForm
    {
        private void InitializeComponent()
        {
            this.headerPanel = new System.Windows.Forms.Panel();
            this._demoSelector = new System.Windows.Forms.ComboBox();
            this.selectorLabel = new System.Windows.Forms.Label();
            this._pageHost = new System.Windows.Forms.Panel();
            this.headerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(216)))), ((int)(((byte)(224)))));
            this.headerPanel.Controls.Add(this._demoSelector);
            this.headerPanel.Controls.Add(this.selectorLabel);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Padding = new System.Windows.Forms.Padding(24, 18, 24, 12);
            this.headerPanel.Size = new System.Drawing.Size(1582, 64);
            this.headerPanel.TabIndex = 1;
            // 
            // _demoSelector
            // 
            this._demoSelector.Dock = System.Windows.Forms.DockStyle.Left;
            this._demoSelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._demoSelector.Location = new System.Drawing.Point(91, 18);
            this._demoSelector.Name = "_demoSelector";
            this._demoSelector.Size = new System.Drawing.Size(280, 23);
            this._demoSelector.TabIndex = 0;
            // 
            // selectorLabel
            // 
            this.selectorLabel.AutoSize = true;
            this.selectorLabel.Dock = System.Windows.Forms.DockStyle.Left;
            this.selectorLabel.Location = new System.Drawing.Point(24, 18);
            this.selectorLabel.Name = "selectorLabel";
            this.selectorLabel.Padding = new System.Windows.Forms.Padding(0, 5, 12, 0);
            this.selectorLabel.Size = new System.Drawing.Size(67, 20);
            this.selectorLabel.TabIndex = 1;
            this.selectorLabel.Text = "示例控件";
            this.selectorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _pageHost
            // 
            this._pageHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(235)))), ((int)(((byte)(242)))));
            this._pageHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pageHost.Location = new System.Drawing.Point(0, 64);
            this._pageHost.Name = "_pageHost";
            this._pageHost.Padding = new System.Windows.Forms.Padding(24);
            this._pageHost.Size = new System.Drawing.Size(1582, 889);
            this._pageHost.TabIndex = 0;
            // 
            // DemoForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(235)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1582, 953);
            this.Controls.Add(this._pageHost);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(38)))), ((int)(((byte)(46)))));
            this.MinimumSize = new System.Drawing.Size(1200, 800);
            this.Name = "DemoForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SemiEquip.UI.WinForms Demo";
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.ComboBox _demoSelector;
        private System.Windows.Forms.Panel _pageHost;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label selectorLabel;
    }
}
