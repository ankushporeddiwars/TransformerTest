using System;
using System.Drawing;
using System.Windows.Forms;

namespace Transformer
{
    public partial class ImageTile : UserControl
    {
        public string ImageCode { get; set; }
        public Image TileImage { get; set; }
        public bool IsSelected { get; private set; }
        
        public event EventHandler<string> ImageSelected;

        public ImageTile(string imageCode, Image image)
        {
            InitializeComponent();
            ImageCode = imageCode;
            TileImage = image;
            SetupTile();
        }

        private void SetupTile()
        {
            this.Size = new Size(120, 140);
            this.BorderStyle = BorderStyle.FixedSingle;
            this.BackColor = Color.White;
            this.Cursor = Cursors.Hand;
            
            var pictureBox = new PictureBox
            {
                Size = new Size(100, 100),
                Location = new Point(10, 10),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Image = TileImage
            };
            
            var lblCode = new Label
            {
                Text = ImageCode,
                Size = new Size(100, 20),
                Location = new Point(10, 115),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(76, 175, 80)
            };
            
            this.Controls.Add(pictureBox);
            this.Controls.Add(lblCode);
            
            this.Click += ImageTile_Click;
            pictureBox.Click += ImageTile_Click;
            lblCode.Click += ImageTile_Click;
        }

        private void ImageTile_Click(object sender, EventArgs e)
        {
            SetSelected(true);
            ImageSelected?.Invoke(this, ImageCode);
        }

        public void SetSelected(bool selected)
        {
            IsSelected = selected;
            this.BackColor = selected ? Color.FromArgb(227, 242, 253) : Color.White;
            this.BorderStyle = selected ? BorderStyle.Fixed3D : BorderStyle.FixedSingle;
            
            if (selected)
            {
                var pen = new Pen(Color.FromArgb(33, 150, 243), 2);
                this.Paint += (s, e) => e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Name = "ImageTile";
            this.ResumeLayout(false);
        }
    }
}