using System.Drawing.Drawing2D;
using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;

namespace Transformer
{
    public partial class Login : Form
    {
        private bool isHovering = false;
        private readonly AuthService _auth;
        private readonly TransformerService _transformerService;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger _logger;

        public Login(AuthService authService, TransformerService transformerService, IServiceProvider serviceProvider)
        {
            InitializeComponent();

            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
            _auth = authService;
            _transformerService = transformerService;
            _serviceProvider = serviceProvider;
            _logger = new Transformer.Infrastructure.Services.FileLogger();
            _logger.LogInfo("Login form initialized");
            AcceptButton = btnLogin;
            FixIconDisplay();
            CreateIconImages();
            CreateTransformerIcon();
        }

        private void FixIconDisplay()
        {
            txtUsername.Enter += (s, e) => { pnlUsername.BackColor = Color.White; txtUsername.Refresh(); };
            txtUsername.Leave += (s, e) => { pnlUsername.BackColor = Color.FromArgb(247, 250, 252); txtUsername.Refresh(); };
            txtPassword.Enter += (s, e) => { pnlPassword.BackColor = Color.White; txtPassword.Refresh(); };
            txtPassword.Leave += (s, e) => { pnlPassword.BackColor = Color.FromArgb(247, 250, 252); txtPassword.Refresh(); };
        }

        private void CreateIconImages()
        {
            picUserIcon.Image = CreateUserIcon();
            picPasswordIcon.Image = CreatePasswordIcon();
        }

        private Bitmap CreateUserIcon()
        {
            Bitmap icon = new Bitmap(20, 20);
            using (Graphics g = Graphics.FromImage(icon))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(102, 126, 234)))
                {
                    g.FillEllipse(brush, 6, 2, 8, 8);
                    g.FillEllipse(brush, 2, 12, 16, 8);
                }
            }
            return icon;
        }

        private Bitmap CreatePasswordIcon()
        {
            Bitmap icon = new Bitmap(20, 20);
            using (Graphics g = Graphics.FromImage(icon))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(102, 126, 234)))
                using (Pen pen = new Pen(Color.FromArgb(102, 126, 234), 2))
                {
                    g.DrawRectangle(pen, 4, 8, 12, 10);
                    g.DrawArc(pen, 6, 4, 8, 8, 180, 180);
                    g.FillEllipse(brush, 9, 12, 2, 2);
                }
            }
            return icon;
        }

        private void CreateTransformerIcon()
        {
            Bitmap icon = new Bitmap(150, 120);
            using (Graphics g = Graphics.FromImage(icon))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen pen = new Pen(Color.White, 3))
                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    // Transformer coils
                    g.DrawEllipse(pen, 30, 30, 40, 60);
                    g.DrawEllipse(pen, 80, 30, 40, 60);

                    // Core lines
                    g.DrawLine(pen, 50, 20, 50, 100);
                    g.DrawLine(pen, 100, 20, 100, 100);

                    // Connection lines
                    g.DrawLine(pen, 50, 35, 30, 35);
                    g.DrawLine(pen, 50, 85, 30, 85);
                    g.DrawLine(pen, 100, 35, 120, 35);
                    g.DrawLine(pen, 100, 85, 120, 85);
                }
            }
            picTransformer.Image = icon;
        }

        private void pnlLeft_Paint(object sender, PaintEventArgs e)
        {
            // Create gradient background
            using (LinearGradientBrush brush = new LinearGradientBrush(
                pnlLeft.ClientRectangle,
                Color.FromArgb(102, 126, 234),  // Purple
                Color.FromArgb(118, 75, 162),   // Pink-Purple
                LinearGradientMode.Horizontal))
            {
                // Add color blend for orange tones
                ColorBlend colorBlend = new ColorBlend();
                colorBlend.Colors = new Color[] {
                    Color.FromArgb(102, 126, 234),  // Purple
                    Color.FromArgb(118, 75, 162),   // Pink-Purple  
                    Color.FromArgb(240, 147, 251),  // Pink
                    Color.FromArgb(255, 154, 158)   // Orange-Pink
                };
                colorBlend.Positions = new float[] { 0.0f, 0.3f, 0.7f, 1.0f };
                brush.InterpolationColors = colorBlend;

                e.Graphics.FillRectangle(brush, pnlLeft.ClientRectangle);
            }

            // Draw geometric shapes
            DrawGeometricShapes(e.Graphics);
        }

        private void DrawGeometricShapes(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Shape 1 - Large circle
            using (SolidBrush shapeBrush = new SolidBrush(Color.FromArgb(30, 255, 255, 255)))
            {
                g.FillEllipse(shapeBrush, 350, 80, 200, 200);
            }

            // Shape 2 - Medium circle
            using (SolidBrush shapeBrush = new SolidBrush(Color.FromArgb(20, 255, 255, 255)))
            {
                g.FillEllipse(shapeBrush, 50, 450, 150, 150);
            }

            // Shape 3 - Small circle
            using (SolidBrush shapeBrush = new SolidBrush(Color.FromArgb(25, 255, 255, 255)))
            {
                g.FillEllipse(shapeBrush, 300, 500, 100, 100);
            }

            // Glowing effects
            using (PathGradientBrush glowBrush = new PathGradientBrush(
                new Point[] { new Point(400, 150), new Point(450, 100), new Point(500, 150), new Point(450, 200) }))
            {
                glowBrush.CenterColor = Color.FromArgb(40, 255, 255, 255);
                glowBrush.SurroundColors = new Color[] { Color.Transparent };
                g.FillEllipse(glowBrush, 350, 80, 200, 200);
            }
        }

        private void pnlLoginCard_Paint(object sender, PaintEventArgs e)
        {
            // Draw rounded corners and shadow
            Rectangle rect = new Rectangle(0, 0, pnlLoginCard.Width, pnlLoginCard.Height);
            using (GraphicsPath path = GetRoundedRectangle(rect, 20))
            {
                // Shadow
                Rectangle shadowRect = new Rectangle(5, 5, rect.Width, rect.Height);
                using (GraphicsPath shadowPath = GetRoundedRectangle(shadowRect, 20))
                using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(20, 0, 0, 0)))
                {
                    e.Graphics.FillPath(shadowBrush, shadowPath);
                }

                // Card background
                using (SolidBrush cardBrush = new SolidBrush(Color.White))
                {
                    e.Graphics.FillPath(cardBrush, path);
                }
            }
        }

        private void InputPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            Rectangle rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);

            using (GraphicsPath path = GetRoundedRectangle(rect, 12))
            {
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(247, 250, 252)))
                {
                    e.Graphics.FillPath(brush, path);
                }

                using (Pen borderPen = new Pen(Color.FromArgb(226, 232, 240), 2))
                {
                    e.Graphics.DrawPath(borderPen, path);
                }
            }
        }

        private void btnLogin_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, btnLogin.Width, btnLogin.Height);

            using (GraphicsPath path = GetRoundedRectangle(rect, 12))
            {
                Color startColor = isHovering ? Color.FromArgb(118, 75, 162) : Color.FromArgb(102, 126, 234);
                Color endColor = isHovering ? Color.FromArgb(240, 147, 251) : Color.FromArgb(118, 75, 162);

                using (LinearGradientBrush brush = new LinearGradientBrush(rect, startColor, endColor, LinearGradientMode.Horizontal))
                {
                    e.Graphics.FillPath(brush, path);
                }
            }

            // Draw text on top of the custom gradient (base renderer draws text first, then our Paint fires and covers it)
            TextRenderer.DrawText(e.Graphics, btnLogin.Text, btnLogin.Font, rect, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void btnLogin_MouseEnter(object sender, EventArgs e)
        {
            isHovering = true;
            btnLogin.Invalidate();
        }

        private void btnLogin_MouseLeave(object sender, EventArgs e)
        {
            isHovering = false;
            btnLogin.Invalidate();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter username and password.", "Login Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "Signing in...";
            btnLogin.Invalidate();

            try
            {
                _logger.LogInfo($"Login attempt for user: {txtUsername.Text.Trim()}");

                var request = new LoginRequestDto
                {
                    Username = txtUsername.Text.Trim(),
                    Password = txtPassword.Text
                };

                var loggedInUser = await _auth.LoginAsync(request);

                if (loggedInUser != null)
                {
                    _logger.LogInfo($"Login successful for user: {txtUsername.Text.Trim()}");
                    this.Hide();
                    ModernMainForm mainForm = new ModernMainForm(_transformerService, _serviceProvider, loggedInUser);
                    mainForm.ShowDialog();
                    this.Close();
                }
                else
                {
                    _logger.LogWarning($"Login failed - invalid credentials for user: {txtUsername.Text.Trim()}");
                    MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Login error for user {txtUsername.Text.Trim()}", ex);
                MessageBox.Show("An error occurred during login. Please try again.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "SIGN IN";
                btnLogin.Invalidate();
            }
        }

        private GraphicsPath GetRoundedRectangle(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }
    }
}