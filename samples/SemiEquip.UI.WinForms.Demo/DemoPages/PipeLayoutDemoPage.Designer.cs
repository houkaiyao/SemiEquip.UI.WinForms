namespace SemiEquip.UI.WinForms.Demo.DemoPages
{
    internal sealed partial class PipeLayoutDemoPage
    {
        private void InitializeComponent()
        {
            this.manifoldTitle = new System.Windows.Forms.Label();
            this.manifoldSupplyLabel = new System.Windows.Forms.Label();
            this.manifoldSupplyPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.manifoldMainValve = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.manifoldHeaderPipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.manifoldTee1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.manifoldHeaderPipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.manifoldTee2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.manifoldHeaderPipe3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.manifoldElbow = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.manifoldBranchPipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.manifoldBranchValve1 = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.manifoldOutletPipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.manifoldOutletLabel1 = new System.Windows.Forms.Label();
            this.manifoldBranchPipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.manifoldBranchValve2 = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.manifoldOutletPipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.manifoldOutletLabel2 = new System.Windows.Forms.Label();
            this.manifoldBranchPipe3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.manifoldBranchValve3 = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.manifoldOutletPipe3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.manifoldOutletLabel3 = new System.Windows.Forms.Label();
            this.bypassTitle = new System.Windows.Forms.Label();
            this.bypassSupplyPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.bypassInletTee = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.bypassMainPipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.bypassMainValve = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.bypassMainPipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.bypassFilter = new System.Windows.Forms.Label();
            this.bypassMainPipe3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.bypassRiserPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.bypassInletElbow = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.bypassPipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.bypassValve = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.bypassPipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.bypassOutletElbow = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.bypassDropPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.bypassOutletTee = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.bypassOutletPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.selectTitle = new System.Windows.Forms.Label();
            this.selectLabel1 = new System.Windows.Forms.Label();
            this.selectSupplyPipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.selectValve1 = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.selectBranchPipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.selectLabel2 = new System.Windows.Forms.Label();
            this.selectSupplyPipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.selectValve2 = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.selectBranchPipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.selectLabel3 = new System.Windows.Forms.Label();
            this.selectSupplyPipe3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.selectValve3 = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.selectBranchPipe3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.selectCollector1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.selectCollectorPipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.selectCollector2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.selectCollectorPipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.selectCollector3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.selectOutletPipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.selectOutletElbow = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.selectOutletPipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.selectOutletLabel = new System.Windows.Forms.Label();
            this.switchTitle = new System.Windows.Forms.Label();
            this.switchSupplyLabel = new System.Windows.Forms.Label();
            this.switchSupplyPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.switchValve = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.switchUpperPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.switchUpperElbow = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.switchTankAPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.switchTankA = new System.Windows.Forms.Label();
            this.switchLowerPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.switchLowerElbow = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.switchTankBPipe = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.switchTankB = new System.Windows.Forms.Label();
            this.drainTitle = new System.Windows.Forms.Label();
            this.drainSourceLabel1 = new System.Windows.Forms.Label();
            this.drainSourcePipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.drainValve1 = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.drainDropPipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.drainSourceLabel2 = new System.Windows.Forms.Label();
            this.drainSourcePipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.drainValve2 = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.drainDropPipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.drainSourceLabel3 = new System.Windows.Forms.Label();
            this.drainSourcePipe3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.drainValve3 = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.drainDropPipe3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.drainHeaderElbow = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.drainHeaderPipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.drainTee1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.drainHeaderPipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.drainTee2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.drainHeaderPipe3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.drainOutletLabel = new System.Windows.Forms.Label();
            this.crossTitle = new System.Windows.Forms.Label();
            this.crossRow1Pipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossRow1Crossover1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossRow1Pipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossRow1Crossover2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossRow1Pipe3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossRow1Crossover3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossRow1Pipe4 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossRow2Pipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossRow2Crossover1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossRow2Pipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossRow2Crossover2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossRow2Pipe3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossRow2Crossover3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossRow2Pipe4 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossColumn1Pipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossColumn1Pipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossColumn1Pipe3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossColumn2Pipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossColumn2Pipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossColumn2Pipe3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossColumn3Pipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossColumn3Pipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.crossColumn3Pipe3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.loopTitle = new System.Windows.Forms.Label();
            this.loopTank = new System.Windows.Forms.Label();
            this.loopPipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.loopElbow1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.loopPipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.loopHeater = new System.Windows.Forms.Label();
            this.loopPipe3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.loopElbow2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.loopPipe4 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.loopPump = new System.Windows.Forms.Label();
            this.loopPipe5 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.loopValve = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.loopPipe6 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.loopElbow3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.loopPipe7 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.loopFilter = new System.Windows.Forms.Label();
            this.loopPipe8 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.loopElbow4 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.loopPipe9 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.styleTitle = new System.Windows.Forms.Label();
            this.styleDashLabel = new System.Windows.Forms.Label();
            this.styleArrowLabel = new System.Windows.Forms.Label();
            this.styleWidthLabel6 = new System.Windows.Forms.Label();
            this.styleDashPipe6 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.styleArrowPipe6 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.styleWidthLabel8 = new System.Windows.Forms.Label();
            this.styleDashPipe8 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.styleArrowPipe8 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.styleWidthLabel12 = new System.Windows.Forms.Label();
            this.styleDashPipe12 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.styleArrowPipe12 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.styleWidthLabel16 = new System.Windows.Forms.Label();
            this.styleDashPipe16 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.styleArrowPipe16 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.styleWidthLabel20 = new System.Windows.Forms.Label();
            this.styleDashPipe20 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.styleArrowPipe20 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.styleWidthLabel24 = new System.Windows.Forms.Label();
            this.styleDashPipe24 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.styleArrowPipe24 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankTitle = new System.Windows.Forms.Label();
            this.tankSupplyLabel = new System.Windows.Forms.Label();
            this.tankDrainLabel = new System.Windows.Forms.Label();
            this.tankSupplyPipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankDrainPipe4 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankSupplyTee1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankSupplyPipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankDrainPipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankSupplyValve1 = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.tankInletPipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankOutletPipe1 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankDrainValve1 = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.tankDrainElbow = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankBath1 = new SemiEquip.UI.WinForms.Controls.BathLineControl();
            this.tankSupplyTee2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankSupplyPipe3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankDrainPipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankSupplyValve2 = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.tankInletPipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankOutletPipe2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankDrainValve2 = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.tankDrainTee2 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankBath2 = new SemiEquip.UI.WinForms.Controls.BathLineControl();
            this.tankSupplyTee3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankSupplyPipe4 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankDrainPipe3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankSupplyValve3 = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.tankInletPipe3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankOutletPipe3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankDrainValve3 = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.tankDrainTee3 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankBath3 = new SemiEquip.UI.WinForms.Controls.BathLineControl();
            this.tankSupplyElbow = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankSupplyValve4 = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.tankInletPipe4 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankOutletPipe4 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankDrainValve4 = new SemiEquip.UI.WinForms.Controls.ValveControl();
            this.tankDrainTee4 = new SemiEquip.UI.WinForms.Controls.PipeControl();
            this.tankBath4 = new SemiEquip.UI.WinForms.Controls.BathLineControl();
            this.SuspendLayout();
            // 
            // manifoldTitle
            // 
            this.manifoldTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldTitle.AutoSize = false;
            this.manifoldTitle.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldTitle.Location = new System.Drawing.Point(16, 16);
            this.manifoldTitle.Name = "manifoldTitle";
            this.manifoldTitle.Size = new System.Drawing.Size(360, 20);
            this.manifoldTitle.Text = "1. 歧管分配：一路供液分三路，各支路独立控制";
            this.manifoldTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // manifoldSupplyLabel
            // 
            this.manifoldSupplyLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldSupplyLabel.AutoSize = false;
            this.manifoldSupplyLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldSupplyLabel.Location = new System.Drawing.Point(16, 48);
            this.manifoldSupplyLabel.Name = "manifoldSupplyLabel";
            this.manifoldSupplyLabel.Size = new System.Drawing.Size(80, 16);
            this.manifoldSupplyLabel.Text = "DIW";
            this.manifoldSupplyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // manifoldSupplyPipe
            // 
            this.manifoldSupplyPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldSupplyPipe.AutoSize = false;
            this.manifoldSupplyPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldSupplyPipe.HasMedium = true;
            this.manifoldSupplyPipe.Location = new System.Drawing.Point(16, 80);
            this.manifoldSupplyPipe.Name = "manifoldSupplyPipe";
            this.manifoldSupplyPipe.Size = new System.Drawing.Size(24, 24);
            // 
            // manifoldMainValve
            // 
            this.manifoldMainValve.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldMainValve.AutoSize = false;
            this.manifoldMainValve.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldMainValve.HasMedium = true;
            this.manifoldMainValve.IsFlowing = true;
            this.manifoldMainValve.IsOn = true;
            this.manifoldMainValve.Location = new System.Drawing.Point(40, 64);
            this.manifoldMainValve.Name = "manifoldMainValve";
            this.manifoldMainValve.Size = new System.Drawing.Size(64, 56);
            this.manifoldMainValve.ValveText = "V-101";
            // 
            // manifoldHeaderPipe1
            // 
            this.manifoldHeaderPipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldHeaderPipe1.AutoSize = false;
            this.manifoldHeaderPipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldHeaderPipe1.Location = new System.Drawing.Point(104, 80);
            this.manifoldHeaderPipe1.Name = "manifoldHeaderPipe1";
            this.manifoldHeaderPipe1.Size = new System.Drawing.Size(16, 24);
            // 
            // manifoldTee1
            // 
            this.manifoldTee1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldTee1.AutoSize = false;
            this.manifoldTee1.ConnectBottom = true;
            this.manifoldTee1.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldTee1.Location = new System.Drawing.Point(120, 80);
            this.manifoldTee1.Name = "manifoldTee1";
            this.manifoldTee1.Size = new System.Drawing.Size(24, 24);
            // 
            // manifoldHeaderPipe2
            // 
            this.manifoldHeaderPipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldHeaderPipe2.AutoSize = false;
            this.manifoldHeaderPipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldHeaderPipe2.Location = new System.Drawing.Point(144, 80);
            this.manifoldHeaderPipe2.Name = "manifoldHeaderPipe2";
            this.manifoldHeaderPipe2.Size = new System.Drawing.Size(64, 24);
            // 
            // manifoldTee2
            // 
            this.manifoldTee2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldTee2.AutoSize = false;
            this.manifoldTee2.ConnectBottom = true;
            this.manifoldTee2.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldTee2.Location = new System.Drawing.Point(208, 80);
            this.manifoldTee2.Name = "manifoldTee2";
            this.manifoldTee2.Size = new System.Drawing.Size(24, 24);
            // 
            // manifoldHeaderPipe3
            // 
            this.manifoldHeaderPipe3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldHeaderPipe3.AutoSize = false;
            this.manifoldHeaderPipe3.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldHeaderPipe3.Location = new System.Drawing.Point(232, 80);
            this.manifoldHeaderPipe3.Name = "manifoldHeaderPipe3";
            this.manifoldHeaderPipe3.Size = new System.Drawing.Size(64, 24);
            // 
            // manifoldElbow
            // 
            this.manifoldElbow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldElbow.AutoSize = false;
            this.manifoldElbow.ConnectBottom = true;
            this.manifoldElbow.ConnectRight = false;
            this.manifoldElbow.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldElbow.Location = new System.Drawing.Point(296, 80);
            this.manifoldElbow.Name = "manifoldElbow";
            this.manifoldElbow.Size = new System.Drawing.Size(24, 24);
            // 
            // manifoldBranchPipe1
            // 
            this.manifoldBranchPipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldBranchPipe1.AutoSize = false;
            this.manifoldBranchPipe1.ConnectBottom = true;
            this.manifoldBranchPipe1.ConnectLeft = false;
            this.manifoldBranchPipe1.ConnectRight = false;
            this.manifoldBranchPipe1.ConnectTop = true;
            this.manifoldBranchPipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldBranchPipe1.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.manifoldBranchPipe1.Location = new System.Drawing.Point(120, 104);
            this.manifoldBranchPipe1.Name = "manifoldBranchPipe1";
            this.manifoldBranchPipe1.Size = new System.Drawing.Size(24, 24);
            // 
            // manifoldBranchValve1
            // 
            this.manifoldBranchValve1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldBranchValve1.AutoSize = false;
            this.manifoldBranchValve1.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldBranchValve1.InletSide = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.manifoldBranchValve1.Location = new System.Drawing.Point(88, 128);
            this.manifoldBranchValve1.Name = "manifoldBranchValve1";
            this.manifoldBranchValve1.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.manifoldBranchValve1.Size = new System.Drawing.Size(88, 56);
            this.manifoldBranchValve1.ValveText = "V-102";
            // 
            // manifoldOutletPipe1
            // 
            this.manifoldOutletPipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldOutletPipe1.AutoSize = false;
            this.manifoldOutletPipe1.ConnectBottom = true;
            this.manifoldOutletPipe1.ConnectLeft = false;
            this.manifoldOutletPipe1.ConnectRight = false;
            this.manifoldOutletPipe1.ConnectTop = true;
            this.manifoldOutletPipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldOutletPipe1.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.manifoldOutletPipe1.Location = new System.Drawing.Point(120, 184);
            this.manifoldOutletPipe1.Name = "manifoldOutletPipe1";
            this.manifoldOutletPipe1.Size = new System.Drawing.Size(24, 48);
            // 
            // manifoldOutletLabel1
            // 
            this.manifoldOutletLabel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldOutletLabel1.AutoSize = false;
            this.manifoldOutletLabel1.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldOutletLabel1.Location = new System.Drawing.Point(88, 234);
            this.manifoldOutletLabel1.Name = "manifoldOutletLabel1";
            this.manifoldOutletLabel1.Size = new System.Drawing.Size(88, 18);
            this.manifoldOutletLabel1.Text = "出口 1";
            this.manifoldOutletLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // manifoldBranchPipe2
            // 
            this.manifoldBranchPipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldBranchPipe2.AutoSize = false;
            this.manifoldBranchPipe2.ConnectBottom = true;
            this.manifoldBranchPipe2.ConnectLeft = false;
            this.manifoldBranchPipe2.ConnectRight = false;
            this.manifoldBranchPipe2.ConnectTop = true;
            this.manifoldBranchPipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldBranchPipe2.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.manifoldBranchPipe2.Location = new System.Drawing.Point(208, 104);
            this.manifoldBranchPipe2.Name = "manifoldBranchPipe2";
            this.manifoldBranchPipe2.Size = new System.Drawing.Size(24, 24);
            // 
            // manifoldBranchValve2
            // 
            this.manifoldBranchValve2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldBranchValve2.AutoSize = false;
            this.manifoldBranchValve2.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldBranchValve2.InletSide = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.manifoldBranchValve2.Location = new System.Drawing.Point(176, 128);
            this.manifoldBranchValve2.Name = "manifoldBranchValve2";
            this.manifoldBranchValve2.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.manifoldBranchValve2.Size = new System.Drawing.Size(88, 56);
            this.manifoldBranchValve2.ValveText = "V-103";
            // 
            // manifoldOutletPipe2
            // 
            this.manifoldOutletPipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldOutletPipe2.AutoSize = false;
            this.manifoldOutletPipe2.ConnectBottom = true;
            this.manifoldOutletPipe2.ConnectLeft = false;
            this.manifoldOutletPipe2.ConnectRight = false;
            this.manifoldOutletPipe2.ConnectTop = true;
            this.manifoldOutletPipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldOutletPipe2.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.manifoldOutletPipe2.Location = new System.Drawing.Point(208, 184);
            this.manifoldOutletPipe2.Name = "manifoldOutletPipe2";
            this.manifoldOutletPipe2.Size = new System.Drawing.Size(24, 48);
            // 
            // manifoldOutletLabel2
            // 
            this.manifoldOutletLabel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldOutletLabel2.AutoSize = false;
            this.manifoldOutletLabel2.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldOutletLabel2.Location = new System.Drawing.Point(176, 234);
            this.manifoldOutletLabel2.Name = "manifoldOutletLabel2";
            this.manifoldOutletLabel2.Size = new System.Drawing.Size(88, 18);
            this.manifoldOutletLabel2.Text = "出口 2";
            this.manifoldOutletLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // manifoldBranchPipe3
            // 
            this.manifoldBranchPipe3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldBranchPipe3.AutoSize = false;
            this.manifoldBranchPipe3.ConnectBottom = true;
            this.manifoldBranchPipe3.ConnectLeft = false;
            this.manifoldBranchPipe3.ConnectRight = false;
            this.manifoldBranchPipe3.ConnectTop = true;
            this.manifoldBranchPipe3.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldBranchPipe3.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.manifoldBranchPipe3.Location = new System.Drawing.Point(296, 104);
            this.manifoldBranchPipe3.Name = "manifoldBranchPipe3";
            this.manifoldBranchPipe3.Size = new System.Drawing.Size(24, 24);
            // 
            // manifoldBranchValve3
            // 
            this.manifoldBranchValve3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldBranchValve3.AutoSize = false;
            this.manifoldBranchValve3.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldBranchValve3.InletSide = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.manifoldBranchValve3.Location = new System.Drawing.Point(264, 128);
            this.manifoldBranchValve3.Name = "manifoldBranchValve3";
            this.manifoldBranchValve3.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.manifoldBranchValve3.Size = new System.Drawing.Size(88, 56);
            this.manifoldBranchValve3.ValveText = "V-104";
            // 
            // manifoldOutletPipe3
            // 
            this.manifoldOutletPipe3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldOutletPipe3.AutoSize = false;
            this.manifoldOutletPipe3.ConnectBottom = true;
            this.manifoldOutletPipe3.ConnectLeft = false;
            this.manifoldOutletPipe3.ConnectRight = false;
            this.manifoldOutletPipe3.ConnectTop = true;
            this.manifoldOutletPipe3.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldOutletPipe3.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.manifoldOutletPipe3.Location = new System.Drawing.Point(296, 184);
            this.manifoldOutletPipe3.Name = "manifoldOutletPipe3";
            this.manifoldOutletPipe3.Size = new System.Drawing.Size(24, 48);
            // 
            // manifoldOutletLabel3
            // 
            this.manifoldOutletLabel3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.manifoldOutletLabel3.AutoSize = false;
            this.manifoldOutletLabel3.Dock = System.Windows.Forms.DockStyle.None;
            this.manifoldOutletLabel3.Location = new System.Drawing.Point(264, 234);
            this.manifoldOutletLabel3.Name = "manifoldOutletLabel3";
            this.manifoldOutletLabel3.Size = new System.Drawing.Size(88, 18);
            this.manifoldOutletLabel3.Text = "出口 3";
            this.manifoldOutletLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // bypassTitle
            // 
            this.bypassTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.bypassTitle.AutoSize = false;
            this.bypassTitle.Dock = System.Windows.Forms.DockStyle.None;
            this.bypassTitle.Location = new System.Drawing.Point(396, 16);
            this.bypassTitle.Name = "bypassTitle";
            this.bypassTitle.Size = new System.Drawing.Size(360, 20);
            this.bypassTitle.Text = "2. 过滤器旁路：更换过滤器时由旁路供液";
            this.bypassTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bypassSupplyPipe
            // 
            this.bypassSupplyPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.bypassSupplyPipe.AutoSize = false;
            this.bypassSupplyPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.bypassSupplyPipe.HasMedium = true;
            this.bypassSupplyPipe.Location = new System.Drawing.Point(396, 128);
            this.bypassSupplyPipe.Name = "bypassSupplyPipe";
            this.bypassSupplyPipe.Size = new System.Drawing.Size(24, 24);
            // 
            // bypassInletTee
            // 
            this.bypassInletTee.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.bypassInletTee.AutoSize = false;
            this.bypassInletTee.ConnectTop = true;
            this.bypassInletTee.Dock = System.Windows.Forms.DockStyle.None;
            this.bypassInletTee.HasMedium = true;
            this.bypassInletTee.Location = new System.Drawing.Point(420, 128);
            this.bypassInletTee.Name = "bypassInletTee";
            this.bypassInletTee.Size = new System.Drawing.Size(24, 24);
            // 
            // bypassMainPipe1
            // 
            this.bypassMainPipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.bypassMainPipe1.AutoSize = false;
            this.bypassMainPipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.bypassMainPipe1.HasMedium = true;
            this.bypassMainPipe1.Location = new System.Drawing.Point(444, 128);
            this.bypassMainPipe1.Name = "bypassMainPipe1";
            this.bypassMainPipe1.Size = new System.Drawing.Size(32, 24);
            // 
            // bypassMainValve
            // 
            this.bypassMainValve.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.bypassMainValve.AutoSize = false;
            this.bypassMainValve.Dock = System.Windows.Forms.DockStyle.None;
            this.bypassMainValve.HasMedium = true;
            this.bypassMainValve.IsFlowing = true;
            this.bypassMainValve.IsOn = true;
            this.bypassMainValve.Location = new System.Drawing.Point(476, 112);
            this.bypassMainValve.Name = "bypassMainValve";
            this.bypassMainValve.Size = new System.Drawing.Size(64, 56);
            this.bypassMainValve.ValveText = "V-201";
            // 
            // bypassMainPipe2
            // 
            this.bypassMainPipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.bypassMainPipe2.AutoSize = false;
            this.bypassMainPipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.bypassMainPipe2.Location = new System.Drawing.Point(540, 128);
            this.bypassMainPipe2.Name = "bypassMainPipe2";
            this.bypassMainPipe2.Size = new System.Drawing.Size(40, 24);
            // 
            // bypassFilter
            // 
            this.bypassFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.bypassFilter.AutoSize = false;
            this.bypassFilter.BackColor = System.Drawing.Color.White;
            this.bypassFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.bypassFilter.Dock = System.Windows.Forms.DockStyle.None;
            this.bypassFilter.Location = new System.Drawing.Point(580, 122);
            this.bypassFilter.Name = "bypassFilter";
            this.bypassFilter.Size = new System.Drawing.Size(80, 36);
            this.bypassFilter.Text = "过滤器";
            this.bypassFilter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // bypassMainPipe3
            // 
            this.bypassMainPipe3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.bypassMainPipe3.AutoSize = false;
            this.bypassMainPipe3.Dock = System.Windows.Forms.DockStyle.None;
            this.bypassMainPipe3.Location = new System.Drawing.Point(660, 128);
            this.bypassMainPipe3.Name = "bypassMainPipe3";
            this.bypassMainPipe3.Size = new System.Drawing.Size(56, 24);
            // 
            // bypassRiserPipe
            // 
            this.bypassRiserPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.bypassRiserPipe.AutoSize = false;
            this.bypassRiserPipe.ConnectBottom = true;
            this.bypassRiserPipe.ConnectLeft = false;
            this.bypassRiserPipe.ConnectRight = false;
            this.bypassRiserPipe.ConnectTop = true;
            this.bypassRiserPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.bypassRiserPipe.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Bottom;
            this.bypassRiserPipe.HasMedium = true;
            this.bypassRiserPipe.Location = new System.Drawing.Point(420, 96);
            this.bypassRiserPipe.Name = "bypassRiserPipe";
            this.bypassRiserPipe.Size = new System.Drawing.Size(24, 32);
            // 
            // bypassInletElbow
            // 
            this.bypassInletElbow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.bypassInletElbow.AutoSize = false;
            this.bypassInletElbow.ConnectBottom = true;
            this.bypassInletElbow.ConnectLeft = false;
            this.bypassInletElbow.Dock = System.Windows.Forms.DockStyle.None;
            this.bypassInletElbow.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Bottom;
            this.bypassInletElbow.HasMedium = true;
            this.bypassInletElbow.Location = new System.Drawing.Point(420, 72);
            this.bypassInletElbow.Name = "bypassInletElbow";
            this.bypassInletElbow.Size = new System.Drawing.Size(24, 24);
            // 
            // bypassPipe1
            // 
            this.bypassPipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.bypassPipe1.AutoSize = false;
            this.bypassPipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.bypassPipe1.HasMedium = true;
            this.bypassPipe1.Location = new System.Drawing.Point(444, 72);
            this.bypassPipe1.Name = "bypassPipe1";
            this.bypassPipe1.Size = new System.Drawing.Size(104, 24);
            // 
            // bypassValve
            // 
            this.bypassValve.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.bypassValve.AutoSize = false;
            this.bypassValve.Dock = System.Windows.Forms.DockStyle.None;
            this.bypassValve.HasMedium = true;
            this.bypassValve.IsFlowing = true;
            this.bypassValve.Location = new System.Drawing.Point(548, 56);
            this.bypassValve.Name = "bypassValve";
            this.bypassValve.Size = new System.Drawing.Size(64, 56);
            this.bypassValve.ValveText = "V-202";
            // 
            // bypassPipe2
            // 
            this.bypassPipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.bypassPipe2.AutoSize = false;
            this.bypassPipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.bypassPipe2.Location = new System.Drawing.Point(612, 72);
            this.bypassPipe2.Name = "bypassPipe2";
            this.bypassPipe2.Size = new System.Drawing.Size(104, 24);
            // 
            // bypassOutletElbow
            // 
            this.bypassOutletElbow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.bypassOutletElbow.AutoSize = false;
            this.bypassOutletElbow.ConnectBottom = true;
            this.bypassOutletElbow.ConnectRight = false;
            this.bypassOutletElbow.Dock = System.Windows.Forms.DockStyle.None;
            this.bypassOutletElbow.Location = new System.Drawing.Point(716, 72);
            this.bypassOutletElbow.Name = "bypassOutletElbow";
            this.bypassOutletElbow.Size = new System.Drawing.Size(24, 24);
            // 
            // bypassDropPipe
            // 
            this.bypassDropPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.bypassDropPipe.AutoSize = false;
            this.bypassDropPipe.ConnectBottom = true;
            this.bypassDropPipe.ConnectLeft = false;
            this.bypassDropPipe.ConnectRight = false;
            this.bypassDropPipe.ConnectTop = true;
            this.bypassDropPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.bypassDropPipe.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.bypassDropPipe.Location = new System.Drawing.Point(716, 96);
            this.bypassDropPipe.Name = "bypassDropPipe";
            this.bypassDropPipe.Size = new System.Drawing.Size(24, 32);
            // 
            // bypassOutletTee
            // 
            this.bypassOutletTee.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.bypassOutletTee.AutoSize = false;
            this.bypassOutletTee.ConnectTop = true;
            this.bypassOutletTee.Dock = System.Windows.Forms.DockStyle.None;
            this.bypassOutletTee.Location = new System.Drawing.Point(716, 128);
            this.bypassOutletTee.Name = "bypassOutletTee";
            this.bypassOutletTee.Size = new System.Drawing.Size(24, 24);
            // 
            // bypassOutletPipe
            // 
            this.bypassOutletPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.bypassOutletPipe.AutoSize = false;
            this.bypassOutletPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.bypassOutletPipe.Location = new System.Drawing.Point(740, 128);
            this.bypassOutletPipe.Name = "bypassOutletPipe";
            this.bypassOutletPipe.Size = new System.Drawing.Size(24, 24);
            // 
            // selectTitle
            // 
            this.selectTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectTitle.AutoSize = false;
            this.selectTitle.Dock = System.Windows.Forms.DockStyle.None;
            this.selectTitle.Location = new System.Drawing.Point(396, 190);
            this.selectTitle.Name = "selectTitle";
            this.selectTitle.Size = new System.Drawing.Size(360, 20);
            this.selectTitle.Text = "3. 药液切换：三种药液共用管，同一时间只开一路";
            this.selectTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // selectLabel1
            // 
            this.selectLabel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectLabel1.AutoSize = false;
            this.selectLabel1.Dock = System.Windows.Forms.DockStyle.None;
            this.selectLabel1.Location = new System.Drawing.Point(396, 216);
            this.selectLabel1.Name = "selectLabel1";
            this.selectLabel1.Size = new System.Drawing.Size(40, 18);
            this.selectLabel1.Text = "SC1";
            this.selectLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // selectSupplyPipe1
            // 
            this.selectSupplyPipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectSupplyPipe1.AutoSize = false;
            this.selectSupplyPipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.selectSupplyPipe1.HasMedium = true;
            this.selectSupplyPipe1.Location = new System.Drawing.Point(396, 234);
            this.selectSupplyPipe1.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.selectSupplyPipe1.Name = "selectSupplyPipe1";
            this.selectSupplyPipe1.Size = new System.Drawing.Size(40, 24);
            // 
            // selectValve1
            // 
            this.selectValve1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectValve1.AutoSize = false;
            this.selectValve1.Dock = System.Windows.Forms.DockStyle.None;
            this.selectValve1.HasMedium = true;
            this.selectValve1.IsFlowing = true;
            this.selectValve1.Location = new System.Drawing.Point(436, 218);
            this.selectValve1.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.selectValve1.Name = "selectValve1";
            this.selectValve1.Size = new System.Drawing.Size(64, 56);
            this.selectValve1.ValveText = "V-301";
            // 
            // selectBranchPipe1
            // 
            this.selectBranchPipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectBranchPipe1.AutoSize = false;
            this.selectBranchPipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.selectBranchPipe1.Location = new System.Drawing.Point(500, 234);
            this.selectBranchPipe1.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.selectBranchPipe1.Name = "selectBranchPipe1";
            this.selectBranchPipe1.Size = new System.Drawing.Size(96, 24);
            // 
            // selectLabel2
            // 
            this.selectLabel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectLabel2.AutoSize = false;
            this.selectLabel2.Dock = System.Windows.Forms.DockStyle.None;
            this.selectLabel2.Location = new System.Drawing.Point(396, 280);
            this.selectLabel2.Name = "selectLabel2";
            this.selectLabel2.Size = new System.Drawing.Size(40, 18);
            this.selectLabel2.Text = "HF";
            this.selectLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // selectSupplyPipe2
            // 
            this.selectSupplyPipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectSupplyPipe2.AutoSize = false;
            this.selectSupplyPipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.selectSupplyPipe2.HasMedium = true;
            this.selectSupplyPipe2.Location = new System.Drawing.Point(396, 298);
            this.selectSupplyPipe2.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(110)))), ((int)(((byte)(200)))));
            this.selectSupplyPipe2.Name = "selectSupplyPipe2";
            this.selectSupplyPipe2.Size = new System.Drawing.Size(40, 24);
            // 
            // selectValve2
            // 
            this.selectValve2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectValve2.AutoSize = false;
            this.selectValve2.Dock = System.Windows.Forms.DockStyle.None;
            this.selectValve2.HasMedium = true;
            this.selectValve2.IsFlowing = true;
            this.selectValve2.Location = new System.Drawing.Point(436, 282);
            this.selectValve2.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(110)))), ((int)(((byte)(200)))));
            this.selectValve2.Name = "selectValve2";
            this.selectValve2.Size = new System.Drawing.Size(64, 56);
            this.selectValve2.ValveText = "V-302";
            // 
            // selectBranchPipe2
            // 
            this.selectBranchPipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectBranchPipe2.AutoSize = false;
            this.selectBranchPipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.selectBranchPipe2.Location = new System.Drawing.Point(500, 298);
            this.selectBranchPipe2.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(110)))), ((int)(((byte)(200)))));
            this.selectBranchPipe2.Name = "selectBranchPipe2";
            this.selectBranchPipe2.Size = new System.Drawing.Size(96, 24);
            // 
            // selectLabel3
            // 
            this.selectLabel3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectLabel3.AutoSize = false;
            this.selectLabel3.Dock = System.Windows.Forms.DockStyle.None;
            this.selectLabel3.Location = new System.Drawing.Point(396, 344);
            this.selectLabel3.Name = "selectLabel3";
            this.selectLabel3.Size = new System.Drawing.Size(40, 18);
            this.selectLabel3.Text = "DIW";
            this.selectLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // selectSupplyPipe3
            // 
            this.selectSupplyPipe3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectSupplyPipe3.AutoSize = false;
            this.selectSupplyPipe3.Dock = System.Windows.Forms.DockStyle.None;
            this.selectSupplyPipe3.HasMedium = true;
            this.selectSupplyPipe3.Location = new System.Drawing.Point(396, 362);
            this.selectSupplyPipe3.Name = "selectSupplyPipe3";
            this.selectSupplyPipe3.Size = new System.Drawing.Size(40, 24);
            // 
            // selectValve3
            // 
            this.selectValve3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectValve3.AutoSize = false;
            this.selectValve3.Dock = System.Windows.Forms.DockStyle.None;
            this.selectValve3.HasMedium = true;
            this.selectValve3.IsFlowing = true;
            this.selectValve3.Location = new System.Drawing.Point(436, 346);
            this.selectValve3.Name = "selectValve3";
            this.selectValve3.Size = new System.Drawing.Size(64, 56);
            this.selectValve3.ValveText = "V-303";
            // 
            // selectBranchPipe3
            // 
            this.selectBranchPipe3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectBranchPipe3.AutoSize = false;
            this.selectBranchPipe3.Dock = System.Windows.Forms.DockStyle.None;
            this.selectBranchPipe3.Location = new System.Drawing.Point(500, 362);
            this.selectBranchPipe3.Name = "selectBranchPipe3";
            this.selectBranchPipe3.Size = new System.Drawing.Size(96, 24);
            // 
            // selectCollector1
            // 
            this.selectCollector1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectCollector1.AutoSize = false;
            this.selectCollector1.ConnectBottom = true;
            this.selectCollector1.ConnectRight = false;
            this.selectCollector1.Dock = System.Windows.Forms.DockStyle.None;
            this.selectCollector1.Location = new System.Drawing.Point(596, 234);
            this.selectCollector1.Name = "selectCollector1";
            this.selectCollector1.Size = new System.Drawing.Size(24, 24);
            // 
            // selectCollectorPipe1
            // 
            this.selectCollectorPipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectCollectorPipe1.AutoSize = false;
            this.selectCollectorPipe1.ConnectBottom = true;
            this.selectCollectorPipe1.ConnectLeft = false;
            this.selectCollectorPipe1.ConnectRight = false;
            this.selectCollectorPipe1.ConnectTop = true;
            this.selectCollectorPipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.selectCollectorPipe1.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.selectCollectorPipe1.Location = new System.Drawing.Point(596, 258);
            this.selectCollectorPipe1.Name = "selectCollectorPipe1";
            this.selectCollectorPipe1.Size = new System.Drawing.Size(24, 40);
            // 
            // selectCollector2
            // 
            this.selectCollector2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectCollector2.AutoSize = false;
            this.selectCollector2.ConnectBottom = true;
            this.selectCollector2.ConnectRight = false;
            this.selectCollector2.ConnectTop = true;
            this.selectCollector2.Dock = System.Windows.Forms.DockStyle.None;
            this.selectCollector2.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.selectCollector2.Location = new System.Drawing.Point(596, 298);
            this.selectCollector2.Name = "selectCollector2";
            this.selectCollector2.Size = new System.Drawing.Size(24, 24);
            // 
            // selectCollectorPipe2
            // 
            this.selectCollectorPipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectCollectorPipe2.AutoSize = false;
            this.selectCollectorPipe2.ConnectBottom = true;
            this.selectCollectorPipe2.ConnectLeft = false;
            this.selectCollectorPipe2.ConnectRight = false;
            this.selectCollectorPipe2.ConnectTop = true;
            this.selectCollectorPipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.selectCollectorPipe2.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.selectCollectorPipe2.Location = new System.Drawing.Point(596, 322);
            this.selectCollectorPipe2.Name = "selectCollectorPipe2";
            this.selectCollectorPipe2.Size = new System.Drawing.Size(24, 40);
            // 
            // selectCollector3
            // 
            this.selectCollector3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectCollector3.AutoSize = false;
            this.selectCollector3.ConnectBottom = true;
            this.selectCollector3.ConnectRight = false;
            this.selectCollector3.ConnectTop = true;
            this.selectCollector3.Dock = System.Windows.Forms.DockStyle.None;
            this.selectCollector3.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.selectCollector3.Location = new System.Drawing.Point(596, 362);
            this.selectCollector3.Name = "selectCollector3";
            this.selectCollector3.Size = new System.Drawing.Size(24, 24);
            // 
            // selectOutletPipe1
            // 
            this.selectOutletPipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectOutletPipe1.AutoSize = false;
            this.selectOutletPipe1.ConnectBottom = true;
            this.selectOutletPipe1.ConnectLeft = false;
            this.selectOutletPipe1.ConnectRight = false;
            this.selectOutletPipe1.ConnectTop = true;
            this.selectOutletPipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.selectOutletPipe1.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.selectOutletPipe1.Location = new System.Drawing.Point(596, 386);
            this.selectOutletPipe1.Name = "selectOutletPipe1";
            this.selectOutletPipe1.Size = new System.Drawing.Size(24, 28);
            // 
            // selectOutletElbow
            // 
            this.selectOutletElbow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectOutletElbow.AutoSize = false;
            this.selectOutletElbow.ConnectLeft = false;
            this.selectOutletElbow.ConnectTop = true;
            this.selectOutletElbow.Dock = System.Windows.Forms.DockStyle.None;
            this.selectOutletElbow.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.selectOutletElbow.Location = new System.Drawing.Point(596, 414);
            this.selectOutletElbow.Name = "selectOutletElbow";
            this.selectOutletElbow.Size = new System.Drawing.Size(24, 24);
            // 
            // selectOutletPipe2
            // 
            this.selectOutletPipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectOutletPipe2.AutoSize = false;
            this.selectOutletPipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.selectOutletPipe2.Location = new System.Drawing.Point(620, 414);
            this.selectOutletPipe2.Name = "selectOutletPipe2";
            this.selectOutletPipe2.Size = new System.Drawing.Size(80, 24);
            // 
            // selectOutletLabel
            // 
            this.selectOutletLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.selectOutletLabel.AutoSize = false;
            this.selectOutletLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.selectOutletLabel.Location = new System.Drawing.Point(704, 417);
            this.selectOutletLabel.Name = "selectOutletLabel";
            this.selectOutletLabel.Size = new System.Drawing.Size(60, 18);
            this.selectOutletLabel.Text = "至槽体";
            this.selectOutletLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // switchTitle
            // 
            this.switchTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.switchTitle.AutoSize = false;
            this.switchTitle.Dock = System.Windows.Forms.DockStyle.None;
            this.switchTitle.Location = new System.Drawing.Point(776, 16);
            this.switchTitle.Name = "switchTitle";
            this.switchTitle.Size = new System.Drawing.Size(360, 20);
            this.switchTitle.Text = "4. 三通阀切换：OFF 供 A 槽，ON 供 B 槽";
            this.switchTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // switchSupplyLabel
            // 
            this.switchSupplyLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.switchSupplyLabel.AutoSize = false;
            this.switchSupplyLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.switchSupplyLabel.Location = new System.Drawing.Point(776, 84);
            this.switchSupplyLabel.Name = "switchSupplyLabel";
            this.switchSupplyLabel.Size = new System.Drawing.Size(60, 18);
            this.switchSupplyLabel.Text = "CHEM";
            this.switchSupplyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // switchSupplyPipe
            // 
            this.switchSupplyPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.switchSupplyPipe.AutoSize = false;
            this.switchSupplyPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.switchSupplyPipe.HasMedium = true;
            this.switchSupplyPipe.IsFlowing = true;
            this.switchSupplyPipe.Location = new System.Drawing.Point(776, 104);
            this.switchSupplyPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.switchSupplyPipe.Name = "switchSupplyPipe";
            this.switchSupplyPipe.Size = new System.Drawing.Size(60, 24);
            // 
            // switchValve
            // 
            this.switchValve.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.switchValve.AutoSize = false;
            this.switchValve.Dock = System.Windows.Forms.DockStyle.None;
            this.switchValve.HasMedium = true;
            this.switchValve.IsFlowing = true;
            this.switchValve.Location = new System.Drawing.Point(836, 80);
            this.switchValve.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.switchValve.Name = "switchValve";
            this.switchValve.OffPort = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.switchValve.OnPort = SemiEquip.UI.WinForms.Controls.PipeSide.Bottom;
            this.switchValve.Size = new System.Drawing.Size(72, 72);
            this.switchValve.ValveText = "V-401";
            this.switchValve.ValveType = SemiEquip.UI.WinForms.Controls.ValveType.ThreeWay;
            // 
            // switchUpperPipe
            // 
            this.switchUpperPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.switchUpperPipe.AutoSize = false;
            this.switchUpperPipe.ConnectBottom = true;
            this.switchUpperPipe.ConnectLeft = false;
            this.switchUpperPipe.ConnectRight = false;
            this.switchUpperPipe.ConnectTop = true;
            this.switchUpperPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.switchUpperPipe.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Bottom;
            this.switchUpperPipe.Location = new System.Drawing.Point(860, 64);
            this.switchUpperPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.switchUpperPipe.Name = "switchUpperPipe";
            this.switchUpperPipe.Size = new System.Drawing.Size(24, 16);
            // 
            // switchUpperElbow
            // 
            this.switchUpperElbow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.switchUpperElbow.AutoSize = false;
            this.switchUpperElbow.ConnectBottom = true;
            this.switchUpperElbow.ConnectLeft = false;
            this.switchUpperElbow.Dock = System.Windows.Forms.DockStyle.None;
            this.switchUpperElbow.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Bottom;
            this.switchUpperElbow.Location = new System.Drawing.Point(860, 40);
            this.switchUpperElbow.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.switchUpperElbow.Name = "switchUpperElbow";
            this.switchUpperElbow.Size = new System.Drawing.Size(24, 24);
            // 
            // switchTankAPipe
            // 
            this.switchTankAPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.switchTankAPipe.AutoSize = false;
            this.switchTankAPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.switchTankAPipe.Location = new System.Drawing.Point(884, 40);
            this.switchTankAPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.switchTankAPipe.Name = "switchTankAPipe";
            this.switchTankAPipe.Size = new System.Drawing.Size(140, 24);
            // 
            // switchTankA
            // 
            this.switchTankA.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.switchTankA.AutoSize = false;
            this.switchTankA.BackColor = System.Drawing.Color.White;
            this.switchTankA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.switchTankA.Dock = System.Windows.Forms.DockStyle.None;
            this.switchTankA.Location = new System.Drawing.Point(1024, 40);
            this.switchTankA.Name = "switchTankA";
            this.switchTankA.Size = new System.Drawing.Size(88, 24);
            this.switchTankA.Text = "A 槽";
            this.switchTankA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // switchLowerPipe
            // 
            this.switchLowerPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.switchLowerPipe.AutoSize = false;
            this.switchLowerPipe.ConnectBottom = true;
            this.switchLowerPipe.ConnectLeft = false;
            this.switchLowerPipe.ConnectRight = false;
            this.switchLowerPipe.ConnectTop = true;
            this.switchLowerPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.switchLowerPipe.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.switchLowerPipe.Location = new System.Drawing.Point(860, 152);
            this.switchLowerPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.switchLowerPipe.Name = "switchLowerPipe";
            this.switchLowerPipe.Size = new System.Drawing.Size(24, 16);
            // 
            // switchLowerElbow
            // 
            this.switchLowerElbow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.switchLowerElbow.AutoSize = false;
            this.switchLowerElbow.ConnectLeft = false;
            this.switchLowerElbow.ConnectTop = true;
            this.switchLowerElbow.Dock = System.Windows.Forms.DockStyle.None;
            this.switchLowerElbow.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.switchLowerElbow.Location = new System.Drawing.Point(860, 168);
            this.switchLowerElbow.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.switchLowerElbow.Name = "switchLowerElbow";
            this.switchLowerElbow.Size = new System.Drawing.Size(24, 24);
            // 
            // switchTankBPipe
            // 
            this.switchTankBPipe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.switchTankBPipe.AutoSize = false;
            this.switchTankBPipe.Dock = System.Windows.Forms.DockStyle.None;
            this.switchTankBPipe.Location = new System.Drawing.Point(884, 168);
            this.switchTankBPipe.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.switchTankBPipe.Name = "switchTankBPipe";
            this.switchTankBPipe.Size = new System.Drawing.Size(140, 24);
            // 
            // switchTankB
            // 
            this.switchTankB.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.switchTankB.AutoSize = false;
            this.switchTankB.BackColor = System.Drawing.Color.White;
            this.switchTankB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.switchTankB.Dock = System.Windows.Forms.DockStyle.None;
            this.switchTankB.Location = new System.Drawing.Point(1024, 168);
            this.switchTankB.Name = "switchTankB";
            this.switchTankB.Size = new System.Drawing.Size(88, 24);
            this.switchTankB.Text = "B 槽";
            this.switchTankB.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // drainTitle
            // 
            this.drainTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainTitle.AutoSize = false;
            this.drainTitle.Dock = System.Windows.Forms.DockStyle.None;
            this.drainTitle.Location = new System.Drawing.Point(16, 284);
            this.drainTitle.Name = "drainTitle";
            this.drainTitle.Size = new System.Drawing.Size(360, 20);
            this.drainTitle.Text = "5. 排液汇集：多路排液汇入同一总管";
            this.drainTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // drainSourceLabel1
            // 
            this.drainSourceLabel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainSourceLabel1.AutoSize = false;
            this.drainSourceLabel1.Dock = System.Windows.Forms.DockStyle.None;
            this.drainSourceLabel1.Location = new System.Drawing.Point(16, 308);
            this.drainSourceLabel1.Name = "drainSourceLabel1";
            this.drainSourceLabel1.Size = new System.Drawing.Size(88, 18);
            this.drainSourceLabel1.Text = "1 号槽";
            this.drainSourceLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // drainSourcePipe1
            // 
            this.drainSourcePipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainSourcePipe1.AutoSize = false;
            this.drainSourcePipe1.ConnectBottom = true;
            this.drainSourcePipe1.ConnectLeft = false;
            this.drainSourcePipe1.ConnectRight = false;
            this.drainSourcePipe1.ConnectTop = true;
            this.drainSourcePipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.drainSourcePipe1.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.drainSourcePipe1.HasMedium = true;
            this.drainSourcePipe1.Location = new System.Drawing.Point(48, 328);
            this.drainSourcePipe1.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.drainSourcePipe1.Name = "drainSourcePipe1";
            this.drainSourcePipe1.Size = new System.Drawing.Size(24, 24);
            // 
            // drainValve1
            // 
            this.drainValve1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainValve1.AutoSize = false;
            this.drainValve1.Dock = System.Windows.Forms.DockStyle.None;
            this.drainValve1.HasMedium = true;
            this.drainValve1.InletSide = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.drainValve1.IsFlowing = true;
            this.drainValve1.Location = new System.Drawing.Point(16, 352);
            this.drainValve1.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.drainValve1.Name = "drainValve1";
            this.drainValve1.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.drainValve1.Size = new System.Drawing.Size(88, 56);
            this.drainValve1.ValveText = "V-501";
            // 
            // drainDropPipe1
            // 
            this.drainDropPipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainDropPipe1.AutoSize = false;
            this.drainDropPipe1.ConnectBottom = true;
            this.drainDropPipe1.ConnectLeft = false;
            this.drainDropPipe1.ConnectRight = false;
            this.drainDropPipe1.ConnectTop = true;
            this.drainDropPipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.drainDropPipe1.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.drainDropPipe1.Location = new System.Drawing.Point(48, 408);
            this.drainDropPipe1.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.drainDropPipe1.Name = "drainDropPipe1";
            this.drainDropPipe1.Size = new System.Drawing.Size(24, 20);
            // 
            // drainSourceLabel2
            // 
            this.drainSourceLabel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainSourceLabel2.AutoSize = false;
            this.drainSourceLabel2.Dock = System.Windows.Forms.DockStyle.None;
            this.drainSourceLabel2.Location = new System.Drawing.Point(104, 308);
            this.drainSourceLabel2.Name = "drainSourceLabel2";
            this.drainSourceLabel2.Size = new System.Drawing.Size(88, 18);
            this.drainSourceLabel2.Text = "2 号槽";
            this.drainSourceLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // drainSourcePipe2
            // 
            this.drainSourcePipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainSourcePipe2.AutoSize = false;
            this.drainSourcePipe2.ConnectBottom = true;
            this.drainSourcePipe2.ConnectLeft = false;
            this.drainSourcePipe2.ConnectRight = false;
            this.drainSourcePipe2.ConnectTop = true;
            this.drainSourcePipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.drainSourcePipe2.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.drainSourcePipe2.HasMedium = true;
            this.drainSourcePipe2.Location = new System.Drawing.Point(136, 328);
            this.drainSourcePipe2.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.drainSourcePipe2.Name = "drainSourcePipe2";
            this.drainSourcePipe2.Size = new System.Drawing.Size(24, 24);
            // 
            // drainValve2
            // 
            this.drainValve2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainValve2.AutoSize = false;
            this.drainValve2.Dock = System.Windows.Forms.DockStyle.None;
            this.drainValve2.HasMedium = true;
            this.drainValve2.InletSide = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.drainValve2.IsFlowing = true;
            this.drainValve2.Location = new System.Drawing.Point(104, 352);
            this.drainValve2.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.drainValve2.Name = "drainValve2";
            this.drainValve2.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.drainValve2.Size = new System.Drawing.Size(88, 56);
            this.drainValve2.ValveText = "V-502";
            // 
            // drainDropPipe2
            // 
            this.drainDropPipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainDropPipe2.AutoSize = false;
            this.drainDropPipe2.ConnectBottom = true;
            this.drainDropPipe2.ConnectLeft = false;
            this.drainDropPipe2.ConnectRight = false;
            this.drainDropPipe2.ConnectTop = true;
            this.drainDropPipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.drainDropPipe2.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.drainDropPipe2.Location = new System.Drawing.Point(136, 408);
            this.drainDropPipe2.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.drainDropPipe2.Name = "drainDropPipe2";
            this.drainDropPipe2.Size = new System.Drawing.Size(24, 20);
            // 
            // drainSourceLabel3
            // 
            this.drainSourceLabel3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainSourceLabel3.AutoSize = false;
            this.drainSourceLabel3.Dock = System.Windows.Forms.DockStyle.None;
            this.drainSourceLabel3.Location = new System.Drawing.Point(192, 308);
            this.drainSourceLabel3.Name = "drainSourceLabel3";
            this.drainSourceLabel3.Size = new System.Drawing.Size(88, 18);
            this.drainSourceLabel3.Text = "3 号槽";
            this.drainSourceLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // drainSourcePipe3
            // 
            this.drainSourcePipe3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainSourcePipe3.AutoSize = false;
            this.drainSourcePipe3.ConnectBottom = true;
            this.drainSourcePipe3.ConnectLeft = false;
            this.drainSourcePipe3.ConnectRight = false;
            this.drainSourcePipe3.ConnectTop = true;
            this.drainSourcePipe3.Dock = System.Windows.Forms.DockStyle.None;
            this.drainSourcePipe3.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.drainSourcePipe3.HasMedium = true;
            this.drainSourcePipe3.Location = new System.Drawing.Point(224, 328);
            this.drainSourcePipe3.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.drainSourcePipe3.Name = "drainSourcePipe3";
            this.drainSourcePipe3.Size = new System.Drawing.Size(24, 24);
            // 
            // drainValve3
            // 
            this.drainValve3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainValve3.AutoSize = false;
            this.drainValve3.Dock = System.Windows.Forms.DockStyle.None;
            this.drainValve3.HasMedium = true;
            this.drainValve3.InletSide = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.drainValve3.IsFlowing = true;
            this.drainValve3.Location = new System.Drawing.Point(192, 352);
            this.drainValve3.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.drainValve3.Name = "drainValve3";
            this.drainValve3.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.drainValve3.Size = new System.Drawing.Size(88, 56);
            this.drainValve3.ValveText = "V-503";
            // 
            // drainDropPipe3
            // 
            this.drainDropPipe3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainDropPipe3.AutoSize = false;
            this.drainDropPipe3.ConnectBottom = true;
            this.drainDropPipe3.ConnectLeft = false;
            this.drainDropPipe3.ConnectRight = false;
            this.drainDropPipe3.ConnectTop = true;
            this.drainDropPipe3.Dock = System.Windows.Forms.DockStyle.None;
            this.drainDropPipe3.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.drainDropPipe3.Location = new System.Drawing.Point(224, 408);
            this.drainDropPipe3.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.drainDropPipe3.Name = "drainDropPipe3";
            this.drainDropPipe3.Size = new System.Drawing.Size(24, 20);
            // 
            // drainHeaderElbow
            // 
            this.drainHeaderElbow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainHeaderElbow.AutoSize = false;
            this.drainHeaderElbow.ConnectLeft = false;
            this.drainHeaderElbow.ConnectTop = true;
            this.drainHeaderElbow.Dock = System.Windows.Forms.DockStyle.None;
            this.drainHeaderElbow.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.drainHeaderElbow.Location = new System.Drawing.Point(48, 428);
            this.drainHeaderElbow.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.drainHeaderElbow.Name = "drainHeaderElbow";
            this.drainHeaderElbow.Size = new System.Drawing.Size(24, 24);
            // 
            // drainHeaderPipe1
            // 
            this.drainHeaderPipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainHeaderPipe1.AutoSize = false;
            this.drainHeaderPipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.drainHeaderPipe1.Location = new System.Drawing.Point(72, 428);
            this.drainHeaderPipe1.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.drainHeaderPipe1.Name = "drainHeaderPipe1";
            this.drainHeaderPipe1.Size = new System.Drawing.Size(64, 24);
            // 
            // drainTee1
            // 
            this.drainTee1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainTee1.AutoSize = false;
            this.drainTee1.ConnectTop = true;
            this.drainTee1.Dock = System.Windows.Forms.DockStyle.None;
            this.drainTee1.Location = new System.Drawing.Point(136, 428);
            this.drainTee1.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.drainTee1.Name = "drainTee1";
            this.drainTee1.Size = new System.Drawing.Size(24, 24);
            // 
            // drainHeaderPipe2
            // 
            this.drainHeaderPipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainHeaderPipe2.AutoSize = false;
            this.drainHeaderPipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.drainHeaderPipe2.Location = new System.Drawing.Point(160, 428);
            this.drainHeaderPipe2.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.drainHeaderPipe2.Name = "drainHeaderPipe2";
            this.drainHeaderPipe2.Size = new System.Drawing.Size(64, 24);
            // 
            // drainTee2
            // 
            this.drainTee2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainTee2.AutoSize = false;
            this.drainTee2.ConnectTop = true;
            this.drainTee2.Dock = System.Windows.Forms.DockStyle.None;
            this.drainTee2.Location = new System.Drawing.Point(224, 428);
            this.drainTee2.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.drainTee2.Name = "drainTee2";
            this.drainTee2.Size = new System.Drawing.Size(24, 24);
            // 
            // drainHeaderPipe3
            // 
            this.drainHeaderPipe3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainHeaderPipe3.AutoSize = false;
            this.drainHeaderPipe3.Dock = System.Windows.Forms.DockStyle.None;
            this.drainHeaderPipe3.Location = new System.Drawing.Point(248, 428);
            this.drainHeaderPipe3.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.drainHeaderPipe3.Name = "drainHeaderPipe3";
            this.drainHeaderPipe3.Size = new System.Drawing.Size(80, 24);
            // 
            // drainOutletLabel
            // 
            this.drainOutletLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.drainOutletLabel.AutoSize = false;
            this.drainOutletLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.drainOutletLabel.Location = new System.Drawing.Point(332, 431);
            this.drainOutletLabel.Name = "drainOutletLabel";
            this.drainOutletLabel.Size = new System.Drawing.Size(52, 18);
            this.drainOutletLabel.Text = "DRAIN";
            this.drainOutletLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // crossTitle
            // 
            this.crossTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossTitle.AutoSize = false;
            this.crossTitle.Dock = System.Windows.Forms.DockStyle.None;
            this.crossTitle.Location = new System.Drawing.Point(776, 226);
            this.crossTitle.Name = "crossTitle";
            this.crossTitle.Size = new System.Drawing.Size(360, 20);
            this.crossTitle.Text = "6. 交叉管排：上排竖管跨越，下排横管跨越";
            this.crossTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // crossRow1Pipe1
            // 
            this.crossRow1Pipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossRow1Pipe1.AutoSize = false;
            this.crossRow1Pipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.crossRow1Pipe1.HasMedium = true;
            this.crossRow1Pipe1.IsFlowing = true;
            this.crossRow1Pipe1.Location = new System.Drawing.Point(776, 286);
            this.crossRow1Pipe1.Name = "crossRow1Pipe1";
            this.crossRow1Pipe1.Size = new System.Drawing.Size(52, 24);
            // 
            // crossRow1Crossover1
            // 
            this.crossRow1Crossover1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossRow1Crossover1.AutoSize = false;
            this.crossRow1Crossover1.CrossHasMedium = true;
            this.crossRow1Crossover1.CrossIsFlowing = true;
            this.crossRow1Crossover1.CrossMediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(180)))), ((int)(((byte)(138)))));
            this.crossRow1Crossover1.Crossover = true;
            this.crossRow1Crossover1.Dock = System.Windows.Forms.DockStyle.None;
            this.crossRow1Crossover1.HasMedium = true;
            this.crossRow1Crossover1.IsFlowing = true;
            this.crossRow1Crossover1.Location = new System.Drawing.Point(828, 270);
            this.crossRow1Crossover1.Name = "crossRow1Crossover1";
            this.crossRow1Crossover1.Size = new System.Drawing.Size(56, 56);
            // 
            // crossRow1Pipe2
            // 
            this.crossRow1Pipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossRow1Pipe2.AutoSize = false;
            this.crossRow1Pipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.crossRow1Pipe2.HasMedium = true;
            this.crossRow1Pipe2.IsFlowing = true;
            this.crossRow1Pipe2.Location = new System.Drawing.Point(884, 286);
            this.crossRow1Pipe2.Name = "crossRow1Pipe2";
            this.crossRow1Pipe2.Size = new System.Drawing.Size(44, 24);
            // 
            // crossRow1Crossover2
            // 
            this.crossRow1Crossover2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossRow1Crossover2.AutoSize = false;
            this.crossRow1Crossover2.CrossFlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Bottom;
            this.crossRow1Crossover2.CrossHasMedium = true;
            this.crossRow1Crossover2.CrossIsFlowing = true;
            this.crossRow1Crossover2.CrossMediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(110)))), ((int)(((byte)(200)))));
            this.crossRow1Crossover2.Crossover = true;
            this.crossRow1Crossover2.Dock = System.Windows.Forms.DockStyle.None;
            this.crossRow1Crossover2.HasMedium = true;
            this.crossRow1Crossover2.IsFlowing = true;
            this.crossRow1Crossover2.Location = new System.Drawing.Point(928, 270);
            this.crossRow1Crossover2.Name = "crossRow1Crossover2";
            this.crossRow1Crossover2.Size = new System.Drawing.Size(56, 56);
            // 
            // crossRow1Pipe3
            // 
            this.crossRow1Pipe3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossRow1Pipe3.AutoSize = false;
            this.crossRow1Pipe3.Dock = System.Windows.Forms.DockStyle.None;
            this.crossRow1Pipe3.HasMedium = true;
            this.crossRow1Pipe3.IsFlowing = true;
            this.crossRow1Pipe3.Location = new System.Drawing.Point(984, 286);
            this.crossRow1Pipe3.Name = "crossRow1Pipe3";
            this.crossRow1Pipe3.Size = new System.Drawing.Size(44, 24);
            // 
            // crossRow1Crossover3
            // 
            this.crossRow1Crossover3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossRow1Crossover3.AutoSize = false;
            this.crossRow1Crossover3.CrossHasMedium = true;
            this.crossRow1Crossover3.CrossIsFlowing = true;
            this.crossRow1Crossover3.Crossover = true;
            this.crossRow1Crossover3.Dock = System.Windows.Forms.DockStyle.None;
            this.crossRow1Crossover3.HasMedium = true;
            this.crossRow1Crossover3.IsFlowing = true;
            this.crossRow1Crossover3.Location = new System.Drawing.Point(1028, 270);
            this.crossRow1Crossover3.Name = "crossRow1Crossover3";
            this.crossRow1Crossover3.Size = new System.Drawing.Size(56, 56);
            // 
            // crossRow1Pipe4
            // 
            this.crossRow1Pipe4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossRow1Pipe4.AutoSize = false;
            this.crossRow1Pipe4.Dock = System.Windows.Forms.DockStyle.None;
            this.crossRow1Pipe4.HasMedium = true;
            this.crossRow1Pipe4.IsFlowing = true;
            this.crossRow1Pipe4.Location = new System.Drawing.Point(1084, 286);
            this.crossRow1Pipe4.Name = "crossRow1Pipe4";
            this.crossRow1Pipe4.Size = new System.Drawing.Size(52, 24);
            // 
            // crossRow2Pipe1
            // 
            this.crossRow2Pipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossRow2Pipe1.AutoSize = false;
            this.crossRow2Pipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.crossRow2Pipe1.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.crossRow2Pipe1.HasMedium = true;
            this.crossRow2Pipe1.IsFlowing = true;
            this.crossRow2Pipe1.Location = new System.Drawing.Point(776, 366);
            this.crossRow2Pipe1.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.crossRow2Pipe1.Name = "crossRow2Pipe1";
            this.crossRow2Pipe1.Size = new System.Drawing.Size(52, 24);
            // 
            // crossRow2Crossover1
            // 
            this.crossRow2Crossover1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossRow2Crossover1.AutoSize = false;
            this.crossRow2Crossover1.CrossHasMedium = true;
            this.crossRow2Crossover1.CrossIsFlowing = true;
            this.crossRow2Crossover1.CrossMediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(180)))), ((int)(((byte)(138)))));
            this.crossRow2Crossover1.Crossover = true;
            this.crossRow2Crossover1.CrossoverTop = System.Windows.Forms.Orientation.Horizontal;
            this.crossRow2Crossover1.Dock = System.Windows.Forms.DockStyle.None;
            this.crossRow2Crossover1.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.crossRow2Crossover1.HasMedium = true;
            this.crossRow2Crossover1.IsFlowing = true;
            this.crossRow2Crossover1.Location = new System.Drawing.Point(828, 350);
            this.crossRow2Crossover1.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.crossRow2Crossover1.Name = "crossRow2Crossover1";
            this.crossRow2Crossover1.Size = new System.Drawing.Size(56, 56);
            // 
            // crossRow2Pipe2
            // 
            this.crossRow2Pipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossRow2Pipe2.AutoSize = false;
            this.crossRow2Pipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.crossRow2Pipe2.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.crossRow2Pipe2.HasMedium = true;
            this.crossRow2Pipe2.IsFlowing = true;
            this.crossRow2Pipe2.Location = new System.Drawing.Point(884, 366);
            this.crossRow2Pipe2.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.crossRow2Pipe2.Name = "crossRow2Pipe2";
            this.crossRow2Pipe2.Size = new System.Drawing.Size(44, 24);
            // 
            // crossRow2Crossover2
            // 
            this.crossRow2Crossover2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossRow2Crossover2.AutoSize = false;
            this.crossRow2Crossover2.CrossFlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Bottom;
            this.crossRow2Crossover2.CrossHasMedium = true;
            this.crossRow2Crossover2.CrossIsFlowing = true;
            this.crossRow2Crossover2.CrossMediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(110)))), ((int)(((byte)(200)))));
            this.crossRow2Crossover2.Crossover = true;
            this.crossRow2Crossover2.CrossoverTop = System.Windows.Forms.Orientation.Horizontal;
            this.crossRow2Crossover2.Dock = System.Windows.Forms.DockStyle.None;
            this.crossRow2Crossover2.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.crossRow2Crossover2.HasMedium = true;
            this.crossRow2Crossover2.IsFlowing = true;
            this.crossRow2Crossover2.Location = new System.Drawing.Point(928, 350);
            this.crossRow2Crossover2.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.crossRow2Crossover2.Name = "crossRow2Crossover2";
            this.crossRow2Crossover2.Size = new System.Drawing.Size(56, 56);
            // 
            // crossRow2Pipe3
            // 
            this.crossRow2Pipe3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossRow2Pipe3.AutoSize = false;
            this.crossRow2Pipe3.Dock = System.Windows.Forms.DockStyle.None;
            this.crossRow2Pipe3.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.crossRow2Pipe3.HasMedium = true;
            this.crossRow2Pipe3.IsFlowing = true;
            this.crossRow2Pipe3.Location = new System.Drawing.Point(984, 366);
            this.crossRow2Pipe3.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.crossRow2Pipe3.Name = "crossRow2Pipe3";
            this.crossRow2Pipe3.Size = new System.Drawing.Size(44, 24);
            // 
            // crossRow2Crossover3
            // 
            this.crossRow2Crossover3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossRow2Crossover3.AutoSize = false;
            this.crossRow2Crossover3.CrossHasMedium = true;
            this.crossRow2Crossover3.CrossIsFlowing = true;
            this.crossRow2Crossover3.Crossover = true;
            this.crossRow2Crossover3.CrossoverTop = System.Windows.Forms.Orientation.Horizontal;
            this.crossRow2Crossover3.Dock = System.Windows.Forms.DockStyle.None;
            this.crossRow2Crossover3.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.crossRow2Crossover3.HasMedium = true;
            this.crossRow2Crossover3.IsFlowing = true;
            this.crossRow2Crossover3.Location = new System.Drawing.Point(1028, 350);
            this.crossRow2Crossover3.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.crossRow2Crossover3.Name = "crossRow2Crossover3";
            this.crossRow2Crossover3.Size = new System.Drawing.Size(56, 56);
            // 
            // crossRow2Pipe4
            // 
            this.crossRow2Pipe4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossRow2Pipe4.AutoSize = false;
            this.crossRow2Pipe4.Dock = System.Windows.Forms.DockStyle.None;
            this.crossRow2Pipe4.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.crossRow2Pipe4.HasMedium = true;
            this.crossRow2Pipe4.IsFlowing = true;
            this.crossRow2Pipe4.Location = new System.Drawing.Point(1084, 366);
            this.crossRow2Pipe4.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.crossRow2Pipe4.Name = "crossRow2Pipe4";
            this.crossRow2Pipe4.Size = new System.Drawing.Size(52, 24);
            // 
            // crossColumn1Pipe1
            // 
            this.crossColumn1Pipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossColumn1Pipe1.AutoSize = false;
            this.crossColumn1Pipe1.ConnectBottom = true;
            this.crossColumn1Pipe1.ConnectLeft = false;
            this.crossColumn1Pipe1.ConnectRight = false;
            this.crossColumn1Pipe1.ConnectTop = true;
            this.crossColumn1Pipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.crossColumn1Pipe1.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.crossColumn1Pipe1.HasMedium = true;
            this.crossColumn1Pipe1.IsFlowing = true;
            this.crossColumn1Pipe1.Location = new System.Drawing.Point(844, 252);
            this.crossColumn1Pipe1.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(180)))), ((int)(((byte)(138)))));
            this.crossColumn1Pipe1.Name = "crossColumn1Pipe1";
            this.crossColumn1Pipe1.Size = new System.Drawing.Size(24, 18);
            // 
            // crossColumn1Pipe2
            // 
            this.crossColumn1Pipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossColumn1Pipe2.AutoSize = false;
            this.crossColumn1Pipe2.ConnectBottom = true;
            this.crossColumn1Pipe2.ConnectLeft = false;
            this.crossColumn1Pipe2.ConnectRight = false;
            this.crossColumn1Pipe2.ConnectTop = true;
            this.crossColumn1Pipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.crossColumn1Pipe2.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.crossColumn1Pipe2.HasMedium = true;
            this.crossColumn1Pipe2.IsFlowing = true;
            this.crossColumn1Pipe2.Location = new System.Drawing.Point(844, 326);
            this.crossColumn1Pipe2.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(180)))), ((int)(((byte)(138)))));
            this.crossColumn1Pipe2.Name = "crossColumn1Pipe2";
            this.crossColumn1Pipe2.Size = new System.Drawing.Size(24, 24);
            // 
            // crossColumn1Pipe3
            // 
            this.crossColumn1Pipe3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossColumn1Pipe3.AutoSize = false;
            this.crossColumn1Pipe3.ConnectBottom = true;
            this.crossColumn1Pipe3.ConnectLeft = false;
            this.crossColumn1Pipe3.ConnectRight = false;
            this.crossColumn1Pipe3.ConnectTop = true;
            this.crossColumn1Pipe3.Dock = System.Windows.Forms.DockStyle.None;
            this.crossColumn1Pipe3.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.crossColumn1Pipe3.HasMedium = true;
            this.crossColumn1Pipe3.IsFlowing = true;
            this.crossColumn1Pipe3.Location = new System.Drawing.Point(844, 406);
            this.crossColumn1Pipe3.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(180)))), ((int)(((byte)(138)))));
            this.crossColumn1Pipe3.Name = "crossColumn1Pipe3";
            this.crossColumn1Pipe3.Size = new System.Drawing.Size(24, 24);
            // 
            // crossColumn2Pipe1
            // 
            this.crossColumn2Pipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossColumn2Pipe1.AutoSize = false;
            this.crossColumn2Pipe1.ConnectBottom = true;
            this.crossColumn2Pipe1.ConnectLeft = false;
            this.crossColumn2Pipe1.ConnectRight = false;
            this.crossColumn2Pipe1.ConnectTop = true;
            this.crossColumn2Pipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.crossColumn2Pipe1.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Bottom;
            this.crossColumn2Pipe1.HasMedium = true;
            this.crossColumn2Pipe1.IsFlowing = true;
            this.crossColumn2Pipe1.Location = new System.Drawing.Point(944, 252);
            this.crossColumn2Pipe1.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(110)))), ((int)(((byte)(200)))));
            this.crossColumn2Pipe1.Name = "crossColumn2Pipe1";
            this.crossColumn2Pipe1.Size = new System.Drawing.Size(24, 18);
            // 
            // crossColumn2Pipe2
            // 
            this.crossColumn2Pipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossColumn2Pipe2.AutoSize = false;
            this.crossColumn2Pipe2.ConnectBottom = true;
            this.crossColumn2Pipe2.ConnectLeft = false;
            this.crossColumn2Pipe2.ConnectRight = false;
            this.crossColumn2Pipe2.ConnectTop = true;
            this.crossColumn2Pipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.crossColumn2Pipe2.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Bottom;
            this.crossColumn2Pipe2.HasMedium = true;
            this.crossColumn2Pipe2.IsFlowing = true;
            this.crossColumn2Pipe2.Location = new System.Drawing.Point(944, 326);
            this.crossColumn2Pipe2.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(110)))), ((int)(((byte)(200)))));
            this.crossColumn2Pipe2.Name = "crossColumn2Pipe2";
            this.crossColumn2Pipe2.Size = new System.Drawing.Size(24, 24);
            // 
            // crossColumn2Pipe3
            // 
            this.crossColumn2Pipe3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossColumn2Pipe3.AutoSize = false;
            this.crossColumn2Pipe3.ConnectBottom = true;
            this.crossColumn2Pipe3.ConnectLeft = false;
            this.crossColumn2Pipe3.ConnectRight = false;
            this.crossColumn2Pipe3.ConnectTop = true;
            this.crossColumn2Pipe3.Dock = System.Windows.Forms.DockStyle.None;
            this.crossColumn2Pipe3.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Bottom;
            this.crossColumn2Pipe3.HasMedium = true;
            this.crossColumn2Pipe3.IsFlowing = true;
            this.crossColumn2Pipe3.Location = new System.Drawing.Point(944, 406);
            this.crossColumn2Pipe3.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(110)))), ((int)(((byte)(200)))));
            this.crossColumn2Pipe3.Name = "crossColumn2Pipe3";
            this.crossColumn2Pipe3.Size = new System.Drawing.Size(24, 24);
            // 
            // crossColumn3Pipe1
            // 
            this.crossColumn3Pipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossColumn3Pipe1.AutoSize = false;
            this.crossColumn3Pipe1.ConnectBottom = true;
            this.crossColumn3Pipe1.ConnectLeft = false;
            this.crossColumn3Pipe1.ConnectRight = false;
            this.crossColumn3Pipe1.ConnectTop = true;
            this.crossColumn3Pipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.crossColumn3Pipe1.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.crossColumn3Pipe1.HasMedium = true;
            this.crossColumn3Pipe1.IsFlowing = true;
            this.crossColumn3Pipe1.Location = new System.Drawing.Point(1044, 252);
            this.crossColumn3Pipe1.Name = "crossColumn3Pipe1";
            this.crossColumn3Pipe1.Size = new System.Drawing.Size(24, 18);
            // 
            // crossColumn3Pipe2
            // 
            this.crossColumn3Pipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossColumn3Pipe2.AutoSize = false;
            this.crossColumn3Pipe2.ConnectBottom = true;
            this.crossColumn3Pipe2.ConnectLeft = false;
            this.crossColumn3Pipe2.ConnectRight = false;
            this.crossColumn3Pipe2.ConnectTop = true;
            this.crossColumn3Pipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.crossColumn3Pipe2.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.crossColumn3Pipe2.HasMedium = true;
            this.crossColumn3Pipe2.IsFlowing = true;
            this.crossColumn3Pipe2.Location = new System.Drawing.Point(1044, 326);
            this.crossColumn3Pipe2.Name = "crossColumn3Pipe2";
            this.crossColumn3Pipe2.Size = new System.Drawing.Size(24, 24);
            // 
            // crossColumn3Pipe3
            // 
            this.crossColumn3Pipe3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.crossColumn3Pipe3.AutoSize = false;
            this.crossColumn3Pipe3.ConnectBottom = true;
            this.crossColumn3Pipe3.ConnectLeft = false;
            this.crossColumn3Pipe3.ConnectRight = false;
            this.crossColumn3Pipe3.ConnectTop = true;
            this.crossColumn3Pipe3.Dock = System.Windows.Forms.DockStyle.None;
            this.crossColumn3Pipe3.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.crossColumn3Pipe3.HasMedium = true;
            this.crossColumn3Pipe3.IsFlowing = true;
            this.crossColumn3Pipe3.Location = new System.Drawing.Point(1044, 406);
            this.crossColumn3Pipe3.Name = "crossColumn3Pipe3";
            this.crossColumn3Pipe3.Size = new System.Drawing.Size(24, 24);
            // 
            // loopTitle
            // 
            this.loopTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.loopTitle.AutoSize = false;
            this.loopTitle.Dock = System.Windows.Forms.DockStyle.None;
            this.loopTitle.Location = new System.Drawing.Point(1156, 16);
            this.loopTitle.Name = "loopTitle";
            this.loopTitle.Size = new System.Drawing.Size(360, 20);
            this.loopTitle.Text = "7. 循环回路：储液槽、加热器、泵、过滤器";
            this.loopTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // loopTank
            // 
            this.loopTank.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.loopTank.AutoSize = false;
            this.loopTank.BackColor = System.Drawing.Color.White;
            this.loopTank.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.loopTank.Dock = System.Windows.Forms.DockStyle.None;
            this.loopTank.Location = new System.Drawing.Point(1276, 48);
            this.loopTank.Name = "loopTank";
            this.loopTank.Size = new System.Drawing.Size(110, 36);
            this.loopTank.Text = "储液槽";
            this.loopTank.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // loopPipe1
            // 
            this.loopPipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.loopPipe1.AutoSize = false;
            this.loopPipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.loopPipe1.HasMedium = true;
            this.loopPipe1.Location = new System.Drawing.Point(1386, 54);
            this.loopPipe1.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.loopPipe1.Name = "loopPipe1";
            this.loopPipe1.Size = new System.Drawing.Size(90, 24);
            // 
            // loopElbow1
            // 
            this.loopElbow1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.loopElbow1.AutoSize = false;
            this.loopElbow1.ConnectBottom = true;
            this.loopElbow1.ConnectRight = false;
            this.loopElbow1.Dock = System.Windows.Forms.DockStyle.None;
            this.loopElbow1.HasMedium = true;
            this.loopElbow1.Location = new System.Drawing.Point(1476, 54);
            this.loopElbow1.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.loopElbow1.Name = "loopElbow1";
            this.loopElbow1.Size = new System.Drawing.Size(24, 24);
            // 
            // loopPipe2
            // 
            this.loopPipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.loopPipe2.AutoSize = false;
            this.loopPipe2.ConnectBottom = true;
            this.loopPipe2.ConnectLeft = false;
            this.loopPipe2.ConnectRight = false;
            this.loopPipe2.ConnectTop = true;
            this.loopPipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.loopPipe2.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.loopPipe2.HasMedium = true;
            this.loopPipe2.Location = new System.Drawing.Point(1476, 78);
            this.loopPipe2.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.loopPipe2.Name = "loopPipe2";
            this.loopPipe2.Size = new System.Drawing.Size(24, 48);
            // 
            // loopHeater
            // 
            this.loopHeater.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.loopHeater.AutoSize = false;
            this.loopHeater.BackColor = System.Drawing.Color.White;
            this.loopHeater.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.loopHeater.Dock = System.Windows.Forms.DockStyle.None;
            this.loopHeater.Location = new System.Drawing.Point(1458, 126);
            this.loopHeater.Name = "loopHeater";
            this.loopHeater.Size = new System.Drawing.Size(60, 30);
            this.loopHeater.Text = "加热器";
            this.loopHeater.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // loopPipe3
            // 
            this.loopPipe3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.loopPipe3.AutoSize = false;
            this.loopPipe3.ConnectBottom = true;
            this.loopPipe3.ConnectLeft = false;
            this.loopPipe3.ConnectRight = false;
            this.loopPipe3.ConnectTop = true;
            this.loopPipe3.Dock = System.Windows.Forms.DockStyle.None;
            this.loopPipe3.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.loopPipe3.HasMedium = true;
            this.loopPipe3.Location = new System.Drawing.Point(1476, 156);
            this.loopPipe3.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.loopPipe3.Name = "loopPipe3";
            this.loopPipe3.Size = new System.Drawing.Size(24, 36);
            // 
            // loopElbow2
            // 
            this.loopElbow2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.loopElbow2.AutoSize = false;
            this.loopElbow2.ConnectRight = false;
            this.loopElbow2.ConnectTop = true;
            this.loopElbow2.Dock = System.Windows.Forms.DockStyle.None;
            this.loopElbow2.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.loopElbow2.HasMedium = true;
            this.loopElbow2.Location = new System.Drawing.Point(1476, 192);
            this.loopElbow2.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.loopElbow2.Name = "loopElbow2";
            this.loopElbow2.Size = new System.Drawing.Size(24, 24);
            // 
            // loopPipe4
            // 
            this.loopPipe4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.loopPipe4.AutoSize = false;
            this.loopPipe4.Dock = System.Windows.Forms.DockStyle.None;
            this.loopPipe4.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.loopPipe4.HasMedium = true;
            this.loopPipe4.Location = new System.Drawing.Point(1406, 192);
            this.loopPipe4.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.loopPipe4.Name = "loopPipe4";
            this.loopPipe4.Size = new System.Drawing.Size(70, 24);
            // 
            // loopPump
            // 
            this.loopPump.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.loopPump.AutoSize = false;
            this.loopPump.BackColor = System.Drawing.Color.White;
            this.loopPump.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.loopPump.Dock = System.Windows.Forms.DockStyle.None;
            this.loopPump.Location = new System.Drawing.Point(1346, 189);
            this.loopPump.Name = "loopPump";
            this.loopPump.Size = new System.Drawing.Size(60, 30);
            this.loopPump.Text = "泵";
            this.loopPump.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // loopPipe5
            // 
            this.loopPipe5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.loopPipe5.AutoSize = false;
            this.loopPipe5.Dock = System.Windows.Forms.DockStyle.None;
            this.loopPipe5.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.loopPipe5.HasMedium = true;
            this.loopPipe5.Location = new System.Drawing.Point(1326, 192);
            this.loopPipe5.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.loopPipe5.Name = "loopPipe5";
            this.loopPipe5.Size = new System.Drawing.Size(20, 24);
            // 
            // loopValve
            // 
            this.loopValve.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.loopValve.AutoSize = false;
            this.loopValve.Dock = System.Windows.Forms.DockStyle.None;
            this.loopValve.HasMedium = true;
            this.loopValve.InletSide = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.loopValve.IsFlowing = true;
            this.loopValve.IsOn = true;
            this.loopValve.Location = new System.Drawing.Point(1262, 176);
            this.loopValve.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.loopValve.Name = "loopValve";
            this.loopValve.Size = new System.Drawing.Size(64, 56);
            this.loopValve.ValveText = "V-701";
            // 
            // loopPipe6
            // 
            this.loopPipe6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.loopPipe6.AutoSize = false;
            this.loopPipe6.Dock = System.Windows.Forms.DockStyle.None;
            this.loopPipe6.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.loopPipe6.Location = new System.Drawing.Point(1204, 192);
            this.loopPipe6.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.loopPipe6.Name = "loopPipe6";
            this.loopPipe6.Size = new System.Drawing.Size(58, 24);
            // 
            // loopElbow3
            // 
            this.loopElbow3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.loopElbow3.AutoSize = false;
            this.loopElbow3.ConnectLeft = false;
            this.loopElbow3.ConnectTop = true;
            this.loopElbow3.Dock = System.Windows.Forms.DockStyle.None;
            this.loopElbow3.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.loopElbow3.Location = new System.Drawing.Point(1180, 192);
            this.loopElbow3.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.loopElbow3.Name = "loopElbow3";
            this.loopElbow3.Size = new System.Drawing.Size(24, 24);
            // 
            // loopPipe7
            // 
            this.loopPipe7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.loopPipe7.AutoSize = false;
            this.loopPipe7.ConnectBottom = true;
            this.loopPipe7.ConnectLeft = false;
            this.loopPipe7.ConnectRight = false;
            this.loopPipe7.ConnectTop = true;
            this.loopPipe7.Dock = System.Windows.Forms.DockStyle.None;
            this.loopPipe7.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Bottom;
            this.loopPipe7.Location = new System.Drawing.Point(1180, 156);
            this.loopPipe7.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.loopPipe7.Name = "loopPipe7";
            this.loopPipe7.Size = new System.Drawing.Size(24, 36);
            // 
            // loopFilter
            // 
            this.loopFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.loopFilter.AutoSize = false;
            this.loopFilter.BackColor = System.Drawing.Color.White;
            this.loopFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.loopFilter.Dock = System.Windows.Forms.DockStyle.None;
            this.loopFilter.Location = new System.Drawing.Point(1162, 126);
            this.loopFilter.Name = "loopFilter";
            this.loopFilter.Size = new System.Drawing.Size(60, 30);
            this.loopFilter.Text = "过滤器";
            this.loopFilter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // loopPipe8
            // 
            this.loopPipe8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.loopPipe8.AutoSize = false;
            this.loopPipe8.ConnectBottom = true;
            this.loopPipe8.ConnectLeft = false;
            this.loopPipe8.ConnectRight = false;
            this.loopPipe8.ConnectTop = true;
            this.loopPipe8.Dock = System.Windows.Forms.DockStyle.None;
            this.loopPipe8.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Bottom;
            this.loopPipe8.Location = new System.Drawing.Point(1180, 78);
            this.loopPipe8.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.loopPipe8.Name = "loopPipe8";
            this.loopPipe8.Size = new System.Drawing.Size(24, 48);
            // 
            // loopElbow4
            // 
            this.loopElbow4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.loopElbow4.AutoSize = false;
            this.loopElbow4.ConnectBottom = true;
            this.loopElbow4.ConnectLeft = false;
            this.loopElbow4.Dock = System.Windows.Forms.DockStyle.None;
            this.loopElbow4.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Bottom;
            this.loopElbow4.Location = new System.Drawing.Point(1180, 54);
            this.loopElbow4.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.loopElbow4.Name = "loopElbow4";
            this.loopElbow4.Size = new System.Drawing.Size(24, 24);
            // 
            // loopPipe9
            // 
            this.loopPipe9.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.loopPipe9.AutoSize = false;
            this.loopPipe9.Dock = System.Windows.Forms.DockStyle.None;
            this.loopPipe9.Location = new System.Drawing.Point(1204, 54);
            this.loopPipe9.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.loopPipe9.Name = "loopPipe9";
            this.loopPipe9.Size = new System.Drawing.Size(72, 24);
            // 
            // styleTitle
            // 
            this.styleTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.styleTitle.AutoSize = false;
            this.styleTitle.Dock = System.Windows.Forms.DockStyle.None;
            this.styleTitle.Location = new System.Drawing.Point(1156, 244);
            this.styleTitle.Name = "styleTitle";
            this.styleTitle.Size = new System.Drawing.Size(360, 20);
            this.styleTitle.Text = "8. 管径与动画样式：PipeWidth、FlowStyle、颜色";
            this.styleTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // styleDashLabel
            // 
            this.styleDashLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.styleDashLabel.AutoSize = false;
            this.styleDashLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.styleDashLabel.Location = new System.Drawing.Point(1200, 266);
            this.styleDashLabel.Name = "styleDashLabel";
            this.styleDashLabel.Size = new System.Drawing.Size(150, 18);
            this.styleDashLabel.Text = "Dash";
            this.styleDashLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // styleArrowLabel
            // 
            this.styleArrowLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.styleArrowLabel.AutoSize = false;
            this.styleArrowLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.styleArrowLabel.Location = new System.Drawing.Point(1362, 266);
            this.styleArrowLabel.Name = "styleArrowLabel";
            this.styleArrowLabel.Size = new System.Drawing.Size(150, 18);
            this.styleArrowLabel.Text = "Arrow";
            this.styleArrowLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // styleWidthLabel6
            // 
            this.styleWidthLabel6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.styleWidthLabel6.AutoSize = false;
            this.styleWidthLabel6.Dock = System.Windows.Forms.DockStyle.None;
            this.styleWidthLabel6.Location = new System.Drawing.Point(1156, 292);
            this.styleWidthLabel6.Name = "styleWidthLabel6";
            this.styleWidthLabel6.Size = new System.Drawing.Size(40, 20);
            this.styleWidthLabel6.Text = "6";
            this.styleWidthLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // styleDashPipe6
            // 
            this.styleDashPipe6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.styleDashPipe6.AutoSize = false;
            this.styleDashPipe6.Dock = System.Windows.Forms.DockStyle.None;
            this.styleDashPipe6.HasMedium = true;
            this.styleDashPipe6.IsFlowing = true;
            this.styleDashPipe6.Location = new System.Drawing.Point(1200, 286);
            this.styleDashPipe6.Name = "styleDashPipe6";
            this.styleDashPipe6.PipeWidth = 6;
            this.styleDashPipe6.Size = new System.Drawing.Size(150, 32);
            // 
            // styleArrowPipe6
            // 
            this.styleArrowPipe6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.styleArrowPipe6.AutoSize = false;
            this.styleArrowPipe6.Dock = System.Windows.Forms.DockStyle.None;
            this.styleArrowPipe6.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.styleArrowPipe6.FlowStyle = SemiEquip.UI.WinForms.Controls.PipeFlowStyle.Arrow;
            this.styleArrowPipe6.HasMedium = true;
            this.styleArrowPipe6.IsFlowing = true;
            this.styleArrowPipe6.Location = new System.Drawing.Point(1362, 286);
            this.styleArrowPipe6.Name = "styleArrowPipe6";
            this.styleArrowPipe6.PipeWidth = 6;
            this.styleArrowPipe6.Size = new System.Drawing.Size(150, 32);
            // 
            // styleWidthLabel8
            // 
            this.styleWidthLabel8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.styleWidthLabel8.AutoSize = false;
            this.styleWidthLabel8.Dock = System.Windows.Forms.DockStyle.None;
            this.styleWidthLabel8.Location = new System.Drawing.Point(1156, 324);
            this.styleWidthLabel8.Name = "styleWidthLabel8";
            this.styleWidthLabel8.Size = new System.Drawing.Size(40, 20);
            this.styleWidthLabel8.Text = "8";
            this.styleWidthLabel8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // styleDashPipe8
            // 
            this.styleDashPipe8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.styleDashPipe8.AutoSize = false;
            this.styleDashPipe8.Dock = System.Windows.Forms.DockStyle.None;
            this.styleDashPipe8.HasMedium = true;
            this.styleDashPipe8.IsFlowing = true;
            this.styleDashPipe8.Location = new System.Drawing.Point(1200, 318);
            this.styleDashPipe8.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.styleDashPipe8.Name = "styleDashPipe8";
            this.styleDashPipe8.PipeWidth = 8;
            this.styleDashPipe8.Size = new System.Drawing.Size(150, 32);
            // 
            // styleArrowPipe8
            // 
            this.styleArrowPipe8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.styleArrowPipe8.AutoSize = false;
            this.styleArrowPipe8.Dock = System.Windows.Forms.DockStyle.None;
            this.styleArrowPipe8.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.styleArrowPipe8.FlowStyle = SemiEquip.UI.WinForms.Controls.PipeFlowStyle.Arrow;
            this.styleArrowPipe8.HasMedium = true;
            this.styleArrowPipe8.IsFlowing = true;
            this.styleArrowPipe8.Location = new System.Drawing.Point(1362, 318);
            this.styleArrowPipe8.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.styleArrowPipe8.Name = "styleArrowPipe8";
            this.styleArrowPipe8.PipeWidth = 8;
            this.styleArrowPipe8.Size = new System.Drawing.Size(150, 32);
            // 
            // styleWidthLabel12
            // 
            this.styleWidthLabel12.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.styleWidthLabel12.AutoSize = false;
            this.styleWidthLabel12.Dock = System.Windows.Forms.DockStyle.None;
            this.styleWidthLabel12.Location = new System.Drawing.Point(1156, 356);
            this.styleWidthLabel12.Name = "styleWidthLabel12";
            this.styleWidthLabel12.Size = new System.Drawing.Size(40, 20);
            this.styleWidthLabel12.Text = "12";
            this.styleWidthLabel12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // styleDashPipe12
            // 
            this.styleDashPipe12.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.styleDashPipe12.AutoSize = false;
            this.styleDashPipe12.Dock = System.Windows.Forms.DockStyle.None;
            this.styleDashPipe12.HasMedium = true;
            this.styleDashPipe12.IsFlowing = true;
            this.styleDashPipe12.Location = new System.Drawing.Point(1200, 350);
            this.styleDashPipe12.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(180)))), ((int)(((byte)(138)))));
            this.styleDashPipe12.Name = "styleDashPipe12";
            this.styleDashPipe12.PipeWidth = 12;
            this.styleDashPipe12.Size = new System.Drawing.Size(150, 32);
            // 
            // styleArrowPipe12
            // 
            this.styleArrowPipe12.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.styleArrowPipe12.AutoSize = false;
            this.styleArrowPipe12.Dock = System.Windows.Forms.DockStyle.None;
            this.styleArrowPipe12.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.styleArrowPipe12.FlowStyle = SemiEquip.UI.WinForms.Controls.PipeFlowStyle.Arrow;
            this.styleArrowPipe12.HasMedium = true;
            this.styleArrowPipe12.IsFlowing = true;
            this.styleArrowPipe12.Location = new System.Drawing.Point(1362, 350);
            this.styleArrowPipe12.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(180)))), ((int)(((byte)(138)))));
            this.styleArrowPipe12.Name = "styleArrowPipe12";
            this.styleArrowPipe12.PipeWidth = 12;
            this.styleArrowPipe12.Size = new System.Drawing.Size(150, 32);
            // 
            // styleWidthLabel16
            // 
            this.styleWidthLabel16.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.styleWidthLabel16.AutoSize = false;
            this.styleWidthLabel16.Dock = System.Windows.Forms.DockStyle.None;
            this.styleWidthLabel16.Location = new System.Drawing.Point(1156, 388);
            this.styleWidthLabel16.Name = "styleWidthLabel16";
            this.styleWidthLabel16.Size = new System.Drawing.Size(40, 20);
            this.styleWidthLabel16.Text = "16";
            this.styleWidthLabel16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // styleDashPipe16
            // 
            this.styleDashPipe16.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.styleDashPipe16.AutoSize = false;
            this.styleDashPipe16.Dock = System.Windows.Forms.DockStyle.None;
            this.styleDashPipe16.HasMedium = true;
            this.styleDashPipe16.IsFlowing = true;
            this.styleDashPipe16.Location = new System.Drawing.Point(1200, 382);
            this.styleDashPipe16.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(110)))), ((int)(((byte)(200)))));
            this.styleDashPipe16.Name = "styleDashPipe16";
            this.styleDashPipe16.PipeWidth = 16;
            this.styleDashPipe16.Size = new System.Drawing.Size(150, 32);
            // 
            // styleArrowPipe16
            // 
            this.styleArrowPipe16.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.styleArrowPipe16.AutoSize = false;
            this.styleArrowPipe16.Dock = System.Windows.Forms.DockStyle.None;
            this.styleArrowPipe16.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.styleArrowPipe16.FlowStyle = SemiEquip.UI.WinForms.Controls.PipeFlowStyle.Arrow;
            this.styleArrowPipe16.HasMedium = true;
            this.styleArrowPipe16.IsFlowing = true;
            this.styleArrowPipe16.Location = new System.Drawing.Point(1362, 382);
            this.styleArrowPipe16.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(110)))), ((int)(((byte)(200)))));
            this.styleArrowPipe16.Name = "styleArrowPipe16";
            this.styleArrowPipe16.PipeWidth = 16;
            this.styleArrowPipe16.Size = new System.Drawing.Size(150, 32);
            // 
            // styleWidthLabel20
            // 
            this.styleWidthLabel20.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.styleWidthLabel20.AutoSize = false;
            this.styleWidthLabel20.Dock = System.Windows.Forms.DockStyle.None;
            this.styleWidthLabel20.Location = new System.Drawing.Point(1156, 420);
            this.styleWidthLabel20.Name = "styleWidthLabel20";
            this.styleWidthLabel20.Size = new System.Drawing.Size(40, 20);
            this.styleWidthLabel20.Text = "20";
            this.styleWidthLabel20.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // styleDashPipe20
            // 
            this.styleDashPipe20.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.styleDashPipe20.AutoSize = false;
            this.styleDashPipe20.Dock = System.Windows.Forms.DockStyle.None;
            this.styleDashPipe20.HasMedium = true;
            this.styleDashPipe20.IsFlowing = true;
            this.styleDashPipe20.Location = new System.Drawing.Point(1200, 414);
            this.styleDashPipe20.Name = "styleDashPipe20";
            this.styleDashPipe20.PipeWidth = 20;
            this.styleDashPipe20.Size = new System.Drawing.Size(150, 32);
            // 
            // styleArrowPipe20
            // 
            this.styleArrowPipe20.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.styleArrowPipe20.AutoSize = false;
            this.styleArrowPipe20.Dock = System.Windows.Forms.DockStyle.None;
            this.styleArrowPipe20.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.styleArrowPipe20.FlowStyle = SemiEquip.UI.WinForms.Controls.PipeFlowStyle.Arrow;
            this.styleArrowPipe20.HasMedium = true;
            this.styleArrowPipe20.IsFlowing = true;
            this.styleArrowPipe20.Location = new System.Drawing.Point(1362, 414);
            this.styleArrowPipe20.Name = "styleArrowPipe20";
            this.styleArrowPipe20.PipeWidth = 20;
            this.styleArrowPipe20.Size = new System.Drawing.Size(150, 32);
            // 
            // styleWidthLabel24
            // 
            this.styleWidthLabel24.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.styleWidthLabel24.AutoSize = false;
            this.styleWidthLabel24.Dock = System.Windows.Forms.DockStyle.None;
            this.styleWidthLabel24.Location = new System.Drawing.Point(1156, 452);
            this.styleWidthLabel24.Name = "styleWidthLabel24";
            this.styleWidthLabel24.Size = new System.Drawing.Size(40, 20);
            this.styleWidthLabel24.Text = "24";
            this.styleWidthLabel24.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // styleDashPipe24
            // 
            this.styleDashPipe24.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.styleDashPipe24.AutoSize = false;
            this.styleDashPipe24.Dock = System.Windows.Forms.DockStyle.None;
            this.styleDashPipe24.HasMedium = true;
            this.styleDashPipe24.IsFlowing = true;
            this.styleDashPipe24.Location = new System.Drawing.Point(1200, 446);
            this.styleDashPipe24.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.styleDashPipe24.Name = "styleDashPipe24";
            this.styleDashPipe24.PipeWidth = 24;
            this.styleDashPipe24.Size = new System.Drawing.Size(150, 32);
            // 
            // styleArrowPipe24
            // 
            this.styleArrowPipe24.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.styleArrowPipe24.AutoSize = false;
            this.styleArrowPipe24.Dock = System.Windows.Forms.DockStyle.None;
            this.styleArrowPipe24.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Right;
            this.styleArrowPipe24.FlowStyle = SemiEquip.UI.WinForms.Controls.PipeFlowStyle.Arrow;
            this.styleArrowPipe24.HasMedium = true;
            this.styleArrowPipe24.IsFlowing = true;
            this.styleArrowPipe24.Location = new System.Drawing.Point(1362, 446);
            this.styleArrowPipe24.MediumColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(165)))), ((int)(((byte)(22)))));
            this.styleArrowPipe24.Name = "styleArrowPipe24";
            this.styleArrowPipe24.PipeWidth = 24;
            this.styleArrowPipe24.Size = new System.Drawing.Size(150, 32);
            // 
            // tankTitle
            // 
            this.tankTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankTitle.AutoSize = false;
            this.tankTitle.Dock = System.Windows.Forms.DockStyle.None;
            this.tankTitle.Location = new System.Drawing.Point(16, 494);
            this.tankTitle.Name = "tankTitle";
            this.tankTitle.Size = new System.Drawing.Size(700, 20);
            this.tankTitle.Text = "9. 多槽供液与排液：上方供液总管分配到各槽，下方排液总管统一汇集";
            this.tankTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tankSupplyLabel
            // 
            this.tankSupplyLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankSupplyLabel.AutoSize = false;
            this.tankSupplyLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.tankSupplyLabel.Location = new System.Drawing.Point(16, 518);
            this.tankSupplyLabel.Name = "tankSupplyLabel";
            this.tankSupplyLabel.Size = new System.Drawing.Size(60, 16);
            this.tankSupplyLabel.Text = "DIW";
            this.tankSupplyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tankDrainLabel
            // 
            this.tankDrainLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankDrainLabel.AutoSize = false;
            this.tankDrainLabel.Dock = System.Windows.Forms.DockStyle.None;
            this.tankDrainLabel.Location = new System.Drawing.Point(1444, 809);
            this.tankDrainLabel.Name = "tankDrainLabel";
            this.tankDrainLabel.Size = new System.Drawing.Size(60, 18);
            this.tankDrainLabel.Text = "DRAIN";
            this.tankDrainLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tankSupplyPipe1
            // 
            this.tankSupplyPipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankSupplyPipe1.AutoSize = false;
            this.tankSupplyPipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.tankSupplyPipe1.HasMedium = true;
            this.tankSupplyPipe1.Location = new System.Drawing.Point(16, 534);
            this.tankSupplyPipe1.Name = "tankSupplyPipe1";
            this.tankSupplyPipe1.Size = new System.Drawing.Size(162, 24);
            // 
            // tankDrainPipe4
            // 
            this.tankDrainPipe4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankDrainPipe4.AutoSize = false;
            this.tankDrainPipe4.Dock = System.Windows.Forms.DockStyle.None;
            this.tankDrainPipe4.Location = new System.Drawing.Point(1282, 806);
            this.tankDrainPipe4.Name = "tankDrainPipe4";
            this.tankDrainPipe4.Size = new System.Drawing.Size(158, 24);
            // 
            // tankSupplyTee1
            // 
            this.tankSupplyTee1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankSupplyTee1.AutoSize = false;
            this.tankSupplyTee1.ConnectBottom = true;
            this.tankSupplyTee1.Dock = System.Windows.Forms.DockStyle.None;
            this.tankSupplyTee1.HasMedium = true;
            this.tankSupplyTee1.Location = new System.Drawing.Point(178, 534);
            this.tankSupplyTee1.Name = "tankSupplyTee1";
            this.tankSupplyTee1.Size = new System.Drawing.Size(24, 24);
            // 
            // tankSupplyPipe2
            // 
            this.tankSupplyPipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankSupplyPipe2.AutoSize = false;
            this.tankSupplyPipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.tankSupplyPipe2.HasMedium = true;
            this.tankSupplyPipe2.Location = new System.Drawing.Point(202, 534);
            this.tankSupplyPipe2.Name = "tankSupplyPipe2";
            this.tankSupplyPipe2.Size = new System.Drawing.Size(336, 24);
            // 
            // tankDrainPipe1
            // 
            this.tankDrainPipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankDrainPipe1.AutoSize = false;
            this.tankDrainPipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.tankDrainPipe1.Location = new System.Drawing.Point(202, 806);
            this.tankDrainPipe1.Name = "tankDrainPipe1";
            this.tankDrainPipe1.Size = new System.Drawing.Size(336, 24);
            // 
            // tankSupplyValve1
            // 
            this.tankSupplyValve1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankSupplyValve1.AutoSize = false;
            this.tankSupplyValve1.Dock = System.Windows.Forms.DockStyle.None;
            this.tankSupplyValve1.HasMedium = true;
            this.tankSupplyValve1.InletSide = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.tankSupplyValve1.IsFlowing = true;
            this.tankSupplyValve1.IsOn = true;
            this.tankSupplyValve1.Location = new System.Drawing.Point(146, 558);
            this.tankSupplyValve1.Name = "tankSupplyValve1";
            this.tankSupplyValve1.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.tankSupplyValve1.Size = new System.Drawing.Size(88, 56);
            this.tankSupplyValve1.ValveText = "V-901";
            // 
            // tankInletPipe1
            // 
            this.tankInletPipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankInletPipe1.AutoSize = false;
            this.tankInletPipe1.ConnectBottom = true;
            this.tankInletPipe1.ConnectLeft = false;
            this.tankInletPipe1.ConnectRight = false;
            this.tankInletPipe1.ConnectTop = true;
            this.tankInletPipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.tankInletPipe1.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.tankInletPipe1.Location = new System.Drawing.Point(178, 614);
            this.tankInletPipe1.Name = "tankInletPipe1";
            this.tankInletPipe1.Size = new System.Drawing.Size(24, 12);
            // 
            // tankOutletPipe1
            // 
            this.tankOutletPipe1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankOutletPipe1.AutoSize = false;
            this.tankOutletPipe1.ConnectBottom = true;
            this.tankOutletPipe1.ConnectLeft = false;
            this.tankOutletPipe1.ConnectRight = false;
            this.tankOutletPipe1.ConnectTop = true;
            this.tankOutletPipe1.Dock = System.Windows.Forms.DockStyle.None;
            this.tankOutletPipe1.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.tankOutletPipe1.HasMedium = true;
            this.tankOutletPipe1.Location = new System.Drawing.Point(178, 740);
            this.tankOutletPipe1.Name = "tankOutletPipe1";
            this.tankOutletPipe1.Size = new System.Drawing.Size(24, 10);
            // 
            // tankDrainValve1
            // 
            this.tankDrainValve1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankDrainValve1.AutoSize = false;
            this.tankDrainValve1.Dock = System.Windows.Forms.DockStyle.None;
            this.tankDrainValve1.HasMedium = true;
            this.tankDrainValve1.InletSide = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.tankDrainValve1.IsFlowing = true;
            this.tankDrainValve1.Location = new System.Drawing.Point(146, 750);
            this.tankDrainValve1.Name = "tankDrainValve1";
            this.tankDrainValve1.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.tankDrainValve1.Size = new System.Drawing.Size(88, 56);
            this.tankDrainValve1.ValveText = "V-911";
            // 
            // tankDrainElbow
            // 
            this.tankDrainElbow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankDrainElbow.AutoSize = false;
            this.tankDrainElbow.ConnectLeft = false;
            this.tankDrainElbow.ConnectTop = true;
            this.tankDrainElbow.Dock = System.Windows.Forms.DockStyle.None;
            this.tankDrainElbow.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.tankDrainElbow.Location = new System.Drawing.Point(178, 806);
            this.tankDrainElbow.Name = "tankDrainElbow";
            this.tankDrainElbow.Size = new System.Drawing.Size(24, 24);
            // 
            // tankBath1
            // 
            this.tankBath1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankBath1.AutoSize = false;
            this.tankBath1.ChemicalColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(156)))), ((int)(((byte)(255)))));
            this.tankBath1.Dock = System.Windows.Forms.DockStyle.None;
            this.tankBath1.InnerLLSensor = true;
            this.tankBath1.InnerLSensor = true;
            this.tankBath1.LevelMax = 2500F;
            this.tankBath1.LevelSource = SemiEquip.UI.WinForms.Controls.BathLevelSource.Analog;
            this.tankBath1.LevelTextFormat = "{0:0} Pa";
            this.tankBath1.LevelValue = 1800F;
            this.tankBath1.Location = new System.Drawing.Point(116, 626);
            this.tankBath1.Name = "tankBath1";
            this.tankBath1.OuterBathEnabled = false;
            this.tankBath1.OuterSensorVisible = false;
            this.tankBath1.Size = new System.Drawing.Size(240, 114);
            // 
            // tankSupplyTee2
            // 
            this.tankSupplyTee2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankSupplyTee2.AutoSize = false;
            this.tankSupplyTee2.ConnectBottom = true;
            this.tankSupplyTee2.Dock = System.Windows.Forms.DockStyle.None;
            this.tankSupplyTee2.HasMedium = true;
            this.tankSupplyTee2.Location = new System.Drawing.Point(538, 534);
            this.tankSupplyTee2.Name = "tankSupplyTee2";
            this.tankSupplyTee2.Size = new System.Drawing.Size(24, 24);
            // 
            // tankSupplyPipe3
            // 
            this.tankSupplyPipe3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankSupplyPipe3.AutoSize = false;
            this.tankSupplyPipe3.Dock = System.Windows.Forms.DockStyle.None;
            this.tankSupplyPipe3.HasMedium = true;
            this.tankSupplyPipe3.Location = new System.Drawing.Point(562, 534);
            this.tankSupplyPipe3.Name = "tankSupplyPipe3";
            this.tankSupplyPipe3.Size = new System.Drawing.Size(336, 24);
            // 
            // tankDrainPipe2
            // 
            this.tankDrainPipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankDrainPipe2.AutoSize = false;
            this.tankDrainPipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.tankDrainPipe2.Location = new System.Drawing.Point(562, 806);
            this.tankDrainPipe2.Name = "tankDrainPipe2";
            this.tankDrainPipe2.Size = new System.Drawing.Size(336, 24);
            // 
            // tankSupplyValve2
            // 
            this.tankSupplyValve2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankSupplyValve2.AutoSize = false;
            this.tankSupplyValve2.Dock = System.Windows.Forms.DockStyle.None;
            this.tankSupplyValve2.HasMedium = true;
            this.tankSupplyValve2.InletSide = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.tankSupplyValve2.IsFlowing = true;
            this.tankSupplyValve2.Location = new System.Drawing.Point(506, 558);
            this.tankSupplyValve2.Name = "tankSupplyValve2";
            this.tankSupplyValve2.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.tankSupplyValve2.Size = new System.Drawing.Size(88, 56);
            this.tankSupplyValve2.ValveText = "V-902";
            // 
            // tankInletPipe2
            // 
            this.tankInletPipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankInletPipe2.AutoSize = false;
            this.tankInletPipe2.ConnectBottom = true;
            this.tankInletPipe2.ConnectLeft = false;
            this.tankInletPipe2.ConnectRight = false;
            this.tankInletPipe2.ConnectTop = true;
            this.tankInletPipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.tankInletPipe2.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.tankInletPipe2.Location = new System.Drawing.Point(538, 614);
            this.tankInletPipe2.Name = "tankInletPipe2";
            this.tankInletPipe2.Size = new System.Drawing.Size(24, 12);
            // 
            // tankOutletPipe2
            // 
            this.tankOutletPipe2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankOutletPipe2.AutoSize = false;
            this.tankOutletPipe2.ConnectBottom = true;
            this.tankOutletPipe2.ConnectLeft = false;
            this.tankOutletPipe2.ConnectRight = false;
            this.tankOutletPipe2.ConnectTop = true;
            this.tankOutletPipe2.Dock = System.Windows.Forms.DockStyle.None;
            this.tankOutletPipe2.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.tankOutletPipe2.HasMedium = true;
            this.tankOutletPipe2.Location = new System.Drawing.Point(538, 740);
            this.tankOutletPipe2.Name = "tankOutletPipe2";
            this.tankOutletPipe2.Size = new System.Drawing.Size(24, 10);
            // 
            // tankDrainValve2
            // 
            this.tankDrainValve2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankDrainValve2.AutoSize = false;
            this.tankDrainValve2.Dock = System.Windows.Forms.DockStyle.None;
            this.tankDrainValve2.HasMedium = true;
            this.tankDrainValve2.InletSide = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.tankDrainValve2.IsFlowing = true;
            this.tankDrainValve2.Location = new System.Drawing.Point(506, 750);
            this.tankDrainValve2.Name = "tankDrainValve2";
            this.tankDrainValve2.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.tankDrainValve2.Size = new System.Drawing.Size(88, 56);
            this.tankDrainValve2.ValveText = "V-912";
            // 
            // tankDrainTee2
            // 
            this.tankDrainTee2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankDrainTee2.AutoSize = false;
            this.tankDrainTee2.ConnectTop = true;
            this.tankDrainTee2.Dock = System.Windows.Forms.DockStyle.None;
            this.tankDrainTee2.Location = new System.Drawing.Point(538, 806);
            this.tankDrainTee2.Name = "tankDrainTee2";
            this.tankDrainTee2.Size = new System.Drawing.Size(24, 24);
            // 
            // tankBath2
            // 
            this.tankBath2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankBath2.AutoSize = false;
            this.tankBath2.ChemicalColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(156)))), ((int)(((byte)(255)))));
            this.tankBath2.Dock = System.Windows.Forms.DockStyle.None;
            this.tankBath2.InnerLLSensor = true;
            this.tankBath2.InnerLSensor = true;
            this.tankBath2.LevelMax = 2500F;
            this.tankBath2.LevelSource = SemiEquip.UI.WinForms.Controls.BathLevelSource.Analog;
            this.tankBath2.LevelTextFormat = "{0:0} Pa";
            this.tankBath2.LevelValue = 1500F;
            this.tankBath2.Location = new System.Drawing.Point(476, 626);
            this.tankBath2.Name = "tankBath2";
            this.tankBath2.OuterBathEnabled = false;
            this.tankBath2.OuterSensorVisible = false;
            this.tankBath2.Size = new System.Drawing.Size(240, 114);
            // 
            // tankSupplyTee3
            // 
            this.tankSupplyTee3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankSupplyTee3.AutoSize = false;
            this.tankSupplyTee3.ConnectBottom = true;
            this.tankSupplyTee3.Dock = System.Windows.Forms.DockStyle.None;
            this.tankSupplyTee3.HasMedium = true;
            this.tankSupplyTee3.Location = new System.Drawing.Point(898, 534);
            this.tankSupplyTee3.Name = "tankSupplyTee3";
            this.tankSupplyTee3.Size = new System.Drawing.Size(24, 24);
            // 
            // tankSupplyPipe4
            // 
            this.tankSupplyPipe4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankSupplyPipe4.AutoSize = false;
            this.tankSupplyPipe4.Dock = System.Windows.Forms.DockStyle.None;
            this.tankSupplyPipe4.HasMedium = true;
            this.tankSupplyPipe4.Location = new System.Drawing.Point(922, 534);
            this.tankSupplyPipe4.Name = "tankSupplyPipe4";
            this.tankSupplyPipe4.Size = new System.Drawing.Size(336, 24);
            // 
            // tankDrainPipe3
            // 
            this.tankDrainPipe3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankDrainPipe3.AutoSize = false;
            this.tankDrainPipe3.Dock = System.Windows.Forms.DockStyle.None;
            this.tankDrainPipe3.Location = new System.Drawing.Point(922, 806);
            this.tankDrainPipe3.Name = "tankDrainPipe3";
            this.tankDrainPipe3.Size = new System.Drawing.Size(336, 24);
            // 
            // tankSupplyValve3
            // 
            this.tankSupplyValve3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankSupplyValve3.AutoSize = false;
            this.tankSupplyValve3.Dock = System.Windows.Forms.DockStyle.None;
            this.tankSupplyValve3.HasMedium = true;
            this.tankSupplyValve3.InletSide = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.tankSupplyValve3.IsFlowing = true;
            this.tankSupplyValve3.IsOn = true;
            this.tankSupplyValve3.Location = new System.Drawing.Point(866, 558);
            this.tankSupplyValve3.Name = "tankSupplyValve3";
            this.tankSupplyValve3.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.tankSupplyValve3.Size = new System.Drawing.Size(88, 56);
            this.tankSupplyValve3.ValveText = "V-903";
            // 
            // tankInletPipe3
            // 
            this.tankInletPipe3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankInletPipe3.AutoSize = false;
            this.tankInletPipe3.ConnectBottom = true;
            this.tankInletPipe3.ConnectLeft = false;
            this.tankInletPipe3.ConnectRight = false;
            this.tankInletPipe3.ConnectTop = true;
            this.tankInletPipe3.Dock = System.Windows.Forms.DockStyle.None;
            this.tankInletPipe3.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.tankInletPipe3.Location = new System.Drawing.Point(898, 614);
            this.tankInletPipe3.Name = "tankInletPipe3";
            this.tankInletPipe3.Size = new System.Drawing.Size(24, 12);
            // 
            // tankOutletPipe3
            // 
            this.tankOutletPipe3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankOutletPipe3.AutoSize = false;
            this.tankOutletPipe3.ConnectBottom = true;
            this.tankOutletPipe3.ConnectLeft = false;
            this.tankOutletPipe3.ConnectRight = false;
            this.tankOutletPipe3.ConnectTop = true;
            this.tankOutletPipe3.Dock = System.Windows.Forms.DockStyle.None;
            this.tankOutletPipe3.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.tankOutletPipe3.HasMedium = true;
            this.tankOutletPipe3.Location = new System.Drawing.Point(898, 740);
            this.tankOutletPipe3.Name = "tankOutletPipe3";
            this.tankOutletPipe3.Size = new System.Drawing.Size(24, 10);
            // 
            // tankDrainValve3
            // 
            this.tankDrainValve3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankDrainValve3.AutoSize = false;
            this.tankDrainValve3.Dock = System.Windows.Forms.DockStyle.None;
            this.tankDrainValve3.HasMedium = true;
            this.tankDrainValve3.InletSide = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.tankDrainValve3.IsFlowing = true;
            this.tankDrainValve3.Location = new System.Drawing.Point(866, 750);
            this.tankDrainValve3.Name = "tankDrainValve3";
            this.tankDrainValve3.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.tankDrainValve3.Size = new System.Drawing.Size(88, 56);
            this.tankDrainValve3.ValveText = "V-913";
            // 
            // tankDrainTee3
            // 
            this.tankDrainTee3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankDrainTee3.AutoSize = false;
            this.tankDrainTee3.ConnectTop = true;
            this.tankDrainTee3.Dock = System.Windows.Forms.DockStyle.None;
            this.tankDrainTee3.Location = new System.Drawing.Point(898, 806);
            this.tankDrainTee3.Name = "tankDrainTee3";
            this.tankDrainTee3.Size = new System.Drawing.Size(24, 24);
            // 
            // tankBath3
            // 
            this.tankBath3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankBath3.AutoSize = false;
            this.tankBath3.ChemicalColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(156)))), ((int)(((byte)(255)))));
            this.tankBath3.Dock = System.Windows.Forms.DockStyle.None;
            this.tankBath3.InnerLLSensor = true;
            this.tankBath3.InnerLSensor = true;
            this.tankBath3.LevelMax = 2500F;
            this.tankBath3.LevelSource = SemiEquip.UI.WinForms.Controls.BathLevelSource.Analog;
            this.tankBath3.LevelTextFormat = "{0:0} Pa";
            this.tankBath3.LevelValue = 1200F;
            this.tankBath3.Location = new System.Drawing.Point(836, 626);
            this.tankBath3.Name = "tankBath3";
            this.tankBath3.OuterBathEnabled = false;
            this.tankBath3.OuterSensorVisible = false;
            this.tankBath3.Size = new System.Drawing.Size(240, 114);
            // 
            // tankSupplyElbow
            // 
            this.tankSupplyElbow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankSupplyElbow.AutoSize = false;
            this.tankSupplyElbow.ConnectBottom = true;
            this.tankSupplyElbow.ConnectRight = false;
            this.tankSupplyElbow.Dock = System.Windows.Forms.DockStyle.None;
            this.tankSupplyElbow.HasMedium = true;
            this.tankSupplyElbow.Location = new System.Drawing.Point(1258, 534);
            this.tankSupplyElbow.Name = "tankSupplyElbow";
            this.tankSupplyElbow.Size = new System.Drawing.Size(24, 24);
            // 
            // tankSupplyValve4
            // 
            this.tankSupplyValve4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankSupplyValve4.AutoSize = false;
            this.tankSupplyValve4.Dock = System.Windows.Forms.DockStyle.None;
            this.tankSupplyValve4.HasMedium = true;
            this.tankSupplyValve4.InletSide = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.tankSupplyValve4.IsFlowing = true;
            this.tankSupplyValve4.Location = new System.Drawing.Point(1226, 558);
            this.tankSupplyValve4.Name = "tankSupplyValve4";
            this.tankSupplyValve4.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.tankSupplyValve4.Size = new System.Drawing.Size(88, 56);
            this.tankSupplyValve4.ValveText = "V-904";
            // 
            // tankInletPipe4
            // 
            this.tankInletPipe4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankInletPipe4.AutoSize = false;
            this.tankInletPipe4.ConnectBottom = true;
            this.tankInletPipe4.ConnectLeft = false;
            this.tankInletPipe4.ConnectRight = false;
            this.tankInletPipe4.ConnectTop = true;
            this.tankInletPipe4.Dock = System.Windows.Forms.DockStyle.None;
            this.tankInletPipe4.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.tankInletPipe4.Location = new System.Drawing.Point(1258, 614);
            this.tankInletPipe4.Name = "tankInletPipe4";
            this.tankInletPipe4.Size = new System.Drawing.Size(24, 12);
            // 
            // tankOutletPipe4
            // 
            this.tankOutletPipe4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankOutletPipe4.AutoSize = false;
            this.tankOutletPipe4.ConnectBottom = true;
            this.tankOutletPipe4.ConnectLeft = false;
            this.tankOutletPipe4.ConnectRight = false;
            this.tankOutletPipe4.ConnectTop = true;
            this.tankOutletPipe4.Dock = System.Windows.Forms.DockStyle.None;
            this.tankOutletPipe4.FlowInlet = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.tankOutletPipe4.HasMedium = true;
            this.tankOutletPipe4.Location = new System.Drawing.Point(1258, 740);
            this.tankOutletPipe4.Name = "tankOutletPipe4";
            this.tankOutletPipe4.Size = new System.Drawing.Size(24, 10);
            // 
            // tankDrainValve4
            // 
            this.tankDrainValve4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankDrainValve4.AutoSize = false;
            this.tankDrainValve4.Dock = System.Windows.Forms.DockStyle.None;
            this.tankDrainValve4.HasMedium = true;
            this.tankDrainValve4.InletSide = SemiEquip.UI.WinForms.Controls.PipeSide.Top;
            this.tankDrainValve4.IsFlowing = true;
            this.tankDrainValve4.Location = new System.Drawing.Point(1226, 750);
            this.tankDrainValve4.Name = "tankDrainValve4";
            this.tankDrainValve4.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.tankDrainValve4.Size = new System.Drawing.Size(88, 56);
            this.tankDrainValve4.ValveText = "V-914";
            // 
            // tankDrainTee4
            // 
            this.tankDrainTee4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankDrainTee4.AutoSize = false;
            this.tankDrainTee4.ConnectTop = true;
            this.tankDrainTee4.Dock = System.Windows.Forms.DockStyle.None;
            this.tankDrainTee4.Location = new System.Drawing.Point(1258, 806);
            this.tankDrainTee4.Name = "tankDrainTee4";
            this.tankDrainTee4.Size = new System.Drawing.Size(24, 24);
            // 
            // tankBath4
            // 
            this.tankBath4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tankBath4.AutoSize = false;
            this.tankBath4.ChemicalColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(156)))), ((int)(((byte)(255)))));
            this.tankBath4.Dock = System.Windows.Forms.DockStyle.None;
            this.tankBath4.InnerLLSensor = true;
            this.tankBath4.InnerLSensor = true;
            this.tankBath4.LevelMax = 2500F;
            this.tankBath4.LevelSource = SemiEquip.UI.WinForms.Controls.BathLevelSource.Analog;
            this.tankBath4.LevelTextFormat = "{0:0} Pa";
            this.tankBath4.LevelValue = 900F;
            this.tankBath4.Location = new System.Drawing.Point(1196, 626);
            this.tankBath4.Name = "tankBath4";
            this.tankBath4.OuterBathEnabled = false;
            this.tankBath4.OuterSensorVisible = false;
            this.tankBath4.Size = new System.Drawing.Size(240, 114);
            // 
            // PipeLayoutDemoPage
            // 
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(235)))), ((int)(((byte)(242)))));
            this.Controls.Add(this.manifoldTitle);
            this.Controls.Add(this.manifoldSupplyLabel);
            this.Controls.Add(this.manifoldSupplyPipe);
            this.Controls.Add(this.manifoldMainValve);
            this.Controls.Add(this.manifoldHeaderPipe1);
            this.Controls.Add(this.manifoldTee1);
            this.Controls.Add(this.manifoldHeaderPipe2);
            this.Controls.Add(this.manifoldTee2);
            this.Controls.Add(this.manifoldHeaderPipe3);
            this.Controls.Add(this.manifoldElbow);
            this.Controls.Add(this.manifoldBranchPipe1);
            this.Controls.Add(this.manifoldBranchValve1);
            this.Controls.Add(this.manifoldOutletPipe1);
            this.Controls.Add(this.manifoldOutletLabel1);
            this.Controls.Add(this.manifoldBranchPipe2);
            this.Controls.Add(this.manifoldBranchValve2);
            this.Controls.Add(this.manifoldOutletPipe2);
            this.Controls.Add(this.manifoldOutletLabel2);
            this.Controls.Add(this.manifoldBranchPipe3);
            this.Controls.Add(this.manifoldBranchValve3);
            this.Controls.Add(this.manifoldOutletPipe3);
            this.Controls.Add(this.manifoldOutletLabel3);
            this.Controls.Add(this.bypassTitle);
            this.Controls.Add(this.bypassSupplyPipe);
            this.Controls.Add(this.bypassInletTee);
            this.Controls.Add(this.bypassMainPipe1);
            this.Controls.Add(this.bypassMainValve);
            this.Controls.Add(this.bypassMainPipe2);
            this.Controls.Add(this.bypassFilter);
            this.Controls.Add(this.bypassMainPipe3);
            this.Controls.Add(this.bypassRiserPipe);
            this.Controls.Add(this.bypassInletElbow);
            this.Controls.Add(this.bypassPipe1);
            this.Controls.Add(this.bypassValve);
            this.Controls.Add(this.bypassPipe2);
            this.Controls.Add(this.bypassOutletElbow);
            this.Controls.Add(this.bypassDropPipe);
            this.Controls.Add(this.bypassOutletTee);
            this.Controls.Add(this.bypassOutletPipe);
            this.Controls.Add(this.selectTitle);
            this.Controls.Add(this.selectLabel1);
            this.Controls.Add(this.selectSupplyPipe1);
            this.Controls.Add(this.selectValve1);
            this.Controls.Add(this.selectBranchPipe1);
            this.Controls.Add(this.selectLabel2);
            this.Controls.Add(this.selectSupplyPipe2);
            this.Controls.Add(this.selectValve2);
            this.Controls.Add(this.selectBranchPipe2);
            this.Controls.Add(this.selectLabel3);
            this.Controls.Add(this.selectSupplyPipe3);
            this.Controls.Add(this.selectValve3);
            this.Controls.Add(this.selectBranchPipe3);
            this.Controls.Add(this.selectCollector1);
            this.Controls.Add(this.selectCollectorPipe1);
            this.Controls.Add(this.selectCollector2);
            this.Controls.Add(this.selectCollectorPipe2);
            this.Controls.Add(this.selectCollector3);
            this.Controls.Add(this.selectOutletPipe1);
            this.Controls.Add(this.selectOutletElbow);
            this.Controls.Add(this.selectOutletPipe2);
            this.Controls.Add(this.selectOutletLabel);
            this.Controls.Add(this.switchTitle);
            this.Controls.Add(this.switchSupplyLabel);
            this.Controls.Add(this.switchSupplyPipe);
            this.Controls.Add(this.switchValve);
            this.Controls.Add(this.switchUpperPipe);
            this.Controls.Add(this.switchUpperElbow);
            this.Controls.Add(this.switchTankAPipe);
            this.Controls.Add(this.switchTankA);
            this.Controls.Add(this.switchLowerPipe);
            this.Controls.Add(this.switchLowerElbow);
            this.Controls.Add(this.switchTankBPipe);
            this.Controls.Add(this.switchTankB);
            this.Controls.Add(this.drainTitle);
            this.Controls.Add(this.drainSourceLabel1);
            this.Controls.Add(this.drainSourcePipe1);
            this.Controls.Add(this.drainValve1);
            this.Controls.Add(this.drainDropPipe1);
            this.Controls.Add(this.drainSourceLabel2);
            this.Controls.Add(this.drainSourcePipe2);
            this.Controls.Add(this.drainValve2);
            this.Controls.Add(this.drainDropPipe2);
            this.Controls.Add(this.drainSourceLabel3);
            this.Controls.Add(this.drainSourcePipe3);
            this.Controls.Add(this.drainValve3);
            this.Controls.Add(this.drainDropPipe3);
            this.Controls.Add(this.drainHeaderElbow);
            this.Controls.Add(this.drainHeaderPipe1);
            this.Controls.Add(this.drainTee1);
            this.Controls.Add(this.drainHeaderPipe2);
            this.Controls.Add(this.drainTee2);
            this.Controls.Add(this.drainHeaderPipe3);
            this.Controls.Add(this.drainOutletLabel);
            this.Controls.Add(this.crossTitle);
            this.Controls.Add(this.crossRow1Pipe1);
            this.Controls.Add(this.crossRow1Crossover1);
            this.Controls.Add(this.crossRow1Pipe2);
            this.Controls.Add(this.crossRow1Crossover2);
            this.Controls.Add(this.crossRow1Pipe3);
            this.Controls.Add(this.crossRow1Crossover3);
            this.Controls.Add(this.crossRow1Pipe4);
            this.Controls.Add(this.crossRow2Pipe1);
            this.Controls.Add(this.crossRow2Crossover1);
            this.Controls.Add(this.crossRow2Pipe2);
            this.Controls.Add(this.crossRow2Crossover2);
            this.Controls.Add(this.crossRow2Pipe3);
            this.Controls.Add(this.crossRow2Crossover3);
            this.Controls.Add(this.crossRow2Pipe4);
            this.Controls.Add(this.crossColumn1Pipe1);
            this.Controls.Add(this.crossColumn1Pipe2);
            this.Controls.Add(this.crossColumn1Pipe3);
            this.Controls.Add(this.crossColumn2Pipe1);
            this.Controls.Add(this.crossColumn2Pipe2);
            this.Controls.Add(this.crossColumn2Pipe3);
            this.Controls.Add(this.crossColumn3Pipe1);
            this.Controls.Add(this.crossColumn3Pipe2);
            this.Controls.Add(this.crossColumn3Pipe3);
            this.Controls.Add(this.loopTitle);
            this.Controls.Add(this.loopTank);
            this.Controls.Add(this.loopPipe1);
            this.Controls.Add(this.loopElbow1);
            this.Controls.Add(this.loopPipe2);
            this.Controls.Add(this.loopHeater);
            this.Controls.Add(this.loopPipe3);
            this.Controls.Add(this.loopElbow2);
            this.Controls.Add(this.loopPipe4);
            this.Controls.Add(this.loopPump);
            this.Controls.Add(this.loopPipe5);
            this.Controls.Add(this.loopValve);
            this.Controls.Add(this.loopPipe6);
            this.Controls.Add(this.loopElbow3);
            this.Controls.Add(this.loopPipe7);
            this.Controls.Add(this.loopFilter);
            this.Controls.Add(this.loopPipe8);
            this.Controls.Add(this.loopElbow4);
            this.Controls.Add(this.loopPipe9);
            this.Controls.Add(this.styleTitle);
            this.Controls.Add(this.styleDashLabel);
            this.Controls.Add(this.styleArrowLabel);
            this.Controls.Add(this.styleWidthLabel6);
            this.Controls.Add(this.styleDashPipe6);
            this.Controls.Add(this.styleArrowPipe6);
            this.Controls.Add(this.styleWidthLabel8);
            this.Controls.Add(this.styleDashPipe8);
            this.Controls.Add(this.styleArrowPipe8);
            this.Controls.Add(this.styleWidthLabel12);
            this.Controls.Add(this.styleDashPipe12);
            this.Controls.Add(this.styleArrowPipe12);
            this.Controls.Add(this.styleWidthLabel16);
            this.Controls.Add(this.styleDashPipe16);
            this.Controls.Add(this.styleArrowPipe16);
            this.Controls.Add(this.styleWidthLabel20);
            this.Controls.Add(this.styleDashPipe20);
            this.Controls.Add(this.styleArrowPipe20);
            this.Controls.Add(this.styleWidthLabel24);
            this.Controls.Add(this.styleDashPipe24);
            this.Controls.Add(this.styleArrowPipe24);
            this.Controls.Add(this.tankTitle);
            this.Controls.Add(this.tankSupplyLabel);
            this.Controls.Add(this.tankDrainLabel);
            this.Controls.Add(this.tankSupplyPipe1);
            this.Controls.Add(this.tankDrainPipe4);
            this.Controls.Add(this.tankSupplyTee1);
            this.Controls.Add(this.tankSupplyPipe2);
            this.Controls.Add(this.tankDrainPipe1);
            this.Controls.Add(this.tankSupplyValve1);
            this.Controls.Add(this.tankInletPipe1);
            this.Controls.Add(this.tankOutletPipe1);
            this.Controls.Add(this.tankDrainValve1);
            this.Controls.Add(this.tankDrainElbow);
            this.Controls.Add(this.tankBath1);
            this.Controls.Add(this.tankSupplyTee2);
            this.Controls.Add(this.tankSupplyPipe3);
            this.Controls.Add(this.tankDrainPipe2);
            this.Controls.Add(this.tankSupplyValve2);
            this.Controls.Add(this.tankInletPipe2);
            this.Controls.Add(this.tankOutletPipe2);
            this.Controls.Add(this.tankDrainValve2);
            this.Controls.Add(this.tankDrainTee2);
            this.Controls.Add(this.tankBath2);
            this.Controls.Add(this.tankSupplyTee3);
            this.Controls.Add(this.tankSupplyPipe4);
            this.Controls.Add(this.tankDrainPipe3);
            this.Controls.Add(this.tankSupplyValve3);
            this.Controls.Add(this.tankInletPipe3);
            this.Controls.Add(this.tankOutletPipe3);
            this.Controls.Add(this.tankDrainValve3);
            this.Controls.Add(this.tankDrainTee3);
            this.Controls.Add(this.tankBath3);
            this.Controls.Add(this.tankSupplyElbow);
            this.Controls.Add(this.tankSupplyValve4);
            this.Controls.Add(this.tankInletPipe4);
            this.Controls.Add(this.tankOutletPipe4);
            this.Controls.Add(this.tankDrainValve4);
            this.Controls.Add(this.tankDrainTee4);
            this.Controls.Add(this.tankBath4);
            this.Name = "PipeLayoutDemoPage";
            this.Size = new System.Drawing.Size(1534, 841);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label manifoldTitle;
        private System.Windows.Forms.Label manifoldSupplyLabel;
        private SemiEquip.UI.WinForms.Controls.PipeControl manifoldSupplyPipe;
        private SemiEquip.UI.WinForms.Controls.ValveControl manifoldMainValve;
        private SemiEquip.UI.WinForms.Controls.PipeControl manifoldHeaderPipe1;
        private SemiEquip.UI.WinForms.Controls.PipeControl manifoldTee1;
        private SemiEquip.UI.WinForms.Controls.PipeControl manifoldHeaderPipe2;
        private SemiEquip.UI.WinForms.Controls.PipeControl manifoldTee2;
        private SemiEquip.UI.WinForms.Controls.PipeControl manifoldHeaderPipe3;
        private SemiEquip.UI.WinForms.Controls.PipeControl manifoldElbow;
        private SemiEquip.UI.WinForms.Controls.PipeControl manifoldBranchPipe1;
        private SemiEquip.UI.WinForms.Controls.ValveControl manifoldBranchValve1;
        private SemiEquip.UI.WinForms.Controls.PipeControl manifoldOutletPipe1;
        private System.Windows.Forms.Label manifoldOutletLabel1;
        private SemiEquip.UI.WinForms.Controls.PipeControl manifoldBranchPipe2;
        private SemiEquip.UI.WinForms.Controls.ValveControl manifoldBranchValve2;
        private SemiEquip.UI.WinForms.Controls.PipeControl manifoldOutletPipe2;
        private System.Windows.Forms.Label manifoldOutletLabel2;
        private SemiEquip.UI.WinForms.Controls.PipeControl manifoldBranchPipe3;
        private SemiEquip.UI.WinForms.Controls.ValveControl manifoldBranchValve3;
        private SemiEquip.UI.WinForms.Controls.PipeControl manifoldOutletPipe3;
        private System.Windows.Forms.Label manifoldOutletLabel3;
        private System.Windows.Forms.Label bypassTitle;
        private SemiEquip.UI.WinForms.Controls.PipeControl bypassSupplyPipe;
        private SemiEquip.UI.WinForms.Controls.PipeControl bypassInletTee;
        private SemiEquip.UI.WinForms.Controls.PipeControl bypassMainPipe1;
        private SemiEquip.UI.WinForms.Controls.ValveControl bypassMainValve;
        private SemiEquip.UI.WinForms.Controls.PipeControl bypassMainPipe2;
        private System.Windows.Forms.Label bypassFilter;
        private SemiEquip.UI.WinForms.Controls.PipeControl bypassMainPipe3;
        private SemiEquip.UI.WinForms.Controls.PipeControl bypassRiserPipe;
        private SemiEquip.UI.WinForms.Controls.PipeControl bypassInletElbow;
        private SemiEquip.UI.WinForms.Controls.PipeControl bypassPipe1;
        private SemiEquip.UI.WinForms.Controls.ValveControl bypassValve;
        private SemiEquip.UI.WinForms.Controls.PipeControl bypassPipe2;
        private SemiEquip.UI.WinForms.Controls.PipeControl bypassOutletElbow;
        private SemiEquip.UI.WinForms.Controls.PipeControl bypassDropPipe;
        private SemiEquip.UI.WinForms.Controls.PipeControl bypassOutletTee;
        private SemiEquip.UI.WinForms.Controls.PipeControl bypassOutletPipe;
        private System.Windows.Forms.Label selectTitle;
        private System.Windows.Forms.Label selectLabel1;
        private SemiEquip.UI.WinForms.Controls.PipeControl selectSupplyPipe1;
        private SemiEquip.UI.WinForms.Controls.ValveControl selectValve1;
        private SemiEquip.UI.WinForms.Controls.PipeControl selectBranchPipe1;
        private System.Windows.Forms.Label selectLabel2;
        private SemiEquip.UI.WinForms.Controls.PipeControl selectSupplyPipe2;
        private SemiEquip.UI.WinForms.Controls.ValveControl selectValve2;
        private SemiEquip.UI.WinForms.Controls.PipeControl selectBranchPipe2;
        private System.Windows.Forms.Label selectLabel3;
        private SemiEquip.UI.WinForms.Controls.PipeControl selectSupplyPipe3;
        private SemiEquip.UI.WinForms.Controls.ValveControl selectValve3;
        private SemiEquip.UI.WinForms.Controls.PipeControl selectBranchPipe3;
        private SemiEquip.UI.WinForms.Controls.PipeControl selectCollector1;
        private SemiEquip.UI.WinForms.Controls.PipeControl selectCollectorPipe1;
        private SemiEquip.UI.WinForms.Controls.PipeControl selectCollector2;
        private SemiEquip.UI.WinForms.Controls.PipeControl selectCollectorPipe2;
        private SemiEquip.UI.WinForms.Controls.PipeControl selectCollector3;
        private SemiEquip.UI.WinForms.Controls.PipeControl selectOutletPipe1;
        private SemiEquip.UI.WinForms.Controls.PipeControl selectOutletElbow;
        private SemiEquip.UI.WinForms.Controls.PipeControl selectOutletPipe2;
        private System.Windows.Forms.Label selectOutletLabel;
        private System.Windows.Forms.Label switchTitle;
        private System.Windows.Forms.Label switchSupplyLabel;
        private SemiEquip.UI.WinForms.Controls.PipeControl switchSupplyPipe;
        private SemiEquip.UI.WinForms.Controls.ValveControl switchValve;
        private SemiEquip.UI.WinForms.Controls.PipeControl switchUpperPipe;
        private SemiEquip.UI.WinForms.Controls.PipeControl switchUpperElbow;
        private SemiEquip.UI.WinForms.Controls.PipeControl switchTankAPipe;
        private System.Windows.Forms.Label switchTankA;
        private SemiEquip.UI.WinForms.Controls.PipeControl switchLowerPipe;
        private SemiEquip.UI.WinForms.Controls.PipeControl switchLowerElbow;
        private SemiEquip.UI.WinForms.Controls.PipeControl switchTankBPipe;
        private System.Windows.Forms.Label switchTankB;
        private System.Windows.Forms.Label drainTitle;
        private System.Windows.Forms.Label drainSourceLabel1;
        private SemiEquip.UI.WinForms.Controls.PipeControl drainSourcePipe1;
        private SemiEquip.UI.WinForms.Controls.ValveControl drainValve1;
        private SemiEquip.UI.WinForms.Controls.PipeControl drainDropPipe1;
        private System.Windows.Forms.Label drainSourceLabel2;
        private SemiEquip.UI.WinForms.Controls.PipeControl drainSourcePipe2;
        private SemiEquip.UI.WinForms.Controls.ValveControl drainValve2;
        private SemiEquip.UI.WinForms.Controls.PipeControl drainDropPipe2;
        private System.Windows.Forms.Label drainSourceLabel3;
        private SemiEquip.UI.WinForms.Controls.PipeControl drainSourcePipe3;
        private SemiEquip.UI.WinForms.Controls.ValveControl drainValve3;
        private SemiEquip.UI.WinForms.Controls.PipeControl drainDropPipe3;
        private SemiEquip.UI.WinForms.Controls.PipeControl drainHeaderElbow;
        private SemiEquip.UI.WinForms.Controls.PipeControl drainHeaderPipe1;
        private SemiEquip.UI.WinForms.Controls.PipeControl drainTee1;
        private SemiEquip.UI.WinForms.Controls.PipeControl drainHeaderPipe2;
        private SemiEquip.UI.WinForms.Controls.PipeControl drainTee2;
        private SemiEquip.UI.WinForms.Controls.PipeControl drainHeaderPipe3;
        private System.Windows.Forms.Label drainOutletLabel;
        private System.Windows.Forms.Label crossTitle;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossRow1Pipe1;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossRow1Crossover1;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossRow1Pipe2;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossRow1Crossover2;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossRow1Pipe3;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossRow1Crossover3;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossRow1Pipe4;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossRow2Pipe1;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossRow2Crossover1;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossRow2Pipe2;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossRow2Crossover2;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossRow2Pipe3;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossRow2Crossover3;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossRow2Pipe4;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossColumn1Pipe1;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossColumn1Pipe2;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossColumn1Pipe3;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossColumn2Pipe1;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossColumn2Pipe2;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossColumn2Pipe3;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossColumn3Pipe1;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossColumn3Pipe2;
        private SemiEquip.UI.WinForms.Controls.PipeControl crossColumn3Pipe3;
        private System.Windows.Forms.Label loopTitle;
        private System.Windows.Forms.Label loopTank;
        private SemiEquip.UI.WinForms.Controls.PipeControl loopPipe1;
        private SemiEquip.UI.WinForms.Controls.PipeControl loopElbow1;
        private SemiEquip.UI.WinForms.Controls.PipeControl loopPipe2;
        private System.Windows.Forms.Label loopHeater;
        private SemiEquip.UI.WinForms.Controls.PipeControl loopPipe3;
        private SemiEquip.UI.WinForms.Controls.PipeControl loopElbow2;
        private SemiEquip.UI.WinForms.Controls.PipeControl loopPipe4;
        private System.Windows.Forms.Label loopPump;
        private SemiEquip.UI.WinForms.Controls.PipeControl loopPipe5;
        private SemiEquip.UI.WinForms.Controls.ValveControl loopValve;
        private SemiEquip.UI.WinForms.Controls.PipeControl loopPipe6;
        private SemiEquip.UI.WinForms.Controls.PipeControl loopElbow3;
        private SemiEquip.UI.WinForms.Controls.PipeControl loopPipe7;
        private System.Windows.Forms.Label loopFilter;
        private SemiEquip.UI.WinForms.Controls.PipeControl loopPipe8;
        private SemiEquip.UI.WinForms.Controls.PipeControl loopElbow4;
        private SemiEquip.UI.WinForms.Controls.PipeControl loopPipe9;
        private System.Windows.Forms.Label styleTitle;
        private System.Windows.Forms.Label styleDashLabel;
        private System.Windows.Forms.Label styleArrowLabel;
        private System.Windows.Forms.Label styleWidthLabel6;
        private SemiEquip.UI.WinForms.Controls.PipeControl styleDashPipe6;
        private SemiEquip.UI.WinForms.Controls.PipeControl styleArrowPipe6;
        private System.Windows.Forms.Label styleWidthLabel8;
        private SemiEquip.UI.WinForms.Controls.PipeControl styleDashPipe8;
        private SemiEquip.UI.WinForms.Controls.PipeControl styleArrowPipe8;
        private System.Windows.Forms.Label styleWidthLabel12;
        private SemiEquip.UI.WinForms.Controls.PipeControl styleDashPipe12;
        private SemiEquip.UI.WinForms.Controls.PipeControl styleArrowPipe12;
        private System.Windows.Forms.Label styleWidthLabel16;
        private SemiEquip.UI.WinForms.Controls.PipeControl styleDashPipe16;
        private SemiEquip.UI.WinForms.Controls.PipeControl styleArrowPipe16;
        private System.Windows.Forms.Label styleWidthLabel20;
        private SemiEquip.UI.WinForms.Controls.PipeControl styleDashPipe20;
        private SemiEquip.UI.WinForms.Controls.PipeControl styleArrowPipe20;
        private System.Windows.Forms.Label styleWidthLabel24;
        private SemiEquip.UI.WinForms.Controls.PipeControl styleDashPipe24;
        private SemiEquip.UI.WinForms.Controls.PipeControl styleArrowPipe24;
        private System.Windows.Forms.Label tankTitle;
        private System.Windows.Forms.Label tankSupplyLabel;
        private System.Windows.Forms.Label tankDrainLabel;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankSupplyPipe1;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankDrainPipe4;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankSupplyTee1;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankSupplyPipe2;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankDrainPipe1;
        private SemiEquip.UI.WinForms.Controls.ValveControl tankSupplyValve1;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankInletPipe1;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankOutletPipe1;
        private SemiEquip.UI.WinForms.Controls.ValveControl tankDrainValve1;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankDrainElbow;
        private SemiEquip.UI.WinForms.Controls.BathLineControl tankBath1;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankSupplyTee2;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankSupplyPipe3;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankDrainPipe2;
        private SemiEquip.UI.WinForms.Controls.ValveControl tankSupplyValve2;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankInletPipe2;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankOutletPipe2;
        private SemiEquip.UI.WinForms.Controls.ValveControl tankDrainValve2;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankDrainTee2;
        private SemiEquip.UI.WinForms.Controls.BathLineControl tankBath2;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankSupplyTee3;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankSupplyPipe4;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankDrainPipe3;
        private SemiEquip.UI.WinForms.Controls.ValveControl tankSupplyValve3;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankInletPipe3;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankOutletPipe3;
        private SemiEquip.UI.WinForms.Controls.ValveControl tankDrainValve3;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankDrainTee3;
        private SemiEquip.UI.WinForms.Controls.BathLineControl tankBath3;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankSupplyElbow;
        private SemiEquip.UI.WinForms.Controls.ValveControl tankSupplyValve4;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankInletPipe4;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankOutletPipe4;
        private SemiEquip.UI.WinForms.Controls.ValveControl tankDrainValve4;
        private SemiEquip.UI.WinForms.Controls.PipeControl tankDrainTee4;
        private SemiEquip.UI.WinForms.Controls.BathLineControl tankBath4;
    }
}
