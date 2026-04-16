namespace Transformer
{
    partial class TrippingSettingsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            pnlMain = new Panel();
            pnlSettingsDetails = new Panel();
            ChkAuto = new CheckBox();
            groupBox1 = new GroupBox();
            groupBox7 = new GroupBox();
            label18 = new Label();
            label28 = new Label();
            label22 = new Label();
            txthv_amp = new TextBox();
            label23 = new Label();
            txtlv_amp = new TextBox();
            groupBox10 = new GroupBox();
            label27 = new Label();
            label25 = new Label();
            label26 = new Label();
            label24 = new Label();
            txtlvkv = new TextBox();
            txthvkv = new TextBox();
            Panel3 = new Panel();
            TxtULRno = new TextBox();
            label11 = new Label();
            TxtReportNo = new TextBox();
            label13 = new Label();
            label14 = new Label();
            label12 = new Label();
            label10 = new Label();
            txtLocation = new TextBox();
            GroupBox9 = new GroupBox();
            GroupBox11 = new GroupBox();
            label9 = new Label();
            txtindvol_cur3 = new TextBox();
            label8 = new Label();
            txtindvol_cur1 = new TextBox();
            label7 = new Label();
            txtindvol_cur2 = new TextBox();
            groupBox14 = new GroupBox();
            label29 = new Label();
            label30 = new Label();
            label31 = new Label();
            TxtIov_W_Vol = new TextBox();
            TxtIov_V_Vol = new TextBox();
            TxtIov_U_Vol = new TextBox();
            GroupBox13 = new GroupBox();
            label6 = new Label();
            txtIOVTAvgVolt = new TextBox();
            GroupBox6 = new GroupBox();
            groupBox4 = new GroupBox();
            label15 = new Label();
            label16 = new Label();
            label17 = new Label();
            TxtLL_W_Curr = new TextBox();
            TxtLL_V_Curr = new TextBox();
            TxtLL_U_Curr = new TextBox();
            groupBox12 = new GroupBox();
            TxtLeadRes = new CheckBox();
            textBox4 = new TextBox();
            groupBox8 = new GroupBox();
            label19 = new Label();
            label20 = new Label();
            label21 = new Label();
            TxtLL_W_Vol = new TextBox();
            TxtLL_V_Vol = new TextBox();
            TxtLL_U_Vol = new TextBox();
            grpNll = new GroupBox();
            groupBox3 = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            lblTestType = new Label();
            TxtNll_W_Curr = new TextBox();
            TxtNll_V_Curr = new TextBox();
            TxtNll_U_Curr = new TextBox();
            groupBox2 = new GroupBox();
            ChkNllLeadRes = new CheckBox();
            TxtNllLeadRes = new TextBox();
            GroupBox5 = new GroupBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            TxtNll_W_Vol = new TextBox();
            TxtNll_V_Vol = new TextBox();
            TxtNll_U_Vol = new TextBox();
            gbNLLVoltSet = new GroupBox();
            lblMinValue = new Label();
            txtNLLAvgVolt = new TextBox();
            lblSettingsDetails = new Label();
            btnCancel = new MaterialSkin.Controls.MaterialButton();
            btnSave = new MaterialSkin.Controls.MaterialButton();
            pnlHeader.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlSettingsDetails.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox7.SuspendLayout();
            groupBox10.SuspendLayout();
            Panel3.SuspendLayout();
            GroupBox9.SuspendLayout();
            GroupBox11.SuspendLayout();
            groupBox14.SuspendLayout();
            GroupBox13.SuspendLayout();
            GroupBox6.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox12.SuspendLayout();
            groupBox8.SuspendLayout();
            grpNll.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            GroupBox5.SuspendLayout();
            gbNLLVoltSet.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(67, 160, 71);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(6, 137);
            pnlHeader.Margin = new Padding(6);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(2272, 128);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(37, 32);
            lblTitle.Margin = new Padding(6, 0, 6, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(330, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Tripping Settings";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(248, 250, 252);
            pnlMain.Controls.Add(btnSave);
            pnlMain.Controls.Add(btnCancel);
            pnlMain.Controls.Add(pnlSettingsDetails);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(6, 265);
            pnlMain.Margin = new Padding(6);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(37, 43, 37, 43);
            pnlMain.Size = new Size(2272, 1086);
            pnlMain.TabIndex = 1;
            // 
            // pnlSettingsDetails
            // 
            pnlSettingsDetails.BackColor = Color.White;
            pnlSettingsDetails.BorderStyle = BorderStyle.FixedSingle;
            pnlSettingsDetails.Controls.Add(ChkAuto);
            pnlSettingsDetails.Controls.Add(groupBox1);
            pnlSettingsDetails.Controls.Add(Panel3);
            pnlSettingsDetails.Controls.Add(GroupBox9);
            pnlSettingsDetails.Controls.Add(GroupBox6);
            pnlSettingsDetails.Controls.Add(grpNll);
            pnlSettingsDetails.Controls.Add(lblSettingsDetails);
            pnlSettingsDetails.Location = new Point(18, 12);
            pnlSettingsDetails.Margin = new Padding(6);
            pnlSettingsDetails.Name = "pnlSettingsDetails";
            pnlSettingsDetails.Size = new Size(2171, 980);
            pnlSettingsDetails.TabIndex = 2;
            // 
            // ChkAuto
            // 
            ChkAuto.AutoSize = true;
            ChkAuto.Location = new Point(1130, 722);
            ChkAuto.Name = "ChkAuto";
            ChkAuto.Size = new Size(178, 36);
            ChkAuto.TabIndex = 0;
            ChkAuto.Text = "LV Test Auto";
            ChkAuto.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(groupBox7);
            groupBox1.Controls.Add(groupBox10);
            groupBox1.Location = new Point(1085, 451);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1009, 255);
            groupBox1.TabIndex = 15;
            groupBox1.TabStop = false;
            groupBox1.Text = "High Voltage Test";
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(label18);
            groupBox7.Controls.Add(label28);
            groupBox7.Controls.Add(label22);
            groupBox7.Controls.Add(txthv_amp);
            groupBox7.Controls.Add(label23);
            groupBox7.Controls.Add(txtlv_amp);
            groupBox7.Location = new Point(45, 146);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(933, 87);
            groupBox7.TabIndex = 0;
            groupBox7.TabStop = false;
            groupBox7.Text = "Lekage Current Setting    (Amps)";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 9F);
            label18.Location = new Point(668, 34);
            label18.Margin = new Padding(6, 0, 6, 0);
            label18.Name = "label18";
            label18.Size = new Size(64, 32);
            label18.TabIndex = 1;
            label18.Text = "Amp";
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Font = new Font("Segoe UI", 9F);
            label28.Location = new Point(434, 37);
            label28.Margin = new Padding(6, 0, 6, 0);
            label28.Name = "label28";
            label28.Size = new Size(39, 32);
            label28.TabIndex = 2;
            label28.Text = "LV";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI", 9F);
            label22.Location = new Point(316, 34);
            label22.Margin = new Padding(6, 0, 6, 0);
            label22.Name = "label22";
            label22.Size = new Size(64, 32);
            label22.TabIndex = 1;
            label22.Text = "Amp";
            // 
            // txthv_amp
            // 
            txthv_amp.Font = new Font("Segoe UI", 10F);
            txthv_amp.Location = new Point(143, 34);
            txthv_amp.Margin = new Padding(6);
            txthv_amp.Name = "txthv_amp";
            txthv_amp.Size = new Size(159, 43);
            txthv_amp.TabIndex = 7;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Segoe UI", 9F);
            label23.Location = new Point(80, 34);
            label23.Margin = new Padding(6, 0, 6, 0);
            label23.Name = "label23";
            label23.Size = new Size(46, 32);
            label23.TabIndex = 1;
            label23.Text = "HV";
            // 
            // txtlv_amp
            // 
            txtlv_amp.Font = new Font("Segoe UI", 10F);
            txtlv_amp.Location = new Point(497, 28);
            txtlv_amp.Margin = new Padding(6);
            txtlv_amp.Name = "txtlv_amp";
            txtlv_amp.Size = new Size(159, 43);
            txtlv_amp.TabIndex = 7;
            // 
            // groupBox10
            // 
            groupBox10.Controls.Add(label27);
            groupBox10.Controls.Add(label25);
            groupBox10.Controls.Add(label26);
            groupBox10.Controls.Add(label24);
            groupBox10.Controls.Add(txtlvkv);
            groupBox10.Controls.Add(txthvkv);
            groupBox10.Location = new Point(47, 31);
            groupBox10.Name = "groupBox10";
            groupBox10.Size = new Size(933, 90);
            groupBox10.TabIndex = 0;
            groupBox10.TabStop = false;
            groupBox10.Text = "Voltage Settings ( % )";
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Font = new Font("Segoe UI", 9F);
            label27.Location = new Point(668, 36);
            label27.Margin = new Padding(6, 0, 6, 0);
            label27.Name = "label27";
            label27.Size = new Size(43, 32);
            label27.TabIndex = 2;
            label27.Text = "KV";
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Font = new Font("Segoe UI", 9F);
            label25.Location = new Point(314, 36);
            label25.Margin = new Padding(6, 0, 6, 0);
            label25.Name = "label25";
            label25.Size = new Size(43, 32);
            label25.TabIndex = 2;
            label25.Text = "KV";
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 9F);
            label26.Location = new Point(434, 36);
            label26.Margin = new Padding(6, 0, 6, 0);
            label26.Name = "label26";
            label26.Size = new Size(39, 32);
            label26.TabIndex = 2;
            label26.Text = "LV";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Font = new Font("Segoe UI", 9F);
            label24.Location = new Point(80, 36);
            label24.Margin = new Padding(6, 0, 6, 0);
            label24.Name = "label24";
            label24.Size = new Size(46, 32);
            label24.TabIndex = 2;
            label24.Text = "HV";
            // 
            // txtlvkv
            // 
            txtlvkv.Font = new Font("Segoe UI", 10F);
            txtlvkv.Location = new Point(497, 36);
            txtlvkv.Margin = new Padding(6);
            txtlvkv.Name = "txtlvkv";
            txtlvkv.Size = new Size(159, 43);
            txtlvkv.TabIndex = 7;
            // 
            // txthvkv
            // 
            txthvkv.Font = new Font("Segoe UI", 10F);
            txthvkv.Location = new Point(143, 36);
            txthvkv.Margin = new Padding(6);
            txthvkv.Name = "txthvkv";
            txthvkv.Size = new Size(159, 43);
            txthvkv.TabIndex = 7;
            // 
            // Panel3
            // 
            Panel3.Controls.Add(TxtULRno);
            Panel3.Controls.Add(label11);
            Panel3.Controls.Add(TxtReportNo);
            Panel3.Controls.Add(label13);
            Panel3.Controls.Add(label14);
            Panel3.Controls.Add(label12);
            Panel3.Controls.Add(label10);
            Panel3.Controls.Add(txtLocation);
            Panel3.Location = new Point(37, 773);
            Panel3.Name = "Panel3";
            Panel3.Size = new Size(1342, 181);
            Panel3.TabIndex = 14;
            // 
            // TxtULRno
            // 
            TxtULRno.Font = new Font("Segoe UI", 10F);
            TxtULRno.Location = new Point(187, 99);
            TxtULRno.Margin = new Padding(6);
            TxtULRno.Name = "TxtULRno";
            TxtULRno.Size = new Size(281, 43);
            TxtULRno.TabIndex = 7;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10F);
            label11.Location = new Point(20, 99);
            label11.Margin = new Padding(6, 0, 6, 0);
            label11.Name = "label11";
            label11.Size = new Size(121, 37);
            label11.TabIndex = 1;
            label11.Text = "ULR No :";
            // 
            // TxtReportNo
            // 
            TxtReportNo.Font = new Font("Segoe UI", 10F);
            TxtReportNo.Location = new Point(187, 34);
            TxtReportNo.Margin = new Padding(6);
            TxtReportNo.Name = "TxtReportNo";
            TxtReportNo.Size = new Size(281, 43);
            TxtReportNo.TabIndex = 7;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 10F);
            label13.Location = new Point(495, 99);
            label13.Margin = new Padding(6, 0, 6, 0);
            label13.Name = "label13";
            label13.Size = new Size(201, 37);
            label13.TabIndex = 1;
            label13.Text = "YYLXXXXXXXXF";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 10F);
            label14.Location = new Point(781, 34);
            label14.Margin = new Padding(6, 0, 6, 0);
            label14.Name = "label14";
            label14.Size = new Size(119, 37);
            label14.TabIndex = 1;
            label14.Text = "Location";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10F);
            label12.Location = new Point(495, 34);
            label12.Margin = new Padding(6, 0, 6, 0);
            label12.Name = "label12";
            label12.Size = new Size(192, 37);
            label12.TabIndex = 1;
            label12.Text = "/YY/MM/XXXX";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10F);
            label10.Location = new Point(20, 34);
            label10.Margin = new Padding(6, 0, 6, 0);
            label10.Name = "label10";
            label10.Size = new Size(152, 37);
            label10.TabIndex = 1;
            label10.Text = "Report No :";
            // 
            // txtLocation
            // 
            txtLocation.Font = new Font("Segoe UI", 10F);
            txtLocation.Location = new Point(929, 34);
            txtLocation.Margin = new Padding(6);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(397, 43);
            txtLocation.TabIndex = 8;
            // 
            // GroupBox9
            // 
            GroupBox9.Controls.Add(GroupBox11);
            GroupBox9.Controls.Add(groupBox14);
            GroupBox9.Controls.Add(GroupBox13);
            GroupBox9.Location = new Point(39, 438);
            GroupBox9.Name = "GroupBox9";
            GroupBox9.Size = new Size(1009, 255);
            GroupBox9.TabIndex = 13;
            GroupBox9.TabStop = false;
            GroupBox9.Text = " Induced Over Voltage Test";
            // 
            // GroupBox11
            // 
            GroupBox11.Controls.Add(label9);
            GroupBox11.Controls.Add(txtindvol_cur3);
            GroupBox11.Controls.Add(label8);
            GroupBox11.Controls.Add(txtindvol_cur1);
            GroupBox11.Controls.Add(label7);
            GroupBox11.Controls.Add(txtindvol_cur2);
            GroupBox11.Location = new Point(45, 152);
            GroupBox11.Name = "GroupBox11";
            GroupBox11.Size = new Size(933, 87);
            GroupBox11.TabIndex = 0;
            GroupBox11.TabStop = false;
            GroupBox11.Text = "Current Settings ( Amps )";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F);
            label9.Location = new Point(637, 34);
            label9.Margin = new Padding(6, 0, 6, 0);
            label9.Name = "label9";
            label9.Size = new Size(117, 32);
            label9.TabIndex = 1;
            label9.Text = "W Phase :";
            // 
            // txtindvol_cur3
            // 
            txtindvol_cur3.Font = new Font("Segoe UI", 10F);
            txtindvol_cur3.Location = new Point(788, 34);
            txtindvol_cur3.Margin = new Padding(6);
            txtindvol_cur3.Name = "txtindvol_cur3";
            txtindvol_cur3.Size = new Size(133, 43);
            txtindvol_cur3.TabIndex = 7;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F);
            label8.Location = new Point(316, 34);
            label8.Margin = new Padding(6, 0, 6, 0);
            label8.Name = "label8";
            label8.Size = new Size(110, 32);
            label8.TabIndex = 1;
            label8.Text = "V Phase :";
            // 
            // txtindvol_cur1
            // 
            txtindvol_cur1.Font = new Font("Segoe UI", 10F);
            txtindvol_cur1.Location = new Point(155, 34);
            txtindvol_cur1.Margin = new Padding(6);
            txtindvol_cur1.Name = "txtindvol_cur1";
            txtindvol_cur1.Size = new Size(133, 43);
            txtindvol_cur1.TabIndex = 7;
            txtindvol_cur1.TextChanged += txtindvol_cur1_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F);
            label7.Location = new Point(9, 34);
            label7.Margin = new Padding(6, 0, 6, 0);
            label7.Name = "label7";
            label7.Size = new Size(111, 32);
            label7.TabIndex = 1;
            label7.Text = "U Phase :";
            // 
            // txtindvol_cur2
            // 
            txtindvol_cur2.Font = new Font("Segoe UI", 10F);
            txtindvol_cur2.Location = new Point(467, 34);
            txtindvol_cur2.Margin = new Padding(6);
            txtindvol_cur2.Name = "txtindvol_cur2";
            txtindvol_cur2.Size = new Size(133, 43);
            txtindvol_cur2.TabIndex = 7;
            // 
            // groupBox14
            // 
            groupBox14.Controls.Add(label29);
            groupBox14.Controls.Add(label30);
            groupBox14.Controls.Add(label31);
            groupBox14.Controls.Add(TxtIov_W_Vol);
            groupBox14.Controls.Add(TxtIov_V_Vol);
            groupBox14.Controls.Add(TxtIov_U_Vol);
            groupBox14.Location = new Point(46, 60);
            groupBox14.Name = "groupBox14";
            groupBox14.Size = new Size(953, 92);
            groupBox14.TabIndex = 2;
            groupBox14.TabStop = false;
            groupBox14.Text = "Voltage Settings ( % )";
            groupBox14.Visible = false;
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Font = new Font("Segoe UI", 9F);
            label29.Location = new Point(646, 35);
            label29.Margin = new Padding(6, 0, 6, 0);
            label29.Name = "label29";
            label29.Size = new Size(117, 32);
            label29.TabIndex = 1;
            label29.Text = "W Phase :";
            // 
            // label30
            // 
            label30.AutoSize = true;
            label30.Font = new Font("Segoe UI", 9F);
            label30.Location = new Point(325, 35);
            label30.Margin = new Padding(6, 0, 6, 0);
            label30.Name = "label30";
            label30.Size = new Size(110, 32);
            label30.TabIndex = 1;
            label30.Text = "V Phase :";
            // 
            // label31
            // 
            label31.AutoSize = true;
            label31.Font = new Font("Segoe UI", 9F);
            label31.Location = new Point(18, 35);
            label31.Margin = new Padding(6, 0, 6, 0);
            label31.Name = "label31";
            label31.Size = new Size(111, 32);
            label31.TabIndex = 1;
            label31.Text = "U Phase :";
            // 
            // TxtIov_W_Vol
            // 
            TxtIov_W_Vol.Font = new Font("Segoe UI", 10F);
            TxtIov_W_Vol.Location = new Point(797, 35);
            TxtIov_W_Vol.Margin = new Padding(6);
            TxtIov_W_Vol.Name = "TxtIov_W_Vol";
            TxtIov_W_Vol.Size = new Size(133, 43);
            TxtIov_W_Vol.TabIndex = 7;
            // 
            // TxtIov_V_Vol
            // 
            TxtIov_V_Vol.Font = new Font("Segoe UI", 10F);
            TxtIov_V_Vol.Location = new Point(476, 35);
            TxtIov_V_Vol.Margin = new Padding(6);
            TxtIov_V_Vol.Name = "TxtIov_V_Vol";
            TxtIov_V_Vol.Size = new Size(133, 43);
            TxtIov_V_Vol.TabIndex = 7;
            // 
            // TxtIov_U_Vol
            // 
            TxtIov_U_Vol.Font = new Font("Segoe UI", 10F);
            TxtIov_U_Vol.Location = new Point(164, 35);
            TxtIov_U_Vol.Margin = new Padding(6);
            TxtIov_U_Vol.Name = "TxtIov_U_Vol";
            TxtIov_U_Vol.Size = new Size(133, 43);
            TxtIov_U_Vol.TabIndex = 7;
            TxtIov_U_Vol.TextChanged += TxtIov_U_Vol_TextChanged;
            // 
            // GroupBox13
            // 
            GroupBox13.Controls.Add(label6);
            GroupBox13.Controls.Add(txtIOVTAvgVolt);
            GroupBox13.Location = new Point(47, 37);
            GroupBox13.Name = "GroupBox13";
            GroupBox13.Size = new Size(933, 82);
            GroupBox13.TabIndex = 0;
            GroupBox13.TabStop = false;
            GroupBox13.Text = "Voltage Settings ( % )";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F);
            label6.Location = new Point(242, 30);
            label6.Margin = new Padding(6, 0, 6, 0);
            label6.Name = "label6";
            label6.Size = new Size(147, 32);
            label6.TabIndex = 2;
            label6.Text = "Avg Voltage:";
            // 
            // txtIOVTAvgVolt
            // 
            txtIOVTAvgVolt.Font = new Font("Segoe UI", 10F);
            txtIOVTAvgVolt.Location = new Point(421, 30);
            txtIOVTAvgVolt.Margin = new Padding(6);
            txtIOVTAvgVolt.Name = "txtIOVTAvgVolt";
            txtIOVTAvgVolt.Size = new Size(184, 43);
            txtIOVTAvgVolt.TabIndex = 7;
            // 
            // GroupBox6
            // 
            GroupBox6.Controls.Add(groupBox4);
            GroupBox6.Controls.Add(groupBox12);
            GroupBox6.Controls.Add(groupBox8);
            GroupBox6.Location = new Point(1085, 110);
            GroupBox6.Name = "GroupBox6";
            GroupBox6.Size = new Size(1011, 324);
            GroupBox6.TabIndex = 12;
            GroupBox6.TabStop = false;
            GroupBox6.Text = "Load Loss Test";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(label15);
            groupBox4.Controls.Add(label16);
            groupBox4.Controls.Add(label17);
            groupBox4.Controls.Add(TxtLL_W_Curr);
            groupBox4.Controls.Add(TxtLL_V_Curr);
            groupBox4.Controls.Add(TxtLL_U_Curr);
            groupBox4.Location = new Point(32, 123);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(953, 92);
            groupBox4.TabIndex = 0;
            groupBox4.TabStop = false;
            groupBox4.Text = "Current Settings";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 9F);
            label15.Location = new Point(646, 35);
            label15.Margin = new Padding(6, 0, 6, 0);
            label15.Name = "label15";
            label15.Size = new Size(117, 32);
            label15.TabIndex = 1;
            label15.Text = "W Phase :";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 9F);
            label16.Location = new Point(325, 35);
            label16.Margin = new Padding(6, 0, 6, 0);
            label16.Name = "label16";
            label16.Size = new Size(110, 32);
            label16.TabIndex = 1;
            label16.Text = "V Phase :";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 9F);
            label17.Location = new Point(18, 35);
            label17.Margin = new Padding(6, 0, 6, 0);
            label17.Name = "label17";
            label17.Size = new Size(111, 32);
            label17.TabIndex = 1;
            label17.Text = "U Phase :";
            // 
            // TxtLL_W_Curr
            // 
            TxtLL_W_Curr.Font = new Font("Segoe UI", 10F);
            TxtLL_W_Curr.Location = new Point(797, 35);
            TxtLL_W_Curr.Margin = new Padding(6);
            TxtLL_W_Curr.Name = "TxtLL_W_Curr";
            TxtLL_W_Curr.Size = new Size(133, 43);
            TxtLL_W_Curr.TabIndex = 7;
            // 
            // TxtLL_V_Curr
            // 
            TxtLL_V_Curr.Font = new Font("Segoe UI", 10F);
            TxtLL_V_Curr.Location = new Point(476, 35);
            TxtLL_V_Curr.Margin = new Padding(6);
            TxtLL_V_Curr.Name = "TxtLL_V_Curr";
            TxtLL_V_Curr.Size = new Size(133, 43);
            TxtLL_V_Curr.TabIndex = 7;
            // 
            // TxtLL_U_Curr
            // 
            TxtLL_U_Curr.Font = new Font("Segoe UI", 10F);
            TxtLL_U_Curr.Location = new Point(164, 35);
            TxtLL_U_Curr.Margin = new Padding(6);
            TxtLL_U_Curr.Name = "TxtLL_U_Curr";
            TxtLL_U_Curr.Size = new Size(133, 43);
            TxtLL_U_Curr.TabIndex = 7;
            TxtLL_U_Curr.TextChanged += TxtLL_U_Curr_TextChanged;
            // 
            // groupBox12
            // 
            groupBox12.Controls.Add(TxtLeadRes);
            groupBox12.Controls.Add(textBox4);
            groupBox12.Location = new Point(32, 225);
            groupBox12.Name = "groupBox12";
            groupBox12.Size = new Size(953, 84);
            groupBox12.TabIndex = 0;
            groupBox12.TabStop = false;
            groupBox12.Text = "Scalling Factor";
            // 
            // TxtLeadRes
            // 
            TxtLeadRes.AutoSize = true;
            TxtLeadRes.Location = new Point(110, 34);
            TxtLeadRes.Name = "TxtLeadRes";
            TxtLeadRes.Size = new Size(446, 36);
            TxtLeadRes.TabIndex = 0;
            TxtLeadRes.Text = "Testing lead resistances in micro ohm";
            TxtLeadRes.UseVisualStyleBackColor = true;
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Segoe UI", 10F);
            textBox4.Location = new Point(734, 28);
            textBox4.Margin = new Padding(6);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(133, 43);
            textBox4.TabIndex = 7;
            // 
            // groupBox8
            // 
            groupBox8.Controls.Add(label19);
            groupBox8.Controls.Add(label20);
            groupBox8.Controls.Add(label21);
            groupBox8.Controls.Add(TxtLL_W_Vol);
            groupBox8.Controls.Add(TxtLL_V_Vol);
            groupBox8.Controls.Add(TxtLL_U_Vol);
            groupBox8.Location = new Point(29, 30);
            groupBox8.Name = "groupBox8";
            groupBox8.Size = new Size(953, 92);
            groupBox8.TabIndex = 1;
            groupBox8.TabStop = false;
            groupBox8.Text = "Voltage Settings ( % )";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 9F);
            label19.Location = new Point(646, 35);
            label19.Margin = new Padding(6, 0, 6, 0);
            label19.Name = "label19";
            label19.Size = new Size(117, 32);
            label19.TabIndex = 1;
            label19.Text = "W Phase :";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI", 9F);
            label20.Location = new Point(325, 35);
            label20.Margin = new Padding(6, 0, 6, 0);
            label20.Name = "label20";
            label20.Size = new Size(110, 32);
            label20.TabIndex = 1;
            label20.Text = "V Phase :";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI", 9F);
            label21.Location = new Point(18, 35);
            label21.Margin = new Padding(6, 0, 6, 0);
            label21.Name = "label21";
            label21.Size = new Size(111, 32);
            label21.TabIndex = 1;
            label21.Text = "U Phase :";
            // 
            // TxtLL_W_Vol
            // 
            TxtLL_W_Vol.Font = new Font("Segoe UI", 10F);
            TxtLL_W_Vol.Location = new Point(797, 35);
            TxtLL_W_Vol.Margin = new Padding(6);
            TxtLL_W_Vol.Name = "TxtLL_W_Vol";
            TxtLL_W_Vol.Size = new Size(133, 43);
            TxtLL_W_Vol.TabIndex = 7;
            // 
            // TxtLL_V_Vol
            // 
            TxtLL_V_Vol.Font = new Font("Segoe UI", 10F);
            TxtLL_V_Vol.Location = new Point(476, 35);
            TxtLL_V_Vol.Margin = new Padding(6);
            TxtLL_V_Vol.Name = "TxtLL_V_Vol";
            TxtLL_V_Vol.Size = new Size(133, 43);
            TxtLL_V_Vol.TabIndex = 7;
            // 
            // TxtLL_U_Vol
            // 
            TxtLL_U_Vol.Font = new Font("Segoe UI", 10F);
            TxtLL_U_Vol.Location = new Point(164, 35);
            TxtLL_U_Vol.Margin = new Padding(6);
            TxtLL_U_Vol.Name = "TxtLL_U_Vol";
            TxtLL_U_Vol.Size = new Size(133, 43);
            TxtLL_U_Vol.TabIndex = 7;
            TxtLL_U_Vol.TextChanged += TxtLL_U_Vol_TextChanged;
            // 
            // grpNll
            // 
            grpNll.Controls.Add(groupBox3);
            grpNll.Controls.Add(groupBox2);
            grpNll.Controls.Add(GroupBox5);
            grpNll.Controls.Add(gbNLLVoltSet);
            grpNll.Location = new Point(37, 56);
            grpNll.Name = "grpNll";
            grpNll.Size = new Size(1011, 366);
            grpNll.TabIndex = 12;
            grpNll.TabStop = false;
            grpNll.Text = "No Load Loss Test";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label2);
            groupBox3.Controls.Add(label1);
            groupBox3.Controls.Add(lblTestType);
            groupBox3.Controls.Add(TxtNll_W_Curr);
            groupBox3.Controls.Add(TxtNll_V_Curr);
            groupBox3.Controls.Add(TxtNll_U_Curr);
            groupBox3.Location = new Point(32, 155);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(953, 92);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Current Settings";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F);
            label2.Location = new Point(646, 40);
            label2.Margin = new Padding(6, 0, 6, 0);
            label2.Name = "label2";
            label2.Size = new Size(117, 32);
            label2.TabIndex = 1;
            label2.Text = "W Phase :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F);
            label1.Location = new Point(325, 40);
            label1.Margin = new Padding(6, 0, 6, 0);
            label1.Name = "label1";
            label1.Size = new Size(110, 32);
            label1.TabIndex = 1;
            label1.Text = "V Phase :";
            // 
            // lblTestType
            // 
            lblTestType.AutoSize = true;
            lblTestType.Font = new Font("Segoe UI", 9F);
            lblTestType.Location = new Point(18, 40);
            lblTestType.Margin = new Padding(6, 0, 6, 0);
            lblTestType.Name = "lblTestType";
            lblTestType.Size = new Size(111, 32);
            lblTestType.TabIndex = 1;
            lblTestType.Text = "U Phase :";
            // 
            // TxtNll_W_Curr
            // 
            TxtNll_W_Curr.Font = new Font("Segoe UI", 10F);
            TxtNll_W_Curr.Location = new Point(797, 35);
            TxtNll_W_Curr.Margin = new Padding(6);
            TxtNll_W_Curr.Name = "TxtNll_W_Curr";
            TxtNll_W_Curr.Size = new Size(133, 43);
            TxtNll_W_Curr.TabIndex = 7;
            // 
            // TxtNll_V_Curr
            // 
            TxtNll_V_Curr.Font = new Font("Segoe UI", 10F);
            TxtNll_V_Curr.Location = new Point(476, 35);
            TxtNll_V_Curr.Margin = new Padding(6);
            TxtNll_V_Curr.Name = "TxtNll_V_Curr";
            TxtNll_V_Curr.Size = new Size(133, 43);
            TxtNll_V_Curr.TabIndex = 7;
            // 
            // TxtNll_U_Curr
            // 
            TxtNll_U_Curr.Font = new Font("Segoe UI", 10F);
            TxtNll_U_Curr.Location = new Point(164, 35);
            TxtNll_U_Curr.Margin = new Padding(6);
            TxtNll_U_Curr.Name = "TxtNll_U_Curr";
            TxtNll_U_Curr.Size = new Size(133, 43);
            TxtNll_U_Curr.TabIndex = 7;
            TxtNll_U_Curr.TextChanged += TxtNll_U_Curr_TextChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(ChkNllLeadRes);
            groupBox2.Controls.Add(TxtNllLeadRes);
            groupBox2.Location = new Point(32, 254);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(953, 84);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Scalling Factor";
            // 
            // ChkNllLeadRes
            // 
            ChkNllLeadRes.AutoSize = true;
            ChkNllLeadRes.Location = new Point(110, 34);
            ChkNllLeadRes.Name = "ChkNllLeadRes";
            ChkNllLeadRes.Size = new Size(446, 36);
            ChkNllLeadRes.TabIndex = 0;
            ChkNllLeadRes.Text = "Testing lead resistances in micro ohm";
            ChkNllLeadRes.UseVisualStyleBackColor = true;
            // 
            // TxtNllLeadRes
            // 
            TxtNllLeadRes.Font = new Font("Segoe UI", 10F);
            TxtNllLeadRes.Location = new Point(734, 28);
            TxtNllLeadRes.Margin = new Padding(6);
            TxtNllLeadRes.Name = "TxtNllLeadRes";
            TxtNllLeadRes.Size = new Size(133, 43);
            TxtNllLeadRes.TabIndex = 7;
            // 
            // GroupBox5
            // 
            GroupBox5.Controls.Add(label3);
            GroupBox5.Controls.Add(label4);
            GroupBox5.Controls.Add(label5);
            GroupBox5.Controls.Add(TxtNll_W_Vol);
            GroupBox5.Controls.Add(TxtNll_V_Vol);
            GroupBox5.Controls.Add(TxtNll_U_Vol);
            GroupBox5.Location = new Point(29, 61);
            GroupBox5.Name = "GroupBox5";
            GroupBox5.Size = new Size(953, 94);
            GroupBox5.TabIndex = 1;
            GroupBox5.TabStop = false;
            GroupBox5.Text = "Voltage Settings ( % )";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F);
            label3.Location = new Point(646, 38);
            label3.Margin = new Padding(6, 0, 6, 0);
            label3.Name = "label3";
            label3.Size = new Size(117, 32);
            label3.TabIndex = 1;
            label3.Text = "W Phase :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F);
            label4.Location = new Point(325, 38);
            label4.Margin = new Padding(6, 0, 6, 0);
            label4.Name = "label4";
            label4.Size = new Size(110, 32);
            label4.TabIndex = 1;
            label4.Text = "V Phase :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F);
            label5.Location = new Point(18, 38);
            label5.Margin = new Padding(6, 0, 6, 0);
            label5.Name = "label5";
            label5.Size = new Size(111, 32);
            label5.TabIndex = 1;
            label5.Text = "U Phase :";
            // 
            // TxtNll_W_Vol
            // 
            TxtNll_W_Vol.Font = new Font("Segoe UI", 10F);
            TxtNll_W_Vol.Location = new Point(797, 35);
            TxtNll_W_Vol.Margin = new Padding(6);
            TxtNll_W_Vol.Name = "TxtNll_W_Vol";
            TxtNll_W_Vol.Size = new Size(133, 43);
            TxtNll_W_Vol.TabIndex = 7;
            // 
            // TxtNll_V_Vol
            // 
            TxtNll_V_Vol.Font = new Font("Segoe UI", 10F);
            TxtNll_V_Vol.Location = new Point(476, 35);
            TxtNll_V_Vol.Margin = new Padding(6);
            TxtNll_V_Vol.Name = "TxtNll_V_Vol";
            TxtNll_V_Vol.Size = new Size(133, 43);
            TxtNll_V_Vol.TabIndex = 7;
            // 
            // TxtNll_U_Vol
            // 
            TxtNll_U_Vol.Font = new Font("Segoe UI", 10F);
            TxtNll_U_Vol.Location = new Point(164, 35);
            TxtNll_U_Vol.Margin = new Padding(6);
            TxtNll_U_Vol.Name = "TxtNll_U_Vol";
            TxtNll_U_Vol.Size = new Size(133, 43);
            TxtNll_U_Vol.TabIndex = 7;
            TxtNll_U_Vol.TextChanged += TxtNll_U_Vol_TextChanged;
            // 
            // gbNLLVoltSet
            // 
            gbNLLVoltSet.Controls.Add(lblMinValue);
            gbNLLVoltSet.Controls.Add(txtNLLAvgVolt);
            gbNLLVoltSet.Location = new Point(32, 38);
            gbNLLVoltSet.Name = "gbNLLVoltSet";
            gbNLLVoltSet.Size = new Size(953, 76);
            gbNLLVoltSet.TabIndex = 0;
            gbNLLVoltSet.TabStop = false;
            gbNLLVoltSet.Text = "Voltage Settings ( % )";
            gbNLLVoltSet.Visible = false;
            // 
            // lblMinValue
            // 
            lblMinValue.AutoSize = true;
            lblMinValue.Font = new Font("Segoe UI", 9F);
            lblMinValue.Location = new Point(187, 28);
            lblMinValue.Margin = new Padding(6, 0, 6, 0);
            lblMinValue.Name = "lblMinValue";
            lblMinValue.Size = new Size(147, 32);
            lblMinValue.TabIndex = 2;
            lblMinValue.Text = "Avg Voltage:";
            // 
            // txtNLLAvgVolt
            // 
            txtNLLAvgVolt.Font = new Font("Segoe UI", 10F);
            txtNLLAvgVolt.Location = new Point(385, 23);
            txtNLLAvgVolt.Margin = new Padding(6);
            txtNLLAvgVolt.Name = "txtNLLAvgVolt";
            txtNLLAvgVolt.Size = new Size(184, 43);
            txtNLLAvgVolt.TabIndex = 7;
            // 
            // lblSettingsDetails
            // 
            lblSettingsDetails.AutoSize = true;
            lblSettingsDetails.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSettingsDetails.ForeColor = Color.FromArgb(30, 41, 59);
            lblSettingsDetails.Location = new Point(37, 8);
            lblSettingsDetails.Margin = new Padding(6, 0, 6, 0);
            lblSettingsDetails.Name = "lblSettingsDetails";
            lblSettingsDetails.Size = new Size(218, 37);
            lblSettingsDetails.TabIndex = 0;
            lblSettingsDetails.Text = "Settings Details";
            // 
            // btnCancel
            // 
            btnCancel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCancel.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnCancel.Depth = 0;
            btnCancel.HighEmphasis = true;
            btnCancel.Icon = null;
            btnCancel.Location = new Point(1182, 1020);
            btnCancel.Margin = new Padding(4, 6, 4, 6);
            btnCancel.MouseState = MaterialSkin.MouseState.HOVER;
            btnCancel.Name = "btnCancel";
            btnCancel.NoAccentTextColor = Color.Empty;
            btnCancel.Size = new Size(66, 36);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Close";
            btnCancel.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnCancel.UseAccentColor = true;
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSave.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnSave.Depth = 0;
            btnSave.HighEmphasis = true;
            btnSave.Icon = null;
            btnSave.Location = new Point(1069, 1020);
            btnSave.Margin = new Padding(4, 6, 4, 6);
            btnSave.MouseState = MaterialSkin.MouseState.HOVER;
            btnSave.Name = "btnSave";
            btnSave.NoAccentTextColor = Color.Green;
            btnSave.Size = new Size(64, 36);
            btnSave.TabIndex = 2;
            btnSave.Text = "Save";
            btnSave.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnSave.UseAccentColor = false;
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // TrippingSettingsForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2284, 1357);
            Controls.Add(pnlMain);
            Controls.Add(pnlHeader);
            Margin = new Padding(6);
            MaximizeBox = false;
            Name = "TrippingSettingsForm";
            Padding = new Padding(6, 137, 6, 6);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tripping Settings - Transformer Test System";
            Load += TrippingSettingsForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            pnlSettingsDetails.ResumeLayout(false);
            pnlSettingsDetails.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox7.ResumeLayout(false);
            groupBox7.PerformLayout();
            groupBox10.ResumeLayout(false);
            groupBox10.PerformLayout();
            Panel3.ResumeLayout(false);
            Panel3.PerformLayout();
            GroupBox9.ResumeLayout(false);
            GroupBox11.ResumeLayout(false);
            GroupBox11.PerformLayout();
            groupBox14.ResumeLayout(false);
            groupBox14.PerformLayout();
            GroupBox13.ResumeLayout(false);
            GroupBox13.PerformLayout();
            GroupBox6.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox12.ResumeLayout(false);
            groupBox12.PerformLayout();
            groupBox8.ResumeLayout(false);
            groupBox8.PerformLayout();
            grpNll.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            GroupBox5.ResumeLayout(false);
            GroupBox5.PerformLayout();
            gbNLLVoltSet.ResumeLayout(false);
            gbNLLVoltSet.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Label lblTitle;
        private Panel pnlMain;
        private Panel pnlSettingsDetails;
        private Label lblSettingsDetails;
        private Label lblTestType;
        private Label lblMinValue;
        private TextBox txtNLLAvgVolt;
        private TextBox txtLocation;
        private MaterialSkin.Controls.MaterialButton btnSave;
        private MaterialSkin.Controls.MaterialButton btnCancel;
        private GroupBox grpNll;
        private GroupBox groupBox3;
        private Label label1;
        private TextBox TxtNll_V_Curr;
        private TextBox TxtNll_U_Curr;
        private GroupBox groupBox2;
        private GroupBox gbNLLVoltSet;
        private Label label2;
        private TextBox TxtNll_W_Curr;
        private CheckBox ChkNllLeadRes;
        private TextBox TxtNllLeadRes;
        private GroupBox GroupBox5;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox TxtNll_W_Vol;
        private TextBox TxtNll_V_Vol;
        private TextBox TxtNll_U_Vol;
        private GroupBox GroupBox9;
        private GroupBox GroupBox11;
        private GroupBox GroupBox13;
        private Label label6;
        private TextBox txtIOVTAvgVolt;
        private Label label9;
        private TextBox txtindvol_cur3;
        private Label label8;
        private TextBox txtindvol_cur1;
        private Label label7;
        private TextBox txtindvol_cur2;
        private Panel Panel3;
        private TextBox TxtULRno;
        private Label label11;
        private TextBox TxtReportNo;
        private Label label10;
        private Label label13;
        private Label label12;
        private Label label14;
        private GroupBox GroupBox6;
        private GroupBox groupBox4;
        private Label label15;
        private Label label16;
        private Label label17;
        private TextBox TxtLL_W_Curr;
        private TextBox TxtLL_V_Curr;
        private TextBox TxtLL_U_Curr;
        private GroupBox groupBox12;
        private CheckBox TxtLeadRes;
        private TextBox textBox4;
        private GroupBox groupBox8;
        private Label label19;
        private Label label20;
        private Label label21;
        private TextBox TxtLL_W_Vol;
        private TextBox TxtLL_V_Vol;
        private TextBox TxtLL_U_Vol;
        private GroupBox groupBox1;
        private GroupBox groupBox7;
        private Label label18;
        private Label label22;
        private TextBox txthv_amp;
        private Label label23;
        private TextBox txtlv_amp;
        private GroupBox groupBox10;
        private Label label24;
        private TextBox txthvkv;
        private Label label27;
        private Label label25;
        private Label label26;
        private TextBox txtlvkv;
        private Label label28;
        private CheckBox ChkAuto;
        private GroupBox groupBox14;
        private Label label29;
        private Label label30;
        private Label label31;
        private TextBox TxtIov_W_Vol;
        private TextBox TxtIov_V_Vol;
        private TextBox TxtIov_U_Vol;
    }
}
