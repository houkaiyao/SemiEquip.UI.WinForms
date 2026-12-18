namespace SemiEquip.UI.WinForms.Demo.DemoPages
{
    internal sealed partial class PipeValveDemoPage
    {
        private void InitializeComponent()
        {
            this.sceneLabel = new System.Windows.Forms.Label();
            this.bathLabel = new System.Windows.Forms.Label();
            this.diwLabel = new System.Windows.Forms.Label();
            this.diwSupplyPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.diwValve = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.diwFeedPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.diwElbowPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.diwInletPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.chemicalLabel = new System.Windows.Forms.Label();
            this.chemicalSupplyPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.chemicalValve = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.chemicalFeedPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.chemicalElbowPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.chemicalInletPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.outletPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.outletValve = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.returnLabel = new System.Windows.Forms.Label();
            this.returnBottomPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.returnBottomElbowPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.returnLowerPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.returnCrossoverPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.returnUpperPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.returnTopElbowPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.returnInletPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.nitrogenLabel = new System.Windows.Forms.Label();
            this.nitrogenSupplyPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.nitrogenMiddlePipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.nitrogenValve = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.nitrogenInletPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.drainLabel = new System.Windows.Forms.Label();
            this.drainPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.drainElbowPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.drainOutletPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.bathLine = new SemiEquip.UI.WinForms.Controls.BathLineControl();
            this.partsLabel = new System.Windows.Forms.Label();
            this.horizontalPartPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.horizontalPartLabel = new System.Windows.Forms.Label();
            this.verticalPartPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.verticalPartLabel = new System.Windows.Forms.Label();
            this.elbowLeftBottomPartPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.elbowLeftBottomPartLabel = new System.Windows.Forms.Label();
            this.elbowRightBottomPartPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.elbowRightBottomPartLabel = new System.Windows.Forms.Label();
            this.elbowRightTopPartPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.elbowRightTopPartLabel = new System.Windows.Forms.Label();
            this.elbowLeftTopPartPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.elbowLeftTopPartLabel = new System.Windows.Forms.Label();
            this.teeBottomPartPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.teeBottomPartLabel = new System.Windows.Forms.Label();
            this.teeRightPartPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.teeRightPartLabel = new System.Windows.Forms.Label();
            this.crossPartPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossPartLabel = new System.Windows.Forms.Label();
            this.capPartPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.capPartLabel = new System.Windows.Forms.Label();
            this.crossoverVerticalPartPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossoverVerticalPartLabel = new System.Windows.Forms.Label();
            this.crossoverHorizontalPartPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossoverHorizontalPartLabel = new System.Windows.Forms.Label();
            this.emptyPartPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.emptyPartLabel = new System.Windows.Forms.Label();
            this.twoWayOnPartValve = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.twoWayOnPartLabel = new System.Windows.Forms.Label();
            this.twoWayVerticalPartValve = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.twoWayVerticalPartLabel = new System.Windows.Forms.Label();
            this.threeWayBottomPartValve = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.threeWayBottomPartLabel = new System.Windows.Forms.Label();
            this.threeWayTopPartValve = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.threeWayTopPartLabel = new System.Windows.Forms.Label();
            this.threeWaySidePartValve = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.threeWaySidePartLabel = new System.Windows.Forms.Label();
            this.fixedPartValve = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.fixedPartLabel = new System.Windows.Forms.Label();
            this.settingsGroup = new System.Windows.Forms.GroupBox();
            this.flowStyleLabel = new System.Windows.Forms.Label();
            this.flowStyle = new System.Windows.Forms.ComboBox();
            this.flowSpeedLabel = new System.Windows.Forms.Label();
            this.flowSpeed = new System.Windows.Forms.NumericUpDown();
            this.pipeWidthLabel = new System.Windows.Forms.Label();
            this.pipeWidth = new System.Windows.Forms.NumericUpDown();
            this.outlineColorButton = new System.Windows.Forms.Button();
            this.onColorButton = new System.Windows.Forms.Button();
            this.offColorButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.flowSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pipeWidth)).BeginInit();
            this.settingsGroup.SuspendLayout();
            this.SuspendLayout();
            // 
            // sceneLabel
            // 
            this.sceneLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.sceneLabel.AutoSize = false;
            this.sceneLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.sceneLabel.Location = new System.Drawing.Point(16, 12);
            this.sceneLabel.Name = "sceneLabel";
            this.sceneLabel.Size = new System.Drawing.Size(880, 24);
            this.sceneLabel.Text = "槽体周围的管路：点击阀件模拟设备状态回写。V-03 OFF 为循环回流，ON 为排液。";
            this.sceneLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bathLabel
            // 
            this.bathLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.bathLabel.AutoSize = false;
            this.bathLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.bathLabel.Location = new System.Drawing.Point(396, 480);
            this.bathLabel.Name = "bathLabel";
            this.bathLabel.Size = new System.Drawing.Size(140, 20);
            this.bathLabel.Text = "BATH-1 / SC1";
            this.bathLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // diwLabel
            // 
            this.diwLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.diwLabel.AutoSize = false;
            this.diwLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.diwLabel.Location = new System.Drawing.Point(46, 82);
            this.diwLabel.Name = "diwLabel";
            this.diwLabel.Size = new System.Drawing.Size(80, 18);
            this.diwLabel.Text = "DIW";
            this.diwLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // diwSupplyPipe
            // 
            this.diwSupplyPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.diwSupplyPipe.AutoSize = false;
            this.diwSupplyPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.diwSupplyPipe.HasMedium = true;
            this.diwSupplyPipe.Location = new System.Drawing.Point(46, 102);
            this.diwSupplyPipe.Name = "diwSupplyPipe";
            this.diwSupplyPipe.Size = new System.Drawing.Size(120, 24);
            // 
            // diwValve
            // 
            this.diwValve.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.diwValve.AutoSize = false;
            this.diwValve.Dock = System.Windows.Forms.DockStyle.None;
            this.diwValve.HasMedium = true;
            this.diwValve.IsFlowing = true;
            this.diwValve.Location = new System.Drawing.Point(166, 86);
            this.diwValve.Name = "diwValve";
            this.diwValve.Size = new System.Drawing.Size(64, 56);
            this.diwValve.ValveText = "V-01";
            // 
            // diwFeedPipe
            // 
            this.diwFeedPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.diwFeedPipe.AutoSize = false;
            this.diwFeedPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.diwFeedPipe.Location = new System.Drawing.Point(230, 102);
            this.diwFeedPipe.Name = "diwFeedPipe";
            this.diwFeedPipe.Size = new System.Drawing.Size(152, 24);
            // 
            // diwElbowPipe
            // 
            this.diwElbowPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.diwElbowPipe.AutoSize = false;
            this.diwElbowPipe.ConnectBottom = true;
            this.diwElbowPipe.ConnectRight = false;
            this.diwElbowPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.diwElbowPipe.Location = new System.Drawing.Point(382, 102);
            this.diwElbowPipe.Name = "diwElbowPipe";
            this.diwElbowPipe.Size = new System.Drawing.Size(24, 24);
            // 
            // diwInletPipe
            // 
            this.diwInletPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.diwInletPipe.AutoSize = false;
            this.diwInletPipe.ConnectBottom = true;
            this.diwInletPipe.ConnectLeft = false;
            this.diwInletPipe.ConnectRight = false;
            this.diwInletPipe.ConnectTop = true;
            this.diwInletPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.diwInletPipe.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.diwInletPipe.Location = new System.Drawing.Point(382, 126);
            this.diwInletPipe.Name = "diwInletPipe";
            this.diwInletPipe.Size = new System.Drawing.Size(24, 68);
            // 
            // chemicalLabel
            // 
            this.chemicalLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.chemicalLabel.AutoSize = false;
            this.chemicalLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.chemicalLabel.Location = new System.Drawing.Point(806, 112);
            this.chemicalLabel.Name = "chemicalLabel";
            this.chemicalLabel.Size = new System.Drawing.Size(80, 18);
            this.chemicalLabel.Text = "CHEM";
            this.chemicalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // chemicalSupplyPipe
            // 
            this.chemicalSupplyPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.chemicalSupplyPipe.AutoSize = false;
            this.chemicalSupplyPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.chemicalSupplyPipe.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.chemicalSupplyPipe.HasMedium = true;
            this.chemicalSupplyPipe.IsFlowing = true;
            this.chemicalSupplyPipe.Location = new System.Drawing.Point(706, 132);
            this.chemicalSupplyPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.chemicalSupplyPipe.Name = "chemicalSupplyPipe";
            this.chemicalSupplyPipe.Size = new System.Drawing.Size(180, 24);
            // 
            // chemicalValve
            // 
            this.chemicalValve.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.chemicalValve.AutoSize = false;
            this.chemicalValve.Dock = System.Windows.Forms.DockStyle.None;
            this.chemicalValve.HasMedium = true;
            this.chemicalValve.InletSide = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.chemicalValve.IsFlowing = true;
            this.chemicalValve.IsOn = true;
            this.chemicalValve.Location = new System.Drawing.Point(642, 116);
            this.chemicalValve.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.chemicalValve.Name = "chemicalValve";
            this.chemicalValve.Size = new System.Drawing.Size(64, 56);
            this.chemicalValve.ValveText = "V-02";
            // 
            // chemicalFeedPipe
            // 
            this.chemicalFeedPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.chemicalFeedPipe.AutoSize = false;
            this.chemicalFeedPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.chemicalFeedPipe.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.chemicalFeedPipe.HasMedium = true;
            this.chemicalFeedPipe.IsFlowing = true;
            this.chemicalFeedPipe.Location = new System.Drawing.Point(494, 132);
            this.chemicalFeedPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.chemicalFeedPipe.Name = "chemicalFeedPipe";
            this.chemicalFeedPipe.Size = new System.Drawing.Size(148, 24);
            // 
            // chemicalElbowPipe
            // 
            this.chemicalElbowPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.chemicalElbowPipe.AutoSize = false;
            this.chemicalElbowPipe.ConnectBottom = true;
            this.chemicalElbowPipe.ConnectLeft = false;
            this.chemicalElbowPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.chemicalElbowPipe.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.chemicalElbowPipe.HasMedium = true;
            this.chemicalElbowPipe.IsFlowing = true;
            this.chemicalElbowPipe.Location = new System.Drawing.Point(470, 132);
            this.chemicalElbowPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.chemicalElbowPipe.Name = "chemicalElbowPipe";
            this.chemicalElbowPipe.Size = new System.Drawing.Size(24, 24);
            // 
            // chemicalInletPipe
            // 
            this.chemicalInletPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.chemicalInletPipe.AutoSize = false;
            this.chemicalInletPipe.ConnectBottom = true;
            this.chemicalInletPipe.ConnectLeft = false;
            this.chemicalInletPipe.ConnectRight = false;
            this.chemicalInletPipe.ConnectTop = true;
            this.chemicalInletPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.chemicalInletPipe.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.chemicalInletPipe.HasMedium = true;
            this.chemicalInletPipe.IsFlowing = true;
            this.chemicalInletPipe.Location = new System.Drawing.Point(470, 156);
            this.chemicalInletPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.chemicalInletPipe.Name = "chemicalInletPipe";
            this.chemicalInletPipe.Size = new System.Drawing.Size(24, 38);
            // 
            // outletPipe
            // 
            this.outletPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.outletPipe.AutoSize = false;
            this.outletPipe.ConnectBottom = true;
            this.outletPipe.ConnectLeft = false;
            this.outletPipe.ConnectRight = false;
            this.outletPipe.ConnectTop = true;
            this.outletPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.outletPipe.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.outletPipe.HasMedium = true;
            this.outletPipe.IsFlowing = true;
            this.outletPipe.Location = new System.Drawing.Point(364, 474);
            this.outletPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.outletPipe.Name = "outletPipe";
            this.outletPipe.Size = new System.Drawing.Size(24, 34);
            // 
            // outletValve
            // 
            this.outletValve.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.outletValve.AutoSize = false;
            this.outletValve.CommonPort = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.outletValve.Dock = System.Windows.Forms.DockStyle.None;
            this.outletValve.HasMedium = true;
            this.outletValve.IsFlowing = true;
            this.outletValve.Location = new System.Drawing.Point(340, 508);
            this.outletValve.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.outletValve.Name = "outletValve";
            this.outletValve.OffPort = SemiEquip.UI.WinForms.Controls.PipeSide.Left;
            this.outletValve.OnPort = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.outletValve.Size = new System.Drawing.Size(72, 72);
            this.outletValve.ValveText = "V-03";
            this.outletValve.ValveType = SemiEquip.UI.WinForms.Controls.ValveType.ThreeWay;
            // 
            // returnLabel
            // 
            this.returnLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.returnLabel.AutoSize = false;
            this.returnLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.returnLabel.Location = new System.Drawing.Point(166, 560);
            this.returnLabel.Name = "returnLabel";
            this.returnLabel.Size = new System.Drawing.Size(120, 18);
            this.returnLabel.Text = "循环回流";
            this.returnLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // returnBottomPipe
            // 
            this.returnBottomPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.returnBottomPipe.AutoSize = false;
            this.returnBottomPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.returnBottomPipe.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.returnBottomPipe.HasMedium = true;
            this.returnBottomPipe.IsFlowing = true;
            this.returnBottomPipe.Location = new System.Drawing.Point(166, 532);
            this.returnBottomPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.returnBottomPipe.Name = "returnBottomPipe";
            this.returnBottomPipe.Size = new System.Drawing.Size(174, 24);
            // 
            // returnBottomElbowPipe
            // 
            this.returnBottomElbowPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.returnBottomElbowPipe.AutoSize = false;
            this.returnBottomElbowPipe.ConnectLeft = false;
            this.returnBottomElbowPipe.ConnectTop = true;
            this.returnBottomElbowPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.returnBottomElbowPipe.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.returnBottomElbowPipe.HasMedium = true;
            this.returnBottomElbowPipe.IsFlowing = true;
            this.returnBottomElbowPipe.Location = new System.Drawing.Point(142, 532);
            this.returnBottomElbowPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.returnBottomElbowPipe.Name = "returnBottomElbowPipe";
            this.returnBottomElbowPipe.Size = new System.Drawing.Size(24, 24);
            // 
            // returnLowerPipe
            // 
            this.returnLowerPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.returnLowerPipe.AutoSize = false;
            this.returnLowerPipe.ConnectBottom = true;
            this.returnLowerPipe.ConnectLeft = false;
            this.returnLowerPipe.ConnectRight = false;
            this.returnLowerPipe.ConnectTop = true;
            this.returnLowerPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.returnLowerPipe.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Bottom;
            this.returnLowerPipe.HasMedium = true;
            this.returnLowerPipe.IsFlowing = true;
            this.returnLowerPipe.Location = new System.Drawing.Point(142, 452);
            this.returnLowerPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.returnLowerPipe.Name = "returnLowerPipe";
            this.returnLowerPipe.Size = new System.Drawing.Size(24, 80);
            // 
            // returnCrossoverPipe
            // 
            this.returnCrossoverPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.returnCrossoverPipe.AutoSize = false;
            this.returnCrossoverPipe.CrossFlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Bottom;
            this.returnCrossoverPipe.CrossHasMedium = true;
            this.returnCrossoverPipe.CrossIsFlowing = true;
            this.returnCrossoverPipe.CrossMediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.returnCrossoverPipe.Crossover = true;
            this.returnCrossoverPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.returnCrossoverPipe.HasMedium = true;
            this.returnCrossoverPipe.Location = new System.Drawing.Point(126, 396);
            this.returnCrossoverPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(180)))), ((int)(((byte)(138)))));
            this.returnCrossoverPipe.Name = "returnCrossoverPipe";
            this.returnCrossoverPipe.Size = new System.Drawing.Size(56, 56);
            // 
            // returnUpperPipe
            // 
            this.returnUpperPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.returnUpperPipe.AutoSize = false;
            this.returnUpperPipe.ConnectBottom = true;
            this.returnUpperPipe.ConnectLeft = false;
            this.returnUpperPipe.ConnectRight = false;
            this.returnUpperPipe.ConnectTop = true;
            this.returnUpperPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.returnUpperPipe.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Bottom;
            this.returnUpperPipe.HasMedium = true;
            this.returnUpperPipe.IsFlowing = true;
            this.returnUpperPipe.Location = new System.Drawing.Point(142, 386);
            this.returnUpperPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.returnUpperPipe.Name = "returnUpperPipe";
            this.returnUpperPipe.Size = new System.Drawing.Size(24, 10);
            // 
            // returnTopElbowPipe
            // 
            this.returnTopElbowPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.returnTopElbowPipe.AutoSize = false;
            this.returnTopElbowPipe.ConnectBottom = true;
            this.returnTopElbowPipe.ConnectLeft = false;
            this.returnTopElbowPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.returnTopElbowPipe.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Bottom;
            this.returnTopElbowPipe.HasMedium = true;
            this.returnTopElbowPipe.IsFlowing = true;
            this.returnTopElbowPipe.Location = new System.Drawing.Point(142, 362);
            this.returnTopElbowPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.returnTopElbowPipe.Name = "returnTopElbowPipe";
            this.returnTopElbowPipe.Size = new System.Drawing.Size(24, 24);
            // 
            // returnInletPipe
            // 
            this.returnInletPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.returnInletPipe.AutoSize = false;
            this.returnInletPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.returnInletPipe.HasMedium = true;
            this.returnInletPipe.IsFlowing = true;
            this.returnInletPipe.Location = new System.Drawing.Point(166, 362);
            this.returnInletPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.returnInletPipe.Name = "returnInletPipe";
            this.returnInletPipe.Size = new System.Drawing.Size(202, 24);
            // 
            // nitrogenLabel
            // 
            this.nitrogenLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.nitrogenLabel.AutoSize = false;
            this.nitrogenLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.nitrogenLabel.Location = new System.Drawing.Point(46, 392);
            this.nitrogenLabel.Name = "nitrogenLabel";
            this.nitrogenLabel.Size = new System.Drawing.Size(60, 18);
            this.nitrogenLabel.Text = "N2";
            this.nitrogenLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nitrogenSupplyPipe
            // 
            this.nitrogenSupplyPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.nitrogenSupplyPipe.AutoSize = false;
            this.nitrogenSupplyPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.nitrogenSupplyPipe.HasMedium = true;
            this.nitrogenSupplyPipe.Location = new System.Drawing.Point(46, 412);
            this.nitrogenSupplyPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(180)))), ((int)(((byte)(138)))));
            this.nitrogenSupplyPipe.Name = "nitrogenSupplyPipe";
            this.nitrogenSupplyPipe.Size = new System.Drawing.Size(80, 24);
            // 
            // nitrogenMiddlePipe
            // 
            this.nitrogenMiddlePipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.nitrogenMiddlePipe.AutoSize = false;
            this.nitrogenMiddlePipe.Dock = System.Windows.Forms.DockStyle.None;
            this.nitrogenMiddlePipe.HasMedium = true;
            this.nitrogenMiddlePipe.Location = new System.Drawing.Point(182, 412);
            this.nitrogenMiddlePipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(180)))), ((int)(((byte)(138)))));
            this.nitrogenMiddlePipe.Name = "nitrogenMiddlePipe";
            this.nitrogenMiddlePipe.Size = new System.Drawing.Size(30, 24);
            // 
            // nitrogenValve
            // 
            this.nitrogenValve.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.nitrogenValve.AutoSize = false;
            this.nitrogenValve.Dock = System.Windows.Forms.DockStyle.None;
            this.nitrogenValve.HasMedium = true;
            this.nitrogenValve.IsFlowing = true;
            this.nitrogenValve.Location = new System.Drawing.Point(212, 396);
            this.nitrogenValve.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(180)))), ((int)(((byte)(138)))));
            this.nitrogenValve.Name = "nitrogenValve";
            this.nitrogenValve.Size = new System.Drawing.Size(64, 56);
            this.nitrogenValve.ValveText = "V-04";
            // 
            // nitrogenInletPipe
            // 
            this.nitrogenInletPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.nitrogenInletPipe.AutoSize = false;
            this.nitrogenInletPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.nitrogenInletPipe.Location = new System.Drawing.Point(276, 412);
            this.nitrogenInletPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(180)))), ((int)(((byte)(138)))));
            this.nitrogenInletPipe.Name = "nitrogenInletPipe";
            this.nitrogenInletPipe.Size = new System.Drawing.Size(92, 24);
            // 
            // drainLabel
            // 
            this.drainLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainLabel.AutoSize = false;
            this.drainLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.drainLabel.Location = new System.Drawing.Point(796, 590);
            this.drainLabel.Name = "drainLabel";
            this.drainLabel.Size = new System.Drawing.Size(80, 18);
            this.drainLabel.Text = "DRAIN";
            this.drainLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // drainPipe
            // 
            this.drainPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainPipe.AutoSize = false;
            this.drainPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.drainPipe.Location = new System.Drawing.Point(412, 532);
            this.drainPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.drainPipe.Name = "drainPipe";
            this.drainPipe.Size = new System.Drawing.Size(352, 24);
            // 
            // drainElbowPipe
            // 
            this.drainElbowPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainElbowPipe.AutoSize = false;
            this.drainElbowPipe.ConnectBottom = true;
            this.drainElbowPipe.ConnectRight = false;
            this.drainElbowPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.drainElbowPipe.Location = new System.Drawing.Point(764, 532);
            this.drainElbowPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.drainElbowPipe.Name = "drainElbowPipe";
            this.drainElbowPipe.Size = new System.Drawing.Size(24, 24);
            // 
            // drainOutletPipe
            // 
            this.drainOutletPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainOutletPipe.AutoSize = false;
            this.drainOutletPipe.ConnectBottom = true;
            this.drainOutletPipe.ConnectLeft = false;
            this.drainOutletPipe.ConnectRight = false;
            this.drainOutletPipe.ConnectTop = true;
            this.drainOutletPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.drainOutletPipe.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.drainOutletPipe.Location = new System.Drawing.Point(764, 556);
            this.drainOutletPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.drainOutletPipe.Name = "drainOutletPipe";
            this.drainOutletPipe.Size = new System.Drawing.Size(24, 68);
            // 
            // bathLine
            // 
            this.bathLine.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.bathLine.AutoSize = false;
            this.bathLine.ChemicalColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.bathLine.Dock = System.Windows.Forms.DockStyle.None;
            this.bathLine.InnerHSensor = true;
            this.bathLine.InnerLLSensor = true;
            this.bathLine.InnerLSensor = true;
            this.bathLine.LevelMax = 2500F;
            this.bathLine.LevelSource = SemiEquip.UI.WinForms.Controls.BathLevelSource.Analog;
            this.bathLine.LevelTextFormat = "{0:0} Pa";
            this.bathLine.LevelValue = 1950F;
            this.bathLine.Location = new System.Drawing.Point(346, 194);
            this.bathLine.Name = "bathLine";
            this.bathLine.OuterBathEnabled = false;
            this.bathLine.OuterSensorVisible = false;
            this.bathLine.Size = new System.Drawing.Size(240, 280);
            // 
            // partsLabel
            // 
            this.partsLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.partsLabel.AutoSize = false;
            this.partsLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.partsLabel.Location = new System.Drawing.Point(940, 176);
            this.partsLabel.Name = "partsLabel";
            this.partsLabel.Size = new System.Drawing.Size(580, 24);
            this.partsLabel.Text = "部件：阀件可点击切换 ON / OFF。";
            this.partsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // horizontalPartPipe
            // 
            this.horizontalPartPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.horizontalPartPipe.AutoSize = false;
            this.horizontalPartPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.horizontalPartPipe.HasMedium = true;
            this.horizontalPartPipe.IsFlowing = true;
            this.horizontalPartPipe.Location = new System.Drawing.Point(950, 236);
            this.horizontalPartPipe.Name = "horizontalPartPipe";
            this.horizontalPartPipe.Size = new System.Drawing.Size(96, 24);
            // 
            // horizontalPartLabel
            // 
            this.horizontalPartLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.horizontalPartLabel.AutoSize = false;
            this.horizontalPartLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.horizontalPartLabel.Location = new System.Drawing.Point(940, 292);
            this.horizontalPartLabel.Name = "horizontalPartLabel";
            this.horizontalPartLabel.Size = new System.Drawing.Size(116, 18);
            this.horizontalPartLabel.Text = "直管 水平";
            this.horizontalPartLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // verticalPartPipe
            // 
            this.verticalPartPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.verticalPartPipe.AutoSize = false;
            this.verticalPartPipe.ConnectBottom = true;
            this.verticalPartPipe.ConnectLeft = false;
            this.verticalPartPipe.ConnectRight = false;
            this.verticalPartPipe.ConnectTop = true;
            this.verticalPartPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.verticalPartPipe.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.verticalPartPipe.HasMedium = true;
            this.verticalPartPipe.IsFlowing = true;
            this.verticalPartPipe.Location = new System.Drawing.Point(1102, 208);
            this.verticalPartPipe.Name = "verticalPartPipe";
            this.verticalPartPipe.Size = new System.Drawing.Size(24, 80);
            // 
            // verticalPartLabel
            // 
            this.verticalPartLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.verticalPartLabel.AutoSize = false;
            this.verticalPartLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.verticalPartLabel.Location = new System.Drawing.Point(1056, 292);
            this.verticalPartLabel.Name = "verticalPartLabel";
            this.verticalPartLabel.Size = new System.Drawing.Size(116, 18);
            this.verticalPartLabel.Text = "直管 垂直";
            this.verticalPartLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // elbowLeftBottomPartPipe
            // 
            this.elbowLeftBottomPartPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.elbowLeftBottomPartPipe.AutoSize = false;
            this.elbowLeftBottomPartPipe.ConnectBottom = true;
            this.elbowLeftBottomPartPipe.ConnectRight = false;
            this.elbowLeftBottomPartPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.elbowLeftBottomPartPipe.HasMedium = true;
            this.elbowLeftBottomPartPipe.IsFlowing = true;
            this.elbowLeftBottomPartPipe.Location = new System.Drawing.Point(1202, 220);
            this.elbowLeftBottomPartPipe.Name = "elbowLeftBottomPartPipe";
            this.elbowLeftBottomPartPipe.Size = new System.Drawing.Size(56, 56);
            // 
            // elbowLeftBottomPartLabel
            // 
            this.elbowLeftBottomPartLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.elbowLeftBottomPartLabel.AutoSize = false;
            this.elbowLeftBottomPartLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.elbowLeftBottomPartLabel.Location = new System.Drawing.Point(1172, 292);
            this.elbowLeftBottomPartLabel.Name = "elbowLeftBottomPartLabel";
            this.elbowLeftBottomPartLabel.Size = new System.Drawing.Size(116, 18);
            this.elbowLeftBottomPartLabel.Text = "弯头 左下";
            this.elbowLeftBottomPartLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // elbowRightBottomPartPipe
            // 
            this.elbowRightBottomPartPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.elbowRightBottomPartPipe.AutoSize = false;
            this.elbowRightBottomPartPipe.ConnectBottom = true;
            this.elbowRightBottomPartPipe.ConnectLeft = false;
            this.elbowRightBottomPartPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.elbowRightBottomPartPipe.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.elbowRightBottomPartPipe.HasMedium = true;
            this.elbowRightBottomPartPipe.IsFlowing = true;
            this.elbowRightBottomPartPipe.Location = new System.Drawing.Point(1318, 220);
            this.elbowRightBottomPartPipe.Name = "elbowRightBottomPartPipe";
            this.elbowRightBottomPartPipe.Size = new System.Drawing.Size(56, 56);
            // 
            // elbowRightBottomPartLabel
            // 
            this.elbowRightBottomPartLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.elbowRightBottomPartLabel.AutoSize = false;
            this.elbowRightBottomPartLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.elbowRightBottomPartLabel.Location = new System.Drawing.Point(1288, 292);
            this.elbowRightBottomPartLabel.Name = "elbowRightBottomPartLabel";
            this.elbowRightBottomPartLabel.Size = new System.Drawing.Size(116, 18);
            this.elbowRightBottomPartLabel.Text = "弯头 右下";
            this.elbowRightBottomPartLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // elbowRightTopPartPipe
            // 
            this.elbowRightTopPartPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.elbowRightTopPartPipe.AutoSize = false;
            this.elbowRightTopPartPipe.ConnectLeft = false;
            this.elbowRightTopPartPipe.ConnectTop = true;
            this.elbowRightTopPartPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.elbowRightTopPartPipe.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.elbowRightTopPartPipe.HasMedium = true;
            this.elbowRightTopPartPipe.IsFlowing = true;
            this.elbowRightTopPartPipe.Location = new System.Drawing.Point(1434, 220);
            this.elbowRightTopPartPipe.Name = "elbowRightTopPartPipe";
            this.elbowRightTopPartPipe.Size = new System.Drawing.Size(56, 56);
            // 
            // elbowRightTopPartLabel
            // 
            this.elbowRightTopPartLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.elbowRightTopPartLabel.AutoSize = false;
            this.elbowRightTopPartLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.elbowRightTopPartLabel.Location = new System.Drawing.Point(1404, 292);
            this.elbowRightTopPartLabel.Name = "elbowRightTopPartLabel";
            this.elbowRightTopPartLabel.Size = new System.Drawing.Size(116, 18);
            this.elbowRightTopPartLabel.Text = "弯头 右上";
            this.elbowRightTopPartLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // elbowLeftTopPartPipe
            // 
            this.elbowLeftTopPartPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.elbowLeftTopPartPipe.AutoSize = false;
            this.elbowLeftTopPartPipe.ConnectRight = false;
            this.elbowLeftTopPartPipe.ConnectTop = true;
            this.elbowLeftTopPartPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.elbowLeftTopPartPipe.HasMedium = true;
            this.elbowLeftTopPartPipe.IsFlowing = true;
            this.elbowLeftTopPartPipe.Location = new System.Drawing.Point(970, 328);
            this.elbowLeftTopPartPipe.Name = "elbowLeftTopPartPipe";
            this.elbowLeftTopPartPipe.Size = new System.Drawing.Size(56, 56);
            // 
            // elbowLeftTopPartLabel
            // 
            this.elbowLeftTopPartLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.elbowLeftTopPartLabel.AutoSize = false;
            this.elbowLeftTopPartLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.elbowLeftTopPartLabel.Location = new System.Drawing.Point(940, 400);
            this.elbowLeftTopPartLabel.Name = "elbowLeftTopPartLabel";
            this.elbowLeftTopPartLabel.Size = new System.Drawing.Size(116, 18);
            this.elbowLeftTopPartLabel.Text = "弯头 左上";
            this.elbowLeftTopPartLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // teeBottomPartPipe
            // 
            this.teeBottomPartPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.teeBottomPartPipe.AutoSize = false;
            this.teeBottomPartPipe.ConnectBottom = true;
            this.teeBottomPartPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.teeBottomPartPipe.HasMedium = true;
            this.teeBottomPartPipe.IsFlowing = true;
            this.teeBottomPartPipe.Location = new System.Drawing.Point(1078, 328);
            this.teeBottomPartPipe.Name = "teeBottomPartPipe";
            this.teeBottomPartPipe.Size = new System.Drawing.Size(72, 56);
            // 
            // teeBottomPartLabel
            // 
            this.teeBottomPartLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.teeBottomPartLabel.AutoSize = false;
            this.teeBottomPartLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.teeBottomPartLabel.Location = new System.Drawing.Point(1056, 400);
            this.teeBottomPartLabel.Name = "teeBottomPartLabel";
            this.teeBottomPartLabel.Size = new System.Drawing.Size(116, 18);
            this.teeBottomPartLabel.Text = "三通 下";
            this.teeBottomPartLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // teeRightPartPipe
            // 
            this.teeRightPartPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.teeRightPartPipe.AutoSize = false;
            this.teeRightPartPipe.ConnectBottom = true;
            this.teeRightPartPipe.ConnectLeft = false;
            this.teeRightPartPipe.ConnectTop = true;
            this.teeRightPartPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.teeRightPartPipe.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.teeRightPartPipe.HasMedium = true;
            this.teeRightPartPipe.IsFlowing = true;
            this.teeRightPartPipe.Location = new System.Drawing.Point(1202, 320);
            this.teeRightPartPipe.Name = "teeRightPartPipe";
            this.teeRightPartPipe.Size = new System.Drawing.Size(56, 72);
            // 
            // teeRightPartLabel
            // 
            this.teeRightPartLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.teeRightPartLabel.AutoSize = false;
            this.teeRightPartLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.teeRightPartLabel.Location = new System.Drawing.Point(1172, 400);
            this.teeRightPartLabel.Name = "teeRightPartLabel";
            this.teeRightPartLabel.Size = new System.Drawing.Size(116, 18);
            this.teeRightPartLabel.Text = "三通 右";
            this.teeRightPartLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // crossPartPipe
            // 
            this.crossPartPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossPartPipe.AutoSize = false;
            this.crossPartPipe.ConnectBottom = true;
            this.crossPartPipe.ConnectTop = true;
            this.crossPartPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.crossPartPipe.HasMedium = true;
            this.crossPartPipe.IsFlowing = true;
            this.crossPartPipe.Location = new System.Drawing.Point(1314, 324);
            this.crossPartPipe.Name = "crossPartPipe";
            this.crossPartPipe.Size = new System.Drawing.Size(64, 64);
            // 
            // crossPartLabel
            // 
            this.crossPartLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossPartLabel.AutoSize = false;
            this.crossPartLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.crossPartLabel.Location = new System.Drawing.Point(1288, 400);
            this.crossPartLabel.Name = "crossPartLabel";
            this.crossPartLabel.Size = new System.Drawing.Size(116, 18);
            this.crossPartLabel.Text = "四通";
            this.crossPartLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // capPartPipe
            // 
            this.capPartPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.capPartPipe.AutoSize = false;
            this.capPartPipe.ConnectRight = false;
            this.capPartPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.capPartPipe.HasMedium = true;
            this.capPartPipe.IsFlowing = true;
            this.capPartPipe.Location = new System.Drawing.Point(1430, 344);
            this.capPartPipe.Name = "capPartPipe";
            this.capPartPipe.Size = new System.Drawing.Size(64, 24);
            // 
            // capPartLabel
            // 
            this.capPartLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.capPartLabel.AutoSize = false;
            this.capPartLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.capPartLabel.Location = new System.Drawing.Point(1404, 400);
            this.capPartLabel.Name = "capPartLabel";
            this.capPartLabel.Size = new System.Drawing.Size(116, 18);
            this.capPartLabel.Text = "封头";
            this.capPartLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // crossoverVerticalPartPipe
            // 
            this.crossoverVerticalPartPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossoverVerticalPartPipe.AutoSize = false;
            this.crossoverVerticalPartPipe.CrossHasMedium = true;
            this.crossoverVerticalPartPipe.CrossIsFlowing = true;
            this.crossoverVerticalPartPipe.Crossover = true;
            this.crossoverVerticalPartPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.crossoverVerticalPartPipe.HasMedium = true;
            this.crossoverVerticalPartPipe.IsFlowing = true;
            this.crossoverVerticalPartPipe.Location = new System.Drawing.Point(962, 436);
            this.crossoverVerticalPartPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(180)))), ((int)(((byte)(138)))));
            this.crossoverVerticalPartPipe.Name = "crossoverVerticalPartPipe";
            this.crossoverVerticalPartPipe.Size = new System.Drawing.Size(72, 56);
            // 
            // crossoverVerticalPartLabel
            // 
            this.crossoverVerticalPartLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossoverVerticalPartLabel.AutoSize = false;
            this.crossoverVerticalPartLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.crossoverVerticalPartLabel.Location = new System.Drawing.Point(940, 508);
            this.crossoverVerticalPartLabel.Name = "crossoverVerticalPartLabel";
            this.crossoverVerticalPartLabel.Size = new System.Drawing.Size(116, 18);
            this.crossoverVerticalPartLabel.Text = "跨越 竖管在上";
            this.crossoverVerticalPartLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // crossoverHorizontalPartPipe
            // 
            this.crossoverHorizontalPartPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossoverHorizontalPartPipe.AutoSize = false;
            this.crossoverHorizontalPartPipe.CrossHasMedium = true;
            this.crossoverHorizontalPartPipe.CrossIsFlowing = true;
            this.crossoverHorizontalPartPipe.Crossover = true;
            this.crossoverHorizontalPartPipe.CrossoverTop = System.Windows.Forms.Orientation.Horizontal;
            this.crossoverHorizontalPartPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.crossoverHorizontalPartPipe.HasMedium = true;
            this.crossoverHorizontalPartPipe.IsFlowing = true;
            this.crossoverHorizontalPartPipe.Location = new System.Drawing.Point(1078, 436);
            this.crossoverHorizontalPartPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(180)))), ((int)(((byte)(138)))));
            this.crossoverHorizontalPartPipe.Name = "crossoverHorizontalPartPipe";
            this.crossoverHorizontalPartPipe.Size = new System.Drawing.Size(72, 56);
            // 
            // crossoverHorizontalPartLabel
            // 
            this.crossoverHorizontalPartLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossoverHorizontalPartLabel.AutoSize = false;
            this.crossoverHorizontalPartLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.crossoverHorizontalPartLabel.Location = new System.Drawing.Point(1056, 508);
            this.crossoverHorizontalPartLabel.Name = "crossoverHorizontalPartLabel";
            this.crossoverHorizontalPartLabel.Size = new System.Drawing.Size(116, 18);
            this.crossoverHorizontalPartLabel.Text = "跨越 横管在上";
            this.crossoverHorizontalPartLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // emptyPartPipe
            // 
            this.emptyPartPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.emptyPartPipe.AutoSize = false;
            this.emptyPartPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.emptyPartPipe.Location = new System.Drawing.Point(1182, 452);
            this.emptyPartPipe.Name = "emptyPartPipe";
            this.emptyPartPipe.Size = new System.Drawing.Size(96, 24);
            // 
            // emptyPartLabel
            // 
            this.emptyPartLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.emptyPartLabel.AutoSize = false;
            this.emptyPartLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.emptyPartLabel.Location = new System.Drawing.Point(1172, 508);
            this.emptyPartLabel.Name = "emptyPartLabel";
            this.emptyPartLabel.Size = new System.Drawing.Size(116, 18);
            this.emptyPartLabel.Text = "空管";
            this.emptyPartLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // twoWayOnPartValve
            // 
            this.twoWayOnPartValve.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.twoWayOnPartValve.AutoSize = false;
            this.twoWayOnPartValve.Dock = System.Windows.Forms.DockStyle.None;
            this.twoWayOnPartValve.HasMedium = true;
            this.twoWayOnPartValve.IsFlowing = true;
            this.twoWayOnPartValve.IsOn = true;
            this.twoWayOnPartValve.Location = new System.Drawing.Point(1314, 436);
            this.twoWayOnPartValve.Name = "twoWayOnPartValve";
            this.twoWayOnPartValve.Size = new System.Drawing.Size(64, 56);
            this.twoWayOnPartValve.ValveText = "V-11";
            // 
            // twoWayOnPartLabel
            // 
            this.twoWayOnPartLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.twoWayOnPartLabel.AutoSize = false;
            this.twoWayOnPartLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.twoWayOnPartLabel.Location = new System.Drawing.Point(1288, 508);
            this.twoWayOnPartLabel.Name = "twoWayOnPartLabel";
            this.twoWayOnPartLabel.Size = new System.Drawing.Size(116, 18);
            this.twoWayOnPartLabel.Text = "两通 水平";
            this.twoWayOnPartLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // twoWayVerticalPartValve
            // 
            this.twoWayVerticalPartValve.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.twoWayVerticalPartValve.AutoSize = false;
            this.twoWayVerticalPartValve.Dock = System.Windows.Forms.DockStyle.None;
            this.twoWayVerticalPartValve.HasMedium = true;
            this.twoWayVerticalPartValve.InletSide = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.twoWayVerticalPartValve.IsFlowing = true;
            this.twoWayVerticalPartValve.Location = new System.Drawing.Point(1418, 436);
            this.twoWayVerticalPartValve.Name = "twoWayVerticalPartValve";
            this.twoWayVerticalPartValve.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.twoWayVerticalPartValve.Size = new System.Drawing.Size(88, 56);
            this.twoWayVerticalPartValve.ValveText = "V-12";
            // 
            // twoWayVerticalPartLabel
            // 
            this.twoWayVerticalPartLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.twoWayVerticalPartLabel.AutoSize = false;
            this.twoWayVerticalPartLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.twoWayVerticalPartLabel.Location = new System.Drawing.Point(1404, 508);
            this.twoWayVerticalPartLabel.Name = "twoWayVerticalPartLabel";
            this.twoWayVerticalPartLabel.Size = new System.Drawing.Size(116, 18);
            this.twoWayVerticalPartLabel.Text = "两通 垂直";
            this.twoWayVerticalPartLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // threeWayBottomPartValve
            // 
            this.threeWayBottomPartValve.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.threeWayBottomPartValve.AutoSize = false;
            this.threeWayBottomPartValve.Dock = System.Windows.Forms.DockStyle.None;
            this.threeWayBottomPartValve.HasMedium = true;
            this.threeWayBottomPartValve.IsFlowing = true;
            this.threeWayBottomPartValve.Location = new System.Drawing.Point(962, 536);
            this.threeWayBottomPartValve.Name = "threeWayBottomPartValve";
            this.threeWayBottomPartValve.Size = new System.Drawing.Size(72, 72);
            this.threeWayBottomPartValve.ValveText = "V-13";
            this.threeWayBottomPartValve.ValveType = SemiEquip.UI.WinForms.Controls.ValveType.ThreeWay;
            // 
            // threeWayBottomPartLabel
            // 
            this.threeWayBottomPartLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.threeWayBottomPartLabel.AutoSize = false;
            this.threeWayBottomPartLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.threeWayBottomPartLabel.Location = new System.Drawing.Point(940, 616);
            this.threeWayBottomPartLabel.Name = "threeWayBottomPartLabel";
            this.threeWayBottomPartLabel.Size = new System.Drawing.Size(116, 18);
            this.threeWayBottomPartLabel.Text = "三通阀 OFF 向右";
            this.threeWayBottomPartLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // threeWayTopPartValve
            // 
            this.threeWayTopPartValve.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.threeWayTopPartValve.AutoSize = false;
            this.threeWayTopPartValve.CommonPort = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.threeWayTopPartValve.Dock = System.Windows.Forms.DockStyle.None;
            this.threeWayTopPartValve.HasMedium = true;
            this.threeWayTopPartValve.IsFlowing = true;
            this.threeWayTopPartValve.IsOn = true;
            this.threeWayTopPartValve.Location = new System.Drawing.Point(1078, 536);
            this.threeWayTopPartValve.Name = "threeWayTopPartValve";
            this.threeWayTopPartValve.OffPort = SemiEquip.UI.WinForms.Controls.PipeSide.Left;
            this.threeWayTopPartValve.OnPort = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.threeWayTopPartValve.Size = new System.Drawing.Size(72, 72);
            this.threeWayTopPartValve.ValveText = "V-14";
            this.threeWayTopPartValve.ValveType = SemiEquip.UI.WinForms.Controls.ValveType.ThreeWay;
            // 
            // threeWayTopPartLabel
            // 
            this.threeWayTopPartLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.threeWayTopPartLabel.AutoSize = false;
            this.threeWayTopPartLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.threeWayTopPartLabel.Location = new System.Drawing.Point(1056, 616);
            this.threeWayTopPartLabel.Name = "threeWayTopPartLabel";
            this.threeWayTopPartLabel.Size = new System.Drawing.Size(116, 18);
            this.threeWayTopPartLabel.Text = "三通阀 OFF 向左";
            this.threeWayTopPartLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // threeWaySidePartValve
            // 
            this.threeWaySidePartValve.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.threeWaySidePartValve.AutoSize = false;
            this.threeWaySidePartValve.CommonPort = SemiEquip.UI.WinForms.Controls.PipeSide.Bottom;
            this.threeWaySidePartValve.Dock = System.Windows.Forms.DockStyle.None;
            this.threeWaySidePartValve.HasMedium = true;
            this.threeWaySidePartValve.IsFlowing = true;
            this.threeWaySidePartValve.Location = new System.Drawing.Point(1194, 536);
            this.threeWaySidePartValve.Name = "threeWaySidePartValve";
            this.threeWaySidePartValve.OffPort = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.threeWaySidePartValve.OnPort = SemiEquip.UI.WinForms.Controls.PipeSide.Left;
            this.threeWaySidePartValve.Size = new System.Drawing.Size(72, 72);
            this.threeWaySidePartValve.ValveText = "V-15";
            this.threeWaySidePartValve.ValveType = SemiEquip.UI.WinForms.Controls.ValveType.ThreeWay;
            // 
            // threeWaySidePartLabel
            // 
            this.threeWaySidePartLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.threeWaySidePartLabel.AutoSize = false;
            this.threeWaySidePartLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.threeWaySidePartLabel.Location = new System.Drawing.Point(1172, 616);
            this.threeWaySidePartLabel.Name = "threeWaySidePartLabel";
            this.threeWaySidePartLabel.Size = new System.Drawing.Size(116, 18);
            this.threeWaySidePartLabel.Text = "三通阀 OFF 向上";
            this.threeWaySidePartLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // fixedPartValve
            // 
            this.fixedPartValve.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.fixedPartValve.AutoSize = false;
            this.fixedPartValve.Clickable = false;
            this.fixedPartValve.Dock = System.Windows.Forms.DockStyle.None;
            this.fixedPartValve.HasMedium = true;
            this.fixedPartValve.IsFlowing = true;
            this.fixedPartValve.IsOn = true;
            this.fixedPartValve.Location = new System.Drawing.Point(1314, 544);
            this.fixedPartValve.Name = "fixedPartValve";
            this.fixedPartValve.Size = new System.Drawing.Size(64, 56);
            this.fixedPartValve.ValveText = "V-16";
            // 
            // fixedPartLabel
            // 
            this.fixedPartLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.fixedPartLabel.AutoSize = false;
            this.fixedPartLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.fixedPartLabel.Location = new System.Drawing.Point(1288, 616);
            this.fixedPartLabel.Name = "fixedPartLabel";
            this.fixedPartLabel.Size = new System.Drawing.Size(116, 18);
            this.fixedPartLabel.Text = "不可点击";
            this.fixedPartLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // settingsGroup
            // 
            this.settingsGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.settingsGroup.AutoSize = false;
            this.settingsGroup.Dock = System.Windows.Forms.DockStyle.None;
            this.settingsGroup.Location = new System.Drawing.Point(940, 16);
            this.settingsGroup.Name = "settingsGroup";
            this.settingsGroup.Size = new System.Drawing.Size(580, 146);
            this.settingsGroup.Text = "统一设置页面中的管路与阀件";
            // 
            // flowStyleLabel
            // 
            this.flowStyleLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.flowStyleLabel.AutoSize = false;
            this.flowStyleLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.flowStyleLabel.Location = new System.Drawing.Point(16, 30);
            this.flowStyleLabel.Name = "flowStyleLabel";
            this.flowStyleLabel.Size = new System.Drawing.Size(110, 22);
            this.flowStyleLabel.Text = "FlowStyle";
            // 
            // flowStyle
            // 
            this.flowStyle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.flowStyle.AutoSize = false;
            this.flowStyle.Dock = System.Windows.Forms.DockStyle.None;
            this.flowStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.flowStyle.Items.AddRange(new object[] {
            "None",
            "Dash",
            "Arrow"});
            this.flowStyle.Location = new System.Drawing.Point(130, 28);
            this.flowStyle.Name = "flowStyle";
            this.flowStyle.Size = new System.Drawing.Size(130, 23);
            // 
            // flowSpeedLabel
            // 
            this.flowSpeedLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.flowSpeedLabel.AutoSize = false;
            this.flowSpeedLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.flowSpeedLabel.Location = new System.Drawing.Point(16, 64);
            this.flowSpeedLabel.Name = "flowSpeedLabel";
            this.flowSpeedLabel.Size = new System.Drawing.Size(110, 22);
            this.flowSpeedLabel.Text = "FlowSpeed";
            // 
            // flowSpeed
            // 
            this.flowSpeed.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.flowSpeed.AutoSize = false;
            this.flowSpeed.Dock = System.Windows.Forms.DockStyle.None;
            this.flowSpeed.Location = new System.Drawing.Point(130, 62);
            this.flowSpeed.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            this.flowSpeed.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.flowSpeed.Name = "flowSpeed";
            this.flowSpeed.Size = new System.Drawing.Size(130, 23);
            this.flowSpeed.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // pipeWidthLabel
            // 
            this.pipeWidthLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.pipeWidthLabel.AutoSize = false;
            this.pipeWidthLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.pipeWidthLabel.Location = new System.Drawing.Point(16, 98);
            this.pipeWidthLabel.Name = "pipeWidthLabel";
            this.pipeWidthLabel.Size = new System.Drawing.Size(110, 22);
            this.pipeWidthLabel.Text = "PipeWidth";
            // 
            // pipeWidth
            // 
            this.pipeWidth.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.pipeWidth.AutoSize = false;
            this.pipeWidth.Dock = System.Windows.Forms.DockStyle.None;
            this.pipeWidth.Increment = new decimal(new int[] { 2, 0, 0, 0 });
            this.pipeWidth.Location = new System.Drawing.Point(130, 96);
            this.pipeWidth.Maximum = new decimal(new int[] { 16, 0, 0, 0 });
            this.pipeWidth.Minimum = new decimal(new int[] { 6, 0, 0, 0 });
            this.pipeWidth.Name = "pipeWidth";
            this.pipeWidth.Size = new System.Drawing.Size(130, 23);
            this.pipeWidth.Value = new decimal(new int[] { 12, 0, 0, 0 });
            // 
            // outlineColorButton
            // 
            this.outlineColorButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.outlineColorButton.AutoSize = false;
            this.outlineColorButton.Dock = System.Windows.Forms.DockStyle.None;
            this.outlineColorButton.Location = new System.Drawing.Point(290, 28);
            this.outlineColorButton.Name = "outlineColorButton";
            this.outlineColorButton.Size = new System.Drawing.Size(130, 26);
            this.outlineColorButton.Text = "OutlineColor";
            this.outlineColorButton.UseVisualStyleBackColor = true;
            // 
            // onColorButton
            // 
            this.onColorButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.onColorButton.AutoSize = false;
            this.onColorButton.Dock = System.Windows.Forms.DockStyle.None;
            this.onColorButton.Location = new System.Drawing.Point(290, 62);
            this.onColorButton.Name = "onColorButton";
            this.onColorButton.Size = new System.Drawing.Size(130, 26);
            this.onColorButton.Text = "OnColor";
            this.onColorButton.UseVisualStyleBackColor = true;
            // 
            // offColorButton
            // 
            this.offColorButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.offColorButton.AutoSize = false;
            this.offColorButton.Dock = System.Windows.Forms.DockStyle.None;
            this.offColorButton.Location = new System.Drawing.Point(290, 96);
            this.offColorButton.Name = "offColorButton";
            this.offColorButton.Size = new System.Drawing.Size(130, 26);
            this.offColorButton.Text = "OffColor";
            this.offColorButton.UseVisualStyleBackColor = true;
            // 
            // settingsGroup 子控件
            // 
            this.settingsGroup.Controls.Add(this.flowStyleLabel);
            this.settingsGroup.Controls.Add(this.flowStyle);
            this.settingsGroup.Controls.Add(this.flowSpeedLabel);
            this.settingsGroup.Controls.Add(this.flowSpeed);
            this.settingsGroup.Controls.Add(this.pipeWidthLabel);
            this.settingsGroup.Controls.Add(this.pipeWidth);
            this.settingsGroup.Controls.Add(this.outlineColorButton);
            this.settingsGroup.Controls.Add(this.onColorButton);
            this.settingsGroup.Controls.Add(this.offColorButton);
            // 
            // PipeValveDemoPage
            // 
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(235)))), ((int)(((byte)(242)))));
            this.Controls.Add(this.sceneLabel);
            this.Controls.Add(this.bathLabel);
            this.Controls.Add(this.diwLabel);
            this.Controls.Add(this.diwSupplyPipe);
            this.Controls.Add(this.diwValve);
            this.Controls.Add(this.diwFeedPipe);
            this.Controls.Add(this.diwElbowPipe);
            this.Controls.Add(this.diwInletPipe);
            this.Controls.Add(this.chemicalLabel);
            this.Controls.Add(this.chemicalSupplyPipe);
            this.Controls.Add(this.chemicalValve);
            this.Controls.Add(this.chemicalFeedPipe);
            this.Controls.Add(this.chemicalElbowPipe);
            this.Controls.Add(this.chemicalInletPipe);
            this.Controls.Add(this.outletPipe);
            this.Controls.Add(this.outletValve);
            this.Controls.Add(this.returnLabel);
            this.Controls.Add(this.returnBottomPipe);
            this.Controls.Add(this.returnBottomElbowPipe);
            this.Controls.Add(this.returnLowerPipe);
            this.Controls.Add(this.returnCrossoverPipe);
            this.Controls.Add(this.returnUpperPipe);
            this.Controls.Add(this.returnTopElbowPipe);
            this.Controls.Add(this.returnInletPipe);
            this.Controls.Add(this.nitrogenLabel);
            this.Controls.Add(this.nitrogenSupplyPipe);
            this.Controls.Add(this.nitrogenMiddlePipe);
            this.Controls.Add(this.nitrogenValve);
            this.Controls.Add(this.nitrogenInletPipe);
            this.Controls.Add(this.drainLabel);
            this.Controls.Add(this.drainPipe);
            this.Controls.Add(this.drainElbowPipe);
            this.Controls.Add(this.drainOutletPipe);
            this.Controls.Add(this.bathLine);
            this.Controls.Add(this.partsLabel);
            this.Controls.Add(this.horizontalPartPipe);
            this.Controls.Add(this.horizontalPartLabel);
            this.Controls.Add(this.verticalPartPipe);
            this.Controls.Add(this.verticalPartLabel);
            this.Controls.Add(this.elbowLeftBottomPartPipe);
            this.Controls.Add(this.elbowLeftBottomPartLabel);
            this.Controls.Add(this.elbowRightBottomPartPipe);
            this.Controls.Add(this.elbowRightBottomPartLabel);
            this.Controls.Add(this.elbowRightTopPartPipe);
            this.Controls.Add(this.elbowRightTopPartLabel);
            this.Controls.Add(this.elbowLeftTopPartPipe);
            this.Controls.Add(this.elbowLeftTopPartLabel);
            this.Controls.Add(this.teeBottomPartPipe);
            this.Controls.Add(this.teeBottomPartLabel);
            this.Controls.Add(this.teeRightPartPipe);
            this.Controls.Add(this.teeRightPartLabel);
            this.Controls.Add(this.crossPartPipe);
            this.Controls.Add(this.crossPartLabel);
            this.Controls.Add(this.capPartPipe);
            this.Controls.Add(this.capPartLabel);
            this.Controls.Add(this.crossoverVerticalPartPipe);
            this.Controls.Add(this.crossoverVerticalPartLabel);
            this.Controls.Add(this.crossoverHorizontalPartPipe);
            this.Controls.Add(this.crossoverHorizontalPartLabel);
            this.Controls.Add(this.emptyPartPipe);
            this.Controls.Add(this.emptyPartLabel);
            this.Controls.Add(this.twoWayOnPartValve);
            this.Controls.Add(this.twoWayOnPartLabel);
            this.Controls.Add(this.twoWayVerticalPartValve);
            this.Controls.Add(this.twoWayVerticalPartLabel);
            this.Controls.Add(this.threeWayBottomPartValve);
            this.Controls.Add(this.threeWayBottomPartLabel);
            this.Controls.Add(this.threeWayTopPartValve);
            this.Controls.Add(this.threeWayTopPartLabel);
            this.Controls.Add(this.threeWaySidePartValve);
            this.Controls.Add(this.threeWaySidePartLabel);
            this.Controls.Add(this.fixedPartValve);
            this.Controls.Add(this.fixedPartLabel);
            this.Controls.Add(this.settingsGroup);
            this.Name = "PipeValveDemoPage";
            this.Size = new System.Drawing.Size(1534, 660);
            ((System.ComponentModel.ISupportInitialize)(this.flowSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pipeWidth)).EndInit();
            this.settingsGroup.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label sceneLabel;
        private System.Windows.Forms.Label bathLabel;
        private System.Windows.Forms.Label diwLabel;
        private SemiEquip.UI.WinForms.Controls.PipeControl diwSupplyPipe;
        private SemiEquip.UI.WinForms.Controls.ValveControl diwValve;
        private SemiEquip.UI.WinForms.Controls.PipeControl diwFeedPipe;
        private SemiEquip.UI.WinForms.Controls.PipeControl diwElbowPipe;
        private SemiEquip.UI.WinForms.Controls.PipeControl diwInletPipe;
        private System.Windows.Forms.Label chemicalLabel;
        private SemiEquip.UI.WinForms.Controls.PipeControl chemicalSupplyPipe;
        private SemiEquip.UI.WinForms.Controls.ValveControl chemicalValve;
        private SemiEquip.UI.WinForms.Controls.PipeControl chemicalFeedPipe;
        private SemiEquip.UI.WinForms.Controls.PipeControl chemicalElbowPipe;
        private SemiEquip.UI.WinForms.Controls.PipeControl chemicalInletPipe;
        private SemiEquip.UI.WinForms.Controls.PipeControl outletPipe;
        private SemiEquip.UI.WinForms.Controls.ValveControl outletValve;
        private System.Windows.Forms.Label returnLabel;
        private SemiEquip.UI.WinForms.Controls.PipeControl returnBottomPipe;
        private SemiEquip.UI.WinForms.Controls.PipeControl returnBottomElbowPipe;
        private SemiEquip.UI.WinForms.Controls.PipeControl returnLowerPipe;
        private SemiEquip.UI.WinForms.Controls.PipeControl returnCrossoverPipe;
        private SemiEquip.UI.WinForms.Controls.PipeControl returnUpperPipe;
        private SemiEquip.UI.WinForms.Controls.PipeControl returnTopElbowPipe;
        private SemiEquip.UI.WinForms.Controls.PipeControl returnInletPipe;
        private System.Windows.Forms.Label nitrogenLabel;
        private SemiEquip.UI.WinForms.Controls.PipeControl nitrogenSupplyPipe;
        private SemiEquip.UI.WinForms.Controls.PipeControl nitrogenMiddlePipe;
        private SemiEquip.UI.WinForms.Controls.ValveControl nitrogenValve;
        private SemiEquip.UI.WinForms.Controls.PipeControl nitrogenInletPipe;
        private System.Windows.Forms.Label drainLabel;
        private SemiEquip.UI.WinForms.Controls.PipeControl drainPipe;
        private SemiEquip.UI.WinForms.Controls.PipeControl drainElbowPipe;
        private SemiEquip.UI.WinForms.Controls.PipeControl drainOutletPipe;
        private SemiEquip.UI.WinForms.Controls.BathLineControl bathLine;
        private System.Windows.Forms.Label partsLabel;
        private SemiEquip.UI.WinForms.Controls.PipeControl horizontalPartPipe;
        private System.Windows.Forms.Label horizontalPartLabel;
        private SemiEquip.UI.WinForms.Controls.PipeControl verticalPartPipe;
        private System.Windows.Forms.Label verticalPartLabel;
        private SemiEquip.UI.WinForms.Controls.PipeControl elbowLeftBottomPartPipe;
        private System.Windows.Forms.Label elbowLeftBottomPartLabel;
        private SemiEquip.UI.WinForms.Controls.PipeControl elbowRightBottomPartPipe;
        private System.Windows.Forms.Label elbowRightBottomPartLabel;
        private SemiEquip.UI.WinForms.Controls.PipeControl elbowRightTopPartPipe;
        private System.Windows.Forms.Label elbowRightTopPartLabel;
        private SemiEquip.UI.WinForms.Controls.PipeControl elbowLeftTopPartPipe;
        private System.Windows.Forms.Label elbowLeftTopPartLabel;
        private SemiEquip.UI.WinForms.Controls.PipeControl teeBottomPartPipe;
        private System.Windows.Forms.Label teeBottomPartLabel;
        private SemiEquip.UI.WinForms.Controls.PipeControl teeRightPartPipe;
        private System.Windows.Forms.Label teeRightPartLabel;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossPartPipe;
        private System.Windows.Forms.Label crossPartLabel;
        private SemiEquip.UI.WinForms.Controls.PipeControl capPartPipe;
        private System.Windows.Forms.Label capPartLabel;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossoverVerticalPartPipe;
        private System.Windows.Forms.Label crossoverVerticalPartLabel;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossoverHorizontalPartPipe;
        private System.Windows.Forms.Label crossoverHorizontalPartLabel;
        private SemiEquip.UI.WinForms.Controls.PipeControl emptyPartPipe;
        private System.Windows.Forms.Label emptyPartLabel;
        private SemiEquip.UI.WinForms.Controls.ValveControl twoWayOnPartValve;
        private System.Windows.Forms.Label twoWayOnPartLabel;
        private SemiEquip.UI.WinForms.Controls.ValveControl twoWayVerticalPartValve;
        private System.Windows.Forms.Label twoWayVerticalPartLabel;
        private SemiEquip.UI.WinForms.Controls.ValveControl threeWayBottomPartValve;
        private System.Windows.Forms.Label threeWayBottomPartLabel;
        private SemiEquip.UI.WinForms.Controls.ValveControl threeWayTopPartValve;
        private System.Windows.Forms.Label threeWayTopPartLabel;
        private SemiEquip.UI.WinForms.Controls.ValveControl threeWaySidePartValve;
        private System.Windows.Forms.Label threeWaySidePartLabel;
        private SemiEquip.UI.WinForms.Controls.ValveControl fixedPartValve;
        private System.Windows.Forms.Label fixedPartLabel;
        private System.Windows.Forms.GroupBox settingsGroup;
        private System.Windows.Forms.Label flowStyleLabel;
        private System.Windows.Forms.ComboBox flowStyle;
        private System.Windows.Forms.Label flowSpeedLabel;
        private System.Windows.Forms.NumericUpDown flowSpeed;
        private System.Windows.Forms.Label pipeWidthLabel;
        private System.Windows.Forms.NumericUpDown pipeWidth;
        private System.Windows.Forms.Button outlineColorButton;
        private System.Windows.Forms.Button onColorButton;
        private System.Windows.Forms.Button offColorButton;
    }
}
