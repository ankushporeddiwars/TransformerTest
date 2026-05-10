namespace Transformer
{
    partial class FrmLVMessgaeBox
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblMessage = new Label();
            pictureBox1 = new PictureBox();
            btnReset = new MaterialSkin.Controls.MaterialButton();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblMessage
            // 
            lblMessage.BorderStyle = BorderStyle.FixedSingle;
            lblMessage.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMessage.ForeColor = Color.FromArgb(255, 128, 0);
            lblMessage.Location = new Point(68, 79);
            lblMessage.Margin = new Padding(2, 0, 2, 0);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(302, 43);
            lblMessage.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.ErrorImage = Properties.Resources.Close1;
            pictureBox1.Location = new Point(8, 79);
            pictureBox1.Margin = new Padding(2, 1, 2, 1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(55, 42);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // btnReset
            // 
            btnReset.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnReset.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnReset.Depth = 0;
            btnReset.HighEmphasis = true;
            btnReset.Icon = null;
            btnReset.Location = new Point(153, 141);
            btnReset.Margin = new Padding(2, 3, 2, 3);
            btnReset.MouseState = MaterialSkin.MouseState.HOVER;
            btnReset.Name = "btnReset";
            btnReset.NoAccentTextColor = Color.Empty;
            btnReset.Size = new Size(64, 36);
            btnReset.TabIndex = 3;
            btnReset.Text = "OK";
            btnReset.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnReset.UseAccentColor = false;
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // FrmLVMessgaeBox
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(389, 181);
            Controls.Add(btnReset);
            Controls.Add(pictureBox1);
            Controls.Add(lblMessage);
            Margin = new Padding(2, 1, 2, 1);
            Name = "FrmLVMessgaeBox";
            Padding = new Padding(2, 30, 2, 1);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MessgaeBox";
            Load += FrmLVMessgaeBox_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public Label lblMessage;
        public PictureBox pictureBox1;
        private MaterialSkin.Controls.MaterialButton btnReset;
    }
}