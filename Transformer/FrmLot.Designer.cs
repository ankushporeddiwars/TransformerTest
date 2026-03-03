namespace Transformer
{
    partial class FrmLot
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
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
            DgvTransNos = new DataGridView();
            pnlBottom = new FlowLayoutPanel();
            btnSave = new Button();
            btnClose = new Button();
            TabC = new TabControl();
            TabSerialNo = new TabPage();
            TabLot = new TabPage();
            DgvLot = new DataGridView();
            grpHeader.SuspendLayout();
            PnlAutoSrNo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvTransNos).BeginInit();
            pnlBottom.SuspendLayout();
            TabC.SuspendLayout();
            TabSerialNo.SuspendLayout();
            TabLot.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvLot).BeginInit();
            SuspendLayout();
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
            grpHeader.Dock = DockStyle.Top;
            grpHeader.Location = new Point(0, 0);
            grpHeader.Margin = new Padding(6);
            grpHeader.Name = "grpHeader";
            grpHeader.Padding = new Padding(6);
            grpHeader.Size = new Size(1486, 384);
            grpHeader.TabIndex = 0;
            grpHeader.TabStop = false;
            // 
            // PnlAutoSrNo
            // 
            PnlAutoSrNo.Controls.Add(BtnGenerate);
            PnlAutoSrNo.Controls.Add(TxtSerialText);
            PnlAutoSrNo.Location = new Point(351, 274);
            PnlAutoSrNo.Name = "PnlAutoSrNo";
            PnlAutoSrNo.Size = new Size(491, 57);
            PnlAutoSrNo.TabIndex = 16;
            // 
            // BtnGenerate
            // 
            BtnGenerate.Enabled = false;
            BtnGenerate.Location = new Point(265, 6);
            BtnGenerate.Margin = new Padding(6);
            BtnGenerate.Name = "BtnGenerate";
            BtnGenerate.Size = new Size(186, 49);
            BtnGenerate.TabIndex = 8;
            BtnGenerate.Text = "Generate";
            BtnGenerate.UseVisualStyleBackColor = true;
            BtnGenerate.Click += BtnGenerate_Click;
            // 
            // TxtSerialText
            // 
            TxtSerialText.Enabled = false;
            TxtSerialText.Location = new Point(14, 11);
            TxtSerialText.Margin = new Padding(6);
            TxtSerialText.Name = "TxtSerialText";
            TxtSerialText.Size = new Size(182, 39);
            TxtSerialText.TabIndex = 7;
            TxtSerialText.Leave += TxtSerialText_Leave;
            // 
            // BtnAddLot
            // 
            BtnAddLot.Location = new Point(1263, 128);
            BtnAddLot.Margin = new Padding(6);
            BtnAddLot.Name = "BtnAddLot";
            BtnAddLot.Size = new Size(186, 49);
            BtnAddLot.TabIndex = 15;
            BtnAddLot.Text = "Ok";
            BtnAddLot.UseVisualStyleBackColor = true;
            BtnAddLot.Click += BtnAddLot_Click;
            // 
            // TxtAddTrafo
            // 
            TxtAddTrafo.Location = new Point(1021, 128);
            TxtAddTrafo.Margin = new Padding(6);
            TxtAddTrafo.Name = "TxtAddTrafo";
            TxtAddTrafo.Size = new Size(219, 39);
            TxtAddTrafo.TabIndex = 14;
            // 
            // lblAddTrafo
            // 
            lblAddTrafo.AutoSize = true;
            lblAddTrafo.Location = new Point(780, 134);
            lblAddTrafo.Margin = new Padding(6, 0, 6, 0);
            lblAddTrafo.Name = "lblAddTrafo";
            lblAddTrafo.Size = new Size(189, 32);
            lblAddTrafo.TabIndex = 13;
            lblAddTrafo.Text = "Add Trafo to PO:";
            // 
            // TxtLot
            // 
            TxtLot.Location = new Point(1021, 203);
            TxtLot.Margin = new Padding(6);
            TxtLot.Name = "TxtLot";
            TxtLot.Size = new Size(424, 39);
            TxtLot.TabIndex = 12;
            // 
            // lblLotName
            // 
            lblLotName.AutoSize = true;
            lblLotName.Location = new Point(780, 209);
            lblLotName.Margin = new Padding(6, 0, 6, 0);
            lblLotName.Name = "lblLotName";
            lblLotName.Size = new Size(130, 32);
            lblLotName.TabIndex = 11;
            lblLotName.Text = "LOT Name:";
            // 
            // DtptestDate
            // 
            DtptestDate.Format = DateTimePickerFormat.Short;
            DtptestDate.Location = new Point(1021, 53);
            DtptestDate.Margin = new Padding(6);
            DtptestDate.Name = "DtptestDate";
            DtptestDate.Size = new Size(424, 39);
            DtptestDate.TabIndex = 10;
            // 
            // lblTestDate
            // 
            lblTestDate.AutoSize = true;
            lblTestDate.Location = new Point(780, 60);
            lblTestDate.Margin = new Padding(6, 0, 6, 0);
            lblTestDate.Name = "lblTestDate";
            lblTestDate.Size = new Size(118, 32);
            lblTestDate.TabIndex = 9;
            lblTestDate.Text = "Test Date:";
            // 
            // ChkAutoSrNo
            // 
            ChkAutoSrNo.AutoSize = true;
            ChkAutoSrNo.Location = new Point(37, 282);
            ChkAutoSrNo.Margin = new Padding(6);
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
            TxtNoTrans.Location = new Point(409, 192);
            TxtNoTrans.Margin = new Padding(6);
            TxtNoTrans.Name = "TxtNoTrans";
            TxtNoTrans.ReadOnly = true;
            TxtNoTrans.Size = new Size(312, 39);
            TxtNoTrans.TabIndex = 5;
            TxtNoTrans.Text = "0";
            TxtNoTrans.TextChanged += TxtNoTrans_TextChanged;
            // 
            // lblUnderTest
            // 
            lblUnderTest.AutoSize = true;
            lblUnderTest.Location = new Point(37, 198);
            lblUnderTest.Margin = new Padding(6, 0, 6, 0);
            lblUnderTest.Name = "lblUnderTest";
            lblUnderTest.Size = new Size(348, 32);
            lblUnderTest.TabIndex = 4;
            lblUnderTest.Text = "No. of Transformers under Test:";
            // 
            // LblTransComp
            // 
            LblTransComp.BackColor = Color.FromArgb(255, 248, 220);
            LblTransComp.Location = new Point(409, 128);
            LblTransComp.Margin = new Padding(6);
            LblTransComp.Name = "LblTransComp";
            LblTransComp.Size = new Size(312, 39);
            LblTransComp.TabIndex = 3;
            LblTransComp.Text = "0";
            // 
            // lblCompleted
            // 
            lblCompleted.AutoSize = true;
            lblCompleted.Location = new Point(37, 130);
            lblCompleted.Margin = new Padding(6, 0, 6, 0);
            lblCompleted.Name = "lblCompleted";
            lblCompleted.Size = new Size(354, 32);
            lblCompleted.TabIndex = 2;
            lblCompleted.Text = "No. of Transformers Completed:";
            // 
            // LblTransNo
            // 
            LblTransNo.BackColor = Color.FromArgb(255, 248, 220);
            LblTransNo.Location = new Point(409, 53);
            LblTransNo.Margin = new Padding(6);
            LblTransNo.Name = "LblTransNo";
            LblTransNo.Size = new Size(312, 39);
            LblTransNo.TabIndex = 1;
            LblTransNo.TextChanged += lblTransNo_TextChanged;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(37, 60);
            lblTotal.Margin = new Padding(6, 0, 6, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(287, 32);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "Total No. of Transformers:";
            // 
            // DgvTransNos
            // 
            DgvTransNos.AllowUserToAddRows = false;
            DgvTransNos.BackgroundColor = Color.White;
            DgvTransNos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvTransNos.GridColor = SystemColors.ControlDark;
            DgvTransNos.Location = new Point(6, 6);
            DgvTransNos.Margin = new Padding(6);
            DgvTransNos.Name = "DgvTransNos";
            DgvTransNos.RowHeadersVisible = false;
            DgvTransNos.RowHeadersWidth = 82;
            DgvTransNos.Size = new Size(1439, 131);
            DgvTransNos.TabIndex = 1;
            DgvTransNos.CellEndEdit += DgvTransNos_CellEndEdit;
            // 
            // pnlBottom
            // 
            pnlBottom.BackColor = Color.White;
            pnlBottom.Controls.Add(btnSave);
            pnlBottom.Controls.Add(btnClose);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.FlowDirection = FlowDirection.RightToLeft;
            pnlBottom.Location = new Point(0, 1067);
            pnlBottom.Margin = new Padding(6);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Padding = new Padding(19, 21, 19, 21);
            pnlBottom.Size = new Size(1486, 128);
            pnlBottom.TabIndex = 2;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(76, 175, 80);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(1243, 27);
            btnSave.Margin = new Padding(6);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(199, 75);
            btnSave.TabIndex = 0;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(244, 67, 54);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(1032, 27);
            btnClose.Margin = new Padding(6);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(199, 75);
            btnClose.TabIndex = 1;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += BtnClose_Click;
            // 
            // TabC
            // 
            TabC.Controls.Add(TabSerialNo);
            TabC.Controls.Add(TabLot);
            TabC.Location = new Point(13, 391);
            TabC.Name = "TabC";
            TabC.SelectedIndex = 0;
            TabC.Size = new Size(1461, 200);
            TabC.TabIndex = 3;
            TabC.SelectedIndexChanged += TabC_SelectedIndexChanged;
            // 
            // TabSerialNo
            // 
            TabSerialNo.Controls.Add(DgvTransNos);
            TabSerialNo.Location = new Point(8, 46);
            TabSerialNo.Name = "TabSerialNo";
            TabSerialNo.Padding = new Padding(3);
            TabSerialNo.Size = new Size(1445, 146);
            TabSerialNo.TabIndex = 0;
            TabSerialNo.Text = "Serial No";
            TabSerialNo.UseVisualStyleBackColor = true;
            // 
            // TabLot
            // 
            TabLot.Controls.Add(DgvLot);
            TabLot.Location = new Point(8, 46);
            TabLot.Name = "TabLot";
            TabLot.Padding = new Padding(3);
            TabLot.Size = new Size(1445, 146);
            TabLot.TabIndex = 1;
            TabLot.Text = "LOT No.";
            TabLot.UseVisualStyleBackColor = true;
            // 
            // DgvLot
            // 
            DgvLot.AllowUserToAddRows = false;
            DgvLot.BackgroundColor = Color.White;
            DgvLot.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvLot.GridColor = SystemColors.ControlDark;
            DgvLot.Location = new Point(3, 8);
            DgvLot.Margin = new Padding(6);
            DgvLot.Name = "DgvLot";
            DgvLot.RowHeadersVisible = false;
            DgvLot.RowHeadersWidth = 82;
            DgvLot.Size = new Size(1439, 131);
            DgvLot.TabIndex = 2;
            // 
            // FrmLot
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 224, 192);
            ClientSize = new Size(1486, 1195);
            Controls.Add(TabC);
            Controls.Add(pnlBottom);
            Controls.Add(grpHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(6);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmLot";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmLot";
            Load += FrmLot_Load;
            grpHeader.ResumeLayout(false);
            grpHeader.PerformLayout();
            PnlAutoSrNo.ResumeLayout(false);
            PnlAutoSrNo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DgvTransNos).EndInit();
            pnlBottom.ResumeLayout(false);
            TabC.ResumeLayout(false);
            TabSerialNo.ResumeLayout(false);
            TabLot.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DgvLot).EndInit();
            ResumeLayout(false);
        }

        #endregion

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
        private System.Windows.Forms.FlowLayoutPanel pnlBottom;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private Panel PnlAutoSrNo;
        private TabControl TabC;
        private TabPage TabSerialNo;
        private TabPage TabLot;
        private DataGridView DgvLot;
    }
}
