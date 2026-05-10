namespace Transformer
{
    partial class FrmHVMessageBox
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
            pictureBox1 = new PictureBox();
            Label1 = new Label();
            materialButton1 = new MaterialSkin.Controls.MaterialButton();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.ErrorImage = Properties.Resources.Close1;
            pictureBox1.Location = new Point(5, 70);
            pictureBox1.Margin = new Padding(2, 1, 2, 1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(55, 42);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // Label1
            // 
            Label1.BorderStyle = BorderStyle.FixedSingle;
            Label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Label1.ForeColor = Color.FromArgb(255, 128, 0);
            Label1.Location = new Point(65, 70);
            Label1.Margin = new Padding(2, 0, 2, 0);
            Label1.Name = "Label1";
            Label1.Size = new Size(302, 43);
            Label1.TabIndex = 2;
            // 
            // materialButton1
            // 
            materialButton1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            materialButton1.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            materialButton1.Depth = 0;
            materialButton1.HighEmphasis = true;
            materialButton1.Icon = null;
            materialButton1.Location = new Point(157, 132);
            materialButton1.Margin = new Padding(2, 3, 2, 3);
            materialButton1.MouseState = MaterialSkin.MouseState.HOVER;
            materialButton1.Name = "materialButton1";
            materialButton1.NoAccentTextColor = Color.Empty;
            materialButton1.Size = new Size(65, 36);
            materialButton1.TabIndex = 4;
            materialButton1.Text = "Reset";
            materialButton1.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            materialButton1.UseAccentColor = false;
            materialButton1.UseVisualStyleBackColor = true;
            materialButton1.Click += materialButton1_Click;
            // 
            // FrmHVMessageBox
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(398, 172);
            Controls.Add(materialButton1);
            Controls.Add(pictureBox1);
            Controls.Add(Label1);
            Margin = new Padding(2, 1, 2, 1);
            Name = "FrmHVMessageBox";
            Padding = new Padding(2, 30, 2, 1);
            Text = "FrmHVMessageBox";
            Load += FrmHVMessageBox_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public PictureBox pictureBox1;
        public Label Label1;
        private MaterialSkin.Controls.MaterialButton materialButton1;
    }
}