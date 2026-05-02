using System;
using System.Windows.Forms;

namespace Transformer
{
    /// <summary>
    /// Countdown label control converted from VB StopWatch class.
    /// Displays remaining time as "00:ss:ms" and fires a callback each tick
    /// so the host form can update test-specific fields (IOVTTestTime, HVTestTime).
    /// </summary>
    public class StopWatch : Label
    {
        private DateTime _startTime;
        private int _seconds = 59;
        private bool _isCompleted;
        private readonly System.Windows.Forms.Timer _timer = new System.Windows.Forms.Timer { Interval = 1000 };

        /// <summary>
        /// Optional callback invoked on every tick.
        /// Parameter is the current test key (e.g. "a8" or "a9").
        /// </summary>
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Action<string, double> OnTick { get; set; }

        /// <summary>
        /// Current test key — set by the host form (maps to VB CurrentTest1).
        /// </summary>
        public string CurrentTest { get; set; } = string.Empty;

        /// <summary>
        /// Set time in seconds. If 60 is passed, stores 59 (matches VB logic).
        /// </summary>
        public int SetTime
        {
            get => _seconds;
            set => _seconds = value == 60 ? 59 : value;
        }

        public bool IsCompleted
        {
            get => _isCompleted;
            set => _isCompleted = value;
        }

        public DateTime Value
        {
            get => _startTime;
            set => _startTime = value;
        }

        /// <summary>
        /// Gets or sets whether the countdown is running (maps to VB Start property).
        /// </summary>
        public bool Running
        {
            get => _timer.Enabled;
            set
            {
                if (value)
                {
                    _startTime = DateTime.Now;
                    _timer.Start();
                }
                else
                {
                    _timer.Stop();
                }
            }
        }

        public StopWatch()
        {
            _timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            TimeSpan elapsed = DateTime.Now.Subtract(_startTime);
            int remaining = _seconds - elapsed.Seconds;

            if (remaining <= 0)
            {
                remaining = 0;
                _isCompleted = true;
            }

            // Notify host form so it can update IOVTTestTime / HVTestTime
            OnTick?.Invoke(CurrentTest, remaining);

            string display = $"00:{remaining:D2}:{elapsed.Milliseconds}";
            if (InvokeRequired)
                BeginInvoke(() => Text = display);
            else
                Text = display;
        }
    }
}
