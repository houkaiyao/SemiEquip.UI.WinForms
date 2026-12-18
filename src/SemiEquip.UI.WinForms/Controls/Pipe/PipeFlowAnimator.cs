using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;

namespace SemiEquip.UI.WinForms.Controls
{
    /// <summary>
    /// 所有管路与阀件共用的流动动画调度：一个 UI 线程 Timer 定时重绘已登记的控件。
    /// </summary>
    /// <remarks>
    /// 只登记"可见、有介质且正在流动、流动样式不为 None"的控件；没有登记控件时 Timer 停止。
    /// 设计时控件不登记。所有控件使用同一时间基准，保证相邻管段的图案同步。
    /// </remarks>
    internal static class PipeFlowAnimator
    {
        internal const int IntervalMilliseconds = 30;

        private static readonly HashSet<Control> RegisteredControls = new HashSet<Control>();
        private static readonly Stopwatch Clock = Stopwatch.StartNew();
        private static Timer _timer;

        /// <summary>统一的动画时间基准（秒）。</summary>
        internal static double ElapsedSeconds
        {
            get { return Clock.Elapsed.TotalSeconds; }
        }

        internal static int RegisteredCount
        {
            get { return RegisteredControls.Count; }
        }

        internal static bool IsRunning
        {
            get { return _timer != null && _timer.Enabled; }
        }

        internal static bool IsRegistered(Control control)
        {
            return RegisteredControls.Contains(control);
        }

        internal static void Register(Control control)
        {
            if (!RegisteredControls.Add(control))
            {
                return;
            }

            if (_timer == null)
            {
                _timer = new Timer();
                _timer.Interval = IntervalMilliseconds;
                _timer.Tick += OnTimerTick;
            }

            if (!_timer.Enabled)
            {
                _timer.Start();
            }
        }

        internal static void Unregister(Control control)
        {
            if (RegisteredControls.Remove(control) && RegisteredControls.Count == 0 && _timer != null)
            {
                _timer.Stop();
            }
        }

        private static void OnTimerTick(object sender, EventArgs e)
        {
            Control[] controls = new Control[RegisteredControls.Count];
            RegisteredControls.CopyTo(controls);
            for (int index = 0; index < controls.Length; index++)
            {
                Control control = controls[index];
                if (control.IsDisposed)
                {
                    Unregister(control);
                    continue;
                }

                if (control.IsHandleCreated && control.Visible)
                {
                    control.Invalidate();
                }
            }
        }
    }
}
