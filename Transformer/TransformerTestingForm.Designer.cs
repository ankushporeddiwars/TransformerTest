using System;
using System.Drawing;
using System.Windows.Forms;

namespace Transformer
{
    partial class TransformerTestingForm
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TransformerTestingForm));
            DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle17 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle18 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle19 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle20 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle21 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle22 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle23 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle24 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle25 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            panel9 = new Panel();
            label118 = new Label();
            Txt_Trafosrno = new TextBox();
            label117 = new Label();
            txthv_templatename = new TextBox();
            cmbHVsrno = new ComboBox();
            label116 = new Label();
            Cmbpartno = new ComboBox();
            label115 = new Label();
            lblManufacturer = new Label();
            cmbManufacturer = new ComboBox();
            lblLotNo = new Label();
            cmbLotNo = new ComboBox();
            btnGenerateLot = new Button();
            btnEditTransformer = new Button();
            btnPrint = new Button();
            btnClose = new Button();
            pnlNavigation = new Panel();
            btnWindingResistance = new Button();
            btnVoltageRatio = new Button();
            btnInsulationResistance = new Button();
            btnNoLoadLoss = new Button();
            btnLoadLoss = new Button();
            btnIOVTest = new Button();
            btnHVTest = new Button();
            splitContainer = new SplitContainer();
            btnToggleSplitter = new Button();
            pnlLeft = new Panel();
            LblMsg = new Label();
            btnSelectTest = new Button();
            btnTestingParameter = new Button();
            pnlSelectTest = new Panel();
            PnlSelectTest1 = new Panel();
            ChkAll1 = new CheckBox();
            chkVector_1 = new CheckBox();
            ChkVoltage = new CheckBox();
            ChkInsulation = new CheckBox();
            ChkWinding = new CheckBox();
            ChkVector = new CheckBox();
            cmbTapLV = new ComboBox();
            btnOk = new Button();
            Label26_LV = new Label();
            pnlLvTests = new Panel();
            panel1 = new Panel();
            label21 = new Label();
            label9 = new Label();
            btnAquire = new Button();
            btnSave = new Button();
            label1 = new Label();
            label3 = new Label();
            dgvWindingResistance = new DataGridView();
            Tap = new DataGridViewTextBoxColumn();
            Temp = new DataGridViewTextBoxColumn();
            HVU = new DataGridViewTextBoxColumn();
            HVVW = new DataGridViewTextBoxColumn();
            HVWU = new DataGridViewTextBoxColumn();
            LVUN = new DataGridViewTextBoxColumn();
            LVVN = new DataGridViewTextBoxColumn();
            LVWN = new DataGridViewTextBoxColumn();
            label4 = new Label();
            label2 = new Label();
            label7 = new Label();
            label10 = new Label();
            label5 = new Label();
            label8 = new Label();
            label6 = new Label();
            panel2 = new Panel();
            dgvVoltageRatio = new DataGridView();
            dataGridViewTextBoxColumn28 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn30 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn31 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn32 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn36 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn37 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn38 = new DataGridViewTextBoxColumn();
            lblRatio = new Label();
            label19 = new Label();
            label15 = new Label();
            label13 = new Label();
            label22 = new Label();
            lbllvVoltage = new Label();
            lblhvVoltage = new Label();
            button1 = new Button();
            button2 = new Button();
            label12 = new Label();
            label14 = new Label();
            label16 = new Label();
            label18 = new Label();
            panel4 = new Panel();
            dgvInsulationResistance = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn39 = new DataGridViewTextBoxColumn();
            label42 = new Label();
            label37 = new Label();
            label38 = new Label();
            label36 = new Label();
            label32 = new Label();
            label33 = new Label();
            label34 = new Label();
            label35 = new Label();
            btnAquireIR = new Button();
            btnTransfer = new Button();
            btnDelete = new Button();
            btnSaveIR = new Button();
            label39 = new Label();
            label31 = new Label();
            label40 = new Label();
            label41 = new Label();
            btnCloseLV = new Button();
            testDate = new DateTimePicker();
            label43 = new Label();
            label45 = new Label();
            label44 = new Label();
            pnlTestParameter = new Panel();
            btnTestParameterOk = new Button();
            grpIR = new GroupBox();
            cmb_prim_sec = new ComboBox();
            label30 = new Label();
            Cmb_sec_e = new ComboBox();
            label29 = new Label();
            cmb_prim_e = new ComboBox();
            label28 = new Label();
            cmbTime = new ComboBox();
            label27 = new Label();
            grpVoltageRatio = new GroupBox();
            cmbVoltage = new ComboBox();
            label26 = new Label();
            grpWindingResistance = new GroupBox();
            cmbIteration = new ComboBox();
            cmbLvCurrent = new ComboBox();
            cmbHvCurrent = new ComboBox();
            txtTolerence = new TextBox();
            txtLVResis = new TextBox();
            label25 = new Label();
            label20 = new Label();
            txtHVResis = new TextBox();
            label24 = new Label();
            label46 = new Label();
            label23 = new Label();
            label17 = new Label();
            label11 = new Label();
            pnlStartLVTest = new Panel();
            btnLvStart = new Button();
            pnlLeftSlider = new ListView();
            imageList2 = new ImageList(components);
            btnRightSlider = new Button();
            pnlRight = new Panel();
            lblsrno_1 = new Label();
            label120 = new Label();
            btnTestingParameter2 = new Button();
            btnSelectTestHv = new Button();
            btnHvStart = new Button();
            GrpSelectHV = new Panel();
            PnlHvSelectedTest2 = new Panel();
            chkAll2 = new CheckBox();
            ChkHV = new CheckBox();
            chkIR = new CheckBox();
            chkll = new CheckBox();
            chkNoLoadLoss = new CheckBox();
            chkiov = new CheckBox();
            CmbTapHV = new ComboBox();
            BtnSelectTestUseHV = new Button();
            label114 = new Label();
            pnlHvTestParameters = new Panel();
            groupBox4 = new GroupBox();
            label113 = new Label();
            label112 = new Label();
            label111 = new Label();
            cmbTimeSourceTest = new ComboBox();
            txtSourcelv = new TextBox();
            txtSourcehv = new TextBox();
            btnShifttoLv = new Button();
            BtnOtherDetails = new Button();
            btnOKhv = new Button();
            groupBox1 = new GroupBox();
            chkctptInduced = new CheckBox();
            label83 = new Label();
            label102 = new Label();
            cmbptRatioInduced = new ComboBox();
            label81 = new Label();
            txtInducedFreq = new TextBox();
            txtInducedTime = new TextBox();
            cmbctRatioInduced = new ComboBox();
            label82 = new Label();
            groupBox2 = new GroupBox();
            chkctptLoadLoss = new CheckBox();
            label103 = new Label();
            cmbptRatioLoadLoss = new ComboBox();
            cmbctRatioLoadLoss = new ComboBox();
            txtLoadLossGuar = new TextBox();
            label105 = new Label();
            label104 = new Label();
            groupBox3 = new GroupBox();
            chkctpt = new CheckBox();
            cmbptRatio = new ComboBox();
            cmbctRatio = new ComboBox();
            label106 = new Label();
            txtGuarNoLoadLossCurr = new TextBox();
            txtGuarNoLoadLoss = new TextBox();
            label107 = new Label();
            label108 = new Label();
            label109 = new Label();
            label110 = new Label();
            pnlHV = new Panel();
            panel5 = new Panel();
            dgvNoloadLoss = new DataGridView();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn15 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn16 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn17 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn18 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn19 = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            label101 = new Label();
            label90 = new Label();
            label89 = new Label();
            label88 = new Label();
            label85 = new Label();
            label84 = new Label();
            txtctr = new TextBox();
            txtptr = new TextBox();
            label47 = new Label();
            label50 = new Label();
            label49 = new Label();
            label56 = new Label();
            label53 = new Label();
            txtFrequency = new TextBox();
            txtTapNo = new TextBox();
            label87 = new Label();
            label86 = new Label();
            label57 = new Label();
            label55 = new Label();
            label54 = new Label();
            label51 = new Label();
            label48 = new Label();
            label52 = new Label();
            panel6 = new Panel();
            dgvLoadLoss = new DataGridView();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn13 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn14 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn20 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn29 = new DataGridViewTextBoxColumn();
            label58 = new Label();
            label59 = new Label();
            label60 = new Label();
            label61 = new Label();
            txtLoadLossTap = new TextBox();
            label98 = new Label();
            label92 = new Label();
            label97 = new Label();
            label65 = new Label();
            label63 = new Label();
            txtLoadLossctr = new TextBox();
            txtLoadLossptr = new TextBox();
            label64 = new Label();
            label66 = new Label();
            label67 = new Label();
            txtLoadLossFreq = new TextBox();
            label68 = new Label();
            label91 = new Label();
            label93 = new Label();
            label94 = new Label();
            label95 = new Label();
            label96 = new Label();
            label62 = new Label();
            panel8 = new Panel();
            label100 = new Label();
            label78 = new Label();
            label99 = new Label();
            label80 = new Label();
            label77 = new Label();
            label79 = new Label();
            label72 = new Label();
            label71 = new Label();
            label75 = new Label();
            label74 = new Label();
            richTextBox1 = new RichTextBox();
            label73 = new Label();
            panel7 = new Panel();
            txtInducedVoltage = new RichTextBox();
            label69 = new Label();
            label70 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            label76 = new Label();
            pnlRightSlider = new ListView();
            imageList1 = new ImageList(components);
            timer1 = new System.Windows.Forms.Timer(components);
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            lblTrip1 = new LabelMsg();
            lblTrip2 = new LabelMsg();
            lblVoltDecreasing = new LabelMsg();
            lblconnect1 = new LabelMsg();
            lblconnect2 = new LabelMsg();
            LblVG = new LabelMsg();
            pnlHeader.SuspendLayout();
            panel9.SuspendLayout();
            pnlNavigation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            pnlLeft.SuspendLayout();
            pnlSelectTest.SuspendLayout();
            PnlSelectTest1.SuspendLayout();
            pnlLvTests.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWindingResistance).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVoltageRatio).BeginInit();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInsulationResistance).BeginInit();
            pnlTestParameter.SuspendLayout();
            grpIR.SuspendLayout();
            grpVoltageRatio.SuspendLayout();
            grpWindingResistance.SuspendLayout();
            pnlStartLVTest.SuspendLayout();
            pnlRight.SuspendLayout();
            GrpSelectHV.SuspendLayout();
            PnlHvSelectedTest2.SuspendLayout();
            pnlHvTestParameters.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            pnlHV.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNoloadLoss).BeginInit();
            label50.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoadLoss).BeginInit();
            label64.SuspendLayout();
            panel8.SuspendLayout();
            panel7.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(76, 175, 80);
            pnlHeader.Controls.Add(panel9);
            pnlHeader.Controls.Add(lblManufacturer);
            pnlHeader.Controls.Add(cmbManufacturer);
            pnlHeader.Controls.Add(lblLotNo);
            pnlHeader.Controls.Add(cmbLotNo);
            pnlHeader.Controls.Add(btnGenerateLot);
            pnlHeader.Controls.Add(btnEditTransformer);
            pnlHeader.Controls.Add(btnPrint);
            pnlHeader.Controls.Add(btnClose);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(5);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(2564, 128);
            pnlHeader.TabIndex = 0;
            // 
            // panel9
            // 
            panel9.BackColor = Color.FromArgb(255, 255, 128);
            panel9.BorderStyle = BorderStyle.FixedSingle;
            panel9.Controls.Add(label118);
            panel9.Controls.Add(Txt_Trafosrno);
            panel9.Controls.Add(label117);
            panel9.Controls.Add(txthv_templatename);
            panel9.Controls.Add(cmbHVsrno);
            panel9.Controls.Add(label116);
            panel9.Controls.Add(Cmbpartno);
            panel9.Controls.Add(label115);
            panel9.Location = new Point(16, 7);
            panel9.Name = "panel9";
            panel9.Size = new Size(2208, 49);
            panel9.TabIndex = 8;
            panel9.Visible = false;
            // 
            // label118
            // 
            label118.AutoSize = true;
            label118.Location = new Point(595, 8);
            label118.Name = "label118";
            label118.Size = new Size(104, 32);
            label118.TabIndex = 7;
            label118.Text = "label118";
            // 
            // Txt_Trafosrno
            // 
            Txt_Trafosrno.Location = new Point(738, 3);
            Txt_Trafosrno.Name = "Txt_Trafosrno";
            Txt_Trafosrno.Size = new Size(257, 39);
            Txt_Trafosrno.TabIndex = 6;
            // 
            // label117
            // 
            label117.AutoSize = true;
            label117.Location = new Point(1672, 8);
            label117.Name = "label117";
            label117.Size = new Size(98, 32);
            label117.TabIndex = 5;
            label117.Text = "Part No.";
            // 
            // txthv_templatename
            // 
            txthv_templatename.Location = new Point(1798, 4);
            txthv_templatename.Name = "txthv_templatename";
            txthv_templatename.Size = new Size(200, 39);
            txthv_templatename.TabIndex = 4;
            // 
            // cmbHVsrno
            // 
            cmbHVsrno.FormattingEnabled = true;
            cmbHVsrno.Location = new Point(1301, 8);
            cmbHVsrno.Name = "cmbHVsrno";
            cmbHVsrno.Size = new Size(242, 40);
            cmbHVsrno.TabIndex = 3;
            cmbHVsrno.SelectedIndexChanged += cmbHVsrno_SelectedIndexChanged;
            // 
            // label116
            // 
            label116.AutoSize = true;
            label116.Location = new Point(1126, 14);
            label116.Name = "label116";
            label116.Size = new Size(169, 32);
            label116.TabIndex = 2;
            label116.Text = "Select Part No.";
            // 
            // Cmbpartno
            // 
            Cmbpartno.FormattingEnabled = true;
            Cmbpartno.Location = new Point(250, 1);
            Cmbpartno.Name = "Cmbpartno";
            Cmbpartno.Size = new Size(242, 40);
            Cmbpartno.TabIndex = 1;
            Cmbpartno.SelectedIndexChanged += Cmbpartno_SelectedIndexChanged;
            // 
            // label115
            // 
            label115.AutoSize = true;
            label115.Location = new Point(75, 7);
            label115.Name = "label115";
            label115.Size = new Size(169, 32);
            label115.TabIndex = 0;
            label115.Text = "Select Part No.";
            // 
            // lblManufacturer
            // 
            lblManufacturer.AutoSize = true;
            lblManufacturer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblManufacturer.ForeColor = Color.White;
            lblManufacturer.Location = new Point(20, 24);
            lblManufacturer.Margin = new Padding(5, 0, 5, 0);
            lblManufacturer.Name = "lblManufacturer";
            lblManufacturer.Size = new Size(192, 37);
            lblManufacturer.TabIndex = 0;
            lblManufacturer.Text = "Manufacturer";
            // 
            // cmbManufacturer
            // 
            cmbManufacturer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbManufacturer.Font = new Font("Segoe UI", 9F);
            cmbManufacturer.Location = new Point(222, 25);
            cmbManufacturer.Margin = new Padding(5);
            cmbManufacturer.Name = "cmbManufacturer";
            cmbManufacturer.Size = new Size(272, 40);
            cmbManufacturer.TabIndex = 1;
            // 
            // lblLotNo
            // 
            lblLotNo.AutoSize = true;
            lblLotNo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLotNo.ForeColor = Color.White;
            lblLotNo.Location = new Point(504, 24);
            lblLotNo.Margin = new Padding(5, 0, 5, 0);
            lblLotNo.Name = "lblLotNo";
            lblLotNo.Size = new Size(104, 37);
            lblLotNo.TabIndex = 2;
            lblLotNo.Text = "Lot No";
            // 
            // cmbLotNo
            // 
            cmbLotNo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLotNo.Font = new Font("Segoe UI", 9F);
            cmbLotNo.Items.AddRange(new object[] { "1", "2", "3", "4", "5" });
            cmbLotNo.Location = new Point(631, 21);
            cmbLotNo.Margin = new Padding(5);
            cmbLotNo.Name = "cmbLotNo";
            cmbLotNo.Size = new Size(241, 40);
            cmbLotNo.TabIndex = 3;
            cmbLotNo.SelectedIndexChanged += cmbLotNo_SelectedIndexChanged;
            // 
            // btnGenerateLot
            // 
            btnGenerateLot.BackColor = Color.FromArgb(244, 67, 54);
            btnGenerateLot.FlatStyle = FlatStyle.Flat;
            btnGenerateLot.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGenerateLot.ForeColor = Color.White;
            btnGenerateLot.Location = new Point(1139, 62);
            btnGenerateLot.Margin = new Padding(5);
            btnGenerateLot.Name = "btnGenerateLot";
            btnGenerateLot.Size = new Size(195, 56);
            btnGenerateLot.TabIndex = 4;
            btnGenerateLot.Text = "Generate Lot";
            btnGenerateLot.UseVisualStyleBackColor = false;
            // 
            // btnEditTransformer
            // 
            btnEditTransformer.BackColor = Color.FromArgb(244, 67, 54);
            btnEditTransformer.FlatStyle = FlatStyle.Flat;
            btnEditTransformer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditTransformer.ForeColor = Color.White;
            btnEditTransformer.Location = new Point(1350, 62);
            btnEditTransformer.Margin = new Padding(5);
            btnEditTransformer.Name = "btnEditTransformer";
            btnEditTransformer.Size = new Size(195, 56);
            btnEditTransformer.TabIndex = 5;
            btnEditTransformer.Text = "Edit Transformer";
            btnEditTransformer.UseVisualStyleBackColor = false;
            btnEditTransformer.Click += btnEditTransformer_Click_1;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.FromArgb(244, 67, 54);
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(1561, 62);
            btnPrint.Margin = new Padding(5);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(130, 56);
            btnPrint.TabIndex = 6;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(244, 67, 54);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(1707, 62);
            btnClose.Margin = new Padding(5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(130, 56);
            btnClose.TabIndex = 7;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // pnlNavigation
            // 
            pnlNavigation.BackColor = Color.FromArgb(248, 250, 252);
            pnlNavigation.Controls.Add(btnWindingResistance);
            pnlNavigation.Controls.Add(btnVoltageRatio);
            pnlNavigation.Controls.Add(btnInsulationResistance);
            pnlNavigation.Controls.Add(btnNoLoadLoss);
            pnlNavigation.Controls.Add(btnLoadLoss);
            pnlNavigation.Controls.Add(btnIOVTest);
            pnlNavigation.Controls.Add(btnHVTest);
            pnlNavigation.Dock = DockStyle.Top;
            pnlNavigation.Location = new Point(0, 128);
            pnlNavigation.Margin = new Padding(5);
            pnlNavigation.Name = "pnlNavigation";
            pnlNavigation.Size = new Size(2564, 96);
            pnlNavigation.TabIndex = 1;
            // 
            // btnWindingResistance
            // 
            btnWindingResistance.BackColor = Color.FromArgb(33, 150, 243);
            btnWindingResistance.FlatStyle = FlatStyle.Flat;
            btnWindingResistance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnWindingResistance.ForeColor = Color.White;
            btnWindingResistance.Location = new Point(16, 16);
            btnWindingResistance.Margin = new Padding(5);
            btnWindingResistance.Name = "btnWindingResistance";
            btnWindingResistance.Size = new Size(244, 64);
            btnWindingResistance.TabIndex = 0;
            btnWindingResistance.Text = "Winding Resistance";
            btnWindingResistance.UseVisualStyleBackColor = false;
            // 
            // btnVoltageRatio
            // 
            btnVoltageRatio.BackColor = Color.FromArgb(33, 150, 243);
            btnVoltageRatio.FlatStyle = FlatStyle.Flat;
            btnVoltageRatio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVoltageRatio.ForeColor = Color.White;
            btnVoltageRatio.Location = new Point(276, 16);
            btnVoltageRatio.Margin = new Padding(5);
            btnVoltageRatio.Name = "btnVoltageRatio";
            btnVoltageRatio.Size = new Size(244, 64);
            btnVoltageRatio.TabIndex = 1;
            btnVoltageRatio.Text = "Voltage Ratio";
            btnVoltageRatio.UseVisualStyleBackColor = false;
            // 
            // btnInsulationResistance
            // 
            btnInsulationResistance.BackColor = Color.FromArgb(33, 150, 243);
            btnInsulationResistance.FlatStyle = FlatStyle.Flat;
            btnInsulationResistance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnInsulationResistance.ForeColor = Color.White;
            btnInsulationResistance.Location = new Point(536, 16);
            btnInsulationResistance.Margin = new Padding(5);
            btnInsulationResistance.Name = "btnInsulationResistance";
            btnInsulationResistance.Size = new Size(244, 64);
            btnInsulationResistance.TabIndex = 2;
            btnInsulationResistance.Text = "Insulation Resistance";
            btnInsulationResistance.UseVisualStyleBackColor = false;
            // 
            // btnNoLoadLoss
            // 
            btnNoLoadLoss.BackColor = Color.FromArgb(33, 150, 243);
            btnNoLoadLoss.FlatStyle = FlatStyle.Flat;
            btnNoLoadLoss.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNoLoadLoss.ForeColor = Color.White;
            btnNoLoadLoss.Location = new Point(796, 16);
            btnNoLoadLoss.Margin = new Padding(5);
            btnNoLoadLoss.Name = "btnNoLoadLoss";
            btnNoLoadLoss.Size = new Size(244, 64);
            btnNoLoadLoss.TabIndex = 3;
            btnNoLoadLoss.Text = "No Load Loss";
            btnNoLoadLoss.UseVisualStyleBackColor = false;
            // 
            // btnLoadLoss
            // 
            btnLoadLoss.BackColor = Color.FromArgb(33, 150, 243);
            btnLoadLoss.FlatStyle = FlatStyle.Flat;
            btnLoadLoss.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLoadLoss.ForeColor = Color.White;
            btnLoadLoss.Location = new Point(1056, 16);
            btnLoadLoss.Margin = new Padding(5);
            btnLoadLoss.Name = "btnLoadLoss";
            btnLoadLoss.Size = new Size(244, 64);
            btnLoadLoss.TabIndex = 4;
            btnLoadLoss.Text = "Load Loss";
            btnLoadLoss.UseVisualStyleBackColor = false;
            // 
            // btnIOVTest
            // 
            btnIOVTest.BackColor = Color.FromArgb(33, 150, 243);
            btnIOVTest.FlatStyle = FlatStyle.Flat;
            btnIOVTest.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnIOVTest.ForeColor = Color.White;
            btnIOVTest.Location = new Point(1316, 16);
            btnIOVTest.Margin = new Padding(5);
            btnIOVTest.Name = "btnIOVTest";
            btnIOVTest.Size = new Size(244, 64);
            btnIOVTest.TabIndex = 5;
            btnIOVTest.Text = "IOV Test";
            btnIOVTest.UseVisualStyleBackColor = false;
            // 
            // btnHVTest
            // 
            btnHVTest.BackColor = Color.FromArgb(33, 150, 243);
            btnHVTest.FlatStyle = FlatStyle.Flat;
            btnHVTest.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHVTest.ForeColor = Color.White;
            btnHVTest.Location = new Point(1576, 16);
            btnHVTest.Margin = new Padding(5);
            btnHVTest.Name = "btnHVTest";
            btnHVTest.Size = new Size(244, 64);
            btnHVTest.TabIndex = 6;
            btnHVTest.Text = "HV Test";
            btnHVTest.UseVisualStyleBackColor = false;
            // 
            // splitContainer
            // 
            splitContainer.BackColor = Color.FromArgb(224, 224, 224);
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Location = new Point(0, 224);
            splitContainer.Margin = new Padding(5);
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(btnToggleSplitter);
            splitContainer.Panel1.Controls.Add(pnlLeft);
            splitContainer.Panel1.Controls.Add(pnlLeftSlider);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(btnRightSlider);
            splitContainer.Panel2.Controls.Add(pnlRight);
            splitContainer.Panel2.Controls.Add(pnlRightSlider);
            splitContainer.Size = new Size(2564, 1168);
            splitContainer.SplitterDistance = 1282;
            splitContainer.SplitterWidth = 13;
            splitContainer.TabIndex = 2;
            // 
            // btnToggleSplitter
            // 
            btnToggleSplitter.BackColor = Color.FromArgb(76, 175, 80);
            btnToggleSplitter.Cursor = Cursors.Hand;
            btnToggleSplitter.FlatAppearance.BorderSize = 0;
            btnToggleSplitter.FlatStyle = FlatStyle.Flat;
            btnToggleSplitter.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnToggleSplitter.ForeColor = Color.White;
            btnToggleSplitter.Location = new Point(200, 420);
            btnToggleSplitter.Margin = new Padding(5);
            btnToggleSplitter.Name = "btnToggleSplitter";
            btnToggleSplitter.Size = new Size(50, 65);
            btnToggleSplitter.TabIndex = 2;
            btnToggleSplitter.Text = "◀";
            btnToggleSplitter.UseVisualStyleBackColor = false;
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(250, 248, 240);
            pnlLeft.BorderStyle = BorderStyle.FixedSingle;
            pnlLeft.Controls.Add(LblMsg);
            pnlLeft.Controls.Add(btnSelectTest);
            pnlLeft.Controls.Add(btnTestingParameter);
            pnlLeft.Controls.Add(pnlSelectTest);
            pnlLeft.Controls.Add(pnlLvTests);
            pnlLeft.Controls.Add(pnlTestParameter);
            pnlLeft.Controls.Add(pnlStartLVTest);
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Location = new Point(200, 0);
            pnlLeft.Margin = new Padding(5);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(16);
            pnlLeft.Size = new Size(1082, 1168);
            pnlLeft.TabIndex = 0;
            // 
            // LblMsg
            // 
            LblMsg.AutoSize = true;
            LblMsg.Location = new Point(57, 18);
            LblMsg.Name = "LblMsg";
            LblMsg.Size = new Size(104, 32);
            LblMsg.TabIndex = 44;
            LblMsg.Text = "label116";
            LblMsg.Visible = false;
            // 
            // btnSelectTest
            // 
            btnSelectTest.BackColor = Color.FromArgb(33, 150, 243);
            btnSelectTest.FlatStyle = FlatStyle.Flat;
            btnSelectTest.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSelectTest.ForeColor = Color.White;
            btnSelectTest.Location = new Point(563, 21);
            btnSelectTest.Margin = new Padding(5);
            btnSelectTest.Name = "btnSelectTest";
            btnSelectTest.Size = new Size(233, 55);
            btnSelectTest.TabIndex = 39;
            btnSelectTest.Text = "Select Test";
            btnSelectTest.UseVisualStyleBackColor = false;
            btnSelectTest.Click += btnSelectTest_Click;
            // 
            // btnTestingParameter
            // 
            btnTestingParameter.BackColor = Color.FromArgb(33, 150, 243);
            btnTestingParameter.FlatStyle = FlatStyle.Flat;
            btnTestingParameter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTestingParameter.ForeColor = Color.White;
            btnTestingParameter.Location = new Point(307, 21);
            btnTestingParameter.Margin = new Padding(5);
            btnTestingParameter.Name = "btnTestingParameter";
            btnTestingParameter.Size = new Size(233, 55);
            btnTestingParameter.TabIndex = 39;
            btnTestingParameter.Text = "Testing Parameter";
            btnTestingParameter.UseVisualStyleBackColor = false;
            btnTestingParameter.Visible = false;
            btnTestingParameter.Click += btnTestingParameter_Click;
            // 
            // pnlSelectTest
            // 
            pnlSelectTest.BorderStyle = BorderStyle.FixedSingle;
            pnlSelectTest.Controls.Add(PnlSelectTest1);
            pnlSelectTest.Controls.Add(cmbTapLV);
            pnlSelectTest.Controls.Add(btnOk);
            pnlSelectTest.Controls.Add(Label26_LV);
            pnlSelectTest.Location = new Point(63, 310);
            pnlSelectTest.Name = "pnlSelectTest";
            pnlSelectTest.Size = new Size(793, 527);
            pnlSelectTest.TabIndex = 42;
            pnlSelectTest.Visible = false;
            // 
            // PnlSelectTest1
            // 
            PnlSelectTest1.Controls.Add(ChkAll1);
            PnlSelectTest1.Controls.Add(chkVector_1);
            PnlSelectTest1.Controls.Add(ChkVoltage);
            PnlSelectTest1.Controls.Add(ChkInsulation);
            PnlSelectTest1.Controls.Add(ChkWinding);
            PnlSelectTest1.Controls.Add(ChkVector);
            PnlSelectTest1.Location = new Point(39, 82);
            PnlSelectTest1.Name = "PnlSelectTest1";
            PnlSelectTest1.Size = new Size(713, 330);
            PnlSelectTest1.TabIndex = 32;
            // 
            // ChkAll1
            // 
            ChkAll1.AutoSize = true;
            ChkAll1.Checked = true;
            ChkAll1.CheckState = CheckState.Checked;
            ChkAll1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ChkAll1.Location = new Point(9, -6);
            ChkAll1.Name = "ChkAll1";
            ChkAll1.Size = new Size(87, 36);
            ChkAll1.TabIndex = 0;
            ChkAll1.Text = "ALL";
            ChkAll1.UseVisualStyleBackColor = true;
            ChkAll1.CheckedChanged += ChkAll1_CheckedChanged;
            // 
            // chkVector_1
            // 
            chkVector_1.AutoSize = true;
            chkVector_1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkVector_1.Location = new Point(54, 266);
            chkVector_1.Name = "chkVector_1";
            chkVector_1.Size = new Size(374, 36);
            chkVector_1.TabIndex = 4;
            chkVector_1.Text = "Vector Voltage Displacement";
            chkVector_1.UseVisualStyleBackColor = true;
            chkVector_1.Visible = false;
            // 
            // ChkVoltage
            // 
            ChkVoltage.AutoSize = true;
            ChkVoltage.Checked = true;
            ChkVoltage.CheckState = CheckState.Checked;
            ChkVoltage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ChkVoltage.Location = new Point(54, 107);
            ChkVoltage.Name = "ChkVoltage";
            ChkVoltage.Size = new Size(394, 36);
            ChkVoltage.TabIndex = 6;
            ChkVoltage.Text = "Measurement of Voltage Ratio";
            ChkVoltage.UseVisualStyleBackColor = true;
            // 
            // ChkInsulation
            // 
            ChkInsulation.AutoSize = true;
            ChkInsulation.Checked = true;
            ChkInsulation.CheckState = CheckState.Checked;
            ChkInsulation.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ChkInsulation.Location = new Point(54, 213);
            ChkInsulation.Name = "ChkInsulation";
            ChkInsulation.Size = new Size(482, 36);
            ChkInsulation.TabIndex = 8;
            ChkInsulation.Text = "Measurement of Insulation Resistance";
            ChkInsulation.UseVisualStyleBackColor = true;
            // 
            // ChkWinding
            // 
            ChkWinding.AutoSize = true;
            ChkWinding.Checked = true;
            ChkWinding.CheckState = CheckState.Checked;
            ChkWinding.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ChkWinding.Location = new Point(54, 54);
            ChkWinding.Name = "ChkWinding";
            ChkWinding.Size = new Size(517, 36);
            ChkWinding.TabIndex = 5;
            ChkWinding.Text = "Measurement of Winding Resistance Test";
            ChkWinding.UseVisualStyleBackColor = true;
            ChkWinding.CheckedChanged += ChkWinding_CheckedChanged;
            // 
            // ChkVector
            // 
            ChkVector.AutoSize = true;
            ChkVector.Checked = true;
            ChkVector.CheckState = CheckState.Checked;
            ChkVector.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ChkVector.Location = new Point(89, 160);
            ChkVector.Name = "ChkVector";
            ChkVector.Size = new Size(509, 36);
            ChkVector.TabIndex = 3;
            ChkVector.Text = "Voltage Group from Voltage Ratio Meter";
            ChkVector.UseVisualStyleBackColor = true;
            // 
            // cmbTapLV
            // 
            cmbTapLV.FormattingEnabled = true;
            cmbTapLV.Location = new Point(360, 18);
            cmbTapLV.Name = "cmbTapLV";
            cmbTapLV.Size = new Size(172, 40);
            cmbTapLV.TabIndex = 2;
            cmbTapLV.Visible = false;
            cmbTapLV.SelectedIndexChanged += cmbTapLV_SelectedIndexChanged;
            // 
            // btnOk
            // 
            btnOk.BackColor = Color.FromArgb(33, 150, 243);
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnOk.ForeColor = Color.White;
            btnOk.Location = new Point(343, 442);
            btnOk.Margin = new Padding(5);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(110, 64);
            btnOk.TabIndex = 31;
            btnOk.Text = "OK";
            btnOk.UseVisualStyleBackColor = false;
            btnOk.Click += btnOk_Click;
            // 
            // Label26_LV
            // 
            Label26_LV.AutoSize = true;
            Label26_LV.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Label26_LV.Location = new Point(236, 22);
            Label26_LV.Name = "Label26_LV";
            Label26_LV.Size = new Size(102, 32);
            Label26_LV.TabIndex = 0;
            Label26_LV.Text = "Tap No.";
            Label26_LV.Visible = false;
            // 
            // pnlLvTests
            // 
            pnlLvTests.BorderStyle = BorderStyle.FixedSingle;
            pnlLvTests.Controls.Add(panel1);
            pnlLvTests.Controls.Add(panel2);
            pnlLvTests.Controls.Add(panel4);
            pnlLvTests.Controls.Add(btnCloseLV);
            pnlLvTests.Controls.Add(testDate);
            pnlLvTests.Controls.Add(label43);
            pnlLvTests.Controls.Add(label45);
            pnlLvTests.Controls.Add(label44);
            pnlLvTests.Location = new Point(27, 115);
            pnlLvTests.Name = "pnlLvTests";
            pnlLvTests.Size = new Size(962, 1103);
            pnlLvTests.TabIndex = 40;
            pnlLvTests.Visible = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(label21);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(btnAquire);
            panel1.Controls.Add(btnSave);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(dgvWindingResistance);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label6);
            panel1.Location = new Point(13, 109);
            panel1.Name = "panel1";
            panel1.Size = new Size(912, 292);
            panel1.TabIndex = 30;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            label21.Location = new Point(9, 14);
            label21.Name = "label21";
            label21.Size = new Size(451, 45);
            label21.TabIndex = 30;
            label21.Text = "Winding Resistance Test";
            // 
            // label9
            // 
            label9.BorderStyle = BorderStyle.FixedSingle;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label9.Location = new Point(653, 116);
            label9.Name = "label9";
            label9.Size = new Size(116, 33);
            label9.TabIndex = 1;
            label9.Text = "2V-2N";
            // 
            // btnAquire
            // 
            btnAquire.BackColor = Color.FromArgb(33, 150, 243);
            btnAquire.FlatStyle = FlatStyle.Flat;
            btnAquire.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAquire.ForeColor = Color.White;
            btnAquire.Location = new Point(22, 221);
            btnAquire.Margin = new Padding(5);
            btnAquire.Name = "btnAquire";
            btnAquire.Size = new Size(139, 43);
            btnAquire.TabIndex = 29;
            btnAquire.Text = "Aquire";
            btnAquire.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(33, 150, 243);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(200, 221);
            btnSave.Margin = new Padding(5);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(139, 43);
            btnSave.TabIndex = 29;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.BackColor = Color.FromArgb(250, 248, 240);
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(7, 84);
            label1.Name = "label1";
            label1.Size = new Size(86, 66);
            label1.TabIndex = 1;
            label1.Text = "Tap\r\nNo.";
            // 
            // label3
            // 
            label3.BorderStyle = BorderStyle.FixedSingle;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(189, 84);
            label3.Name = "label3";
            label3.Size = new Size(348, 33);
            label3.TabIndex = 1;
            label3.Text = "HV Resistance (Ω)";
            // 
            // dgvWindingResistance
            // 
            dgvWindingResistance.AllowUserToAddRows = false;
            dgvWindingResistance.AllowUserToDeleteRows = false;
            dgvWindingResistance.AllowUserToResizeColumns = false;
            dgvWindingResistance.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.White;
            dgvWindingResistance.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvWindingResistance.BackgroundColor = Color.White;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvWindingResistance.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvWindingResistance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWindingResistance.ColumnHeadersVisible = false;
            dgvWindingResistance.Columns.AddRange(new DataGridViewColumn[] { Tap, Temp, HVU, HVVW, HVWU, LVUN, LVVN, LVWN });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvWindingResistance.DefaultCellStyle = dataGridViewCellStyle3;
            dgvWindingResistance.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvWindingResistance.GridColor = SystemColors.ControlDark;
            dgvWindingResistance.Location = new Point(7, 150);
            dgvWindingResistance.Name = "dgvWindingResistance";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvWindingResistance.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvWindingResistance.RowHeadersVisible = false;
            dgvWindingResistance.RowHeadersWidth = 82;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.ForeColor = Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = Color.White;
            dataGridViewCellStyle5.SelectionForeColor = Color.Black;
            dgvWindingResistance.RowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvWindingResistance.RowTemplate.Height = 22;
            dgvWindingResistance.ScrollBars = ScrollBars.None;
            dgvWindingResistance.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvWindingResistance.Size = new Size(878, 50);
            dgvWindingResistance.TabIndex = 0;
            // 
            // Tap
            // 
            Tap.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Tap.FillWeight = 10F;
            Tap.HeaderText = "Tap";
            Tap.MinimumWidth = 10;
            Tap.Name = "Tap";
            Tap.Resizable = DataGridViewTriState.False;
            Tap.Width = 56;
            // 
            // Temp
            // 
            Temp.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Temp.HeaderText = "Temp";
            Temp.MinimumWidth = 10;
            Temp.Name = "Temp";
            Temp.Width = 80;
            // 
            // HVU
            // 
            HVU.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            HVU.HeaderText = "1U";
            HVU.MinimumWidth = 10;
            HVU.Name = "HVU";
            HVU.Width = 90;
            // 
            // HVVW
            // 
            HVVW.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            HVVW.HeaderText = "HVVW";
            HVVW.MinimumWidth = 10;
            HVVW.Name = "HVVW";
            HVVW.Width = 90;
            // 
            // HVWU
            // 
            HVWU.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            HVWU.HeaderText = "HVWU";
            HVWU.MinimumWidth = 10;
            HVWU.Name = "HVWU";
            HVWU.Width = 90;
            // 
            // LVUN
            // 
            LVUN.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            LVUN.HeaderText = "LVUN";
            LVUN.MinimumWidth = 10;
            LVUN.Name = "LVUN";
            LVUN.Width = 90;
            // 
            // LVVN
            // 
            LVVN.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            LVVN.HeaderText = "LVVN";
            LVVN.MinimumWidth = 10;
            LVVN.Name = "LVVN";
            LVVN.Width = 90;
            // 
            // LVWN
            // 
            LVWN.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            LVWN.HeaderText = "LVWN";
            LVWN.MinimumWidth = 10;
            LVWN.Name = "LVWN";
            LVWN.Width = 90;
            // 
            // label4
            // 
            label4.BorderStyle = BorderStyle.FixedSingle;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(189, 117);
            label4.Name = "label4";
            label4.Size = new Size(116, 33);
            label4.TabIndex = 1;
            label4.Text = "1U-1V";
            // 
            // label2
            // 
            label2.BorderStyle = BorderStyle.FixedSingle;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(93, 84);
            label2.Name = "label2";
            label2.Size = new Size(96, 66);
            label2.TabIndex = 1;
            label2.Text = "Temp.\r\n   (C)";
            // 
            // label7
            // 
            label7.BorderStyle = BorderStyle.FixedSingle;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.Location = new Point(537, 84);
            label7.Name = "label7";
            label7.Size = new Size(348, 33);
            label7.TabIndex = 1;
            label7.Text = "LV Resistance (mΩ)";
            // 
            // label10
            // 
            label10.BorderStyle = BorderStyle.FixedSingle;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label10.Location = new Point(769, 116);
            label10.Name = "label10";
            label10.Size = new Size(116, 33);
            label10.TabIndex = 1;
            label10.Text = "2W-2N";
            // 
            // label5
            // 
            label5.BorderStyle = BorderStyle.FixedSingle;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(305, 118);
            label5.Name = "label5";
            label5.Size = new Size(116, 33);
            label5.TabIndex = 1;
            label5.Text = "1V-1W";
            // 
            // label8
            // 
            label8.BorderStyle = BorderStyle.FixedSingle;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label8.Location = new Point(537, 118);
            label8.Name = "label8";
            label8.Size = new Size(116, 33);
            label8.TabIndex = 1;
            label8.Text = "2U-2N";
            // 
            // label6
            // 
            label6.BorderStyle = BorderStyle.FixedSingle;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.Location = new Point(421, 118);
            label6.Name = "label6";
            label6.Size = new Size(116, 33);
            label6.TabIndex = 1;
            label6.Text = "1W-1U";
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvVoltageRatio);
            panel2.Controls.Add(lblRatio);
            panel2.Controls.Add(label19);
            panel2.Controls.Add(label15);
            panel2.Controls.Add(label13);
            panel2.Controls.Add(label22);
            panel2.Controls.Add(lbllvVoltage);
            panel2.Controls.Add(lblhvVoltage);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(label12);
            panel2.Controls.Add(label14);
            panel2.Controls.Add(label16);
            panel2.Controls.Add(label18);
            panel2.Location = new Point(29, 429);
            panel2.Name = "panel2";
            panel2.Size = new Size(896, 282);
            panel2.TabIndex = 31;
            // 
            // dgvVoltageRatio
            // 
            dgvVoltageRatio.AllowUserToAddRows = false;
            dgvVoltageRatio.AllowUserToDeleteRows = false;
            dgvVoltageRatio.AllowUserToResizeColumns = false;
            dgvVoltageRatio.AllowUserToResizeRows = false;
            dataGridViewCellStyle6.BackColor = Color.White;
            dgvVoltageRatio.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            dgvVoltageRatio.BackgroundColor = Color.White;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = SystemColors.Control;
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle7.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            dgvVoltageRatio.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgvVoltageRatio.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVoltageRatio.ColumnHeadersVisible = false;
            dgvVoltageRatio.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn28, dataGridViewTextBoxColumn30, dataGridViewTextBoxColumn31, dataGridViewTextBoxColumn32, dataGridViewTextBoxColumn36, dataGridViewTextBoxColumn37, dataGridViewTextBoxColumn38 });
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = SystemColors.Window;
            dataGridViewCellStyle8.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dgvVoltageRatio.DefaultCellStyle = dataGridViewCellStyle8;
            dgvVoltageRatio.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvVoltageRatio.GridColor = SystemColors.ControlDark;
            dgvVoltageRatio.Location = new Point(7, 137);
            dgvVoltageRatio.Name = "dgvVoltageRatio";
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = SystemColors.Control;
            dataGridViewCellStyle9.Font = new Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle9.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
            dgvVoltageRatio.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dgvVoltageRatio.RowHeadersVisible = false;
            dgvVoltageRatio.RowHeadersWidth = 82;
            dataGridViewCellStyle10.BackColor = Color.White;
            dataGridViewCellStyle10.ForeColor = Color.Black;
            dataGridViewCellStyle10.SelectionBackColor = Color.White;
            dataGridViewCellStyle10.SelectionForeColor = Color.Black;
            dgvVoltageRatio.RowsDefaultCellStyle = dataGridViewCellStyle10;
            dgvVoltageRatio.RowTemplate.Height = 22;
            dgvVoltageRatio.ScrollBars = ScrollBars.None;
            dgvVoltageRatio.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvVoltageRatio.Size = new Size(859, 50);
            dgvVoltageRatio.TabIndex = 35;
            // 
            // dataGridViewTextBoxColumn28
            // 
            dataGridViewTextBoxColumn28.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn28.FillWeight = 10F;
            dataGridViewTextBoxColumn28.HeaderText = "Tap";
            dataGridViewTextBoxColumn28.MinimumWidth = 10;
            dataGridViewTextBoxColumn28.Name = "dataGridViewTextBoxColumn28";
            dataGridViewTextBoxColumn28.Resizable = DataGridViewTriState.False;
            dataGridViewTextBoxColumn28.Width = 56;
            // 
            // dataGridViewTextBoxColumn30
            // 
            dataGridViewTextBoxColumn30.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn30.HeaderText = "1U";
            dataGridViewTextBoxColumn30.MinimumWidth = 10;
            dataGridViewTextBoxColumn30.Name = "dataGridViewTextBoxColumn30";
            dataGridViewTextBoxColumn30.Width = 90;
            // 
            // dataGridViewTextBoxColumn31
            // 
            dataGridViewTextBoxColumn31.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn31.HeaderText = "HVVW";
            dataGridViewTextBoxColumn31.MinimumWidth = 10;
            dataGridViewTextBoxColumn31.Name = "dataGridViewTextBoxColumn31";
            dataGridViewTextBoxColumn31.Width = 90;
            // 
            // dataGridViewTextBoxColumn32
            // 
            dataGridViewTextBoxColumn32.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn32.HeaderText = "HVWU";
            dataGridViewTextBoxColumn32.MinimumWidth = 10;
            dataGridViewTextBoxColumn32.Name = "dataGridViewTextBoxColumn32";
            dataGridViewTextBoxColumn32.Width = 90;
            // 
            // dataGridViewTextBoxColumn36
            // 
            dataGridViewTextBoxColumn36.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn36.HeaderText = "LVUN";
            dataGridViewTextBoxColumn36.MinimumWidth = 10;
            dataGridViewTextBoxColumn36.Name = "dataGridViewTextBoxColumn36";
            dataGridViewTextBoxColumn36.Width = 90;
            // 
            // dataGridViewTextBoxColumn37
            // 
            dataGridViewTextBoxColumn37.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn37.HeaderText = "LVVN";
            dataGridViewTextBoxColumn37.MinimumWidth = 10;
            dataGridViewTextBoxColumn37.Name = "dataGridViewTextBoxColumn37";
            dataGridViewTextBoxColumn37.Width = 90;
            // 
            // dataGridViewTextBoxColumn38
            // 
            dataGridViewTextBoxColumn38.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn38.HeaderText = "LVWN";
            dataGridViewTextBoxColumn38.MinimumWidth = 10;
            dataGridViewTextBoxColumn38.Name = "dataGridViewTextBoxColumn38";
            dataGridViewTextBoxColumn38.Width = 90;
            // 
            // lblRatio
            // 
            lblRatio.BorderStyle = BorderStyle.FixedSingle;
            lblRatio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRatio.Location = new Point(713, 71);
            lblRatio.Name = "lblRatio";
            lblRatio.Size = new Size(153, 66);
            lblRatio.TabIndex = 34;
            lblRatio.Text = "Calculated Ratio";
            lblRatio.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label19
            // 
            label19.BorderStyle = BorderStyle.FixedSingle;
            label19.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label19.Location = new Point(297, 104);
            label19.Name = "label19";
            label19.Size = new Size(110, 33);
            label19.TabIndex = 33;
            label19.Text = "2W-2N";
            // 
            // label15
            // 
            label15.BorderStyle = BorderStyle.FixedSingle;
            label15.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label15.Location = new Point(187, 104);
            label15.Name = "label15";
            label15.Size = new Size(110, 33);
            label15.TabIndex = 33;
            label15.Text = "2V-2N";
            // 
            // label13
            // 
            label13.BorderStyle = BorderStyle.FixedSingle;
            label13.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label13.Location = new Point(77, 104);
            label13.Name = "label13";
            label13.Size = new Size(110, 33);
            label13.TabIndex = 32;
            label13.Text = "2U-2N";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            label22.Location = new Point(11, 4);
            label22.Name = "label22";
            label22.Size = new Size(342, 45);
            label22.TabIndex = 31;
            label22.Text = "Voltage Ratio Test";
            // 
            // lbllvVoltage
            // 
            lbllvVoltage.BorderStyle = BorderStyle.FixedSingle;
            lbllvVoltage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbllvVoltage.Location = new Point(560, 71);
            lbllvVoltage.Name = "lbllvVoltage";
            lbllvVoltage.Size = new Size(153, 66);
            lbllvVoltage.TabIndex = 1;
            lbllvVoltage.Text = "LV VOltage";
            lbllvVoltage.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblhvVoltage
            // 
            lblhvVoltage.BorderStyle = BorderStyle.FixedSingle;
            lblhvVoltage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblhvVoltage.Location = new Point(407, 71);
            lblhvVoltage.Name = "lblhvVoltage";
            lblhvVoltage.Size = new Size(153, 66);
            lblhvVoltage.TabIndex = 1;
            lblhvVoltage.Text = "HV Voltage";
            lblhvVoltage.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(33, 150, 243);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(22, 208);
            button1.Margin = new Padding(5);
            button1.Name = "button1";
            button1.Size = new Size(139, 43);
            button1.TabIndex = 29;
            button1.Text = "Aquire";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(33, 150, 243);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(200, 208);
            button2.Margin = new Padding(5);
            button2.Name = "button2";
            button2.Size = new Size(139, 43);
            button2.TabIndex = 29;
            button2.Text = "Save";
            button2.UseVisualStyleBackColor = false;
            // 
            // label12
            // 
            label12.BackColor = Color.FromArgb(250, 248, 240);
            label12.BorderStyle = BorderStyle.FixedSingle;
            label12.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label12.Location = new Point(7, 71);
            label12.Name = "label12";
            label12.Size = new Size(70, 66);
            label12.TabIndex = 1;
            label12.Text = "Tap\r\nNo.";
            // 
            // label14
            // 
            label14.BorderStyle = BorderStyle.FixedSingle;
            label14.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label14.Location = new Point(77, 71);
            label14.Name = "label14";
            label14.Size = new Size(110, 33);
            label14.TabIndex = 1;
            label14.Text = "1U-1V";
            // 
            // label16
            // 
            label16.BorderStyle = BorderStyle.FixedSingle;
            label16.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label16.Location = new Point(297, 71);
            label16.Name = "label16";
            label16.Size = new Size(110, 33);
            label16.TabIndex = 1;
            label16.Text = "1W-1U";
            // 
            // label18
            // 
            label18.BorderStyle = BorderStyle.FixedSingle;
            label18.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label18.Location = new Point(187, 71);
            label18.Name = "label18";
            label18.Size = new Size(110, 33);
            label18.TabIndex = 1;
            label18.Text = "1V-1W";
            // 
            // panel4
            // 
            panel4.Controls.Add(dgvInsulationResistance);
            panel4.Controls.Add(label42);
            panel4.Controls.Add(label37);
            panel4.Controls.Add(label38);
            panel4.Controls.Add(label36);
            panel4.Controls.Add(label32);
            panel4.Controls.Add(label33);
            panel4.Controls.Add(label34);
            panel4.Controls.Add(label35);
            panel4.Controls.Add(btnAquireIR);
            panel4.Controls.Add(btnTransfer);
            panel4.Controls.Add(btnDelete);
            panel4.Controls.Add(btnSaveIR);
            panel4.Controls.Add(label39);
            panel4.Controls.Add(label31);
            panel4.Controls.Add(label40);
            panel4.Controls.Add(label41);
            panel4.Location = new Point(29, 744);
            panel4.Name = "panel4";
            panel4.Size = new Size(759, 325);
            panel4.TabIndex = 36;
            // 
            // dgvInsulationResistance
            // 
            dgvInsulationResistance.AllowUserToAddRows = false;
            dgvInsulationResistance.AllowUserToDeleteRows = false;
            dgvInsulationResistance.AllowUserToResizeColumns = false;
            dgvInsulationResistance.AllowUserToResizeRows = false;
            dataGridViewCellStyle11.BackColor = Color.White;
            dgvInsulationResistance.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle11;
            dgvInsulationResistance.BackgroundColor = Color.White;
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = SystemColors.Control;
            dataGridViewCellStyle12.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle12.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle12.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.True;
            dgvInsulationResistance.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle12;
            dgvInsulationResistance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInsulationResistance.ColumnHeadersVisible = false;
            dgvInsulationResistance.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn39 });
            dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle13.BackColor = SystemColors.Window;
            dataGridViewCellStyle13.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            dataGridViewCellStyle13.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle13.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle13.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = DataGridViewTriState.False;
            dgvInsulationResistance.DefaultCellStyle = dataGridViewCellStyle13;
            dgvInsulationResistance.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvInsulationResistance.GridColor = SystemColors.ControlDark;
            dgvInsulationResistance.Location = new Point(7, 170);
            dgvInsulationResistance.Name = "dgvInsulationResistance";
            dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = SystemColors.Control;
            dataGridViewCellStyle14.Font = new Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle14.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle14.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle14.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = DataGridViewTriState.True;
            dgvInsulationResistance.RowHeadersDefaultCellStyle = dataGridViewCellStyle14;
            dgvInsulationResistance.RowHeadersVisible = false;
            dgvInsulationResistance.RowHeadersWidth = 82;
            dataGridViewCellStyle15.BackColor = Color.White;
            dataGridViewCellStyle15.ForeColor = Color.Black;
            dataGridViewCellStyle15.SelectionBackColor = Color.White;
            dataGridViewCellStyle15.SelectionForeColor = Color.Black;
            dgvInsulationResistance.RowsDefaultCellStyle = dataGridViewCellStyle15;
            dgvInsulationResistance.RowTemplate.Height = 22;
            dgvInsulationResistance.ScrollBars = ScrollBars.None;
            dgvInsulationResistance.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvInsulationResistance.Size = new Size(665, 56);
            dgvInsulationResistance.TabIndex = 36;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn1.FillWeight = 10F;
            dataGridViewTextBoxColumn1.HeaderText = "Time";
            dataGridViewTextBoxColumn1.MinimumWidth = 10;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.Resizable = DataGridViewTriState.False;
            dataGridViewTextBoxColumn1.Width = 56;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn2.HeaderText = "HVE";
            dataGridViewTextBoxColumn2.MinimumWidth = 10;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.Width = 80;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn3.HeaderText = "LVE";
            dataGridViewTextBoxColumn3.MinimumWidth = 10;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.Width = 90;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn4.HeaderText = "HVLV";
            dataGridViewTextBoxColumn4.MinimumWidth = 10;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.Width = 90;
            // 
            // dataGridViewTextBoxColumn39
            // 
            dataGridViewTextBoxColumn39.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn39.HeaderText = "Temp";
            dataGridViewTextBoxColumn39.MinimumWidth = 10;
            dataGridViewTextBoxColumn39.Name = "dataGridViewTextBoxColumn39";
            dataGridViewTextBoxColumn39.Width = 90;
            // 
            // label42
            // 
            label42.BorderStyle = BorderStyle.FixedSingle;
            label42.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label42.Location = new Point(537, 137);
            label42.Name = "label42";
            label42.Size = new Size(135, 33);
            label42.TabIndex = 35;
            label42.Text = "Temp (°C)";
            label42.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label37
            // 
            label37.BorderStyle = BorderStyle.FixedSingle;
            label37.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label37.Location = new Point(402, 104);
            label37.Name = "label37";
            label37.Size = new Size(135, 33);
            label37.TabIndex = 35;
            label37.Text = "1000";
            label37.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label38
            // 
            label38.BorderStyle = BorderStyle.FixedSingle;
            label38.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label38.Location = new Point(402, 71);
            label38.Name = "label38";
            label38.Size = new Size(135, 33);
            label38.TabIndex = 34;
            label38.Text = "HV / LV";
            label38.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label36
            // 
            label36.BorderStyle = BorderStyle.FixedSingle;
            label36.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label36.Location = new Point(277, 104);
            label36.Name = "label36";
            label36.Size = new Size(135, 33);
            label36.TabIndex = 33;
            label36.Text = "500";
            label36.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label32
            // 
            label32.BorderStyle = BorderStyle.FixedSingle;
            label32.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label32.Location = new Point(142, 104);
            label32.Name = "label32";
            label32.Size = new Size(135, 33);
            label32.TabIndex = 33;
            label32.Text = "1000";
            label32.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label33
            // 
            label33.BorderStyle = BorderStyle.FixedSingle;
            label33.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label33.Location = new Point(142, 137);
            label33.Name = "label33";
            label33.Size = new Size(395, 33);
            label33.TabIndex = 33;
            label33.Text = "Insulation Resistance (MΩ)";
            // 
            // label34
            // 
            label34.BorderStyle = BorderStyle.FixedSingle;
            label34.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label34.Location = new Point(7, 137);
            label34.Name = "label34";
            label34.Size = new Size(135, 33);
            label34.TabIndex = 32;
            label34.Text = "Time (Sec)";
            label34.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label35
            // 
            label35.AutoSize = true;
            label35.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            label35.Location = new Point(11, 4);
            label35.Name = "label35";
            label35.Size = new Size(484, 45);
            label35.TabIndex = 31;
            label35.Text = "Insulation Resistance Test";
            // 
            // btnAquireIR
            // 
            btnAquireIR.BackColor = Color.FromArgb(33, 150, 243);
            btnAquireIR.FlatStyle = FlatStyle.Flat;
            btnAquireIR.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAquireIR.ForeColor = Color.White;
            btnAquireIR.Location = new Point(22, 257);
            btnAquireIR.Margin = new Padding(5);
            btnAquireIR.Name = "btnAquireIR";
            btnAquireIR.Size = new Size(139, 43);
            btnAquireIR.TabIndex = 29;
            btnAquireIR.Text = "Aquire";
            btnAquireIR.UseVisualStyleBackColor = false;
            // 
            // btnTransfer
            // 
            btnTransfer.BackColor = Color.FromArgb(33, 150, 243);
            btnTransfer.FlatStyle = FlatStyle.Flat;
            btnTransfer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTransfer.ForeColor = Color.White;
            btnTransfer.Location = new Point(549, 234);
            btnTransfer.Margin = new Padding(5);
            btnTransfer.Name = "btnTransfer";
            btnTransfer.Size = new Size(164, 84);
            btnTransfer.TabIndex = 29;
            btnTransfer.Text = "Transfer to HV";
            btnTransfer.UseVisualStyleBackColor = false;
            btnTransfer.Click += btnTransfer_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(33, 150, 243);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(360, 257);
            btnDelete.Margin = new Padding(5);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(139, 43);
            btnDelete.TabIndex = 29;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnSaveIR
            // 
            btnSaveIR.BackColor = Color.FromArgb(33, 150, 243);
            btnSaveIR.FlatStyle = FlatStyle.Flat;
            btnSaveIR.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSaveIR.ForeColor = Color.White;
            btnSaveIR.Location = new Point(191, 257);
            btnSaveIR.Margin = new Padding(5);
            btnSaveIR.Name = "btnSaveIR";
            btnSaveIR.Size = new Size(139, 43);
            btnSaveIR.TabIndex = 29;
            btnSaveIR.Text = "Save";
            btnSaveIR.UseVisualStyleBackColor = false;
            // 
            // label39
            // 
            label39.BorderStyle = BorderStyle.FixedSingle;
            label39.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label39.Location = new Point(7, 104);
            label39.Name = "label39";
            label39.Size = new Size(135, 33);
            label39.TabIndex = 1;
            label39.Text = "Volts";
            label39.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label31
            // 
            label31.BorderStyle = BorderStyle.FixedSingle;
            label31.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label31.Location = new Point(277, 71);
            label31.Name = "label31";
            label31.Size = new Size(135, 33);
            label31.TabIndex = 1;
            label31.Text = "LV / E";
            label31.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label40
            // 
            label40.BorderStyle = BorderStyle.FixedSingle;
            label40.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label40.Location = new Point(142, 71);
            label40.Name = "label40";
            label40.Size = new Size(135, 33);
            label40.TabIndex = 1;
            label40.Text = "HV / E";
            label40.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label41
            // 
            label41.BorderStyle = BorderStyle.FixedSingle;
            label41.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label41.Location = new Point(7, 71);
            label41.Name = "label41";
            label41.Size = new Size(135, 33);
            label41.TabIndex = 1;
            label41.Text = "Winding";
            label41.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCloseLV
            // 
            btnCloseLV.BackColor = Color.FromArgb(33, 150, 243);
            btnCloseLV.FlatStyle = FlatStyle.Flat;
            btnCloseLV.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCloseLV.ForeColor = Color.White;
            btnCloseLV.Location = new Point(792, 5);
            btnCloseLV.Margin = new Padding(5);
            btnCloseLV.Name = "btnCloseLV";
            btnCloseLV.Size = new Size(110, 64);
            btnCloseLV.TabIndex = 31;
            btnCloseLV.Text = "Close";
            btnCloseLV.UseVisualStyleBackColor = false;
            // 
            // testDate
            // 
            testDate.Format = DateTimePickerFormat.Short;
            testDate.Location = new Point(178, 22);
            testDate.Name = "testDate";
            testDate.Size = new Size(196, 39);
            testDate.TabIndex = 38;
            // 
            // label43
            // 
            label43.AutoSize = true;
            label43.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label43.Location = new Point(23, 22);
            label43.Name = "label43";
            label43.Size = new Size(133, 32);
            label43.TabIndex = 37;
            label43.Text = "Test Date :";
            // 
            // label45
            // 
            label45.AutoSize = true;
            label45.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label45.Location = new Point(562, 21);
            label45.Name = "label45";
            label45.Size = new Size(84, 32);
            label45.TabIndex = 37;
            label45.Text = "_______";
            // 
            // label44
            // 
            label44.AutoSize = true;
            label44.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label44.Location = new Point(452, 21);
            label44.Name = "label44";
            label44.Size = new Size(104, 32);
            label44.TabIndex = 37;
            label44.Text = "Sr. No. :";
            // 
            // pnlTestParameter
            // 
            pnlTestParameter.BorderStyle = BorderStyle.FixedSingle;
            pnlTestParameter.Controls.Add(btnTestParameterOk);
            pnlTestParameter.Controls.Add(grpIR);
            pnlTestParameter.Controls.Add(grpVoltageRatio);
            pnlTestParameter.Controls.Add(grpWindingResistance);
            pnlTestParameter.Controls.Add(label11);
            pnlTestParameter.Location = new Point(44, 155);
            pnlTestParameter.Name = "pnlTestParameter";
            pnlTestParameter.Size = new Size(880, 723);
            pnlTestParameter.TabIndex = 41;
            pnlTestParameter.Visible = false;
            // 
            // btnTestParameterOk
            // 
            btnTestParameterOk.BackColor = Color.FromArgb(33, 150, 243);
            btnTestParameterOk.FlatStyle = FlatStyle.Flat;
            btnTestParameterOk.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTestParameterOk.ForeColor = Color.White;
            btnTestParameterOk.Location = new Point(372, 639);
            btnTestParameterOk.Margin = new Padding(5);
            btnTestParameterOk.Name = "btnTestParameterOk";
            btnTestParameterOk.Size = new Size(121, 64);
            btnTestParameterOk.TabIndex = 3;
            btnTestParameterOk.Text = "Ok";
            btnTestParameterOk.UseVisualStyleBackColor = false;
            btnTestParameterOk.Click += button3_Click;
            // 
            // grpIR
            // 
            grpIR.Controls.Add(cmb_prim_sec);
            grpIR.Controls.Add(label30);
            grpIR.Controls.Add(Cmb_sec_e);
            grpIR.Controls.Add(label29);
            grpIR.Controls.Add(cmb_prim_e);
            grpIR.Controls.Add(label28);
            grpIR.Controls.Add(cmbTime);
            grpIR.Controls.Add(label27);
            grpIR.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpIR.Location = new Point(7, 417);
            grpIR.Name = "grpIR";
            grpIR.Size = new Size(804, 201);
            grpIR.TabIndex = 1;
            grpIR.TabStop = false;
            grpIR.Text = "Insulation Resistance Test";
            // 
            // cmb_prim_sec
            // 
            cmb_prim_sec.FormattingEnabled = true;
            cmb_prim_sec.Location = new Point(512, 149);
            cmb_prim_sec.Name = "cmb_prim_sec";
            cmb_prim_sec.Size = new Size(130, 40);
            cmb_prim_sec.TabIndex = 2;
            // 
            // label30
            // 
            label30.AutoSize = true;
            label30.Location = new Point(357, 155);
            label30.Name = "label30";
            label30.Size = new Size(100, 32);
            label30.TabIndex = 0;
            label30.Text = "HV / LV";
            // 
            // Cmb_sec_e
            // 
            Cmb_sec_e.FormattingEnabled = true;
            Cmb_sec_e.Location = new Point(512, 92);
            Cmb_sec_e.Name = "Cmb_sec_e";
            Cmb_sec_e.Size = new Size(130, 40);
            Cmb_sec_e.TabIndex = 2;
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Location = new Point(357, 98);
            label29.Name = "label29";
            label29.Size = new Size(79, 32);
            label29.TabIndex = 0;
            label29.Text = "LV / E";
            // 
            // cmb_prim_e
            // 
            cmb_prim_e.FormattingEnabled = true;
            cmb_prim_e.Location = new Point(512, 38);
            cmb_prim_e.Name = "cmb_prim_e";
            cmb_prim_e.Size = new Size(130, 40);
            cmb_prim_e.TabIndex = 2;
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Location = new Point(357, 44);
            label28.Name = "label28";
            label28.Size = new Size(86, 32);
            label28.TabIndex = 0;
            label28.Text = "HV / E";
            // 
            // cmbTime
            // 
            cmbTime.FormattingEnabled = true;
            cmbTime.Items.AddRange(new object[] { "15", "20", "30", "60" });
            cmbTime.Location = new Point(171, 40);
            cmbTime.Name = "cmbTime";
            cmbTime.Size = new Size(130, 40);
            cmbTime.TabIndex = 2;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Location = new Point(16, 46);
            label27.Name = "label27";
            label27.Size = new Size(140, 32);
            label27.TabIndex = 0;
            label27.Text = "Time (Sec.)";
            // 
            // grpVoltageRatio
            // 
            grpVoltageRatio.Controls.Add(cmbVoltage);
            grpVoltageRatio.Controls.Add(label26);
            grpVoltageRatio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpVoltageRatio.Location = new Point(13, 276);
            grpVoltageRatio.Name = "grpVoltageRatio";
            grpVoltageRatio.Size = new Size(798, 135);
            grpVoltageRatio.TabIndex = 1;
            grpVoltageRatio.TabStop = false;
            grpVoltageRatio.Text = "Voltage Ratio Test";
            // 
            // cmbVoltage
            // 
            cmbVoltage.FormattingEnabled = true;
            cmbVoltage.Items.AddRange(new object[] { "10", "40", "100", "Auto" });
            cmbVoltage.Location = new Point(380, 58);
            cmbVoltage.Name = "cmbVoltage";
            cmbVoltage.Size = new Size(172, 40);
            cmbVoltage.TabIndex = 2;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Location = new Point(106, 62);
            label26.Name = "label26";
            label26.Size = new Size(258, 32);
            label26.TabIndex = 0;
            label26.Text = "Voltage to be applied";
            // 
            // grpWindingResistance
            // 
            grpWindingResistance.Controls.Add(cmbIteration);
            grpWindingResistance.Controls.Add(cmbLvCurrent);
            grpWindingResistance.Controls.Add(cmbHvCurrent);
            grpWindingResistance.Controls.Add(txtTolerence);
            grpWindingResistance.Controls.Add(txtLVResis);
            grpWindingResistance.Controls.Add(label25);
            grpWindingResistance.Controls.Add(label20);
            grpWindingResistance.Controls.Add(txtHVResis);
            grpWindingResistance.Controls.Add(label24);
            grpWindingResistance.Controls.Add(label46);
            grpWindingResistance.Controls.Add(label23);
            grpWindingResistance.Controls.Add(label17);
            grpWindingResistance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpWindingResistance.Location = new Point(13, 65);
            grpWindingResistance.Name = "grpWindingResistance";
            grpWindingResistance.Size = new Size(798, 190);
            grpWindingResistance.TabIndex = 1;
            grpWindingResistance.TabStop = false;
            grpWindingResistance.Text = "Winding Resistance Test";
            // 
            // cmbIteration
            // 
            cmbIteration.FormattingEnabled = true;
            cmbIteration.Items.AddRange(new object[] { "10", "40", "100", "Auto" });
            cmbIteration.Location = new Point(591, 143);
            cmbIteration.Name = "cmbIteration";
            cmbIteration.Size = new Size(172, 40);
            cmbIteration.TabIndex = 2;
            // 
            // cmbLvCurrent
            // 
            cmbLvCurrent.FormattingEnabled = true;
            cmbLvCurrent.Location = new Point(591, 92);
            cmbLvCurrent.Name = "cmbLvCurrent";
            cmbLvCurrent.Size = new Size(172, 40);
            cmbLvCurrent.TabIndex = 2;
            // 
            // cmbHvCurrent
            // 
            cmbHvCurrent.FormattingEnabled = true;
            cmbHvCurrent.Location = new Point(591, 44);
            cmbHvCurrent.Name = "cmbHvCurrent";
            cmbHvCurrent.Size = new Size(172, 40);
            cmbHvCurrent.TabIndex = 2;
            // 
            // txtTolerence
            // 
            txtTolerence.Location = new Point(184, 139);
            txtTolerence.Name = "txtTolerence";
            txtTolerence.Size = new Size(137, 39);
            txtTolerence.TabIndex = 1;
            // 
            // txtLVResis
            // 
            txtLVResis.Location = new Point(186, 86);
            txtLVResis.Name = "txtLVResis";
            txtLVResis.Size = new Size(137, 39);
            txtLVResis.TabIndex = 1;
            txtLVResis.TextChanged += txtLVResis_TextChanged;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Location = new Point(350, 143);
            label25.Name = "label25";
            label25.Size = new Size(113, 32);
            label25.TabIndex = 0;
            label25.Text = "Iteration";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(8, 138);
            label20.Name = "label20";
            label20.Size = new Size(170, 32);
            label20.TabIndex = 0;
            label20.Text = "Tolerence (%)";
            // 
            // txtHVResis
            // 
            txtHVResis.Location = new Point(186, 39);
            txtHVResis.Name = "txtHVResis";
            txtHVResis.Size = new Size(140, 39);
            txtHVResis.TabIndex = 1;
            txtHVResis.TextChanged += txtHVResis_TextChanged;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Location = new Point(352, 90);
            label24.Name = "label24";
            label24.Size = new Size(219, 32);
            label24.TabIndex = 0;
            label24.Text = "Set LV Current (A)";
            // 
            // label46
            // 
            label46.AutoSize = true;
            label46.Location = new Point(10, 85);
            label46.Name = "label46";
            label46.Size = new Size(155, 32);
            label46.TabIndex = 0;
            label46.Text = "Resis. LV (Ω)";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(352, 44);
            label23.Name = "label23";
            label23.Size = new Size(226, 32);
            label23.TabIndex = 0;
            label23.Text = "Set HV Current (A)";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(10, 39);
            label17.Name = "label17";
            label17.Size = new Size(162, 32);
            label17.TabIndex = 0;
            label17.Text = "Resis. HV (Ω)";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label11.Location = new Point(20, 17);
            label11.Name = "label11";
            label11.Size = new Size(231, 32);
            label11.TabIndex = 0;
            label11.Text = "Testing Parameters";
            // 
            // pnlStartLVTest
            // 
            pnlStartLVTest.BorderStyle = BorderStyle.FixedSingle;
            pnlStartLVTest.Controls.Add(btnLvStart);
            pnlStartLVTest.Location = new Point(257, 443);
            pnlStartLVTest.Name = "pnlStartLVTest";
            pnlStartLVTest.Size = new Size(322, 170);
            pnlStartLVTest.TabIndex = 43;
            pnlStartLVTest.Visible = false;
            pnlStartLVTest.Paint += pnlStartLVTest_Paint;
            // 
            // btnLvStart
            // 
            btnLvStart.BackColor = Color.FromArgb(33, 150, 243);
            btnLvStart.FlatStyle = FlatStyle.Flat;
            btnLvStart.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLvStart.ForeColor = Color.White;
            btnLvStart.Location = new Point(6, 6);
            btnLvStart.Margin = new Padding(5);
            btnLvStart.Name = "btnLvStart";
            btnLvStart.Size = new Size(307, 156);
            btnLvStart.TabIndex = 31;
            btnLvStart.Text = "Start Test";
            btnLvStart.UseVisualStyleBackColor = false;
            btnLvStart.Click += btnLvStart_Click;
            // 
            // pnlLeftSlider
            // 
            pnlLeftSlider.Activation = ItemActivation.OneClick;
            pnlLeftSlider.BackColor = Color.FromArgb(240, 240, 240);
            pnlLeftSlider.BorderStyle = BorderStyle.FixedSingle;
            pnlLeftSlider.Dock = DockStyle.Left;
            pnlLeftSlider.LabelEdit = true;
            pnlLeftSlider.LargeImageList = imageList2;
            pnlLeftSlider.Location = new Point(0, 0);
            pnlLeftSlider.Name = "pnlLeftSlider";
            pnlLeftSlider.Size = new Size(200, 1168);
            pnlLeftSlider.TabIndex = 1;
            pnlLeftSlider.UseCompatibleStateImageBehavior = false;
            pnlLeftSlider.Click += ListView1_Click;
            pnlLeftSlider.DoubleClick += pnlLeftSlider_DoubleClick;
            pnlLeftSlider.KeyPress += pnlLeftSlider_KeyPress;
            // 
            // imageList2
            // 
            imageList2.ColorDepth = ColorDepth.Depth32Bit;
            imageList2.ImageStream = (ImageListStreamer)resources.GetObject("imageList2.ImageStream");
            imageList2.TransparentColor = Color.Transparent;
            imageList2.Images.SetKeyName(0, "Green.jpg");
            imageList2.Images.SetKeyName(1, "Red.jpg");
            // 
            // btnRightSlider
            // 
            btnRightSlider.BackColor = Color.FromArgb(76, 175, 80);
            btnRightSlider.Cursor = Cursors.Hand;
            btnRightSlider.FlatAppearance.BorderSize = 0;
            btnRightSlider.FlatStyle = FlatStyle.Flat;
            btnRightSlider.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnRightSlider.ForeColor = Color.White;
            btnRightSlider.Location = new Point(200, 424);
            btnRightSlider.Margin = new Padding(5);
            btnRightSlider.Name = "btnRightSlider";
            btnRightSlider.Size = new Size(50, 65);
            btnRightSlider.TabIndex = 0;
            btnRightSlider.Text = "◀";
            btnRightSlider.UseVisualStyleBackColor = false;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.FromArgb(250, 248, 240);
            pnlRight.BorderStyle = BorderStyle.FixedSingle;
            pnlRight.Controls.Add(lblsrno_1);
            pnlRight.Controls.Add(label120);
            pnlRight.Controls.Add(btnTestingParameter2);
            pnlRight.Controls.Add(btnSelectTestHv);
            pnlRight.Controls.Add(btnHvStart);
            pnlRight.Controls.Add(GrpSelectHV);
            pnlRight.Controls.Add(pnlHvTestParameters);
            pnlRight.Controls.Add(pnlHV);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(200, 0);
            pnlRight.Margin = new Padding(5);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(16);
            pnlRight.Size = new Size(1069, 1168);
            pnlRight.TabIndex = 0;
            // 
            // lblsrno_1
            // 
            lblsrno_1.AutoSize = true;
            lblsrno_1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblsrno_1.Location = new Point(400, 16);
            lblsrno_1.Name = "lblsrno_1";
            lblsrno_1.Size = new Size(84, 32);
            lblsrno_1.TabIndex = 48;
            lblsrno_1.Text = "_______";
            // 
            // label120
            // 
            label120.AutoSize = true;
            label120.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label120.Location = new Point(290, 16);
            label120.Name = "label120";
            label120.Size = new Size(104, 32);
            label120.TabIndex = 49;
            label120.Text = "Sr. No. :";
            // 
            // btnTestingParameter2
            // 
            btnTestingParameter2.BackColor = Color.FromArgb(33, 150, 243);
            btnTestingParameter2.FlatStyle = FlatStyle.Flat;
            btnTestingParameter2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTestingParameter2.ForeColor = Color.White;
            btnTestingParameter2.Location = new Point(566, 5);
            btnTestingParameter2.Margin = new Padding(5);
            btnTestingParameter2.Name = "btnTestingParameter2";
            btnTestingParameter2.Size = new Size(233, 55);
            btnTestingParameter2.TabIndex = 44;
            btnTestingParameter2.Text = "Testing Parameter";
            btnTestingParameter2.UseVisualStyleBackColor = false;
            btnTestingParameter2.Click += btnTestingParameter2_Click;
            // 
            // btnSelectTestHv
            // 
            btnSelectTestHv.BackColor = Color.FromArgb(33, 150, 243);
            btnSelectTestHv.FlatStyle = FlatStyle.Flat;
            btnSelectTestHv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSelectTestHv.ForeColor = Color.White;
            btnSelectTestHv.Location = new Point(821, 5);
            btnSelectTestHv.Margin = new Padding(5);
            btnSelectTestHv.Name = "btnSelectTestHv";
            btnSelectTestHv.Size = new Size(233, 55);
            btnSelectTestHv.TabIndex = 43;
            btnSelectTestHv.Text = "Select Test";
            btnSelectTestHv.UseVisualStyleBackColor = false;
            btnSelectTestHv.Visible = false;
            btnSelectTestHv.Click += btnSelectTestHv_Click;
            // 
            // btnHvStart
            // 
            btnHvStart.BackColor = Color.FromArgb(33, 150, 243);
            btnHvStart.FlatStyle = FlatStyle.Flat;
            btnHvStart.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnHvStart.ForeColor = Color.White;
            btnHvStart.Location = new Point(359, 309);
            btnHvStart.Margin = new Padding(5);
            btnHvStart.Name = "btnHvStart";
            btnHvStart.Size = new Size(307, 156);
            btnHvStart.TabIndex = 47;
            btnHvStart.Text = "Start Test";
            btnHvStart.UseVisualStyleBackColor = false;
            btnHvStart.Visible = false;
            btnHvStart.Click += btnHvStart_Click;
            // 
            // GrpSelectHV
            // 
            GrpSelectHV.BorderStyle = BorderStyle.FixedSingle;
            GrpSelectHV.Controls.Add(PnlHvSelectedTest2);
            GrpSelectHV.Controls.Add(CmbTapHV);
            GrpSelectHV.Controls.Add(BtnSelectTestUseHV);
            GrpSelectHV.Controls.Add(label114);
            GrpSelectHV.Location = new Point(202, 158);
            GrpSelectHV.Name = "GrpSelectHV";
            GrpSelectHV.Size = new Size(773, 504);
            GrpSelectHV.TabIndex = 45;
            GrpSelectHV.Visible = false;
            // 
            // PnlHvSelectedTest2
            // 
            PnlHvSelectedTest2.Controls.Add(chkAll2);
            PnlHvSelectedTest2.Controls.Add(ChkHV);
            PnlHvSelectedTest2.Controls.Add(chkIR);
            PnlHvSelectedTest2.Controls.Add(chkll);
            PnlHvSelectedTest2.Controls.Add(chkNoLoadLoss);
            PnlHvSelectedTest2.Controls.Add(chkiov);
            PnlHvSelectedTest2.Location = new Point(29, 76);
            PnlHvSelectedTest2.Name = "PnlHvSelectedTest2";
            PnlHvSelectedTest2.Size = new Size(715, 307);
            PnlHvSelectedTest2.TabIndex = 32;
            // 
            // chkAll2
            // 
            chkAll2.AutoSize = true;
            chkAll2.Checked = true;
            chkAll2.CheckState = CheckState.Checked;
            chkAll2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkAll2.Location = new Point(16, -2);
            chkAll2.Name = "chkAll2";
            chkAll2.Size = new Size(87, 36);
            chkAll2.TabIndex = 0;
            chkAll2.Text = "ALL";
            chkAll2.UseVisualStyleBackColor = true;
            chkAll2.CheckedChanged += chkAll2_CheckedChanged;
            // 
            // ChkHV
            // 
            ChkHV.AutoSize = true;
            ChkHV.Checked = true;
            ChkHV.CheckState = CheckState.Checked;
            ChkHV.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ChkHV.Location = new Point(78, 254);
            ChkHV.Name = "ChkHV";
            ChkHV.Size = new Size(245, 36);
            ChkHV.TabIndex = 14;
            ChkHV.Text = "High Voltage Test";
            ChkHV.UseVisualStyleBackColor = true;
            ChkHV.CheckedChanged += chkNoLoadLoss_CheckedChanged;
            // 
            // chkIR
            // 
            chkIR.AutoSize = true;
            chkIR.Checked = true;
            chkIR.CheckState = CheckState.Checked;
            chkIR.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkIR.Location = new Point(78, 206);
            chkIR.Name = "chkIR";
            chkIR.Size = new Size(482, 36);
            chkIR.TabIndex = 13;
            chkIR.Text = "Measurement of Insulation Resistance";
            chkIR.UseVisualStyleBackColor = true;
            chkIR.CheckedChanged += chkNoLoadLoss_CheckedChanged;
            // 
            // chkll
            // 
            chkll.AutoSize = true;
            chkll.Checked = true;
            chkll.CheckState = CheckState.Checked;
            chkll.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkll.Location = new Point(78, 98);
            chkll.Name = "chkll";
            chkll.Size = new Size(635, 36);
            chkll.TabIndex = 11;
            chkll.Text = "Measurement of Load Loss and Impedance Voltage ";
            chkll.UseVisualStyleBackColor = true;
            chkll.CheckedChanged += chkNoLoadLoss_CheckedChanged;
            // 
            // chkNoLoadLoss
            // 
            chkNoLoadLoss.AutoSize = true;
            chkNoLoadLoss.Checked = true;
            chkNoLoadLoss.CheckState = CheckState.Checked;
            chkNoLoadLoss.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkNoLoadLoss.Location = new Point(78, 48);
            chkNoLoadLoss.Name = "chkNoLoadLoss";
            chkNoLoadLoss.Size = new Size(445, 36);
            chkNoLoadLoss.TabIndex = 10;
            chkNoLoadLoss.Text = "Measurement of No Load Loss Test";
            chkNoLoadLoss.UseVisualStyleBackColor = true;
            chkNoLoadLoss.CheckedChanged += chkNoLoadLoss_CheckedChanged;
            // 
            // chkiov
            // 
            chkiov.AutoSize = true;
            chkiov.Checked = true;
            chkiov.CheckState = CheckState.Checked;
            chkiov.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkiov.Location = new Point(78, 156);
            chkiov.Name = "chkiov";
            chkiov.Size = new Size(562, 36);
            chkiov.TabIndex = 12;
            chkiov.Text = "Induced Over Voltage Withstand Voltage Test";
            chkiov.UseVisualStyleBackColor = true;
            chkiov.CheckedChanged += chkNoLoadLoss_CheckedChanged;
            // 
            // CmbTapHV
            // 
            CmbTapHV.FormattingEnabled = true;
            CmbTapHV.Location = new Point(334, 26);
            CmbTapHV.Name = "CmbTapHV";
            CmbTapHV.Size = new Size(172, 40);
            CmbTapHV.TabIndex = 2;
            CmbTapHV.Visible = false;
            CmbTapHV.SelectedIndexChanged += CmbTapHV_SelectedIndexChanged;
            // 
            // BtnSelectTestUseHV
            // 
            BtnSelectTestUseHV.BackColor = Color.FromArgb(33, 150, 243);
            BtnSelectTestUseHV.FlatStyle = FlatStyle.Flat;
            BtnSelectTestUseHV.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BtnSelectTestUseHV.ForeColor = Color.White;
            BtnSelectTestUseHV.Location = new Point(283, 397);
            BtnSelectTestUseHV.Margin = new Padding(5);
            BtnSelectTestUseHV.Name = "BtnSelectTestUseHV";
            BtnSelectTestUseHV.Size = new Size(110, 64);
            BtnSelectTestUseHV.TabIndex = 31;
            BtnSelectTestUseHV.Text = "OK";
            BtnSelectTestUseHV.UseVisualStyleBackColor = false;
            BtnSelectTestUseHV.Click += BtnSelectTestUseHV_Click;
            // 
            // label114
            // 
            label114.AutoSize = true;
            label114.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label114.Location = new Point(210, 30);
            label114.Name = "label114";
            label114.Size = new Size(102, 32);
            label114.TabIndex = 0;
            label114.Text = "Tap No.";
            label114.Visible = false;
            // 
            // pnlHvTestParameters
            // 
            pnlHvTestParameters.BorderStyle = BorderStyle.FixedSingle;
            pnlHvTestParameters.Controls.Add(groupBox4);
            pnlHvTestParameters.Controls.Add(btnShifttoLv);
            pnlHvTestParameters.Controls.Add(BtnOtherDetails);
            pnlHvTestParameters.Controls.Add(btnOKhv);
            pnlHvTestParameters.Controls.Add(groupBox1);
            pnlHvTestParameters.Controls.Add(groupBox2);
            pnlHvTestParameters.Controls.Add(groupBox3);
            pnlHvTestParameters.Controls.Add(label110);
            pnlHvTestParameters.Location = new Point(116, 69);
            pnlHvTestParameters.Name = "pnlHvTestParameters";
            pnlHvTestParameters.Size = new Size(880, 739);
            pnlHvTestParameters.TabIndex = 42;
            pnlHvTestParameters.Visible = false;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(label113);
            groupBox4.Controls.Add(label112);
            groupBox4.Controls.Add(label111);
            groupBox4.Controls.Add(cmbTimeSourceTest);
            groupBox4.Controls.Add(txtSourcelv);
            groupBox4.Controls.Add(txtSourcehv);
            groupBox4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox4.Location = new Point(13, 539);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(798, 98);
            groupBox4.TabIndex = 4;
            groupBox4.TabStop = false;
            groupBox4.Text = "Seperate Source Test";
            // 
            // label113
            // 
            label113.AutoSize = true;
            label113.Location = new Point(555, 52);
            label113.Name = "label113";
            label113.Size = new Size(91, 32);
            label113.TabIndex = 0;
            label113.Text = "Lv (Kv)";
            // 
            // label112
            // 
            label112.AutoSize = true;
            label112.Location = new Point(332, 52);
            label112.Name = "label112";
            label112.Size = new Size(98, 32);
            label112.TabIndex = 0;
            label112.Text = "Hv (Kv)";
            // 
            // label111
            // 
            label111.AutoSize = true;
            label111.Location = new Point(10, 52);
            label111.Name = "label111";
            label111.Size = new Size(140, 32);
            label111.TabIndex = 0;
            label111.Text = "Time (Sec.)";
            // 
            // cmbTimeSourceTest
            // 
            cmbTimeSourceTest.FormattingEnabled = true;
            cmbTimeSourceTest.Location = new Point(162, 48);
            cmbTimeSourceTest.Name = "cmbTimeSourceTest";
            cmbTimeSourceTest.Size = new Size(139, 40);
            cmbTimeSourceTest.TabIndex = 2;
            // 
            // txtSourcelv
            // 
            txtSourcelv.Location = new Point(655, 48);
            txtSourcelv.Name = "txtSourcelv";
            txtSourcelv.Size = new Size(106, 39);
            txtSourcelv.TabIndex = 1;
            // 
            // txtSourcehv
            // 
            txtSourcehv.Location = new Point(432, 48);
            txtSourcehv.Name = "txtSourcehv";
            txtSourcehv.Size = new Size(106, 39);
            txtSourcehv.TabIndex = 1;
            // 
            // btnShifttoLv
            // 
            btnShifttoLv.BackColor = Color.FromArgb(33, 150, 243);
            btnShifttoLv.FlatStyle = FlatStyle.Flat;
            btnShifttoLv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnShifttoLv.ForeColor = Color.White;
            btnShifttoLv.Location = new Point(20, 654);
            btnShifttoLv.Margin = new Padding(5);
            btnShifttoLv.Name = "btnShifttoLv";
            btnShifttoLv.Size = new Size(176, 64);
            btnShifttoLv.TabIndex = 3;
            btnShifttoLv.Text = "Shift To LV";
            btnShifttoLv.UseVisualStyleBackColor = false;
            btnShifttoLv.Click += btnShifttoLv_Click;
            // 
            // BtnOtherDetails
            // 
            BtnOtherDetails.BackColor = Color.FromArgb(33, 150, 243);
            BtnOtherDetails.FlatStyle = FlatStyle.Flat;
            BtnOtherDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BtnOtherDetails.ForeColor = Color.White;
            BtnOtherDetails.Location = new Point(591, 646);
            BtnOtherDetails.Margin = new Padding(5);
            BtnOtherDetails.Name = "BtnOtherDetails";
            BtnOtherDetails.Size = new Size(108, 77);
            BtnOtherDetails.TabIndex = 3;
            BtnOtherDetails.Text = "Other Details";
            BtnOtherDetails.UseVisualStyleBackColor = false;
            // 
            // btnOKhv
            // 
            btnOKhv.BackColor = Color.FromArgb(33, 150, 243);
            btnOKhv.FlatStyle = FlatStyle.Flat;
            btnOKhv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnOKhv.ForeColor = Color.White;
            btnOKhv.Location = new Point(380, 646);
            btnOKhv.Margin = new Padding(5);
            btnOKhv.Name = "btnOKhv";
            btnOKhv.Size = new Size(121, 75);
            btnOKhv.TabIndex = 3;
            btnOKhv.Text = "OK";
            btnOKhv.UseVisualStyleBackColor = false;
            btnOKhv.Click += btnOKhv_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chkctptInduced);
            groupBox1.Controls.Add(label83);
            groupBox1.Controls.Add(label102);
            groupBox1.Controls.Add(cmbptRatioInduced);
            groupBox1.Controls.Add(label81);
            groupBox1.Controls.Add(txtInducedFreq);
            groupBox1.Controls.Add(txtInducedTime);
            groupBox1.Controls.Add(cmbctRatioInduced);
            groupBox1.Controls.Add(label82);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox1.Location = new Point(13, 370);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(798, 157);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Induced Over Voltage Test";
            // 
            // chkctptInduced
            // 
            chkctptInduced.AutoSize = true;
            chkctptInduced.Location = new Point(461, 48);
            chkctptInduced.Name = "chkctptInduced";
            chkctptInduced.Size = new Size(28, 27);
            chkctptInduced.TabIndex = 3;
            chkctptInduced.UseVisualStyleBackColor = true;
            chkctptInduced.CheckedChanged += chkctptInduced_CheckedChanged;
            // 
            // label83
            // 
            label83.AutoSize = true;
            label83.Location = new Point(21, 46);
            label83.Name = "label83";
            label83.Size = new Size(126, 32);
            label83.TabIndex = 0;
            label83.Text = "Freq. (Hz)";
            // 
            // label102
            // 
            label102.AutoSize = true;
            label102.Location = new Point(21, 98);
            label102.Name = "label102";
            label102.Size = new Size(140, 32);
            label102.TabIndex = 0;
            label102.Text = "Time (Sec.)";
            // 
            // cmbptRatioInduced
            // 
            cmbptRatioInduced.FormattingEnabled = true;
            cmbptRatioInduced.Location = new Point(630, 93);
            cmbptRatioInduced.Name = "cmbptRatioInduced";
            cmbptRatioInduced.Size = new Size(139, 40);
            cmbptRatioInduced.TabIndex = 2;
            // 
            // label81
            // 
            label81.AutoSize = true;
            label81.Location = new Point(502, 44);
            label81.Name = "label81";
            label81.Size = new Size(110, 32);
            label81.TabIndex = 0;
            label81.Text = "CT Ratio";
            // 
            // txtInducedFreq
            // 
            txtInducedFreq.Location = new Point(180, 46);
            txtInducedFreq.Name = "txtInducedFreq";
            txtInducedFreq.Size = new Size(140, 39);
            txtInducedFreq.TabIndex = 1;
            txtInducedFreq.TextChanged += txtInducedFreq_TextChanged;
            // 
            // txtInducedTime
            // 
            txtInducedTime.Location = new Point(180, 98);
            txtInducedTime.Name = "txtInducedTime";
            txtInducedTime.Size = new Size(140, 39);
            txtInducedTime.TabIndex = 1;
            // 
            // cmbctRatioInduced
            // 
            cmbctRatioInduced.FormattingEnabled = true;
            cmbctRatioInduced.Location = new Point(630, 45);
            cmbctRatioInduced.Name = "cmbctRatioInduced";
            cmbctRatioInduced.Size = new Size(139, 40);
            cmbctRatioInduced.TabIndex = 2;
            // 
            // label82
            // 
            label82.AutoSize = true;
            label82.Location = new Point(502, 90);
            label82.Name = "label82";
            label82.Size = new Size(110, 32);
            label82.TabIndex = 0;
            label82.Text = "PT Ratio";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(chkctptLoadLoss);
            groupBox2.Controls.Add(label103);
            groupBox2.Controls.Add(cmbptRatioLoadLoss);
            groupBox2.Controls.Add(cmbctRatioLoadLoss);
            groupBox2.Controls.Add(txtLoadLossGuar);
            groupBox2.Controls.Add(label105);
            groupBox2.Controls.Add(label104);
            groupBox2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox2.Location = new Point(13, 220);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(798, 135);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Load Loss Test";
            // 
            // chkctptLoadLoss
            // 
            chkctptLoadLoss.AutoSize = true;
            chkctptLoadLoss.Location = new Point(455, 33);
            chkctptLoadLoss.Name = "chkctptLoadLoss";
            chkctptLoadLoss.Size = new Size(28, 27);
            chkctptLoadLoss.TabIndex = 3;
            chkctptLoadLoss.UseVisualStyleBackColor = true;
            chkctptLoadLoss.CheckedChanged += chkctptLoadLoss_CheckedChanged;
            // 
            // label103
            // 
            label103.AutoSize = true;
            label103.Location = new Point(10, 69);
            label103.Name = "label103";
            label103.Size = new Size(241, 32);
            label103.TabIndex = 3;
            label103.Text = "Guar. Load Loss (W)";
            // 
            // cmbptRatioLoadLoss
            // 
            cmbptRatioLoadLoss.FormattingEnabled = true;
            cmbptRatioLoadLoss.Location = new Point(624, 78);
            cmbptRatioLoadLoss.Name = "cmbptRatioLoadLoss";
            cmbptRatioLoadLoss.Size = new Size(139, 40);
            cmbptRatioLoadLoss.TabIndex = 2;
            // 
            // cmbctRatioLoadLoss
            // 
            cmbctRatioLoadLoss.FormattingEnabled = true;
            cmbctRatioLoadLoss.Location = new Point(624, 30);
            cmbctRatioLoadLoss.Name = "cmbctRatioLoadLoss";
            cmbctRatioLoadLoss.Size = new Size(139, 40);
            cmbctRatioLoadLoss.TabIndex = 2;
            // 
            // txtLoadLossGuar
            // 
            txtLoadLossGuar.Location = new Point(294, 68);
            txtLoadLossGuar.Name = "txtLoadLossGuar";
            txtLoadLossGuar.Size = new Size(140, 39);
            txtLoadLossGuar.TabIndex = 1;
            // 
            // label105
            // 
            label105.AutoSize = true;
            label105.Location = new Point(496, 75);
            label105.Name = "label105";
            label105.Size = new Size(110, 32);
            label105.TabIndex = 0;
            label105.Text = "PT Ratio";
            // 
            // label104
            // 
            label104.AutoSize = true;
            label104.Location = new Point(496, 29);
            label104.Name = "label104";
            label104.Size = new Size(110, 32);
            label104.TabIndex = 0;
            label104.Text = "CT Ratio";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(chkctpt);
            groupBox3.Controls.Add(cmbptRatio);
            groupBox3.Controls.Add(cmbctRatio);
            groupBox3.Controls.Add(label106);
            groupBox3.Controls.Add(txtGuarNoLoadLossCurr);
            groupBox3.Controls.Add(txtGuarNoLoadLoss);
            groupBox3.Controls.Add(label107);
            groupBox3.Controls.Add(label108);
            groupBox3.Controls.Add(label109);
            groupBox3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox3.Location = new Point(13, 65);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(798, 146);
            groupBox3.TabIndex = 1;
            groupBox3.TabStop = false;
            groupBox3.Text = "No Load Loss Test";
            // 
            // chkctpt
            // 
            chkctpt.AutoSize = true;
            chkctpt.Location = new Point(455, 50);
            chkctpt.Name = "chkctpt";
            chkctpt.Size = new Size(28, 27);
            chkctpt.TabIndex = 3;
            chkctpt.UseVisualStyleBackColor = true;
            chkctpt.CheckedChanged += chkctpt_CheckedChanged;
            // 
            // cmbptRatio
            // 
            cmbptRatio.FormattingEnabled = true;
            cmbptRatio.Location = new Point(624, 86);
            cmbptRatio.Name = "cmbptRatio";
            cmbptRatio.Size = new Size(139, 40);
            cmbptRatio.TabIndex = 2;
            // 
            // cmbctRatio
            // 
            cmbctRatio.FormattingEnabled = true;
            cmbctRatio.Location = new Point(624, 39);
            cmbctRatio.Name = "cmbctRatio";
            cmbctRatio.Size = new Size(139, 40);
            cmbctRatio.TabIndex = 2;
            // 
            // label106
            // 
            label106.AutoSize = true;
            label106.Location = new Point(496, 92);
            label106.Name = "label106";
            label106.Size = new Size(110, 32);
            label106.TabIndex = 0;
            label106.Text = "PT Ratio";
            // 
            // txtGuarNoLoadLossCurr
            // 
            txtGuarNoLoadLossCurr.Location = new Point(298, 89);
            txtGuarNoLoadLossCurr.Name = "txtGuarNoLoadLossCurr";
            txtGuarNoLoadLossCurr.Size = new Size(140, 39);
            txtGuarNoLoadLossCurr.TabIndex = 1;
            // 
            // txtGuarNoLoadLoss
            // 
            txtGuarNoLoadLoss.Location = new Point(298, 46);
            txtGuarNoLoadLoss.Name = "txtGuarNoLoadLoss";
            txtGuarNoLoadLoss.Size = new Size(140, 39);
            txtGuarNoLoadLoss.TabIndex = 1;
            // 
            // label107
            // 
            label107.AutoSize = true;
            label107.Location = new Point(10, 92);
            label107.Name = "label107";
            label107.Size = new Size(280, 32);
            label107.TabIndex = 0;
            label107.Text = "Guar. No Load Curr (%)";
            // 
            // label108
            // 
            label108.AutoSize = true;
            label108.Location = new Point(496, 46);
            label108.Name = "label108";
            label108.Size = new Size(110, 32);
            label108.TabIndex = 0;
            label108.Text = "CT Ratio";
            // 
            // label109
            // 
            label109.AutoSize = true;
            label109.Location = new Point(10, 46);
            label109.Name = "label109";
            label109.Size = new Size(282, 32);
            label109.TabIndex = 0;
            label109.Text = "Guar. No Load Loss (W)";
            // 
            // label110
            // 
            label110.AutoSize = true;
            label110.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label110.Location = new Point(20, 17);
            label110.Name = "label110";
            label110.Size = new Size(231, 32);
            label110.TabIndex = 0;
            label110.Text = "Testing Parameters";
            // 
            // pnlHV
            // 
            pnlHV.BorderStyle = BorderStyle.FixedSingle;
            pnlHV.Controls.Add(panel5);
            pnlHV.Controls.Add(panel6);
            pnlHV.Controls.Add(panel8);
            pnlHV.Controls.Add(panel7);
            pnlHV.Location = new Point(3, 138);
            pnlHV.Name = "pnlHV";
            pnlHV.Size = new Size(1161, 1017);
            pnlHV.TabIndex = 41;
            pnlHV.Visible = false;
            // 
            // panel5
            // 
            panel5.Controls.Add(dgvNoloadLoss);
            panel5.Controls.Add(label101);
            panel5.Controls.Add(label90);
            panel5.Controls.Add(label89);
            panel5.Controls.Add(label88);
            panel5.Controls.Add(label85);
            panel5.Controls.Add(label84);
            panel5.Controls.Add(txtctr);
            panel5.Controls.Add(txtptr);
            panel5.Controls.Add(label47);
            panel5.Controls.Add(label50);
            panel5.Controls.Add(label87);
            panel5.Controls.Add(label86);
            panel5.Controls.Add(label57);
            panel5.Controls.Add(label55);
            panel5.Controls.Add(label54);
            panel5.Controls.Add(label51);
            panel5.Controls.Add(label48);
            panel5.Controls.Add(label52);
            panel5.Location = new Point(5, 57);
            panel5.Name = "panel5";
            panel5.Size = new Size(1105, 217);
            panel5.TabIndex = 30;
            // 
            // dgvNoloadLoss
            // 
            dgvNoloadLoss.AllowUserToAddRows = false;
            dgvNoloadLoss.AllowUserToDeleteRows = false;
            dgvNoloadLoss.AllowUserToResizeColumns = false;
            dgvNoloadLoss.AllowUserToResizeRows = false;
            dataGridViewCellStyle16.BackColor = Color.White;
            dgvNoloadLoss.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle16;
            dgvNoloadLoss.BackgroundColor = Color.White;
            dataGridViewCellStyle17.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = SystemColors.Control;
            dataGridViewCellStyle17.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle17.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle17.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle17.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle17.WrapMode = DataGridViewTriState.True;
            dgvNoloadLoss.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
            dgvNoloadLoss.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNoloadLoss.ColumnHeadersVisible = false;
            dgvNoloadLoss.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn15, dataGridViewTextBoxColumn16, dataGridViewTextBoxColumn17, dataGridViewTextBoxColumn18, dataGridViewTextBoxColumn19, Column1, Column2, Column3 });
            dataGridViewCellStyle18.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle18.BackColor = SystemColors.Window;
            dataGridViewCellStyle18.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            dataGridViewCellStyle18.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle18.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle18.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle18.WrapMode = DataGridViewTriState.False;
            dgvNoloadLoss.DefaultCellStyle = dataGridViewCellStyle18;
            dgvNoloadLoss.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvNoloadLoss.GridColor = SystemColors.ControlDark;
            dgvNoloadLoss.Location = new Point(1, 164);
            dgvNoloadLoss.Name = "dgvNoloadLoss";
            dataGridViewCellStyle19.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle19.BackColor = SystemColors.Control;
            dataGridViewCellStyle19.Font = new Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle19.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle19.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle19.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle19.WrapMode = DataGridViewTriState.True;
            dgvNoloadLoss.RowHeadersDefaultCellStyle = dataGridViewCellStyle19;
            dgvNoloadLoss.RowHeadersVisible = false;
            dgvNoloadLoss.RowHeadersWidth = 82;
            dataGridViewCellStyle20.BackColor = Color.White;
            dataGridViewCellStyle20.ForeColor = Color.Black;
            dataGridViewCellStyle20.SelectionBackColor = Color.White;
            dataGridViewCellStyle20.SelectionForeColor = Color.Black;
            dgvNoloadLoss.RowsDefaultCellStyle = dataGridViewCellStyle20;
            dgvNoloadLoss.RowTemplate.Height = 22;
            dgvNoloadLoss.ScrollBars = ScrollBars.None;
            dgvNoloadLoss.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvNoloadLoss.Size = new Size(1096, 43);
            dgvNoloadLoss.TabIndex = 57;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn6.HeaderText = "vms";
            dataGridViewTextBoxColumn6.MinimumWidth = 10;
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.Width = 80;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn7.HeaderText = "vmean";
            dataGridViewTextBoxColumn7.MinimumWidth = 10;
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.Width = 90;
            // 
            // dataGridViewTextBoxColumn15
            // 
            dataGridViewTextBoxColumn15.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn15.HeaderText = "I1";
            dataGridViewTextBoxColumn15.MinimumWidth = 10;
            dataGridViewTextBoxColumn15.Name = "dataGridViewTextBoxColumn15";
            dataGridViewTextBoxColumn15.Width = 90;
            // 
            // dataGridViewTextBoxColumn16
            // 
            dataGridViewTextBoxColumn16.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn16.HeaderText = "I2";
            dataGridViewTextBoxColumn16.MinimumWidth = 10;
            dataGridViewTextBoxColumn16.Name = "dataGridViewTextBoxColumn16";
            dataGridViewTextBoxColumn16.Width = 90;
            // 
            // dataGridViewTextBoxColumn17
            // 
            dataGridViewTextBoxColumn17.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn17.HeaderText = "I3";
            dataGridViewTextBoxColumn17.MinimumWidth = 10;
            dataGridViewTextBoxColumn17.Name = "dataGridViewTextBoxColumn17";
            dataGridViewTextBoxColumn17.Width = 90;
            // 
            // dataGridViewTextBoxColumn18
            // 
            dataGridViewTextBoxColumn18.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn18.HeaderText = "IAvg";
            dataGridViewTextBoxColumn18.MinimumWidth = 10;
            dataGridViewTextBoxColumn18.Name = "dataGridViewTextBoxColumn18";
            dataGridViewTextBoxColumn18.Width = 90;
            // 
            // dataGridViewTextBoxColumn19
            // 
            dataGridViewTextBoxColumn19.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn19.HeaderText = "W1";
            dataGridViewTextBoxColumn19.MinimumWidth = 10;
            dataGridViewTextBoxColumn19.Name = "dataGridViewTextBoxColumn19";
            dataGridViewTextBoxColumn19.Width = 90;
            // 
            // Column1
            // 
            Column1.HeaderText = "W2";
            Column1.MinimumWidth = 10;
            Column1.Name = "Column1";
            Column1.Width = 200;
            // 
            // Column2
            // 
            Column2.HeaderText = "W3";
            Column2.MinimumWidth = 10;
            Column2.Name = "Column2";
            Column2.Width = 200;
            // 
            // Column3
            // 
            Column3.HeaderText = "Losses";
            Column3.MinimumWidth = 10;
            Column3.Name = "Column3";
            Column3.Width = 200;
            // 
            // label101
            // 
            label101.AutoSize = true;
            label101.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label101.Location = new Point(563, 35);
            label101.Name = "label101";
            label101.Size = new Size(41, 32);
            label101.TabIndex = 56;
            label101.Text = "LV";
            // 
            // label90
            // 
            label90.BackColor = Color.FromArgb(250, 248, 240);
            label90.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label90.Location = new Point(345, 32);
            label90.Name = "label90";
            label90.Size = new Size(206, 39);
            label90.TabIndex = 1;
            label90.Text = "Energised From :";
            label90.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label89
            // 
            label89.BorderStyle = BorderStyle.FixedSingle;
            label89.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label89.Location = new Point(991, 130);
            label89.Name = "label89";
            label89.Size = new Size(110, 33);
            label89.TabIndex = 34;
            label89.Text = "Losses";
            // 
            // label88
            // 
            label88.BorderStyle = BorderStyle.FixedSingle;
            label88.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label88.Location = new Point(881, 130);
            label88.Name = "label88";
            label88.Size = new Size(110, 33);
            label88.TabIndex = 33;
            label88.Text = "W3";
            label88.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label85
            // 
            label85.BorderStyle = BorderStyle.FixedSingle;
            label85.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label85.Location = new Point(862, 32);
            label85.Name = "label85";
            label85.Size = new Size(61, 34);
            label85.TabIndex = 32;
            label85.Text = "CTR";
            // 
            // label84
            // 
            label84.BorderStyle = BorderStyle.FixedSingle;
            label84.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label84.Location = new Point(643, 32);
            label84.Name = "label84";
            label84.Size = new Size(61, 34);
            label84.TabIndex = 1;
            label84.Text = "PTR";
            // 
            // txtctr
            // 
            txtctr.Location = new Point(935, 28);
            txtctr.Name = "txtctr";
            txtctr.Size = new Size(115, 39);
            txtctr.TabIndex = 31;
            // 
            // txtptr
            // 
            txtptr.Location = new Point(718, 28);
            txtptr.Name = "txtptr";
            txtptr.Size = new Size(115, 39);
            txtptr.TabIndex = 31;
            // 
            // label47
            // 
            label47.AutoSize = true;
            label47.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            label47.Location = new Point(8, 10);
            label47.Name = "label47";
            label47.Size = new Size(343, 45);
            label47.TabIndex = 30;
            label47.Text = "No Load Loss Test";
            // 
            // label50
            // 
            label50.BorderStyle = BorderStyle.FixedSingle;
            label50.Controls.Add(label49);
            label50.Controls.Add(label56);
            label50.Controls.Add(label53);
            label50.Controls.Add(txtFrequency);
            label50.Controls.Add(txtTapNo);
            label50.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label50.Location = new Point(1, 78);
            label50.Name = "label50";
            label50.Size = new Size(1100, 52);
            label50.TabIndex = 1;
            label50.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label49
            // 
            label49.BackColor = Color.FromArgb(250, 248, 240);
            label49.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label49.Location = new Point(2, 6);
            label49.Name = "label49";
            label49.Size = new Size(110, 39);
            label49.TabIndex = 1;
            label49.Text = "Tap No.";
            label49.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label56
            // 
            label56.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label56.Location = new Point(214, 9);
            label56.Name = "label56";
            label56.Size = new Size(432, 32);
            label56.TabIndex = 1;
            label56.Text = "No Load Loss @100 % Rated Voltage";
            label56.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label53
            // 
            label53.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label53.Location = new Point(672, 8);
            label53.Name = "label53";
            label53.Size = new Size(195, 35);
            label53.TabIndex = 1;
            label53.Text = "Frequency [Hz]";
            // 
            // txtFrequency
            // 
            txtFrequency.Location = new Point(873, 6);
            txtFrequency.Name = "txtFrequency";
            txtFrequency.Size = new Size(80, 39);
            txtFrequency.TabIndex = 31;
            // 
            // txtTapNo
            // 
            txtTapNo.BorderStyle = BorderStyle.FixedSingle;
            txtTapNo.Location = new Point(119, 5);
            txtTapNo.Name = "txtTapNo";
            txtTapNo.Size = new Size(47, 39);
            txtTapNo.TabIndex = 31;
            // 
            // label87
            // 
            label87.BorderStyle = BorderStyle.FixedSingle;
            label87.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label87.Location = new Point(771, 130);
            label87.Name = "label87";
            label87.Size = new Size(110, 33);
            label87.TabIndex = 1;
            label87.Text = "W2";
            label87.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label86
            // 
            label86.BorderStyle = BorderStyle.FixedSingle;
            label86.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label86.Location = new Point(661, 130);
            label86.Name = "label86";
            label86.Size = new Size(110, 33);
            label86.TabIndex = 1;
            label86.Text = "W1";
            label86.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label57
            // 
            label57.BorderStyle = BorderStyle.FixedSingle;
            label57.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label57.Location = new Point(551, 130);
            label57.Name = "label57";
            label57.Size = new Size(110, 33);
            label57.TabIndex = 1;
            label57.Text = "IAvg";
            label57.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label55
            // 
            label55.BorderStyle = BorderStyle.FixedSingle;
            label55.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label55.Location = new Point(441, 130);
            label55.Name = "label55";
            label55.Size = new Size(110, 33);
            label55.TabIndex = 1;
            label55.Text = "I3";
            label55.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label54
            // 
            label54.BorderStyle = BorderStyle.FixedSingle;
            label54.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label54.Location = new Point(331, 130);
            label54.Name = "label54";
            label54.Size = new Size(110, 33);
            label54.TabIndex = 1;
            label54.Text = "I2";
            label54.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label51
            // 
            label51.BorderStyle = BorderStyle.FixedSingle;
            label51.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label51.Location = new Point(221, 130);
            label51.Name = "label51";
            label51.Size = new Size(110, 33);
            label51.TabIndex = 1;
            label51.Text = "I1";
            label51.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label48
            // 
            label48.BorderStyle = BorderStyle.FixedSingle;
            label48.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label48.Location = new Point(111, 130);
            label48.Name = "label48";
            label48.Size = new Size(110, 33);
            label48.TabIndex = 1;
            label48.Text = "Vmean";
            label48.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label52
            // 
            label52.BorderStyle = BorderStyle.FixedSingle;
            label52.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label52.Location = new Point(1, 130);
            label52.Name = "label52";
            label52.Size = new Size(110, 33);
            label52.TabIndex = 1;
            label52.Text = "Vms";
            label52.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel6
            // 
            panel6.Controls.Add(dgvLoadLoss);
            panel6.Controls.Add(label58);
            panel6.Controls.Add(label59);
            panel6.Controls.Add(label60);
            panel6.Controls.Add(label61);
            panel6.Controls.Add(txtLoadLossTap);
            panel6.Controls.Add(label98);
            panel6.Controls.Add(label92);
            panel6.Controls.Add(label97);
            panel6.Controls.Add(label65);
            panel6.Controls.Add(label63);
            panel6.Controls.Add(txtLoadLossctr);
            panel6.Controls.Add(txtLoadLossptr);
            panel6.Controls.Add(label64);
            panel6.Controls.Add(label68);
            panel6.Controls.Add(label91);
            panel6.Controls.Add(label93);
            panel6.Controls.Add(label94);
            panel6.Controls.Add(label95);
            panel6.Controls.Add(label96);
            panel6.Controls.Add(label62);
            panel6.Location = new Point(1, 308);
            panel6.Name = "panel6";
            panel6.Size = new Size(1102, 279);
            panel6.TabIndex = 31;
            // 
            // dgvLoadLoss
            // 
            dgvLoadLoss.AllowUserToAddRows = false;
            dgvLoadLoss.AllowUserToDeleteRows = false;
            dgvLoadLoss.AllowUserToResizeColumns = false;
            dgvLoadLoss.AllowUserToResizeRows = false;
            dataGridViewCellStyle21.BackColor = Color.White;
            dgvLoadLoss.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle21;
            dgvLoadLoss.BackgroundColor = Color.White;
            dataGridViewCellStyle22.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle22.BackColor = SystemColors.Control;
            dataGridViewCellStyle22.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle22.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle22.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle22.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle22.WrapMode = DataGridViewTriState.True;
            dgvLoadLoss.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle22;
            dgvLoadLoss.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoadLoss.ColumnHeadersVisible = false;
            dgvLoadLoss.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn8, dataGridViewTextBoxColumn9, dataGridViewTextBoxColumn10, dataGridViewTextBoxColumn11, dataGridViewTextBoxColumn13, dataGridViewTextBoxColumn14, dataGridViewTextBoxColumn20, dataGridViewTextBoxColumn29 });
            dataGridViewCellStyle23.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle23.BackColor = SystemColors.Window;
            dataGridViewCellStyle23.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            dataGridViewCellStyle23.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle23.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle23.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle23.WrapMode = DataGridViewTriState.False;
            dgvLoadLoss.DefaultCellStyle = dataGridViewCellStyle23;
            dgvLoadLoss.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvLoadLoss.GridColor = SystemColors.ControlDark;
            dgvLoadLoss.Location = new Point(84, 159);
            dgvLoadLoss.Name = "dgvLoadLoss";
            dataGridViewCellStyle24.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle24.BackColor = SystemColors.Control;
            dataGridViewCellStyle24.Font = new Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle24.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle24.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle24.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle24.WrapMode = DataGridViewTriState.True;
            dgvLoadLoss.RowHeadersDefaultCellStyle = dataGridViewCellStyle24;
            dgvLoadLoss.RowHeadersVisible = false;
            dgvLoadLoss.RowHeadersWidth = 82;
            dataGridViewCellStyle25.BackColor = Color.White;
            dataGridViewCellStyle25.ForeColor = Color.Black;
            dataGridViewCellStyle25.SelectionBackColor = Color.White;
            dataGridViewCellStyle25.SelectionForeColor = Color.Black;
            dgvLoadLoss.RowsDefaultCellStyle = dataGridViewCellStyle25;
            dgvLoadLoss.RowTemplate.Height = 22;
            dgvLoadLoss.ScrollBars = ScrollBars.None;
            dgvLoadLoss.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvLoadLoss.Size = new Size(968, 100);
            dgvLoadLoss.TabIndex = 58;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn5.HeaderText = "Temp";
            dataGridViewTextBoxColumn5.MinimumWidth = 10;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.Width = 80;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn8.HeaderText = "V";
            dataGridViewTextBoxColumn8.MinimumWidth = 10;
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.Width = 90;
            // 
            // dataGridViewTextBoxColumn9
            // 
            dataGridViewTextBoxColumn9.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn9.HeaderText = "I1";
            dataGridViewTextBoxColumn9.MinimumWidth = 10;
            dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            dataGridViewTextBoxColumn9.Width = 90;
            // 
            // dataGridViewTextBoxColumn10
            // 
            dataGridViewTextBoxColumn10.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn10.HeaderText = "I2";
            dataGridViewTextBoxColumn10.MinimumWidth = 10;
            dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            dataGridViewTextBoxColumn10.Width = 90;
            // 
            // dataGridViewTextBoxColumn11
            // 
            dataGridViewTextBoxColumn11.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn11.HeaderText = "I3";
            dataGridViewTextBoxColumn11.MinimumWidth = 10;
            dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            dataGridViewTextBoxColumn11.Width = 90;
            // 
            // dataGridViewTextBoxColumn13
            // 
            dataGridViewTextBoxColumn13.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn13.HeaderText = "W1";
            dataGridViewTextBoxColumn13.MinimumWidth = 10;
            dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            dataGridViewTextBoxColumn13.Width = 90;
            // 
            // dataGridViewTextBoxColumn14
            // 
            dataGridViewTextBoxColumn14.HeaderText = "W2";
            dataGridViewTextBoxColumn14.MinimumWidth = 10;
            dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
            dataGridViewTextBoxColumn14.Width = 200;
            // 
            // dataGridViewTextBoxColumn20
            // 
            dataGridViewTextBoxColumn20.HeaderText = "W3";
            dataGridViewTextBoxColumn20.MinimumWidth = 10;
            dataGridViewTextBoxColumn20.Name = "dataGridViewTextBoxColumn20";
            dataGridViewTextBoxColumn20.Width = 200;
            // 
            // dataGridViewTextBoxColumn29
            // 
            dataGridViewTextBoxColumn29.HeaderText = "W Amb";
            dataGridViewTextBoxColumn29.MinimumWidth = 10;
            dataGridViewTextBoxColumn29.Name = "dataGridViewTextBoxColumn29";
            dataGridViewTextBoxColumn29.Width = 200;
            // 
            // label58
            // 
            label58.BackColor = Color.FromArgb(250, 248, 240);
            label58.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label58.Location = new Point(402, 27);
            label58.Name = "label58";
            label58.Size = new Size(114, 39);
            label58.TabIndex = 43;
            label58.Text = "Tap No.";
            label58.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label59
            // 
            label59.BorderStyle = BorderStyle.FixedSingle;
            label59.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label59.Location = new Point(942, 125);
            label59.Name = "label59";
            label59.Size = new Size(110, 33);
            label59.TabIndex = 51;
            label59.Text = "W Amb";
            // 
            // label60
            // 
            label60.BorderStyle = BorderStyle.FixedSingle;
            label60.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label60.Location = new Point(833, 125);
            label60.Name = "label60";
            label60.Size = new Size(110, 33);
            label60.TabIndex = 50;
            label60.Text = "W3";
            label60.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label61
            // 
            label61.BorderStyle = BorderStyle.FixedSingle;
            label61.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label61.Location = new Point(926, 27);
            label61.Name = "label61";
            label61.Size = new Size(61, 34);
            label61.TabIndex = 49;
            label61.Text = "CTR";
            // 
            // txtLoadLossTap
            // 
            txtLoadLossTap.BorderStyle = BorderStyle.FixedSingle;
            txtLoadLossTap.Location = new Point(518, 23);
            txtLoadLossTap.Name = "txtLoadLossTap";
            txtLoadLossTap.Size = new Size(47, 39);
            txtLoadLossTap.TabIndex = 31;
            // 
            // label98
            // 
            label98.BorderStyle = BorderStyle.FixedSingle;
            label98.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label98.Location = new Point(5, 209);
            label98.Name = "label98";
            label98.Size = new Size(80, 50);
            label98.TabIndex = 44;
            // 
            // label92
            // 
            label92.BorderStyle = BorderStyle.FixedSingle;
            label92.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label92.Location = new Point(6, 159);
            label92.Name = "label92";
            label92.Size = new Size(79, 50);
            label92.TabIndex = 44;
            label92.Text = "100%";
            // 
            // label97
            // 
            label97.BorderStyle = BorderStyle.FixedSingle;
            label97.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label97.Location = new Point(6, 69);
            label97.Name = "label97";
            label97.Size = new Size(79, 89);
            label97.TabIndex = 44;
            label97.Text = "Total \r\nLoss \r\nAt";
            label97.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label65
            // 
            label65.BorderStyle = BorderStyle.FixedSingle;
            label65.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label65.Location = new Point(84, 69);
            label65.Name = "label65";
            label65.Size = new Size(91, 89);
            label65.TabIndex = 44;
            label65.Text = "Temp.\r\n  (°C)";
            // 
            // label63
            // 
            label63.BorderStyle = BorderStyle.FixedSingle;
            label63.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label63.Location = new Point(707, 27);
            label63.Name = "label63";
            label63.Size = new Size(61, 34);
            label63.TabIndex = 44;
            label63.Text = "PTR";
            // 
            // txtLoadLossctr
            // 
            txtLoadLossctr.Location = new Point(999, 23);
            txtLoadLossctr.Name = "txtLoadLossctr";
            txtLoadLossctr.Size = new Size(115, 39);
            txtLoadLossctr.TabIndex = 48;
            // 
            // txtLoadLossptr
            // 
            txtLoadLossptr.Location = new Point(782, 23);
            txtLoadLossptr.Name = "txtLoadLossptr";
            txtLoadLossptr.Size = new Size(115, 39);
            txtLoadLossptr.TabIndex = 47;
            // 
            // label64
            // 
            label64.BorderStyle = BorderStyle.FixedSingle;
            label64.Controls.Add(label66);
            label64.Controls.Add(label67);
            label64.Controls.Add(txtLoadLossFreq);
            label64.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label64.Location = new Point(173, 69);
            label64.Name = "label64";
            label64.Size = new Size(879, 56);
            label64.TabIndex = 45;
            label64.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label66
            // 
            label66.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label66.Location = new Point(93, 9);
            label66.Name = "label66";
            label66.Size = new Size(432, 32);
            label66.TabIndex = 1;
            label66.Text = "Load Loss @100 % Rated Voltage";
            label66.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label67
            // 
            label67.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label67.Location = new Point(549, 7);
            label67.Name = "label67";
            label67.Size = new Size(195, 35);
            label67.TabIndex = 1;
            label67.Text = "Frequency [Hz]";
            // 
            // txtLoadLossFreq
            // 
            txtLoadLossFreq.Location = new Point(773, 6);
            txtLoadLossFreq.Name = "txtLoadLossFreq";
            txtLoadLossFreq.Size = new Size(80, 39);
            txtLoadLossFreq.TabIndex = 31;
            // 
            // label68
            // 
            label68.BorderStyle = BorderStyle.FixedSingle;
            label68.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label68.Location = new Point(723, 125);
            label68.Name = "label68";
            label68.Size = new Size(110, 33);
            label68.TabIndex = 41;
            label68.Text = "W2";
            label68.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label91
            // 
            label91.BorderStyle = BorderStyle.FixedSingle;
            label91.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label91.Location = new Point(613, 125);
            label91.Name = "label91";
            label91.Size = new Size(110, 33);
            label91.TabIndex = 40;
            label91.Text = "W1";
            label91.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label93
            // 
            label93.BorderStyle = BorderStyle.FixedSingle;
            label93.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label93.Location = new Point(505, 125);
            label93.Name = "label93";
            label93.Size = new Size(110, 33);
            label93.TabIndex = 38;
            label93.Text = "I3";
            label93.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label94
            // 
            label94.BorderStyle = BorderStyle.FixedSingle;
            label94.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label94.Location = new Point(395, 125);
            label94.Name = "label94";
            label94.Size = new Size(110, 33);
            label94.TabIndex = 37;
            label94.Text = "I2";
            label94.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label95
            // 
            label95.BorderStyle = BorderStyle.FixedSingle;
            label95.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label95.Location = new Point(285, 125);
            label95.Name = "label95";
            label95.Size = new Size(110, 33);
            label95.TabIndex = 36;
            label95.Text = "I1";
            label95.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label96
            // 
            label96.BorderStyle = BorderStyle.FixedSingle;
            label96.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label96.Location = new Point(175, 125);
            label96.Name = "label96";
            label96.Size = new Size(110, 33);
            label96.TabIndex = 42;
            label96.Text = "V";
            label96.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label62
            // 
            label62.AutoSize = true;
            label62.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            label62.Location = new Point(11, 4);
            label62.Name = "label62";
            label62.Size = new Size(284, 45);
            label62.TabIndex = 31;
            label62.Text = "Load Loss Test";
            // 
            // panel8
            // 
            panel8.Controls.Add(label100);
            panel8.Controls.Add(label78);
            panel8.Controls.Add(label99);
            panel8.Controls.Add(label80);
            panel8.Controls.Add(label77);
            panel8.Controls.Add(label79);
            panel8.Controls.Add(label72);
            panel8.Controls.Add(label71);
            panel8.Controls.Add(label75);
            panel8.Controls.Add(label74);
            panel8.Controls.Add(richTextBox1);
            panel8.Controls.Add(label73);
            panel8.Location = new Point(8, 769);
            panel8.Name = "panel8";
            panel8.Size = new Size(1074, 228);
            panel8.TabIndex = 36;
            // 
            // label100
            // 
            label100.AutoSize = true;
            label100.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label100.Location = new Point(962, 182);
            label100.Name = "label100";
            label100.Size = new Size(53, 32);
            label100.TabIndex = 55;
            label100.Text = "mA";
            // 
            // label78
            // 
            label78.AutoSize = true;
            label78.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label78.Location = new Point(966, 49);
            label78.Name = "label78";
            label78.Size = new Size(53, 32);
            label78.TabIndex = 55;
            label78.Text = "mA";
            // 
            // label99
            // 
            label99.AutoSize = true;
            label99.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label99.Location = new Point(722, 181);
            label99.Name = "label99";
            label99.Size = new Size(214, 32);
            label99.TabIndex = 55;
            label99.Text = "Leakage Current :";
            // 
            // label80
            // 
            label80.AutoSize = true;
            label80.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label80.Location = new Point(962, 146);
            label80.Name = "label80";
            label80.Size = new Size(43, 32);
            label80.TabIndex = 55;
            label80.Text = "kV";
            // 
            // label77
            // 
            label77.AutoSize = true;
            label77.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label77.Location = new Point(726, 48);
            label77.Name = "label77";
            label77.Size = new Size(214, 32);
            label77.TabIndex = 55;
            label77.Text = "Leakage Current :";
            // 
            // label79
            // 
            label79.AutoSize = true;
            label79.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label79.Location = new Point(722, 143);
            label79.Name = "label79";
            label79.Size = new Size(210, 32);
            label79.TabIndex = 55;
            label79.Text = "Voltage Applied :";
            // 
            // label72
            // 
            label72.AutoSize = true;
            label72.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label72.Location = new Point(966, 13);
            label72.Name = "label72";
            label72.Size = new Size(43, 32);
            label72.TabIndex = 55;
            label72.Text = "kV";
            // 
            // label71
            // 
            label71.AutoSize = true;
            label71.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label71.Location = new Point(726, 10);
            label71.Name = "label71";
            label71.Size = new Size(210, 32);
            label71.TabIndex = 55;
            label71.Text = "Voltage Applied :";
            // 
            // label75
            // 
            label75.AutoSize = true;
            label75.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label75.Location = new Point(251, 48);
            label75.Name = "label75";
            label75.Size = new Size(48, 32);
            label75.TabIndex = 55;
            label75.Text = "HV";
            // 
            // label74
            // 
            label74.AutoSize = true;
            label74.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label74.Location = new Point(37, 48);
            label74.Name = "label74";
            label74.Size = new Size(210, 32);
            label74.TabIndex = 55;
            label74.Text = "Voltage Applied :";
            // 
            // richTextBox1
            // 
            richTextBox1.BorderStyle = BorderStyle.FixedSingle;
            richTextBox1.Location = new Point(23, 86);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(1001, 63);
            richTextBox1.TabIndex = 54;
            richTextBox1.Text = "";
            // 
            // label73
            // 
            label73.AutoSize = true;
            label73.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            label73.Location = new Point(11, 4);
            label73.Name = "label73";
            label73.Size = new Size(331, 45);
            label73.TabIndex = 31;
            label73.Text = "High Voltage Test";
            // 
            // panel7
            // 
            panel7.Controls.Add(txtInducedVoltage);
            panel7.Controls.Add(label69);
            panel7.Controls.Add(label70);
            panel7.Controls.Add(textBox1);
            panel7.Controls.Add(textBox2);
            panel7.Controls.Add(label76);
            panel7.Location = new Point(8, 592);
            panel7.Name = "panel7";
            panel7.Size = new Size(1074, 162);
            panel7.TabIndex = 36;
            // 
            // txtInducedVoltage
            // 
            txtInducedVoltage.BorderStyle = BorderStyle.FixedSingle;
            txtInducedVoltage.Location = new Point(23, 86);
            txtInducedVoltage.Name = "txtInducedVoltage";
            txtInducedVoltage.Size = new Size(1001, 63);
            txtInducedVoltage.TabIndex = 54;
            txtInducedVoltage.Text = "";
            // 
            // label69
            // 
            label69.BorderStyle = BorderStyle.FixedSingle;
            label69.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label69.Location = new Point(906, 37);
            label69.Name = "label69";
            label69.Size = new Size(61, 34);
            label69.TabIndex = 53;
            label69.Text = "CTR";
            // 
            // label70
            // 
            label70.BorderStyle = BorderStyle.FixedSingle;
            label70.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label70.Location = new Point(687, 37);
            label70.Name = "label70";
            label70.Size = new Size(61, 34);
            label70.TabIndex = 50;
            label70.Text = "PTR";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(979, 33);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(115, 39);
            textBox1.TabIndex = 52;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(762, 33);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(115, 39);
            textBox2.TabIndex = 51;
            // 
            // label76
            // 
            label76.AutoSize = true;
            label76.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            label76.Location = new Point(11, 4);
            label76.Name = "label76";
            label76.Size = new Size(481, 45);
            label76.TabIndex = 31;
            label76.Text = "Induced Over Voltage Test";
            // 
            // pnlRightSlider
            // 
            pnlRightSlider.BackColor = Color.FromArgb(240, 240, 240);
            pnlRightSlider.BorderStyle = BorderStyle.FixedSingle;
            pnlRightSlider.Dock = DockStyle.Left;
            pnlRightSlider.Location = new Point(0, 0);
            pnlRightSlider.Name = "pnlRightSlider";
            pnlRightSlider.Size = new Size(200, 1168);
            pnlRightSlider.TabIndex = 1;
            pnlRightSlider.UseCompatibleStateImageBehavior = false;
            pnlRightSlider.Click += pnlRightSlider_Click;
            pnlRightSlider.DoubleClick += pnlRightSlider_DoubleClick;
            pnlRightSlider.KeyPress += pnlRightSlider_KeyPress;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // backgroundWorker1
            // 
            backgroundWorker1.DoWork += backgroundWorker1_DoWork;
            // 
            // lblTrip1
            // 
            lblTrip1.AutoSize = true;
            lblTrip1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTrip1.ForeColor = Color.Red;
            lblTrip1.Interval = 500;
            lblTrip1.Location = new Point(20, 1340);
            lblTrip1.Msg = null;
            lblTrip1.Name = "lblTrip1";
            lblTrip1.Size = new Size(0, 37);
            lblTrip1.Start = false;
            lblTrip1.TabIndex = 3;
            lblTrip1.Visible = false;
            // 
            // lblTrip2
            // 
            lblTrip2.AutoSize = true;
            lblTrip2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTrip2.ForeColor = Color.Red;
            lblTrip2.Interval = 500;
            lblTrip2.Location = new Point(300, 1340);
            lblTrip2.Msg = null;
            lblTrip2.Name = "lblTrip2";
            lblTrip2.Size = new Size(0, 37);
            lblTrip2.Start = false;
            lblTrip2.TabIndex = 4;
            lblTrip2.Visible = false;
            // 
            // lblVoltDecreasing
            // 
            lblVoltDecreasing.AutoSize = true;
            lblVoltDecreasing.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblVoltDecreasing.ForeColor = Color.Orange;
            lblVoltDecreasing.Interval = 500;
            lblVoltDecreasing.Location = new Point(600, 1340);
            lblVoltDecreasing.Msg = null;
            lblVoltDecreasing.Name = "lblVoltDecreasing";
            lblVoltDecreasing.Size = new Size(0, 37);
            lblVoltDecreasing.Start = false;
            lblVoltDecreasing.TabIndex = 5;
            lblVoltDecreasing.Visible = false;
            // 
            // lblconnect1
            // 
            lblconnect1.AutoSize = true;
            lblconnect1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblconnect1.ForeColor = Color.Blue;
            lblconnect1.Interval = 500;
            lblconnect1.Location = new Point(900, 1340);
            lblconnect1.Msg = null;
            lblconnect1.Name = "lblconnect1";
            lblconnect1.Size = new Size(0, 37);
            lblconnect1.Start = false;
            lblconnect1.TabIndex = 6;
            lblconnect1.Visible = false;
            // 
            // lblconnect2
            // 
            lblconnect2.AutoSize = true;
            lblconnect2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblconnect2.ForeColor = Color.Blue;
            lblconnect2.Interval = 500;
            lblconnect2.Location = new Point(1200, 1340);
            lblconnect2.Msg = null;
            lblconnect2.Name = "lblconnect2";
            lblconnect2.Size = new Size(0, 37);
            lblconnect2.Start = false;
            lblconnect2.TabIndex = 7;
            lblconnect2.Visible = false;
            // 
            // LblVG
            // 
            LblVG.AutoSize = true;
            LblVG.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            LblVG.ForeColor = Color.Green;
            LblVG.Interval = 500;
            LblVG.Location = new Point(1500, 1340);
            LblVG.Msg = null;
            LblVG.Name = "LblVG";
            LblVG.Size = new Size(0, 37);
            LblVG.Start = false;
            LblVG.TabIndex = 8;
            LblVG.Visible = false;
            // 
            // TransformerTestingForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(2564, 1392);
            Controls.Add(splitContainer);
            Controls.Add(pnlNavigation);
            Controls.Add(pnlHeader);
            Controls.Add(lblTrip1);
            Controls.Add(lblTrip2);
            Controls.Add(lblVoltDecreasing);
            Controls.Add(lblconnect1);
            Controls.Add(lblconnect2);
            Controls.Add(LblVG);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(5);
            Name = "TransformerTestingForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " ";
            WindowState = FormWindowState.Maximized;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            pnlNavigation.ResumeLayout(false);
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            pnlSelectTest.ResumeLayout(false);
            pnlSelectTest.PerformLayout();
            PnlSelectTest1.ResumeLayout(false);
            PnlSelectTest1.PerformLayout();
            pnlLvTests.ResumeLayout(false);
            pnlLvTests.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWindingResistance).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVoltageRatio).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInsulationResistance).EndInit();
            pnlTestParameter.ResumeLayout(false);
            pnlTestParameter.PerformLayout();
            grpIR.ResumeLayout(false);
            grpIR.PerformLayout();
            grpVoltageRatio.ResumeLayout(false);
            grpVoltageRatio.PerformLayout();
            grpWindingResistance.ResumeLayout(false);
            grpWindingResistance.PerformLayout();
            pnlStartLVTest.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            GrpSelectHV.ResumeLayout(false);
            GrpSelectHV.PerformLayout();
            PnlHvSelectedTest2.ResumeLayout(false);
            PnlHvSelectedTest2.PerformLayout();
            pnlHvTestParameters.ResumeLayout(false);
            pnlHvTestParameters.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            pnlHV.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNoloadLoss).EndInit();
            label50.ResumeLayout(false);
            label50.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoadLoss).EndInit();
            label64.ResumeLayout(false);
            label64.PerformLayout();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel pnlHeader;
        private Label lblManufacturer;
        private ComboBox cmbManufacturer;
        private Label lblLotNo;
        private ComboBox cmbLotNo;
        private Button btnGenerateLot;
        private Button btnEditTransformer;
        private Button btnPrint;
        private Button btnClose;
        private Panel pnlNavigation;
        private Button btnWindingResistance;
        private Button btnVoltageRatio;
        private Button btnInsulationResistance;
        private Button btnNoLoadLoss;
        private Button btnLoadLoss;
        private Button btnIOVTest;
        private Button btnHVTest;
        private SplitContainer splitContainer;
        private ListView pnlLeftSlider;
        private Button btnToggleSplitter;
        private Panel pnlLeft;
        private ListView pnlRightSlider;
        private Button btnRightSlider;
        private Panel pnlRight;
        private DataGridView dgvWindingResistance;
        private Label label2;
        private Label label1;
        private Label label3;
        private Label label4;
        private Label label6;
        private Label label5;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private DataGridViewTextBoxColumn Tap;
        private DataGridViewTextBoxColumn Temp;
        private DataGridViewTextBoxColumn HVU;
        private DataGridViewTextBoxColumn HVVW;
        private DataGridViewTextBoxColumn HVWU;
        private DataGridViewTextBoxColumn LVUN;
        private DataGridViewTextBoxColumn LVVN;
        private DataGridViewTextBoxColumn LVWN;
        private Button btnAquire;
        private Button btnSave;
        private Panel panel1;
        private Panel panel2;
        private Label lblhvVoltage;
        private Button button1;
        private Button button2;
        private Label label12;
        private Label label14;
        private Label label18;
        private Label label21;
        private Label label22;
        private Label label13;
        private Label label15;
        private Label label19;
        private Label label16;
        private Label lbllvVoltage;
        private Label lblRatio;
        private Label label20;
        private Label label23;
        private Label label24;
        private Label label25;
        private Label label26;
        private Button btnAquireVoltage;
        private Button btnSaveVoltage;
        private Label label27;
        private Label label28;
        private Label label29;
        private Label label30;
        private Panel panel4;
        private Label label32;
        private Label label33;
        private Label label34;
        private Label label35;
        private Button btnAquireIR;
        private Button btnSaveIR;
        private Label label39;
        private Label label40;
        private Label label41;
        private Label label37;
        private Label label38;
        private Label label36;
        private Label label31;
        private Label label42;
        private Button btnDelete;
        private Button btnTransfer;
        private Label label43;
        private DateTimePicker testDate;
        private Label label44;
        private Button btnCloseLV;
        private Label label45;
        private Button btnTestingParameter;
        private Button btnSelectTest;
        private Panel pnlLvTests;
        private Panel pnlTestParameter;
        private Label label11;
        private GroupBox grpWindingResistance;
        private GroupBox grpVoltageRatio;
        private Label label17;
        private Label label46;
        private TextBox txtLVResis;
        private TextBox txtHVResis;
        private TextBox txtTolerence;
        private ComboBox cmbLvCurrent;
        private ComboBox cmbHvCurrent;
        private ComboBox cmbIteration;
        private ComboBox cmbVoltage;
        private GroupBox grpIR;
        private ComboBox cmbTime;
        private ComboBox cmb_prim_sec;
        private ComboBox Cmb_sec_e;
        private ComboBox cmb_prim_e;
        private Button btnTestParameterOk;
        private Panel pnlSelectTest;
        private CheckBox ChkVoltage;
        private CheckBox ChkVector;
        private CheckBox ChkAll1;
        private CheckBox ChkWinding;
        private CheckBox ChkInsulation;
        private Button btnOk;
        private Panel pnlHV;
        private Panel panel5;
        private Label label47;
        private Label label49;
        private Label label50;
        private Label label52;
        private Label label53;
        private Label label56;
        private Panel panel6;
        private Label label62;
        private Panel panel7;
        private Label label76;
        private TextBox txtTapNo;
        private TextBox txtFrequency;
        private Label label84;
        private Label label85;
        private TextBox txtptr;
        private TextBox txtctr;
        private Label label55;
        private Label label54;
        private Label label51;
        private Label label48;
        private Label label57;
        private Label label87;
        private Label label86;
        private Label label88;
        private Label label89;
        private Label label90;
        private Label label58;
        private Label label59;
        private Label label60;
        private Label label61;
        private Label label63;
        private TextBox txtLoadLossctr;
        private TextBox txtLoadLossptr;
        private Label label64;
        private Label label66;
        private Label label67;
        private TextBox txtLoadLossFreq;
        private Label label68;
        private Label label91;
        private Label label93;
        private Label label94;
        private Label label95;
        private Label label65;
        private Label label96;
        private Label label97;
        private Label label92;
        private Label label98;
        private TextBox txtLoadLossTap;
        private RichTextBox txtInducedVoltage;
        private Label label69;
        private Label label70;
        private TextBox textBox1;
        private TextBox textBox2;
        private Panel panel8;
        private RichTextBox richTextBox1;
        private Label label73;
        private Label label74;
        private Label label75;
        private Label label78;
        private Label label77;
        private Label label72;
        private Label label71;
        private Label label100;
        private Label label99;
        private Label label80;
        private Label label79;
        private Label label101;
        private Panel pnlHvTestParameters;
        private Button btnOKhv;
        private GroupBox groupBox1;
        private Label label102;
        private GroupBox groupBox2;
        private ComboBox cmbctRatioLoadLoss;
        private GroupBox groupBox3;
        private ComboBox cmbptRatio;
        private ComboBox cmbctRatio;
        private TextBox txtGuarNoLoadLossTestParam;
        private Label label106;
        private Label label107;
        private Label label108;
        private Label label109;
        private Label label110;
        private CheckBox chkctpt;
        private CheckBox chkctptLoadLoss;
        private Label label103;
        private ComboBox cmbptRatioLoadLoss;
        private TextBox txtLoadLossGuar;
        private Label label105;
        private Label label104;
        private CheckBox chkctptInduced;
        private Label label83;
        private ComboBox cmbptRatioInduced;
        private Label label81;
        private TextBox txtInducedFreq;
        private TextBox txtInducedTime;
        private ComboBox cmbctRatioInduced;
        private Label label82;
        private GroupBox groupBox4;
        private Label label113;
        private Label label112;
        private Label label111;
        private ComboBox cmbTimeSourceTest;
        private TextBox txtSourcelv;
        private TextBox txtSourcehv;
        private Button btnShifttoLv;
        private Button BtnOtherDetails;
        private Button btnSelectTestHv;
        private Button btnTestingParameter2;
        private Panel GrpSelectHV;
        private CheckBox chkll;
        private CheckBox chkIR;
        private CheckBox chkiov;
        private Button BtnSelectTestUseHV;
        private CheckBox chkAll2;
        private CheckBox chkNoLoadLoss;
        private TextBox txtGuarNoLoadLossCurr;
        private TextBox txtGuarNoLoadLoss
            ;
        private Panel pnlStartLVTest;
        private Button btnLvStart;
        private ImageList imageList2;
        private ImageList imageList1;
        private Label Label26_LV;
        private ComboBox cmbTapLV;
        private ComboBox CmbTapHV;
        private Label label114;
        private CheckBox chkVector_1;
        private Panel PnlSelectTest1;
        private Button btnHvStart;
        private Panel PnlHvSelectedTest2;
        private CheckBox ChkHV;
        private System.Windows.Forms.Timer timer1;
        private LabelMsg lblconnect2;
        private LabelMsg lblVoltDecreasing;
        private LabelMsg lblTrip2;
        private LabelMsg lblTrip1;
        private LabelMsg lblconnect1;
        private LabelMsg LblVG;
        private Label LblMsg;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Panel panel9;
        private ComboBox Cmbpartno;
        private Label label115;
        private ComboBox cmbHVsrno;
        private Label label116;
        private Label label117;
        private TextBox txthv_templatename;
        private Label label118;
        private TextBox Txt_Trafosrno;
        private DataGridView dgvVoltageRatio;
        private DataGridView dgvInsulationResistance;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn28;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn30;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn31;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn32;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn36;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn37;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn38;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn39;
        private DataGridView dgvNoloadLoss;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn15;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn16;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn17;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn18;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn19;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridView dgvLoadLoss;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn20;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn29;
        private Label lblsrno_1;
        private Label label120;
    }
}
