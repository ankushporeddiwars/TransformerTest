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
            cmbConnectionString = new ComboBox();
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
            pnlHeader.BackColor = Color.FromArgb(67, 160, 71);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(3, 64);
            pnlHeader.Margin = new Padding(6);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(2584, 116);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(37, 32);
            lblTitle.Margin = new Padding(6, 0, 6, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(426, 59);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Instrument Settings";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(248, 250, 252);
            pnlMain.Controls.Add(pnlInstrumentDetails);
            pnlMain.Controls.Add(pnlInstrumentList);
            pnlMain.Controls.Add(pnlButtons);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(3, 180);
            pnlMain.Margin = new Padding(6);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(37, 43, 37, 43);
            pnlMain.Size = new Size(2584, 1447);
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
            pnlInstrumentDetails.Controls.Add(cmbConnectionString);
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
            pnlInstrumentDetails.Location = new Point(1165, 43);
            pnlInstrumentDetails.Margin = new Padding(6);
            pnlInstrumentDetails.Name = "pnlInstrumentDetails";
            pnlInstrumentDetails.Size = new Size(1010, 933);
            pnlInstrumentDetails.TabIndex = 2;
            // 
            // dtpCalibrationDue
            // 
            dtpCalibrationDue.Font = new Font("Segoe UI", 10F);
            dtpCalibrationDue.Format = DateTimePickerFormat.Short;
            dtpCalibrationDue.Location = new Point(334, 863);
            dtpCalibrationDue.Margin = new Padding(6);
            dtpCalibrationDue.Name = "dtpCalibrationDue";
            dtpCalibrationDue.Size = new Size(368, 43);
            dtpCalibrationDue.TabIndex = 23;
            // 
            // dtpCalibrationDate
            // 
            dtpCalibrationDate.Font = new Font("Segoe UI", 10F);
            dtpCalibrationDate.Format = DateTimePickerFormat.Short;
            dtpCalibrationDate.Location = new Point(334, 784);
            dtpCalibrationDate.Margin = new Padding(6);
            dtpCalibrationDate.Name = "dtpCalibrationDate";
            dtpCalibrationDate.Size = new Size(368, 43);
            dtpCalibrationDate.TabIndex = 22;
            // 
            // chkIsEnabled
            // 
            chkIsEnabled.AutoSize = true;
            chkIsEnabled.Checked = true;
            chkIsEnabled.CheckState = CheckState.Checked;
            chkIsEnabled.Font = new Font("Segoe UI", 10F);
            chkIsEnabled.Location = new Point(334, 717);
            chkIsEnabled.Margin = new Padding(6);
            chkIsEnabled.Name = "chkIsEnabled";
            chkIsEnabled.Size = new Size(145, 41);
            chkIsEnabled.TabIndex = 21;
            chkIsEnabled.Text = "Enabled";
            chkIsEnabled.UseVisualStyleBackColor = true;
            // 
            // txtTimeout
            // 
            txtTimeout.BorderStyle = BorderStyle.FixedSingle;
            txtTimeout.Font = new Font("Segoe UI", 10F);
            txtTimeout.Location = new Point(334, 651);
            txtTimeout.Margin = new Padding(6);
            txtTimeout.Name = "txtTimeout";
            txtTimeout.Size = new Size(368, 43);
            txtTimeout.TabIndex = 20;
            txtTimeout.Text = "5000";
            // 
            // cmbStopBits
            // 
            cmbStopBits.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStopBits.Font = new Font("Segoe UI", 10F);
            cmbStopBits.FormattingEnabled = true;
            cmbStopBits.Location = new Point(334, 588);
            cmbStopBits.Margin = new Padding(6);
            cmbStopBits.Name = "cmbStopBits";
            cmbStopBits.Size = new Size(368, 45);
            cmbStopBits.TabIndex = 19;
            // 
            // cmbParity
            // 
            cmbParity.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParity.Font = new Font("Segoe UI", 10F);
            cmbParity.FormattingEnabled = true;
            cmbParity.Location = new Point(334, 515);
            cmbParity.Margin = new Padding(6);
            cmbParity.Name = "cmbParity";
            cmbParity.Size = new Size(368, 45);
            cmbParity.TabIndex = 18;
            // 
            // txtDataBits
            // 
            txtDataBits.BorderStyle = BorderStyle.FixedSingle;
            txtDataBits.Font = new Font("Segoe UI", 10F);
            txtDataBits.Location = new Point(334, 443);
            txtDataBits.Margin = new Padding(6);
            txtDataBits.Name = "txtDataBits";
            txtDataBits.Size = new Size(368, 43);
            txtDataBits.TabIndex = 17;
            txtDataBits.Text = "8";
            // 
            // cmbBaudRate
            // 
            cmbBaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBaudRate.Font = new Font("Segoe UI", 10F);
            cmbBaudRate.FormattingEnabled = true;
            cmbBaudRate.Location = new Point(334, 374);
            cmbBaudRate.Margin = new Padding(6);
            cmbBaudRate.Name = "cmbBaudRate";
            cmbBaudRate.Size = new Size(368, 45);
            cmbBaudRate.TabIndex = 16;
            // 
            // cmbComPort
            // 
            cmbComPort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbComPort.Font = new Font("Segoe UI", 10F);
            cmbComPort.FormattingEnabled = true;
            cmbComPort.Location = new Point(334, 304);
            cmbComPort.Margin = new Padding(6);
            cmbComPort.Name = "cmbComPort";
            cmbComPort.Size = new Size(368, 45);
            cmbComPort.TabIndex = 15;
            // 
            // cmbConnectionString
            // 
            cmbConnectionString.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbConnectionString.Font = new Font("Segoe UI", 10F);
            cmbConnectionString.FormattingEnabled = true;
            cmbConnectionString.Items.AddRange(new object[] { "RS-232", "USB" });
            cmbConnectionString.Location = new Point(334, 234);
            cmbConnectionString.Margin = new Padding(6);
            cmbConnectionString.Name = "cmbConnectionString";
            cmbConnectionString.Size = new Size(647, 45);
            cmbConnectionString.TabIndex = 14;
            cmbConnectionString.SelectedIndexChanged += cmbConnectionString_SelectedIndexChanged;
            // 
            // cmbInstrumentType
            // 
            cmbInstrumentType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbInstrumentType.Font = new Font("Segoe UI", 10F);
            cmbInstrumentType.FormattingEnabled = true;
            cmbInstrumentType.Location = new Point(334, 165);
            cmbInstrumentType.Margin = new Padding(6);
            cmbInstrumentType.Name = "cmbInstrumentType";
            cmbInstrumentType.Size = new Size(647, 45);
            cmbInstrumentType.TabIndex = 13;
            // 
            // txtInstrumentName
            // 
            txtInstrumentName.BorderStyle = BorderStyle.FixedSingle;
            txtInstrumentName.Font = new Font("Segoe UI", 10F);
            txtInstrumentName.Location = new Point(334, 102);
            txtInstrumentName.Margin = new Padding(6);
            txtInstrumentName.Name = "txtInstrumentName";
            txtInstrumentName.Size = new Size(647, 43);
            txtInstrumentName.TabIndex = 12;
            // 
            // lblCalibrationDue
            // 
            lblCalibrationDue.AutoSize = true;
            lblCalibrationDue.Font = new Font("Segoe UI", 10F);
            lblCalibrationDue.Location = new Point(37, 869);
            lblCalibrationDue.Margin = new Padding(6, 0, 6, 0);
            lblCalibrationDue.Name = "lblCalibrationDue";
            lblCalibrationDue.Size = new Size(209, 37);
            lblCalibrationDue.TabIndex = 11;
            lblCalibrationDue.Text = "Calibration Due:";
            // 
            // lblCalibrationDate
            // 
            lblCalibrationDate.AutoSize = true;
            lblCalibrationDate.Font = new Font("Segoe UI", 10F);
            lblCalibrationDate.Location = new Point(37, 790);
            lblCalibrationDate.Margin = new Padding(6, 0, 6, 0);
            lblCalibrationDate.Name = "lblCalibrationDate";
            lblCalibrationDate.Size = new Size(217, 37);
            lblCalibrationDate.TabIndex = 10;
            lblCalibrationDate.Text = "Calibration Date:";
            // 
            // lblTimeout
            // 
            lblTimeout.BackColor = Color.FromArgb(0, 150, 136);
            lblTimeout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTimeout.ForeColor = Color.White;
            lblTimeout.Location = new Point(37, 651);
            lblTimeout.Margin = new Padding(6, 0, 6, 0);
            lblTimeout.Name = "lblTimeout";
            lblTimeout.Size = new Size(331, 43);
            lblTimeout.TabIndex = 9;
            lblTimeout.Text = "Timeout (ms):";
            // 
            // lblStopBits
            // 
            lblStopBits.BackColor = Color.FromArgb(0, 150, 136);
            lblStopBits.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStopBits.ForeColor = Color.White;
            lblStopBits.Location = new Point(37, 588);
            lblStopBits.Margin = new Padding(6, 0, 6, 0);
            lblStopBits.Name = "lblStopBits";
            lblStopBits.Size = new Size(331, 45);
            lblStopBits.TabIndex = 8;
            lblStopBits.Text = "Stop Bits:";
            // 
            // lblParity
            // 
            lblParity.BackColor = Color.FromArgb(0, 150, 136);
            lblParity.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblParity.ForeColor = Color.White;
            lblParity.Location = new Point(37, 515);
            lblParity.Margin = new Padding(6, 0, 6, 0);
            lblParity.Name = "lblParity";
            lblParity.Size = new Size(308, 45);
            lblParity.TabIndex = 7;
            lblParity.Text = "Parity:";
            // 
            // lblDataBits
            // 
            lblDataBits.BackColor = Color.FromArgb(0, 150, 136);
            lblDataBits.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDataBits.ForeColor = Color.White;
            lblDataBits.Location = new Point(37, 443);
            lblDataBits.Margin = new Padding(6, 0, 6, 0);
            lblDataBits.Name = "lblDataBits";
            lblDataBits.Size = new Size(331, 43);
            lblDataBits.TabIndex = 6;
            lblDataBits.Text = "Data Bits:";
            // 
            // lblBaudRate
            // 
            lblBaudRate.BackColor = Color.FromArgb(0, 150, 136);
            lblBaudRate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBaudRate.ForeColor = Color.White;
            lblBaudRate.Location = new Point(37, 374);
            lblBaudRate.Margin = new Padding(6, 0, 6, 0);
            lblBaudRate.Name = "lblBaudRate";
            lblBaudRate.Size = new Size(346, 45);
            lblBaudRate.TabIndex = 5;
            lblBaudRate.Text = "Baud Rate:";
            // 
            // lblComPort
            // 
            lblComPort.BackColor = Color.FromArgb(0, 150, 136);
            lblComPort.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblComPort.ForeColor = Color.White;
            lblComPort.Location = new Point(37, 304);
            lblComPort.Margin = new Padding(6, 0, 6, 0);
            lblComPort.Name = "lblComPort";
            lblComPort.Size = new Size(308, 45);
            lblComPort.TabIndex = 4;
            lblComPort.Text = "COM Port:";
            // 
            // lblConnectionString
            // 
            lblConnectionString.BackColor = Color.FromArgb(0, 150, 136);
            lblConnectionString.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblConnectionString.ForeColor = Color.White;
            lblConnectionString.Location = new Point(37, 234);
            lblConnectionString.Margin = new Padding(6, 0, 6, 0);
            lblConnectionString.Name = "lblConnectionString";
            lblConnectionString.Size = new Size(346, 43);
            lblConnectionString.TabIndex = 3;
            lblConnectionString.Text = "Connection String:";
            // 
            // lblInstrumentType
            // 
            lblInstrumentType.BackColor = Color.FromArgb(0, 150, 136);
            lblInstrumentType.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblInstrumentType.ForeColor = Color.White;
            lblInstrumentType.Location = new Point(37, 165);
            lblInstrumentType.Margin = new Padding(6, 0, 6, 0);
            lblInstrumentType.Name = "lblInstrumentType";
            lblInstrumentType.Size = new Size(396, 45);
            lblInstrumentType.TabIndex = 2;
            lblInstrumentType.Text = "Instrument Type:";
            // 
            // lblInstrumentName
            // 
            lblInstrumentName.BackColor = Color.FromArgb(0, 150, 136);
            lblInstrumentName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblInstrumentName.ForeColor = Color.White;
            lblInstrumentName.Location = new Point(37, 102);
            lblInstrumentName.Margin = new Padding(6, 0, 6, 0);
            lblInstrumentName.Name = "lblInstrumentName";
            lblInstrumentName.Size = new Size(297, 43);
            lblInstrumentName.TabIndex = 1;
            lblInstrumentName.Text = "Instrument Name:";
            // 
            // lblInstrumentDetails
            // 
            lblInstrumentDetails.AutoSize = true;
            lblInstrumentDetails.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblInstrumentDetails.ForeColor = Color.FromArgb(30, 41, 59);
            lblInstrumentDetails.Location = new Point(37, 15);
            lblInstrumentDetails.Margin = new Padding(6, 0, 6, 0);
            lblInstrumentDetails.Name = "lblInstrumentDetails";
            lblInstrumentDetails.Size = new Size(295, 45);
            lblInstrumentDetails.TabIndex = 0;
            lblInstrumentDetails.Text = "Instrument Details";
            // 
            // pnlInstrumentList
            // 
            pnlInstrumentList.BackColor = Color.White;
            pnlInstrumentList.BorderStyle = BorderStyle.FixedSingle;
            pnlInstrumentList.Controls.Add(dgvInstrumentSettings);
            pnlInstrumentList.Controls.Add(lblInstrumentList);
            pnlInstrumentList.Location = new Point(37, 43);
            pnlInstrumentList.Margin = new Padding(6);
            pnlInstrumentList.Name = "pnlInstrumentList";
            pnlInstrumentList.Size = new Size(1042, 933);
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
            dgvInstrumentSettings.Location = new Point(37, 128);
            dgvInstrumentSettings.Margin = new Padding(6);
            dgvInstrumentSettings.MultiSelect = false;
            dgvInstrumentSettings.Name = "dgvInstrumentSettings";
            dgvInstrumentSettings.ReadOnly = true;
            dgvInstrumentSettings.RowHeadersVisible = false;
            dgvInstrumentSettings.RowHeadersWidth = 82;
            dgvInstrumentSettings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInstrumentSettings.Size = new Size(1189, 1076);
            dgvInstrumentSettings.TabIndex = 1;
            // 
            // lblInstrumentList
            // 
            lblInstrumentList.AutoSize = true;
            lblInstrumentList.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblInstrumentList.ForeColor = Color.FromArgb(30, 41, 59);
            lblInstrumentList.Location = new Point(37, 43);
            lblInstrumentList.Margin = new Padding(6, 0, 6, 0);
            lblInstrumentList.Name = "lblInstrumentList";
            lblInstrumentList.Size = new Size(244, 45);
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
            pnlButtons.Location = new Point(37, 1276);
            pnlButtons.Margin = new Padding(6);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(2510, 128);
            pnlButtons.TabIndex = 0;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(107, 114, 128);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(1504, 21);
            btnCancel.Margin = new Padding(6);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(223, 85);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "? Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(244, 67, 54);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(1244, 21);
            btnDelete.Margin = new Padding(6);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(223, 85);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "??? Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(67, 160, 71);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(984, 21);
            btnSave.Margin = new Padding(6);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(223, 85);
            btnSave.TabIndex = 2;
            btnSave.Text = "?? Save";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(59, 130, 246);
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(724, 21);
            btnEdit.Margin = new Padding(6);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(223, 85);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "?? Edit";
            btnEdit.UseVisualStyleBackColor = false;
            // 
            // btnNew
            // 
            btnNew.BackColor = Color.FromArgb(168, 85, 247);
            btnNew.FlatAppearance.BorderSize = 0;
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNew.ForeColor = Color.White;
            btnNew.Location = new Point(464, 21);
            btnNew.Margin = new Padding(6);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(223, 85);
            btnNew.TabIndex = 0;
            btnNew.Text = "? New";
            btnNew.UseVisualStyleBackColor = false;
            // 
            // InstrumentSettingsForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2590, 1630);
            Controls.Add(pnlMain);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(6);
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
        private ComboBox cmbConnectionString;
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
