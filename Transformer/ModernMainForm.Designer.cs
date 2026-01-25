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
            btnUtility = new Button();
            btnInstruments = new Button();
            btnMain = new Button();
            lblTitle = new Label();
            pnlDesignData = new Panel();
            dgvVoltageRatio = new DataGridView();
            lblTransformerType = new Label();
            cmbTransformerType = new ComboBox();
            lblDesignData = new Label();
            pnlActions = new Panel();
            btnClose = new Button();
            btnSave = new Button();
            btnEdit = new Button();
            btnNew = new Button();
            dgvWindingResistance = new DataGridView();
            pnlHeader.SuspendLayout();
            pnlDesignData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVoltageRatio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvWindingResistance).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(btnLogout);
            pnlHeader.Controls.Add(btnUtility);
            pnlHeader.Controls.Add(btnInstruments);
            pnlHeader.Controls.Add(btnMain);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(6);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(2229, 85);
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
            btnLogout.Location = new Point(2048, 13);
            btnLogout.Margin = new Padding(6);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(150, 50);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "🚪 Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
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
            lblTitle.Location = new Point(799, 7);
            lblTitle.Margin = new Padding(6, 0, 6, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(740, 72);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "⚡ Transformer Test System";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlDesignData
            // 
            pnlDesignData.BackColor = Color.FromArgb(255, 255, 255);
            pnlDesignData.Controls.Add(btnClose);
            pnlDesignData.Controls.Add(dgvWindingResistance);
            pnlDesignData.Controls.Add(btnSave);
            pnlDesignData.Controls.Add(dgvVoltageRatio);
            pnlDesignData.Controls.Add(btnEdit);
            pnlDesignData.Controls.Add(lblTransformerType);
            pnlDesignData.Controls.Add(btnNew);
            pnlDesignData.Controls.Add(cmbTransformerType);
            pnlDesignData.Controls.Add(lblDesignData);
            pnlDesignData.Location = new Point(56, 97);
            pnlDesignData.Margin = new Padding(6);
            pnlDesignData.Name = "pnlDesignData";
            pnlDesignData.Size = new Size(1764, 1381);
            pnlDesignData.TabIndex = 1;
            // 
            // dgvVoltageRatio
            // 
            dgvVoltageRatio.AllowUserToAddRows = false;
            dgvVoltageRatio.AllowUserToDeleteRows = false;
            dgvVoltageRatio.AllowUserToResizeRows = false;
            dgvVoltageRatio.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVoltageRatio.BackgroundColor = Color.White;
            dgvVoltageRatio.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVoltageRatio.EnableHeadersVisualStyles = false;
            dgvVoltageRatio.Font = new Font("Segoe UI", 10F);
            dgvVoltageRatio.GridColor = Color.LightGray;
            dgvVoltageRatio.Location = new Point(17, 193);
            dgvVoltageRatio.MultiSelect = false;
            dgvVoltageRatio.Name = "dgvVoltageRatio";
            dgvVoltageRatio.ReadOnly = true;
            dgvVoltageRatio.RowHeadersVisible = false;
            dgvVoltageRatio.RowHeadersWidth = 82;
            dgvVoltageRatio.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVoltageRatio.Size = new Size(598, 179);
            dgvVoltageRatio.TabIndex = 3;
            // 
            // lblTransformerType
            // 
            lblTransformerType.AutoSize = true;
            lblTransformerType.Font = new Font("Segoe UI", 10F);
            lblTransformerType.ForeColor = Color.FromArgb(75, 85, 99);
            lblTransformerType.Location = new Point(37, 107);
            lblTransformerType.Margin = new Padding(6, 0, 6, 0);
            lblTransformerType.Name = "lblTransformerType";
            lblTransformerType.Size = new Size(144, 37);
            lblTransformerType.TabIndex = 1;
            lblTransformerType.Text = "Serial No. :";
            // 
            // cmbTransformerType
            // 
            cmbTransformerType.BackColor = Color.FromArgb(248, 250, 252);
            cmbTransformerType.Font = new Font("Segoe UI", 11F);
            cmbTransformerType.FormattingEnabled = true;
            cmbTransformerType.Items.AddRange(new object[] { "Power Transformer", "Distribution Transformer", "Instrument Transformer" });
            cmbTransformerType.Location = new Point(193, 102);
            cmbTransformerType.Margin = new Padding(6);
            cmbTransformerType.Name = "cmbTransformerType";
            cmbTransformerType.Size = new Size(405, 48);
            cmbTransformerType.TabIndex = 2;
            // 
            // lblDesignData
            // 
            lblDesignData.AutoSize = true;
            lblDesignData.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblDesignData.ForeColor = Color.FromArgb(30, 41, 59);
            lblDesignData.Location = new Point(726, 16);
            lblDesignData.Margin = new Padding(6, 0, 6, 0);
            lblDesignData.Name = "lblDesignData";
            lblDesignData.Size = new Size(487, 59);
            lblDesignData.TabIndex = 0;
            lblDesignData.Text = "View Transformer Data";
            // 
            // pnlActions
            // 
            pnlActions.BackColor = Color.FromArgb(255, 255, 255);
            pnlActions.Location = new Point(1857, 135);
            pnlActions.Margin = new Padding(6);
            pnlActions.Name = "pnlActions";
            pnlActions.Size = new Size(316, 1131);
            pnlActions.TabIndex = 3;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(220, 38, 127);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(1304, 1178);
            btnClose.Margin = new Padding(6);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(260, 107);
            btnClose.TabIndex = 3;
            btnClose.Text = "❌ Close";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(168, 85, 247);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(1008, 1178);
            btnSave.Margin = new Padding(6);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(260, 107);
            btnSave.TabIndex = 2;
            btnSave.Text = "💾 Save";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(59, 130, 246);
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(706, 1178);
            btnEdit.Margin = new Padding(6);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(260, 107);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "✏️ Edit";
            btnEdit.UseVisualStyleBackColor = false;
            // 
            // btnNew
            // 
            btnNew.BackColor = Color.FromArgb(16, 185, 129);
            btnNew.FlatAppearance.BorderSize = 0;
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnNew.ForeColor = Color.White;
            btnNew.Location = new Point(400, 1178);
            btnNew.Margin = new Padding(6);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(260, 107);
            btnNew.TabIndex = 0;
            btnNew.Text = "➕ New";
            btnNew.UseVisualStyleBackColor = false;
            // 
            // dgvWindingResistance
            // 
            dgvWindingResistance.AllowUserToAddRows = false;
            dgvWindingResistance.AllowUserToDeleteRows = false;
            dgvWindingResistance.AllowUserToResizeRows = false;
            dgvWindingResistance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWindingResistance.BackgroundColor = Color.White;
            dgvWindingResistance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWindingResistance.EnableHeadersVisualStyles = false;
            dgvWindingResistance.Font = new Font("Segoe UI", 10F);
            dgvWindingResistance.GridColor = Color.LightGray;
            dgvWindingResistance.Location = new Point(17, 446);
            dgvWindingResistance.MultiSelect = false;
            dgvWindingResistance.Name = "dgvWindingResistance";
            dgvWindingResistance.ReadOnly = true;
            dgvWindingResistance.RowHeadersVisible = false;
            dgvWindingResistance.RowHeadersWidth = 82;
            dgvWindingResistance.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWindingResistance.Size = new Size(598, 179);
            dgvWindingResistance.TabIndex = 3;
            // 
            // ModernMainForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(2229, 1493);
            Controls.Add(pnlActions);
            Controls.Add(pnlDesignData);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(6);
            MaximizeBox = false;
            Name = "ModernMainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Transformer Test System - Modern UI";
            WindowState = FormWindowState.Maximized;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlDesignData.ResumeLayout(false);
            pnlDesignData.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVoltageRatio).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvWindingResistance).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Label lblTitle;
        private Button btnMain;
        private Button btnInstruments;
        private Button btnUtility;
        private Button btnLogout;
        private Panel pnlDesignData;
        private Label lblDesignData;
        private Label lblTransformerType;
        private ComboBox cmbTransformerType;
        private Panel pnlActions;
        private Button btnNew;
        private Button btnEdit;
        private Button btnSave;
        private Button btnClose;
        private DataGridView dgvVoltageRatio;
        private DataGridView dgvWindingResistance;
    }
}