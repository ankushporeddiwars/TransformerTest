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
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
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
            pnlHeader.Location = new Point(3, 64);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1489, 70);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(327, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Lot Management";
            // 
            // btnSaveHeader
            // 
            btnSaveHeader.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSaveHeader.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnSaveHeader.Depth = 0;
            btnSaveHeader.HighEmphasis = true;
            btnSaveHeader.Icon = null;
            btnSaveHeader.Location = new Point(1090, 15);
            btnSaveHeader.Margin = new Padding(4, 6, 4, 6);
            btnSaveHeader.MouseState = MaterialSkin.MouseState.HOVER;
            btnSaveHeader.Name = "btnSaveHeader";
            btnSaveHeader.NoAccentTextColor = Color.Green;
            btnSaveHeader.Size = new Size(67, 36);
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
            btnCloseHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCloseHeader.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnCloseHeader.Depth = 0;
            btnCloseHeader.HighEmphasis = true;
            btnCloseHeader.Icon = null;
            btnCloseHeader.Location = new Point(1182, 15);
            btnCloseHeader.Margin = new Padding(4, 6, 4, 6);
            btnCloseHeader.MouseState = MaterialSkin.MouseState.HOVER;
            btnCloseHeader.Name = "btnCloseHeader";
            btnCloseHeader.NoAccentTextColor = Color.Empty;
            btnCloseHeader.Size = new Size(85, 36);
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
            pnlFooter.Location = new Point(3, 1011);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(1489, 60);
            pnlFooter.TabIndex = 3;
            pnlFooter.Paint += pnlFooter_Paint;
            // 
            // btnSaveFooter
            // 
            btnSaveFooter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSaveFooter.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnSaveFooter.Depth = 0;
            btnSaveFooter.HighEmphasis = true;
            btnSaveFooter.Icon = null;
            btnSaveFooter.Location = new Point(1077, 10);
            btnSaveFooter.Margin = new Padding(4, 6, 4, 6);
            btnSaveFooter.MouseState = MaterialSkin.MouseState.HOVER;
            btnSaveFooter.Name = "btnSaveFooter";
            btnSaveFooter.NoAccentTextColor = Color.Green;
            btnSaveFooter.Size = new Size(67, 36);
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
            btnCloseFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCloseFooter.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnCloseFooter.Depth = 0;
            btnCloseFooter.HighEmphasis = true;
            btnCloseFooter.Icon = null;
            btnCloseFooter.Location = new Point(1169, 10);
            btnCloseFooter.Margin = new Padding(4, 6, 4, 6);
            btnCloseFooter.MouseState = MaterialSkin.MouseState.HOVER;
            btnCloseFooter.Name = "btnCloseFooter";
            btnCloseFooter.NoAccentTextColor = Color.Empty;
            btnCloseFooter.Size = new Size(85, 36);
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
            pnlContent.Location = new Point(3, 134);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(12);
            pnlContent.Size = new Size(1489, 877);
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
            grpHeader.Location = new Point(12, 12);
            grpHeader.Name = "grpHeader";
            grpHeader.Padding = new Padding(10);
            grpHeader.Size = new Size(1462, 310);
            grpHeader.TabIndex = 0;
            grpHeader.TabStop = false;
            grpHeader.Text = "Lot Details";
            // 
            // PnlAutoSrNo
            // 
            PnlAutoSrNo.Controls.Add(TxtSerialText);
            PnlAutoSrNo.Controls.Add(BtnGenerate);
            PnlAutoSrNo.Location = new Point(340, 230);
            PnlAutoSrNo.Name = "PnlAutoSrNo";
            PnlAutoSrNo.Size = new Size(420, 55);
            PnlAutoSrNo.TabIndex = 16;
            // 
            // TxtSerialText
            // 
            TxtSerialText.BorderStyle = BorderStyle.FixedSingle;
            TxtSerialText.Enabled = false;
            TxtSerialText.Font = new Font("Segoe UI", 9F);
            TxtSerialText.Location = new Point(0, 8);
            TxtSerialText.Name = "TxtSerialText";
            TxtSerialText.Size = new Size(200, 39);
            TxtSerialText.TabIndex = 7;
            TxtSerialText.Leave += TxtSerialText_Leave;
            // 
            // BtnGenerate
            // 
            BtnGenerate.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BtnGenerate.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            BtnGenerate.Depth = 0;
            BtnGenerate.Enabled = false;
            BtnGenerate.HighEmphasis = true;
            BtnGenerate.Icon = null;
            BtnGenerate.Location = new Point(210, 5);
            BtnGenerate.Margin = new Padding(4, 6, 4, 6);
            BtnGenerate.MouseState = MaterialSkin.MouseState.HOVER;
            BtnGenerate.Name = "BtnGenerate";
            BtnGenerate.NoAccentTextColor = Color.Green;
            BtnGenerate.Size = new Size(95, 36);
            BtnGenerate.TabIndex = 8;
            BtnGenerate.Text = "Generate";
            BtnGenerate.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            BtnGenerate.UseAccentColor = false;
            BtnGenerate.UseVisualStyleBackColor = true;
            BtnGenerate.Click += BtnGenerate_Click;
            // 
            // BtnAddLot
            // 
            BtnAddLot.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BtnAddLot.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            BtnAddLot.Depth = 0;
            BtnAddLot.HighEmphasis = true;
            BtnAddLot.Icon = null;
            BtnAddLot.Location = new Point(1034, 165);
            BtnAddLot.Margin = new Padding(4, 6, 4, 6);
            BtnAddLot.MouseState = MaterialSkin.MouseState.HOVER;
            BtnAddLot.Name = "BtnAddLot";
            BtnAddLot.NoAccentTextColor = Color.Green;
            BtnAddLot.Size = new Size(64, 36);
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
            TxtAddTrafo.Location = new Point(824, 167);
            TxtAddTrafo.Name = "TxtAddTrafo";
            TxtAddTrafo.Size = new Size(200, 39);
            TxtAddTrafo.TabIndex = 14;
            // 
            // lblAddTrafo
            // 
            lblAddTrafo.AutoSize = true;
            lblAddTrafo.Font = new Font("Segoe UI", 9F);
            lblAddTrafo.Location = new Point(620, 170);
            lblAddTrafo.Name = "lblAddTrafo";
            lblAddTrafo.Size = new Size(189, 32);
            lblAddTrafo.TabIndex = 13;
            lblAddTrafo.Text = "Add Trafo to PO:";
            // 
            // TxtLot
            // 
            TxtLot.BorderStyle = BorderStyle.FixedSingle;
            TxtLot.Font = new Font("Segoe UI", 9F);
            TxtLot.Location = new Point(824, 107);
            TxtLot.Name = "TxtLot";
            TxtLot.Size = new Size(300, 39);
            TxtLot.TabIndex = 12;
            // 
            // lblLotName
            // 
            lblLotName.AutoSize = true;
            lblLotName.Font = new Font("Segoe UI", 9F);
            lblLotName.Location = new Point(620, 110);
            lblLotName.Name = "lblLotName";
            lblLotName.Size = new Size(130, 32);
            lblLotName.TabIndex = 11;
            lblLotName.Text = "LOT Name:";
            // 
            // DtptestDate
            // 
            DtptestDate.Font = new Font("Segoe UI", 9F);
            DtptestDate.Format = DateTimePickerFormat.Short;
            DtptestDate.Location = new Point(824, 47);
            DtptestDate.Name = "DtptestDate";
            DtptestDate.Size = new Size(300, 39);
            DtptestDate.TabIndex = 10;
            // 
            // lblTestDate
            // 
            lblTestDate.AutoSize = true;
            lblTestDate.Font = new Font("Segoe UI", 9F);
            lblTestDate.Location = new Point(620, 50);
            lblTestDate.Name = "lblTestDate";
            lblTestDate.Size = new Size(118, 32);
            lblTestDate.TabIndex = 9;
            lblTestDate.Text = "Test Date:";
            // 
            // ChkAutoSrNo
            // 
            ChkAutoSrNo.AutoSize = true;
            ChkAutoSrNo.Font = new Font("Segoe UI", 9F);
            ChkAutoSrNo.Location = new Point(20, 240);
            ChkAutoSrNo.Name = "ChkAutoSrNo";
            ChkAutoSrNo.Size = new Size(305, 36);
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
            TxtNoTrans.Location = new Point(340, 167);
            TxtNoTrans.Name = "TxtNoTrans";
            TxtNoTrans.ReadOnly = true;
            TxtNoTrans.Size = new Size(200, 39);
            TxtNoTrans.TabIndex = 5;
            TxtNoTrans.Text = "0";
            TxtNoTrans.TextChanged += TxtNoTrans_TextChanged;
            // 
            // lblUnderTest
            // 
            lblUnderTest.AutoSize = true;
            lblUnderTest.Font = new Font("Segoe UI", 9F);
            lblUnderTest.Location = new Point(20, 170);
            lblUnderTest.Name = "lblUnderTest";
            lblUnderTest.Size = new Size(348, 32);
            lblUnderTest.TabIndex = 4;
            lblUnderTest.Text = "No. of Transformers under Test:";
            // 
            // LblTransComp
            // 
            LblTransComp.BackColor = Color.FromArgb(220, 252, 231);
            LblTransComp.BorderStyle = BorderStyle.FixedSingle;
            LblTransComp.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            LblTransComp.Location = new Point(340, 107);
            LblTransComp.Name = "LblTransComp";
            LblTransComp.Size = new Size(200, 39);
            LblTransComp.TabIndex = 3;
            LblTransComp.Text = "0";
            // 
            // lblCompleted
            // 
            lblCompleted.AutoSize = true;
            lblCompleted.Font = new Font("Segoe UI", 9F);
            lblCompleted.Location = new Point(20, 110);
            lblCompleted.Name = "lblCompleted";
            lblCompleted.Size = new Size(354, 32);
            lblCompleted.TabIndex = 2;
            lblCompleted.Text = "No. of Transformers Completed:";
            // 
            // LblTransNo
            // 
            LblTransNo.BackColor = Color.FromArgb(219, 234, 254);
            LblTransNo.BorderStyle = BorderStyle.FixedSingle;
            LblTransNo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            LblTransNo.Location = new Point(340, 47);
            LblTransNo.Name = "LblTransNo";
            LblTransNo.Size = new Size(200, 39);
            LblTransNo.TabIndex = 1;
            LblTransNo.TextChanged += lblTransNo_TextChanged;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 9F);
            lblTotal.Location = new Point(20, 50);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(287, 32);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "Total No. of Transformers:";
            // 
            // TabC
            // 
            TabC.Controls.Add(TabSerialNo);
            TabC.Controls.Add(TabLot);
            TabC.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            TabC.Location = new Point(12, 334);
            TabC.Name = "TabC";
            TabC.SelectedIndex = 0;
            TabC.Size = new Size(1462, 580);
            TabC.TabIndex = 3;
            TabC.SelectedIndexChanged += TabC_SelectedIndexChanged;
            // 
            // TabSerialNo
            // 
            TabSerialNo.BackColor = Color.White;
            TabSerialNo.Controls.Add(DgvTransNos);
            TabSerialNo.Location = new Point(8, 46);
            TabSerialNo.Name = "TabSerialNo";
            TabSerialNo.Padding = new Padding(6);
            TabSerialNo.Size = new Size(1446, 526);
            TabSerialNo.TabIndex = 0;
            TabSerialNo.Text = "Serial No";
            // 
            // DgvTransNos
            // 
            DgvTransNos.AllowUserToAddRows = false;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(248, 250, 252);
            DgvTransNos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            DgvTransNos.BackgroundColor = Color.White;
            DgvTransNos.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = Color.White;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            DgvTransNos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            DgvTransNos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvTransNos.Dock = DockStyle.Fill;
            DgvTransNos.EnableHeadersVisualStyles = false;
            DgvTransNos.Font = new Font("Segoe UI", 9F);
            DgvTransNos.GridColor = Color.FromArgb(226, 232, 240);
            DgvTransNos.Location = new Point(6, 6);
            DgvTransNos.Name = "DgvTransNos";
            DgvTransNos.RowHeadersVisible = false;
            DgvTransNos.RowHeadersWidth = 82;
            dataGridViewCellStyle9.BackColor = Color.White;
            DgvTransNos.RowsDefaultCellStyle = dataGridViewCellStyle9;
            DgvTransNos.Size = new Size(1434, 514);
            DgvTransNos.TabIndex = 1;
            DgvTransNos.CellEndEdit += DgvTransNos_CellEndEdit;
            // 
            // TabLot
            // 
            TabLot.BackColor = Color.White;
            TabLot.Controls.Add(DgvLot);
            TabLot.Location = new Point(8, 46);
            TabLot.Name = "TabLot";
            TabLot.Padding = new Padding(6);
            TabLot.Size = new Size(1446, 526);
            TabLot.TabIndex = 1;
            TabLot.Text = "LOT No.";
            // 
            // DgvLot
            // 
            DgvLot.AllowUserToAddRows = false;
            dataGridViewCellStyle10.BackColor = Color.FromArgb(248, 250, 252);
            DgvLot.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
            DgvLot.BackgroundColor = Color.White;
            DgvLot.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle11.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle11.ForeColor = Color.White;
            dataGridViewCellStyle11.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = DataGridViewTriState.True;
            DgvLot.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            DgvLot.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvLot.Dock = DockStyle.Fill;
            DgvLot.EnableHeadersVisualStyles = false;
            DgvLot.Font = new Font("Segoe UI", 9F);
            DgvLot.GridColor = Color.FromArgb(226, 232, 240);
            DgvLot.Location = new Point(6, 6);
            DgvLot.Name = "DgvLot";
            DgvLot.RowHeadersWidth = 120;
            dataGridViewCellStyle12.BackColor = Color.White;
            DgvLot.RowsDefaultCellStyle = dataGridViewCellStyle12;
            DgvLot.Size = new Size(1434, 514);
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
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1495, 1074);
            Controls.Add(pnlContent);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            Margin = new Padding(6);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmLot";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lot Management";
            Load += FrmLot_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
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



