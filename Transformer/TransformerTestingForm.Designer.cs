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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TransformerTestingForm));
            DataGridViewCellStyle dataGridViewCellStyle65 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle66 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle67 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle68 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle69 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle70 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle71 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle72 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle73 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle74 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle75 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle76 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle77 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle78 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle79 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle80 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle81 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle82 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle83 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle84 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle85 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle86 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle87 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle88 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle89 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle90 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle91 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle92 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle93 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle94 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle95 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle96 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            panel11 = new Panel();
            btnEditTransformer = new MaterialSkin.Controls.MaterialButton();
            btnPrint = new MaterialSkin.Controls.MaterialButton();
            btnClose = new MaterialSkin.Controls.MaterialButton();
            btnGenerateLot = new MaterialSkin.Controls.MaterialButton();
            lblManufacturer = new Label();
            txtManufacturer = new TextBox();
            lblLotNo = new Label();
            cmbLotNo = new ComboBox();
            panel9 = new Panel();
            label118 = new Label();
            Txt_Trafosrno = new TextBox();
            label117 = new Label();
            txthv_templatename = new TextBox();
            cmbHVsrno = new ComboBox();
            label116 = new Label();
            Cmbpartno = new ComboBox();
            label115 = new Label();
            pnlNavigation = new Panel();
            panel13 = new Panel();
            btnNoLoadLoss = new MaterialSkin.Controls.MaterialButton();
            btnLoadLoss = new MaterialSkin.Controls.MaterialButton();
            btnHVTest = new MaterialSkin.Controls.MaterialButton();
            btnIOVTest = new MaterialSkin.Controls.MaterialButton();
            panel12 = new Panel();
            btnInsulationResistance = new MaterialSkin.Controls.MaterialButton();
            btnWindingResistance = new MaterialSkin.Controls.MaterialButton();
            btnVoltageRatio = new MaterialSkin.Controls.MaterialButton();
            splitContainer = new SplitContainer();
            btnToggleSplitter = new MaterialSkin.Controls.MaterialButton();
            pnlLeftSlider = new ListView();
            imageList2 = new ImageList(components);
            pnlLeft = new Panel();
            LblMsg = new Label();
            btnSelectTest = new MaterialSkin.Controls.MaterialButton();
            btnTestingParameter = new MaterialSkin.Controls.MaterialButton();
            pnlStartLVTest = new Panel();
            btnLvStart = new MaterialSkin.Controls.MaterialButton();
            pnlTestParameter = new Panel();
            btnTestParameterOk = new MaterialSkin.Controls.MaterialButton();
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
            pnlSelectTest = new Panel();
            PnlSelectTest1 = new Panel();
            ChkAll1 = new CheckBox();
            chkVector_1 = new CheckBox();
            ChkVoltage = new CheckBox();
            ChkInsulation = new CheckBox();
            ChkWinding = new CheckBox();
            ChkVector = new CheckBox();
            cmbTapLV = new ComboBox();
            btnOk = new MaterialSkin.Controls.MaterialButton();
            Label26_LV = new Label();
            pnlLvTests = new Panel();
            panel1 = new Panel();
            label21 = new Label();
            label9 = new Label();
            btnAquire = new MaterialSkin.Controls.MaterialButton();
            btnSave = new MaterialSkin.Controls.MaterialButton();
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
            btnVoltageRatioAqu = new MaterialSkin.Controls.MaterialButton();
            btnRatioSave = new MaterialSkin.Controls.MaterialButton();
            label12 = new Label();
            label14 = new Label();
            label16 = new Label();
            label18 = new Label();
            panel4 = new Panel();
            lblTime = new Label();
            dgvInsulationResistance = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn39 = new DataGridViewTextBoxColumn();
            label42 = new Label();
            LblHV_LV_Volt = new Label();
            label38 = new Label();
            LblLV_E_Volt = new Label();
            LblHV_E_Volt = new Label();
            label33 = new Label();
            label34 = new Label();
            label35 = new Label();
            btnAquireIR = new MaterialSkin.Controls.MaterialButton();
            btnDelete = new MaterialSkin.Controls.MaterialButton();
            btnSaveIR = new MaterialSkin.Controls.MaterialButton();
            label39 = new Label();
            label31 = new Label();
            label40 = new Label();
            label41 = new Label();
            btnCloseLV = new MaterialSkin.Controls.MaterialButton();
            testDate = new DateTimePicker();
            label43 = new Label();
            label45 = new Label();
            label44 = new Label();
            btnTransfer = new MaterialSkin.Controls.MaterialButton();
            btnRightSlider = new MaterialSkin.Controls.MaterialButton();
            pnlRight = new Panel();
            btnTestingParameter2 = new MaterialSkin.Controls.MaterialButton();
            btnSelectTestHv = new MaterialSkin.Controls.MaterialButton();
            btnHvStart = new MaterialSkin.Controls.MaterialButton();
            pnlHV = new Panel();
            lblsrno_1 = new Label();
            btnSaveHV = new MaterialSkin.Controls.MaterialButton();
            TestLabel = new Label();
            panel10 = new Panel();
            label149 = new Label();
            dgvHVIR = new DataGridView();
            dataGridViewTextBoxColumn45 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn46 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn47 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn48 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn49 = new DataGridViewTextBoxColumn();
            label141 = new Label();
            label142 = new Label();
            label143 = new Label();
            label144 = new Label();
            label145 = new Label();
            label146 = new Label();
            label147 = new Label();
            label148 = new Label();
            label150 = new Label();
            label151 = new Label();
            label134 = new Label();
            dgvHVVoltRatio = new DataGridView();
            dataGridViewTextBoxColumn33 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn35 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn40 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn41 = new DataGridViewTextBoxColumn();
            label138 = new Label();
            label135 = new Label();
            label140 = new Label();
            label139 = new Label();
            label136 = new Label();
            label137 = new Label();
            Ptimer = new Panel();
            label32 = new Label();
            panel3 = new Panel();
            label124 = new Label();
            label125 = new Label();
            label126 = new Label();
            dgvHVWindingResistance = new DataGridView();
            dataGridViewTextBoxColumn12 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn21 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn22 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn23 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn24 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn25 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn26 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn27 = new DataGridViewTextBoxColumn();
            label127 = new Label();
            label128 = new Label();
            label129 = new Label();
            label130 = new Label();
            label131 = new Label();
            label132 = new Label();
            label133 = new Label();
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
            Column11 = new DataGridViewTextBoxColumn();
            Column12 = new DataGridViewTextBoxColumn();
            Column13 = new DataGridViewTextBoxColumn();
            Column14 = new DataGridViewTextBoxColumn();
            Column15 = new DataGridViewTextBoxColumn();
            label101 = new Label();
            label90 = new Label();
            label89 = new Label();
            label88 = new Label();
            label85 = new Label();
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
            lblDataBits = new Label();
            txtctr = new TextBox();
            txtptr = new TextBox();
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
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            Column9 = new DataGridViewTextBoxColumn();
            Column10 = new DataGridViewTextBoxColumn();
            label123 = new Label();
            label122 = new Label();
            label58 = new Label();
            label59 = new Label();
            label60 = new Label();
            label61 = new Label();
            lbl100 = new Label();
            lbl50 = new Label();
            label97 = new Label();
            label65 = new Label();
            label63 = new Label();
            txtLoadLossctr = new TextBox();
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
            TxtVoltage = new TextBox();
            TxtRating = new TextBox();
            txtLoadLossTap = new TextBox();
            txtLoadLossptr = new TextBox();
            label62 = new Label();
            panel8 = new Panel();
            label75 = new Label();
            label72 = new Label();
            label74 = new Label();
            label71 = new Label();
            label78 = new Label();
            label37 = new Label();
            label77 = new Label();
            label36 = new Label();
            lblLVCurr = new Label();
            lblHVCurr = new Label();
            lblLVVolt = new Label();
            lblLV = new Label();
            lblHV = new Label();
            TxtLV = new RichTextBox();
            TxtHV = new RichTextBox();
            label73 = new Label();
            lblHVVolt = new Label();
            panel7 = new Panel();
            txtInducedVoltage = new RichTextBox();
            label69 = new Label();
            label70 = new Label();
            txtinducedctr = new TextBox();
            txtinducedptr = new TextBox();
            label76 = new Label();
            lblA3 = new Label();
            lblA2 = new Label();
            lblA1 = new Label();
            lbl_iov_curr3 = new Label();
            lbl_iov_curr2 = new Label();
            lbl_iov_curr1 = new Label();
            label120 = new Label();
            pnlHvTestParameters = new Panel();
            groupBox4 = new GroupBox();
            label113 = new Label();
            label112 = new Label();
            label111 = new Label();
            cmbTimeSourceTest = new ComboBox();
            txtSourcelv = new TextBox();
            txtSourcehv = new TextBox();
            btnShifttoLv = new MaterialSkin.Controls.MaterialButton();
            BtnOtherDetails = new MaterialSkin.Controls.MaterialButton();
            btnOKhv = new MaterialSkin.Controls.MaterialButton();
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
            GrpSelectHV = new Panel();
            PnlHvSelectedTest2 = new Panel();
            chkAll2 = new CheckBox();
            chkLV = new CheckBox();
            ChkHV = new CheckBox();
            chkll = new CheckBox();
            chkNoLoadLoss = new CheckBox();
            chkiov = new CheckBox();
            CmbTapHV = new ComboBox();
            BtnSelectTestUseHV = new MaterialSkin.Controls.MaterialButton();
            label114 = new Label();
            pnlRightSlider = new ListView();
            imageList1 = new ImageList(components);
            timer1 = new System.Windows.Forms.Timer(components);
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            timer2 = new System.Windows.Forms.Timer(components);
            txtRevPolarity = new TextBox();
            label79 = new Label();
            pnlHeader.SuspendLayout();
            panel11.SuspendLayout();
            panel9.SuspendLayout();
            pnlNavigation.SuspendLayout();
            panel13.SuspendLayout();
            panel12.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            pnlLeft.SuspendLayout();
            pnlStartLVTest.SuspendLayout();
            pnlTestParameter.SuspendLayout();
            grpIR.SuspendLayout();
            grpVoltageRatio.SuspendLayout();
            grpWindingResistance.SuspendLayout();
            pnlSelectTest.SuspendLayout();
            PnlSelectTest1.SuspendLayout();
            pnlLvTests.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWindingResistance).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVoltageRatio).BeginInit();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInsulationResistance).BeginInit();
            pnlRight.SuspendLayout();
            pnlHV.SuspendLayout();
            panel10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHVIR).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHVVoltRatio).BeginInit();
            Ptimer.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHVWindingResistance).BeginInit();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNoloadLoss).BeginInit();
            label50.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoadLoss).BeginInit();
            label64.SuspendLayout();
            panel8.SuspendLayout();
            panel7.SuspendLayout();
            pnlHvTestParameters.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            GrpSelectHV.SuspendLayout();
            PnlHvSelectedTest2.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
            pnlHeader.Controls.Add(panel11);
            pnlHeader.Controls.Add(lblManufacturer);
            pnlHeader.Controls.Add(txtManufacturer);
            pnlHeader.Controls.Add(lblLotNo);
            pnlHeader.Controls.Add(cmbLotNo);
            pnlHeader.Controls.Add(panel9);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(2, 30);
            pnlHeader.Margin = new Padding(3, 2, 3, 2);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1302, 57);
            pnlHeader.TabIndex = 0;
            // 
            // panel11
            // 
            panel11.Controls.Add(btnEditTransformer);
            panel11.Controls.Add(btnPrint);
            panel11.Controls.Add(btnClose);
            panel11.Controls.Add(btnGenerateLot);
            panel11.Location = new Point(716, 29);
            panel11.Margin = new Padding(2, 1, 2, 1);
            panel11.Name = "panel11";
            panel11.Size = new Size(488, 26);
            panel11.TabIndex = 9;
            // 
            // btnEditTransformer
            // 
            btnEditTransformer.AutoSize = false;
            btnEditTransformer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnEditTransformer.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnEditTransformer.Depth = 0;
            btnEditTransformer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditTransformer.ForeColor = Color.White;
            btnEditTransformer.HighEmphasis = true;
            btnEditTransformer.Icon = null;
            btnEditTransformer.Location = new Point(151, 6);
            btnEditTransformer.Margin = new Padding(3, 2, 3, 2);
            btnEditTransformer.MouseState = MaterialSkin.MouseState.HOVER;
            btnEditTransformer.Name = "btnEditTransformer";
            btnEditTransformer.NoAccentTextColor = Color.Empty;
            btnEditTransformer.Size = new Size(161, 19);
            btnEditTransformer.TabIndex = 5;
            btnEditTransformer.Text = "Edit Transformer";
            btnEditTransformer.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnEditTransformer.UseAccentColor = false;
            btnEditTransformer.Click += btnEditTransformer_Click_1;
            // 
            // btnPrint
            // 
            btnPrint.AutoSize = false;
            btnPrint.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnPrint.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnPrint.Depth = 0;
            btnPrint.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPrint.ForeColor = Color.White;
            btnPrint.HighEmphasis = true;
            btnPrint.Icon = null;
            btnPrint.Location = new Point(324, 6);
            btnPrint.Margin = new Padding(3, 2, 3, 2);
            btnPrint.MouseState = MaterialSkin.MouseState.HOVER;
            btnPrint.Name = "btnPrint";
            btnPrint.NoAccentTextColor = Color.Empty;
            btnPrint.Size = new Size(64, 19);
            btnPrint.TabIndex = 6;
            btnPrint.Text = "Print";
            btnPrint.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnPrint.UseAccentColor = false;
            // 
            // btnClose
            // 
            btnClose.AutoSize = false;
            btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnClose.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnClose.Depth = 0;
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.HighEmphasis = true;
            btnClose.Icon = null;
            btnClose.Location = new Point(401, 6);
            btnClose.Margin = new Padding(3, 2, 3, 2);
            btnClose.MouseState = MaterialSkin.MouseState.HOVER;
            btnClose.Name = "btnClose";
            btnClose.NoAccentTextColor = Color.Empty;
            btnClose.Size = new Size(66, 21);
            btnClose.TabIndex = 7;
            btnClose.Text = "Close";
            btnClose.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnClose.UseAccentColor = false;
            // 
            // btnGenerateLot
            // 
            btnGenerateLot.AutoSize = false;
            btnGenerateLot.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnGenerateLot.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnGenerateLot.Depth = 0;
            btnGenerateLot.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGenerateLot.ForeColor = Color.White;
            btnGenerateLot.HighEmphasis = true;
            btnGenerateLot.Icon = null;
            btnGenerateLot.Location = new Point(10, 6);
            btnGenerateLot.Margin = new Padding(3, 2, 3, 2);
            btnGenerateLot.MouseState = MaterialSkin.MouseState.HOVER;
            btnGenerateLot.Name = "btnGenerateLot";
            btnGenerateLot.NoAccentTextColor = Color.Empty;
            btnGenerateLot.Size = new Size(126, 19);
            btnGenerateLot.TabIndex = 4;
            btnGenerateLot.Text = "Generate Lot";
            btnGenerateLot.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnGenerateLot.UseAccentColor = false;
            // 
            // lblManufacturer
            // 
            lblManufacturer.AutoSize = true;
            lblManufacturer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblManufacturer.ForeColor = Color.White;
            lblManufacturer.Location = new Point(7, 11);
            lblManufacturer.Name = "lblManufacturer";
            lblManufacturer.Size = new Size(99, 19);
            lblManufacturer.TabIndex = 0;
            lblManufacturer.Text = "Manufacturer";
            // 
            // txtManufacturer
            // 
            txtManufacturer.Font = new Font("Segoe UI", 9F);
            txtManufacturer.ForeColor = Color.Silver;
            txtManufacturer.Location = new Point(109, 11);
            txtManufacturer.Margin = new Padding(3, 2, 3, 2);
            txtManufacturer.Name = "txtManufacturer";
            txtManufacturer.Size = new Size(406, 23);
            txtManufacturer.TabIndex = 1;
            txtManufacturer.Text = "Select One";
            // 
            // lblLotNo
            // 
            lblLotNo.AutoSize = true;
            lblLotNo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLotNo.ForeColor = Color.White;
            lblLotNo.Location = new Point(521, 13);
            lblLotNo.Name = "lblLotNo";
            lblLotNo.Size = new Size(54, 19);
            lblLotNo.TabIndex = 2;
            lblLotNo.Text = "Lot No";
            // 
            // cmbLotNo
            // 
            cmbLotNo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLotNo.Font = new Font("Segoe UI", 9F);
            cmbLotNo.Items.AddRange(new object[] { "1", "2", "3", "4", "5" });
            cmbLotNo.Location = new Point(584, 11);
            cmbLotNo.Margin = new Padding(3, 2, 3, 2);
            cmbLotNo.Name = "cmbLotNo";
            cmbLotNo.Size = new Size(132, 23);
            cmbLotNo.TabIndex = 3;
            cmbLotNo.SelectedIndexChanged += cmbLotNo_SelectedIndexChanged;
            // 
            // panel9
            // 
            panel9.BorderStyle = BorderStyle.FixedSingle;
            panel9.Controls.Add(label118);
            panel9.Controls.Add(Txt_Trafosrno);
            panel9.Controls.Add(label117);
            panel9.Controls.Add(txthv_templatename);
            panel9.Controls.Add(cmbHVsrno);
            panel9.Controls.Add(label116);
            panel9.Controls.Add(Cmbpartno);
            panel9.Controls.Add(label115);
            panel9.Location = new Point(9, 3);
            panel9.Margin = new Padding(2, 1, 2, 1);
            panel9.Name = "panel9";
            panel9.Size = new Size(1190, 24);
            panel9.TabIndex = 8;
            panel9.Visible = false;
            // 
            // label118
            // 
            label118.AutoSize = true;
            label118.Location = new Point(320, 4);
            label118.Margin = new Padding(2, 0, 2, 0);
            label118.Name = "label118";
            label118.Size = new Size(50, 15);
            label118.TabIndex = 7;
            label118.Text = "label118";
            // 
            // Txt_Trafosrno
            // 
            Txt_Trafosrno.Location = new Point(397, 1);
            Txt_Trafosrno.Margin = new Padding(2, 1, 2, 1);
            Txt_Trafosrno.Name = "Txt_Trafosrno";
            Txt_Trafosrno.Size = new Size(140, 23);
            Txt_Trafosrno.TabIndex = 6;
            // 
            // label117
            // 
            label117.AutoSize = true;
            label117.Location = new Point(900, 4);
            label117.Margin = new Padding(2, 0, 2, 0);
            label117.Name = "label117";
            label117.Size = new Size(50, 15);
            label117.TabIndex = 5;
            label117.Text = "Part No.";
            // 
            // txthv_templatename
            // 
            txthv_templatename.Location = new Point(968, 2);
            txthv_templatename.Margin = new Padding(2, 1, 2, 1);
            txthv_templatename.Name = "txthv_templatename";
            txthv_templatename.Size = new Size(110, 23);
            txthv_templatename.TabIndex = 4;
            // 
            // cmbHVsrno
            // 
            cmbHVsrno.FormattingEnabled = true;
            cmbHVsrno.Location = new Point(701, 4);
            cmbHVsrno.Margin = new Padding(2, 1, 2, 1);
            cmbHVsrno.Name = "cmbHVsrno";
            cmbHVsrno.Size = new Size(132, 23);
            cmbHVsrno.TabIndex = 3;
            cmbHVsrno.SelectedIndexChanged += cmbHVsrno_SelectedIndexChanged;
            // 
            // label116
            // 
            label116.AutoSize = true;
            label116.Location = new Point(606, 7);
            label116.Margin = new Padding(2, 0, 2, 0);
            label116.Name = "label116";
            label116.Size = new Size(84, 15);
            label116.TabIndex = 2;
            label116.Text = "Select Part No.";
            // 
            // Cmbpartno
            // 
            Cmbpartno.FormattingEnabled = true;
            Cmbpartno.Location = new Point(135, 0);
            Cmbpartno.Margin = new Padding(2, 1, 2, 1);
            Cmbpartno.Name = "Cmbpartno";
            Cmbpartno.Size = new Size(132, 23);
            Cmbpartno.TabIndex = 1;
            Cmbpartno.SelectedIndexChanged += Cmbpartno_SelectedIndexChanged;
            // 
            // label115
            // 
            label115.AutoSize = true;
            label115.Location = new Point(40, 3);
            label115.Margin = new Padding(2, 0, 2, 0);
            label115.Name = "label115";
            label115.Size = new Size(84, 15);
            label115.TabIndex = 0;
            label115.Text = "Select Part No.";
            // 
            // pnlNavigation
            // 
            pnlNavigation.Controls.Add(panel13);
            pnlNavigation.Controls.Add(panel12);
            pnlNavigation.Dock = DockStyle.Top;
            pnlNavigation.Location = new Point(2, 87);
            pnlNavigation.Margin = new Padding(3, 2, 3, 2);
            pnlNavigation.Name = "pnlNavigation";
            pnlNavigation.Size = new Size(1302, 40);
            pnlNavigation.TabIndex = 1;
            // 
            // panel13
            // 
            panel13.BorderStyle = BorderStyle.FixedSingle;
            panel13.Controls.Add(btnNoLoadLoss);
            panel13.Controls.Add(btnLoadLoss);
            panel13.Controls.Add(btnHVTest);
            panel13.Controls.Add(btnIOVTest);
            panel13.Location = new Point(578, 4);
            panel13.Margin = new Padding(2, 1, 2, 1);
            panel13.Name = "panel13";
            panel13.Size = new Size(626, 33);
            panel13.TabIndex = 8;
            // 
            // btnNoLoadLoss
            // 
            btnNoLoadLoss.AutoSize = false;
            btnNoLoadLoss.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnNoLoadLoss.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnNoLoadLoss.Depth = 0;
            btnNoLoadLoss.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNoLoadLoss.ForeColor = Color.White;
            btnNoLoadLoss.HighEmphasis = true;
            btnNoLoadLoss.Icon = null;
            btnNoLoadLoss.Location = new Point(20, 5);
            btnNoLoadLoss.Margin = new Padding(3, 2, 3, 2);
            btnNoLoadLoss.MouseState = MaterialSkin.MouseState.HOVER;
            btnNoLoadLoss.Name = "btnNoLoadLoss";
            btnNoLoadLoss.NoAccentTextColor = Color.Empty;
            btnNoLoadLoss.Size = new Size(123, 23);
            btnNoLoadLoss.TabIndex = 3;
            btnNoLoadLoss.Text = "No Load Loss";
            btnNoLoadLoss.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnNoLoadLoss.UseAccentColor = false;
            // 
            // btnLoadLoss
            // 
            btnLoadLoss.AutoSize = false;
            btnLoadLoss.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnLoadLoss.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnLoadLoss.Depth = 0;
            btnLoadLoss.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLoadLoss.ForeColor = Color.White;
            btnLoadLoss.HighEmphasis = true;
            btnLoadLoss.Icon = null;
            btnLoadLoss.Location = new Point(154, 5);
            btnLoadLoss.Margin = new Padding(3, 2, 3, 2);
            btnLoadLoss.MouseState = MaterialSkin.MouseState.HOVER;
            btnLoadLoss.Name = "btnLoadLoss";
            btnLoadLoss.NoAccentTextColor = Color.Empty;
            btnLoadLoss.Size = new Size(123, 23);
            btnLoadLoss.TabIndex = 4;
            btnLoadLoss.Text = "Load Loss";
            btnLoadLoss.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnLoadLoss.UseAccentColor = false;
            // 
            // btnHVTest
            // 
            btnHVTest.AutoSize = false;
            btnHVTest.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnHVTest.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnHVTest.Depth = 0;
            btnHVTest.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHVTest.ForeColor = Color.White;
            btnHVTest.HighEmphasis = true;
            btnHVTest.Icon = null;
            btnHVTest.Location = new Point(428, 5);
            btnHVTest.Margin = new Padding(3, 2, 3, 2);
            btnHVTest.MouseState = MaterialSkin.MouseState.HOVER;
            btnHVTest.Name = "btnHVTest";
            btnHVTest.NoAccentTextColor = Color.Empty;
            btnHVTest.Size = new Size(123, 23);
            btnHVTest.TabIndex = 6;
            btnHVTest.Text = "HV Test";
            btnHVTest.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnHVTest.UseAccentColor = false;
            // 
            // btnIOVTest
            // 
            btnIOVTest.AutoSize = false;
            btnIOVTest.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnIOVTest.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnIOVTest.Depth = 0;
            btnIOVTest.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnIOVTest.ForeColor = Color.White;
            btnIOVTest.HighEmphasis = true;
            btnIOVTest.Icon = null;
            btnIOVTest.Location = new Point(288, 5);
            btnIOVTest.Margin = new Padding(3, 2, 3, 2);
            btnIOVTest.MouseState = MaterialSkin.MouseState.HOVER;
            btnIOVTest.Name = "btnIOVTest";
            btnIOVTest.NoAccentTextColor = Color.Empty;
            btnIOVTest.Size = new Size(123, 23);
            btnIOVTest.TabIndex = 5;
            btnIOVTest.Text = "IOV Test";
            btnIOVTest.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnIOVTest.UseAccentColor = false;
            // 
            // panel12
            // 
            panel12.BorderStyle = BorderStyle.FixedSingle;
            panel12.Controls.Add(btnInsulationResistance);
            panel12.Controls.Add(btnWindingResistance);
            panel12.Controls.Add(btnVoltageRatio);
            panel12.Location = new Point(11, 4);
            panel12.Margin = new Padding(2, 1, 2, 1);
            panel12.Name = "panel12";
            panel12.Size = new Size(536, 33);
            panel12.TabIndex = 7;
            // 
            // btnInsulationResistance
            // 
            btnInsulationResistance.AutoSize = false;
            btnInsulationResistance.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnInsulationResistance.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnInsulationResistance.Depth = 0;
            btnInsulationResistance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnInsulationResistance.ForeColor = Color.White;
            btnInsulationResistance.HighEmphasis = true;
            btnInsulationResistance.Icon = null;
            btnInsulationResistance.Location = new Point(354, 5);
            btnInsulationResistance.Margin = new Padding(3, 2, 3, 2);
            btnInsulationResistance.MouseState = MaterialSkin.MouseState.HOVER;
            btnInsulationResistance.Name = "btnInsulationResistance";
            btnInsulationResistance.NoAccentTextColor = Color.Empty;
            btnInsulationResistance.Size = new Size(174, 23);
            btnInsulationResistance.TabIndex = 2;
            btnInsulationResistance.Text = "Insulation Resistance";
            btnInsulationResistance.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnInsulationResistance.UseAccentColor = false;
            // 
            // btnWindingResistance
            // 
            btnWindingResistance.AutoSize = false;
            btnWindingResistance.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnWindingResistance.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnWindingResistance.Depth = 0;
            btnWindingResistance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnWindingResistance.ForeColor = Color.White;
            btnWindingResistance.HighEmphasis = true;
            btnWindingResistance.Icon = null;
            btnWindingResistance.Location = new Point(-1, 5);
            btnWindingResistance.Margin = new Padding(3, 2, 3, 2);
            btnWindingResistance.MouseState = MaterialSkin.MouseState.HOVER;
            btnWindingResistance.Name = "btnWindingResistance";
            btnWindingResistance.NoAccentTextColor = Color.Empty;
            btnWindingResistance.Size = new Size(174, 23);
            btnWindingResistance.TabIndex = 0;
            btnWindingResistance.Text = "Winding Resistance";
            btnWindingResistance.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnWindingResistance.UseAccentColor = false;
            // 
            // btnVoltageRatio
            // 
            btnVoltageRatio.AutoSize = false;
            btnVoltageRatio.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnVoltageRatio.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnVoltageRatio.Depth = 0;
            btnVoltageRatio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVoltageRatio.ForeColor = Color.White;
            btnVoltageRatio.HighEmphasis = true;
            btnVoltageRatio.Icon = null;
            btnVoltageRatio.Location = new Point(185, 5);
            btnVoltageRatio.Margin = new Padding(3, 2, 3, 2);
            btnVoltageRatio.MouseState = MaterialSkin.MouseState.HOVER;
            btnVoltageRatio.Name = "btnVoltageRatio";
            btnVoltageRatio.NoAccentTextColor = Color.Empty;
            btnVoltageRatio.Size = new Size(160, 23);
            btnVoltageRatio.TabIndex = 1;
            btnVoltageRatio.Text = "Voltage Ratio";
            btnVoltageRatio.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnVoltageRatio.UseAccentColor = false;
            // 
            // splitContainer
            // 
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Location = new Point(2, 127);
            splitContainer.Margin = new Padding(3, 2, 3, 2);
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(btnToggleSplitter);
            splitContainer.Panel1.Controls.Add(pnlLeftSlider);
            splitContainer.Panel1.Controls.Add(pnlLeft);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(btnRightSlider);
            splitContainer.Panel2.Controls.Add(pnlRight);
            splitContainer.Panel2.Controls.Add(pnlRightSlider);
            splitContainer.Size = new Size(1302, 660);
            splitContainer.SplitterDistance = 519;
            splitContainer.SplitterWidth = 7;
            splitContainer.TabIndex = 2;
            // 
            // btnToggleSplitter
            // 
            btnToggleSplitter.AutoSize = false;
            btnToggleSplitter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnToggleSplitter.Cursor = Cursors.Hand;
            btnToggleSplitter.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnToggleSplitter.Depth = 0;
            btnToggleSplitter.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnToggleSplitter.ForeColor = Color.White;
            btnToggleSplitter.HighEmphasis = true;
            btnToggleSplitter.Icon = null;
            btnToggleSplitter.Location = new Point(108, 192);
            btnToggleSplitter.Margin = new Padding(3, 2, 3, 2);
            btnToggleSplitter.MouseState = MaterialSkin.MouseState.HOVER;
            btnToggleSplitter.Name = "btnToggleSplitter";
            btnToggleSplitter.NoAccentTextColor = Color.Empty;
            btnToggleSplitter.Size = new Size(28, 25);
            btnToggleSplitter.TabIndex = 2;
            btnToggleSplitter.Text = "◀";
            btnToggleSplitter.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnToggleSplitter.UseAccentColor = false;
            // 
            // pnlLeftSlider
            // 
            pnlLeftSlider.Activation = ItemActivation.OneClick;
            pnlLeftSlider.BorderStyle = BorderStyle.FixedSingle;
            pnlLeftSlider.Dock = DockStyle.Left;
            pnlLeftSlider.LabelEdit = true;
            pnlLeftSlider.LargeImageList = imageList2;
            pnlLeftSlider.Location = new Point(0, 0);
            pnlLeftSlider.Margin = new Padding(2, 1, 2, 1);
            pnlLeftSlider.Name = "pnlLeftSlider";
            pnlLeftSlider.Size = new Size(109, 660);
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
            imageList2.Images.SetKeyName(2, "Blue.png");
            // 
            // pnlLeft
            // 
            pnlLeft.BorderStyle = BorderStyle.FixedSingle;
            pnlLeft.Controls.Add(LblMsg);
            pnlLeft.Controls.Add(btnSelectTest);
            pnlLeft.Controls.Add(btnTestingParameter);
            pnlLeft.Controls.Add(pnlStartLVTest);
            pnlLeft.Controls.Add(pnlLvTests);
            pnlLeft.Controls.Add(pnlTestParameter);
            pnlLeft.Controls.Add(pnlSelectTest);
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Margin = new Padding(3, 2, 3, 2);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(9, 8, 9, 8);
            pnlLeft.Size = new Size(519, 660);
            pnlLeft.TabIndex = 0;
            // 
            // LblMsg
            // 
            LblMsg.AutoSize = true;
            LblMsg.Location = new Point(31, 8);
            LblMsg.Margin = new Padding(2, 0, 2, 0);
            LblMsg.Name = "LblMsg";
            LblMsg.Size = new Size(50, 15);
            LblMsg.TabIndex = 44;
            LblMsg.Text = "label116";
            LblMsg.Visible = false;
            // 
            // btnSelectTest
            // 
            btnSelectTest.AutoSize = false;
            btnSelectTest.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSelectTest.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnSelectTest.Depth = 0;
            btnSelectTest.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSelectTest.ForeColor = Color.White;
            btnSelectTest.HighEmphasis = true;
            btnSelectTest.Icon = null;
            btnSelectTest.Location = new Point(403, 8);
            btnSelectTest.Margin = new Padding(3, 2, 3, 2);
            btnSelectTest.MouseState = MaterialSkin.MouseState.HOVER;
            btnSelectTest.Name = "btnSelectTest";
            btnSelectTest.NoAccentTextColor = Color.Empty;
            btnSelectTest.Size = new Size(112, 22);
            btnSelectTest.TabIndex = 39;
            btnSelectTest.Text = "Select Test";
            btnSelectTest.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnSelectTest.UseAccentColor = false;
            btnSelectTest.Click += btnSelectTest_Click;
            // 
            // btnTestingParameter
            // 
            btnTestingParameter.AutoSize = false;
            btnTestingParameter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnTestingParameter.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnTestingParameter.Depth = 0;
            btnTestingParameter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTestingParameter.ForeColor = Color.White;
            btnTestingParameter.HighEmphasis = true;
            btnTestingParameter.Icon = null;
            btnTestingParameter.Location = new Point(217, 8);
            btnTestingParameter.Margin = new Padding(3, 2, 3, 2);
            btnTestingParameter.MouseState = MaterialSkin.MouseState.HOVER;
            btnTestingParameter.Name = "btnTestingParameter";
            btnTestingParameter.NoAccentTextColor = Color.Empty;
            btnTestingParameter.Size = new Size(171, 22);
            btnTestingParameter.TabIndex = 39;
            btnTestingParameter.Text = "Testing Parameter";
            btnTestingParameter.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnTestingParameter.UseAccentColor = false;
            btnTestingParameter.Visible = false;
            btnTestingParameter.Click += btnTestingParameter_Click;
            // 
            // pnlStartLVTest
            // 
            pnlStartLVTest.BorderStyle = BorderStyle.FixedSingle;
            pnlStartLVTest.Controls.Add(btnLvStart);
            pnlStartLVTest.Location = new Point(138, 208);
            pnlStartLVTest.Margin = new Padding(2, 1, 2, 1);
            pnlStartLVTest.Name = "pnlStartLVTest";
            pnlStartLVTest.Size = new Size(143, 70);
            pnlStartLVTest.TabIndex = 43;
            pnlStartLVTest.Visible = false;
            // 
            // btnLvStart
            // 
            btnLvStart.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnLvStart.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnLvStart.Depth = 0;
            btnLvStart.Dock = DockStyle.Fill;
            btnLvStart.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnLvStart.ForeColor = Color.White;
            btnLvStart.HighEmphasis = true;
            btnLvStart.Icon = null;
            btnLvStart.Location = new Point(0, 0);
            btnLvStart.Margin = new Padding(3, 2, 3, 2);
            btnLvStart.MouseState = MaterialSkin.MouseState.HOVER;
            btnLvStart.Name = "btnLvStart";
            btnLvStart.NoAccentTextColor = Color.Empty;
            btnLvStart.Size = new Size(141, 68);
            btnLvStart.TabIndex = 31;
            btnLvStart.Text = "Start Test";
            btnLvStart.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnLvStart.UseAccentColor = false;
            btnLvStart.Click += btnLvStart_Click;
            // 
            // pnlTestParameter
            // 
            pnlTestParameter.BorderStyle = BorderStyle.FixedSingle;
            pnlTestParameter.Controls.Add(btnTestParameterOk);
            pnlTestParameter.Controls.Add(grpIR);
            pnlTestParameter.Controls.Add(grpVoltageRatio);
            pnlTestParameter.Controls.Add(grpWindingResistance);
            pnlTestParameter.Controls.Add(label11);
            pnlTestParameter.Location = new Point(24, 73);
            pnlTestParameter.Margin = new Padding(2, 1, 2, 1);
            pnlTestParameter.Name = "pnlTestParameter";
            pnlTestParameter.Size = new Size(475, 340);
            pnlTestParameter.TabIndex = 41;
            pnlTestParameter.Visible = false;
            // 
            // btnTestParameterOk
            // 
            btnTestParameterOk.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnTestParameterOk.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnTestParameterOk.Depth = 0;
            btnTestParameterOk.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTestParameterOk.ForeColor = Color.White;
            btnTestParameterOk.HighEmphasis = true;
            btnTestParameterOk.Icon = null;
            btnTestParameterOk.Location = new Point(211, 306);
            btnTestParameterOk.Margin = new Padding(3, 2, 3, 2);
            btnTestParameterOk.MouseState = MaterialSkin.MouseState.HOVER;
            btnTestParameterOk.Name = "btnTestParameterOk";
            btnTestParameterOk.NoAccentTextColor = Color.Empty;
            btnTestParameterOk.Size = new Size(64, 36);
            btnTestParameterOk.TabIndex = 3;
            btnTestParameterOk.Text = "Ok";
            btnTestParameterOk.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnTestParameterOk.UseAccentColor = false;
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
            grpIR.Location = new Point(4, 195);
            grpIR.Margin = new Padding(2, 1, 2, 1);
            grpIR.Name = "grpIR";
            grpIR.Padding = new Padding(2, 1, 2, 1);
            grpIR.Size = new Size(433, 94);
            grpIR.TabIndex = 1;
            grpIR.TabStop = false;
            grpIR.Text = "Insulation Resistance Test";
            // 
            // cmb_prim_sec
            // 
            cmb_prim_sec.FormattingEnabled = true;
            cmb_prim_sec.Location = new Point(276, 70);
            cmb_prim_sec.Margin = new Padding(2, 1, 2, 1);
            cmb_prim_sec.Name = "cmb_prim_sec";
            cmb_prim_sec.Size = new Size(72, 23);
            cmb_prim_sec.TabIndex = 2;
            // 
            // label30
            // 
            label30.AutoSize = true;
            label30.Location = new Point(192, 73);
            label30.Margin = new Padding(2, 0, 2, 0);
            label30.Name = "label30";
            label30.Size = new Size(48, 15);
            label30.TabIndex = 0;
            label30.Text = "HV / LV";
            // 
            // Cmb_sec_e
            // 
            Cmb_sec_e.FormattingEnabled = true;
            Cmb_sec_e.Location = new Point(276, 43);
            Cmb_sec_e.Margin = new Padding(2, 1, 2, 1);
            Cmb_sec_e.Name = "Cmb_sec_e";
            Cmb_sec_e.Size = new Size(72, 23);
            Cmb_sec_e.TabIndex = 2;
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Location = new Point(192, 46);
            label29.Margin = new Padding(2, 0, 2, 0);
            label29.Name = "label29";
            label29.Size = new Size(37, 15);
            label29.TabIndex = 0;
            label29.Text = "LV / E";
            // 
            // cmb_prim_e
            // 
            cmb_prim_e.FormattingEnabled = true;
            cmb_prim_e.Location = new Point(276, 18);
            cmb_prim_e.Margin = new Padding(2, 1, 2, 1);
            cmb_prim_e.Name = "cmb_prim_e";
            cmb_prim_e.Size = new Size(72, 23);
            cmb_prim_e.TabIndex = 2;
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Location = new Point(192, 21);
            label28.Margin = new Padding(2, 0, 2, 0);
            label28.Name = "label28";
            label28.Size = new Size(41, 15);
            label28.TabIndex = 0;
            label28.Text = "HV / E";
            // 
            // cmbTime
            // 
            cmbTime.FormattingEnabled = true;
            cmbTime.Items.AddRange(new object[] { "15", "20", "30", "60" });
            cmbTime.Location = new Point(92, 19);
            cmbTime.Margin = new Padding(2, 1, 2, 1);
            cmbTime.Name = "cmbTime";
            cmbTime.Size = new Size(72, 23);
            cmbTime.TabIndex = 2;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Location = new Point(9, 22);
            label27.Margin = new Padding(2, 0, 2, 0);
            label27.Name = "label27";
            label27.Size = new Size(69, 15);
            label27.TabIndex = 0;
            label27.Text = "Time (Sec.)";
            // 
            // grpVoltageRatio
            // 
            grpVoltageRatio.Controls.Add(cmbVoltage);
            grpVoltageRatio.Controls.Add(label26);
            grpVoltageRatio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpVoltageRatio.Location = new Point(7, 129);
            grpVoltageRatio.Margin = new Padding(2, 1, 2, 1);
            grpVoltageRatio.Name = "grpVoltageRatio";
            grpVoltageRatio.Padding = new Padding(2, 1, 2, 1);
            grpVoltageRatio.Size = new Size(430, 63);
            grpVoltageRatio.TabIndex = 1;
            grpVoltageRatio.TabStop = false;
            grpVoltageRatio.Text = "Voltage Ratio Test";
            // 
            // cmbVoltage
            // 
            cmbVoltage.FormattingEnabled = true;
            cmbVoltage.Items.AddRange(new object[] { "10", "40", "100", "Auto" });
            cmbVoltage.Location = new Point(205, 27);
            cmbVoltage.Margin = new Padding(2, 1, 2, 1);
            cmbVoltage.Name = "cmbVoltage";
            cmbVoltage.Size = new Size(94, 23);
            cmbVoltage.TabIndex = 2;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Location = new Point(57, 29);
            label26.Margin = new Padding(2, 0, 2, 0);
            label26.Name = "label26";
            label26.Size = new Size(124, 15);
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
            grpWindingResistance.Location = new Point(7, 30);
            grpWindingResistance.Margin = new Padding(2, 1, 2, 1);
            grpWindingResistance.Name = "grpWindingResistance";
            grpWindingResistance.Padding = new Padding(2, 1, 2, 1);
            grpWindingResistance.Size = new Size(430, 89);
            grpWindingResistance.TabIndex = 1;
            grpWindingResistance.TabStop = false;
            grpWindingResistance.Text = "Winding Resistance Test";
            // 
            // cmbIteration
            // 
            cmbIteration.FormattingEnabled = true;
            cmbIteration.Items.AddRange(new object[] { "10", "40", "100", "Auto" });
            cmbIteration.Location = new Point(318, 67);
            cmbIteration.Margin = new Padding(2, 1, 2, 1);
            cmbIteration.Name = "cmbIteration";
            cmbIteration.Size = new Size(94, 23);
            cmbIteration.TabIndex = 2;
            // 
            // cmbLvCurrent
            // 
            cmbLvCurrent.FormattingEnabled = true;
            cmbLvCurrent.Location = new Point(318, 43);
            cmbLvCurrent.Margin = new Padding(2, 1, 2, 1);
            cmbLvCurrent.Name = "cmbLvCurrent";
            cmbLvCurrent.Size = new Size(94, 23);
            cmbLvCurrent.TabIndex = 2;
            // 
            // cmbHvCurrent
            // 
            cmbHvCurrent.FormattingEnabled = true;
            cmbHvCurrent.Location = new Point(318, 21);
            cmbHvCurrent.Margin = new Padding(2, 1, 2, 1);
            cmbHvCurrent.Name = "cmbHvCurrent";
            cmbHvCurrent.Size = new Size(94, 23);
            cmbHvCurrent.TabIndex = 2;
            // 
            // txtTolerence
            // 
            txtTolerence.Location = new Point(99, 65);
            txtTolerence.Margin = new Padding(2, 1, 2, 1);
            txtTolerence.Name = "txtTolerence";
            txtTolerence.Size = new Size(76, 23);
            txtTolerence.TabIndex = 1;
            // 
            // txtLVResis
            // 
            txtLVResis.Location = new Point(100, 40);
            txtLVResis.Margin = new Padding(2, 1, 2, 1);
            txtLVResis.Name = "txtLVResis";
            txtLVResis.Size = new Size(76, 23);
            txtLVResis.TabIndex = 1;
            txtLVResis.TextChanged += txtLVResis_TextChanged;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Location = new Point(188, 67);
            label25.Margin = new Padding(2, 0, 2, 0);
            label25.Name = "label25";
            label25.Size = new Size(56, 15);
            label25.TabIndex = 0;
            label25.Text = "Iteration";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(4, 65);
            label20.Margin = new Padding(2, 0, 2, 0);
            label20.Name = "label20";
            label20.Size = new Size(83, 15);
            label20.TabIndex = 0;
            label20.Text = "Tolerence (%)";
            // 
            // txtHVResis
            // 
            txtHVResis.Location = new Point(100, 18);
            txtHVResis.Margin = new Padding(2, 1, 2, 1);
            txtHVResis.Name = "txtHVResis";
            txtHVResis.Size = new Size(77, 23);
            txtHVResis.TabIndex = 1;
            txtHVResis.TextChanged += txtHVResis_TextChanged;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Location = new Point(190, 42);
            label24.Margin = new Padding(2, 0, 2, 0);
            label24.Name = "label24";
            label24.Size = new Size(107, 15);
            label24.TabIndex = 0;
            label24.Text = "Set LV Current (A)";
            // 
            // label46
            // 
            label46.AutoSize = true;
            label46.Location = new Point(5, 40);
            label46.Margin = new Padding(2, 0, 2, 0);
            label46.Name = "label46";
            label46.Size = new Size(74, 15);
            label46.TabIndex = 0;
            label46.Text = "Resis. LV (Ω)";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(190, 21);
            label23.Margin = new Padding(2, 0, 2, 0);
            label23.Name = "label23";
            label23.Size = new Size(111, 15);
            label23.TabIndex = 0;
            label23.Text = "Set HV Current (A)";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(5, 18);
            label17.Margin = new Padding(2, 0, 2, 0);
            label17.Name = "label17";
            label17.Size = new Size(78, 15);
            label17.TabIndex = 0;
            label17.Text = "Resis. HV (Ω)";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label11.Location = new Point(11, 8);
            label11.Margin = new Padding(2, 0, 2, 0);
            label11.Name = "label11";
            label11.Size = new Size(114, 15);
            label11.TabIndex = 0;
            label11.Text = "Testing Parameters";
            // 
            // pnlSelectTest
            // 
            pnlSelectTest.BorderStyle = BorderStyle.FixedSingle;
            pnlSelectTest.Controls.Add(PnlSelectTest1);
            pnlSelectTest.Controls.Add(cmbTapLV);
            pnlSelectTest.Controls.Add(btnOk);
            pnlSelectTest.Controls.Add(Label26_LV);
            pnlSelectTest.Location = new Point(34, 145);
            pnlSelectTest.Margin = new Padding(2, 1, 2, 1);
            pnlSelectTest.Name = "pnlSelectTest";
            pnlSelectTest.Size = new Size(428, 248);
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
            PnlSelectTest1.Location = new Point(21, 38);
            PnlSelectTest1.Margin = new Padding(2, 1, 2, 1);
            PnlSelectTest1.Name = "PnlSelectTest1";
            PnlSelectTest1.Size = new Size(384, 155);
            PnlSelectTest1.TabIndex = 32;
            // 
            // ChkAll1
            // 
            ChkAll1.AutoSize = true;
            ChkAll1.Checked = true;
            ChkAll1.CheckState = CheckState.Checked;
            ChkAll1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ChkAll1.Location = new Point(5, -3);
            ChkAll1.Margin = new Padding(2, 1, 2, 1);
            ChkAll1.Name = "ChkAll1";
            ChkAll1.Size = new Size(46, 19);
            ChkAll1.TabIndex = 0;
            ChkAll1.Text = "ALL";
            ChkAll1.CheckedChanged += ChkAll1_CheckedChanged;
            // 
            // chkVector_1
            // 
            chkVector_1.AutoSize = true;
            chkVector_1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkVector_1.Location = new Point(29, 125);
            chkVector_1.Margin = new Padding(2, 1, 2, 1);
            chkVector_1.Name = "chkVector_1";
            chkVector_1.Size = new Size(187, 19);
            chkVector_1.TabIndex = 4;
            chkVector_1.Text = "Vector Voltage Displacement";
            chkVector_1.Visible = false;
            // 
            // ChkVoltage
            // 
            ChkVoltage.AutoSize = true;
            ChkVoltage.Checked = true;
            ChkVoltage.CheckState = CheckState.Checked;
            ChkVoltage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ChkVoltage.Location = new Point(29, 50);
            ChkVoltage.Margin = new Padding(2, 1, 2, 1);
            ChkVoltage.Name = "ChkVoltage";
            ChkVoltage.Size = new Size(196, 19);
            ChkVoltage.TabIndex = 6;
            ChkVoltage.Text = "Measurement of Voltage Ratio";
            // 
            // ChkInsulation
            // 
            ChkInsulation.AutoSize = true;
            ChkInsulation.Checked = true;
            ChkInsulation.CheckState = CheckState.Checked;
            ChkInsulation.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ChkInsulation.Location = new Point(29, 100);
            ChkInsulation.Margin = new Padding(2, 1, 2, 1);
            ChkInsulation.Name = "ChkInsulation";
            ChkInsulation.Size = new Size(238, 19);
            ChkInsulation.TabIndex = 8;
            ChkInsulation.Text = "Measurement of Insulation Resistance";
            // 
            // ChkWinding
            // 
            ChkWinding.AutoSize = true;
            ChkWinding.Checked = true;
            ChkWinding.CheckState = CheckState.Checked;
            ChkWinding.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ChkWinding.Location = new Point(29, 25);
            ChkWinding.Margin = new Padding(2, 1, 2, 1);
            ChkWinding.Name = "ChkWinding";
            ChkWinding.Size = new Size(256, 19);
            ChkWinding.TabIndex = 5;
            ChkWinding.Text = "Measurement of Winding Resistance Test";
            ChkWinding.CheckedChanged += ChkWinding_CheckedChanged;
            // 
            // ChkVector
            // 
            ChkVector.AutoSize = true;
            ChkVector.Checked = true;
            ChkVector.CheckState = CheckState.Checked;
            ChkVector.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ChkVector.Location = new Point(48, 75);
            ChkVector.Margin = new Padding(2, 1, 2, 1);
            ChkVector.Name = "ChkVector";
            ChkVector.Size = new Size(252, 19);
            ChkVector.TabIndex = 3;
            ChkVector.Text = "Voltage Group from Voltage Ratio Meter";
            // 
            // cmbTapLV
            // 
            cmbTapLV.FormattingEnabled = true;
            cmbTapLV.Location = new Point(194, 8);
            cmbTapLV.Margin = new Padding(2, 1, 2, 1);
            cmbTapLV.Name = "cmbTapLV";
            cmbTapLV.Size = new Size(94, 23);
            cmbTapLV.TabIndex = 2;
            cmbTapLV.Visible = false;
            cmbTapLV.SelectedIndexChanged += cmbTapLV_SelectedIndexChanged;
            // 
            // btnOk
            // 
            btnOk.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnOk.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnOk.Depth = 0;
            btnOk.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnOk.ForeColor = Color.White;
            btnOk.HighEmphasis = true;
            btnOk.Icon = null;
            btnOk.Location = new Point(185, 207);
            btnOk.Margin = new Padding(3, 2, 3, 2);
            btnOk.MouseState = MaterialSkin.MouseState.HOVER;
            btnOk.Name = "btnOk";
            btnOk.NoAccentTextColor = Color.Empty;
            btnOk.Size = new Size(64, 36);
            btnOk.TabIndex = 31;
            btnOk.Text = "OK";
            btnOk.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnOk.UseAccentColor = false;
            btnOk.Click += btnOk_Click;
            // 
            // Label26_LV
            // 
            Label26_LV.AutoSize = true;
            Label26_LV.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Label26_LV.Location = new Point(127, 10);
            Label26_LV.Margin = new Padding(2, 0, 2, 0);
            Label26_LV.Name = "Label26_LV";
            Label26_LV.Size = new Size(48, 15);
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
            pnlLvTests.Controls.Add(btnTransfer);
            pnlLvTests.Location = new Point(15, 54);
            pnlLvTests.Margin = new Padding(2, 1, 2, 1);
            pnlLvTests.Name = "pnlLvTests";
            pnlLvTests.Size = new Size(519, 551);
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
            panel1.Location = new Point(7, 51);
            panel1.Margin = new Padding(2, 1, 2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(491, 137);
            panel1.TabIndex = 30;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            label21.Location = new Point(5, 7);
            label21.Margin = new Padding(2, 0, 2, 0);
            label21.Name = "label21";
            label21.Size = new Size(229, 23);
            label21.TabIndex = 30;
            label21.Text = "Winding Resistance Test";
            // 
            // label9
            // 
            label9.BorderStyle = BorderStyle.FixedSingle;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label9.Location = new Point(352, 54);
            label9.Margin = new Padding(2, 0, 2, 0);
            label9.Name = "label9";
            label9.Size = new Size(63, 17);
            label9.TabIndex = 1;
            label9.Text = "2V-2N";
            // 
            // btnAquire
            // 
            btnAquire.AutoSize = false;
            btnAquire.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAquire.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnAquire.Depth = 0;
            btnAquire.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAquire.ForeColor = Color.White;
            btnAquire.HighEmphasis = true;
            btnAquire.Icon = null;
            btnAquire.Location = new Point(41, 103);
            btnAquire.Margin = new Padding(3, 2, 3, 2);
            btnAquire.MouseState = MaterialSkin.MouseState.HOVER;
            btnAquire.Name = "btnAquire";
            btnAquire.NoAccentTextColor = Color.Empty;
            btnAquire.Size = new Size(73, 26);
            btnAquire.TabIndex = 29;
            btnAquire.Text = "Aquire";
            btnAquire.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnAquire.UseAccentColor = false;
            btnAquire.Click += btnAquire_Click;
            // 
            // btnSave
            // 
            btnSave.AutoSize = false;
            btnSave.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSave.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnSave.Depth = 0;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.HighEmphasis = true;
            btnSave.Icon = null;
            btnSave.Location = new Point(128, 103);
            btnSave.Margin = new Padding(3, 2, 3, 2);
            btnSave.MouseState = MaterialSkin.MouseState.HOVER;
            btnSave.Name = "btnSave";
            btnSave.NoAccentTextColor = Color.Empty;
            btnSave.Size = new Size(73, 26);
            btnSave.TabIndex = 29;
            btnSave.Text = "Save";
            btnSave.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnSave.UseAccentColor = false;
            // 
            // label1
            // 
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(4, 39);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(47, 32);
            label1.TabIndex = 1;
            label1.Text = "Tap\r\nNo.";
            // 
            // label3
            // 
            label3.BorderStyle = BorderStyle.FixedSingle;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(102, 39);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(188, 17);
            label3.TabIndex = 1;
            label3.Text = "HV Resistance (Ω)";
            // 
            // dgvWindingResistance
            // 
            dgvWindingResistance.AllowUserToAddRows = false;
            dgvWindingResistance.AllowUserToDeleteRows = false;
            dgvWindingResistance.AllowUserToResizeColumns = false;
            dgvWindingResistance.AllowUserToResizeRows = false;
            dgvWindingResistance.BackgroundColor = Color.White;
            dataGridViewCellStyle65.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle65.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle65.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle65.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle65.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle65.WrapMode = DataGridViewTriState.True;
            dgvWindingResistance.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle65;
            dgvWindingResistance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWindingResistance.ColumnHeadersVisible = false;
            dgvWindingResistance.Columns.AddRange(new DataGridViewColumn[] { Tap, Temp, HVU, HVVW, HVWU, LVUN, LVVN, LVWN });
            dataGridViewCellStyle66.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle66.BackColor = SystemColors.Window;
            dataGridViewCellStyle66.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            dataGridViewCellStyle66.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle66.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle66.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle66.WrapMode = DataGridViewTriState.False;
            dgvWindingResistance.DefaultCellStyle = dataGridViewCellStyle66;
            dgvWindingResistance.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvWindingResistance.GridColor = SystemColors.ControlDark;
            dgvWindingResistance.Location = new Point(4, 70);
            dgvWindingResistance.Margin = new Padding(2, 1, 2, 1);
            dgvWindingResistance.Name = "dgvWindingResistance";
            dataGridViewCellStyle67.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle67.Font = new Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle67.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle67.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle67.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle67.WrapMode = DataGridViewTriState.True;
            dgvWindingResistance.RowHeadersDefaultCellStyle = dataGridViewCellStyle67;
            dgvWindingResistance.RowHeadersVisible = false;
            dgvWindingResistance.RowHeadersWidth = 82;
            dataGridViewCellStyle68.ForeColor = Color.Black;
            dataGridViewCellStyle68.SelectionBackColor = Color.White;
            dataGridViewCellStyle68.SelectionForeColor = Color.Black;
            dgvWindingResistance.RowsDefaultCellStyle = dataGridViewCellStyle68;
            dgvWindingResistance.RowTemplate.Height = 22;
            dgvWindingResistance.ScrollBars = ScrollBars.None;
            dgvWindingResistance.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvWindingResistance.Size = new Size(473, 23);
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
            label4.Location = new Point(102, 55);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(63, 17);
            label4.TabIndex = 1;
            label4.Text = "1U-1V";
            // 
            // label2
            // 
            label2.BorderStyle = BorderStyle.FixedSingle;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(50, 39);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(53, 32);
            label2.TabIndex = 1;
            label2.Text = "Temp.\r\n   (C)";
            // 
            // label7
            // 
            label7.BorderStyle = BorderStyle.FixedSingle;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.Location = new Point(289, 39);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(188, 17);
            label7.TabIndex = 1;
            label7.Text = "LV Resistance (mΩ)";
            // 
            // label10
            // 
            label10.BorderStyle = BorderStyle.FixedSingle;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label10.Location = new Point(414, 54);
            label10.Margin = new Padding(2, 0, 2, 0);
            label10.Name = "label10";
            label10.Size = new Size(63, 17);
            label10.TabIndex = 1;
            label10.Text = "2W-2N";
            // 
            // label5
            // 
            label5.BorderStyle = BorderStyle.FixedSingle;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(164, 55);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(63, 17);
            label5.TabIndex = 1;
            label5.Text = "1V-1W";
            // 
            // label8
            // 
            label8.BorderStyle = BorderStyle.FixedSingle;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label8.Location = new Point(289, 55);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(63, 17);
            label8.TabIndex = 1;
            label8.Text = "2U-2N";
            // 
            // label6
            // 
            label6.BorderStyle = BorderStyle.FixedSingle;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.Location = new Point(227, 55);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(63, 17);
            label6.TabIndex = 1;
            label6.Text = "1W-1U";
            // 
            // panel2
            // 
            panel2.Controls.Add(label79);
            panel2.Controls.Add(txtRevPolarity);
            panel2.Controls.Add(dgvVoltageRatio);
            panel2.Controls.Add(lblRatio);
            panel2.Controls.Add(label19);
            panel2.Controls.Add(label15);
            panel2.Controls.Add(label13);
            panel2.Controls.Add(label22);
            panel2.Controls.Add(lbllvVoltage);
            panel2.Controls.Add(lblhvVoltage);
            panel2.Controls.Add(btnVoltageRatioAqu);
            panel2.Controls.Add(btnRatioSave);
            panel2.Controls.Add(label12);
            panel2.Controls.Add(label14);
            panel2.Controls.Add(label16);
            panel2.Controls.Add(label18);
            panel2.Location = new Point(8, 196);
            panel2.Margin = new Padding(2, 1, 2, 1);
            panel2.Name = "panel2";
            panel2.Size = new Size(490, 150);
            panel2.TabIndex = 31;
            // 
            // dgvVoltageRatio
            // 
            dgvVoltageRatio.AllowUserToAddRows = false;
            dgvVoltageRatio.AllowUserToDeleteRows = false;
            dgvVoltageRatio.AllowUserToResizeColumns = false;
            dgvVoltageRatio.AllowUserToResizeRows = false;
            dgvVoltageRatio.BackgroundColor = Color.White;
            dataGridViewCellStyle69.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle69.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle69.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle69.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle69.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle69.WrapMode = DataGridViewTriState.True;
            dgvVoltageRatio.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle69;
            dgvVoltageRatio.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVoltageRatio.ColumnHeadersVisible = false;
            dgvVoltageRatio.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn28, dataGridViewTextBoxColumn30, dataGridViewTextBoxColumn31, dataGridViewTextBoxColumn32, dataGridViewTextBoxColumn36, dataGridViewTextBoxColumn37, dataGridViewTextBoxColumn38 });
            dataGridViewCellStyle70.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle70.BackColor = SystemColors.Window;
            dataGridViewCellStyle70.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            dataGridViewCellStyle70.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle70.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle70.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle70.WrapMode = DataGridViewTriState.False;
            dgvVoltageRatio.DefaultCellStyle = dataGridViewCellStyle70;
            dgvVoltageRatio.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvVoltageRatio.GridColor = SystemColors.ControlDark;
            dgvVoltageRatio.Location = new Point(4, 64);
            dgvVoltageRatio.Margin = new Padding(2, 1, 2, 1);
            dgvVoltageRatio.Name = "dgvVoltageRatio";
            dataGridViewCellStyle71.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle71.Font = new Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle71.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle71.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle71.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle71.WrapMode = DataGridViewTriState.True;
            dgvVoltageRatio.RowHeadersDefaultCellStyle = dataGridViewCellStyle71;
            dgvVoltageRatio.RowHeadersVisible = false;
            dgvVoltageRatio.RowHeadersWidth = 82;
            dataGridViewCellStyle72.ForeColor = Color.Black;
            dataGridViewCellStyle72.SelectionBackColor = Color.White;
            dataGridViewCellStyle72.SelectionForeColor = Color.Black;
            dgvVoltageRatio.RowsDefaultCellStyle = dataGridViewCellStyle72;
            dgvVoltageRatio.RowTemplate.Height = 22;
            dgvVoltageRatio.ScrollBars = ScrollBars.None;
            dgvVoltageRatio.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvVoltageRatio.Size = new Size(463, 23);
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
            lblRatio.Location = new Point(384, 33);
            lblRatio.Margin = new Padding(2, 0, 2, 0);
            lblRatio.Name = "lblRatio";
            lblRatio.Size = new Size(83, 32);
            lblRatio.TabIndex = 34;
            lblRatio.Text = "Calculated Ratio";
            lblRatio.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label19
            // 
            label19.BorderStyle = BorderStyle.FixedSingle;
            label19.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label19.Location = new Point(160, 49);
            label19.Margin = new Padding(2, 0, 2, 0);
            label19.Name = "label19";
            label19.Size = new Size(60, 17);
            label19.TabIndex = 33;
            label19.Text = "2W-2N";
            // 
            // label15
            // 
            label15.BorderStyle = BorderStyle.FixedSingle;
            label15.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label15.Location = new Point(101, 49);
            label15.Margin = new Padding(2, 0, 2, 0);
            label15.Name = "label15";
            label15.Size = new Size(60, 17);
            label15.TabIndex = 33;
            label15.Text = "2V-2N";
            // 
            // label13
            // 
            label13.BorderStyle = BorderStyle.FixedSingle;
            label13.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label13.Location = new Point(41, 49);
            label13.Margin = new Padding(2, 0, 2, 0);
            label13.Name = "label13";
            label13.Size = new Size(60, 17);
            label13.TabIndex = 32;
            label13.Text = "2U-2N";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            label22.Location = new Point(6, 2);
            label22.Margin = new Padding(2, 0, 2, 0);
            label22.Name = "label22";
            label22.Size = new Size(172, 23);
            label22.TabIndex = 31;
            label22.Text = "Voltage Ratio Test";
            // 
            // lbllvVoltage
            // 
            lbllvVoltage.BorderStyle = BorderStyle.FixedSingle;
            lbllvVoltage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbllvVoltage.Location = new Point(302, 33);
            lbllvVoltage.Margin = new Padding(2, 0, 2, 0);
            lbllvVoltage.Name = "lbllvVoltage";
            lbllvVoltage.Size = new Size(83, 32);
            lbllvVoltage.TabIndex = 1;
            lbllvVoltage.Text = "LV VOltage";
            lbllvVoltage.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblhvVoltage
            // 
            lblhvVoltage.BorderStyle = BorderStyle.FixedSingle;
            lblhvVoltage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblhvVoltage.Location = new Point(219, 33);
            lblhvVoltage.Margin = new Padding(2, 0, 2, 0);
            lblhvVoltage.Name = "lblhvVoltage";
            lblhvVoltage.Size = new Size(83, 32);
            lblhvVoltage.TabIndex = 1;
            lblhvVoltage.Text = "HV Voltage";
            lblhvVoltage.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnVoltageRatioAqu
            // 
            btnVoltageRatioAqu.AutoSize = false;
            btnVoltageRatioAqu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnVoltageRatioAqu.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnVoltageRatioAqu.Depth = 0;
            btnVoltageRatioAqu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVoltageRatioAqu.ForeColor = Color.White;
            btnVoltageRatioAqu.HighEmphasis = true;
            btnVoltageRatioAqu.Icon = null;
            btnVoltageRatioAqu.Location = new Point(46, 118);
            btnVoltageRatioAqu.Margin = new Padding(3, 2, 3, 2);
            btnVoltageRatioAqu.MouseState = MaterialSkin.MouseState.HOVER;
            btnVoltageRatioAqu.Name = "btnVoltageRatioAqu";
            btnVoltageRatioAqu.NoAccentTextColor = Color.Empty;
            btnVoltageRatioAqu.Size = new Size(73, 26);
            btnVoltageRatioAqu.TabIndex = 29;
            btnVoltageRatioAqu.Text = "Aquire";
            btnVoltageRatioAqu.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnVoltageRatioAqu.UseAccentColor = false;
            btnVoltageRatioAqu.Click += btnVoltageRatioAqu_Click;
            // 
            // btnRatioSave
            // 
            btnRatioSave.AutoSize = false;
            btnRatioSave.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRatioSave.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnRatioSave.Depth = 0;
            btnRatioSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRatioSave.ForeColor = Color.White;
            btnRatioSave.HighEmphasis = true;
            btnRatioSave.Icon = null;
            btnRatioSave.Location = new Point(131, 118);
            btnRatioSave.Margin = new Padding(3, 2, 3, 2);
            btnRatioSave.MouseState = MaterialSkin.MouseState.HOVER;
            btnRatioSave.Name = "btnRatioSave";
            btnRatioSave.NoAccentTextColor = Color.Empty;
            btnRatioSave.Size = new Size(64, 26);
            btnRatioSave.TabIndex = 29;
            btnRatioSave.Text = "Save";
            btnRatioSave.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnRatioSave.UseAccentColor = false;
            // 
            // label12
            // 
            label12.BorderStyle = BorderStyle.FixedSingle;
            label12.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label12.Location = new Point(4, 33);
            label12.Margin = new Padding(2, 0, 2, 0);
            label12.Name = "label12";
            label12.Size = new Size(39, 32);
            label12.TabIndex = 1;
            label12.Text = "Tap\r\nNo.";
            // 
            // label14
            // 
            label14.BorderStyle = BorderStyle.FixedSingle;
            label14.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label14.Location = new Point(41, 33);
            label14.Margin = new Padding(2, 0, 2, 0);
            label14.Name = "label14";
            label14.Size = new Size(60, 17);
            label14.TabIndex = 1;
            label14.Text = "1U-1V";
            // 
            // label16
            // 
            label16.BorderStyle = BorderStyle.FixedSingle;
            label16.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label16.Location = new Point(160, 33);
            label16.Margin = new Padding(2, 0, 2, 0);
            label16.Name = "label16";
            label16.Size = new Size(60, 17);
            label16.TabIndex = 1;
            label16.Text = "1W-1U";
            // 
            // label18
            // 
            label18.BorderStyle = BorderStyle.FixedSingle;
            label18.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label18.Location = new Point(101, 33);
            label18.Margin = new Padding(2, 0, 2, 0);
            label18.Name = "label18";
            label18.Size = new Size(60, 17);
            label18.TabIndex = 1;
            label18.Text = "1V-1W";
            // 
            // panel4
            // 
            panel4.Controls.Add(lblTime);
            panel4.Controls.Add(dgvInsulationResistance);
            panel4.Controls.Add(label42);
            panel4.Controls.Add(LblHV_LV_Volt);
            panel4.Controls.Add(label38);
            panel4.Controls.Add(LblLV_E_Volt);
            panel4.Controls.Add(LblHV_E_Volt);
            panel4.Controls.Add(label33);
            panel4.Controls.Add(label34);
            panel4.Controls.Add(label35);
            panel4.Controls.Add(btnAquireIR);
            panel4.Controls.Add(btnDelete);
            panel4.Controls.Add(btnSaveIR);
            panel4.Controls.Add(label39);
            panel4.Controls.Add(label31);
            panel4.Controls.Add(label40);
            panel4.Controls.Add(label41);
            panel4.Location = new Point(16, 360);
            panel4.Margin = new Padding(2, 1, 2, 1);
            panel4.Name = "panel4";
            panel4.Size = new Size(367, 152);
            panel4.TabIndex = 36;
            // 
            // lblTime
            // 
            lblTime.BackColor = Color.Black;
            lblTime.Font = new Font("Arial", 14.25F, FontStyle.Bold);
            lblTime.ForeColor = Color.White;
            lblTime.Location = new Point(175, 3);
            lblTime.Margin = new Padding(2, 0, 2, 0);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(243, 30);
            lblTime.TabIndex = 45;
            lblTime.TextAlign = ContentAlignment.MiddleLeft;
            lblTime.Visible = false;
            // 
            // dgvInsulationResistance
            // 
            dgvInsulationResistance.AllowUserToAddRows = false;
            dgvInsulationResistance.AllowUserToDeleteRows = false;
            dgvInsulationResistance.AllowUserToResizeColumns = false;
            dgvInsulationResistance.AllowUserToResizeRows = false;
            dgvInsulationResistance.BackgroundColor = Color.White;
            dataGridViewCellStyle73.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle73.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle73.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle73.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle73.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle73.WrapMode = DataGridViewTriState.True;
            dgvInsulationResistance.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle73;
            dgvInsulationResistance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInsulationResistance.ColumnHeadersVisible = false;
            dgvInsulationResistance.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn39 });
            dataGridViewCellStyle74.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle74.BackColor = SystemColors.Window;
            dataGridViewCellStyle74.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            dataGridViewCellStyle74.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle74.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle74.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle74.WrapMode = DataGridViewTriState.False;
            dgvInsulationResistance.DefaultCellStyle = dataGridViewCellStyle74;
            dgvInsulationResistance.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvInsulationResistance.GridColor = SystemColors.ControlDark;
            dgvInsulationResistance.Location = new Point(4, 80);
            dgvInsulationResistance.Margin = new Padding(2, 1, 2, 1);
            dgvInsulationResistance.Name = "dgvInsulationResistance";
            dataGridViewCellStyle75.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle75.Font = new Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle75.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle75.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle75.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle75.WrapMode = DataGridViewTriState.True;
            dgvInsulationResistance.RowHeadersDefaultCellStyle = dataGridViewCellStyle75;
            dgvInsulationResistance.RowHeadersVisible = false;
            dgvInsulationResistance.RowHeadersWidth = 82;
            dataGridViewCellStyle76.ForeColor = Color.Black;
            dataGridViewCellStyle76.SelectionBackColor = Color.White;
            dataGridViewCellStyle76.SelectionForeColor = Color.Black;
            dgvInsulationResistance.RowsDefaultCellStyle = dataGridViewCellStyle76;
            dgvInsulationResistance.RowTemplate.Height = 22;
            dgvInsulationResistance.ScrollBars = ScrollBars.None;
            dgvInsulationResistance.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvInsulationResistance.Size = new Size(358, 26);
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
            label42.Location = new Point(289, 64);
            label42.Margin = new Padding(2, 0, 2, 0);
            label42.Name = "label42";
            label42.Size = new Size(74, 17);
            label42.TabIndex = 35;
            label42.Text = "Temp (°C)";
            label42.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LblHV_LV_Volt
            // 
            LblHV_LV_Volt.BorderStyle = BorderStyle.FixedSingle;
            LblHV_LV_Volt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            LblHV_LV_Volt.Location = new Point(216, 49);
            LblHV_LV_Volt.Margin = new Padding(2, 0, 2, 0);
            LblHV_LV_Volt.Name = "LblHV_LV_Volt";
            LblHV_LV_Volt.Size = new Size(74, 17);
            LblHV_LV_Volt.TabIndex = 35;
            LblHV_LV_Volt.Text = "1000";
            LblHV_LV_Volt.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label38
            // 
            label38.BorderStyle = BorderStyle.FixedSingle;
            label38.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label38.Location = new Point(216, 33);
            label38.Margin = new Padding(2, 0, 2, 0);
            label38.Name = "label38";
            label38.Size = new Size(74, 17);
            label38.TabIndex = 34;
            label38.Text = "HV / LV";
            label38.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LblLV_E_Volt
            // 
            LblLV_E_Volt.BorderStyle = BorderStyle.FixedSingle;
            LblLV_E_Volt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            LblLV_E_Volt.Location = new Point(149, 49);
            LblLV_E_Volt.Margin = new Padding(2, 0, 2, 0);
            LblLV_E_Volt.Name = "LblLV_E_Volt";
            LblLV_E_Volt.Size = new Size(74, 17);
            LblLV_E_Volt.TabIndex = 33;
            LblLV_E_Volt.Text = "500";
            LblLV_E_Volt.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LblHV_E_Volt
            // 
            LblHV_E_Volt.BorderStyle = BorderStyle.FixedSingle;
            LblHV_E_Volt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            LblHV_E_Volt.Location = new Point(76, 49);
            LblHV_E_Volt.Margin = new Padding(2, 0, 2, 0);
            LblHV_E_Volt.Name = "LblHV_E_Volt";
            LblHV_E_Volt.Size = new Size(74, 17);
            LblHV_E_Volt.TabIndex = 33;
            LblHV_E_Volt.Text = "1000";
            LblHV_E_Volt.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label33
            // 
            label33.BorderStyle = BorderStyle.FixedSingle;
            label33.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label33.Location = new Point(76, 64);
            label33.Margin = new Padding(2, 0, 2, 0);
            label33.Name = "label33";
            label33.Size = new Size(214, 17);
            label33.TabIndex = 33;
            label33.Text = "Insulation Resistance (MΩ)";
            // 
            // label34
            // 
            label34.BorderStyle = BorderStyle.FixedSingle;
            label34.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label34.Location = new Point(4, 64);
            label34.Margin = new Padding(2, 0, 2, 0);
            label34.Name = "label34";
            label34.Size = new Size(74, 17);
            label34.TabIndex = 32;
            label34.Text = "Time (Sec)";
            label34.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label35
            // 
            label35.AutoSize = true;
            label35.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            label35.Location = new Point(6, 2);
            label35.Margin = new Padding(2, 0, 2, 0);
            label35.Name = "label35";
            label35.Size = new Size(246, 23);
            label35.TabIndex = 31;
            label35.Text = "Insulation Resistance Test";
            // 
            // btnAquireIR
            // 
            btnAquireIR.AutoSize = false;
            btnAquireIR.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAquireIR.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnAquireIR.Depth = 0;
            btnAquireIR.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAquireIR.ForeColor = Color.White;
            btnAquireIR.HighEmphasis = true;
            btnAquireIR.Icon = null;
            btnAquireIR.Location = new Point(5, 115);
            btnAquireIR.Margin = new Padding(3, 2, 3, 2);
            btnAquireIR.MouseState = MaterialSkin.MouseState.HOVER;
            btnAquireIR.Name = "btnAquireIR";
            btnAquireIR.NoAccentTextColor = Color.Empty;
            btnAquireIR.Size = new Size(70, 25);
            btnAquireIR.TabIndex = 29;
            btnAquireIR.Text = "Aquire";
            btnAquireIR.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnAquireIR.UseAccentColor = false;
            btnAquireIR.Click += btnAquireIR_Click;
            // 
            // btnDelete
            // 
            btnDelete.AutoSize = false;
            btnDelete.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnDelete.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnDelete.Depth = 0;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.HighEmphasis = true;
            btnDelete.Icon = null;
            btnDelete.Location = new Point(160, 115);
            btnDelete.Margin = new Padding(3, 2, 3, 2);
            btnDelete.MouseState = MaterialSkin.MouseState.HOVER;
            btnDelete.Name = "btnDelete";
            btnDelete.NoAccentTextColor = Color.Empty;
            btnDelete.Size = new Size(70, 25);
            btnDelete.TabIndex = 29;
            btnDelete.Text = "Delete";
            btnDelete.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnDelete.UseAccentColor = false;
            // 
            // btnSaveIR
            // 
            btnSaveIR.AutoSize = false;
            btnSaveIR.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSaveIR.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnSaveIR.Depth = 0;
            btnSaveIR.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSaveIR.ForeColor = Color.White;
            btnSaveIR.HighEmphasis = true;
            btnSaveIR.Icon = null;
            btnSaveIR.Location = new Point(83, 115);
            btnSaveIR.Margin = new Padding(3, 2, 3, 2);
            btnSaveIR.MouseState = MaterialSkin.MouseState.HOVER;
            btnSaveIR.Name = "btnSaveIR";
            btnSaveIR.NoAccentTextColor = Color.Empty;
            btnSaveIR.Size = new Size(70, 25);
            btnSaveIR.TabIndex = 29;
            btnSaveIR.Text = "Save";
            btnSaveIR.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnSaveIR.UseAccentColor = false;
            // 
            // label39
            // 
            label39.BorderStyle = BorderStyle.FixedSingle;
            label39.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label39.Location = new Point(4, 49);
            label39.Margin = new Padding(2, 0, 2, 0);
            label39.Name = "label39";
            label39.Size = new Size(74, 17);
            label39.TabIndex = 1;
            label39.Text = "Volts";
            label39.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label31
            // 
            label31.BorderStyle = BorderStyle.FixedSingle;
            label31.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label31.Location = new Point(149, 33);
            label31.Margin = new Padding(2, 0, 2, 0);
            label31.Name = "label31";
            label31.Size = new Size(74, 17);
            label31.TabIndex = 1;
            label31.Text = "LV / E";
            label31.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label40
            // 
            label40.BorderStyle = BorderStyle.FixedSingle;
            label40.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label40.Location = new Point(76, 33);
            label40.Margin = new Padding(2, 0, 2, 0);
            label40.Name = "label40";
            label40.Size = new Size(74, 17);
            label40.TabIndex = 1;
            label40.Text = "HV / E";
            label40.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label41
            // 
            label41.BorderStyle = BorderStyle.FixedSingle;
            label41.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label41.Location = new Point(4, 33);
            label41.Margin = new Padding(2, 0, 2, 0);
            label41.Name = "label41";
            label41.Size = new Size(74, 17);
            label41.TabIndex = 1;
            label41.Text = "Winding";
            label41.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCloseLV
            // 
            btnCloseLV.AutoSize = false;
            btnCloseLV.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCloseLV.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnCloseLV.Depth = 0;
            btnCloseLV.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCloseLV.ForeColor = Color.White;
            btnCloseLV.HighEmphasis = true;
            btnCloseLV.Icon = null;
            btnCloseLV.Location = new Point(451, 2);
            btnCloseLV.Margin = new Padding(3, 2, 3, 2);
            btnCloseLV.MouseState = MaterialSkin.MouseState.HOVER;
            btnCloseLV.Name = "btnCloseLV";
            btnCloseLV.NoAccentTextColor = Color.Empty;
            btnCloseLV.Size = new Size(63, 28);
            btnCloseLV.TabIndex = 31;
            btnCloseLV.Text = "Close";
            btnCloseLV.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnCloseLV.UseAccentColor = false;
            // 
            // testDate
            // 
            testDate.Format = DateTimePickerFormat.Short;
            testDate.Location = new Point(96, 10);
            testDate.Margin = new Padding(2, 1, 2, 1);
            testDate.Name = "testDate";
            testDate.Size = new Size(107, 23);
            testDate.TabIndex = 38;
            // 
            // label43
            // 
            label43.AutoSize = true;
            label43.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label43.Location = new Point(12, 10);
            label43.Margin = new Padding(2, 0, 2, 0);
            label43.Name = "label43";
            label43.Size = new Size(66, 15);
            label43.TabIndex = 37;
            label43.Text = "Test Date :";
            // 
            // label45
            // 
            label45.AutoSize = true;
            label45.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label45.Location = new Point(303, 10);
            label45.Margin = new Padding(2, 0, 2, 0);
            label45.Name = "label45";
            label45.Size = new Size(42, 15);
            label45.TabIndex = 37;
            label45.Text = "_______";
            // 
            // label44
            // 
            label44.AutoSize = true;
            label44.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label44.Location = new Point(243, 10);
            label44.Margin = new Padding(2, 0, 2, 0);
            label44.Name = "label44";
            label44.Size = new Size(49, 15);
            label44.TabIndex = 37;
            label44.Text = "Sr. No. :";
            // 
            // btnTransfer
            // 
            btnTransfer.AutoSize = false;
            btnTransfer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnTransfer.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnTransfer.Depth = 0;
            btnTransfer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTransfer.ForeColor = Color.White;
            btnTransfer.HighEmphasis = true;
            btnTransfer.Icon = null;
            btnTransfer.Location = new Point(388, 467);
            btnTransfer.Margin = new Padding(3, 2, 3, 2);
            btnTransfer.MouseState = MaterialSkin.MouseState.HOVER;
            btnTransfer.Name = "btnTransfer";
            btnTransfer.NoAccentTextColor = Color.Empty;
            btnTransfer.Size = new Size(84, 36);
            btnTransfer.TabIndex = 29;
            btnTransfer.Text = "Transfer to HV";
            btnTransfer.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnTransfer.UseAccentColor = false;
            btnTransfer.Click += btnTransfer_Click;
            // 
            // btnRightSlider
            // 
            btnRightSlider.AutoSize = false;
            btnRightSlider.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRightSlider.Cursor = Cursors.Hand;
            btnRightSlider.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnRightSlider.Depth = 0;
            btnRightSlider.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnRightSlider.ForeColor = Color.White;
            btnRightSlider.HighEmphasis = true;
            btnRightSlider.Icon = null;
            btnRightSlider.Location = new Point(108, 192);
            btnRightSlider.Margin = new Padding(3, 2, 3, 2);
            btnRightSlider.MouseState = MaterialSkin.MouseState.HOVER;
            btnRightSlider.Name = "btnRightSlider";
            btnRightSlider.NoAccentTextColor = Color.Empty;
            btnRightSlider.Size = new Size(28, 25);
            btnRightSlider.TabIndex = 0;
            btnRightSlider.Text = "◀";
            btnRightSlider.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnRightSlider.UseAccentColor = false;
            // 
            // pnlRight
            // 
            pnlRight.BorderStyle = BorderStyle.FixedSingle;
            pnlRight.Controls.Add(btnTestingParameter2);
            pnlRight.Controls.Add(btnSelectTestHv);
            pnlRight.Controls.Add(btnHvStart);
            pnlRight.Controls.Add(pnlHV);
            pnlRight.Controls.Add(pnlHvTestParameters);
            pnlRight.Controls.Add(GrpSelectHV);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(109, 0);
            pnlRight.Margin = new Padding(3, 2, 3, 2);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(9, 8, 9, 8);
            pnlRight.Size = new Size(667, 660);
            pnlRight.TabIndex = 0;
            // 
            // btnTestingParameter2
            // 
            btnTestingParameter2.AutoSize = false;
            btnTestingParameter2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnTestingParameter2.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnTestingParameter2.Depth = 0;
            btnTestingParameter2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTestingParameter2.ForeColor = Color.White;
            btnTestingParameter2.HighEmphasis = true;
            btnTestingParameter2.Icon = null;
            btnTestingParameter2.Location = new Point(284, 2);
            btnTestingParameter2.Margin = new Padding(3, 2, 3, 2);
            btnTestingParameter2.MouseState = MaterialSkin.MouseState.HOVER;
            btnTestingParameter2.Name = "btnTestingParameter2";
            btnTestingParameter2.NoAccentTextColor = Color.Empty;
            btnTestingParameter2.Size = new Size(171, 20);
            btnTestingParameter2.TabIndex = 44;
            btnTestingParameter2.Text = "Testing Parameter";
            btnTestingParameter2.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnTestingParameter2.UseAccentColor = false;
            btnTestingParameter2.Click += btnTestingParameter2_Click;
            // 
            // btnSelectTestHv
            // 
            btnSelectTestHv.AutoSize = false;
            btnSelectTestHv.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSelectTestHv.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnSelectTestHv.Depth = 0;
            btnSelectTestHv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSelectTestHv.ForeColor = Color.White;
            btnSelectTestHv.HighEmphasis = true;
            btnSelectTestHv.Icon = null;
            btnSelectTestHv.Location = new Point(467, 2);
            btnSelectTestHv.Margin = new Padding(3, 2, 3, 2);
            btnSelectTestHv.MouseState = MaterialSkin.MouseState.HOVER;
            btnSelectTestHv.Name = "btnSelectTestHv";
            btnSelectTestHv.NoAccentTextColor = Color.Empty;
            btnSelectTestHv.Size = new Size(171, 20);
            btnSelectTestHv.TabIndex = 43;
            btnSelectTestHv.Text = "Select Test";
            btnSelectTestHv.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnSelectTestHv.UseAccentColor = false;
            btnSelectTestHv.Visible = false;
            btnSelectTestHv.Click += btnSelectTestHv_Click;
            // 
            // btnHvStart
            // 
            btnHvStart.AutoSize = false;
            btnHvStart.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnHvStart.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnHvStart.Depth = 0;
            btnHvStart.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnHvStart.ForeColor = Color.White;
            btnHvStart.HighEmphasis = true;
            btnHvStart.Icon = null;
            btnHvStart.Location = new Point(193, 235);
            btnHvStart.Margin = new Padding(3, 2, 3, 2);
            btnHvStart.MouseState = MaterialSkin.MouseState.HOVER;
            btnHvStart.Name = "btnHvStart";
            btnHvStart.NoAccentTextColor = Color.Empty;
            btnHvStart.Size = new Size(141, 68);
            btnHvStart.TabIndex = 47;
            btnHvStart.Text = "Start Test";
            btnHvStart.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnHvStart.UseAccentColor = false;
            btnHvStart.Visible = false;
            btnHvStart.Click += btnHvStart_Click;
            // 
            // pnlHV
            // 
            pnlHV.AutoScroll = true;
            pnlHV.BorderStyle = BorderStyle.FixedSingle;
            pnlHV.Controls.Add(lblsrno_1);
            pnlHV.Controls.Add(btnSaveHV);
            pnlHV.Controls.Add(TestLabel);
            pnlHV.Controls.Add(panel10);
            pnlHV.Controls.Add(panel3);
            pnlHV.Controls.Add(panel5);
            pnlHV.Controls.Add(panel6);
            pnlHV.Controls.Add(panel8);
            pnlHV.Controls.Add(panel7);
            pnlHV.Controls.Add(label120);
            pnlHV.Location = new Point(2, 18);
            pnlHV.Margin = new Padding(2, 1, 2, 1);
            pnlHV.Name = "pnlHV";
            pnlHV.Size = new Size(673, 654);
            pnlHV.TabIndex = 41;
            pnlHV.Visible = false;
            // 
            // lblsrno_1
            // 
            lblsrno_1.AutoSize = true;
            lblsrno_1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblsrno_1.Location = new Point(562, 10);
            lblsrno_1.Margin = new Padding(2, 0, 2, 0);
            lblsrno_1.Name = "lblsrno_1";
            lblsrno_1.Size = new Size(42, 15);
            lblsrno_1.TabIndex = 48;
            lblsrno_1.Text = "_______";
            // 
            // btnSaveHV
            // 
            btnSaveHV.AutoSize = false;
            btnSaveHV.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSaveHV.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnSaveHV.Depth = 0;
            btnSaveHV.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSaveHV.ForeColor = Color.White;
            btnSaveHV.HighEmphasis = true;
            btnSaveHV.Icon = null;
            btnSaveHV.Location = new Point(4, 611);
            btnSaveHV.Margin = new Padding(3, 2, 3, 2);
            btnSaveHV.MouseState = MaterialSkin.MouseState.HOVER;
            btnSaveHV.Name = "btnSaveHV";
            btnSaveHV.NoAccentTextColor = Color.Empty;
            btnSaveHV.Size = new Size(64, 29);
            btnSaveHV.TabIndex = 60;
            btnSaveHV.Text = "Save";
            btnSaveHV.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnSaveHV.UseAccentColor = false;
            btnSaveHV.Click += btnSaveHV_Click;
            // 
            // TestLabel
            // 
            TestLabel.AutoSize = true;
            TestLabel.Location = new Point(11, 656);
            TestLabel.Margin = new Padding(2, 0, 2, 0);
            TestLabel.Name = "TestLabel";
            TestLabel.Size = new Size(44, 15);
            TestLabel.TabIndex = 56;
            TestLabel.Text = "label32";
            // 
            // panel10
            // 
            panel10.Controls.Add(label149);
            panel10.Controls.Add(dgvHVIR);
            panel10.Controls.Add(label141);
            panel10.Controls.Add(label142);
            panel10.Controls.Add(label143);
            panel10.Controls.Add(label144);
            panel10.Controls.Add(label145);
            panel10.Controls.Add(label146);
            panel10.Controls.Add(label147);
            panel10.Controls.Add(label148);
            panel10.Controls.Add(label150);
            panel10.Controls.Add(label151);
            panel10.Controls.Add(label134);
            panel10.Controls.Add(dgvHVVoltRatio);
            panel10.Controls.Add(label138);
            panel10.Controls.Add(label135);
            panel10.Controls.Add(label140);
            panel10.Controls.Add(label139);
            panel10.Controls.Add(label136);
            panel10.Controls.Add(label137);
            panel10.Controls.Add(Ptimer);
            panel10.Location = new Point(3, 65);
            panel10.Margin = new Padding(2, 1, 2, 1);
            panel10.Name = "panel10";
            panel10.Size = new Size(638, 78);
            panel10.TabIndex = 38;
            // 
            // label149
            // 
            label149.BorderStyle = BorderStyle.FixedSingle;
            label149.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label149.Location = new Point(402, 3);
            label149.Margin = new Padding(2, 0, 2, 0);
            label149.Name = "label149";
            label149.Size = new Size(69, 17);
            label149.TabIndex = 38;
            label149.Text = "LV / E";
            label149.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvHVIR
            // 
            dgvHVIR.AllowUserToAddRows = false;
            dgvHVIR.AllowUserToDeleteRows = false;
            dgvHVIR.AllowUserToResizeColumns = false;
            dgvHVIR.AllowUserToResizeRows = false;
            dgvHVIR.BackgroundColor = Color.White;
            dataGridViewCellStyle77.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle77.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle77.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle77.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle77.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle77.WrapMode = DataGridViewTriState.True;
            dgvHVIR.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle77;
            dgvHVIR.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHVIR.ColumnHeadersVisible = false;
            dgvHVIR.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn45, dataGridViewTextBoxColumn46, dataGridViewTextBoxColumn47, dataGridViewTextBoxColumn48, dataGridViewTextBoxColumn49 });
            dataGridViewCellStyle78.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle78.BackColor = SystemColors.Window;
            dataGridViewCellStyle78.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            dataGridViewCellStyle78.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle78.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle78.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle78.WrapMode = DataGridViewTriState.False;
            dgvHVIR.DefaultCellStyle = dataGridViewCellStyle78;
            dgvHVIR.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvHVIR.GridColor = SystemColors.ControlDark;
            dgvHVIR.Location = new Point(256, 49);
            dgvHVIR.Margin = new Padding(2, 1, 2, 1);
            dgvHVIR.Name = "dgvHVIR";
            dataGridViewCellStyle79.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle79.Font = new Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle79.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle79.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle79.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle79.WrapMode = DataGridViewTriState.True;
            dgvHVIR.RowHeadersDefaultCellStyle = dataGridViewCellStyle79;
            dgvHVIR.RowHeadersVisible = false;
            dgvHVIR.RowHeadersWidth = 82;
            dataGridViewCellStyle80.ForeColor = Color.Black;
            dataGridViewCellStyle80.SelectionBackColor = Color.White;
            dataGridViewCellStyle80.SelectionForeColor = Color.Black;
            dgvHVIR.RowsDefaultCellStyle = dataGridViewCellStyle80;
            dgvHVIR.RowTemplate.Height = 22;
            dgvHVIR.ScrollBars = ScrollBars.None;
            dgvHVIR.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvHVIR.Size = new Size(358, 26);
            dgvHVIR.TabIndex = 48;
            // 
            // dataGridViewTextBoxColumn45
            // 
            dataGridViewTextBoxColumn45.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn45.FillWeight = 10F;
            dataGridViewTextBoxColumn45.HeaderText = "Time";
            dataGridViewTextBoxColumn45.MinimumWidth = 10;
            dataGridViewTextBoxColumn45.Name = "dataGridViewTextBoxColumn45";
            dataGridViewTextBoxColumn45.Resizable = DataGridViewTriState.False;
            dataGridViewTextBoxColumn45.Width = 56;
            // 
            // dataGridViewTextBoxColumn46
            // 
            dataGridViewTextBoxColumn46.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn46.HeaderText = "HVE";
            dataGridViewTextBoxColumn46.MinimumWidth = 10;
            dataGridViewTextBoxColumn46.Name = "dataGridViewTextBoxColumn46";
            dataGridViewTextBoxColumn46.Width = 80;
            // 
            // dataGridViewTextBoxColumn47
            // 
            dataGridViewTextBoxColumn47.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn47.HeaderText = "LVE";
            dataGridViewTextBoxColumn47.MinimumWidth = 10;
            dataGridViewTextBoxColumn47.Name = "dataGridViewTextBoxColumn47";
            dataGridViewTextBoxColumn47.Width = 90;
            // 
            // dataGridViewTextBoxColumn48
            // 
            dataGridViewTextBoxColumn48.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn48.HeaderText = "HVLV";
            dataGridViewTextBoxColumn48.MinimumWidth = 10;
            dataGridViewTextBoxColumn48.Name = "dataGridViewTextBoxColumn48";
            dataGridViewTextBoxColumn48.Width = 90;
            // 
            // dataGridViewTextBoxColumn49
            // 
            dataGridViewTextBoxColumn49.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn49.HeaderText = "Temp";
            dataGridViewTextBoxColumn49.MinimumWidth = 10;
            dataGridViewTextBoxColumn49.Name = "dataGridViewTextBoxColumn49";
            dataGridViewTextBoxColumn49.Width = 90;
            // 
            // label141
            // 
            label141.BorderStyle = BorderStyle.FixedSingle;
            label141.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label141.Location = new Point(542, 33);
            label141.Margin = new Padding(2, 0, 2, 0);
            label141.Name = "label141";
            label141.Size = new Size(74, 17);
            label141.TabIndex = 46;
            label141.Text = "Temp (°C)";
            label141.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label142
            // 
            label142.BorderStyle = BorderStyle.FixedSingle;
            label142.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label142.Location = new Point(469, 18);
            label142.Margin = new Padding(2, 0, 2, 0);
            label142.Name = "label142";
            label142.Size = new Size(74, 17);
            label142.TabIndex = 47;
            label142.Text = "1000";
            label142.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label143
            // 
            label143.BorderStyle = BorderStyle.FixedSingle;
            label143.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label143.Location = new Point(469, 3);
            label143.Margin = new Padding(2, 0, 2, 0);
            label143.Name = "label143";
            label143.Size = new Size(74, 17);
            label143.TabIndex = 45;
            label143.Text = "HV / LV";
            label143.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label144
            // 
            label144.BorderStyle = BorderStyle.FixedSingle;
            label144.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label144.Location = new Point(402, 18);
            label144.Margin = new Padding(2, 0, 2, 0);
            label144.Name = "label144";
            label144.Size = new Size(74, 17);
            label144.TabIndex = 42;
            label144.Text = "500";
            label144.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label145
            // 
            label145.BorderStyle = BorderStyle.FixedSingle;
            label145.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label145.Location = new Point(329, 18);
            label145.Margin = new Padding(2, 0, 2, 0);
            label145.Name = "label145";
            label145.Size = new Size(74, 17);
            label145.TabIndex = 43;
            label145.Text = "1000";
            label145.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label146
            // 
            label146.BorderStyle = BorderStyle.FixedSingle;
            label146.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label146.Location = new Point(329, 34);
            label146.Margin = new Padding(2, 0, 2, 0);
            label146.Name = "label146";
            label146.Size = new Size(214, 17);
            label146.TabIndex = 44;
            label146.Text = "Insulation Resistance (MΩ)";
            // 
            // label147
            // 
            label147.BorderStyle = BorderStyle.FixedSingle;
            label147.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label147.Location = new Point(256, 34);
            label147.Margin = new Padding(2, 0, 2, 0);
            label147.Name = "label147";
            label147.Size = new Size(74, 17);
            label147.TabIndex = 41;
            label147.Text = "Time (Sec)";
            label147.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label148
            // 
            label148.BorderStyle = BorderStyle.FixedSingle;
            label148.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label148.Location = new Point(256, 18);
            label148.Margin = new Padding(2, 0, 2, 0);
            label148.Name = "label148";
            label148.Size = new Size(74, 17);
            label148.TabIndex = 37;
            label148.Text = "Volts";
            label148.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label150
            // 
            label150.BorderStyle = BorderStyle.FixedSingle;
            label150.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label150.Location = new Point(329, 3);
            label150.Margin = new Padding(2, 0, 2, 0);
            label150.Name = "label150";
            label150.Size = new Size(74, 17);
            label150.TabIndex = 39;
            label150.Text = "HV / E";
            label150.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label151
            // 
            label151.BorderStyle = BorderStyle.FixedSingle;
            label151.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label151.Location = new Point(256, 3);
            label151.Margin = new Padding(2, 0, 2, 0);
            label151.Name = "label151";
            label151.Size = new Size(74, 17);
            label151.TabIndex = 40;
            label151.Text = "Winding";
            label151.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label134
            // 
            label134.BorderStyle = BorderStyle.FixedSingle;
            label134.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label134.Location = new Point(2, 22);
            label134.Margin = new Padding(2, 0, 2, 0);
            label134.Name = "label134";
            label134.Size = new Size(59, 30);
            label134.TabIndex = 14;
            label134.Text = "Tap No.";
            // 
            // dgvHVVoltRatio
            // 
            dgvHVVoltRatio.AllowUserToAddRows = false;
            dgvHVVoltRatio.AllowUserToDeleteRows = false;
            dgvHVVoltRatio.AllowUserToResizeColumns = false;
            dgvHVVoltRatio.AllowUserToResizeRows = false;
            dgvHVVoltRatio.BackgroundColor = Color.White;
            dataGridViewCellStyle81.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle81.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle81.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle81.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle81.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle81.WrapMode = DataGridViewTriState.True;
            dgvHVVoltRatio.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle81;
            dgvHVVoltRatio.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHVVoltRatio.ColumnHeadersVisible = false;
            dgvHVVoltRatio.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn33, dataGridViewTextBoxColumn35, dataGridViewTextBoxColumn40, dataGridViewTextBoxColumn41 });
            dataGridViewCellStyle82.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle82.BackColor = SystemColors.Window;
            dataGridViewCellStyle82.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            dataGridViewCellStyle82.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle82.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle82.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle82.WrapMode = DataGridViewTriState.False;
            dgvHVVoltRatio.DefaultCellStyle = dataGridViewCellStyle82;
            dgvHVVoltRatio.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvHVVoltRatio.GridColor = SystemColors.ControlDark;
            dgvHVVoltRatio.Location = new Point(2, 52);
            dgvHVVoltRatio.Margin = new Padding(2, 1, 2, 1);
            dgvHVVoltRatio.Name = "dgvHVVoltRatio";
            dataGridViewCellStyle83.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle83.Font = new Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle83.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle83.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle83.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle83.WrapMode = DataGridViewTriState.True;
            dgvHVVoltRatio.RowHeadersDefaultCellStyle = dataGridViewCellStyle83;
            dgvHVVoltRatio.RowHeadersVisible = false;
            dgvHVVoltRatio.RowHeadersWidth = 82;
            dataGridViewCellStyle84.ForeColor = Color.Black;
            dataGridViewCellStyle84.SelectionBackColor = Color.White;
            dataGridViewCellStyle84.SelectionForeColor = Color.Black;
            dgvHVVoltRatio.RowsDefaultCellStyle = dataGridViewCellStyle84;
            dgvHVVoltRatio.RowTemplate.Height = 22;
            dgvHVVoltRatio.ScrollBars = ScrollBars.None;
            dgvHVVoltRatio.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvHVVoltRatio.Size = new Size(245, 23);
            dgvHVVoltRatio.TabIndex = 13;
            // 
            // dataGridViewTextBoxColumn33
            // 
            dataGridViewTextBoxColumn33.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn33.FillWeight = 10F;
            dataGridViewTextBoxColumn33.HeaderText = "Tap";
            dataGridViewTextBoxColumn33.MinimumWidth = 10;
            dataGridViewTextBoxColumn33.Name = "dataGridViewTextBoxColumn33";
            dataGridViewTextBoxColumn33.Resizable = DataGridViewTriState.False;
            dataGridViewTextBoxColumn33.Width = 56;
            // 
            // dataGridViewTextBoxColumn35
            // 
            dataGridViewTextBoxColumn35.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn35.HeaderText = "1U";
            dataGridViewTextBoxColumn35.MinimumWidth = 10;
            dataGridViewTextBoxColumn35.Name = "dataGridViewTextBoxColumn35";
            dataGridViewTextBoxColumn35.Width = 90;
            // 
            // dataGridViewTextBoxColumn40
            // 
            dataGridViewTextBoxColumn40.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn40.HeaderText = "HVVW";
            dataGridViewTextBoxColumn40.MinimumWidth = 10;
            dataGridViewTextBoxColumn40.Name = "dataGridViewTextBoxColumn40";
            dataGridViewTextBoxColumn40.Width = 90;
            // 
            // dataGridViewTextBoxColumn41
            // 
            dataGridViewTextBoxColumn41.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn41.HeaderText = "HVWU";
            dataGridViewTextBoxColumn41.MinimumWidth = 10;
            dataGridViewTextBoxColumn41.Name = "dataGridViewTextBoxColumn41";
            dataGridViewTextBoxColumn41.Width = 90;
            // 
            // label138
            // 
            label138.BorderStyle = BorderStyle.FixedSingle;
            label138.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label138.Location = new Point(59, 22);
            label138.Margin = new Padding(2, 0, 2, 0);
            label138.Name = "label138";
            label138.Size = new Size(63, 16);
            label138.TabIndex = 15;
            label138.Text = "1U-1V";
            label138.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label135
            // 
            label135.BorderStyle = BorderStyle.FixedSingle;
            label135.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label135.Location = new Point(59, 36);
            label135.Margin = new Padding(2, 0, 2, 0);
            label135.Name = "label135";
            label135.Size = new Size(63, 16);
            label135.TabIndex = 15;
            label135.Text = "1U-1V";
            label135.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label140
            // 
            label140.BorderStyle = BorderStyle.FixedSingle;
            label140.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label140.Location = new Point(184, 36);
            label140.Margin = new Padding(2, 0, 2, 0);
            label140.Name = "label140";
            label140.Size = new Size(63, 17);
            label140.TabIndex = 16;
            label140.Text = "1V-1W";
            // 
            // label139
            // 
            label139.BorderStyle = BorderStyle.FixedSingle;
            label139.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label139.Location = new Point(184, 22);
            label139.Margin = new Padding(2, 0, 2, 0);
            label139.Name = "label139";
            label139.Size = new Size(63, 17);
            label139.TabIndex = 17;
            label139.Text = "1W-1U";
            // 
            // label136
            // 
            label136.BorderStyle = BorderStyle.FixedSingle;
            label136.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label136.Location = new Point(122, 36);
            label136.Margin = new Padding(2, 0, 2, 0);
            label136.Name = "label136";
            label136.Size = new Size(63, 16);
            label136.TabIndex = 16;
            label136.Text = "1V-1W";
            // 
            // label137
            // 
            label137.BorderStyle = BorderStyle.FixedSingle;
            label137.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label137.Location = new Point(122, 22);
            label137.Margin = new Padding(2, 0, 2, 0);
            label137.Name = "label137";
            label137.Size = new Size(63, 17);
            label137.TabIndex = 17;
            label137.Text = "1W-1U";
            // 
            // Ptimer
            // 
            Ptimer.Controls.Add(label32);
            Ptimer.Location = new Point(214, -1);
            Ptimer.Margin = new Padding(2, 1, 2, 1);
            Ptimer.Name = "Ptimer";
            Ptimer.Size = new Size(264, 80);
            Ptimer.TabIndex = 49;
            Ptimer.Visible = false;
            // 
            // label32
            // 
            label32.BackColor = Color.Black;
            label32.Dock = DockStyle.Top;
            label32.Font = new Font("Arial", 14.25F, FontStyle.Bold);
            label32.ForeColor = Color.White;
            label32.Location = new Point(0, 0);
            label32.Margin = new Padding(2, 0, 2, 0);
            label32.Name = "label32";
            label32.Size = new Size(264, 30);
            label32.TabIndex = 1;
            label32.Text = "   min    :    ss    .      ms  ";
            label32.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel3
            // 
            panel3.Controls.Add(label124);
            panel3.Controls.Add(label125);
            panel3.Controls.Add(label126);
            panel3.Controls.Add(dgvHVWindingResistance);
            panel3.Controls.Add(label127);
            panel3.Controls.Add(label128);
            panel3.Controls.Add(label129);
            panel3.Controls.Add(label130);
            panel3.Controls.Add(label131);
            panel3.Controls.Add(label132);
            panel3.Controls.Add(label133);
            panel3.Location = new Point(2, 6);
            panel3.Margin = new Padding(2, 1, 2, 1);
            panel3.Name = "panel3";
            panel3.Size = new Size(485, 60);
            panel3.TabIndex = 37;
            // 
            // label124
            // 
            label124.BorderStyle = BorderStyle.FixedSingle;
            label124.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label124.Location = new Point(352, 19);
            label124.Margin = new Padding(2, 0, 2, 0);
            label124.Name = "label124";
            label124.Size = new Size(63, 17);
            label124.TabIndex = 3;
            label124.Text = "2V-2N";
            // 
            // label125
            // 
            label125.BorderStyle = BorderStyle.FixedSingle;
            label125.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label125.Location = new Point(4, 4);
            label125.Margin = new Padding(2, 0, 2, 0);
            label125.Name = "label125";
            label125.Size = new Size(47, 32);
            label125.TabIndex = 4;
            label125.Text = "Tap\r\nNo.";
            // 
            // label126
            // 
            label126.BorderStyle = BorderStyle.FixedSingle;
            label126.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label126.Location = new Point(102, 4);
            label126.Margin = new Padding(2, 0, 2, 0);
            label126.Name = "label126";
            label126.Size = new Size(188, 17);
            label126.TabIndex = 5;
            label126.Text = "HV Resistance (Ω)";
            // 
            // dgvHVWindingResistance
            // 
            dgvHVWindingResistance.AllowUserToAddRows = false;
            dgvHVWindingResistance.AllowUserToDeleteRows = false;
            dgvHVWindingResistance.AllowUserToResizeColumns = false;
            dgvHVWindingResistance.AllowUserToResizeRows = false;
            dgvHVWindingResistance.BackgroundColor = Color.White;
            dataGridViewCellStyle85.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle85.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle85.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle85.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle85.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle85.WrapMode = DataGridViewTriState.True;
            dgvHVWindingResistance.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle85;
            dgvHVWindingResistance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHVWindingResistance.ColumnHeadersVisible = false;
            dgvHVWindingResistance.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn12, dataGridViewTextBoxColumn21, dataGridViewTextBoxColumn22, dataGridViewTextBoxColumn23, dataGridViewTextBoxColumn24, dataGridViewTextBoxColumn25, dataGridViewTextBoxColumn26, dataGridViewTextBoxColumn27 });
            dataGridViewCellStyle86.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle86.BackColor = SystemColors.Window;
            dataGridViewCellStyle86.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            dataGridViewCellStyle86.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle86.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle86.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle86.WrapMode = DataGridViewTriState.False;
            dgvHVWindingResistance.DefaultCellStyle = dataGridViewCellStyle86;
            dgvHVWindingResistance.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvHVWindingResistance.GridColor = SystemColors.ControlDark;
            dgvHVWindingResistance.Location = new Point(4, 35);
            dgvHVWindingResistance.Margin = new Padding(2, 1, 2, 1);
            dgvHVWindingResistance.Name = "dgvHVWindingResistance";
            dataGridViewCellStyle87.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle87.Font = new Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle87.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle87.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle87.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle87.WrapMode = DataGridViewTriState.True;
            dgvHVWindingResistance.RowHeadersDefaultCellStyle = dataGridViewCellStyle87;
            dgvHVWindingResistance.RowHeadersVisible = false;
            dgvHVWindingResistance.RowHeadersWidth = 82;
            dataGridViewCellStyle88.ForeColor = Color.Black;
            dataGridViewCellStyle88.SelectionBackColor = Color.White;
            dataGridViewCellStyle88.SelectionForeColor = Color.Black;
            dgvHVWindingResistance.RowsDefaultCellStyle = dataGridViewCellStyle88;
            dgvHVWindingResistance.RowTemplate.Height = 22;
            dgvHVWindingResistance.ScrollBars = ScrollBars.None;
            dgvHVWindingResistance.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvHVWindingResistance.Size = new Size(473, 23);
            dgvHVWindingResistance.TabIndex = 2;
            // 
            // dataGridViewTextBoxColumn12
            // 
            dataGridViewTextBoxColumn12.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn12.FillWeight = 10F;
            dataGridViewTextBoxColumn12.HeaderText = "Tap";
            dataGridViewTextBoxColumn12.MinimumWidth = 10;
            dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            dataGridViewTextBoxColumn12.Resizable = DataGridViewTriState.False;
            dataGridViewTextBoxColumn12.Width = 56;
            // 
            // dataGridViewTextBoxColumn21
            // 
            dataGridViewTextBoxColumn21.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn21.HeaderText = "Temp";
            dataGridViewTextBoxColumn21.MinimumWidth = 10;
            dataGridViewTextBoxColumn21.Name = "dataGridViewTextBoxColumn21";
            dataGridViewTextBoxColumn21.Width = 80;
            // 
            // dataGridViewTextBoxColumn22
            // 
            dataGridViewTextBoxColumn22.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn22.HeaderText = "1U";
            dataGridViewTextBoxColumn22.MinimumWidth = 10;
            dataGridViewTextBoxColumn22.Name = "dataGridViewTextBoxColumn22";
            dataGridViewTextBoxColumn22.Width = 90;
            // 
            // dataGridViewTextBoxColumn23
            // 
            dataGridViewTextBoxColumn23.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn23.HeaderText = "HVVW";
            dataGridViewTextBoxColumn23.MinimumWidth = 10;
            dataGridViewTextBoxColumn23.Name = "dataGridViewTextBoxColumn23";
            dataGridViewTextBoxColumn23.Width = 90;
            // 
            // dataGridViewTextBoxColumn24
            // 
            dataGridViewTextBoxColumn24.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn24.HeaderText = "HVWU";
            dataGridViewTextBoxColumn24.MinimumWidth = 10;
            dataGridViewTextBoxColumn24.Name = "dataGridViewTextBoxColumn24";
            dataGridViewTextBoxColumn24.Width = 90;
            // 
            // dataGridViewTextBoxColumn25
            // 
            dataGridViewTextBoxColumn25.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn25.HeaderText = "LVUN";
            dataGridViewTextBoxColumn25.MinimumWidth = 10;
            dataGridViewTextBoxColumn25.Name = "dataGridViewTextBoxColumn25";
            dataGridViewTextBoxColumn25.Width = 90;
            // 
            // dataGridViewTextBoxColumn26
            // 
            dataGridViewTextBoxColumn26.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn26.HeaderText = "LVVN";
            dataGridViewTextBoxColumn26.MinimumWidth = 10;
            dataGridViewTextBoxColumn26.Name = "dataGridViewTextBoxColumn26";
            dataGridViewTextBoxColumn26.Width = 90;
            // 
            // dataGridViewTextBoxColumn27
            // 
            dataGridViewTextBoxColumn27.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn27.HeaderText = "LVWN";
            dataGridViewTextBoxColumn27.MinimumWidth = 10;
            dataGridViewTextBoxColumn27.Name = "dataGridViewTextBoxColumn27";
            dataGridViewTextBoxColumn27.Width = 90;
            // 
            // label127
            // 
            label127.BorderStyle = BorderStyle.FixedSingle;
            label127.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label127.Location = new Point(102, 19);
            label127.Margin = new Padding(2, 0, 2, 0);
            label127.Name = "label127";
            label127.Size = new Size(63, 17);
            label127.TabIndex = 6;
            label127.Text = "1U-1V";
            // 
            // label128
            // 
            label128.BorderStyle = BorderStyle.FixedSingle;
            label128.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label128.Location = new Point(51, 4);
            label128.Margin = new Padding(2, 0, 2, 0);
            label128.Name = "label128";
            label128.Size = new Size(53, 32);
            label128.TabIndex = 7;
            label128.Text = "Temp.\r\n   (C)";
            // 
            // label129
            // 
            label129.BorderStyle = BorderStyle.FixedSingle;
            label129.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label129.Location = new Point(290, 4);
            label129.Margin = new Padding(2, 0, 2, 0);
            label129.Name = "label129";
            label129.Size = new Size(188, 17);
            label129.TabIndex = 8;
            label129.Text = "LV Resistance (mΩ)";
            // 
            // label130
            // 
            label130.BorderStyle = BorderStyle.FixedSingle;
            label130.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label130.Location = new Point(415, 19);
            label130.Margin = new Padding(2, 0, 2, 0);
            label130.Name = "label130";
            label130.Size = new Size(63, 17);
            label130.TabIndex = 9;
            label130.Text = "2W-2N";
            // 
            // label131
            // 
            label131.BorderStyle = BorderStyle.FixedSingle;
            label131.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label131.Location = new Point(165, 20);
            label131.Margin = new Padding(2, 0, 2, 0);
            label131.Name = "label131";
            label131.Size = new Size(63, 17);
            label131.TabIndex = 10;
            label131.Text = "1V-1W";
            // 
            // label132
            // 
            label132.BorderStyle = BorderStyle.FixedSingle;
            label132.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label132.Location = new Point(290, 20);
            label132.Margin = new Padding(2, 0, 2, 0);
            label132.Name = "label132";
            label132.Size = new Size(63, 17);
            label132.TabIndex = 11;
            label132.Text = "2U-2N";
            // 
            // label133
            // 
            label133.BorderStyle = BorderStyle.FixedSingle;
            label133.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label133.Location = new Point(227, 20);
            label133.Margin = new Padding(2, 0, 2, 0);
            label133.Name = "label133";
            label133.Size = new Size(63, 17);
            label133.TabIndex = 12;
            label133.Text = "1W-1U";
            // 
            // panel5
            // 
            panel5.Controls.Add(dgvNoloadLoss);
            panel5.Controls.Add(label101);
            panel5.Controls.Add(label90);
            panel5.Controls.Add(label89);
            panel5.Controls.Add(label88);
            panel5.Controls.Add(label85);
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
            panel5.Controls.Add(lblDataBits);
            panel5.Controls.Add(txtctr);
            panel5.Controls.Add(txtptr);
            panel5.Location = new Point(3, 145);
            panel5.Margin = new Padding(2, 1, 2, 1);
            panel5.Name = "panel5";
            panel5.Size = new Size(639, 104);
            panel5.TabIndex = 30;
            // 
            // dgvNoloadLoss
            // 
            dgvNoloadLoss.AllowUserToAddRows = false;
            dgvNoloadLoss.AllowUserToDeleteRows = false;
            dgvNoloadLoss.AllowUserToResizeColumns = false;
            dgvNoloadLoss.AllowUserToResizeRows = false;
            dgvNoloadLoss.BackgroundColor = Color.White;
            dataGridViewCellStyle89.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle89.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle89.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle89.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle89.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle89.WrapMode = DataGridViewTriState.True;
            dgvNoloadLoss.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle89;
            dgvNoloadLoss.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNoloadLoss.ColumnHeadersVisible = false;
            dgvNoloadLoss.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn15, dataGridViewTextBoxColumn16, dataGridViewTextBoxColumn17, dataGridViewTextBoxColumn18, dataGridViewTextBoxColumn19, Column1, Column2, Column3, Column11, Column12, Column13, Column14, Column15 });
            dataGridViewCellStyle90.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle90.BackColor = SystemColors.Window;
            dataGridViewCellStyle90.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            dataGridViewCellStyle90.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle90.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle90.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle90.WrapMode = DataGridViewTriState.False;
            dgvNoloadLoss.DefaultCellStyle = dataGridViewCellStyle90;
            dgvNoloadLoss.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvNoloadLoss.GridColor = SystemColors.ControlDark;
            dgvNoloadLoss.Location = new Point(1, 74);
            dgvNoloadLoss.Margin = new Padding(2, 1, 2, 1);
            dgvNoloadLoss.Name = "dgvNoloadLoss";
            dataGridViewCellStyle91.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle91.Font = new Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle91.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle91.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle91.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle91.WrapMode = DataGridViewTriState.True;
            dgvNoloadLoss.RowHeadersDefaultCellStyle = dataGridViewCellStyle91;
            dgvNoloadLoss.RowHeadersVisible = false;
            dgvNoloadLoss.RowHeadersWidth = 82;
            dataGridViewCellStyle92.ForeColor = Color.Black;
            dataGridViewCellStyle92.SelectionBackColor = Color.White;
            dataGridViewCellStyle92.SelectionForeColor = Color.Black;
            dgvNoloadLoss.RowsDefaultCellStyle = dataGridViewCellStyle92;
            dgvNoloadLoss.RowTemplate.Height = 22;
            dgvNoloadLoss.ScrollBars = ScrollBars.None;
            dgvNoloadLoss.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvNoloadLoss.Size = new Size(590, 26);
            dgvNoloadLoss.TabIndex = 57;
            dgvNoloadLoss.CellEndEdit += dgvNoloadLoss_CellEndEdit;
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
            // Column11
            // 
            Column11.HeaderText = "Column11";
            Column11.MinimumWidth = 10;
            Column11.Name = "Column11";
            Column11.Visible = false;
            Column11.Width = 200;
            // 
            // Column12
            // 
            Column12.HeaderText = "Column12";
            Column12.MinimumWidth = 10;
            Column12.Name = "Column12";
            Column12.Visible = false;
            Column12.Width = 200;
            // 
            // Column13
            // 
            Column13.HeaderText = "Column13";
            Column13.MinimumWidth = 10;
            Column13.Name = "Column13";
            Column13.Visible = false;
            Column13.Width = 200;
            // 
            // Column14
            // 
            Column14.HeaderText = "Column14";
            Column14.MinimumWidth = 10;
            Column14.Name = "Column14";
            Column14.Visible = false;
            Column14.Width = 200;
            // 
            // Column15
            // 
            Column15.HeaderText = "Column15";
            Column15.MinimumWidth = 10;
            Column15.Name = "Column15";
            Column15.Visible = false;
            Column15.Width = 200;
            // 
            // label101
            // 
            label101.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            label101.Location = new Point(314, 8);
            label101.Margin = new Padding(2, 0, 2, 0);
            label101.Name = "label101";
            label101.Size = new Size(34, 18);
            label101.TabIndex = 56;
            label101.Tag = "fixed-font";
            label101.Text = "LV";
            label101.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label90
            // 
            label90.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label90.Location = new Point(197, 8);
            label90.Margin = new Padding(2, 0, 2, 0);
            label90.Name = "label90";
            label90.Size = new Size(120, 18);
            label90.TabIndex = 1;
            label90.Tag = "fixed-font";
            label90.Text = "Energised From :";
            label90.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label89
            // 
            label89.BorderStyle = BorderStyle.FixedSingle;
            label89.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label89.Location = new Point(534, 58);
            label89.Margin = new Padding(2, 0, 2, 0);
            label89.Name = "label89";
            label89.Size = new Size(60, 17);
            label89.TabIndex = 34;
            label89.Text = "Losses";
            // 
            // label88
            // 
            label88.BorderStyle = BorderStyle.FixedSingle;
            label88.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label88.Location = new Point(474, 58);
            label88.Margin = new Padding(2, 0, 2, 0);
            label88.Name = "label88";
            label88.Size = new Size(60, 17);
            label88.TabIndex = 33;
            label88.Text = "W3";
            label88.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label85
            // 
            label85.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            label85.ForeColor = Color.Black;
            label85.Location = new Point(469, 8);
            label85.Margin = new Padding(2, 0, 2, 0);
            label85.Name = "label85";
            label85.Size = new Size(46, 18);
            label85.TabIndex = 32;
            label85.Tag = "fixed-font";
            label85.Text = "CTR";
            label85.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label47
            // 
            label47.AutoSize = true;
            label47.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            label47.Location = new Point(4, 5);
            label47.Margin = new Padding(2, 0, 2, 0);
            label47.Name = "label47";
            label47.Size = new Size(174, 23);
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
            label50.Location = new Point(1, 34);
            label50.Margin = new Padding(2, 0, 2, 0);
            label50.Name = "label50";
            label50.Size = new Size(593, 25);
            label50.TabIndex = 1;
            label50.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label49
            // 
            label49.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            label49.ForeColor = Color.Black;
            label49.Location = new Point(32, 3);
            label49.Margin = new Padding(2, 0, 2, 0);
            label49.Name = "label49";
            label49.Size = new Size(33, 18);
            label49.TabIndex = 1;
            label49.Tag = "fixed-font";
            label49.Text = "Tap No.";
            label49.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label56
            // 
            label56.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            label56.Location = new Point(141, 3);
            label56.Margin = new Padding(2, 0, 2, 0);
            label56.Name = "label56";
            label56.Size = new Size(207, 15);
            label56.TabIndex = 1;
            label56.Text = "No Load Loss @100 % Rated Voltage";
            label56.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label53
            // 
            label53.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            label53.ForeColor = Color.Black;
            label53.Location = new Point(362, 3);
            label53.Margin = new Padding(2, 0, 2, 0);
            label53.Name = "label53";
            label53.Size = new Size(83, 18);
            label53.TabIndex = 1;
            label53.Tag = "fixed-font";
            label53.Text = "Frequency [Hz]";
            label53.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtFrequency
            // 
            txtFrequency.Font = new Font("Segoe UI", 9F);
            txtFrequency.Location = new Point(449, 3);
            txtFrequency.Margin = new Padding(2, 1, 2, 1);
            txtFrequency.Name = "txtFrequency";
            txtFrequency.Size = new Size(64, 23);
            txtFrequency.TabIndex = 31;
            txtFrequency.Tag = "fixed-font";
            txtFrequency.TextAlign = HorizontalAlignment.Center;
            // 
            // txtTapNo
            // 
            txtTapNo.BorderStyle = BorderStyle.FixedSingle;
            txtTapNo.Font = new Font("Segoe UI", 9F);
            txtTapNo.Location = new Point(68, 3);
            txtTapNo.Margin = new Padding(2, 1, 2, 1);
            txtTapNo.Name = "txtTapNo";
            txtTapNo.Size = new Size(64, 23);
            txtTapNo.TabIndex = 31;
            txtTapNo.Tag = "fixed-font";
            txtTapNo.TextAlign = HorizontalAlignment.Center;
            // 
            // label87
            // 
            label87.BorderStyle = BorderStyle.FixedSingle;
            label87.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label87.Location = new Point(415, 58);
            label87.Margin = new Padding(2, 0, 2, 0);
            label87.Name = "label87";
            label87.Size = new Size(60, 17);
            label87.TabIndex = 1;
            label87.Text = "W2";
            label87.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label86
            // 
            label86.BorderStyle = BorderStyle.FixedSingle;
            label86.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label86.Location = new Point(356, 58);
            label86.Margin = new Padding(2, 0, 2, 0);
            label86.Name = "label86";
            label86.Size = new Size(60, 17);
            label86.TabIndex = 1;
            label86.Text = "W1";
            label86.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label57
            // 
            label57.BorderStyle = BorderStyle.FixedSingle;
            label57.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label57.Location = new Point(297, 58);
            label57.Margin = new Padding(2, 0, 2, 0);
            label57.Name = "label57";
            label57.Size = new Size(60, 17);
            label57.TabIndex = 1;
            label57.Text = "IAvg";
            label57.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label55
            // 
            label55.BorderStyle = BorderStyle.FixedSingle;
            label55.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label55.Location = new Point(237, 58);
            label55.Margin = new Padding(2, 0, 2, 0);
            label55.Name = "label55";
            label55.Size = new Size(60, 17);
            label55.TabIndex = 1;
            label55.Text = "I3";
            label55.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label54
            // 
            label54.BorderStyle = BorderStyle.FixedSingle;
            label54.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label54.Location = new Point(178, 58);
            label54.Margin = new Padding(2, 0, 2, 0);
            label54.Name = "label54";
            label54.Size = new Size(60, 17);
            label54.TabIndex = 1;
            label54.Text = "I2";
            label54.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label51
            // 
            label51.BorderStyle = BorderStyle.FixedSingle;
            label51.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label51.Location = new Point(119, 58);
            label51.Margin = new Padding(2, 0, 2, 0);
            label51.Name = "label51";
            label51.Size = new Size(60, 17);
            label51.TabIndex = 1;
            label51.Text = "I1";
            label51.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label48
            // 
            label48.BorderStyle = BorderStyle.FixedSingle;
            label48.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label48.Location = new Point(60, 58);
            label48.Margin = new Padding(2, 0, 2, 0);
            label48.Name = "label48";
            label48.Size = new Size(60, 17);
            label48.TabIndex = 1;
            label48.Text = "Vmean";
            label48.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label52
            // 
            label52.BorderStyle = BorderStyle.FixedSingle;
            label52.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label52.Location = new Point(1, 58);
            label52.Margin = new Padding(2, 0, 2, 0);
            label52.Name = "label52";
            label52.Size = new Size(60, 17);
            label52.TabIndex = 1;
            label52.Text = "Vms";
            label52.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDataBits
            // 
            lblDataBits.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblDataBits.ForeColor = Color.Black;
            lblDataBits.Location = new Point(356, 8);
            lblDataBits.Name = "lblDataBits";
            lblDataBits.Size = new Size(46, 18);
            lblDataBits.TabIndex = 58;
            lblDataBits.Tag = "fixed-font";
            lblDataBits.Text = "PTR";
            lblDataBits.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtctr
            // 
            txtctr.Font = new Font("Segoe UI", 9F);
            txtctr.Location = new Point(519, 8);
            txtctr.Margin = new Padding(2, 1, 2, 1);
            txtctr.Name = "txtctr";
            txtctr.Size = new Size(61, 23);
            txtctr.TabIndex = 31;
            txtctr.Tag = "fixed-font";
            txtctr.TextAlign = HorizontalAlignment.Center;
            // 
            // txtptr
            // 
            txtptr.BorderStyle = BorderStyle.FixedSingle;
            txtptr.Font = new Font("Segoe UI", 9F);
            txtptr.Location = new Point(402, 8);
            txtptr.Margin = new Padding(2, 1, 2, 1);
            txtptr.Name = "txtptr";
            txtptr.Size = new Size(60, 23);
            txtptr.TabIndex = 31;
            txtptr.Tag = "fixed-font";
            txtptr.TextAlign = HorizontalAlignment.Center;
            // 
            // panel6
            // 
            panel6.Controls.Add(dgvLoadLoss);
            panel6.Controls.Add(label123);
            panel6.Controls.Add(label122);
            panel6.Controls.Add(label58);
            panel6.Controls.Add(label59);
            panel6.Controls.Add(label60);
            panel6.Controls.Add(label61);
            panel6.Controls.Add(lbl100);
            panel6.Controls.Add(lbl50);
            panel6.Controls.Add(label97);
            panel6.Controls.Add(label65);
            panel6.Controls.Add(label63);
            panel6.Controls.Add(txtLoadLossctr);
            panel6.Controls.Add(label64);
            panel6.Controls.Add(label68);
            panel6.Controls.Add(label91);
            panel6.Controls.Add(label93);
            panel6.Controls.Add(label94);
            panel6.Controls.Add(label95);
            panel6.Controls.Add(label96);
            panel6.Controls.Add(TxtVoltage);
            panel6.Controls.Add(TxtRating);
            panel6.Controls.Add(txtLoadLossTap);
            panel6.Controls.Add(txtLoadLossptr);
            panel6.Controls.Add(label62);
            panel6.Location = new Point(1, 252);
            panel6.Margin = new Padding(2, 1, 2, 1);
            panel6.Name = "panel6";
            panel6.Size = new Size(641, 135);
            panel6.TabIndex = 31;
            // 
            // dgvLoadLoss
            // 
            dgvLoadLoss.AllowUserToAddRows = false;
            dgvLoadLoss.AllowUserToDeleteRows = false;
            dgvLoadLoss.AllowUserToResizeColumns = false;
            dgvLoadLoss.AllowUserToResizeRows = false;
            dgvLoadLoss.BackgroundColor = Color.White;
            dataGridViewCellStyle93.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle93.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle93.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle93.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle93.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle93.WrapMode = DataGridViewTriState.True;
            dgvLoadLoss.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle93;
            dgvLoadLoss.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoadLoss.ColumnHeadersVisible = false;
            dgvLoadLoss.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn8, dataGridViewTextBoxColumn9, dataGridViewTextBoxColumn10, dataGridViewTextBoxColumn11, dataGridViewTextBoxColumn13, dataGridViewTextBoxColumn14, dataGridViewTextBoxColumn20, dataGridViewTextBoxColumn29, Column4, Column5, Column6, Column7, Column8, Column9, Column10 });
            dataGridViewCellStyle94.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle94.BackColor = SystemColors.Window;
            dataGridViewCellStyle94.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            dataGridViewCellStyle94.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle94.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle94.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle94.WrapMode = DataGridViewTriState.False;
            dgvLoadLoss.DefaultCellStyle = dataGridViewCellStyle94;
            dgvLoadLoss.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvLoadLoss.GridColor = SystemColors.ControlDark;
            dgvLoadLoss.Location = new Point(45, 85);
            dgvLoadLoss.Margin = new Padding(2, 1, 2, 1);
            dgvLoadLoss.Name = "dgvLoadLoss";
            dataGridViewCellStyle95.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle95.Font = new Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle95.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle95.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle95.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle95.WrapMode = DataGridViewTriState.True;
            dgvLoadLoss.RowHeadersDefaultCellStyle = dataGridViewCellStyle95;
            dgvLoadLoss.RowHeadersVisible = false;
            dgvLoadLoss.RowHeadersWidth = 82;
            dataGridViewCellStyle96.ForeColor = Color.Black;
            dataGridViewCellStyle96.SelectionBackColor = Color.White;
            dataGridViewCellStyle96.SelectionForeColor = Color.Black;
            dgvLoadLoss.RowsDefaultCellStyle = dataGridViewCellStyle96;
            dgvLoadLoss.RowTemplate.Height = 22;
            dgvLoadLoss.ScrollBars = ScrollBars.None;
            dgvLoadLoss.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvLoadLoss.Size = new Size(521, 44);
            dgvLoadLoss.TabIndex = 58;
            dgvLoadLoss.CellEndEdit += dgvLoadLoss_CellEndEdit;
            dgvLoadLoss.CellValueChanged += dgvLoadLoss_CellValueChanged;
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
            // Column4
            // 
            Column4.HeaderText = "Column4";
            Column4.MinimumWidth = 10;
            Column4.Name = "Column4";
            Column4.Visible = false;
            Column4.Width = 200;
            // 
            // Column5
            // 
            Column5.HeaderText = "Column5";
            Column5.MinimumWidth = 10;
            Column5.Name = "Column5";
            Column5.Visible = false;
            Column5.Width = 200;
            // 
            // Column6
            // 
            Column6.HeaderText = "Column6";
            Column6.MinimumWidth = 10;
            Column6.Name = "Column6";
            Column6.Visible = false;
            Column6.Width = 200;
            // 
            // Column7
            // 
            Column7.HeaderText = "Column7";
            Column7.MinimumWidth = 10;
            Column7.Name = "Column7";
            Column7.Visible = false;
            Column7.Width = 200;
            // 
            // Column8
            // 
            Column8.HeaderText = "Column8";
            Column8.MinimumWidth = 10;
            Column8.Name = "Column8";
            Column8.Visible = false;
            Column8.Width = 200;
            // 
            // Column9
            // 
            Column9.HeaderText = "Column9";
            Column9.MinimumWidth = 10;
            Column9.Name = "Column9";
            Column9.Visible = false;
            Column9.Width = 200;
            // 
            // Column10
            // 
            Column10.HeaderText = "Column10";
            Column10.MinimumWidth = 10;
            Column10.Name = "Column10";
            Column10.Visible = false;
            Column10.Width = 200;
            // 
            // label123
            // 
            label123.AutoSize = true;
            label123.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            label123.ForeColor = Color.Black;
            label123.Location = new Point(331, 19);
            label123.Margin = new Padding(2, 0, 2, 0);
            label123.Name = "label123";
            label123.Size = new Size(51, 15);
            label123.TabIndex = 43;
            label123.Tag = "fixed-font";
            label123.Text = "Volt [V]";
            label123.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label122
            // 
            label122.AutoSize = true;
            label122.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            label122.ForeColor = Color.Black;
            label122.Location = new Point(176, 19);
            label122.Margin = new Padding(2, 0, 2, 0);
            label122.Name = "label122";
            label122.Size = new Size(86, 15);
            label122.TabIndex = 43;
            label122.Tag = "fixed-font";
            label122.Text = "Rating [KVA]";
            label122.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label58
            // 
            label58.AutoSize = true;
            label58.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            label58.ForeColor = Color.Black;
            label58.Location = new Point(63, 22);
            label58.Margin = new Padding(2, 0, 2, 0);
            label58.Name = "label58";
            label58.Size = new Size(57, 15);
            label58.TabIndex = 43;
            label58.Tag = "fixed-font";
            label58.Text = "Tap No.";
            label58.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label59
            // 
            label59.BorderStyle = BorderStyle.FixedSingle;
            label59.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label59.Location = new Point(507, 69);
            label59.Margin = new Padding(2, 0, 2, 0);
            label59.Name = "label59";
            label59.Size = new Size(60, 17);
            label59.TabIndex = 51;
            label59.Text = "W Amb";
            // 
            // label60
            // 
            label60.BorderStyle = BorderStyle.FixedSingle;
            label60.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label60.Location = new Point(449, 69);
            label60.Margin = new Padding(2, 0, 2, 0);
            label60.Name = "label60";
            label60.Size = new Size(60, 17);
            label60.TabIndex = 50;
            label60.Text = "W3";
            label60.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label61
            // 
            label61.AutoSize = true;
            label61.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            label61.ForeColor = Color.Black;
            label61.Location = new Point(532, 19);
            label61.Margin = new Padding(2, 0, 2, 0);
            label61.Name = "label61";
            label61.Size = new Size(34, 15);
            label61.TabIndex = 49;
            label61.Text = "CTR";
            // 
            // lbl100
            // 
            lbl100.BorderStyle = BorderStyle.FixedSingle;
            lbl100.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl100.Location = new Point(3, 107);
            lbl100.Margin = new Padding(2, 0, 2, 0);
            lbl100.Name = "lbl100";
            lbl100.Size = new Size(44, 22);
            lbl100.TabIndex = 44;
            lbl100.Text = "100%";
            lbl100.TextAlign = ContentAlignment.MiddleCenter;
            lbl100.Click += lbl100_Click;
            // 
            // lbl50
            // 
            lbl50.BorderStyle = BorderStyle.FixedSingle;
            lbl50.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl50.Location = new Point(3, 85);
            lbl50.Margin = new Padding(2, 0, 2, 0);
            lbl50.Name = "lbl50";
            lbl50.Size = new Size(43, 22);
            lbl50.TabIndex = 44;
            lbl50.Text = "50%";
            lbl50.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label97
            // 
            label97.BorderStyle = BorderStyle.FixedSingle;
            label97.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label97.Location = new Point(3, 43);
            label97.Margin = new Padding(2, 0, 2, 0);
            label97.Name = "label97";
            label97.Size = new Size(43, 43);
            label97.TabIndex = 44;
            label97.Text = "Total \r\nLoss \r\nAt";
            label97.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label65
            // 
            label65.BorderStyle = BorderStyle.FixedSingle;
            label65.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label65.Location = new Point(45, 43);
            label65.Margin = new Padding(2, 0, 2, 0);
            label65.Name = "label65";
            label65.Size = new Size(50, 43);
            label65.TabIndex = 44;
            label65.Text = "Temp.\r\n  (°C)";
            // 
            // label63
            // 
            label63.AutoSize = true;
            label63.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            label63.ForeColor = Color.Black;
            label63.Location = new Point(438, 19);
            label63.Margin = new Padding(2, 0, 2, 0);
            label63.Name = "label63";
            label63.Size = new Size(34, 15);
            label63.TabIndex = 44;
            label63.Tag = "fixed-font";
            label63.Text = "PTR";
            label63.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtLoadLossctr
            // 
            txtLoadLossctr.Location = new Point(572, 16);
            txtLoadLossctr.Margin = new Padding(2, 1, 2, 1);
            txtLoadLossctr.Name = "txtLoadLossctr";
            txtLoadLossctr.Size = new Size(64, 23);
            txtLoadLossctr.TabIndex = 48;
            txtLoadLossctr.Tag = "fixed-font";
            txtLoadLossctr.TextAlign = HorizontalAlignment.Center;
            // 
            // label64
            // 
            label64.BorderStyle = BorderStyle.FixedSingle;
            label64.Controls.Add(label66);
            label64.Controls.Add(label67);
            label64.Controls.Add(txtLoadLossFreq);
            label64.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label64.Location = new Point(93, 43);
            label64.Margin = new Padding(2, 0, 2, 0);
            label64.Name = "label64";
            label64.Size = new Size(474, 27);
            label64.TabIndex = 45;
            label64.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label66
            // 
            label66.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label66.Location = new Point(50, 4);
            label66.Margin = new Padding(2, 0, 2, 0);
            label66.Name = "label66";
            label66.Size = new Size(52, 18);
            label66.TabIndex = 1;
            label66.Tag = "fixed-font";
            label66.Text = "Load Loss @100 % Rated Voltage";
            label66.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label67
            // 
            label67.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label67.ForeColor = Color.Black;
            label67.Location = new Point(285, 3);
            label67.Margin = new Padding(2, 0, 2, 0);
            label67.Name = "label67";
            label67.Size = new Size(85, 18);
            label67.TabIndex = 1;
            label67.Tag = "fixed-font";
            label67.Text = "Frequency [Hz]";
            label67.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtLoadLossFreq
            // 
            txtLoadLossFreq.Font = new Font("Segoe UI", 9F);
            txtLoadLossFreq.Location = new Point(369, 2);
            txtLoadLossFreq.Margin = new Padding(2, 1, 2, 1);
            txtLoadLossFreq.Name = "txtLoadLossFreq";
            txtLoadLossFreq.Size = new Size(64, 23);
            txtLoadLossFreq.TabIndex = 31;
            txtLoadLossFreq.Tag = "fixed-font";
            txtLoadLossFreq.TextAlign = HorizontalAlignment.Center;
            // 
            // label68
            // 
            label68.BorderStyle = BorderStyle.FixedSingle;
            label68.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label68.Location = new Point(389, 69);
            label68.Margin = new Padding(2, 0, 2, 0);
            label68.Name = "label68";
            label68.Size = new Size(60, 17);
            label68.TabIndex = 41;
            label68.Text = "W2";
            label68.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label91
            // 
            label91.BorderStyle = BorderStyle.FixedSingle;
            label91.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label91.Location = new Point(330, 69);
            label91.Margin = new Padding(2, 0, 2, 0);
            label91.Name = "label91";
            label91.Size = new Size(60, 17);
            label91.TabIndex = 40;
            label91.Text = "W1";
            label91.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label93
            // 
            label93.BorderStyle = BorderStyle.FixedSingle;
            label93.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label93.Location = new Point(272, 69);
            label93.Margin = new Padding(2, 0, 2, 0);
            label93.Name = "label93";
            label93.Size = new Size(60, 17);
            label93.TabIndex = 38;
            label93.Text = "I3";
            label93.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label94
            // 
            label94.BorderStyle = BorderStyle.FixedSingle;
            label94.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label94.Location = new Point(213, 69);
            label94.Margin = new Padding(2, 0, 2, 0);
            label94.Name = "label94";
            label94.Size = new Size(60, 17);
            label94.TabIndex = 37;
            label94.Text = "I2";
            label94.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label95
            // 
            label95.BorderStyle = BorderStyle.FixedSingle;
            label95.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label95.Location = new Point(153, 69);
            label95.Margin = new Padding(2, 0, 2, 0);
            label95.Name = "label95";
            label95.Size = new Size(60, 17);
            label95.TabIndex = 36;
            label95.Text = "I1";
            label95.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label96
            // 
            label96.BorderStyle = BorderStyle.FixedSingle;
            label96.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label96.Location = new Point(94, 69);
            label96.Margin = new Padding(2, 0, 2, 0);
            label96.Name = "label96";
            label96.Size = new Size(60, 17);
            label96.TabIndex = 42;
            label96.Text = "V";
            label96.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // TxtVoltage
            // 
            TxtVoltage.BorderStyle = BorderStyle.FixedSingle;
            TxtVoltage.Font = new Font("Segoe UI", 9F);
            TxtVoltage.Location = new Point(386, 16);
            TxtVoltage.Margin = new Padding(2, 1, 2, 1);
            TxtVoltage.Name = "TxtVoltage";
            TxtVoltage.Size = new Size(47, 23);
            TxtVoltage.TabIndex = 31;
            TxtVoltage.Tag = "fixed-font";
            TxtVoltage.TextAlign = HorizontalAlignment.Center;
            // 
            // TxtRating
            // 
            TxtRating.BorderStyle = BorderStyle.FixedSingle;
            TxtRating.Font = new Font("Segoe UI", 9F);
            TxtRating.Location = new Point(267, 16);
            TxtRating.Margin = new Padding(2, 1, 2, 1);
            TxtRating.Name = "TxtRating";
            TxtRating.Size = new Size(62, 23);
            TxtRating.TabIndex = 31;
            TxtRating.Tag = "fixed-font";
            TxtRating.TextAlign = HorizontalAlignment.Center;
            // 
            // txtLoadLossTap
            // 
            txtLoadLossTap.BorderStyle = BorderStyle.FixedSingle;
            txtLoadLossTap.Font = new Font("Segoe UI", 9F);
            txtLoadLossTap.Location = new Point(124, 17);
            txtLoadLossTap.Margin = new Padding(2, 1, 2, 1);
            txtLoadLossTap.Name = "txtLoadLossTap";
            txtLoadLossTap.Size = new Size(48, 23);
            txtLoadLossTap.TabIndex = 31;
            txtLoadLossTap.Tag = "fixed-font";
            txtLoadLossTap.TextAlign = HorizontalAlignment.Center;
            // 
            // txtLoadLossptr
            // 
            txtLoadLossptr.Font = new Font("Segoe UI", 9F);
            txtLoadLossptr.Location = new Point(477, 16);
            txtLoadLossptr.Margin = new Padding(2, 1, 2, 1);
            txtLoadLossptr.Name = "txtLoadLossptr";
            txtLoadLossptr.Size = new Size(54, 23);
            txtLoadLossptr.TabIndex = 47;
            txtLoadLossptr.Tag = "fixed-font";
            txtLoadLossptr.TextAlign = HorizontalAlignment.Center;
            // 
            // label62
            // 
            label62.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label62.Location = new Point(5, -1);
            label62.Margin = new Padding(2, 0, 2, 0);
            label62.Name = "label62";
            label62.Size = new Size(147, 21);
            label62.TabIndex = 31;
            label62.Text = "Load Loss Test";
            // 
            // panel8
            // 
            panel8.Controls.Add(label75);
            panel8.Controls.Add(label72);
            panel8.Controls.Add(label74);
            panel8.Controls.Add(label71);
            panel8.Controls.Add(label78);
            panel8.Controls.Add(label37);
            panel8.Controls.Add(label77);
            panel8.Controls.Add(label36);
            panel8.Controls.Add(lblLVCurr);
            panel8.Controls.Add(lblHVCurr);
            panel8.Controls.Add(lblLVVolt);
            panel8.Controls.Add(lblLV);
            panel8.Controls.Add(lblHV);
            panel8.Controls.Add(TxtLV);
            panel8.Controls.Add(TxtHV);
            panel8.Controls.Add(label73);
            panel8.Controls.Add(lblHVVolt);
            panel8.Location = new Point(4, 470);
            panel8.Margin = new Padding(2, 1, 2, 1);
            panel8.Name = "panel8";
            panel8.Size = new Size(637, 138);
            panel8.TabIndex = 36;
            // 
            // label75
            // 
            label75.AutoSize = true;
            label75.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            label75.Location = new Point(591, 22);
            label75.Margin = new Padding(2, 0, 2, 0);
            label75.Name = "label75";
            label75.Size = new Size(27, 15);
            label75.TabIndex = 58;
            label75.Text = "mA";
            // 
            // label72
            // 
            label72.AutoSize = true;
            label72.Location = new Point(551, 22);
            label72.Margin = new Padding(2, 0, 2, 0);
            label72.Name = "label72";
            label72.Size = new Size(12, 15);
            label72.TabIndex = 58;
            label72.Text = "-";
            // 
            // label74
            // 
            label74.AutoSize = true;
            label74.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            label74.Location = new Point(591, 4);
            label74.Margin = new Padding(2, 0, 2, 0);
            label74.Name = "label74";
            label74.Size = new Size(22, 15);
            label74.TabIndex = 57;
            label74.Text = "kV";
            // 
            // label71
            // 
            label71.AutoSize = true;
            label71.Location = new Point(551, 4);
            label71.Margin = new Padding(2, 0, 2, 0);
            label71.Name = "label71";
            label71.Size = new Size(12, 15);
            label71.TabIndex = 57;
            label71.Text = "-";
            // 
            // label78
            // 
            label78.AutoSize = true;
            label78.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            label78.Location = new Point(591, 88);
            label78.Margin = new Padding(2, 0, 2, 0);
            label78.Name = "label78";
            label78.Size = new Size(27, 15);
            label78.TabIndex = 0;
            label78.Text = "mA";
            // 
            // label37
            // 
            label37.AutoSize = true;
            label37.Location = new Point(551, 87);
            label37.Margin = new Padding(2, 0, 2, 0);
            label37.Name = "label37";
            label37.Size = new Size(12, 15);
            label37.TabIndex = 0;
            label37.Text = "-";
            // 
            // label77
            // 
            label77.AutoSize = true;
            label77.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            label77.Location = new Point(591, 72);
            label77.Margin = new Padding(2, 0, 2, 0);
            label77.Name = "label77";
            label77.Size = new Size(22, 15);
            label77.TabIndex = 56;
            label77.Text = "kV";
            // 
            // label36
            // 
            label36.AutoSize = true;
            label36.Location = new Point(551, 72);
            label36.Margin = new Padding(2, 0, 2, 0);
            label36.Name = "label36";
            label36.Size = new Size(12, 15);
            label36.TabIndex = 56;
            label36.Text = "-";
            // 
            // lblLVCurr
            // 
            lblLVCurr.AutoSize = true;
            lblLVCurr.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblLVCurr.Location = new Point(416, 87);
            lblLVCurr.Margin = new Padding(2, 0, 2, 0);
            lblLVCurr.Name = "lblLVCurr";
            lblLVCurr.Size = new Size(121, 15);
            lblLVCurr.TabIndex = 55;
            lblLVCurr.Text = "Leakage Current :";
            // 
            // lblHVCurr
            // 
            lblHVCurr.AutoSize = true;
            lblHVCurr.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblHVCurr.Location = new Point(416, 22);
            lblHVCurr.Margin = new Padding(2, 0, 2, 0);
            lblHVCurr.Name = "lblHVCurr";
            lblHVCurr.Size = new Size(121, 15);
            lblHVCurr.TabIndex = 55;
            lblHVCurr.Text = "Leakage Current :";
            // 
            // lblLVVolt
            // 
            lblLVVolt.AutoSize = true;
            lblLVVolt.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblLVVolt.Location = new Point(422, 71);
            lblLVVolt.Margin = new Padding(2, 0, 2, 0);
            lblLVVolt.Name = "lblLVVolt";
            lblLVVolt.Size = new Size(115, 15);
            lblLVVolt.TabIndex = 55;
            lblLVVolt.Text = "Applied Voltage :";
            // 
            // lblLV
            // 
            lblLV.AutoSize = true;
            lblLV.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblLV.Location = new Point(20, 82);
            lblLV.Margin = new Padding(2, 0, 2, 0);
            lblLV.Name = "lblLV";
            lblLV.Size = new Size(131, 15);
            lblLV.TabIndex = 55;
            lblLV.Text = "Voltage Applied: LV";
            // 
            // lblHV
            // 
            lblHV.AutoSize = true;
            lblHV.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblHV.Location = new Point(20, 22);
            lblHV.Margin = new Padding(2, 0, 2, 0);
            lblHV.Name = "lblHV";
            lblHV.Size = new Size(133, 15);
            lblHV.TabIndex = 55;
            lblHV.Text = "Voltage Applied: HV";
            // 
            // TxtLV
            // 
            TxtLV.BorderStyle = BorderStyle.FixedSingle;
            TxtLV.Location = new Point(10, 104);
            TxtLV.Margin = new Padding(2, 1, 2, 1);
            TxtLV.Name = "TxtLV";
            TxtLV.Size = new Size(541, 32);
            TxtLV.TabIndex = 54;
            TxtLV.Text = "";
            // 
            // TxtHV
            // 
            TxtHV.BorderStyle = BorderStyle.FixedSingle;
            TxtHV.Location = new Point(12, 39);
            TxtHV.Margin = new Padding(2, 1, 2, 1);
            TxtHV.Name = "TxtHV";
            TxtHV.Size = new Size(541, 32);
            TxtHV.TabIndex = 54;
            TxtHV.Text = "";
            // 
            // label73
            // 
            label73.AutoSize = true;
            label73.Font = new Font("Arial Black", 10F, FontStyle.Bold);
            label73.Location = new Point(6, 2);
            label73.Margin = new Padding(2, 0, 2, 0);
            label73.Name = "label73";
            label73.Size = new Size(235, 19);
            label73.TabIndex = 31;
            label73.Text = "High Voltage Seperate Source";
            // 
            // lblHVVolt
            // 
            lblHVVolt.AutoSize = true;
            lblHVVolt.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblHVVolt.Location = new Point(422, 4);
            lblHVVolt.Margin = new Padding(2, 0, 2, 0);
            lblHVVolt.Name = "lblHVVolt";
            lblHVVolt.Size = new Size(115, 15);
            lblHVVolt.TabIndex = 55;
            lblHVVolt.Text = "Applied Voltage :";
            // 
            // panel7
            // 
            panel7.Controls.Add(txtInducedVoltage);
            panel7.Controls.Add(label69);
            panel7.Controls.Add(label70);
            panel7.Controls.Add(txtinducedctr);
            panel7.Controls.Add(txtinducedptr);
            panel7.Controls.Add(label76);
            panel7.Controls.Add(lblA3);
            panel7.Controls.Add(lblA2);
            panel7.Controls.Add(lblA1);
            panel7.Controls.Add(lbl_iov_curr3);
            panel7.Controls.Add(lbl_iov_curr2);
            panel7.Controls.Add(lbl_iov_curr1);
            panel7.Location = new Point(4, 390);
            panel7.Margin = new Padding(2, 1, 2, 1);
            panel7.Name = "panel7";
            panel7.Size = new Size(637, 76);
            panel7.TabIndex = 36;
            // 
            // txtInducedVoltage
            // 
            txtInducedVoltage.BorderStyle = BorderStyle.FixedSingle;
            txtInducedVoltage.Location = new Point(12, 40);
            txtInducedVoltage.Margin = new Padding(2, 1, 2, 1);
            txtInducedVoltage.Name = "txtInducedVoltage";
            txtInducedVoltage.Size = new Size(541, 32);
            txtInducedVoltage.TabIndex = 54;
            txtInducedVoltage.Text = "";
            // 
            // label69
            // 
            label69.AutoSize = true;
            label69.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            label69.ForeColor = Color.Black;
            label69.Location = new Point(491, 19);
            label69.Margin = new Padding(2, 0, 2, 0);
            label69.Name = "label69";
            label69.Size = new Size(34, 15);
            label69.TabIndex = 53;
            label69.Tag = "fixed-font";
            label69.Text = "CTR";
            label69.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label70
            // 
            label70.AutoSize = true;
            label70.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            label70.ForeColor = Color.Black;
            label70.Location = new Point(374, 19);
            label70.Margin = new Padding(2, 0, 2, 0);
            label70.Name = "label70";
            label70.Size = new Size(34, 15);
            label70.TabIndex = 50;
            label70.Tag = "fixed-font";
            label70.Text = "PTR";
            label70.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtinducedctr
            // 
            txtinducedctr.Font = new Font("Segoe UI", 9F);
            txtinducedctr.Location = new Point(531, 16);
            txtinducedctr.Margin = new Padding(2, 1, 2, 1);
            txtinducedctr.Name = "txtinducedctr";
            txtinducedctr.Size = new Size(64, 23);
            txtinducedctr.TabIndex = 52;
            txtinducedctr.Tag = "fixed-font";
            txtinducedctr.TextAlign = HorizontalAlignment.Center;
            // 
            // txtinducedptr
            // 
            txtinducedptr.AcceptsReturn = true;
            txtinducedptr.Font = new Font("Segoe UI", 9F);
            txtinducedptr.Location = new Point(415, 16);
            txtinducedptr.Margin = new Padding(2, 1, 2, 1);
            txtinducedptr.Name = "txtinducedptr";
            txtinducedptr.Size = new Size(64, 23);
            txtinducedptr.TabIndex = 51;
            txtinducedptr.Tag = "fixed-font";
            txtinducedptr.TextAlign = HorizontalAlignment.Center;
            // 
            // label76
            // 
            label76.Font = new Font("Arial Black", 10F, FontStyle.Bold);
            label76.Location = new Point(6, 0);
            label76.Margin = new Padding(2, 0, 2, 0);
            label76.Name = "label76";
            label76.Size = new Size(181, 18);
            label76.TabIndex = 31;
            label76.Text = "Induced Over Voltage Test";
            // 
            // lblA3
            // 
            lblA3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblA3.ForeColor = Color.Black;
            lblA3.Location = new Point(275, 22);
            lblA3.Margin = new Padding(2, 0, 2, 0);
            lblA3.Name = "lblA3";
            lblA3.Size = new Size(39, 15);
            lblA3.TabIndex = 55;
            lblA3.Tag = "fixed-font";
            lblA3.Text = "A3 = ";
            lblA3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblA2
            // 
            lblA2.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblA2.ForeColor = Color.Black;
            lblA2.Location = new Point(182, 22);
            lblA2.Margin = new Padding(2, 0, 2, 0);
            lblA2.Name = "lblA2";
            lblA2.Size = new Size(39, 15);
            lblA2.TabIndex = 55;
            lblA2.Tag = "fixed-font";
            lblA2.Text = "A2 = ";
            lblA2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblA1
            // 
            lblA1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblA1.ForeColor = Color.Black;
            lblA1.Location = new Point(85, 22);
            lblA1.Margin = new Padding(2, 0, 2, 0);
            lblA1.Name = "lblA1";
            lblA1.Size = new Size(39, 15);
            lblA1.TabIndex = 55;
            lblA1.Tag = "fixed-font";
            lblA1.Text = "A1 = ";
            lblA1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_iov_curr3
            // 
            lbl_iov_curr3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lbl_iov_curr3.Location = new Point(313, 22);
            lbl_iov_curr3.Margin = new Padding(2, 0, 2, 0);
            lbl_iov_curr3.Name = "lbl_iov_curr3";
            lbl_iov_curr3.Size = new Size(50, 15);
            lbl_iov_curr3.TabIndex = 55;
            lbl_iov_curr3.Tag = "fixed-font";
            lbl_iov_curr3.Text = "2";
            lbl_iov_curr3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_iov_curr2
            // 
            lbl_iov_curr2.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lbl_iov_curr2.Location = new Point(219, 22);
            lbl_iov_curr2.Margin = new Padding(2, 0, 2, 0);
            lbl_iov_curr2.Name = "lbl_iov_curr2";
            lbl_iov_curr2.Size = new Size(50, 15);
            lbl_iov_curr2.TabIndex = 55;
            lbl_iov_curr2.Tag = "fixed-font";
            lbl_iov_curr2.Text = "2";
            lbl_iov_curr2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_iov_curr1
            // 
            lbl_iov_curr1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lbl_iov_curr1.ForeColor = Color.Black;
            lbl_iov_curr1.Location = new Point(122, 22);
            lbl_iov_curr1.Margin = new Padding(2, 0, 2, 0);
            lbl_iov_curr1.Name = "lbl_iov_curr1";
            lbl_iov_curr1.Size = new Size(50, 15);
            lbl_iov_curr1.TabIndex = 55;
            lbl_iov_curr1.Tag = "fixed-font";
            lbl_iov_curr1.Text = "2";
            lbl_iov_curr1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label120
            // 
            label120.AutoSize = true;
            label120.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label120.Location = new Point(495, 10);
            label120.Margin = new Padding(2, 0, 2, 0);
            label120.Name = "label120";
            label120.Size = new Size(49, 15);
            label120.TabIndex = 49;
            label120.Text = "Sr. No. :";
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
            pnlHvTestParameters.Location = new Point(62, 82);
            pnlHvTestParameters.Margin = new Padding(2, 1, 2, 1);
            pnlHvTestParameters.Name = "pnlHvTestParameters";
            pnlHvTestParameters.Size = new Size(475, 347);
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
            groupBox4.Location = new Point(7, 253);
            groupBox4.Margin = new Padding(2, 1, 2, 1);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(2, 1, 2, 1);
            groupBox4.Size = new Size(430, 46);
            groupBox4.TabIndex = 4;
            groupBox4.TabStop = false;
            groupBox4.Text = "Seperate Source Test";
            // 
            // label113
            // 
            label113.AutoSize = true;
            label113.Location = new Point(299, 24);
            label113.Margin = new Padding(2, 0, 2, 0);
            label113.Name = "label113";
            label113.Size = new Size(45, 15);
            label113.TabIndex = 0;
            label113.Text = "Lv (Kv)";
            // 
            // label112
            // 
            label112.AutoSize = true;
            label112.Location = new Point(179, 24);
            label112.Margin = new Padding(2, 0, 2, 0);
            label112.Name = "label112";
            label112.Size = new Size(49, 15);
            label112.TabIndex = 0;
            label112.Text = "Hv (Kv)";
            // 
            // label111
            // 
            label111.AutoSize = true;
            label111.Location = new Point(5, 24);
            label111.Margin = new Padding(2, 0, 2, 0);
            label111.Name = "label111";
            label111.Size = new Size(69, 15);
            label111.TabIndex = 0;
            label111.Text = "Time (Sec.)";
            // 
            // cmbTimeSourceTest
            // 
            cmbTimeSourceTest.FormattingEnabled = true;
            cmbTimeSourceTest.Location = new Point(87, 22);
            cmbTimeSourceTest.Margin = new Padding(2, 1, 2, 1);
            cmbTimeSourceTest.Name = "cmbTimeSourceTest";
            cmbTimeSourceTest.Size = new Size(77, 23);
            cmbTimeSourceTest.TabIndex = 2;
            // 
            // txtSourcelv
            // 
            txtSourcelv.Location = new Point(353, 22);
            txtSourcelv.Margin = new Padding(2, 1, 2, 1);
            txtSourcelv.Name = "txtSourcelv";
            txtSourcelv.Size = new Size(59, 23);
            txtSourcelv.TabIndex = 1;
            // 
            // txtSourcehv
            // 
            txtSourcehv.Location = new Point(233, 22);
            txtSourcehv.Margin = new Padding(2, 1, 2, 1);
            txtSourcehv.Name = "txtSourcehv";
            txtSourcehv.Size = new Size(59, 23);
            txtSourcehv.TabIndex = 1;
            // 
            // btnShifttoLv
            // 
            btnShifttoLv.AutoSize = false;
            btnShifttoLv.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnShifttoLv.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnShifttoLv.Depth = 0;
            btnShifttoLv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnShifttoLv.ForeColor = Color.White;
            btnShifttoLv.HighEmphasis = true;
            btnShifttoLv.Icon = null;
            btnShifttoLv.Location = new Point(64, 310);
            btnShifttoLv.Margin = new Padding(3, 2, 3, 2);
            btnShifttoLv.MouseState = MaterialSkin.MouseState.HOVER;
            btnShifttoLv.Name = "btnShifttoLv";
            btnShifttoLv.NoAccentTextColor = Color.Empty;
            btnShifttoLv.Size = new Size(106, 26);
            btnShifttoLv.TabIndex = 3;
            btnShifttoLv.Text = "Shift To LV";
            btnShifttoLv.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnShifttoLv.UseAccentColor = false;
            btnShifttoLv.Click += btnShifttoLv_Click;
            // 
            // BtnOtherDetails
            // 
            BtnOtherDetails.AutoSize = false;
            BtnOtherDetails.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BtnOtherDetails.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            BtnOtherDetails.Depth = 0;
            BtnOtherDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BtnOtherDetails.ForeColor = Color.White;
            BtnOtherDetails.HighEmphasis = true;
            BtnOtherDetails.Icon = null;
            BtnOtherDetails.Location = new Point(268, 310);
            BtnOtherDetails.Margin = new Padding(3, 2, 3, 2);
            BtnOtherDetails.MouseState = MaterialSkin.MouseState.HOVER;
            BtnOtherDetails.Name = "BtnOtherDetails";
            BtnOtherDetails.NoAccentTextColor = Color.Empty;
            BtnOtherDetails.Size = new Size(130, 26);
            BtnOtherDetails.TabIndex = 3;
            BtnOtherDetails.Text = "Other Details";
            BtnOtherDetails.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            BtnOtherDetails.UseAccentColor = false;
            BtnOtherDetails.Click += BtnOtherDetails_Click;
            // 
            // btnOKhv
            // 
            btnOKhv.AutoSize = false;
            btnOKhv.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnOKhv.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnOKhv.Depth = 0;
            btnOKhv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnOKhv.ForeColor = Color.White;
            btnOKhv.HighEmphasis = true;
            btnOKhv.Icon = null;
            btnOKhv.Location = new Point(188, 310);
            btnOKhv.Margin = new Padding(3, 2, 3, 2);
            btnOKhv.MouseState = MaterialSkin.MouseState.HOVER;
            btnOKhv.Name = "btnOKhv";
            btnOKhv.NoAccentTextColor = Color.Empty;
            btnOKhv.Size = new Size(64, 26);
            btnOKhv.TabIndex = 3;
            btnOKhv.Text = "OK";
            btnOKhv.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnOKhv.UseAccentColor = false;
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
            groupBox1.Location = new Point(7, 173);
            groupBox1.Margin = new Padding(2, 1, 2, 1);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2, 1, 2, 1);
            groupBox1.Size = new Size(430, 74);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Induced Over Voltage Test";
            // 
            // chkctptInduced
            // 
            chkctptInduced.AutoSize = true;
            chkctptInduced.Location = new Point(248, 22);
            chkctptInduced.Margin = new Padding(2, 1, 2, 1);
            chkctptInduced.Name = "chkctptInduced";
            chkctptInduced.Size = new Size(15, 14);
            chkctptInduced.TabIndex = 3;
            chkctptInduced.CheckedChanged += chkctptInduced_CheckedChanged;
            // 
            // label83
            // 
            label83.AutoSize = true;
            label83.Location = new Point(11, 22);
            label83.Margin = new Padding(2, 0, 2, 0);
            label83.Name = "label83";
            label83.Size = new Size(61, 15);
            label83.TabIndex = 0;
            label83.Text = "Freq. (Hz)";
            // 
            // label102
            // 
            label102.AutoSize = true;
            label102.Location = new Point(11, 46);
            label102.Margin = new Padding(2, 0, 2, 0);
            label102.Name = "label102";
            label102.Size = new Size(69, 15);
            label102.TabIndex = 0;
            label102.Text = "Time (Sec.)";
            // 
            // cmbptRatioInduced
            // 
            cmbptRatioInduced.FormattingEnabled = true;
            cmbptRatioInduced.Location = new Point(339, 44);
            cmbptRatioInduced.Margin = new Padding(2, 1, 2, 1);
            cmbptRatioInduced.Name = "cmbptRatioInduced";
            cmbptRatioInduced.Size = new Size(77, 23);
            cmbptRatioInduced.TabIndex = 2;
            // 
            // label81
            // 
            label81.AutoSize = true;
            label81.Location = new Point(270, 21);
            label81.Margin = new Padding(2, 0, 2, 0);
            label81.Name = "label81";
            label81.Size = new Size(53, 15);
            label81.TabIndex = 0;
            label81.Text = "CT Ratio";
            // 
            // txtInducedFreq
            // 
            txtInducedFreq.Location = new Point(97, 22);
            txtInducedFreq.Margin = new Padding(2, 1, 2, 1);
            txtInducedFreq.Name = "txtInducedFreq";
            txtInducedFreq.Size = new Size(77, 23);
            txtInducedFreq.TabIndex = 1;
            txtInducedFreq.TextChanged += txtInducedFreq_TextChanged;
            // 
            // txtInducedTime
            // 
            txtInducedTime.Location = new Point(97, 46);
            txtInducedTime.Margin = new Padding(2, 1, 2, 1);
            txtInducedTime.Name = "txtInducedTime";
            txtInducedTime.Size = new Size(77, 23);
            txtInducedTime.TabIndex = 1;
            // 
            // cmbctRatioInduced
            // 
            cmbctRatioInduced.FormattingEnabled = true;
            cmbctRatioInduced.Location = new Point(339, 21);
            cmbctRatioInduced.Margin = new Padding(2, 1, 2, 1);
            cmbctRatioInduced.Name = "cmbctRatioInduced";
            cmbctRatioInduced.Size = new Size(77, 23);
            cmbctRatioInduced.TabIndex = 2;
            // 
            // label82
            // 
            label82.AutoSize = true;
            label82.Location = new Point(270, 42);
            label82.Margin = new Padding(2, 0, 2, 0);
            label82.Name = "label82";
            label82.Size = new Size(53, 15);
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
            groupBox2.Location = new Point(7, 103);
            groupBox2.Margin = new Padding(2, 1, 2, 1);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(2, 1, 2, 1);
            groupBox2.Size = new Size(430, 63);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Load Loss Test";
            // 
            // chkctptLoadLoss
            // 
            chkctptLoadLoss.AutoSize = true;
            chkctptLoadLoss.Location = new Point(245, 15);
            chkctptLoadLoss.Margin = new Padding(2, 1, 2, 1);
            chkctptLoadLoss.Name = "chkctptLoadLoss";
            chkctptLoadLoss.Size = new Size(15, 14);
            chkctptLoadLoss.TabIndex = 3;
            chkctptLoadLoss.CheckedChanged += chkctptLoadLoss_CheckedChanged;
            // 
            // label103
            // 
            label103.AutoSize = true;
            label103.Location = new Point(5, 32);
            label103.Margin = new Padding(2, 0, 2, 0);
            label103.Name = "label103";
            label103.Size = new Size(114, 15);
            label103.TabIndex = 3;
            label103.Text = "Guar. Load Loss (W)";
            // 
            // cmbptRatioLoadLoss
            // 
            cmbptRatioLoadLoss.FormattingEnabled = true;
            cmbptRatioLoadLoss.Location = new Point(336, 37);
            cmbptRatioLoadLoss.Margin = new Padding(2, 1, 2, 1);
            cmbptRatioLoadLoss.Name = "cmbptRatioLoadLoss";
            cmbptRatioLoadLoss.Size = new Size(77, 23);
            cmbptRatioLoadLoss.TabIndex = 2;
            // 
            // cmbctRatioLoadLoss
            // 
            cmbctRatioLoadLoss.FormattingEnabled = true;
            cmbctRatioLoadLoss.Location = new Point(336, 14);
            cmbctRatioLoadLoss.Margin = new Padding(2, 1, 2, 1);
            cmbctRatioLoadLoss.Name = "cmbctRatioLoadLoss";
            cmbctRatioLoadLoss.Size = new Size(77, 23);
            cmbctRatioLoadLoss.TabIndex = 2;
            // 
            // txtLoadLossGuar
            // 
            txtLoadLossGuar.Location = new Point(158, 32);
            txtLoadLossGuar.Margin = new Padding(2, 1, 2, 1);
            txtLoadLossGuar.Name = "txtLoadLossGuar";
            txtLoadLossGuar.Size = new Size(77, 23);
            txtLoadLossGuar.TabIndex = 1;
            // 
            // label105
            // 
            label105.AutoSize = true;
            label105.Location = new Point(267, 35);
            label105.Margin = new Padding(2, 0, 2, 0);
            label105.Name = "label105";
            label105.Size = new Size(53, 15);
            label105.TabIndex = 0;
            label105.Text = "PT Ratio";
            // 
            // label104
            // 
            label104.AutoSize = true;
            label104.Location = new Point(267, 14);
            label104.Margin = new Padding(2, 0, 2, 0);
            label104.Name = "label104";
            label104.Size = new Size(53, 15);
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
            groupBox3.Location = new Point(7, 30);
            groupBox3.Margin = new Padding(2, 1, 2, 1);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(2, 1, 2, 1);
            groupBox3.Size = new Size(430, 68);
            groupBox3.TabIndex = 1;
            groupBox3.TabStop = false;
            groupBox3.Text = "No Load Loss Test";
            // 
            // chkctpt
            // 
            chkctpt.AutoSize = true;
            chkctpt.Location = new Point(245, 23);
            chkctpt.Margin = new Padding(2, 1, 2, 1);
            chkctpt.Name = "chkctpt";
            chkctpt.Size = new Size(15, 14);
            chkctpt.TabIndex = 3;
            chkctpt.CheckedChanged += chkctpt_CheckedChanged;
            // 
            // cmbptRatio
            // 
            cmbptRatio.FormattingEnabled = true;
            cmbptRatio.Location = new Point(336, 40);
            cmbptRatio.Margin = new Padding(2, 1, 2, 1);
            cmbptRatio.Name = "cmbptRatio";
            cmbptRatio.Size = new Size(77, 23);
            cmbptRatio.TabIndex = 2;
            // 
            // cmbctRatio
            // 
            cmbctRatio.FormattingEnabled = true;
            cmbctRatio.Location = new Point(336, 18);
            cmbctRatio.Margin = new Padding(2, 1, 2, 1);
            cmbctRatio.Name = "cmbctRatio";
            cmbctRatio.Size = new Size(77, 23);
            cmbctRatio.TabIndex = 2;
            // 
            // label106
            // 
            label106.AutoSize = true;
            label106.Location = new Point(267, 43);
            label106.Margin = new Padding(2, 0, 2, 0);
            label106.Name = "label106";
            label106.Size = new Size(53, 15);
            label106.TabIndex = 0;
            label106.Text = "PT Ratio";
            // 
            // txtGuarNoLoadLossCurr
            // 
            txtGuarNoLoadLossCurr.Location = new Point(160, 42);
            txtGuarNoLoadLossCurr.Margin = new Padding(2, 1, 2, 1);
            txtGuarNoLoadLossCurr.Name = "txtGuarNoLoadLossCurr";
            txtGuarNoLoadLossCurr.Size = new Size(77, 23);
            txtGuarNoLoadLossCurr.TabIndex = 1;
            // 
            // txtGuarNoLoadLoss
            // 
            txtGuarNoLoadLoss.Location = new Point(160, 22);
            txtGuarNoLoadLoss.Margin = new Padding(2, 1, 2, 1);
            txtGuarNoLoadLoss.Name = "txtGuarNoLoadLoss";
            txtGuarNoLoadLoss.Size = new Size(77, 23);
            txtGuarNoLoadLoss.TabIndex = 1;
            // 
            // label107
            // 
            label107.AutoSize = true;
            label107.Location = new Point(5, 43);
            label107.Margin = new Padding(2, 0, 2, 0);
            label107.Name = "label107";
            label107.Size = new Size(132, 15);
            label107.TabIndex = 0;
            label107.Text = "Guar. No Load Curr (%)";
            // 
            // label108
            // 
            label108.AutoSize = true;
            label108.Location = new Point(267, 22);
            label108.Margin = new Padding(2, 0, 2, 0);
            label108.Name = "label108";
            label108.Size = new Size(53, 15);
            label108.TabIndex = 0;
            label108.Text = "CT Ratio";
            // 
            // label109
            // 
            label109.AutoSize = true;
            label109.Location = new Point(5, 22);
            label109.Margin = new Padding(2, 0, 2, 0);
            label109.Name = "label109";
            label109.Size = new Size(133, 15);
            label109.TabIndex = 0;
            label109.Text = "Guar. No Load Loss (W)";
            // 
            // label110
            // 
            label110.AutoSize = true;
            label110.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label110.Location = new Point(11, 8);
            label110.Margin = new Padding(2, 0, 2, 0);
            label110.Name = "label110";
            label110.Size = new Size(114, 15);
            label110.TabIndex = 0;
            label110.Text = "Testing Parameters";
            // 
            // GrpSelectHV
            // 
            GrpSelectHV.BorderStyle = BorderStyle.FixedSingle;
            GrpSelectHV.Controls.Add(PnlHvSelectedTest2);
            GrpSelectHV.Controls.Add(CmbTapHV);
            GrpSelectHV.Controls.Add(BtnSelectTestUseHV);
            GrpSelectHV.Controls.Add(label114);
            GrpSelectHV.Location = new Point(109, 133);
            GrpSelectHV.Margin = new Padding(2, 1, 2, 1);
            GrpSelectHV.Name = "GrpSelectHV";
            GrpSelectHV.Size = new Size(417, 263);
            GrpSelectHV.TabIndex = 45;
            GrpSelectHV.Visible = false;
            // 
            // PnlHvSelectedTest2
            // 
            PnlHvSelectedTest2.Controls.Add(chkAll2);
            PnlHvSelectedTest2.Controls.Add(chkLV);
            PnlHvSelectedTest2.Controls.Add(ChkHV);
            PnlHvSelectedTest2.Controls.Add(chkll);
            PnlHvSelectedTest2.Controls.Add(chkNoLoadLoss);
            PnlHvSelectedTest2.Controls.Add(chkiov);
            PnlHvSelectedTest2.Location = new Point(16, 40);
            PnlHvSelectedTest2.Margin = new Padding(2, 1, 2, 1);
            PnlHvSelectedTest2.Name = "PnlHvSelectedTest2";
            PnlHvSelectedTest2.Size = new Size(385, 165);
            PnlHvSelectedTest2.TabIndex = 32;
            // 
            // chkAll2
            // 
            chkAll2.AutoSize = true;
            chkAll2.Checked = true;
            chkAll2.CheckState = CheckState.Checked;
            chkAll2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkAll2.Location = new Point(9, -1);
            chkAll2.Margin = new Padding(2, 1, 2, 1);
            chkAll2.Name = "chkAll2";
            chkAll2.Size = new Size(46, 19);
            chkAll2.TabIndex = 0;
            chkAll2.Text = "ALL";
            chkAll2.CheckedChanged += chkAll2_CheckedChanged;
            // 
            // chkLV
            // 
            chkLV.AutoSize = true;
            chkLV.Checked = true;
            chkLV.CheckState = CheckState.Checked;
            chkLV.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkLV.Location = new Point(42, 127);
            chkLV.Margin = new Padding(2, 1, 2, 1);
            chkLV.Name = "chkLV";
            chkLV.Size = new Size(312, 19);
            chkLV.TabIndex = 15;
            chkLV.Text = "High Voltage Seperate Source Withstand Test(3 kV)";
            chkLV.CheckedChanged += chkNoLoadLoss_CheckedChanged;
            // 
            // ChkHV
            // 
            ChkHV.AutoSize = true;
            ChkHV.Checked = true;
            ChkHV.CheckState = CheckState.Checked;
            ChkHV.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ChkHV.Location = new Point(42, 100);
            ChkHV.Margin = new Padding(2, 1, 2, 1);
            ChkHV.Name = "ChkHV";
            ChkHV.Size = new Size(319, 19);
            ChkHV.TabIndex = 14;
            ChkHV.Text = "High Voltage Seperate Source Withstand Test(28 kV)";
            ChkHV.CheckedChanged += chkNoLoadLoss_CheckedChanged;
            // 
            // chkll
            // 
            chkll.AutoSize = true;
            chkll.Checked = true;
            chkll.CheckState = CheckState.Checked;
            chkll.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkll.Location = new Point(42, 46);
            chkll.Margin = new Padding(2, 1, 2, 1);
            chkll.Name = "chkll";
            chkll.Size = new Size(310, 19);
            chkll.TabIndex = 11;
            chkll.Text = "Measurement of Load Loss and Impedance Voltage ";
            chkll.CheckedChanged += chkNoLoadLoss_CheckedChanged;
            // 
            // chkNoLoadLoss
            // 
            chkNoLoadLoss.AutoSize = true;
            chkNoLoadLoss.Checked = true;
            chkNoLoadLoss.CheckState = CheckState.Checked;
            chkNoLoadLoss.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkNoLoadLoss.Location = new Point(42, 22);
            chkNoLoadLoss.Margin = new Padding(2, 1, 2, 1);
            chkNoLoadLoss.Name = "chkNoLoadLoss";
            chkNoLoadLoss.Size = new Size(219, 19);
            chkNoLoadLoss.TabIndex = 10;
            chkNoLoadLoss.Text = "Measurement of No Load Loss Test";
            chkNoLoadLoss.CheckedChanged += chkNoLoadLoss_CheckedChanged;
            // 
            // chkiov
            // 
            chkiov.AutoSize = true;
            chkiov.Checked = true;
            chkiov.CheckState = CheckState.Checked;
            chkiov.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkiov.Location = new Point(42, 73);
            chkiov.Margin = new Padding(2, 1, 2, 1);
            chkiov.Name = "chkiov";
            chkiov.Size = new Size(278, 19);
            chkiov.TabIndex = 12;
            chkiov.Text = "Induced Over Voltage Withstand Voltage Test";
            chkiov.CheckedChanged += chkNoLoadLoss_CheckedChanged;
            // 
            // CmbTapHV
            // 
            CmbTapHV.FormattingEnabled = true;
            CmbTapHV.Location = new Point(180, 12);
            CmbTapHV.Margin = new Padding(2, 1, 2, 1);
            CmbTapHV.Name = "CmbTapHV";
            CmbTapHV.Size = new Size(94, 23);
            CmbTapHV.TabIndex = 2;
            CmbTapHV.Visible = false;
            CmbTapHV.SelectedIndexChanged += CmbTapHV_SelectedIndexChanged;
            // 
            // BtnSelectTestUseHV
            // 
            BtnSelectTestUseHV.AutoSize = false;
            BtnSelectTestUseHV.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BtnSelectTestUseHV.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            BtnSelectTestUseHV.Depth = 0;
            BtnSelectTestUseHV.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BtnSelectTestUseHV.ForeColor = Color.White;
            BtnSelectTestUseHV.HighEmphasis = true;
            BtnSelectTestUseHV.Icon = null;
            BtnSelectTestUseHV.Location = new Point(180, 220);
            BtnSelectTestUseHV.Margin = new Padding(3, 2, 3, 2);
            BtnSelectTestUseHV.MouseState = MaterialSkin.MouseState.HOVER;
            BtnSelectTestUseHV.Name = "BtnSelectTestUseHV";
            BtnSelectTestUseHV.NoAccentTextColor = Color.Empty;
            BtnSelectTestUseHV.Size = new Size(64, 31);
            BtnSelectTestUseHV.TabIndex = 31;
            BtnSelectTestUseHV.Text = "OK";
            BtnSelectTestUseHV.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            BtnSelectTestUseHV.UseAccentColor = false;
            BtnSelectTestUseHV.Click += BtnSelectTestUseHV_Click;
            // 
            // label114
            // 
            label114.AutoSize = true;
            label114.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label114.Location = new Point(113, 14);
            label114.Margin = new Padding(2, 0, 2, 0);
            label114.Name = "label114";
            label114.Size = new Size(48, 15);
            label114.TabIndex = 0;
            label114.Text = "Tap No.";
            label114.Visible = false;
            // 
            // pnlRightSlider
            // 
            pnlRightSlider.BorderStyle = BorderStyle.FixedSingle;
            pnlRightSlider.Dock = DockStyle.Left;
            pnlRightSlider.LargeImageList = imageList2;
            pnlRightSlider.Location = new Point(0, 0);
            pnlRightSlider.Margin = new Padding(2, 1, 2, 1);
            pnlRightSlider.Name = "pnlRightSlider";
            pnlRightSlider.Size = new Size(109, 660);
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
            // timer2
            // 
            timer2.Tick += timer2_Tick;
            // 
            // txtRevPolarity
            // 
            txtRevPolarity.Location = new Point(114, 91);
            txtRevPolarity.Name = "txtRevPolarity";
            txtRevPolarity.Size = new Size(284, 23);
            txtRevPolarity.TabIndex = 36;
            // 
            // label79
            // 
            label79.AutoSize = true;
            label79.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label79.Location = new Point(11, 95);
            label79.Name = "label79";
            label79.Size = new Size(98, 15);
            label79.TabIndex = 37;
            label79.Text = "Reverse Polarity";
            // 
            // TransformerTestingForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1306, 788);
            Controls.Add(splitContainer);
            Controls.Add(pnlNavigation);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 2, 3, 2);
            Name = "TransformerTestingForm";
            Padding = new Padding(2, 30, 2, 1);
            StartPosition = FormStartPosition.CenterScreen;
            Text = " ";
            WindowState = FormWindowState.Maximized;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            panel11.ResumeLayout(false);
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            pnlNavigation.ResumeLayout(false);
            panel13.ResumeLayout(false);
            panel12.ResumeLayout(false);
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            pnlStartLVTest.ResumeLayout(false);
            pnlStartLVTest.PerformLayout();
            pnlTestParameter.ResumeLayout(false);
            pnlTestParameter.PerformLayout();
            grpIR.ResumeLayout(false);
            grpIR.PerformLayout();
            grpVoltageRatio.ResumeLayout(false);
            grpVoltageRatio.PerformLayout();
            grpWindingResistance.ResumeLayout(false);
            grpWindingResistance.PerformLayout();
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
            pnlRight.ResumeLayout(false);
            pnlHV.ResumeLayout(false);
            pnlHV.PerformLayout();
            panel10.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHVIR).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHVVoltRatio).EndInit();
            Ptimer.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHVWindingResistance).EndInit();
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
            GrpSelectHV.ResumeLayout(false);
            GrpSelectHV.PerformLayout();
            PnlHvSelectedTest2.ResumeLayout(false);
            PnlHvSelectedTest2.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Label lblManufacturer;
        private TextBox txtManufacturer;
        private Label lblLotNo;
        private ComboBox cmbLotNo;
        private MaterialSkin.Controls.MaterialButton btnGenerateLot;
        private MaterialSkin.Controls.MaterialButton btnEditTransformer;
        private MaterialSkin.Controls.MaterialButton btnPrint;
        private MaterialSkin.Controls.MaterialButton btnClose;
        private Panel pnlNavigation;
        private MaterialSkin.Controls.MaterialButton btnWindingResistance;
        private MaterialSkin.Controls.MaterialButton btnVoltageRatio;
        private MaterialSkin.Controls.MaterialButton btnInsulationResistance;
        private MaterialSkin.Controls.MaterialButton btnNoLoadLoss;
        private MaterialSkin.Controls.MaterialButton btnLoadLoss;
        private MaterialSkin.Controls.MaterialButton btnIOVTest;
        private MaterialSkin.Controls.MaterialButton btnHVTest;
        private SplitContainer splitContainer;
        private ListView pnlLeftSlider;
        private MaterialSkin.Controls.MaterialButton btnToggleSplitter;
        private Panel pnlLeft;
        private ListView pnlRightSlider;
        private MaterialSkin.Controls.MaterialButton btnRightSlider;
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
        private MaterialSkin.Controls.MaterialButton btnAquire;
        private MaterialSkin.Controls.MaterialButton btnSave;
        private Panel panel1;
        private Panel panel2;
        private Label lblhvVoltage;
        private MaterialSkin.Controls.MaterialButton btnVoltageRatioAqu;
        private MaterialSkin.Controls.MaterialButton btnRatioSave;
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
        private MaterialSkin.Controls.MaterialButton btnAquireVoltage;
        private MaterialSkin.Controls.MaterialButton btnSaveVoltage;
        private Label label27;
        private Label label28;
        private Label label29;
        private Label label30;
        private Panel panel4;
        private Label LblHV_E_Volt;
        private Label label33;
        private Label label34;
        private Label label35;
        private MaterialSkin.Controls.MaterialButton btnAquireIR;
        private MaterialSkin.Controls.MaterialButton btnSaveIR;
        private Label label39;
        private Label label40;
        private Label label41;
        private Label LblHV_LV_Volt;
        private Label label38;
        private Label LblLV_E_Volt;
        private Label label31;
        private Label label42;
        private MaterialSkin.Controls.MaterialButton btnDelete;
        private MaterialSkin.Controls.MaterialButton btnTransfer;
        private Label label43;
        private DateTimePicker testDate;
        private Label label44;
        private MaterialSkin.Controls.MaterialButton btnCloseLV;
        private Label label45;
        private MaterialSkin.Controls.MaterialButton btnTestingParameter;
        private MaterialSkin.Controls.MaterialButton btnSelectTest;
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
        private MaterialSkin.Controls.MaterialButton btnTestParameterOk;
        private Panel pnlSelectTest;
        private CheckBox ChkVoltage;
        private CheckBox ChkVector;
        private CheckBox ChkAll1;
        private CheckBox ChkWinding;
        private CheckBox ChkInsulation;
        private MaterialSkin.Controls.MaterialButton btnOk;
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
        private Label lbl50;
        private Label lbl100;
        private TextBox txtLoadLossTap;
        private RichTextBox txtInducedVoltage;
        private Label label69;
        private Label label70;
        private TextBox txtinducedctr;
        private TextBox txtinducedptr;
        private Panel panel8;
        private RichTextBox TxtHV;
        private Label label73;
        private Label lblHV;
        private Label lblHVCurr;
        private Label lblHVVolt;
        private Label lblLVCurr;
        private Label lblLVVolt;
        private Label label101;
        private Panel pnlHvTestParameters;
        private MaterialSkin.Controls.MaterialButton btnOKhv;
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
        private MaterialSkin.Controls.MaterialButton btnShifttoLv;
        private MaterialSkin.Controls.MaterialButton BtnOtherDetails;
        private MaterialSkin.Controls.MaterialButton btnSelectTestHv;
        private MaterialSkin.Controls.MaterialButton btnTestingParameter2;
        private Panel GrpSelectHV;
        private CheckBox chkll;
        private CheckBox chkiov;
        private MaterialSkin.Controls.MaterialButton BtnSelectTestUseHV;
        private CheckBox chkAll2;
        private CheckBox chkNoLoadLoss;
        private TextBox txtGuarNoLoadLossCurr;
        private TextBox txtGuarNoLoadLoss
            ;
        private Panel pnlStartLVTest;
        private MaterialSkin.Controls.MaterialButton btnLvStart;
        private ImageList imageList2;
        private ImageList imageList1;
        private Label Label26_LV;
        private ComboBox cmbTapLV;
        private ComboBox CmbTapHV;
        private Label label114;
        private CheckBox chkVector_1;
        private Panel PnlSelectTest1;
        private MaterialSkin.Controls.MaterialButton btnHvStart;
        private Panel PnlHvSelectedTest2;
        private CheckBox ChkHV;
        private System.Windows.Forms.Timer timer1;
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
        private DataGridView dgvLoadLoss;
        private Label lblsrno_1;
        private Label label120;
        private Label lblLV;
        private RichTextBox TxtLV;
        private Label lbl_iov_curr1;
        private Label lblA1;
        private Label lblA2;
        private Label lbl_iov_curr2;
        private Label lblA3;
        private Label lbl_iov_curr3;
        private Label label122;
        private TextBox TxtRating;
        private Label label123;
        private TextBox TxtVoltage;
        private Panel panel3;
        private Label label124;
        private Label label125;
        private Label label126;
        private DataGridView dgvHVWindingResistance;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn21;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn22;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn23;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn24;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn25;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn26;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn27;
        private Label label127;
        private Label label128;
        private Label label129;
        private Label label130;
        private Label label131;
        private Label label132;
        private Label label133;
        private MaterialSkin.Controls.MaterialButton btnSaveHV;
        private Panel panel10;
        private Label label134;
        private DataGridView dgvHVVoltRatio;
        private Label label138;
        private Label label135;
        private Label label136;
        private Label label137;
        private DataGridView dgvHVIR;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn45;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn46;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn47;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn48;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn49;
        private Label label141;
        private Label label142;
        private Label label143;
        private Label label144;
        private Label label145;
        private Label label146;
        private Label label147;
        private Label label148;
        private Label label149;
        private Label label150;
        private Label label151;
        private Label label140;
        private Label label139;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn33;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn35;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn40;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn41;
        private Label lblDataBits;
        private Panel panel11;
        private Panel panel12;
        private Panel panel13;
        private Label TestLabel;
        private LabelMsg lblmsg2;
        private LabelMsg lblmsg3;
        private System.Windows.Forms.Timer timer2;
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
        private DataGridViewTextBoxColumn Column11;
        private DataGridViewTextBoxColumn Column12;
        private DataGridViewTextBoxColumn Column13;
        private DataGridViewTextBoxColumn Column14;
        private DataGridViewTextBoxColumn Column15;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn20;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn29;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
        private DataGridViewTextBoxColumn Column9;
        private DataGridViewTextBoxColumn Column10;
        private Label lblTime;
        private Panel Ptimer;
        private StopWatch stopWatch1;
        private Label label32;
        private Label label36;
        private Label label37;
        private Label label72;
        private Label label71;
        private Label label74;
        private Label label75;
        private Label label78;
        private Label label77;
        private CheckBox chkLV;
        private Label label79;
        private TextBox txtRevPolarity;
    }
}

