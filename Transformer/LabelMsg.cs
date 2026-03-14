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
            switch (Cnt)
            {
                case 0:
                    this.Text = Msg;
                    break;
                case 1:
                    this.Text = Msg + " . ";
                    break;
                case 2:
                    this.Text = Msg + " .  . ";
                    break;
                case 3:
                    this.Text = Msg + " .  .  . ";
                    break;
                case 4:
                    this.Text = Msg + " .  .  .  . ";
                    break;
                default:
                    Cnt = 0;
                    return;
            }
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
