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
            btnAddTrafo = new Button();
            txtAddTrafo = new TextBox();
            lblAddTrafo = new Label();
            txtLotName = new TextBox();
            lblLotName = new Label();
            dtpTestDate = new DateTimePicker();
            lblTestDate = new Label();
            btnGenerate = new Button();
            txtSerialPrefix = new TextBox();
            chkAutoGenerate = new CheckBox();
            txtUnderTest = new TextBox();
            lblUnderTest = new Label();
            txtCompleted = new TextBox();
            lblCompleted = new Label();
            txtTotal = new TextBox();
            lblTotal = new Label();
            lvTransformers = new ListView();
            colSerialNo = new ColumnHeader();
            colLotNo = new ColumnHeader();
            pnlBottom = new FlowLayoutPanel();
            btnSave = new Button();
            btnClose = new Button();
            grpHeader.SuspendLayout();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            // 
            // grpHeader
            // 
            grpHeader.BackColor = Color.White;
            grpHeader.Controls.Add(btnAddTrafo);
            grpHeader.Controls.Add(txtAddTrafo);
            grpHeader.Controls.Add(lblAddTrafo);
            grpHeader.Controls.Add(txtLotName);
            grpHeader.Controls.Add(lblLotName);
            grpHeader.Controls.Add(dtpTestDate);
            grpHeader.Controls.Add(lblTestDate);
            grpHeader.Controls.Add(btnGenerate);
            grpHeader.Controls.Add(txtSerialPrefix);
            grpHeader.Controls.Add(chkAutoGenerate);
            grpHeader.Controls.Add(txtUnderTest);
            grpHeader.Controls.Add(lblUnderTest);
            grpHeader.Controls.Add(txtCompleted);
            grpHeader.Controls.Add(lblCompleted);
            grpHeader.Controls.Add(txtTotal);
            grpHeader.Controls.Add(lblTotal);
            grpHeader.Dock = DockStyle.Top;
            grpHeader.Location = new Point(0, 0);
            grpHeader.Margin = new Padding(6, 6, 6, 6);
            grpHeader.Name = "grpHeader";
            grpHeader.Padding = new Padding(6, 6, 6, 6);
            grpHeader.Size = new Size(1486, 384);
            grpHeader.TabIndex = 0;
            grpHeader.TabStop = false;
            // 
            // btnAddTrafo
            // 
            btnAddTrafo.Location = new Point(1263, 128);
            btnAddTrafo.Margin = new Padding(6, 6, 6, 6);
            btnAddTrafo.Name = "btnAddTrafo";
            btnAddTrafo.Size = new Size(186, 49);
            btnAddTrafo.TabIndex = 15;
            btnAddTrafo.Text = "Ok";
            btnAddTrafo.UseVisualStyleBackColor = true;
            // 
            // txtAddTrafo
            // 
            txtAddTrafo.Location = new Point(1021, 128);
            txtAddTrafo.Margin = new Padding(6, 6, 6, 6);
            txtAddTrafo.Name = "txtAddTrafo";
            txtAddTrafo.Size = new Size(219, 39);
            txtAddTrafo.TabIndex = 14;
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
            // txtLotName
            // 
            txtLotName.Location = new Point(1021, 203);
            txtLotName.Margin = new Padding(6, 6, 6, 6);
            txtLotName.Name = "txtLotName";
            txtLotName.Size = new Size(424, 39);
            txtLotName.TabIndex = 12;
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
            // dtpTestDate
            // 
            dtpTestDate.Format = DateTimePickerFormat.Short;
            dtpTestDate.Location = new Point(1021, 53);
            dtpTestDate.Margin = new Padding(6, 6, 6, 6);
            dtpTestDate.Name = "dtpTestDate";
            dtpTestDate.Size = new Size(424, 39);
            dtpTestDate.TabIndex = 10;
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
            // btnGenerate
            // 
            btnGenerate.Enabled = false;
            btnGenerate.Location = new Point(539, 277);
            btnGenerate.Margin = new Padding(6, 6, 6, 6);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(186, 49);
            btnGenerate.TabIndex = 8;
            btnGenerate.Text = "Generate";
            btnGenerate.UseVisualStyleBackColor = true;
            // 
            // txtSerialPrefix
            // 
            txtSerialPrefix.Enabled = false;
            txtSerialPrefix.Location = new Point(334, 277);
            txtSerialPrefix.Margin = new Padding(6, 6, 6, 6);
            txtSerialPrefix.Name = "txtSerialPrefix";
            txtSerialPrefix.Size = new Size(182, 39);
            txtSerialPrefix.TabIndex = 7;
            // 
            // chkAutoGenerate
            // 
            chkAutoGenerate.AutoSize = true;
            chkAutoGenerate.Location = new Point(37, 282);
            chkAutoGenerate.Margin = new Padding(6, 6, 6, 6);
            chkAutoGenerate.Name = "chkAutoGenerate";
            chkAutoGenerate.Size = new Size(305, 36);
            chkAutoGenerate.TabIndex = 6;
            chkAutoGenerate.Text = "Auto Generate Serial No";
            chkAutoGenerate.UseVisualStyleBackColor = true;
            // 
            // txtUnderTest
            // 
            txtUnderTest.BackColor = Color.White;
            txtUnderTest.Location = new Point(409, 192);
            txtUnderTest.Margin = new Padding(6, 6, 6, 6);
            txtUnderTest.Name = "txtUnderTest";
            txtUnderTest.ReadOnly = true;
            txtUnderTest.Size = new Size(312, 39);
            txtUnderTest.TabIndex = 5;
            txtUnderTest.Text = "0";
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
            // txtCompleted
            // 
            txtCompleted.BackColor = Color.FromArgb(255, 248, 220);
            txtCompleted.Location = new Point(409, 124);
            txtCompleted.Margin = new Padding(6, 6, 6, 6);
            txtCompleted.Name = "txtCompleted";
            txtCompleted.Size = new Size(312, 39);
            txtCompleted.TabIndex = 3;
            txtCompleted.Text = "0";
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
            // txtTotal
            // 
            txtTotal.BackColor = Color.FromArgb(255, 248, 220);
            txtTotal.Location = new Point(409, 53);
            txtTotal.Margin = new Padding(6, 6, 6, 6);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(312, 39);
            txtTotal.TabIndex = 1;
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
            // lvTransformers
            // 
            lvTransformers.BackColor = Color.White;
            lvTransformers.Columns.AddRange(new ColumnHeader[] { colSerialNo, colLotNo });
            lvTransformers.Dock = DockStyle.Fill;
            lvTransformers.FullRowSelect = true;
            lvTransformers.GridLines = true;
            lvTransformers.Location = new Point(0, 384);
            lvTransformers.Margin = new Padding(6, 6, 6, 6);
            lvTransformers.Name = "lvTransformers";
            lvTransformers.Size = new Size(1486, 683);
            lvTransformers.TabIndex = 1;
            lvTransformers.UseCompatibleStateImageBehavior = false;
            lvTransformers.View = View.Details;
            // 
            // colSerialNo
            // 
            colSerialNo.Text = "Serial No";
            colSerialNo.Width = 400;
            // 
            // colLotNo
            // 
            colLotNo.Text = "LOT No.";
            colLotNo.Width = 380;
            // 
            // pnlBottom
            // 
            pnlBottom.BackColor = Color.White;
            pnlBottom.Controls.Add(btnSave);
            pnlBottom.Controls.Add(btnClose);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.FlowDirection = FlowDirection.RightToLeft;
            pnlBottom.Location = new Point(0, 1067);
            pnlBottom.Margin = new Padding(6, 6, 6, 6);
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
            btnSave.Margin = new Padding(6, 6, 6, 6);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(199, 75);
            btnSave.TabIndex = 0;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(244, 67, 54);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(1032, 27);
            btnClose.Margin = new Padding(6, 6, 6, 6);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(199, 75);
            btnClose.TabIndex = 1;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // FrmLot
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 224, 192);
            ClientSize = new Size(1486, 1195);
            Controls.Add(lvTransformers);
            Controls.Add(pnlBottom);
            Controls.Add(grpHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(6, 6, 6, 6);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmLot";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmLot";
            grpHeader.ResumeLayout(false);
            grpHeader.PerformLayout();
            pnlBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpHeader;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.TextBox txtCompleted;
        private System.Windows.Forms.Label lblCompleted;
        private System.Windows.Forms.TextBox txtUnderTest;
        private System.Windows.Forms.Label lblUnderTest;
        private System.Windows.Forms.CheckBox chkAutoGenerate;
        private System.Windows.Forms.TextBox txtSerialPrefix;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.DateTimePicker dtpTestDate;
        private System.Windows.Forms.Label lblTestDate;
        private System.Windows.Forms.TextBox txtLotName;
        private System.Windows.Forms.Label lblLotName;
        private System.Windows.Forms.TextBox txtAddTrafo;
        private System.Windows.Forms.Label lblAddTrafo;
        private System.Windows.Forms.Button btnAddTrafo;
        private System.Windows.Forms.ListView lvTransformers;
        private System.Windows.Forms.ColumnHeader colSerialNo;
        private System.Windows.Forms.ColumnHeader colLotNo;
        private System.Windows.Forms.FlowLayoutPanel pnlBottom;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
    }
}
