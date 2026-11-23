namespace SemiEquip.UI.WinForms.Demo.DemoPages
{
    internal sealed partial class RobotTransferDemoPage
    {
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.titleLabel = new System.Windows.Forms.Label();
            this._statusLabel = new System.Windows.Forms.Label();
            this.commandGroup = new System.Windows.Forms.GroupBox();
            this._actionComboBox = new System.Windows.Forms.ComboBox();
            this._angleInput = new System.Windows.Forms.NumericUpDown();
            this._forkComboBox = new System.Windows.Forms.ComboBox();
            this.extendButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.pushDistanceInput = new System.Windows.Forms.NumericUpDown();
            this.retractButton = new System.Windows.Forms.Button();
            this.simpleGetButton = new System.Windows.Forms.Button();
            this.startButton = new System.Windows.Forms.Button();
            this._statusTimer = new System.Windows.Forms.Timer(this.components);
            this._robotControl = new SemiEquip.UI.WinForms.Controls.RobotTransferControl();
            this.commandGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._angleInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pushDistanceInput)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(652, 32);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(716, 32);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Robot Transfer Control";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _statusLabel
            // 
            this._statusLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._statusLabel.Location = new System.Drawing.Point(628, 278);
            this._statusLabel.Name = "_statusLabel";
            this._statusLabel.Padding = new System.Windows.Forms.Padding(10);
            this._statusLabel.Size = new System.Drawing.Size(420, 150);
            this._statusLabel.TabIndex = 1;
            // 
            // commandGroup
            // 
            this.commandGroup.Controls.Add(this._actionComboBox);
            this.commandGroup.Controls.Add(this._angleInput);
            this.commandGroup.Controls.Add(this._forkComboBox);
            this.commandGroup.Controls.Add(this.extendButton);
            this.commandGroup.Controls.Add(this.label1);
            this.commandGroup.Controls.Add(this.label2);
            this.commandGroup.Controls.Add(this.label3);
            this.commandGroup.Controls.Add(this.label4);
            this.commandGroup.Controls.Add(this.pushDistanceInput);
            this.commandGroup.Controls.Add(this.retractButton);
            this.commandGroup.Controls.Add(this.simpleGetButton);
            this.commandGroup.Controls.Add(this.startButton);
            this.commandGroup.Location = new System.Drawing.Point(628, 64);
            this.commandGroup.Name = "commandGroup";
            this.commandGroup.Size = new System.Drawing.Size(420, 190);
            this.commandGroup.TabIndex = 2;
            this.commandGroup.TabStop = false;
            this.commandGroup.Text = "Command";
            // 
            // _actionComboBox
            // 
            this._actionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._actionComboBox.Items.AddRange(new object[] {
            SemiEquip.UI.WinForms.Controls.RobotTransferAction.None,
            SemiEquip.UI.WinForms.Controls.RobotTransferAction.Get,
            SemiEquip.UI.WinForms.Controls.RobotTransferAction.Put});
            this._actionComboBox.Location = new System.Drawing.Point(120, 102);
            this._actionComboBox.Name = "_actionComboBox";
            this._actionComboBox.Size = new System.Drawing.Size(130, 23);
            this._actionComboBox.TabIndex = 6;
            // 
            // _angleInput
            // 
            this._angleInput.Increment = new decimal(new int[] {
            15,
            0,
            0,
            0});
            this._angleInput.Location = new System.Drawing.Point(120, 30);
            this._angleInput.Maximum = new decimal(new int[] {
            360,
            0,
            0,
            0});
            this._angleInput.Minimum = new decimal(new int[] {
            360,
            0,
            0,
            -2147483648});
            this._angleInput.Name = "_angleInput";
            this._angleInput.Size = new System.Drawing.Size(90, 21);
            this._angleInput.TabIndex = 4;
            this._angleInput.Value = new decimal(new int[] {
            90,
            0,
            0,
            0});
            // 
            // _forkComboBox
            // 
            this._forkComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._forkComboBox.Items.AddRange(new object[] {
            SemiEquip.UI.WinForms.Controls.RobotFork.Fork1,
            SemiEquip.UI.WinForms.Controls.RobotFork.Fork2});
            this._forkComboBox.Location = new System.Drawing.Point(120, 66);
            this._forkComboBox.Name = "_forkComboBox";
            this._forkComboBox.Size = new System.Drawing.Size(130, 23);
            this._forkComboBox.TabIndex = 5;
            // 
            // extendButton
            // 
            this.extendButton.Location = new System.Drawing.Point(270, 64);
            this.extendButton.Name = "extendButton";
            this.extendButton.Size = new System.Drawing.Size(110, 28);
            this.extendButton.TabIndex = 9;
            this.extendButton.Text = "Extend";
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(16, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "Angle";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(16, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 22);
            this.label2.TabIndex = 1;
            this.label2.Text = "Fork";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(16, 105);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 22);
            this.label3.TabIndex = 2;
            this.label3.Text = "Action";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(16, 141);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 22);
            this.label4.TabIndex = 3;
            this.label4.Text = "PushDistance";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pushDistanceInput
            // 
            this.pushDistanceInput.DecimalPlaces = 1;
            this.pushDistanceInput.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.pushDistanceInput.Location = new System.Drawing.Point(120, 138);
            this.pushDistanceInput.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.pushDistanceInput.Name = "pushDistanceInput";
            this.pushDistanceInput.Size = new System.Drawing.Size(130, 21);
            this.pushDistanceInput.TabIndex = 7;
            this.pushDistanceInput.Value = new decimal(new int[] {
            138,
            0,
            0,
            0});
            // 
            // retractButton
            // 
            this.retractButton.Location = new System.Drawing.Point(270, 100);
            this.retractButton.Name = "retractButton";
            this.retractButton.Size = new System.Drawing.Size(110, 28);
            this.retractButton.TabIndex = 10;
            this.retractButton.Text = "Retract";
            // 
            // simpleGetButton
            // 
            this.simpleGetButton.Location = new System.Drawing.Point(270, 136);
            this.simpleGetButton.Name = "simpleGetButton";
            this.simpleGetButton.Size = new System.Drawing.Size(110, 28);
            this.simpleGetButton.TabIndex = 11;
            this.simpleGetButton.Text = "Simple GET";
            // 
            // startButton
            // 
            this.startButton.Location = new System.Drawing.Point(270, 28);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(110, 28);
            this.startButton.TabIndex = 8;
            this.startButton.Text = "Start";
            // 
            // _robotControl
            // 
            this._robotControl.BackColor = System.Drawing.Color.Transparent;
            this._robotControl.Location = new System.Drawing.Point(108, 109);
            this._robotControl.MinimumSize = new System.Drawing.Size(80, 80);
            this._robotControl.Name = "_robotControl";
            this._robotControl.Size = new System.Drawing.Size(372, 259);
            this._robotControl.TabIndex = 0;
            // 
            // RobotTransferDemoPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(235)))), ((int)(((byte)(242)))));
            this.Controls.Add(this._robotControl);
            this.Controls.Add(this._statusLabel);
            this.Controls.Add(this.commandGroup);
            this.Controls.Add(this.titleLabel);
            this.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(38)))), ((int)(((byte)(46)))));
            this.Name = "RobotTransferDemoPage";
            this.Padding = new System.Windows.Forms.Padding(8);
            this.Size = new System.Drawing.Size(1400, 850);
            this.commandGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._angleInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pushDistanceInput)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Button simpleGetButton;
        private System.Windows.Forms.Button retractButton;
        private System.Windows.Forms.Button extendButton;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.NumericUpDown pushDistanceInput;
        private SemiEquip.UI.WinForms.Controls.RobotTransferControl _robotControl;
        private System.Windows.Forms.NumericUpDown _angleInput;
        private System.Windows.Forms.ComboBox _forkComboBox;
        private System.Windows.Forms.ComboBox _actionComboBox;
        private System.Windows.Forms.Label _statusLabel;
        private System.Windows.Forms.Timer _statusTimer;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.GroupBox commandGroup;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.ComponentModel.IContainer components;
    }
}
