using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SemiEquip.UI.WinForms.Controls;

namespace SemiEquip.UI.WinForms.Demo.DemoPages
{
    internal sealed partial class PipeLayoutDemoPage : UserControl
    {
        public PipeLayoutDemoPage()
        {
            InitializeComponent();
            WireEvents();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            selectValve1.IsOn = true;
            drainValve1.IsOn = true;
            drainValve3.IsOn = true;
            manifoldBranchValve1.IsOn = true;
            manifoldBranchValve3.IsOn = true;
            tankDrainValve2.IsOn = true;
            UpdateAllScenes();
        }

        private void WireEvents()
        {
            foreach (Control control in Controls)
            {
                ValveControl valve = control as ValveControl;
                if (valve != null)
                {
                    valve.ValveClick += OnValveClick;
                }
            }
        }

        // 实际设备中点击只发送请求，IsOn 由 PLC 回写；此处直接模拟回写结果。
        private void OnValveClick(object sender, EventArgs e)
        {
            ValveControl valve = (ValveControl)sender;
            bool isOn = !valve.IsOn;
            if (isOn && (valve == selectValve1 || valve == selectValve2 || valve == selectValve3))
            {
                // 药液切换示例的互锁：打开一路前先关闭其他两路。
                selectValve1.IsOn = false;
                selectValve2.IsOn = false;
                selectValve3.IsOn = false;
            }

            valve.IsOn = isOn;
            UpdateAllScenes();
        }

        private void UpdateAllScenes()
        {
            UpdateManifold();
            UpdateBypass();
            UpdateChemicalSelection();
            UpdateThreeWaySwitch();
            UpdateDrainHeader();
            UpdateLoop();
            UpdateTanks();
        }

        private void UpdateManifold()
        {
            bool supplied = manifoldMainValve.IsOn;
            bool flow1 = supplied && manifoldBranchValve1.IsOn;
            bool flow2 = supplied && manifoldBranchValve2.IsOn;
            bool flow3 = supplied && manifoldBranchValve3.IsOn;
            bool any = flow1 || flow2 || flow3;

            SetState(true, any, manifoldSupplyPipe);
            manifoldMainValve.IsFlowing = any;
            SetState(supplied, any, manifoldHeaderPipe1, manifoldTee1);
            SetState(supplied, flow2 || flow3, manifoldHeaderPipe2, manifoldTee2);
            SetState(supplied, flow3, manifoldHeaderPipe3, manifoldElbow);
            SetBranch(supplied, flow1, manifoldBranchPipe1, manifoldBranchValve1, manifoldOutletPipe1);
            SetBranch(supplied, flow2, manifoldBranchPipe2, manifoldBranchValve2, manifoldOutletPipe2);
            SetBranch(supplied, flow3, manifoldBranchPipe3, manifoldBranchValve3, manifoldOutletPipe3);
        }

        private void UpdateBypass()
        {
            bool main = bypassMainValve.IsOn;
            bool bypass = bypassValve.IsOn;
            bool any = main || bypass;

            SetState(true, any, bypassSupplyPipe, bypassInletTee);
            SetState(true, main, bypassMainPipe1);
            SetState(main, main, bypassMainPipe2, bypassMainPipe3);
            SetState(true, bypass, bypassRiserPipe, bypassInletElbow, bypassPipe1);
            SetState(bypass, bypass, bypassPipe2, bypassOutletElbow, bypassDropPipe);
            bypassOutletTee.FlowInlet = main ? PipeSide.Left : PipeSide.Top;
            SetState(any, any, bypassOutletTee, bypassOutletPipe);
        }

        private void UpdateChemicalSelection()
        {
            bool first = selectValve1.IsOn;
            bool second = selectValve2.IsOn;
            bool third = selectValve3.IsOn;
            bool any = first || second || third;
            SetState(true, first, selectSupplyPipe1);
            SetState(true, second, selectSupplyPipe2);
            SetState(true, third, selectSupplyPipe3);
            SetState(first, first, selectBranchPipe1);
            SetState(second, second, selectBranchPipe2);
            SetState(third, third, selectBranchPipe3);

            // 共用管显示当前药液的颜色。
            Color color = first ? selectValve1.MediumColor : second ? selectValve2.MediumColor : selectValve3.MediumColor;
            PipeControl[] shared =
            {
                selectCollector1,
                selectCollectorPipe1,
                selectCollector2,
                selectCollectorPipe2,
                selectCollector3,
                selectOutletPipe1,
                selectOutletElbow,
                selectOutletPipe2
            };
            foreach (PipeControl pipe in shared)
            {
                pipe.MediumColor = color;
            }

            selectCollector2.FlowInlet = second ? PipeSide.Left : PipeSide.Top;
            selectCollector3.FlowInlet = third ? PipeSide.Left : PipeSide.Top;
            SetState(first, first, selectCollector1, selectCollectorPipe1);
            SetState(first || second, first || second, selectCollector2, selectCollectorPipe2);
            SetState(any, any, selectCollector3, selectOutletPipe1, selectOutletElbow, selectOutletPipe2);
        }

        private void UpdateThreeWaySwitch()
        {
            bool toTankB = switchValve.IsOn;
            SetState(!toTankB, !toTankB, switchUpperPipe, switchUpperElbow, switchTankAPipe);
            SetState(toTankB, toTankB, switchLowerPipe, switchLowerElbow, switchTankBPipe);
        }

        private void UpdateDrainHeader()
        {
            bool first = drainValve1.IsOn;
            bool second = drainValve2.IsOn;
            bool third = drainValve3.IsOn;
            SetState(true, first, drainSourcePipe1);
            SetState(true, second, drainSourcePipe2);
            SetState(true, third, drainSourcePipe3);
            SetState(first, first, drainDropPipe1, drainHeaderElbow, drainHeaderPipe1);
            SetState(second, second, drainDropPipe2);
            SetState(third, third, drainDropPipe3);

            // 汇流三通只有一个流入口：上游有流动时取上游，否则取本支路。
            drainTee1.FlowInlet = first ? PipeSide.Left : PipeSide.Top;
            drainTee2.FlowInlet = first || second ? PipeSide.Left : PipeSide.Top;
            SetState(first || second, first || second, drainTee1, drainHeaderPipe2);
            bool any = first || second || third;
            SetState(any, any, drainTee2, drainHeaderPipe3);
        }

        private void UpdateLoop()
        {
            bool running = loopValve.IsOn;
            SetState(true, running, loopPipe1, loopElbow1, loopPipe2, loopPipe3, loopElbow2, loopPipe4, loopPipe5);
            SetState(running, running, loopPipe6, loopElbow3, loopPipe7, loopPipe8, loopElbow4, loopPipe9);
        }

        private void UpdateTanks()
        {
            bool supply1 = tankSupplyValve1.IsOn;
            bool supply2 = tankSupplyValve2.IsOn;
            bool supply3 = tankSupplyValve3.IsOn;
            bool supply4 = tankSupplyValve4.IsOn;
            SetState(true, supply1 || supply2 || supply3 || supply4, tankSupplyPipe1, tankSupplyTee1);
            SetState(true, supply2 || supply3 || supply4, tankSupplyPipe2, tankSupplyTee2);
            SetState(true, supply3 || supply4, tankSupplyPipe3, tankSupplyTee3);
            SetState(true, supply4, tankSupplyPipe4, tankSupplyElbow);
            SetState(supply1, supply1, tankInletPipe1);
            SetState(supply2, supply2, tankInletPipe2);
            SetState(supply3, supply3, tankInletPipe3);
            SetState(supply4, supply4, tankInletPipe4);

            bool drain1 = tankDrainValve1.IsOn;
            bool drain2 = tankDrainValve2.IsOn;
            bool drain3 = tankDrainValve3.IsOn;
            bool drain4 = tankDrainValve4.IsOn;
            SetState(true, drain1, tankOutletPipe1);
            SetState(true, drain2, tankOutletPipe2);
            SetState(true, drain3, tankOutletPipe3);
            SetState(true, drain4, tankOutletPipe4);

            bool header1 = drain1;
            bool header2 = header1 || drain2;
            bool header3 = header2 || drain3;
            bool header4 = header3 || drain4;
            tankDrainTee2.FlowInlet = header1 ? PipeSide.Left : PipeSide.Top;
            tankDrainTee3.FlowInlet = header2 ? PipeSide.Left : PipeSide.Top;
            tankDrainTee4.FlowInlet = header3 ? PipeSide.Left : PipeSide.Top;
            SetState(header1, header1, tankDrainElbow, tankDrainPipe1);
            SetState(header2, header2, tankDrainTee2, tankDrainPipe2);
            SetState(header3, header3, tankDrainTee3, tankDrainPipe3);
            SetState(header4, header4, tankDrainTee4, tankDrainPipe4);
        }

        private static void SetBranch(bool supplied, bool flowing, PipeControl upstream, ValveControl valve, PipeControl downstream)
        {
            SetState(supplied, flowing, upstream);
            valve.HasMedium = supplied;
            valve.IsFlowing = supplied;
            SetState(flowing, flowing, downstream);
        }

        private static void SetState(bool hasMedium, bool isFlowing, params PipeControl[] pipes)
        {
            foreach (PipeControl pipe in pipes)
            {
                pipe.HasMedium = hasMedium;
                pipe.IsFlowing = isFlowing;
            }
        }
    }
}
