using System;
using System.Drawing;
using System.Windows.Forms;
using SemiEquip.UI.WinForms.Controls;

namespace SemiEquip.UI.WinForms.Demo.DemoPages
{
    internal sealed partial class PipeValveDemoPage : UserControl
    {
        public PipeValveDemoPage()
        {
            InitializeComponent();
            WireEvents();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
            {
                return;
            }

            flowStyle.SelectedIndex = (int)PipeFlowStyle.Dash;
            UpdateSceneFlow();
        }

        private void WireEvents()
        {
            diwValve.ValveClick += OnSceneValveClick;
            chemicalValve.ValveClick += OnSceneValveClick;
            nitrogenValve.ValveClick += OnSceneValveClick;
            outletValve.ValveClick += OnSceneValveClick;
            twoWayOnPartValve.ValveClick += OnPartValveClick;
            twoWayVerticalPartValve.ValveClick += OnPartValveClick;
            threeWayBottomPartValve.ValveClick += OnPartValveClick;
            threeWayTopPartValve.ValveClick += OnPartValveClick;
            threeWaySidePartValve.ValveClick += OnPartValveClick;
            fixedPartValve.ValveClick += OnPartValveClick;
            flowStyle.SelectedIndexChanged += OnFlowStyleChanged;
            flowSpeed.ValueChanged += OnFlowSpeedChanged;
            pipeWidth.ValueChanged += OnPipeWidthChanged;
            outlineColorButton.Click += OnOutlineColorClick;
            onColorButton.Click += OnOnColorClick;
            offColorButton.Click += OnOffColorClick;
        }

        // 实际设备中点击只发送请求，IsOn 由 PLC 回写；此处直接模拟回写结果。
        private void OnSceneValveClick(object sender, EventArgs e)
        {
            ValveControl valve = (ValveControl)sender;
            valve.IsOn = !valve.IsOn;
            UpdateSceneFlow();
        }

        private void OnPartValveClick(object sender, EventArgs e)
        {
            ValveControl valve = (ValveControl)sender;
            valve.IsOn = !valve.IsOn;
        }

        private void UpdateSceneFlow()
        {
            bool diwOn = diwValve.IsOn;
            diwSupplyPipe.IsFlowing = diwOn;
            SetFlow(diwOn, diwFeedPipe, diwElbowPipe, diwInletPipe);

            bool chemicalOn = chemicalValve.IsOn;
            chemicalSupplyPipe.IsFlowing = chemicalOn;
            SetFlow(chemicalOn, chemicalFeedPipe, chemicalElbowPipe, chemicalInletPipe);

            bool nitrogenOn = nitrogenValve.IsOn;
            nitrogenSupplyPipe.IsFlowing = nitrogenOn;
            nitrogenMiddlePipe.IsFlowing = nitrogenOn;
            returnCrossoverPipe.IsFlowing = nitrogenOn;
            SetFlow(nitrogenOn, nitrogenInletPipe);

            // V-03：OFF 循环回流，ON 排液。
            bool draining = outletValve.IsOn;
            SetFlow(draining, drainPipe, drainElbowPipe, drainOutletPipe);
            SetFlow(
                !draining,
                returnBottomPipe,
                returnBottomElbowPipe,
                returnLowerPipe,
                returnUpperPipe,
                returnTopElbowPipe,
                returnInletPipe);
            returnCrossoverPipe.CrossHasMedium = !draining;
            returnCrossoverPipe.CrossIsFlowing = !draining;
        }

        private static void SetFlow(bool active, params PipeControl[] pipes)
        {
            foreach (PipeControl pipe in pipes)
            {
                pipe.HasMedium = active;
                pipe.IsFlowing = active;
            }
        }

        private void OnFlowStyleChanged(object sender, EventArgs e)
        {
            PipeFlowStyle style = (PipeFlowStyle)flowStyle.SelectedIndex;
            ForEachExample(
                delegate (PipeControl pipe) { pipe.FlowStyle = style; },
                delegate (ValveControl valve) { valve.FlowStyle = style; });
        }

        private void OnFlowSpeedChanged(object sender, EventArgs e)
        {
            int speed = (int)flowSpeed.Value;
            ForEachExample(
                delegate (PipeControl pipe) { pipe.FlowSpeed = speed; },
                delegate (ValveControl valve) { valve.FlowSpeed = speed; });
        }

        private void OnPipeWidthChanged(object sender, EventArgs e)
        {
            int width = (int)pipeWidth.Value;
            ForEachExample(
                delegate (PipeControl pipe) { pipe.PipeWidth = width; },
                delegate (ValveControl valve) { valve.PipeWidth = width; });
        }

        private void OnOutlineColorClick(object sender, EventArgs e)
        {
            Color color = diwSupplyPipe.OutlineColor;
            if (SelectColor(ref color))
            {
                ForEachExample(
                    delegate (PipeControl pipe) { pipe.OutlineColor = color; },
                    delegate (ValveControl valve) { valve.OutlineColor = color; });
            }
        }

        private void OnOnColorClick(object sender, EventArgs e)
        {
            Color color = diwValve.OnColor;
            if (SelectColor(ref color))
            {
                ForEachExample(null, delegate (ValveControl valve) { valve.OnColor = color; });
            }
        }

        private void OnOffColorClick(object sender, EventArgs e)
        {
            Color color = diwValve.OffColor;
            if (SelectColor(ref color))
            {
                ForEachExample(null, delegate (ValveControl valve) { valve.OffColor = color; });
            }
        }

        private bool SelectColor(ref Color color)
        {
            using (ColorDialog dialog = new ColorDialog())
            {
                dialog.Color = color;
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return false;
                }

                color = dialog.Color;
                return true;
            }
        }

        private void ForEachExample(Action<PipeControl> pipeAction, Action<ValveControl> valveAction)
        {
            foreach (Control control in Controls)
            {
                PipeControl pipe = control as PipeControl;
                if (pipe != null && pipeAction != null)
                {
                    pipeAction(pipe);
                }

                ValveControl valve = control as ValveControl;
                if (valve != null)
                {
                    valveAction(valve);
                }
            }
        }
    }
}
