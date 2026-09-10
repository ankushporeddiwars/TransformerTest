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
            txtCustomer = new TextBox();
            grpLot = new GroupBox();
            lblLot = new Label();
            cmbLot = new ComboBox();
            grpSerialNo = new GroupBox();
            lstSrNo = new ListBox();
            btnPrint = new Button();
            pnlHeader.SuspendLayout();
            pnlMain.SuspendLayout();
            grpCustomer.SuspendLayout();
            grpLot.SuspendLayout();
            grpSerialNo.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(67, 160, 71);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnClose);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(3, 64);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1182, 42);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(16, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(136, 21);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Report Selection";
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.FromArgb(244, 67, 54);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(1049, 7);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(117, 29);
            btnClose.TabIndex = 1;
            btnClose.Text = "✖ Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(bClose);
            pnlMain.Controls.Add(grpCustomer);
            pnlMain.Controls.Add(grpLot);
            pnlMain.Controls.Add(grpSerialNo);
            pnlMain.Controls.Add(btnPrint);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(3, 106);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(12);
            pnlMain.Size = new Size(1182, 679);
            pnlMain.TabIndex = 1;
            // 
            // bClose
            // 
            bClose.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            bClose.Location = new Point(911, 264);
            bClose.Name = "bClose";
            bClose.Size = new Size(147, 40);
            bClose.TabIndex = 5;
            bClose.Text = "✖  Close";
            bClose.UseVisualStyleBackColor = true;
            bClose.Click += btnClose_Click;
            // 
            // grpCustomer
            // 
            grpCustomer.Controls.Add(lblCustomer);
            grpCustomer.Controls.Add(txtCustomer);
            grpCustomer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpCustomer.Location = new Point(81, 7);
            grpCustomer.Name = "grpCustomer";
            grpCustomer.Size = new Size(758, 64);
            grpCustomer.TabIndex = 0;
            grpCustomer.TabStop = false;
            grpCustomer.Text = "Customer";
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Font = new Font("Segoe UI", 10F);
            lblCustomer.Location = new Point(12, 26);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(115, 19);
            lblCustomer.TabIndex = 0;
            lblCustomer.Text = "Select Customer :";
            // 
            // txtCustomer
            //
            txtCustomer.Font = new Font("Segoe UI", 10F);
            txtCustomer.Location = new Point(230, 23);
            txtCustomer.Name = "txtCustomer";
            txtCustomer.Size = new Size(420, 25);
            txtCustomer.TabIndex = 1;
            txtCustomer.Text = "Select One";
            // Search/select behaviour (placeholder, autocomplete suggestion list, dropdown
            // button) is wired up at runtime in InitializeCustomerSearchBox() — see FrmReportSelection.cs.
            // 
            // grpLot
            // 
            grpLot.Controls.Add(lblLot);
            grpLot.Controls.Add(cmbLot);
            grpLot.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpLot.Location = new Point(81, 78);
            grpLot.Name = "grpLot";
            grpLot.Size = new Size(758, 64);
            grpLot.TabIndex = 2;
            grpLot.TabStop = false;
            grpLot.Text = "Lot";
            // 
            // lblLot
            // 
            lblLot.AutoSize = true;
            lblLot.Font = new Font("Segoe UI", 10F);
            lblLot.Location = new Point(12, 26);
            lblLot.Name = "lblLot";
            lblLot.Size = new Size(75, 19);
            lblLot.TabIndex = 0;
            lblLot.Text = "Select Lot :";
            // 
            // cmbLot
            // 
            cmbLot.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLot.Enabled = false;
            cmbLot.Font = new Font("Segoe UI", 10F);
            cmbLot.Location = new Point(230, 23);
            cmbLot.Name = "cmbLot";
            cmbLot.Size = new Size(420, 25);
            cmbLot.TabIndex = 1;
            cmbLot.SelectedIndexChanged += cmbLot_SelectedIndexChanged;
            // 
            // grpSerialNo
            // 
            grpSerialNo.Controls.Add(lstSrNo);
            grpSerialNo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpSerialNo.Location = new Point(81, 149);
            grpSerialNo.Name = "grpSerialNo";
            grpSerialNo.Size = new Size(758, 430);
            grpSerialNo.TabIndex = 3;
            grpSerialNo.TabStop = false;
            grpSerialNo.Text = "Serial Number";
            // 
            // lstSrNo
            // 
            lstSrNo.Dock = DockStyle.Fill;
            lstSrNo.Font = new Font("Segoe UI", 10F);
            lstSrNo.ItemHeight = 17;
            lstSrNo.Location = new Point(3, 21);
            lstSrNo.Name = "lstSrNo";
            lstSrNo.Size = new Size(752, 406);
            lstSrNo.TabIndex = 2;
            lstSrNo.Click += lstSrNo_Click;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.FromArgb(67, 160, 71);
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(911, 196);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(147, 40);
            btnPrint.TabIndex = 4;
            btnPrint.Text = "⎙  Print";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // FrmReportSelection
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1188, 788);
            Controls.Add(pnlMain);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 10F);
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
            grpLot.ResumeLayout(false);
            grpLot.PerformLayout();
            grpSerialNo.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Label lblTitle;
        private Button btnClose;
        private Panel pnlMain;
        private GroupBox grpCustomer;
        private Label lblCustomer;
        private TextBox txtCustomer;
        private GroupBox grpLot;
        private Label lblLot;
        private ComboBox cmbLot;
        private GroupBox grpSerialNo;
        private ListBox lstSrNo;
        private Button btnPrint;
        private Button bClose;
    }
}
