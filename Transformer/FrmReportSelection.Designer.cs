namespace Transformer
{
    partial class FrmReportSelection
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
            btnClose = new Button();
            pnlMain = new Panel();
            bClose = new Button();
            grpCustomer = new GroupBox();
            lblCustomer = new Label();
            cmbCustomer = new ComboBox();
            grpSerialNo = new GroupBox();
            lstSrNo = new ListBox();
            btnPrint = new Button();
            pnlHeader.SuspendLayout();
            pnlMain.SuspendLayout();
            grpCustomer.SuspendLayout();
            grpSerialNo.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnClose);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1188, 60);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(16, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(268, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Report Selection";
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.FromArgb(220, 38, 127);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(1092, 7);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(80, 45);
            btnClose.TabIndex = 1;
            btnClose.Text = "✖ Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(bClose);
            pnlMain.Controls.Add(grpCustomer);
            pnlMain.Controls.Add(grpSerialNo);
            pnlMain.Controls.Add(btnPrint);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 60);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(12);
            pnlMain.Size = new Size(1188, 815);
            pnlMain.TabIndex = 1;
            // 
            // bClose
            // 
            bClose.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            bClose.Location = new Point(423, 687);
            bClose.Name = "bClose";
            bClose.Size = new Size(147, 63);
            bClose.TabIndex = 5;
            bClose.Text = "Close";
            bClose.UseVisualStyleBackColor = true;
            bClose.Click += btnClose_Click;
            // 
            // grpCustomer
            // 
            grpCustomer.Controls.Add(lblCustomer);
            grpCustomer.Controls.Add(cmbCustomer);
            grpCustomer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpCustomer.Location = new Point(81, 12);
            grpCustomer.Name = "grpCustomer";
            grpCustomer.Size = new Size(1000, 82);
            grpCustomer.TabIndex = 0;
            grpCustomer.TabStop = false;
            grpCustomer.Text = "Customer";
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Font = new Font("Segoe UI", 10F);
            lblCustomer.Location = new Point(12, 32);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(221, 37);
            lblCustomer.TabIndex = 0;
            lblCustomer.Text = "Select Customer :";
            // 
            // cmbCustomer
            // 
            cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomer.Font = new Font("Segoe UI", 10F);
            cmbCustomer.Location = new Point(230, 29);
            cmbCustomer.Name = "cmbCustomer";
            cmbCustomer.Size = new Size(420, 45);
            cmbCustomer.TabIndex = 1;
            cmbCustomer.SelectedIndexChanged += cmbCustomer_SelectedIndexChanged;
            // 
            // grpSerialNo
            // 
            grpSerialNo.Controls.Add(lstSrNo);
            grpSerialNo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpSerialNo.Location = new Point(81, 92);
            grpSerialNo.Name = "grpSerialNo";
            grpSerialNo.Size = new Size(1000, 525);
            grpSerialNo.TabIndex = 1;
            grpSerialNo.TabStop = false;
            grpSerialNo.Text = "Serial Number";
            // 
            // lstSrNo
            // 
            lstSrNo.Dock = DockStyle.Fill;
            lstSrNo.Font = new Font("Segoe UI", 10F);
            lstSrNo.ItemHeight = 37;
            lstSrNo.Location = new Point(3, 39);
            lstSrNo.Name = "lstSrNo";
            lstSrNo.Size = new Size(994, 483);
            lstSrNo.TabIndex = 2;
            lstSrNo.Click += lstSrNo_Click;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.FromArgb(16, 185, 129);
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(575, 687);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(147, 63);
            btnPrint.TabIndex = 4;
            btnPrint.Text = "🖨️ Print";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // FrmReportSelection
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1188, 875);
            Controls.Add(pnlMain);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmReportSelection";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Report Selection";
            Load += FrmReportSelection_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlMain.ResumeLayout(false);
            grpCustomer.ResumeLayout(false);
            grpCustomer.PerformLayout();
            grpSerialNo.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Label lblTitle;
        private Button btnClose;
        private Panel pnlMain;
        private GroupBox grpCustomer;
        private Label lblCustomer;
        private ComboBox cmbCustomer;
        private GroupBox grpSerialNo;
        private ListBox lstSrNo;
        private Button btnPrint;
        private Button bClose;
    }
}
