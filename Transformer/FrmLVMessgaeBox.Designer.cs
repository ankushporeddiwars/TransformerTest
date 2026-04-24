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
            btnReset = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblMessage
            // 
            lblMessage.BorderStyle = BorderStyle.FixedSingle;
            lblMessage.Location = new Point(128, 33);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(560, 89);
            lblMessage.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.ErrorImage = Properties.Resources.Close1;
            pictureBox1.Location = new Point(17, 33);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(102, 89);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(238, 186);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(219, 58);
            btnReset.TabIndex = 2;
            btnReset.Text = "Ok";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // FrmLVMessgaeBox
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(722, 294);
            Controls.Add(btnReset);
            Controls.Add(pictureBox1);
            Controls.Add(lblMessage);
            Name = "FrmLVMessgaeBox";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MessgaeBox";
            Load += FrmLVMessgaeBox_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        public Label lblMessage;
        public PictureBox pictureBox1;
        public Button btnReset;
    }
}