namespace Transformer
{
    partial class UserManagementForm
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
            pnlUserDetails = new Panel();
            cmbexistingUser = new ComboBox();
            label7 = new Label();
            label2 = new Label();
            groupBox2 = new GroupBox();
            rdbFemale = new RadioButton();
            rdbMale = new RadioButton();
            chkIsActive = new CheckBox();
            txtSecurityAnswer = new TextBox();
            txtPhoneNumber = new TextBox();
            label5 = new Label();
            label4 = new Label();
            txtDesignation = new TextBox();
            label3 = new Label();
            txtFullName = new TextBox();
            lblFullName = new Label();
            lblEmail = new Label();
            cmbSecurityQuestions = new ComboBox();
            label8 = new Label();
            label6 = new Label();
            cmbRole = new ComboBox();
            lblRole = new Label();
            txtEmail = new TextBox();
            groupBox1 = new GroupBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            label1 = new Label();
            lblPassword = new Label();
            txtConfirmPassword = new TextBox();
            txtPassword = new TextBox();
            lblUserDetails = new Label();
            pnlUserList = new Panel();
            dgvUsers = new DataGridView();
            lblUserList = new Label();
            pnlButtons = new Panel();
            btnCancel = new Button();
            btnDelete = new Button();
            btnSave = new Button();
            btnEdit = new Button();
            btnNew = new Button();
            pnlHeader.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlUserDetails.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            pnlUserList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(6);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(2229, 128);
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
            lblTitle.Size = new Size(467, 59);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "👥 User Management";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(248, 250, 252);
            pnlMain.Controls.Add(pnlUserDetails);
            pnlMain.Controls.Add(pnlUserList);
            pnlMain.Controls.Add(pnlButtons);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 128);
            pnlMain.Margin = new Padding(6);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(37, 43, 37, 43);
            pnlMain.Size = new Size(2229, 1365);
            pnlMain.TabIndex = 1;
            // 
            // pnlUserDetails
            // 
            pnlUserDetails.BackColor = Color.White;
            pnlUserDetails.BorderStyle = BorderStyle.FixedSingle;
            pnlUserDetails.Controls.Add(cmbexistingUser);
            pnlUserDetails.Controls.Add(label7);
            pnlUserDetails.Controls.Add(label2);
            pnlUserDetails.Controls.Add(groupBox2);
            pnlUserDetails.Controls.Add(groupBox1);
            pnlUserDetails.Controls.Add(lblUserDetails);
            pnlUserDetails.Location = new Point(1151, 43);
            pnlUserDetails.Margin = new Padding(6);
            pnlUserDetails.Name = "pnlUserDetails";
            pnlUserDetails.Size = new Size(1038, 1107);
            pnlUserDetails.TabIndex = 2;
            // 
            // cmbexistingUser
            // 
            cmbexistingUser.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbexistingUser.Font = new Font("Segoe UI", 10F);
            cmbexistingUser.FormattingEnabled = true;
            cmbexistingUser.Location = new Point(351, 151);
            cmbexistingUser.Margin = new Padding(6);
            cmbexistingUser.Name = "cmbexistingUser";
            cmbexistingUser.Size = new Size(514, 45);
            cmbexistingUser.TabIndex = 15;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label7.Location = new Point(172, 91);
            label7.Margin = new Padding(6, 0, 6, 0);
            label7.Name = "label7";
            label7.Size = new Size(801, 37);
            label7.TabIndex = 14;
            label7.Text = "Administrator Can Add New User or Edit Existing User Profile";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.Location = new Point(77, 157);
            label2.Margin = new Padding(6, 0, 6, 0);
            label2.Name = "label2";
            label2.Size = new Size(215, 37);
            label2.TabIndex = 14;
            label2.Text = "Existance User :";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rdbFemale);
            groupBox2.Controls.Add(rdbMale);
            groupBox2.Controls.Add(chkIsActive);
            groupBox2.Controls.Add(txtSecurityAnswer);
            groupBox2.Controls.Add(txtPhoneNumber);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(txtDesignation);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(txtFullName);
            groupBox2.Controls.Add(lblFullName);
            groupBox2.Controls.Add(lblEmail);
            groupBox2.Controls.Add(cmbSecurityQuestions);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(cmbRole);
            groupBox2.Controls.Add(lblRole);
            groupBox2.Controls.Add(txtEmail);
            groupBox2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox2.Location = new Point(58, 438);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(925, 593);
            groupBox2.TabIndex = 13;
            groupBox2.TabStop = false;
            groupBox2.Text = "LogIn Info";
            // 
            // rdbFemale
            // 
            rdbFemale.AutoSize = true;
            rdbFemale.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rdbFemale.Location = new Point(422, 263);
            rdbFemale.Name = "rdbFemale";
            rdbFemale.Size = new Size(125, 36);
            rdbFemale.TabIndex = 11;
            rdbFemale.TabStop = true;
            rdbFemale.Text = "Female";
            rdbFemale.UseVisualStyleBackColor = true;
            // 
            // rdbMale
            // 
            rdbMale.AutoSize = true;
            rdbMale.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rdbMale.Location = new Point(305, 263);
            rdbMale.Name = "rdbMale";
            rdbMale.Size = new Size(101, 36);
            rdbMale.TabIndex = 11;
            rdbMale.TabStop = true;
            rdbMale.Text = "Male";
            rdbMale.UseVisualStyleBackColor = true;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            chkIsActive.Location = new Point(756, 536);
            chkIsActive.Margin = new Padding(6);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(130, 41);
            chkIsActive.TabIndex = 11;
            chkIsActive.Text = "Active";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // txtSecurityAnswer
            // 
            txtSecurityAnswer.Font = new Font("Segoe UI", 10F);
            txtSecurityAnswer.Location = new Point(299, 459);
            txtSecurityAnswer.Margin = new Padding(6);
            txtSecurityAnswer.Name = "txtSecurityAnswer";
            txtSecurityAnswer.Size = new Size(514, 43);
            txtSecurityAnswer.TabIndex = 7;
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Font = new Font("Segoe UI", 10F);
            txtPhoneNumber.Location = new Point(299, 169);
            txtPhoneNumber.Margin = new Padding(6);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(272, 43);
            txtPhoneNumber.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label5.Location = new Point(25, 261);
            label5.Margin = new Padding(6, 0, 6, 0);
            label5.Name = "label5";
            label5.Size = new Size(76, 37);
            label5.TabIndex = 2;
            label5.Text = "Sex :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.Location = new Point(25, 175);
            label4.Margin = new Padding(6, 0, 6, 0);
            label4.Name = "label4";
            label4.Size = new Size(157, 37);
            label4.TabIndex = 2;
            label4.Text = "Phone No.:";
            // 
            // txtDesignation
            // 
            txtDesignation.Font = new Font("Segoe UI", 10F);
            txtDesignation.Location = new Point(299, 103);
            txtDesignation.Margin = new Padding(6);
            txtDesignation.Name = "txtDesignation";
            txtDesignation.Size = new Size(272, 43);
            txtDesignation.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.Location = new Point(25, 109);
            label3.Margin = new Padding(6, 0, 6, 0);
            label3.Name = "label3";
            label3.Size = new Size(179, 37);
            label3.TabIndex = 2;
            label3.Text = "Designation:";
            // 
            // txtFullName
            // 
            txtFullName.Font = new Font("Segoe UI", 10F);
            txtFullName.Location = new Point(297, 41);
            txtFullName.Margin = new Padding(6);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(272, 43);
            txtFullName.TabIndex = 7;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblFullName.Location = new Point(23, 47);
            lblFullName.Margin = new Padding(6, 0, 6, 0);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(153, 37);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "Full Name:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEmail.Location = new Point(25, 331);
            lblEmail.Margin = new Padding(6, 0, 6, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(94, 37);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email:";
            // 
            // cmbSecurityQuestions
            // 
            cmbSecurityQuestions.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSecurityQuestions.Font = new Font("Segoe UI", 10F);
            cmbSecurityQuestions.FormattingEnabled = true;
            cmbSecurityQuestions.Items.AddRange(new object[] { "Administrator", "Operator", "Viewer" });
            cmbSecurityQuestions.Location = new Point(299, 388);
            cmbSecurityQuestions.Margin = new Padding(6);
            cmbSecurityQuestions.Name = "cmbSecurityQuestions";
            cmbSecurityQuestions.Size = new Size(514, 45);
            cmbSecurityQuestions.TabIndex = 10;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label8.Location = new Point(25, 465);
            label8.Margin = new Padding(6, 0, 6, 0);
            label8.Name = "label8";
            label8.Size = new Size(231, 37);
            label8.TabIndex = 5;
            label8.Text = "Security Answer:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label6.Location = new Point(25, 394);
            label6.Margin = new Padding(6, 0, 6, 0);
            label6.Name = "label6";
            label6.Size = new Size(262, 37);
            label6.TabIndex = 5;
            label6.Text = "Security Questions:";
            // 
            // cmbRole
            // 
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Font = new Font("Segoe UI", 10F);
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(299, 531);
            cmbRole.Margin = new Padding(6);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(272, 45);
            cmbRole.TabIndex = 10;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRole.Location = new Point(25, 537);
            lblRole.Margin = new Padding(6, 0, 6, 0);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(81, 37);
            lblRole.TabIndex = 5;
            lblRole.Text = "Role:";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(299, 325);
            txtEmail.Margin = new Padding(6);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(272, 43);
            txtEmail.TabIndex = 8;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblUsername);
            groupBox1.Controls.Add(txtUsername);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(lblPassword);
            groupBox1.Controls.Add(txtConfirmPassword);
            groupBox1.Controls.Add(txtPassword);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox1.Location = new Point(58, 205);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(925, 228);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            groupBox1.Text = "LogIn Info";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUsername.Location = new Point(51, 47);
            lblUsername.Margin = new Padding(6, 0, 6, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(153, 37);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username:";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.Location = new Point(312, 41);
            txtUsername.Margin = new Padding(6);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(272, 43);
            txtUsername.TabIndex = 6;
            // 
            // lblMessage
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.Location = new Point(51, 149);
            label1.Margin = new Padding(6, 0, 6, 0);
            label1.Name = "lblMessage";
            label1.Size = new Size(266, 37);
            label1.TabIndex = 4;
            label1.Text = "Conform Password:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPassword.Location = new Point(51, 94);
            lblPassword.Margin = new Padding(6, 0, 6, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(146, 37);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password:";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Font = new Font("Segoe UI", 10F);
            txtConfirmPassword.Location = new Point(312, 149);
            txtConfirmPassword.Margin = new Padding(6);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '*';
            txtConfirmPassword.Size = new Size(272, 43);
            txtConfirmPassword.TabIndex = 9;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(312, 94);
            txtPassword.Margin = new Padding(6);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(272, 43);
            txtPassword.TabIndex = 9;
            // 
            // lblUserDetails
            // 
            lblUserDetails.AutoSize = true;
            lblUserDetails.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblUserDetails.ForeColor = Color.FromArgb(30, 41, 59);
            lblUserDetails.Location = new Point(37, 25);
            lblUserDetails.Margin = new Padding(6, 0, 6, 0);
            lblUserDetails.Name = "lblUserDetails";
            lblUserDetails.Size = new Size(198, 45);
            lblUserDetails.TabIndex = 0;
            lblUserDetails.Text = "User Details";
            // 
            // pnlUserList
            // 
            pnlUserList.BackColor = Color.White;
            pnlUserList.BorderStyle = BorderStyle.FixedSingle;
            pnlUserList.Controls.Add(dgvUsers);
            pnlUserList.Controls.Add(lblUserList);
            pnlUserList.Location = new Point(37, 43);
            pnlUserList.Margin = new Padding(6);
            pnlUserList.Name = "pnlUserList";
            pnlUserList.Size = new Size(1075, 1107);
            pnlUserList.TabIndex = 1;
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Location = new Point(37, 128);
            dgvUsers.Margin = new Padding(6);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.RowHeadersWidth = 82;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(1003, 939);
            dgvUsers.TabIndex = 1;
            // 
            // lblUserList
            // 
            lblUserList.AutoSize = true;
            lblUserList.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblUserList.ForeColor = Color.FromArgb(30, 41, 59);
            lblUserList.Location = new Point(37, 43);
            lblUserList.Margin = new Padding(6, 0, 6, 0);
            lblUserList.Name = "lblUserList";
            lblUserList.Size = new Size(147, 45);
            lblUserList.TabIndex = 0;
            lblUserList.Text = "User List";
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Controls.Add(btnDelete);
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Controls.Add(btnEdit);
            pnlButtons.Controls.Add(btnNew);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(37, 1194);
            pnlButtons.Margin = new Padding(6);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(2155, 128);
            pnlButtons.TabIndex = 0;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(107, 114, 128);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(1189, 21);
            btnCancel.Margin = new Padding(6);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(223, 85);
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
            btnDelete.Location = new Point(929, 21);
            btnDelete.Margin = new Padding(6);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(223, 85);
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
            btnSave.Location = new Point(669, 21);
            btnSave.Margin = new Padding(6);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(223, 85);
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
            btnEdit.Location = new Point(409, 21);
            btnEdit.Margin = new Padding(6);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(223, 85);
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
            btnNew.Location = new Point(149, 21);
            btnNew.Margin = new Padding(6);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(223, 85);
            btnNew.TabIndex = 0;
            btnNew.Text = "➕ New";
            btnNew.UseVisualStyleBackColor = false;
            // 
            // UserManagementForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2229, 1493);
            Controls.Add(pnlMain);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(6);
            MaximizeBox = false;
            Name = "UserManagementForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "User Management - Transformer Test System";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlUserDetails.ResumeLayout(false);
            pnlUserDetails.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            pnlUserList.ResumeLayout(false);
            pnlUserList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Label lblTitle;
        private Panel pnlMain;
        private Panel pnlUserList;
        private DataGridView dgvUsers;
        private Label lblUserList;
        private Panel pnlUserDetails;
        private Label lblUserDetails;
        private Label lblUsername;
        private Label lblFullName;
        private Label lblEmail;
        private Label lblPassword;
        private Label lblRole;
        private TextBox txtUsername;
        private TextBox txtFullName;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private ComboBox cmbRole;
        private CheckBox chkIsActive;
        private Panel pnlButtons;
        private Button btnNew;
        private Button btnEdit;
        private Button btnSave;
        private Button btnDelete;
        private Button btnCancel;
        private GroupBox groupBox1;
        private Label label1;
        private TextBox txtConfirmPassword;
        private GroupBox groupBox2;
        private TextBox txtPhoneNumber;
        private Label label4;
        private TextBox txtDesignation;
        private Label label3;
        private RadioButton rdbFemale;
        private RadioButton rdbMale;
        private Label label5;
        private ComboBox cmbSecurityQuestions;
        private Label label6;
        private ComboBox cmbexistingUser;
        private Label label2;
        private Label label7;
        private Label label8;
        private TextBox txtSecurityAnswer;
    }
}