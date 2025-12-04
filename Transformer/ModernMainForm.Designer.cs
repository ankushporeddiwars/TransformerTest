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
            lblVoltage = new Label();
            lblRating = new Label();
            lblTransformerType = new Label();
            txtVoltage = new TextBox();
            txtRating = new TextBox();
            cmbTransformerType = new ComboBox();
            lblDesignData = new Label();
            tabControl = new TabControl();
            tabWindingResistance = new TabPage();
            tabVoltageRatio = new TabPage();
            tabInsulationResistance = new TabPage();
            tabNoLoadLoss = new TabPage();
            tabLoadLoss = new TabPage();
            tabIOVT = new TabPage();
            pnlActions = new Panel();
            btnClose = new Button();
            btnSave = new Button();
            btnEdit = new Button();
            btnNew = new Button();
            pnlHeader.SuspendLayout();
            pnlDesignData.SuspendLayout();
            tabControl.SuspendLayout();
            pnlActions.SuspendLayout();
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
            btnUtility.Text = "⚙️ Utility ▼";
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
            pnlDesignData.Controls.Add(lblVoltage);
            pnlDesignData.Controls.Add(lblRating);
            pnlDesignData.Controls.Add(lblTransformerType);
            pnlDesignData.Controls.Add(txtVoltage);
            pnlDesignData.Controls.Add(txtRating);
            pnlDesignData.Controls.Add(cmbTransformerType);
            pnlDesignData.Controls.Add(lblDesignData);
            pnlDesignData.Location = new Point(56, 135);
            pnlDesignData.Margin = new Padding(6);
            pnlDesignData.Name = "pnlDesignData";
            pnlDesignData.Size = new Size(1764, 277);
            pnlDesignData.TabIndex = 1;
            // 
            // lblVoltage
            // 
            lblVoltage.AutoSize = true;
            lblVoltage.Font = new Font("Segoe UI", 10F);
            lblVoltage.ForeColor = Color.FromArgb(75, 85, 99);
            lblVoltage.Location = new Point(799, 107);
            lblVoltage.Margin = new Padding(6, 0, 6, 0);
            lblVoltage.Name = "lblVoltage";
            lblVoltage.Size = new Size(148, 37);
            lblVoltage.TabIndex = 5;
            lblVoltage.Text = "Voltage (V)";
            // 
            // lblRating
            // 
            lblRating.AutoSize = true;
            lblRating.Font = new Font("Segoe UI", 10F);
            lblRating.ForeColor = Color.FromArgb(75, 85, 99);
            lblRating.Location = new Point(464, 107);
            lblRating.Margin = new Padding(6, 0, 6, 0);
            lblRating.Name = "lblRating";
            lblRating.Size = new Size(166, 37);
            lblRating.TabIndex = 3;
            lblRating.Text = "Rating (KVA)";
            // 
            // lblTransformerType
            // 
            lblTransformerType.AutoSize = true;
            lblTransformerType.Font = new Font("Segoe UI", 10F);
            lblTransformerType.ForeColor = Color.FromArgb(75, 85, 99);
            lblTransformerType.Location = new Point(37, 107);
            lblTransformerType.Margin = new Padding(6, 0, 6, 0);
            lblTransformerType.Name = "lblTransformerType";
            lblTransformerType.Size = new Size(220, 37);
            lblTransformerType.TabIndex = 1;
            lblTransformerType.Text = "Transformer Type";
            // 
            // txtVoltage
            // 
            txtVoltage.BackColor = Color.FromArgb(248, 250, 252);
            txtVoltage.BorderStyle = BorderStyle.FixedSingle;
            txtVoltage.Font = new Font("Segoe UI", 11F);
            txtVoltage.Location = new Point(873, 181);
            txtVoltage.Margin = new Padding(6);
            txtVoltage.Name = "txtVoltage";
            txtVoltage.Size = new Size(314, 47);
            txtVoltage.TabIndex = 6;
            // 
            // txtRating
            // 
            txtRating.BackColor = Color.FromArgb(248, 250, 252);
            txtRating.BorderStyle = BorderStyle.FixedSingle;
            txtRating.Font = new Font("Segoe UI", 11F);
            txtRating.Location = new Point(501, 181);
            txtRating.Margin = new Padding(6);
            txtRating.Name = "txtRating";
            txtRating.Size = new Size(314, 47);
            txtRating.TabIndex = 4;
            // 
            // cmbTransformerType
            // 
            cmbTransformerType.BackColor = Color.FromArgb(248, 250, 252);
            cmbTransformerType.Font = new Font("Segoe UI", 11F);
            cmbTransformerType.FormattingEnabled = true;
            cmbTransformerType.Items.AddRange(new object[] { "Power Transformer", "Distribution Transformer", "Instrument Transformer" });
            cmbTransformerType.Location = new Point(46, 181);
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
            lblDesignData.Location = new Point(46, 43);
            lblDesignData.Margin = new Padding(6, 0, 6, 0);
            lblDesignData.Name = "lblDesignData";
            lblDesignData.Size = new Size(343, 59);
            lblDesignData.TabIndex = 0;
            lblDesignData.Text = "📋 Design Data";
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabWindingResistance);
            tabControl.Controls.Add(tabVoltageRatio);
            tabControl.Controls.Add(tabInsulationResistance);
            tabControl.Controls.Add(tabNoLoadLoss);
            tabControl.Controls.Add(tabLoadLoss);
            tabControl.Controls.Add(tabIOVT);
            tabControl.Font = new Font("Segoe UI", 10F);
            tabControl.Location = new Point(37, 430);
            tabControl.Margin = new Padding(6);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1764, 853);
            tabControl.TabIndex = 2;
            // 
            // tabWindingResistance
            // 
            tabWindingResistance.BackColor = Color.White;
            tabWindingResistance.Location = new Point(8, 51);
            tabWindingResistance.Margin = new Padding(6);
            tabWindingResistance.Name = "tabWindingResistance";
            tabWindingResistance.Padding = new Padding(6);
            tabWindingResistance.Size = new Size(1748, 794);
            tabWindingResistance.TabIndex = 0;
            tabWindingResistance.Text = "Winding Resistance";
            // 
            // tabVoltageRatio
            // 
            tabVoltageRatio.BackColor = Color.White;
            tabVoltageRatio.Location = new Point(8, 51);
            tabVoltageRatio.Margin = new Padding(6);
            tabVoltageRatio.Name = "tabVoltageRatio";
            tabVoltageRatio.Padding = new Padding(6);
            tabVoltageRatio.Size = new Size(1748, 794);
            tabVoltageRatio.TabIndex = 1;
            tabVoltageRatio.Text = "Voltage Ratio";
            // 
            // tabInsulationResistance
            // 
            tabInsulationResistance.BackColor = Color.White;
            tabInsulationResistance.Location = new Point(8, 51);
            tabInsulationResistance.Margin = new Padding(6);
            tabInsulationResistance.Name = "tabInsulationResistance";
            tabInsulationResistance.Padding = new Padding(6);
            tabInsulationResistance.Size = new Size(1748, 794);
            tabInsulationResistance.TabIndex = 2;
            tabInsulationResistance.Text = "Insulation Resistance";
            // 
            // tabNoLoadLoss
            // 
            tabNoLoadLoss.BackColor = Color.White;
            tabNoLoadLoss.Location = new Point(8, 51);
            tabNoLoadLoss.Margin = new Padding(6);
            tabNoLoadLoss.Name = "tabNoLoadLoss";
            tabNoLoadLoss.Padding = new Padding(6);
            tabNoLoadLoss.Size = new Size(1748, 794);
            tabNoLoadLoss.TabIndex = 3;
            tabNoLoadLoss.Text = "No Load Loss";
            // 
            // tabLoadLoss
            // 
            tabLoadLoss.BackColor = Color.White;
            tabLoadLoss.Location = new Point(8, 51);
            tabLoadLoss.Margin = new Padding(6);
            tabLoadLoss.Name = "tabLoadLoss";
            tabLoadLoss.Padding = new Padding(6);
            tabLoadLoss.Size = new Size(1748, 794);
            tabLoadLoss.TabIndex = 4;
            tabLoadLoss.Text = "Load Loss";
            // 
            // tabIOVT
            // 
            tabIOVT.BackColor = Color.White;
            tabIOVT.Location = new Point(8, 51);
            tabIOVT.Margin = new Padding(6);
            tabIOVT.Name = "tabIOVT";
            tabIOVT.Padding = new Padding(6);
            tabIOVT.Size = new Size(1748, 794);
            tabIOVT.TabIndex = 5;
            tabIOVT.Text = "IOVT & Separate Source Test";
            // 
            // pnlActions
            // 
            pnlActions.BackColor = Color.FromArgb(255, 255, 255);
            pnlActions.Controls.Add(btnClose);
            pnlActions.Controls.Add(btnSave);
            pnlActions.Controls.Add(btnEdit);
            pnlActions.Controls.Add(btnNew);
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
            btnClose.Location = new Point(28, 480);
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
            btnSave.Location = new Point(28, 341);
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
            btnEdit.Location = new Point(28, 203);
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
            btnNew.Location = new Point(28, 64);
            btnNew.Margin = new Padding(6);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(260, 107);
            btnNew.TabIndex = 0;
            btnNew.Text = "➕ New";
            btnNew.UseVisualStyleBackColor = false;
            // 
            // ModernMainForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(2229, 1493);
            Controls.Add(pnlActions);
            Controls.Add(tabControl);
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
            tabControl.ResumeLayout(false);
            pnlActions.ResumeLayout(false);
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
        private Label lblRating;
        private TextBox txtRating;
        private Label lblVoltage;
        private TextBox txtVoltage;
        private TabControl tabControl;
        private TabPage tabWindingResistance;
        private TabPage tabVoltageRatio;
        private TabPage tabInsulationResistance;
        private TabPage tabNoLoadLoss;
        private TabPage tabLoadLoss;
        private TabPage tabIOVT;
        private Panel pnlActions;
        private Button btnNew;
        private Button btnEdit;
        private Button btnSave;
        private Button btnClose;
    }
}