using System;
using System.Drawing;
using System.Windows.Forms;

namespace Transformer
{
    /// <summary>
    /// Countdown label control converted from VB StopWatch class.
    /// Must be added to a form's Controls collection to display on UI.
    /// Call Running = true to start; IsCompleted becomes true when countdown reaches zero.
    /// </summary>
    public class StopWatch : Label
    {
        private DateTime _startTime;
        private int _seconds = 59;
        private bool _isCompleted;
        private readonly System.Windows.Forms.Timer _timer = new System.Windows.Forms.Timer { Interval = 100 };

        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Action<string, double> OnTick { get; set; }

        public string CurrentTest { get; set; } = string.Empty;

        /// <summary>Set time in seconds. If 60 is passed, stores 59 (matches VB logic).</summary>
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

        /// <summary>Start or stop the countdown.</summary>
        public bool Running
        {
            get => _timer.Enabled;
            set
            {
                if (value)
                {
                    _startTime    = DateTime.Now;
                    _isCompleted  = false;          // reset on every new start
                    ApplyStyle();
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
            ApplyStyle();
        }

        private void ApplyStyle()
        {
            Font      = new Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            ForeColor = Color.White;
            BackColor = Color.FromArgb(37, 99, 235);   // blue background
            TextAlign = ContentAlignment.MiddleCenter;
            AutoSize  = false;
            if (Width  < 160) Width  = 160;
            if (Height < 50)  Height = 50;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            // Use TotalSeconds so countdown is accurate beyond 59s
            double elapsed   = (DateTime.Now - _startTime).TotalSeconds;
            double remaining = _seconds - elapsed;

            if (remaining <= 0)
            {
                remaining    = 0;
                _isCompleted = true;
                _timer.Stop();
            }

            int remSec  = (int)remaining;
            int remMs   = (int)((remaining - remSec) * 1000);
            string display = $"00:{remSec:D2}:{remMs:D3}";

            // Notify host form
            OnTick?.Invoke(CurrentTest, remaining);

            // Update UI on correct thread
            if (IsHandleCreated)
            {
                if (InvokeRequired)
                    BeginInvoke(new Action(() => { Text = display; Refresh(); }));
                else
                { Text = display; Refresh(); }
            }
        }
    }
}
