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
    public partial class FrmLVMessgaeBox : MaterialSkin.Controls.MaterialForm
    {
        public FrmLVMessgaeBox()
        {
            InitializeComponent();
        }

        private void FrmLVMessgaeBox_Load(object sender, EventArgs e)
        {
            try
            {
                // C# uses lowercase 'false'
                if (GlobalState.RTDMsgDisplay == false)
                {
                    // MDIBulk must be accessible; usually passed or accessed via a static reference
                    //this.MdiParent = MDIBulk;
                    this.WindowState = FormWindowState.Normal;
                }
                else
                {
                    this.WindowState = FormWindowState.Normal;
                }
            }
            catch (Exception ex)
            {
                // Added by Rohini on 18-4-2019
                //Module1.WriteLog(ex, "frmlvMessageBox");
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {

            try
            {
                // C# uses == for string comparison
                if (lblMessage.Text == "Please Remove The RTD.")
                {
                    // Added on 8-Mar-2021
                    btnReset.Name = "Ok";
                    GlobalState.RTDMsgDisplayMsg = 1;
                    GlobalState.RTDMsgDisplay = true;
                    lblMessage.Text = "Make sure about RTD is not connected on TUT.";
                }
                else if (lblMessage.Text == "Make sure about RTD is not connected on TUT.")
                {
                    // Added on 8-Mar-2021
                    btnReset.Name = "Ok";
                    GlobalState.RTDMsgDisplayMsg = 2;
                    lblMessage.Text = "";
                    GlobalState.RTDMsgDisplay = false;
                    this.Close();
                }
                else
                {
                    GlobalState.RTDMsgDisplay = false;
                    GlobalState.RTDMsgDisplayMsg = 0;

                    if (btnReset.Name == "Reset")
                    {
                        // Fetch IP and initialize PLC
                        string plcIp = UtilityClass.GetConfig("PlcIP");
                        PLCEthernetReadWrite plc = new PLCEthernetReadWrite(plcIp);

                        // Writing 0 to the reset register
                        plc.writeword("40003", 0);

                        plc.modcom.TCPClose();
                        plc = null;
                    }
                    else
                    {
                        // FrmBulkMain.Enabled = true;
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                // Added by Rohini on 18-4-2019
                // Module1.WriteLog(ex, "frmlvMessageBox");
            }
        }
    }
}
