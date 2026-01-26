namespace Transformer
{
    partial class TrippingSettingsForm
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
            lblTitle = new Label();
            pnlMain = new Panel();
            pnlSettingsDetails = new Panel();
            chkIsEnabled = new CheckBox();
            txtDescription = new TextBox();
            cmbUnit = new ComboBox();
            txtMaxValue = new TextBox();
            txtMinValue = new TextBox();
            cmbTestType = new ComboBox();
            lblDescription = new Label();
            lblUnit = new Label();
            lblMaxValue = new Label();
            lblMinValue = new Label();
            lblTestType = new Label();
            lblSettingsDetails = new Label();
            pnlSettingsList = new Panel();
            dgvTrippingSettings = new DataGridView();
            lblSettingsList = new Label();
            pnlButtons = new Panel();
            btnCancel = new Button();
            btnDelete = new Button();
            btnSave = new Button();
            btnEdit = new Button();
            btnNew = new Button();
            pnlHeader.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlSettingsDetails.SuspendLayout();
            pnlSettingsList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrippingSettings).BeginInit();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1200, 60);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(200, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "⚠️ Tripping Settings";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(248, 250, 252);
            pnlMain.Controls.Add(pnlSettingsDetails);
            pnlMain.Controls.Add(pnlSettingsList);
            pnlMain.Controls.Add(pnlButtons);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 60);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(20);
            pnlMain.Size = new Size(1200, 640);
            pnlMain.TabIndex = 1;
            // 
            // pnlSettingsDetails
            // 
            pnlSettingsDetails.BackColor = Color.White;
            pnlSettingsDetails.BorderStyle = BorderStyle.FixedSingle;
            pnlSettingsDetails.Controls.Add(chkIsEnabled);
            pnlSettingsDetails.Controls.Add(txtDescription);
            pnlSettingsDetails.Controls.Add(cmbUnit);
            pnlSettingsDetails.Controls.Add(txtMaxValue);
            pnlSettingsDetails.Controls.Add(txtMinValue);
            pnlSettingsDetails.Controls.Add(cmbTestType);
            pnlSettingsDetails.Controls.Add(lblDescription);
            pnlSettingsDetails.Controls.Add(lblUnit);
            pnlSettingsDetails.Controls.Add(lblMaxValue);
            pnlSettingsDetails.Controls.Add(lblMinValue);
            pnlSettingsDetails.Controls.Add(lblTestType);
            pnlSettingsDetails.Controls.Add(lblSettingsDetails);
            pnlSettingsDetails.Location = new Point(620, 20);
            pnlSettingsDetails.Name = "pnlSettingsDetails";
            pnlSettingsDetails.Size = new Size(560, 520);
            pnlSettingsDetails.TabIndex = 2;
            // 
            // chkIsEnabled
            // 
            chkIsEnabled.AutoSize = true;
            chkIsEnabled.Checked = true;
            chkIsEnabled.CheckState = CheckState.Checked;
            chkIsEnabled.Font = new Font("Segoe UI", 10F);
            chkIsEnabled.Location = new Point(150, 380);
            chkIsEnabled.Name = "chkIsEnabled";
            chkIsEnabled.Size = new Size(76, 23);
            chkIsEnabled.TabIndex = 11;
            chkIsEnabled.Text = "Enabled";
            chkIsEnabled.UseVisualStyleBackColor = true;
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Segoe UI", 10F);
            txtDescription.Location = new Point(150, 420);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(350, 60);
            txtDescription.TabIndex = 10;
            // 
            // cmbUnit
            // 
            cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnit.Font = new Font("Segoe UI", 10F);
            cmbUnit.FormattingEnabled = true;
            cmbUnit.Location = new Point(150, 320);
            cmbUnit.Name = "cmbUnit";
            cmbUnit.Size = new Size(350, 25);
            cmbUnit.TabIndex = 9;
            // 
            // txtMaxValue
            // 
            txtMaxValue.Font = new Font("Segoe UI", 10F);
            txtMaxValue.Location = new Point(150, 260);
            txtMaxValue.Name = "txtMaxValue";
            txtMaxValue.Size = new Size(350, 25);
            txtMaxValue.TabIndex = 8;
            // 
            // txtMinValue
            // 
            txtMinValue.Font = new Font("Segoe UI", 10F);
            txtMinValue.Location = new Point(150, 200);
            txtMinValue.Name = "txtMinValue";
            txtMinValue.Size = new Size(350, 25);
            txtMinValue.TabIndex = 7;
            // 
            // cmbTestType
            // 
            cmbTestType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTestType.Font = new Font("Segoe UI", 10F);
            cmbTestType.FormattingEnabled = true;
            cmbTestType.Location = new Point(150, 140);
            cmbTestType.Name = "cmbTestType";
            cmbTestType.Size = new Size(350, 25);
            cmbTestType.TabIndex = 6;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10F);
            lblDescription.Location = new Point(20, 423);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(81, 19);
            lblDescription.TabIndex = 5;
            lblDescription.Text = "Description:";
            // 
            // lblUnit
            // 
            lblUnit.AutoSize = true;
            lblUnit.Font = new Font("Segoe UI", 10F);
            lblUnit.Location = new Point(20, 323);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(36, 19);
            lblUnit.TabIndex = 4;
            lblUnit.Text = "Unit:";
            // 
            // lblMaxValue
            // 
            lblMaxValue.AutoSize = true;
            lblMaxValue.Font = new Font("Segoe UI", 10F);
            lblMaxValue.Location = new Point(20, 263);
            lblMaxValue.Name = "lblMaxValue";
            lblMaxValue.Size = new Size(74, 19);
            lblMaxValue.TabIndex = 3;
            lblMaxValue.Text = "Max Value:";
            // 
            // lblMinValue
            // 
            lblMinValue.AutoSize = true;
            lblMinValue.Font = new Font("Segoe UI", 10F);
            lblMinValue.Location = new Point(20, 203);
            lblMinValue.Name = "lblMinValue";
            lblMinValue.Size = new Size(72, 19);
            lblMinValue.TabIndex = 2;
            lblMinValue.Text = "Min Value:";
            // 
            // lblTestType
            // 
            lblTestType.AutoSize = true;
            lblTestType.Font = new Font("Segoe UI", 10F);
            lblTestType.Location = new Point(20, 143);
            lblTestType.Name = "lblTestType";
            lblTestType.Size = new Size(70, 19);
            lblTestType.TabIndex = 1;
            lblTestType.Text = "Test Type:";
            // 
            // lblSettingsDetails
            // 
            lblSettingsDetails.AutoSize = true;
            lblSettingsDetails.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSettingsDetails.ForeColor = Color.FromArgb(30, 41, 59);
            lblSettingsDetails.Location = new Point(20, 20);
            lblSettingsDetails.Name = "lblSettingsDetails";
            lblSettingsDetails.Size = new Size(127, 21);
            lblSettingsDetails.TabIndex = 0;
            lblSettingsDetails.Text = "Settings Details";
            // 
            // pnlSettingsList
            // 
            pnlSettingsList.BackColor = Color.White;
            pnlSettingsList.BorderStyle = BorderStyle.FixedSingle;
            pnlSettingsList.Controls.Add(dgvTrippingSettings);
            pnlSettingsList.Controls.Add(lblSettingsList);
            pnlSettingsList.Location = new Point(20, 20);
            pnlSettingsList.Name = "pnlSettingsList";
            pnlSettingsList.Size = new Size(580, 520);
            pnlSettingsList.TabIndex = 1;
            // 
            // dgvTrippingSettings
            // 
            dgvTrippingSettings.AllowUserToAddRows = false;
            dgvTrippingSettings.AllowUserToDeleteRows = false;
            dgvTrippingSettings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTrippingSettings.BackgroundColor = Color.White;
            dgvTrippingSettings.BorderStyle = BorderStyle.None;
            dgvTrippingSettings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTrippingSettings.Location = new Point(20, 60);
            dgvTrippingSettings.MultiSelect = false;
            dgvTrippingSettings.Name = "dgvTrippingSettings";
            dgvTrippingSettings.ReadOnly = true;
            dgvTrippingSettings.RowHeadersVisible = false;
            dgvTrippingSettings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTrippingSettings.Size = new Size(540, 440);
            dgvTrippingSettings.TabIndex = 1;
            // 
            // lblSettingsList
            // 
            lblSettingsList.AutoSize = true;
            lblSettingsList.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSettingsList.ForeColor = Color.FromArgb(30, 41, 59);
            lblSettingsList.Location = new Point(20, 20);
            lblSettingsList.Name = "lblSettingsList";
            lblSettingsList.Size = new Size(102, 21);
            lblSettingsList.TabIndex = 0;
            lblSettingsList.Text = "Settings List";
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Controls.Add(btnDelete);
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Controls.Add(btnEdit);
            pnlButtons.Controls.Add(btnNew);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(20, 560);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(1160, 60);
            pnlButtons.TabIndex = 0;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(107, 114, 128);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(640, 10);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 40);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "❌ Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(220, 38, 127);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(500, 10);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 40);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "🗑️ Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(16, 185, 129);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(360, 10);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 40);
            btnSave.TabIndex = 2;
            btnSave.Text = "💾 Save";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(59, 130, 246);
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(220, 10);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(120, 40);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "✏️ Edit";
            btnEdit.UseVisualStyleBackColor = false;
            // 
            // btnNew
            // 
            btnNew.BackColor = Color.FromArgb(168, 85, 247);
            btnNew.FlatAppearance.BorderSize = 0;
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNew.ForeColor = Color.White;
            btnNew.Location = new Point(80, 10);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(120, 40);
            btnNew.TabIndex = 0;
            btnNew.Text = "➕ New";
            btnNew.UseVisualStyleBackColor = false;
            // 
            // TrippingSettingsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 700);
            Controls.Add(pnlMain);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "TrippingSettingsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tripping Settings - Transformer Test System";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlSettingsDetails.ResumeLayout(false);
            pnlSettingsDetails.PerformLayout();
            pnlSettingsList.ResumeLayout(false);
            pnlSettingsList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrippingSettings).EndInit();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Label lblTitle;
        private Panel pnlMain;
        private Panel pnlSettingsList;
        private DataGridView dgvTrippingSettings;
        private Label lblSettingsList;
        private Panel pnlSettingsDetails;
        private Label lblSettingsDetails;
        private Label lblTestType;
        private Label lblMinValue;
        private Label lblMaxValue;
        private Label lblUnit;
        private Label lblDescription;
        private ComboBox cmbTestType;
        private TextBox txtMinValue;
        private TextBox txtMaxValue;
        private ComboBox cmbUnit;
        private TextBox txtDescription;
        private CheckBox chkIsEnabled;
        private Panel pnlButtons;
        private Button btnNew;
        private Button btnEdit;
        private Button btnSave;
        private Button btnDelete;
        private Button btnCancel;
    }
}