namespace Transformer
{
    partial class ModernMainForm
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
            pnlSidebar = new Panel();
            pnlNavScroll = new Panel();
            lblAppVersion = new Label();
            pnlNavInner = new FlowLayoutPanel();
            pnlLogoDivider = new Panel();
            pnlLogoArea = new Panel();
            lblAppTitle = new Label();
            pnlContent = new Panel();
            btnToggle = new Button();
            pnlSidebar.SuspendLayout();
            pnlNavScroll.SuspendLayout();
            pnlLogoArea.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(15, 23, 42);
            pnlSidebar.Controls.Add(pnlNavScroll);
            pnlSidebar.Controls.Add(pnlLogoDivider);
            pnlSidebar.Controls.Add(pnlLogoArea);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.MinimumSize = new Size(48, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(281, 900);
            pnlSidebar.TabIndex = 1;
            // 
            // pnlNavScroll
            // 
            pnlNavScroll.AutoScroll = true;
            pnlNavScroll.BackColor = Color.FromArgb(15, 23, 42);
            pnlNavScroll.Controls.Add(lblAppVersion);
            pnlNavScroll.Controls.Add(pnlNavInner);
            pnlNavScroll.Dock = DockStyle.Fill;
            pnlNavScroll.Location = new Point(0, 67);
            pnlNavScroll.Name = "pnlNavScroll";
            pnlNavScroll.Size = new Size(281, 833);
            pnlNavScroll.TabIndex = 0;
            // 
            // lblAppVersion
            // 
            lblAppVersion.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblAppVersion.ForeColor = Color.FromArgb(100, 116, 139);
            lblAppVersion.Location = new Point(3, 3);
            lblAppVersion.Name = "lblAppVersion";
            lblAppVersion.Size = new Size(277, 37);
            lblAppVersion.TabIndex = 0;
            lblAppVersion.Text = "TechnoClimb IT Solutions";
            lblAppVersion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlNavInner
            // 
            pnlNavInner.AutoSize = true;
            pnlNavInner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlNavInner.BackColor = Color.FromArgb(15, 23, 42);
            pnlNavInner.FlowDirection = FlowDirection.TopDown;
            pnlNavInner.WrapContents = false;
            pnlNavInner.Location = new Point(0, 66);
            pnlNavInner.Name = "pnlNavInner";
            pnlNavInner.Size = new Size(281, 767);
            pnlNavInner.TabIndex = 0;
            // 
            // pnlLogoDivider
            // 
            pnlLogoDivider.BackColor = Color.FromArgb(30, 41, 59);
            pnlLogoDivider.Dock = DockStyle.Top;
            pnlLogoDivider.Location = new Point(0, 66);
            pnlLogoDivider.Name = "pnlLogoDivider";
            pnlLogoDivider.Size = new Size(281, 1);
            pnlLogoDivider.TabIndex = 1;
            // 
            // pnlLogoArea
            // 
            pnlLogoArea.BackColor = Color.FromArgb(15, 23, 42);
            pnlLogoArea.Controls.Add(lblAppTitle);
            pnlLogoArea.Dock = DockStyle.Top;
            pnlLogoArea.Location = new Point(0, 0);
            pnlLogoArea.Name = "pnlLogoArea";
            pnlLogoArea.Padding = new Padding(16, 0, 16, 0);
            pnlLogoArea.Size = new Size(281, 66);
            pnlLogoArea.TabIndex = 2;
            // 
            // lblAppTitle
            // 
            lblAppTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.Location = new Point(0, 0);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(345, 53);
            lblAppTitle.TabIndex = 1;
            lblAppTitle.Text = "⚡ Transformer Test";
            lblAppTitle.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(248, 250, 252);
            pnlContent.Controls.Add(btnToggle);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(281, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1119, 900);
            pnlContent.TabIndex = 0;
            // 
            // btnToggle
            // 
            btnToggle.BackColor = Color.FromArgb(15, 23, 42);
            btnToggle.Cursor = Cursors.Hand;
            btnToggle.FlatAppearance.BorderSize = 0;
            btnToggle.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.Font = new Font("Segoe UI", 14F);
            btnToggle.ForeColor = Color.White;
            btnToggle.Location = new Point(8, 8);
            btnToggle.Name = "btnToggle";
            btnToggle.Size = new Size(40, 40);
            btnToggle.TabIndex = 0;
            btnToggle.Text = "☰";
            btnToggle.UseVisualStyleBackColor = false;
            // 
            // ModernMainForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1400, 900);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Name = "ModernMainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Transformer Test System";
            WindowState = FormWindowState.Maximized;
            Load += ModernMainForm_Load;
            pnlSidebar.ResumeLayout(false);
            pnlNavScroll.ResumeLayout(false);
            pnlLogoArea.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel  pnlSidebar;
        private Panel  pnlLogoArea;
        private Panel  pnlLogoDivider;
        private Label  lblAppTitle;
        private Label  lblAppVersion;
        private Panel  pnlNavScroll;
        private FlowLayoutPanel pnlNavInner;
        private Panel  pnlContent;
        private Button btnToggle;

        // Compile stubs
        private Panel  pnlNav         => pnlNavInner;
        private Button btnMain        { get; set; }
        private Button btnInstruments { get; set; }
        private Button btnUtility     { get; set; }
        private Button btnReports     { get; set; }
        private Button btnLogout      { get; set; }
        private Label  lblTitle       { get; set; }
    }
}
