namespace Transformer
{
    partial class FrmLot
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblTitle = new Label();
            btnSaveHeader = new MaterialSkin.Controls.MaterialButton();
            btnCloseHeader = new MaterialSkin.Controls.MaterialButton();
            pnlFooter = new Panel();
            btnSaveFooter = new MaterialSkin.Controls.MaterialButton();
            btnCloseFooter = new MaterialSkin.Controls.MaterialButton();
            pnlContent = new Panel();
            grpHeader = new GroupBox();
            PnlAutoSrNo = new Panel();
            TxtSerialText = new TextBox();
            BtnGenerate = new MaterialSkin.Controls.MaterialButton();
            BtnAddLot = new MaterialSkin.Controls.MaterialButton();
            TxtAddTrafo = new TextBox();
            lblAddTrafo = new Label();
            TxtLot = new TextBox();
            lblLotName = new Label();
            DtptestDate = new DateTimePicker();
            lblTestDate = new Label();
            ChkAutoSrNo = new CheckBox();
            TxtNoTrans = new TextBox();
            lblUnderTest = new Label();
            LblTransComp = new TextBox();
            lblCompleted = new Label();
            LblTransNo = new TextBox();
            lblTotal = new Label();
            TabC = new TabControl();
            TabSerialNo = new TabPage();
            DgvTransNos = new DataGridView();
            TabLot = new TabPage();
            DgvLot = new DataGridView();
            btnSave = new Button();
            btnClose = new Button();
            pnlHeader.SuspendLayout();
            pnlFooter.SuspendLayout();
            pnlContent.SuspendLayout();
            grpHeader.SuspendLayout();
            PnlAutoSrNo.SuspendLayout();
            TabC.SuspendLayout();
            TabSerialNo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvTransNos).BeginInit();
            TabLot.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvLot).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(67, 160, 71);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnSaveHeader);
            pnlHeader.Controls.Add(btnCloseHeader);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(2, 30);
            pnlHeader.Margin = new Padding(2, 1, 2, 1);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(963, 33);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(11, 8);
            lblTitle.Margin = new Padding(2, 0, 2, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(164, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Lot Management";
            // 
            // btnSaveHeader
            // 
            btnSaveHeader.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveHeader.AutoSize = false;
            btnSaveHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSaveHeader.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnSaveHeader.Depth = 0;
            btnSaveHeader.HighEmphasis = true;
            btnSaveHeader.Icon = null;
            btnSaveHeader.Location = new Point(676, 3);
            btnSaveHeader.Margin = new Padding(2, 3, 2, 3);
            btnSaveHeader.MouseState = MaterialSkin.MouseState.HOVER;
            btnSaveHeader.Name = "btnSaveHeader";
            btnSaveHeader.NoAccentTextColor = Color.Green;
            btnSaveHeader.Size = new Size(74, 30);
            btnSaveHeader.TabIndex = 1;
            btnSaveHeader.Text = "💾 Save";
            btnSaveHeader.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnSaveHeader.UseAccentColor = false;
            btnSaveHeader.UseVisualStyleBackColor = true;
            btnSaveHeader.Click += BtnSave_Click;
            // 
            // btnCloseHeader
            // 
            btnCloseHeader.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCloseHeader.AutoSize = false;
            btnCloseHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCloseHeader.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnCloseHeader.Depth = 0;
            btnCloseHeader.HighEmphasis = true;
            btnCloseHeader.Icon = null;
            btnCloseHeader.Location = new Point(769, 3);
            btnCloseHeader.Margin = new Padding(2, 3, 2, 3);
            btnCloseHeader.MouseState = MaterialSkin.MouseState.HOVER;
            btnCloseHeader.Name = "btnCloseHeader";
            btnCloseHeader.NoAccentTextColor = Color.Empty;
            btnCloseHeader.Size = new Size(74, 30);
            btnCloseHeader.TabIndex = 2;
            btnCloseHeader.Text = "✖ Close";
            btnCloseHeader.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnCloseHeader.UseAccentColor = true;
            btnCloseHeader.UseVisualStyleBackColor = true;
            btnCloseHeader.Click += BtnClose_Click;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(248, 250, 252);
            pnlFooter.BorderStyle = BorderStyle.FixedSingle;
            pnlFooter.Controls.Add(btnSaveFooter);
            pnlFooter.Controls.Add(btnCloseFooter);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(2, 544);
            pnlFooter.Margin = new Padding(2, 1, 2, 1);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(963, 47);
            pnlFooter.TabIndex = 3;
            pnlFooter.Paint += pnlFooter_Paint;
            // 
            // btnSaveFooter
            // 
            btnSaveFooter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveFooter.AutoSize = false;
            btnSaveFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSaveFooter.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnSaveFooter.Depth = 0;
            btnSaveFooter.HighEmphasis = true;
            btnSaveFooter.Icon = null;
            btnSaveFooter.Location = new Point(676, 5);
            btnSaveFooter.Margin = new Padding(2, 3, 2, 3);
            btnSaveFooter.MouseState = MaterialSkin.MouseState.HOVER;
            btnSaveFooter.Name = "btnSaveFooter";
            btnSaveFooter.NoAccentTextColor = Color.Green;
            btnSaveFooter.Size = new Size(74, 30);
            btnSaveFooter.TabIndex = 0;
            btnSaveFooter.Text = "💾 Save";
            btnSaveFooter.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnSaveFooter.UseAccentColor = false;
            btnSaveFooter.UseVisualStyleBackColor = true;
            btnSaveFooter.Click += BtnSave_Click;
            // 
            // btnCloseFooter
            // 
            btnCloseFooter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCloseFooter.AutoSize = false;
            btnCloseFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCloseFooter.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnCloseFooter.Depth = 0;
            btnCloseFooter.HighEmphasis = true;
            btnCloseFooter.Icon = null;
            btnCloseFooter.Location = new Point(769, 5);
            btnCloseFooter.Margin = new Padding(2, 3, 2, 3);
            btnCloseFooter.MouseState = MaterialSkin.MouseState.HOVER;
            btnCloseFooter.Name = "btnCloseFooter";
            btnCloseFooter.NoAccentTextColor = Color.Empty;
            btnCloseFooter.Size = new Size(74, 30);
            btnCloseFooter.TabIndex = 1;
            btnCloseFooter.Text = "✖ Close";
            btnCloseFooter.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnCloseFooter.UseAccentColor = true;
            btnCloseFooter.UseVisualStyleBackColor = true;
            btnCloseFooter.Click += BtnClose_Click;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(248, 250, 252);
            pnlContent.Controls.Add(grpHeader);
            pnlContent.Controls.Add(TabC);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(2, 63);
            pnlContent.Margin = new Padding(2, 1, 2, 1);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(6, 6, 6, 6);
            pnlContent.Size = new Size(963, 481);
            pnlContent.TabIndex = 1;
            // 
            // grpHeader
            // 
            grpHeader.BackColor = Color.White;
            grpHeader.Controls.Add(PnlAutoSrNo);
            grpHeader.Controls.Add(BtnAddLot);
            grpHeader.Controls.Add(TxtAddTrafo);
            grpHeader.Controls.Add(lblAddTrafo);
            grpHeader.Controls.Add(TxtLot);
            grpHeader.Controls.Add(lblLotName);
            grpHeader.Controls.Add(DtptestDate);
            grpHeader.Controls.Add(lblTestDate);
            grpHeader.Controls.Add(ChkAutoSrNo);
            grpHeader.Controls.Add(TxtNoTrans);
            grpHeader.Controls.Add(lblUnderTest);
            grpHeader.Controls.Add(LblTransComp);
            grpHeader.Controls.Add(lblCompleted);
            grpHeader.Controls.Add(LblTransNo);
            grpHeader.Controls.Add(lblTotal);
            grpHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpHeader.Location = new Point(6, 6);
            grpHeader.Margin = new Padding(2, 1, 2, 1);
            grpHeader.Name = "grpHeader";
            grpHeader.Padding = new Padding(5, 5, 5, 5);
            grpHeader.Size = new Size(787, 145);
            grpHeader.TabIndex = 0;
            grpHeader.TabStop = false;
            grpHeader.Text = "Lot Details";
            // 
            // PnlAutoSrNo
            // 
            PnlAutoSrNo.Controls.Add(TxtSerialText);
            PnlAutoSrNo.Controls.Add(BtnGenerate);
            PnlAutoSrNo.Location = new Point(167, 108);
            PnlAutoSrNo.Margin = new Padding(2, 1, 2, 1);
            PnlAutoSrNo.Name = "PnlAutoSrNo";
            PnlAutoSrNo.Size = new Size(278, 31);
            PnlAutoSrNo.TabIndex = 16;
            // 
            // TxtSerialText
            // 
            TxtSerialText.BorderStyle = BorderStyle.FixedSingle;
            TxtSerialText.Enabled = false;
            TxtSerialText.Font = new Font("Segoe UI", 9F);
            TxtSerialText.Location = new Point(16, 4);
            TxtSerialText.Margin = new Padding(2, 1, 2, 1);
            TxtSerialText.Name = "TxtSerialText";
            TxtSerialText.Size = new Size(109, 23);
            TxtSerialText.TabIndex = 7;
            TxtSerialText.Leave += TxtSerialText_Leave;
            // 
            // BtnGenerate
            // 
            BtnGenerate.AutoSize = false;
            BtnGenerate.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BtnGenerate.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            BtnGenerate.Depth = 0;
            BtnGenerate.Enabled = false;
            BtnGenerate.HighEmphasis = true;
            BtnGenerate.Icon = null;
            BtnGenerate.Location = new Point(158, 4);
            BtnGenerate.Margin = new Padding(2, 3, 2, 3);
            BtnGenerate.MouseState = MaterialSkin.MouseState.HOVER;
            BtnGenerate.Name = "BtnGenerate";
            BtnGenerate.NoAccentTextColor = Color.Green;
            BtnGenerate.Size = new Size(104, 21);
            BtnGenerate.TabIndex = 8;
            BtnGenerate.Text = "Generate";
            BtnGenerate.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            BtnGenerate.UseAccentColor = false;
            BtnGenerate.UseVisualStyleBackColor = true;
            BtnGenerate.Click += BtnGenerate_Click;
            // 
            // BtnAddLot
            // 
            BtnAddLot.AutoSize = false;
            BtnAddLot.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BtnAddLot.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            BtnAddLot.Depth = 0;
            BtnAddLot.HighEmphasis = true;
            BtnAddLot.Icon = null;
            BtnAddLot.Location = new Point(557, 77);
            BtnAddLot.Margin = new Padding(2, 3, 2, 3);
            BtnAddLot.MouseState = MaterialSkin.MouseState.HOVER;
            BtnAddLot.Name = "BtnAddLot";
            BtnAddLot.NoAccentTextColor = Color.Green;
            BtnAddLot.Size = new Size(49, 24);
            BtnAddLot.TabIndex = 15;
            BtnAddLot.Text = "Add";
            BtnAddLot.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            BtnAddLot.UseAccentColor = false;
            BtnAddLot.UseVisualStyleBackColor = true;
            BtnAddLot.Click += BtnAddLot_Click;
            // 
            // TxtAddTrafo
            // 
            TxtAddTrafo.BorderStyle = BorderStyle.FixedSingle;
            TxtAddTrafo.Font = new Font("Segoe UI", 9F);
            TxtAddTrafo.Location = new Point(444, 78);
            TxtAddTrafo.Margin = new Padding(2, 1, 2, 1);
            TxtAddTrafo.Name = "TxtAddTrafo";
            TxtAddTrafo.Size = new Size(109, 23);
            TxtAddTrafo.TabIndex = 14;
            // 
            // lblAddTrafo
            // 
            lblAddTrafo.AutoSize = true;
            lblAddTrafo.Font = new Font("Segoe UI", 9F);
            lblAddTrafo.Location = new Point(334, 80);
            lblAddTrafo.Margin = new Padding(2, 0, 2, 0);
            lblAddTrafo.Name = "lblAddTrafo";
            lblAddTrafo.Size = new Size(95, 15);
            lblAddTrafo.TabIndex = 13;
            lblAddTrafo.Text = "Add Trafo to PO:";
            // 
            // TxtLot
            // 
            TxtLot.BorderStyle = BorderStyle.FixedSingle;
            TxtLot.Font = new Font("Segoe UI", 9F);
            TxtLot.Location = new Point(444, 50);
            TxtLot.Margin = new Padding(2, 1, 2, 1);
            TxtLot.Name = "TxtLot";
            TxtLot.Size = new Size(162, 23);
            TxtLot.TabIndex = 12;
            // 
            // lblLotName
            // 
            lblLotName.AutoSize = true;
            lblLotName.Font = new Font("Segoe UI", 9F);
            lblLotName.Location = new Point(334, 52);
            lblLotName.Margin = new Padding(2, 0, 2, 0);
            lblLotName.Name = "lblLotName";
            lblLotName.Size = new Size(66, 15);
            lblLotName.TabIndex = 11;
            lblLotName.Text = "LOT Name:";
            // 
            // DtptestDate
            // 
            DtptestDate.Font = new Font("Segoe UI", 9F);
            DtptestDate.Format = DateTimePickerFormat.Short;
            DtptestDate.Location = new Point(444, 22);
            DtptestDate.Margin = new Padding(2, 1, 2, 1);
            DtptestDate.Name = "DtptestDate";
            DtptestDate.Size = new Size(163, 23);
            DtptestDate.TabIndex = 10;
            // 
            // lblTestDate
            // 
            lblTestDate.AutoSize = true;
            lblTestDate.Font = new Font("Segoe UI", 9F);
            lblTestDate.Location = new Point(334, 23);
            lblTestDate.Margin = new Padding(2, 0, 2, 0);
            lblTestDate.Name = "lblTestDate";
            lblTestDate.Size = new Size(58, 15);
            lblTestDate.TabIndex = 9;
            lblTestDate.Text = "Test Date:";
            // 
            // ChkAutoSrNo
            // 
            ChkAutoSrNo.AutoSize = true;
            ChkAutoSrNo.Font = new Font("Segoe UI", 9F);
            ChkAutoSrNo.Location = new Point(11, 112);
            ChkAutoSrNo.Margin = new Padding(2, 1, 2, 1);
            ChkAutoSrNo.Name = "ChkAutoSrNo";
            ChkAutoSrNo.Size = new Size(152, 19);
            ChkAutoSrNo.TabIndex = 6;
            ChkAutoSrNo.Text = "Auto Generate Serial No";
            ChkAutoSrNo.UseVisualStyleBackColor = true;
            ChkAutoSrNo.CheckedChanged += ChkAutoSrNo_CheckedChanged;
            // 
            // TxtNoTrans
            // 
            TxtNoTrans.BackColor = Color.White;
            TxtNoTrans.BorderStyle = BorderStyle.FixedSingle;
            TxtNoTrans.Font = new Font("Segoe UI", 9F);
            TxtNoTrans.Location = new Point(183, 78);
            TxtNoTrans.Margin = new Padding(2, 1, 2, 1);
            TxtNoTrans.Name = "TxtNoTrans";
            TxtNoTrans.ReadOnly = true;
            TxtNoTrans.Size = new Size(109, 23);
            TxtNoTrans.TabIndex = 5;
            TxtNoTrans.Text = "0";
            TxtNoTrans.TextChanged += TxtNoTrans_TextChanged;
            // 
            // lblUnderTest
            // 
            lblUnderTest.AutoSize = true;
            lblUnderTest.Font = new Font("Segoe UI", 9F);
            lblUnderTest.Location = new Point(11, 80);
            lblUnderTest.Margin = new Padding(2, 0, 2, 0);
            lblUnderTest.Name = "lblUnderTest";
            lblUnderTest.Size = new Size(173, 15);
            lblUnderTest.TabIndex = 4;
            lblUnderTest.Text = "No. of Transformers under Test:";
            // 
            // LblTransComp
            // 
            LblTransComp.BackColor = Color.FromArgb(220, 252, 231);
            LblTransComp.BorderStyle = BorderStyle.FixedSingle;
            LblTransComp.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            LblTransComp.Location = new Point(183, 50);
            LblTransComp.Margin = new Padding(2, 1, 2, 1);
            LblTransComp.Name = "LblTransComp";
            LblTransComp.Size = new Size(109, 23);
            LblTransComp.TabIndex = 3;
            LblTransComp.Text = "0";
            // 
            // lblCompleted
            // 
            lblCompleted.AutoSize = true;
            lblCompleted.Font = new Font("Segoe UI", 9F);
            lblCompleted.Location = new Point(11, 52);
            lblCompleted.Margin = new Padding(2, 0, 2, 0);
            lblCompleted.Name = "lblCompleted";
            lblCompleted.Size = new Size(177, 15);
            lblCompleted.TabIndex = 2;
            lblCompleted.Text = "No. of Transformers Completed:";
            // 
            // LblTransNo
            // 
            LblTransNo.BackColor = Color.FromArgb(219, 234, 254);
            LblTransNo.BorderStyle = BorderStyle.FixedSingle;
            LblTransNo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            LblTransNo.Location = new Point(183, 22);
            LblTransNo.Margin = new Padding(2, 1, 2, 1);
            LblTransNo.Name = "LblTransNo";
            LblTransNo.Size = new Size(109, 23);
            LblTransNo.TabIndex = 1;
            LblTransNo.TextChanged += lblTransNo_TextChanged;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 9F);
            lblTotal.Location = new Point(11, 23);
            lblTotal.Margin = new Padding(2, 0, 2, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(144, 15);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "Total No. of Transformers:";
            // 
            // TabC
            // 
            TabC.Controls.Add(TabSerialNo);
            TabC.Controls.Add(TabLot);
            TabC.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            TabC.Location = new Point(6, 157);
            TabC.Margin = new Padding(2, 1, 2, 1);
            TabC.Name = "TabC";
            TabC.SelectedIndex = 0;
            TabC.Size = new Size(787, 272);
            TabC.TabIndex = 3;
            TabC.SelectedIndexChanged += TabC_SelectedIndexChanged;
            // 
            // TabSerialNo
            // 
            TabSerialNo.BackColor = Color.White;
            TabSerialNo.Controls.Add(DgvTransNos);
            TabSerialNo.Location = new Point(4, 24);
            TabSerialNo.Margin = new Padding(2, 1, 2, 1);
            TabSerialNo.Name = "TabSerialNo";
            TabSerialNo.Padding = new Padding(3, 3, 3, 3);
            TabSerialNo.Size = new Size(779, 244);
            TabSerialNo.TabIndex = 0;
            TabSerialNo.Text = "Serial No";
            // 
            // DgvTransNos
            // 
            DgvTransNos.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            DgvTransNos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            DgvTransNos.BackgroundColor = Color.White;
            DgvTransNos.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            DgvTransNos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            DgvTransNos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvTransNos.Dock = DockStyle.Fill;
            DgvTransNos.EnableHeadersVisualStyles = false;
            DgvTransNos.Font = new Font("Segoe UI", 9F);
            DgvTransNos.GridColor = Color.FromArgb(226, 232, 240);
            DgvTransNos.Location = new Point(3, 3);
            DgvTransNos.Margin = new Padding(2, 1, 2, 1);
            DgvTransNos.Name = "DgvTransNos";
            DgvTransNos.RowHeadersVisible = false;
            DgvTransNos.RowHeadersWidth = 82;
            dataGridViewCellStyle3.BackColor = Color.White;
            DgvTransNos.RowsDefaultCellStyle = dataGridViewCellStyle3;
            DgvTransNos.Size = new Size(773, 238);
            DgvTransNos.TabIndex = 1;
            DgvTransNos.CellEndEdit += DgvTransNos_CellEndEdit;
            // 
            // TabLot
            // 
            TabLot.BackColor = Color.White;
            TabLot.Controls.Add(DgvLot);
            TabLot.Location = new Point(4, 24);
            TabLot.Margin = new Padding(2, 1, 2, 1);
            TabLot.Name = "TabLot";
            TabLot.Padding = new Padding(3, 3, 3, 3);
            TabLot.Size = new Size(779, 244);
            TabLot.TabIndex = 1;
            TabLot.Text = "LOT No.";
            // 
            // DgvLot
            // 
            DgvLot.AllowUserToAddRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(248, 250, 252);
            DgvLot.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            DgvLot.BackgroundColor = Color.White;
            DgvLot.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            DgvLot.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            DgvLot.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvLot.Dock = DockStyle.Fill;
            DgvLot.EnableHeadersVisualStyles = false;
            DgvLot.Font = new Font("Segoe UI", 9F);
            DgvLot.GridColor = Color.FromArgb(226, 232, 240);
            DgvLot.Location = new Point(3, 3);
            DgvLot.Margin = new Padding(2, 1, 2, 1);
            DgvLot.Name = "DgvLot";
            DgvLot.RowHeadersWidth = 120;
            dataGridViewCellStyle6.BackColor = Color.White;
            DgvLot.RowsDefaultCellStyle = dataGridViewCellStyle6;
            DgvLot.Size = new Size(773, 238);
            DgvLot.TabIndex = 2;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(0, 0);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 0;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(0, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 23);
            btnClose.TabIndex = 0;
            // 
            // FrmLot
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(967, 592);
            Controls.Add(pnlContent);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmLot";
            Padding = new Padding(2, 30, 2, 1);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lot Management";
            Load += FrmLot_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            grpHeader.ResumeLayout(false);
            grpHeader.PerformLayout();
            PnlAutoSrNo.ResumeLayout(false);
            PnlAutoSrNo.PerformLayout();
            TabC.ResumeLayout(false);
            TabSerialNo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DgvTransNos).EndInit();
            TabLot.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DgvLot).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Label lblTitle;
        private MaterialSkin.Controls.MaterialButton btnSaveHeader;
        private MaterialSkin.Controls.MaterialButton btnCloseHeader;
        private Panel pnlFooter;
        private MaterialSkin.Controls.MaterialButton btnSaveFooter;
        private MaterialSkin.Controls.MaterialButton btnCloseFooter;
        private Panel pnlContent;
        private System.Windows.Forms.GroupBox grpHeader;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.TextBox LblTransNo;
        private System.Windows.Forms.TextBox LblTransComp;
        private System.Windows.Forms.Label lblCompleted;
        private System.Windows.Forms.TextBox TxtNoTrans;
        private System.Windows.Forms.Label lblUnderTest;
        private System.Windows.Forms.CheckBox ChkAutoSrNo;
        private System.Windows.Forms.TextBox TxtSerialText;
        private MaterialSkin.Controls.MaterialButton BtnGenerate;
        private System.Windows.Forms.DateTimePicker DtptestDate;
        private System.Windows.Forms.Label lblTestDate;
        private System.Windows.Forms.TextBox TxtLot;
        private System.Windows.Forms.Label lblLotName;
        private System.Windows.Forms.TextBox TxtAddTrafo;
        private System.Windows.Forms.Label lblAddTrafo;
        private MaterialSkin.Controls.MaterialButton BtnAddLot;
        private System.Windows.Forms.DataGridView DgvTransNos;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private Panel PnlAutoSrNo;
        private TabControl TabC;
        private TabPage TabSerialNo;
        private TabPage TabLot;
        private DataGridView DgvLot;
    }
}



