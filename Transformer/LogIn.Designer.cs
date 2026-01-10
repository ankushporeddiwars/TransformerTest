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
            lblDescription = new Label();
            lblWelcome = new Label();
            pnlRight = new Panel();
            pnlLoginCard = new Panel();
            btnLogin = new Button();
            lnkForgot = new LinkLabel();
            chkRemember = new CheckBox();
            pnlPassword = new Panel();
            txtPassword = new TextBox();
            picPasswordIcon = new PictureBox();
            pnlUsername = new Panel();
            txtUsername = new TextBox();
            picUserIcon = new PictureBox();
            lblSignIn = new Label();
            pnlLeft.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlLoginCard.SuspendLayout();
            pnlPassword.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPasswordIcon).BeginInit();
            pnlUsername.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picUserIcon).BeginInit();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.Controls.Add(lblDescription);
            pnlLeft.Controls.Add(lblWelcome);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Margin = new Padding(5, 5, 5, 5);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(812, 1120);
            pnlLeft.TabIndex = 0;
            pnlLeft.Paint += pnlLeft_Paint;
            // 
            // lblDescription
            // 
            lblDescription.BackColor = Color.Transparent;
            lblDescription.Font = new Font("Segoe UI", 14F);
            lblDescription.ForeColor = Color.FromArgb(240, 240, 240);
            lblDescription.Location = new Point(81, 576);
            lblDescription.Margin = new Padding(5, 0, 5, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(618, 192);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Experience the future of digital innovation with our cutting-edge platform. Join thousands of users who trust our secure interface.";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(81, 400);
            lblWelcome.Margin = new Padding(5, 0, 5, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(593, 256);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome to\nWebsite";
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.FromArgb(248, 250, 252);
            pnlRight.Controls.Add(pnlLoginCard);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(812, 0);
            pnlRight.Margin = new Padding(5, 5, 5, 5);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(98, 96, 98, 96);
            pnlRight.Size = new Size(813, 1120);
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
            pnlLoginCard.Location = new Point(98, 96);
            pnlLoginCard.Margin = new Padding(5, 5, 5, 5);
            pnlLoginCard.Name = "pnlLoginCard";
            pnlLoginCard.Padding = new Padding(65, 64, 65, 64);
            pnlLoginCard.Size = new Size(617, 928);
            pnlLoginCard.TabIndex = 0;
            pnlLoginCard.Paint += pnlLoginCard_Paint;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(102, 126, 234);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(65, 544);
            btnLogin.Margin = new Padding(5, 5, 5, 5);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(488, 80);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Sign In";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            btnLogin.Paint += btnLogin_Paint;
            btnLogin.MouseEnter += btnLogin_MouseEnter;
            btnLogin.MouseLeave += btnLogin_MouseLeave;
            // 
            // lnkForgot
            // 
            lnkForgot.ActiveLinkColor = Color.FromArgb(102, 126, 234);
            lnkForgot.AutoSize = true;
            lnkForgot.Font = new Font("Segoe UI", 10F);
            lnkForgot.LinkColor = Color.FromArgb(102, 126, 234);
            lnkForgot.Location = new Point(358, 466);
            lnkForgot.Margin = new Padding(5, 0, 5, 0);
            lnkForgot.Name = "lnkForgot";
            lnkForgot.Size = new Size(228, 37);
            lnkForgot.TabIndex = 4;
            lnkForgot.TabStop = true;
            lnkForgot.Text = "Forgot password?";
            // 
            // chkRemember
            // 
            chkRemember.AutoSize = true;
            chkRemember.Font = new Font("Segoe UI", 10F);
            chkRemember.ForeColor = Color.FromArgb(100, 116, 139);
            chkRemember.Location = new Point(65, 464);
            chkRemember.Margin = new Padding(5, 5, 5, 5);
            chkRemember.Name = "chkRemember";
            chkRemember.Size = new Size(221, 41);
            chkRemember.TabIndex = 3;
            chkRemember.Text = "Remember me";
            chkRemember.UseVisualStyleBackColor = true;
            // 
            // pnlPassword
            // 
            pnlPassword.BackColor = Color.FromArgb(247, 250, 252);
            pnlPassword.Controls.Add(txtPassword);
            pnlPassword.Controls.Add(picPasswordIcon);
            pnlPassword.Location = new Point(65, 336);
            pnlPassword.Margin = new Padding(5, 5, 5, 5);
            pnlPassword.Name = "pnlPassword";
            pnlPassword.Size = new Size(488, 80);
            pnlPassword.TabIndex = 2;
            pnlPassword.Paint += InputPanel_Paint;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(247, 250, 252);
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 12F);
            txtPassword.Location = new Point(81, 24);
            txtPassword.Margin = new Padding(5, 5, 5, 5);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(382, 43);
            txtPassword.TabIndex = 1;
            txtPassword.Text = "dsad";
            // 
            // picPasswordIcon
            // 
            picPasswordIcon.BackColor = Color.Transparent;
            picPasswordIcon.Location = new Point(24, 24);
            picPasswordIcon.Margin = new Padding(5, 5, 5, 5);
            picPasswordIcon.Name = "picPasswordIcon";
            picPasswordIcon.Size = new Size(32, 32);
            picPasswordIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picPasswordIcon.TabIndex = 0;
            picPasswordIcon.TabStop = false;
            // 
            // pnlUsername
            // 
            pnlUsername.BackColor = Color.FromArgb(247, 250, 252);
            pnlUsername.Controls.Add(txtUsername);
            pnlUsername.Controls.Add(picUserIcon);
            pnlUsername.Location = new Point(65, 224);
            pnlUsername.Margin = new Padding(5, 5, 5, 5);
            pnlUsername.Name = "pnlUsername";
            pnlUsername.Size = new Size(488, 80);
            pnlUsername.TabIndex = 1;
            pnlUsername.Paint += InputPanel_Paint;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(247, 250, 252);
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Font = new Font("Segoe UI", 12F);
            txtUsername.Location = new Point(81, 24);
            txtUsername.Margin = new Padding(5, 5, 5, 5);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Username";
            txtUsername.Size = new Size(382, 43);
            txtUsername.TabIndex = 1;
            txtUsername.Text = "abcd";
            // 
            // picUserIcon
            // 
            picUserIcon.BackColor = Color.Transparent;
            picUserIcon.Location = new Point(24, 24);
            picUserIcon.Margin = new Padding(5, 5, 5, 5);
            picUserIcon.Name = "picUserIcon";
            picUserIcon.Size = new Size(32, 32);
            picUserIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picUserIcon.TabIndex = 0;
            picUserIcon.TabStop = false;
            // 
            // lblSignIn
            // 
            lblSignIn.Dock = DockStyle.Top;
            lblSignIn.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblSignIn.ForeColor = Color.FromArgb(45, 55, 72);
            lblSignIn.Location = new Point(65, 64);
            lblSignIn.Margin = new Padding(5, 0, 5, 0);
            lblSignIn.Name = "lblSignIn";
            lblSignIn.Size = new Size(487, 96);
            lblSignIn.TabIndex = 0;
            lblSignIn.Text = "Sign In";
            lblSignIn.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1625, 1120);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(5, 5, 5, 5);
            MaximizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Modern Login";
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlLoginCard.ResumeLayout(false);
            pnlLoginCard.PerformLayout();
            pnlPassword.ResumeLayout(false);
            pnlPassword.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPasswordIcon).EndInit();
            pnlUsername.ResumeLayout(false);
            pnlUsername.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picUserIcon).EndInit();
            ResumeLayout(false);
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