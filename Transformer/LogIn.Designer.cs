namespace Transformer
{
    partial class Login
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
            pnlLeft = new Panel();
            lblWelcome = new Label();
            lblDescription = new Label();
            pnlRight = new Panel();
            pnlLoginCard = new Panel();
            lblSignIn = new Label();
            pnlUsername = new Panel();
            picUserIcon = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picUserIcon).BeginInit();
            txtUsername = new TextBox();
            pnlPassword = new Panel();
            picPasswordIcon = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picPasswordIcon).BeginInit();
            txtPassword = new TextBox();
            chkRemember = new CheckBox();
            lnkForgot = new LinkLabel();
            btnLogin = new Button();
            pnlLeft.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlLoginCard.SuspendLayout();
            pnlUsername.SuspendLayout();
            pnlPassword.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.Controls.Add(lblDescription);
            pnlLeft.Controls.Add(lblWelcome);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(500, 700);
            pnlLeft.TabIndex = 0;
            pnlLeft.Paint += pnlLeft_Paint;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(50, 250);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(400, 81);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome to\nWebsite";
            // 
            // lblDescription
            // 
            lblDescription.BackColor = Color.Transparent;
            lblDescription.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point);
            lblDescription.ForeColor = Color.FromArgb(240, 240, 240);
            lblDescription.Location = new Point(50, 360);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(380, 120);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Experience the future of digital innovation with our cutting-edge platform. Join thousands of users who trust our secure interface.";
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.FromArgb(248, 250, 252);
            pnlRight.Controls.Add(pnlLoginCard);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(500, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(60);
            pnlRight.Size = new Size(500, 700);
            pnlRight.TabIndex = 1;
            // 
            // pnlLoginCard
            // 
            pnlLoginCard.BackColor = Color.White;
            pnlLoginCard.Controls.Add(btnLogin);
            pnlLoginCard.Controls.Add(lnkForgot);
            pnlLoginCard.Controls.Add(chkRemember);
            pnlLoginCard.Controls.Add(pnlPassword);
            pnlLoginCard.Controls.Add(pnlUsername);
            pnlLoginCard.Controls.Add(lblSignIn);
            pnlLoginCard.Dock = DockStyle.Fill;
            pnlLoginCard.Location = new Point(60, 60);
            pnlLoginCard.Name = "pnlLoginCard";
            pnlLoginCard.Padding = new Padding(40);
            pnlLoginCard.Size = new Size(380, 580);
            pnlLoginCard.TabIndex = 0;
            pnlLoginCard.Paint += pnlLoginCard_Paint;
            // 
            // lblSignIn
            // 
            lblSignIn.Dock = DockStyle.Top;
            lblSignIn.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            lblSignIn.ForeColor = Color.FromArgb(45, 55, 72);
            lblSignIn.Location = new Point(40, 40);
            lblSignIn.Name = "lblSignIn";
            lblSignIn.Size = new Size(300, 60);
            lblSignIn.TabIndex = 0;
            lblSignIn.Text = "Sign In";
            lblSignIn.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlUsername
            // 
            pnlUsername.BackColor = Color.FromArgb(247, 250, 252);
            pnlUsername.Controls.Add(txtUsername);
            pnlUsername.Controls.Add(picUserIcon);
            pnlUsername.Location = new Point(40, 140);
            pnlUsername.Name = "pnlUsername";
            pnlUsername.Size = new Size(300, 50);
            pnlUsername.TabIndex = 1;
            pnlUsername.Paint += InputPanel_Paint;
            // 
            // picUserIcon
            // 
            picUserIcon.BackColor = Color.Transparent;
            picUserIcon.Location = new Point(15, 15);
            picUserIcon.Name = "picUserIcon";
            picUserIcon.Size = new Size(20, 20);
            picUserIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picUserIcon.TabIndex = 0;
            picUserIcon.TabStop = false;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(247, 250, 252);
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtUsername.Location = new Point(50, 15);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Username";
            txtUsername.Size = new Size(235, 22);
            txtUsername.TabIndex = 1;
            // 
            // pnlPassword
            // 
            pnlPassword.BackColor = Color.FromArgb(247, 250, 252);
            pnlPassword.Controls.Add(txtPassword);
            pnlPassword.Controls.Add(picPasswordIcon);
            pnlPassword.Location = new Point(40, 210);
            pnlPassword.Name = "pnlPassword";
            pnlPassword.Size = new Size(300, 50);
            pnlPassword.TabIndex = 2;
            pnlPassword.Paint += InputPanel_Paint;
            // 
            // picPasswordIcon
            // 
            picPasswordIcon.BackColor = Color.Transparent;
            picPasswordIcon.Location = new Point(15, 15);
            picPasswordIcon.Name = "picPasswordIcon";
            picPasswordIcon.Size = new Size(20, 20);
            picPasswordIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picPasswordIcon.TabIndex = 0;
            picPasswordIcon.TabStop = false;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(247, 250, 252);
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtPassword.Location = new Point(50, 15);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(235, 22);
            txtPassword.TabIndex = 1;
            // 
            // chkRemember
            // 
            chkRemember.AutoSize = true;
            chkRemember.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            chkRemember.ForeColor = Color.FromArgb(100, 116, 139);
            chkRemember.Location = new Point(40, 290);
            chkRemember.Name = "chkRemember";
            chkRemember.Size = new Size(104, 23);
            chkRemember.TabIndex = 3;
            chkRemember.Text = "Remember me";
            chkRemember.UseVisualStyleBackColor = true;
            // 
            // lnkForgot
            // 
            lnkForgot.ActiveLinkColor = Color.FromArgb(102, 126, 234);
            lnkForgot.AutoSize = true;
            lnkForgot.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lnkForgot.LinkColor = Color.FromArgb(102, 126, 234);
            lnkForgot.Location = new Point(220, 291);
            lnkForgot.Name = "lnkForgot";
            lnkForgot.Size = new Size(120, 19);
            lnkForgot.TabIndex = 4;
            lnkForgot.TabStop = true;
            lnkForgot.Text = "Forgot password?";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(102, 126, 234);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(40, 340);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(300, 50);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Sign In";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Paint += btnLogin_Paint;
            btnLogin.MouseEnter += btnLogin_MouseEnter;
            btnLogin.MouseLeave += btnLogin_MouseLeave;
            btnLogin.Click += btnLogin_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 700);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Modern Login";
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlLoginCard.ResumeLayout(false);
            pnlLoginCard.PerformLayout();
            pnlUsername.ResumeLayout(false);
            pnlUsername.PerformLayout();
            pnlPassword.ResumeLayout(false);
            pnlPassword.PerformLayout();
            ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picUserIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPasswordIcon).EndInit();
        }

        private Panel pnlLeft;
        private Label lblWelcome;
        private Label lblDescription;
        private Panel pnlRight;
        private Panel pnlLoginCard;
        private Label lblSignIn;
        private Panel pnlUsername;
        private PictureBox picUserIcon;
        private TextBox txtUsername;
        private Panel pnlPassword;
        private PictureBox picPasswordIcon;
        private TextBox txtPassword;
        private CheckBox chkRemember;
        private LinkLabel lnkForgot;
        private Button btnLogin;
    }
}