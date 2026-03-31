using Microsoft.Reporting.WinForms;

namespace Transformer
{
    partial class ReportPreviewForm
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
            reportViewer = new ReportViewer();
            pnlToolbar = new Panel();
            btnPrint = new Button();
            btnClose = new Button();
            lblTitle = new Label();
            pnlToolbar.SuspendLayout();
            SuspendLayout();
            //
            // pnlToolbar
            //
            pnlToolbar.BackColor = Color.FromArgb(30, 41, 59);
            pnlToolbar.Controls.Add(lblTitle);
            pnlToolbar.Controls.Add(btnPrint);
            pnlToolbar.Controls.Add(btnClose);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Height = 60;
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.TabIndex = 0;
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(16, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Report Preview";
            lblTitle.TabIndex = 0;
            //
            // btnPrint
            //
            btnPrint.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPrint.BackColor = Color.FromArgb(16, 185, 129);
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(900, 10);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(130, 40);
            btnPrint.TabIndex = 1;
            btnPrint.Text = "🖨️ Print";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            //
            // btnClose
            //
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.FromArgb(220, 38, 127);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(1050, 10);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(130, 40);
            btnClose.TabIndex = 2;
            btnClose.Text = "✖ Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            //
            // reportViewer
            //
            reportViewer.Dock = DockStyle.Fill;
            reportViewer.Location = new Point(0, 60);
            reportViewer.Name = "reportViewer";
            reportViewer.TabIndex = 3;
            //
            // ReportPreviewForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 800);
            Controls.Add(reportViewer);
            Controls.Add(pnlToolbar);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(900, 600);
            Name = "ReportPreviewForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Report Preview";
            WindowState = FormWindowState.Maximized;
            Load += ReportPreviewForm_Load;
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlToolbar;
        private Label lblTitle;
        private Button btnPrint;
        private Button btnClose;
        private ReportViewer reportViewer;
    }
}
