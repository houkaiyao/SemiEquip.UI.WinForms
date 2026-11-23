namespace SemiEquip.UI.WinForms.Demo.DemoPages
{
    internal sealed partial class LoadPortDemoPage
    {
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.emptyPort = new SemiEquip.UI.WinForms.Controls.LoadPortControl();
            this.placedPort = new SemiEquip.UI.WinForms.Controls.LoadPortControl();
            this.loadedPort = new SemiEquip.UI.WinForms.Controls.LoadPortControl();
            this.label3 = new System.Windows.Forms.Label();
            this._preview = new SemiEquip.UI.WinForms.Controls.LoadPortControl();
            this.label4 = new System.Windows.Forms.Label();
            this.emptyButton = new System.Windows.Forms.Button();
            this.placedButton = new System.Windows.Forms.Button();
            this.loadedButton = new System.Windows.Forms.Button();
            this.contentPaddingLabel = new System.Windows.Forms.Label();
            this._contentPaddingInput = new System.Windows.Forms.NumericUpDown();
            this._statusLabel = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.foupTextLabel = new System.Windows.Forms.Label();
            this._foupTextBox = new System.Windows.Forms.TextBox();
            this._showFoupTextCheckBox = new System.Windows.Forms.CheckBox();
            this._showStateTextCheckBox = new System.Windows.Forms.CheckBox();
            this.rotationLabel = new System.Windows.Forms.Label();
            this._rotationAngleInput = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this._contentPaddingInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._rotationAngleInput)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 21F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(24, 24);
            this.label1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(254, 43);
            this.label1.TabIndex = 5;
            this.label1.Text = "LoadPort / FOUP";
            // 
            // label2
            // 
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(129)))), ((int)(((byte)(145)))));
            this.label2.Location = new System.Drawing.Point(24, 75);
            this.label2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(420, 20);
            this.label2.TabIndex = 6;
            this.label2.Text = "简洁俯视图 · 独立名称与整体旋转";
            // 
            // emptyPort
            // 
            this.emptyPort.AccessibleDescription = "未放置";
            this.emptyPort.BackColor = System.Drawing.Color.Transparent;
            this.emptyPort.Location = new System.Drawing.Point(24, 117);
            this.emptyPort.MinimumSize = new System.Drawing.Size(70, 75);
            this.emptyPort.Name = "emptyPort";
            this.emptyPort.Size = new System.Drawing.Size(434, 340);
            this.emptyPort.TabIndex = 4;
            // 
            // placedPort
            // 
            this.placedPort.AccessibleDescription = "已放置";
            this.placedPort.BackColor = System.Drawing.Color.Transparent;
            this.placedPort.FoupText = "LP2";
            this.placedPort.Location = new System.Drawing.Point(474, 117);
            this.placedPort.MinimumSize = new System.Drawing.Size(70, 75);
            this.placedPort.Name = "placedPort";
            this.placedPort.Size = new System.Drawing.Size(434, 340);
            this.placedPort.State = SemiEquip.UI.WinForms.Controls.LoadPortState.Placed;
            this.placedPort.TabIndex = 13;
            // 
            // loadedPort
            // 
            this.loadedPort.AccessibleDescription = "已加载";
            this.loadedPort.BackColor = System.Drawing.Color.Transparent;
            this.loadedPort.FoupText = "LP3";
            this.loadedPort.Location = new System.Drawing.Point(924, 117);
            this.loadedPort.MinimumSize = new System.Drawing.Size(70, 75);
            this.loadedPort.Name = "loadedPort";
            this.loadedPort.Size = new System.Drawing.Size(452, 340);
            this.loadedPort.State = SemiEquip.UI.WinForms.Controls.LoadPortState.Loaded;
            this.loadedPort.TabIndex = 11;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(24, 473);
            this.label3.Margin = new System.Windows.Forms.Padding(0, 16, 0, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(607, 20);
            this.label3.TabIndex = 7;
            this.label3.Text = "未放置：虚线空位     /     已放置：FOUP 与接口留有间隙     /     已加载：FOUP 上移靠近接口，绿色对接标记";
            // 
            // _preview
            // 
            this._preview.AccessibleDescription = "已放置";
            this._preview.BackColor = System.Drawing.Color.Transparent;
            this._preview.Cursor = System.Windows.Forms.Cursors.Hand;
            this._preview.Location = new System.Drawing.Point(27, 518);
            this._preview.MinimumSize = new System.Drawing.Size(70, 75);
            this._preview.Name = "_preview";
            this._preview.Size = new System.Drawing.Size(320, 279);
            this._preview.State = SemiEquip.UI.WinForms.Controls.LoadPortState.Placed;
            this._preview.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei UI", 13F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(521, 535);
            this.label4.Margin = new System.Windows.Forms.Padding(3, 0, 0, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 28);
            this.label4.TabIndex = 8;
            this.label4.Text = "交互预览";
            // 
            // emptyButton
            // 
            this.emptyButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.emptyButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.emptyButton.Location = new System.Drawing.Point(521, 578);
            this.emptyButton.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.emptyButton.Name = "emptyButton";
            this.emptyButton.Size = new System.Drawing.Size(112, 36);
            this.emptyButton.TabIndex = 3;
            this.emptyButton.Text = "未放置";
            this.emptyButton.UseVisualStyleBackColor = false;
            // 
            // placedButton
            // 
            this.placedButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.placedButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.placedButton.Location = new System.Drawing.Point(643, 578);
            this.placedButton.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.placedButton.Name = "placedButton";
            this.placedButton.Size = new System.Drawing.Size(112, 36);
            this.placedButton.TabIndex = 12;
            this.placedButton.Text = "已放置";
            this.placedButton.UseVisualStyleBackColor = false;
            // 
            // loadedButton
            // 
            this.loadedButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.loadedButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.loadedButton.Location = new System.Drawing.Point(765, 578);
            this.loadedButton.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.loadedButton.Name = "loadedButton";
            this.loadedButton.Size = new System.Drawing.Size(112, 36);
            this.loadedButton.TabIndex = 10;
            this.loadedButton.Text = "已加载";
            this.loadedButton.UseVisualStyleBackColor = false;
            // 
            // contentPaddingLabel
            // 
            this.contentPaddingLabel.Location = new System.Drawing.Point(521, 629);
            this.contentPaddingLabel.Name = "contentPaddingLabel";
            this.contentPaddingLabel.Size = new System.Drawing.Size(210, 24);
            this.contentPaddingLabel.TabIndex = 0;
            this.contentPaddingLabel.Text = "渲染内边距（像素）";
            // 
            // _contentPaddingInput
            // 
            this._contentPaddingInput.Location = new System.Drawing.Point(743, 629);
            this._contentPaddingInput.Name = "_contentPaddingInput";
            this._contentPaddingInput.Size = new System.Drawing.Size(120, 27);
            this._contentPaddingInput.TabIndex = 0;
            this._contentPaddingInput.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // _statusLabel
            // 
            this._statusLabel.Location = new System.Drawing.Point(521, 666);
            this._statusLabel.Margin = new System.Windows.Forms.Padding(3, 8, 0, 8);
            this._statusLabel.Name = "_statusLabel";
            this._statusLabel.Size = new System.Drawing.Size(147, 20);
            this._statusLabel.TabIndex = 2;
            this._statusLabel.Text = "State = Placed  /  已放置";
            // 
            // label5
            // 
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(129)))), ((int)(((byte)(145)))));
            this.label5.Location = new System.Drawing.Point(521, 694);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(263, 51);
            this.label5.TabIndex = 9;
            this.label5.Text = "点击左侧控件可循环切换状态。\r\nLP 底板固定，FOUP 向上移动表示加载对接。\r\n俯视图仅展示载具位置与状态。";
            // 
            // foupTextLabel
            // 
            this.foupTextLabel.Location = new System.Drawing.Point(949, 535);
            this.foupTextLabel.Name = "foupTextLabel";
            this.foupTextLabel.Size = new System.Drawing.Size(320, 24);
            this.foupTextLabel.TabIndex = 14;
            this.foupTextLabel.Text = "工位标注（FoupText）";
            // 
            // _foupTextBox
            // 
            this._foupTextBox.Location = new System.Drawing.Point(949, 567);
            this._foupTextBox.Name = "_foupTextBox";
            this._foupTextBox.Size = new System.Drawing.Size(280, 27);
            this._foupTextBox.TabIndex = 15;
            this._foupTextBox.Text = "LP1";
            // 
            // _showFoupTextCheckBox
            // 
            this._showFoupTextCheckBox.Checked = true;
            this._showFoupTextCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this._showFoupTextCheckBox.Location = new System.Drawing.Point(949, 607);
            this._showFoupTextCheckBox.Name = "_showFoupTextCheckBox";
            this._showFoupTextCheckBox.Size = new System.Drawing.Size(360, 26);
            this._showFoupTextCheckBox.TabIndex = 16;
            this._showFoupTextCheckBox.Text = "显示工位标注（ShowFoupText）";
            // 
            // _showStateTextCheckBox
            // 
            this._showStateTextCheckBox.Checked = true;
            this._showStateTextCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this._showStateTextCheckBox.Location = new System.Drawing.Point(949, 641);
            this._showStateTextCheckBox.Name = "_showStateTextCheckBox";
            this._showStateTextCheckBox.Size = new System.Drawing.Size(360, 26);
            this._showStateTextCheckBox.TabIndex = 17;
            this._showStateTextCheckBox.Text = "显示状态文字（ShowStateText）";
            // 
            // rotationLabel
            // 
            this.rotationLabel.Location = new System.Drawing.Point(949, 683);
            this.rotationLabel.Name = "rotationLabel";
            this.rotationLabel.Size = new System.Drawing.Size(360, 24);
            this.rotationLabel.TabIndex = 18;
            this.rotationLabel.Text = "整体渲染角度（顺时针，单位：度）";
            // 
            // _rotationAngleInput
            // 
            this._rotationAngleInput.DecimalPlaces = 1;
            this._rotationAngleInput.Increment = new decimal(new int[] {
            15,
            0,
            0,
            0});
            this._rotationAngleInput.Location = new System.Drawing.Point(949, 715);
            this._rotationAngleInput.Maximum = new decimal(new int[] {
            360,
            0,
            0,
            0});
            this._rotationAngleInput.Name = "_rotationAngleInput";
            this._rotationAngleInput.Size = new System.Drawing.Size(140, 27);
            this._rotationAngleInput.TabIndex = 19;
            // 
            // LoadPortDemoPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.contentPaddingLabel);
            this.Controls.Add(this._contentPaddingInput);
            this.Controls.Add(this._preview);
            this.Controls.Add(this._statusLabel);
            this.Controls.Add(this.emptyButton);
            this.Controls.Add(this.emptyPort);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.loadedButton);
            this.Controls.Add(this.loadedPort);
            this.Controls.Add(this.placedButton);
            this.Controls.Add(this.placedPort);
            this.Controls.Add(this.foupTextLabel);
            this.Controls.Add(this._foupTextBox);
            this.Controls.Add(this._showFoupTextCheckBox);
            this.Controls.Add(this._showStateTextCheckBox);
            this.Controls.Add(this.rotationLabel);
            this.Controls.Add(this._rotationAngleInput);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(61)))), ((int)(((byte)(78)))));
            this.Name = "LoadPortDemoPage";
            this.Size = new System.Drawing.Size(1400, 850);
            ((System.ComponentModel.ISupportInitialize)(this._contentPaddingInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._rotationAngleInput)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private SemiEquip.UI.WinForms.Controls.LoadPortControl _preview;
        private System.Windows.Forms.Label contentPaddingLabel;
        private System.Windows.Forms.NumericUpDown _contentPaddingInput;
        private System.Windows.Forms.Label _statusLabel;
        private System.Windows.Forms.Button emptyButton;
        private System.Windows.Forms.Button placedButton;
        private System.Windows.Forms.Button loadedButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private SemiEquip.UI.WinForms.Controls.LoadPortControl emptyPort;
        private SemiEquip.UI.WinForms.Controls.LoadPortControl placedPort;
        private SemiEquip.UI.WinForms.Controls.LoadPortControl loadedPort;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label foupTextLabel;
        private System.Windows.Forms.TextBox _foupTextBox;
        private System.Windows.Forms.CheckBox _showFoupTextCheckBox;
        private System.Windows.Forms.CheckBox _showStateTextCheckBox;
        private System.Windows.Forms.Label rotationLabel;
        private System.Windows.Forms.NumericUpDown _rotationAngleInput;
    }
}
