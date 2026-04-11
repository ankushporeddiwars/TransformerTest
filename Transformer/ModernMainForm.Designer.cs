namespace Transformer
{
    partial class ModernMainForm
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
            btnLogout = new Button();
            btnReports = new Button();
            btnUtility = new Button();
            btnInstruments = new Button();
            btnMain = new Button();
            lblTitle = new Label();
            pnlContent = new Panel();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlContent
            // 
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 85);
            pnlContent.Name = "pnlContent";
            pnlContent.TabIndex = 2;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(btnLogout);
            pnlHeader.Controls.Add(btnReports);
            pnlHeader.Controls.Add(btnUtility);
            pnlHeader.Controls.Add(btnInstruments);
            pnlHeader.Controls.Add(btnMain);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(6);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(2389, 85);
            pnlHeader.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.BackColor = Color.FromArgb(220, 38, 127);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(2208, 13);
            btnLogout.Margin = new Padding(6);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(150, 50);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "🚪 Logout";
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.FromArgb(234, 88, 12);
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnReports.ForeColor = Color.White;
            btnReports.Location = new Point(610, 13);
            btnReports.Margin = new Padding(6);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(160, 50);
            btnReports.TabIndex = 5;
            btnReports.Text = "🖨️ Reports ▼";
            btnReports.UseVisualStyleBackColor = false;
            btnReports.Click += btnReports_Click;
            // 
            // btnUtility
            // 
            btnUtility.BackColor = Color.FromArgb(168, 85, 247);
            btnUtility.FlatAppearance.BorderSize = 0;
            btnUtility.FlatStyle = FlatStyle.Flat;
            btnUtility.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnUtility.ForeColor = Color.White;
            btnUtility.Location = new Point(420, 13);
            btnUtility.Margin = new Padding(6);
            btnUtility.Name = "btnUtility";
            btnUtility.Size = new Size(170, 50);
            btnUtility.TabIndex = 3;
            btnUtility.Text = "⚙️ Utilities ▼";
            btnUtility.UseVisualStyleBackColor = false;
            btnUtility.Click += btnUtility_Click;
            // 
            // btnInstruments
            // 
            btnInstruments.BackColor = Color.FromArgb(16, 185, 129);
            btnInstruments.FlatAppearance.BorderSize = 0;
            btnInstruments.FlatStyle = FlatStyle.Flat;
            btnInstruments.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnInstruments.ForeColor = Color.White;
            btnInstruments.Location = new Point(200, 13);
            btnInstruments.Margin = new Padding(6);
            btnInstruments.Name = "btnInstruments";
            btnInstruments.Size = new Size(200, 50);
            btnInstruments.TabIndex = 2;
            btnInstruments.Text = "🔧 Instruments ▼";
            btnInstruments.UseVisualStyleBackColor = false;
            btnInstruments.Click += btnInstruments_Click;
            // 
            // btnMain
            // 
            btnMain.BackColor = Color.FromArgb(59, 130, 246);
            btnMain.FlatAppearance.BorderSize = 0;
            btnMain.FlatStyle = FlatStyle.Flat;
            btnMain.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnMain.ForeColor = Color.White;
            btnMain.Location = new Point(30, 13);
            btnMain.Margin = new Padding(6);
            btnMain.Name = "btnMain";
            btnMain.Size = new Size(150, 50);
            btnMain.TabIndex = 1;
            btnMain.Text = "📊 Main ▼";
            btnMain.UseVisualStyleBackColor = false;
            btnMain.Click += btnMain_Click;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top;
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(248, 250, 252);
            lblTitle.Location = new Point(879, 7);
            lblTitle.Margin = new Padding(6, 0, 6, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(740, 72);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "⚡ Transformer Test System";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ModernMainForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(2389, 1493);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Margin = new Padding(6);
            MaximizeBox = false;
            Name = "ModernMainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Transformer Test System - Modern UI";
            WindowState = FormWindowState.Maximized;
            Load += ModernMainForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Panel pnlContent;
        private Label lblTitle;
        private Button btnMain;
        private Button btnInstruments;
        private Button btnUtility;
        private Button btnReports;
        private Button btnLogout;
    }
}