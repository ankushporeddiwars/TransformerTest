using System.Windows.Forms;

namespace Transformer
{
    public class LabelMsg : Label
    {
        private int Cnt = 1;
        private string _Msg;
        private System.Timers.Timer t = new System.Timers.Timer();

        public LabelMsg()
        {
            t.Elapsed += (s, e) => t_Tick(); // Corrected 'Tick' to 'Elapsed' for System.Timers.Timer  
        }

        public void t_Tick()
        {
            string msg = _Msg ?? string.Empty;
            string text = Cnt switch
            {
                0 => msg,
                1 => msg + " . ",
                2 => msg + " .  . ",
                3 => msg + " .  .  . ",
                4 => msg + " .  .  .  . ",
                _ => null
            };

            if (text == null) { Cnt = 0; return; }

            if (InvokeRequired)
                BeginInvoke(() => Text = text);
            else
                Text = text;

            Cnt++;
        }

        public int Interval
        {
            get { return (int)t.Interval; }
            set { t.Interval = value; }
        }

        public string Msg
        {
            get { return _Msg; }
            set { _Msg = value; }
        }

        public bool Start
        {
            get { return t.Enabled; }
            set { t.Enabled = value; }
        }
    }
}
