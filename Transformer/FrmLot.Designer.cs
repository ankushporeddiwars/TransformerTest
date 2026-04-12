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
            pnlHeader = new Panel();
            lblTitle = new Label();
            btnSaveHeader = new Button();
            btnCloseHeader = new Button();
            pnlFooter = new Panel();
            btnSaveFooter = new Button();
            btnCloseFooter = new Button();
            pnlContent = new Panel();
            grpHeader = new GroupBox();
            PnlAutoSrNo = new Panel();
            BtnGenerate = new Button();
            TxtSerialText = new TextBox();
            BtnAddLot = new Button();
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
            ((System.ComponentModel.ISupportInitialize)DgvTransNos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DgvLot).BeginInit();
            TabC.SuspendLayout();
            TabSerialNo.SuspendLayout();
            TabLot.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(67, 160, 71);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnSaveHeader);
            pnlHeader.Controls.Add(btnCloseHeader);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1486, 70);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Lot Management";
            // 
            // btnSaveHeader
            // 
            btnSaveHeader.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveHeader.BackColor = Color.FromArgb(67, 160, 71);
            btnSaveHeader.FlatAppearance.BorderSize = 0;
            btnSaveHeader.FlatStyle = FlatStyle.Flat;
            btnSaveHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSaveHeader.ForeColor = Color.White;
            btnSaveHeader.Location = new Point(1240, 15);
            btnSaveHeader.Name = "btnSaveHeader";
            btnSaveHeader.Size = new Size(120, 40);
            btnSaveHeader.TabIndex = 1;
            btnSaveHeader.Text = "\U0001F4BE Save";
            btnSaveHeader.UseVisualStyleBackColor = false;
            btnSaveHeader.Click += BtnSave_Click;
            // 
            // btnCloseHeader
            // 
            btnCloseHeader.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCloseHeader.BackColor = Color.FromArgb(244, 67, 54);
            btnCloseHeader.FlatAppearance.BorderSize = 0;
            btnCloseHeader.FlatStyle = FlatStyle.Flat;
            btnCloseHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCloseHeader.ForeColor = Color.White;
            btnCloseHeader.Location = new Point(1370, 15);
            btnCloseHeader.Name = "btnCloseHeader";
            btnCloseHeader.Size = new Size(100, 40);
            btnCloseHeader.TabIndex = 2;
            btnCloseHeader.Text = "\u2716 Close";
            btnCloseHeader.UseVisualStyleBackColor = false;
            btnCloseHeader.Click += BtnClose_Click;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(248, 250, 252);
            pnlFooter.BorderStyle = BorderStyle.FixedSingle;
            pnlFooter.Controls.Add(btnSaveFooter);
            pnlFooter.Controls.Add(btnCloseFooter);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(1486, 60);
            pnlFooter.TabIndex = 3;
            // 
            // btnSaveFooter
            // 
            btnSaveFooter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveFooter.BackColor = Color.FromArgb(67, 160, 71);
            btnSaveFooter.FlatAppearance.BorderSize = 0;
            btnSaveFooter.FlatStyle = FlatStyle.Flat;
            btnSaveFooter.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSaveFooter.ForeColor = Color.White;
            btnSaveFooter.Location = new Point(1240, 10);
            btnSaveFooter.Name = "btnSaveFooter";
            btnSaveFooter.Size = new Size(120, 40);
            btnSaveFooter.TabIndex = 0;
            btnSaveFooter.Text = "\U0001F4BE Save";
            btnSaveFooter.UseVisualStyleBackColor = false;
            btnSaveFooter.Click += BtnSave_Click;
            // 
            // btnCloseFooter
            // 
            btnCloseFooter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCloseFooter.BackColor = Color.FromArgb(244, 67, 54);
            btnCloseFooter.FlatAppearance.BorderSize = 0;
            btnCloseFooter.FlatStyle = FlatStyle.Flat;
            btnCloseFooter.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCloseFooter.ForeColor = Color.White;
            btnCloseFooter.Location = new Point(1370, 10);
            btnCloseFooter.Name = "btnCloseFooter";
            btnCloseFooter.Size = new Size(100, 40);
            btnCloseFooter.TabIndex = 1;
            btnCloseFooter.Text = "\u2716 Close";
            btnCloseFooter.UseVisualStyleBackColor = false;
            btnCloseFooter.Click += BtnClose_Click;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(248, 250, 252);
            pnlContent.Controls.Add(grpHeader);
            pnlContent.Controls.Add(TabC);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 70);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(12);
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
            BtnGenerate.BackColor = Color.FromArgb(59, 130, 246);
            BtnGenerate.Enabled = false;
            BtnGenerate.FlatAppearance.BorderSize = 0;
            BtnGenerate.FlatStyle = FlatStyle.Flat;
            BtnGenerate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BtnGenerate.ForeColor = Color.White;
            BtnGenerate.Location = new Point(210, 5);
            BtnGenerate.Name = "BtnGenerate";
            BtnGenerate.Size = new Size(150, 44);
            BtnGenerate.TabIndex = 8;
            BtnGenerate.Text = "Generate";
            BtnGenerate.UseVisualStyleBackColor = false;
            BtnGenerate.Click += BtnGenerate_Click;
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
            // DtptestDate
            // 
            DtptestDate.Font = new Font("Segoe UI", 9F);
            DtptestDate.Format = DateTimePickerFormat.Short;
            DtptestDate.Location = new Point(780, 47);
            DtptestDate.Name = "DtptestDate";
            DtptestDate.Size = new Size(300, 39);
            DtptestDate.TabIndex = 10;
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
            // TxtLot
            // 
            TxtLot.BorderStyle = BorderStyle.FixedSingle;
            TxtLot.Font = new Font("Segoe UI", 9F);
            TxtLot.Location = new Point(780, 107);
            TxtLot.Name = "TxtLot";
            TxtLot.Size = new Size(300, 39);
            TxtLot.TabIndex = 12;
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
            // TxtAddTrafo
            // 
            TxtAddTrafo.BorderStyle = BorderStyle.FixedSingle;
            TxtAddTrafo.Font = new Font("Segoe UI", 9F);
            TxtAddTrafo.Location = new Point(780, 167);
            TxtAddTrafo.Name = "TxtAddTrafo";
            TxtAddTrafo.Size = new Size(200, 39);
            TxtAddTrafo.TabIndex = 14;
            // 
            // BtnAddLot
            // 
            BtnAddLot.BackColor = Color.FromArgb(59, 130, 246);
            BtnAddLot.FlatAppearance.BorderSize = 0;
            BtnAddLot.FlatStyle = FlatStyle.Flat;
            BtnAddLot.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BtnAddLot.ForeColor = Color.White;
            BtnAddLot.Location = new Point(990, 163);
            BtnAddLot.Name = "BtnAddLot";
            BtnAddLot.Size = new Size(120, 44);
            BtnAddLot.TabIndex = 15;
            BtnAddLot.Text = "Add";
            BtnAddLot.UseVisualStyleBackColor = false;
            BtnAddLot.Click += BtnAddLot_Click;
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
            TabSerialNo.Location = new Point(8, 43);
            TabSerialNo.Name = "TabSerialNo";
            TabSerialNo.Padding = new Padding(6);
            TabSerialNo.Size = new Size(1446, 529);
            TabSerialNo.TabIndex = 0;
            TabSerialNo.Text = "Serial No";
            // 
            // DgvTransNos
            // 
            DgvTransNos.AllowUserToAddRows = false;
            DgvTransNos.BackgroundColor = Color.White;
            DgvTransNos.BorderStyle = BorderStyle.None;
            DgvTransNos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            DgvTransNos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DgvTransNos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            DgvTransNos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvTransNos.Dock = DockStyle.Fill;
            DgvTransNos.EnableHeadersVisualStyles = false;
            DgvTransNos.Font = new Font("Segoe UI", 9F);
            DgvTransNos.GridColor = Color.FromArgb(226, 232, 240);
            DgvTransNos.Location = new Point(6, 6);
            DgvTransNos.Name = "DgvTransNos";
            DgvTransNos.RowHeadersVisible = false;
            DgvTransNos.RowHeadersWidth = 82;
            DgvTransNos.RowsDefaultCellStyle.BackColor = Color.White;
            DgvTransNos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            DgvTransNos.Size = new Size(1434, 517);
            DgvTransNos.TabIndex = 1;
            DgvTransNos.CellEndEdit += DgvTransNos_CellEndEdit;
            // 
            // TabLot
            // 
            TabLot.BackColor = Color.White;
            TabLot.Controls.Add(DgvLot);
            TabLot.Location = new Point(8, 43);
            TabLot.Name = "TabLot";
            TabLot.Padding = new Padding(6);
            TabLot.Size = new Size(1446, 529);
            TabLot.TabIndex = 1;
            TabLot.Text = "LOT No.";
            // 
            // DgvLot
            // 
            DgvLot.AllowUserToAddRows = false;
            DgvLot.BackgroundColor = Color.White;
            DgvLot.BorderStyle = BorderStyle.None;
            DgvLot.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            DgvLot.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DgvLot.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            DgvLot.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvLot.Dock = DockStyle.Fill;
            DgvLot.EnableHeadersVisualStyles = false;
            DgvLot.Font = new Font("Segoe UI", 9F);
            DgvLot.GridColor = Color.FromArgb(226, 232, 240);
            DgvLot.Location = new Point(6, 6);
            DgvLot.Name = "DgvLot";
            DgvLot.RowHeadersVisible = false;
            DgvLot.RowHeadersWidth = 82;
            DgvLot.RowsDefaultCellStyle.BackColor = Color.White;
            DgvLot.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            DgvLot.Size = new Size(1434, 517);
            DgvLot.TabIndex = 2;
            // 
            // btnSave / btnClose — kept for code compatibility, hidden
            // 
            btnSave = new Button { Visible = false, Name = "btnSave" };
            btnClose = new Button { Visible = false, Name = "btnClose" };
            // 
            // FrmLot
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1486, 980);
            Controls.Add(pnlContent);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.None;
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
            pnlContent.ResumeLayout(false);
            grpHeader.ResumeLayout(false);
            grpHeader.PerformLayout();
            PnlAutoSrNo.ResumeLayout(false);
            PnlAutoSrNo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DgvTransNos).EndInit();
            ((System.ComponentModel.ISupportInitialize)DgvLot).EndInit();
            TabC.ResumeLayout(false);
            TabSerialNo.ResumeLayout(false);
            TabLot.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Label lblTitle;
        private Button btnSaveHeader;
        private Button btnCloseHeader;
        private Panel pnlFooter;
        private Button btnSaveFooter;
        private Button btnCloseFooter;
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
        private System.Windows.Forms.Button BtnGenerate;
        private System.Windows.Forms.DateTimePicker DtptestDate;
        private System.Windows.Forms.Label lblTestDate;
        private System.Windows.Forms.TextBox TxtLot;
        private System.Windows.Forms.Label lblLotName;
        private System.Windows.Forms.TextBox TxtAddTrafo;
        private System.Windows.Forms.Label lblAddTrafo;
        private System.Windows.Forms.Button BtnAddLot;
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
