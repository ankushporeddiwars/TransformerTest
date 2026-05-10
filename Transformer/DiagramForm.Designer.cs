namespace Transformer
{
    partial class DiagramForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.LblTestKey = new MaterialSkin.Controls.MaterialLabel();
            this.PicDiagram = new System.Windows.Forms.PictureBox();
            this.BtnClose   = new MaterialSkin.Controls.MaterialButton();
            this.SuspendLayout();

            // LblTestKey
            this.LblTestKey.AutoSize = true;
            this.LblTestKey.Location = new System.Drawing.Point(12, 72);
            this.LblTestKey.Name = "LblTestKey";
            this.LblTestKey.Text = string.Empty;

            // PicDiagram
            this.PicDiagram.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PicDiagram.Location = new System.Drawing.Point(12, 100);
            this.PicDiagram.Name = "PicDiagram";
            this.PicDiagram.Size = new System.Drawing.Size(800, 500);
            this.PicDiagram.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PicDiagram.TabStop = false;

            // BtnClose
            this.BtnClose.Location = new System.Drawing.Point(700, 620);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Text = "Close";
            this.BtnClose.Click += BtnClose_Click;

            // DiagramForm
            this.ClientSize = new System.Drawing.Size(840, 660);
            this.Controls.Add(this.LblTestKey);
            this.Controls.Add(this.PicDiagram);
            this.Controls.Add(this.BtnClose);
            this.Name = "DiagramForm";
            this.Text = "Wiring Diagram";
            this.ResumeLayout(false);
        }

        private MaterialSkin.Controls.MaterialLabel LblTestKey;
        private System.Windows.Forms.PictureBox PicDiagram;
        private MaterialSkin.Controls.MaterialButton BtnClose;
    }
}
