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
            pnlSidebar    = new Panel();
            pnlLogoArea   = new Panel();
            pnlLogoDivider = new Panel();
            lblAppTitle   = new Label();
            lblAppVersion = new Label();
            pnlNavScroll  = new Panel();
            pnlNavInner   = new FlowLayoutPanel();
            pnlContent    = new Panel();

            pnlSidebar.SuspendLayout();
            pnlLogoArea.SuspendLayout();
            pnlNavScroll.SuspendLayout();
            SuspendLayout();

            // ── Sidebar outer shell ──────────────────────────────────────────
            // Spec: Panel, Dock=Left, Width=220
            pnlSidebar.BackColor   = Color.FromArgb(15, 23, 42);   // #0F172A
            pnlSidebar.Dock        = DockStyle.Left;
            pnlSidebar.Name        = "pnlSidebar";
            pnlSidebar.Width       = 260;
            pnlSidebar.MinimumSize = new Size(48, 0);
            pnlSidebar.Padding     = Padding.Empty;
            // Dock=Fill child must be added BEFORE Dock=Top children
            pnlSidebar.Controls.Add(pnlNavScroll);
            pnlSidebar.Controls.Add(pnlLogoDivider);
            pnlSidebar.Controls.Add(pnlLogoArea);

            // ── Logo / app title area ────────────────────────────────────────
            pnlLogoArea.BackColor = Color.FromArgb(15, 23, 42);
            pnlLogoArea.Dock      = DockStyle.Top;
            pnlLogoArea.Height    = 72;
            pnlLogoArea.Name      = "pnlLogoArea";
            pnlLogoArea.Padding   = new Padding(16, 0, 16, 0);
            pnlLogoArea.Controls.Add(lblAppVersion);
            pnlLogoArea.Controls.Add(lblAppTitle);

            lblAppTitle.AutoSize  = false;
            lblAppTitle.Dock      = DockStyle.Top;
            lblAppTitle.Font      = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.Height    = 44;
            lblAppTitle.Name      = "lblAppTitle";
            lblAppTitle.Text      = "⚡ Transformer Test";
            lblAppTitle.TextAlign = ContentAlignment.BottomLeft;

            lblAppVersion.AutoSize  = false;
            lblAppVersion.Dock      = DockStyle.Top;
            lblAppVersion.Font      = new Font("Segoe UI", 8F);
            lblAppVersion.ForeColor = Color.FromArgb(100, 116, 139);  // #64748B
            lblAppVersion.Height    = 20;
            lblAppVersion.Name      = "lblAppVersion";
            lblAppVersion.Text      = "TechnoClimb IT Solutions";
            lblAppVersion.TextAlign = ContentAlignment.TopLeft;

            // ── Thin divider line below logo ─────────────────────────────────
            pnlLogoDivider.BackColor = Color.FromArgb(30, 41, 59);   // #1E293B
            pnlLogoDivider.Dock      = DockStyle.Top;
            pnlLogoDivider.Height    = 1;
            pnlLogoDivider.Name      = "pnlLogoDivider";

            // ── Scroll wrapper — plain Panel with AutoScroll ─────────────────
            // This is the key fix: AutoScroll on a plain Panel, not FlowLayoutPanel
            pnlNavScroll.AutoScroll = true;
            pnlNavScroll.BackColor  = Color.FromArgb(15, 23, 42);
            pnlNavScroll.Dock       = DockStyle.Fill;
            pnlNavScroll.Name       = "pnlNavScroll";
            pnlNavScroll.Padding    = Padding.Empty;
            pnlNavScroll.Controls.Add(pnlNavInner);

            // ── Inner FlowLayoutPanel — grows downward, never wraps ──────────
            // Dock=Top so it anchors to top of scroll panel and grows with content
            pnlNavInner.AutoSize      = true;
            pnlNavInner.AutoSizeMode  = AutoSizeMode.GrowAndShrink;
            pnlNavInner.BackColor     = Color.FromArgb(15, 23, 42);
            pnlNavInner.Dock          = DockStyle.Top;
            pnlNavInner.FlowDirection = FlowDirection.TopDown;
            pnlNavInner.Name          = "pnlNavInner";
            pnlNavInner.Padding       = new Padding(0, 8, 0, 24);
            pnlNavInner.WrapContents  = false;
            pnlNavInner.Width         = 260;

            // ── Content area ─────────────────────────────────────────────────
            pnlContent.BackColor = Color.FromArgb(248, 250, 252);
            pnlContent.Dock      = DockStyle.Fill;
            pnlContent.Name      = "pnlContent";

            // ── Form ─────────────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode       = AutoScaleMode.Font;
            BackColor           = Color.FromArgb(248, 250, 252);
            ClientSize          = new Size(1400, 900);
            Controls.Add(pnlContent);    // Fill — first
            Controls.Add(pnlSidebar);    // Left  — second
            Name          = "ModernMainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text          = "Transformer Test System";
            WindowState   = FormWindowState.Maximized;
            Load         += ModernMainForm_Load;

            pnlNavScroll.ResumeLayout(false);
            pnlLogoArea.ResumeLayout(false);
            pnlSidebar.ResumeLayout(false);
            ResumeLayout(false);
        }

        // ── Designer fields ───────────────────────────────────────────────────
        private Panel           pnlSidebar;
        private Panel           pnlLogoArea;
        private Panel           pnlLogoDivider;
        private Label           lblAppTitle;
        private Label           lblAppVersion;
        private Panel           pnlNavScroll;
        private FlowLayoutPanel pnlNavInner;
        private Panel           pnlContent;

        // Compile stubs (no longer used but kept to avoid reference errors)
        private FlowLayoutPanel pnlNav        => pnlNavInner;
        private Button          btnMain       { get; set; }
        private Button          btnInstruments{ get; set; }
        private Button          btnUtility    { get; set; }
        private Button          btnReports    { get; set; }
        private Button          btnLogout     { get; set; }
        private Label           lblTitle      { get; set; }
    }
}
