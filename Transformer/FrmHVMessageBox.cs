using Communication;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Transformer.Utility;

namespace Transformer
{
    public partial class FrmHVMessageBox : MaterialSkin.Controls.MaterialForm
    {
        public FrmHVMessageBox()
        {
            InitializeComponent();
        }

        private void materialButton1_Click(object sender, EventArgs e)
        {
            try
            {
                if (materialButton1.Text == "Reset")
                {
                    string plcIp = UtilityClass.GetConfig("PlcIP");
                    var plc = new PLCEthernetReadWrite(plcIp, "502");
                    if (GlobalState.hvmsgtrue)
                    {
                        plc.writeword("40007", 1);
                        GlobalState.hvmsgtrue = false;
                    }
                    else if (GlobalState._HVTrip)
                    {
                        plc.writeword("40010", 2);
                        System.Threading.Thread.Sleep(750);
                        plc.writeword("40010", 0);
                        plc.writeword("40009", 32);
                        System.Threading.Thread.Sleep(500);
                        plc.writeword("40009", 0);
                        GlobalState._HVTrip = false;
                    }
                    else if (GlobalState._LVTrip)
                    {
                        plc.writeword("40010", 2);
                        System.Threading.Thread.Sleep(750);
                        plc.writeword("40010", 0);
                        plc.writeword("40009", 32);
                        System.Threading.Thread.Sleep(500);
                        plc.writeword("40009", 0);
                        GlobalState._LVTrip = false;
                    }
                    else if (GlobalState._lltrip)
                    {
                        plc.writeword("40010", 2);
                        System.Threading.Thread.Sleep(750);
                        plc.writeword("40010", 0);
                        plc.writeword("40009", 32);
                        System.Threading.Thread.Sleep(500);
                        plc.writeword("40009", 0);
                        GlobalState._lltrip = false;
                    }
                    else if (GlobalState._nlltrip)
                    {
                        plc.writeword("40010", 0);
                        GlobalState._nlltrip = false;
                    }
                    else if (GlobalState._indvoltrip_cur)
                    {
                        plc.writeword("40010", 0);
                        GlobalState._indvoltrip_cur = false;
                    }
                    else if (GlobalState._indvoltrip_vol)
                    {
                        plc.writeword("40010", 0);
                        GlobalState._indvoltrip_vol = false;
                    }

                    plc.modcom.TCPClose();
                    plc = null;
                    this.Close();
                }
                else
                {
                    this.Close();
                }
            }
            catch (Exception ex) // Added BY Rohini on 18-4-2019
            {
                // MsgBox(ex.Message);
                //Module1.WriteLog(ex, "FrmHVMessageBox"); // Added by Rohini on 18-4-2019
            }

        }

        private void FrmHVMessageBox_Load(object sender, EventArgs e)
        {
            try
            {
                // Me.MdiParent = MDIBulk
                this.Location = new Point(850, 300);
                string plcIp = UtilityClass.GetConfig("PlcIP");
                var plc = new PLCEthernetReadWrite(plcIp, "502");
                plc.writeword("40004", 0);
                plc.writeword("40005", 0);

                if (GlobalState._indvoltrip_cur)
                {
                    Label1.Text = "Over Current Trip";
                }
                else if (GlobalState._indvoltrip_vol)
                {
                    Label1.Text = "Over Voltage Trip";
                }
                else if (GlobalState._nlltrip) { }
                else if (GlobalState._lltrip) { }
                else if (GlobalState._HVTrip) { }
                else if (GlobalState._LVTrip) { }
                else if (GlobalState.hvmsgtrue)
                {
                    Label1.Text = "Contactor No." + plc.ReadWord("400052") + " is faulty";
                }

                // NOTE: _lltrip is deliberately NOT cleared here. Clearing it on Load ran
                // before the user pressed Reset, so the _lltrip branch in the Reset handler
                // could never match and its PLC reset writes (40010/40009) never reached the
                // PLC. The flag is now cleared by the Reset handler, like every other trip.
                plc.modcom.TCPClose();
                plc = null;
            }
            catch (Exception ex) // Added BY Rohini on 18-4-2019
            {
                //MsgBox(ex.Message);
               // Module1.WriteLog(ex, "FrmHVMessageBox"); // Added by Rohini on 18-4-2019
            }
        }

    }
}
