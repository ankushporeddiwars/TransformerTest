namespace Transformer
{
    partial class TwoWindingSelectionForm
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
            this.LstCombinations = new System.Windows.Forms.ListBox();
            this.BtnOk           = new MaterialSkin.Controls.MaterialButton();
            this.BtnBack         = new MaterialSkin.Controls.MaterialButton();
            this.LblTitle        = new MaterialSkin.Controls.MaterialLabel();
            this.SuspendLayout();

            // LblTitle
            this.LblTitle.AutoSize = true;
            this.LblTitle.Location = new System.Drawing.Point(12, 72);
            this.LblTitle.Text = "Select two-winding combination for Temperature Rise Test:";

            // LstCombinations
            this.LstCombinations.FormattingEnabled = true;
            this.LstCombinations.Location = new System.Drawing.Point(12, 100);
            this.LstCombinations.Name = "LstCombinations";
            this.LstCombinations.Size = new System.Drawing.Size(460, 200);

            // BtnOk
            this.BtnOk.Location = new System.Drawing.Point(280, 320);
            this.BtnOk.Name = "BtnOk";
            this.BtnOk.Text = "OK";
            this.BtnOk.Click += BtnOk_Click;

            // BtnBack
            this.BtnBack.Location = new System.Drawing.Point(180, 320);
            this.BtnBack.Name = "BtnBack";
            this.BtnBack.Text = "Back";
            this.BtnBack.Click += BtnBack_Click;

            // TwoWindingSelectionForm
            this.ClientSize = new System.Drawing.Size(500, 370);
            this.Controls.Add(this.LblTitle);
            this.Controls.Add(this.LstCombinations);
            this.Controls.Add(this.BtnOk);
            this.Controls.Add(this.BtnBack);
            this.Name = "TwoWindingSelectionForm";
            this.Text = "Winding Combination Selection";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.ListBox LstCombinations;
        private MaterialSkin.Controls.MaterialButton BtnOk;
        private MaterialSkin.Controls.MaterialButton BtnBack;
        private MaterialSkin.Controls.MaterialLabel LblTitle;
    }
}
