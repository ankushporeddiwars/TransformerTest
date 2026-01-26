namespace Transformer
{
    partial class InstrumentSettingsForm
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
            pnlInstrumentDetails = new Panel();
            dtpCalibrationDue = new DateTimePicker();
            dtpCalibrationDate = new DateTimePicker();
            chkIsEnabled = new CheckBox();
            txtTimeout = new TextBox();
            cmbStopBits = new ComboBox();
            cmbParity = new ComboBox();
            txtDataBits = new TextBox();
            cmbBaudRate = new ComboBox();
            cmbComPort = new ComboBox();
            txtConnectionString = new TextBox();
            cmbInstrumentType = new ComboBox();
            txtInstrumentName = new TextBox();
            lblCalibrationDue = new Label();
            lblCalibrationDate = new Label();
            lblTimeout = new Label();
            lblStopBits = new Label();
            lblParity = new Label();
            lblDataBits = new Label();
            lblBaudRate = new Label();
            lblComPort = new Label();
            lblConnectionString = new Label();
            lblInstrumentType = new Label();
            lblInstrumentName = new Label();
            lblInstrumentDetails = new Label();
            pnlInstrumentList = new Panel();
            dgvInstrumentSettings = new DataGridView();
            lblInstrumentList = new Label();
            pnlButtons = new Panel();
            btnCancel = new Button();
            btnDelete = new Button();
            btnSave = new Button();
            btnEdit = new Button();
            btnNew = new Button();
            pnlHeader.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlInstrumentDetails.SuspendLayout();
            pnlInstrumentList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInstrumentSettings).BeginInit();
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
            pnlHeader.Size = new Size(1400, 60);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(250, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🔧 Instrument Settings";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(248, 250, 252);
            pnlMain.Controls.Add(pnlInstrumentDetails);
            pnlMain.Controls.Add(pnlInstrumentList);
            pnlMain.Controls.Add(pnlButtons);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 60);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(20);
            pnlMain.Size = new Size(1400, 740);
            pnlMain.TabIndex = 1;
            // 
            // pnlInstrumentDetails
            // 
            pnlInstrumentDetails.BackColor = Color.White;
            pnlInstrumentDetails.BorderStyle = BorderStyle.FixedSingle;
            pnlInstrumentDetails.Controls.Add(dtpCalibrationDue);
            pnlInstrumentDetails.Controls.Add(dtpCalibrationDate);
            pnlInstrumentDetails.Controls.Add(chkIsEnabled);
            pnlInstrumentDetails.Controls.Add(txtTimeout);
            pnlInstrumentDetails.Controls.Add(cmbStopBits);
            pnlInstrumentDetails.Controls.Add(cmbParity);
            pnlInstrumentDetails.Controls.Add(txtDataBits);
            pnlInstrumentDetails.Controls.Add(cmbBaudRate);
            pnlInstrumentDetails.Controls.Add(cmbComPort);
            pnlInstrumentDetails.Controls.Add(txtConnectionString);
            pnlInstrumentDetails.Controls.Add(cmbInstrumentType);
            pnlInstrumentDetails.Controls.Add(txtInstrumentName);
            pnlInstrumentDetails.Controls.Add(lblCalibrationDue);
            pnlInstrumentDetails.Controls.Add(lblCalibrationDate);
            pnlInstrumentDetails.Controls.Add(lblTimeout);
            pnlInstrumentDetails.Controls.Add(lblStopBits);
            pnlInstrumentDetails.Controls.Add(lblParity);
            pnlInstrumentDetails.Controls.Add(lblDataBits);
            pnlInstrumentDetails.Controls.Add(lblBaudRate);
            pnlInstrumentDetails.Controls.Add(lblComPort);
            pnlInstrumentDetails.Controls.Add(lblConnectionString);
            pnlInstrumentDetails.Controls.Add(lblInstrumentType);
            pnlInstrumentDetails.Controls.Add(lblInstrumentName);
            pnlInstrumentDetails.Controls.Add(lblInstrumentDetails);
            pnlInstrumentDetails.Location = new Point(720, 20);
            pnlInstrumentDetails.Name = "pnlInstrumentDetails";
            pnlInstrumentDetails.Size = new Size(660, 620);
            pnlInstrumentDetails.TabIndex = 2;
            // 
            // dtpCalibrationDue
            // 
            dtpCalibrationDue.Font = new Font("Segoe UI", 10F);
            dtpCalibrationDue.Format = DateTimePickerFormat.Short;
            dtpCalibrationDue.Location = new Point(180, 540);
            dtpCalibrationDue.Name = "dtpCalibrationDue";
            dtpCalibrationDue.Size = new Size(200, 25);
            dtpCalibrationDue.TabIndex = 23;
            // 
            // dtpCalibrationDate
            // 
            dtpCalibrationDate.Font = new Font("Segoe UI", 10F);
            dtpCalibrationDate.Format = DateTimePickerFormat.Short;
            dtpCalibrationDate.Location = new Point(180, 500);
            dtpCalibrationDate.Name = "dtpCalibrationDate";
            dtpCalibrationDate.Size = new Size(200, 25);
            dtpCalibrationDate.TabIndex = 22;
            // 
            // chkIsEnabled
            // 
            chkIsEnabled.AutoSize = true;
            chkIsEnabled.Checked = true;
            chkIsEnabled.CheckState = CheckState.Checked;
            chkIsEnabled.Font = new Font("Segoe UI", 10F);
            chkIsEnabled.Location = new Point(180, 460);
            chkIsEnabled.Name = "chkIsEnabled";
            chkIsEnabled.Size = new Size(76, 23);
            chkIsEnabled.TabIndex = 21;
            chkIsEnabled.Text = "Enabled";
            chkIsEnabled.UseVisualStyleBackColor = true;
            // 
            // txtTimeout
            // 
            txtTimeout.Font = new Font("Segoe UI", 10F);
            txtTimeout.Location = new Point(180, 420);
            txtTimeout.Name = "txtTimeout";
            txtTimeout.Size = new Size(200, 25);
            txtTimeout.TabIndex = 20;
            txtTimeout.Text = "5000";
            // 
            // cmbStopBits
            // 
            cmbStopBits.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStopBits.Font = new Font("Segoe UI", 10F);
            cmbStopBits.FormattingEnabled = true;
            cmbStopBits.Location = new Point(180, 380);
            cmbStopBits.Name = "cmbStopBits";
            cmbStopBits.Size = new Size(200, 25);
            cmbStopBits.TabIndex = 19;
            // 
            // cmbParity
            // 
            cmbParity.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParity.Font = new Font("Segoe UI", 10F);
            cmbParity.FormattingEnabled = true;
            cmbParity.Location = new Point(180, 340);
            cmbParity.Name = "cmbParity";
            cmbParity.Size = new Size(200, 25);
            cmbParity.TabIndex = 18;
            // 
            // txtDataBits
            // 
            txtDataBits.Font = new Font("Segoe UI", 10F);
            txtDataBits.Location = new Point(180, 300);
            txtDataBits.Name = "txtDataBits";
            txtDataBits.Size = new Size(200, 25);
            txtDataBits.TabIndex = 17;
            txtDataBits.Text = "8";
            // 
            // cmbBaudRate
            // 
            cmbBaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBaudRate.Font = new Font("Segoe UI", 10F);
            cmbBaudRate.FormattingEnabled = true;
            cmbBaudRate.Location = new Point(180, 260);
            cmbBaudRate.Name = "cmbBaudRate";
            cmbBaudRate.Size = new Size(200, 25);
            cmbBaudRate.TabIndex = 16;
            // 
            // cmbComPort
            // 
            cmbComPort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbComPort.Font = new Font("Segoe UI", 10F);
            cmbComPort.FormattingEnabled = true;
            cmbComPort.Location = new Point(180, 220);
            cmbComPort.Name = "cmbComPort";
            cmbComPort.Size = new Size(200, 25);
            cmbComPort.TabIndex = 15;
            // 
            // txtConnectionString
            // 
            txtConnectionString.Font = new Font("Segoe UI", 10F);
            txtConnectionString.Location = new Point(180, 180);
            txtConnectionString.Name = "txtConnectionString";
            txtConnectionString.Size = new Size(450, 25);
            txtConnectionString.TabIndex = 14;
            // 
            // cmbInstrumentType
            // 
            cmbInstrumentType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbInstrumentType.Font = new Font("Segoe UI", 10F);
            cmbInstrumentType.FormattingEnabled = true;
            cmbInstrumentType.Location = new Point(180, 140);
            cmbInstrumentType.Name = "cmbInstrumentType";
            cmbInstrumentType.Size = new Size(350, 25);
            cmbInstrumentType.TabIndex = 13;
            // 
            // txtInstrumentName
            // 
            txtInstrumentName.Font = new Font("Segoe UI", 10F);
            txtInstrumentName.Location = new Point(180, 100);
            txtInstrumentName.Name = "txtInstrumentName";
            txtInstrumentName.Size = new Size(350, 25);
            txtInstrumentName.TabIndex = 12;
            // 
            // lblCalibrationDue
            // 
            lblCalibrationDue.AutoSize = true;
            lblCalibrationDue.Font = new Font("Segoe UI", 10F);
            lblCalibrationDue.Location = new Point(20, 543);
            lblCalibrationDue.Name = "lblCalibrationDue";
            lblCalibrationDue.Size = new Size(105, 19);
            lblCalibrationDue.TabIndex = 11;
            lblCalibrationDue.Text = "Calibration Due:";
            // 
            // lblCalibrationDate
            // 
            lblCalibrationDate.AutoSize = true;
            lblCalibrationDate.Font = new Font("Segoe UI", 10F);
            lblCalibrationDate.Location = new Point(20, 503);
            lblCalibrationDate.Name = "lblCalibrationDate";
            lblCalibrationDate.Size = new Size(110, 19);
            lblCalibrationDate.TabIndex = 10;
            lblCalibrationDate.Text = "Calibration Date:";
            // 
            // lblTimeout
            // 
            lblTimeout.AutoSize = true;
            lblTimeout.Font = new Font("Segoe UI", 10F);
            lblTimeout.Location = new Point(20, 423);
            lblTimeout.Name = "lblTimeout";
            lblTimeout.Size = new Size(88, 19);
            lblTimeout.TabIndex = 9;
            lblTimeout.Text = "Timeout (ms):";
            // 
            // lblStopBits
            // 
            lblStopBits.AutoSize = true;
            lblStopBits.Font = new Font("Segoe UI", 10F);
            lblStopBits.Location = new Point(20, 383);
            lblStopBits.Name = "lblStopBits";
            lblStopBits.Size = new Size(67, 19);
            lblStopBits.TabIndex = 8;
            lblStopBits.Text = "Stop Bits:";
            // 
            // lblParity
            // 
            lblParity.AutoSize = true;
            lblParity.Font = new Font("Segoe UI", 10F);
            lblParity.Location = new Point(20, 343);
            lblParity.Name = "lblParity";
            lblParity.Size = new Size(46, 19);
            lblParity.TabIndex = 7;
            lblParity.Text = "Parity:";
            // 
            // lblDataBits
            // 
            lblDataBits.AutoSize = true;
            lblDataBits.Font = new Font("Segoe UI", 10F);
            lblDataBits.Location = new Point(20, 303);
            lblDataBits.Name = "lblDataBits";
            lblDataBits.Size = new Size(68, 19);
            lblDataBits.TabIndex = 6;
            lblDataBits.Text = "Data Bits:";
            // 
            // lblBaudRate
            // 
            lblBaudRate.AutoSize = true;
            lblBaudRate.Font = new Font("Segoe UI", 10F);
            lblBaudRate.Location = new Point(20, 263);
            lblBaudRate.Name = "lblBaudRate";
            lblBaudRate.Size = new Size(74, 19);
            lblBaudRate.TabIndex = 5;
            lblBaudRate.Text = "Baud Rate:";
            // 
            // lblComPort
            // 
            lblComPort.AutoSize = true;
            lblComPort.Font = new Font("Segoe UI", 10F);
            lblComPort.Location = new Point(20, 223);
            lblComPort.Name = "lblComPort";
            lblComPort.Size = new Size(70, 19);
            lblComPort.TabIndex = 4;
            lblComPort.Text = "COM Port:";
            // 
            // lblConnectionString
            // 
            lblConnectionString.AutoSize = true;
            lblConnectionString.Font = new Font("Segoe UI", 10F);
            lblConnectionString.Location = new Point(20, 183);
            lblConnectionString.Name = "lblConnectionString";
            lblConnectionString.Size = new Size(120, 19);
            lblConnectionString.TabIndex = 3;
            lblConnectionString.Text = "Connection String:";
            // 
            // lblInstrumentType
            // 
            lblInstrumentType.AutoSize = true;
            lblInstrumentType.Font = new Font("Segoe UI", 10F);
            lblInstrumentType.Location = new Point(20, 143);
            lblInstrumentType.Name = "lblInstrumentType";
            lblInstrumentType.Size = new Size(109, 19);
            lblInstrumentType.TabIndex = 2;
            lblInstrumentType.Text = "Instrument Type:";
            // 
            // lblInstrumentName
            // 
            lblInstrumentName.AutoSize = true;
            lblInstrumentName.Font = new Font("Segoe UI", 10F);
            lblInstrumentName.Location = new Point(20, 103);
            lblInstrumentName.Name = "lblInstrumentName";
            lblInstrumentName.Size = new Size(115, 19);
            lblInstrumentName.TabIndex = 1;
            lblInstrumentName.Text = "Instrument Name:";
            // 
            // lblInstrumentDetails
            // 
            lblInstrumentDetails.AutoSize = true;
            lblInstrumentDetails.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblInstrumentDetails.ForeColor = Color.FromArgb(30, 41, 59);
            lblInstrumentDetails.Location = new Point(20, 20);
            lblInstrumentDetails.Name = "lblInstrumentDetails";
            lblInstrumentDetails.Size = new Size(144, 21);
            lblInstrumentDetails.TabIndex = 0;
            lblInstrumentDetails.Text = "Instrument Details";
            // 
            // pnlInstrumentList
            // 
            pnlInstrumentList.BackColor = Color.White;
            pnlInstrumentList.BorderStyle = BorderStyle.FixedSingle;
            pnlInstrumentList.Controls.Add(dgvInstrumentSettings);
            pnlInstrumentList.Controls.Add(lblInstrumentList);
            pnlInstrumentList.Location = new Point(20, 20);
            pnlInstrumentList.Name = "pnlInstrumentList";
            pnlInstrumentList.Size = new Size(680, 620);
            pnlInstrumentList.TabIndex = 1;
            // 
            // dgvInstrumentSettings
            // 
            dgvInstrumentSettings.AllowUserToAddRows = false;
            dgvInstrumentSettings.AllowUserToDeleteRows = false;
            dgvInstrumentSettings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInstrumentSettings.BackgroundColor = Color.White;
            dgvInstrumentSettings.BorderStyle = BorderStyle.None;
            dgvInstrumentSettings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInstrumentSettings.Location = new Point(20, 60);
            dgvInstrumentSettings.MultiSelect = false;
            dgvInstrumentSettings.Name = "dgvInstrumentSettings";
            dgvInstrumentSettings.ReadOnly = true;
            dgvInstrumentSettings.RowHeadersVisible = false;
            dgvInstrumentSettings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInstrumentSettings.Size = new Size(640, 540);
            dgvInstrumentSettings.TabIndex = 1;
            // 
            // lblInstrumentList
            // 
            lblInstrumentList.AutoSize = true;
            lblInstrumentList.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblInstrumentList.ForeColor = Color.FromArgb(30, 41, 59);
            lblInstrumentList.Location = new Point(20, 20);
            lblInstrumentList.Name = "lblInstrumentList";
            lblInstrumentList.Size = new Size(119, 21);
            lblInstrumentList.TabIndex = 0;
            lblInstrumentList.Text = "Instrument List";
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Controls.Add(btnDelete);
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Controls.Add(btnEdit);
            pnlButtons.Controls.Add(btnNew);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(20, 660);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(1360, 60);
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
            // InstrumentSettingsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1400, 800);
            Controls.Add(pnlMain);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "InstrumentSettingsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Instrument Settings - Transformer Test System";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlInstrumentDetails.ResumeLayout(false);
            pnlInstrumentDetails.PerformLayout();
            pnlInstrumentList.ResumeLayout(false);
            pnlInstrumentList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInstrumentSettings).EndInit();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Label lblTitle;
        private Panel pnlMain;
        private Panel pnlInstrumentList;
        private DataGridView dgvInstrumentSettings;
        private Label lblInstrumentList;
        private Panel pnlInstrumentDetails;
        private Label lblInstrumentDetails;
        private Label lblInstrumentName;
        private Label lblInstrumentType;
        private Label lblConnectionString;
        private Label lblComPort;
        private Label lblBaudRate;
        private Label lblDataBits;
        private Label lblParity;
        private Label lblStopBits;
        private Label lblTimeout;
        private Label lblCalibrationDate;
        private Label lblCalibrationDue;
        private TextBox txtInstrumentName;
        private ComboBox cmbInstrumentType;
        private TextBox txtConnectionString;
        private ComboBox cmbComPort;
        private ComboBox cmbBaudRate;
        private TextBox txtDataBits;
        private ComboBox cmbParity;
        private ComboBox cmbStopBits;
        private TextBox txtTimeout;
        private CheckBox chkIsEnabled;
        private DateTimePicker dtpCalibrationDate;
        private DateTimePicker dtpCalibrationDue;
        private Panel pnlButtons;
        private Button btnNew;
        private Button btnEdit;
        private Button btnSave;
        private Button btnDelete;
        private Button btnCancel;
    }
}