using Microsoft.Extensions.DependencyInjection;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;

namespace Transformer
{
    public partial class ModernMainForm : Form
    {
        private readonly TransformerService _transformerService;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger _logger;

        public ModernMainForm(TransformerService transformerService, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _transformerService = transformerService;
            _serviceProvider = serviceProvider;
            _logger = new Transformer.Infrastructure.Services.FileLogger();
            _logger.LogInfo("ModernMainForm initialized");
            SetupModernStyling();
        }

        private void SetupModernStyling()
        {
            // Add rounded corners and shadows to panels
            pnlDesignData.Paint += Panel_Paint;
            //pnlActions.Paint += Panel_Paint;

            // Add hover effects to buttons
            AddButtonHoverEffects();
        }

        private void Panel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            Rectangle rect = new Rectangle(0, 0, panel.Width, panel.Height);

            using (GraphicsPath path = GetRoundedRectangle(rect, 12))
            {
                // Draw shadow
                Rectangle shadowRect = new Rectangle(3, 3, rect.Width, rect.Height);
                using (GraphicsPath shadowPath = GetRoundedRectangle(shadowRect, 12))
                using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(20, 0, 0, 0)))
                {
                    e.Graphics.FillPath(shadowBrush, shadowPath);
                }

                // Draw panel background
                using (SolidBrush panelBrush = new SolidBrush(panel.BackColor))
                {
                    e.Graphics.FillPath(panelBrush, path);
                }
            }
        }

        private void AddButtonHoverEffects()
        {
            foreach (Control control in this.Controls)
            {
                AddHoverEffectsToContainer(control);
            }
        }

        private void AddHoverEffectsToContainer(Control container)
        {
            foreach (Control control in container.Controls)
            {
                if (control is Button btn)
                {
                    Color originalColor = btn.BackColor;
                    btn.MouseEnter += (s, e) => btn.BackColor = LightenColor(originalColor, 20);
                    btn.MouseLeave += (s, e) => btn.BackColor = originalColor;
                }

                if (control.HasChildren)
                {
                    AddHoverEffectsToContainer(control);
                }
            }
        }

        private Color LightenColor(Color color, int amount)
        {
            return Color.FromArgb(
                Math.Min(255, color.R + amount),
                Math.Min(255, color.G + amount),
                Math.Min(255, color.B + amount)
            );
        }

        private void btnMain_Click(object sender, EventArgs e)
        {
            _logger.LogInfo("Main button clicked - showing context menu");
            ContextMenuStrip menu = new ContextMenuStrip();
            var newItem = menu.Items.Add("➕ New Transformer");
            var editItem = menu.Items.Add("✏️ Edit Transformer");
            var test = menu.Items.Add("✏️ Test Transformer");

            newItem.Click += (s, args) =>
            {
                _logger.LogInfo("New Transformer menu item selected");
                var masterDataService = _serviceProvider.GetRequiredService<MasterDataService>();
                OpenChildForm(new NewTransformerForm(_transformerService, masterDataService, "New Transformer - Entry"));
            };
            test.Click += (s, args) =>
            {
                _logger.LogInfo("Test Transformer menu item selected");
                var masterDataService = _serviceProvider.GetRequiredService<MasterDataService>();
                var testManager = _serviceProvider.GetRequiredService<TestManager>();
                OpenChildForm(new TransformerTestingForm(_transformerService, masterDataService, testManager));
            };
            menu.Show(btnMain, new Point(0, btnMain.Height));
        }

        private void OpenChildForm(Form childForm)
        {
            // Hide existing content
            pnlDesignData.Visible = false;
            //tabControl.Visible = false;
            //pnlActions.Visible = false;
            // Set up child form
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            childForm.Margin = new Padding(0, 100, 0, 0);

            // Add to main form below header
            this.Controls.Add(childForm);
            childForm.BringToFront();
            childForm.Show();

            // Handle child form closing
            childForm.FormClosed += (s, e) =>
            {
                pnlDesignData.Visible = true;
                //tabControl.Visible = true;
               // pnlActions.Visible = true;
            };
        }

        private void btnInstruments_Click(object sender, EventArgs e)
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            var instrumentSettings = menu.Items.Add("🔧 Instrument Settings");
            var multimeter = menu.Items.Add("🔌 Multimeter");
            menu.Items.Add("⚡ Power Analyzer");
            menu.Items.Add("🔋 Oscilloscope");

            instrumentSettings.Click += (s, args) =>
            {
                var instrumentService = _serviceProvider.GetRequiredService<InstrumentSettingsService>();
                OpenChildForm(new InstrumentSettingsForm(instrumentService));
            };

            multimeter.Click += (s, args) => OpenChildForm(new MaterialDesignForm());
            menu.Show(btnInstruments, new Point(0, btnInstruments.Height));
        }

        private void btnUtility_Click(object sender, EventArgs e)
        {
            _logger.LogInfo("Utilities button clicked - showing context menu");
            ContextMenuStrip menu = new ContextMenuStrip();
            var reportDetails = menu.Items.Add("📄 Report Header");
            var userManagement = menu.Items.Add("👥 User Management");
            var trippingSettings = menu.Items.Add("⚠️ Tripping Settings");
            var designData = menu.Items.Add("📊 Design Data");

            reportDetails.Click += (s, args) =>
            {
                _logger.LogInfo("Report Header menu item selected");
                var reportHeaderService = _serviceProvider.GetRequiredService<ReportHeaderService>();
                OpenChildForm(new ReportDetails(reportHeaderService));
            };

            userManagement.Click += (s, args) =>
            {
                _logger.LogInfo("User Management menu item selected");
                var masterDataService = _serviceProvider.GetRequiredService<MasterDataService>();
                var userService = _serviceProvider.GetRequiredService<UserManagementService>();
                OpenChildForm(new UserManagementForm(userService, masterDataService));
            };

            trippingSettings.Click += (s, args) =>
            {
                _logger.LogInfo("Tripping Settings menu item selected");
                var trippingService = _serviceProvider.GetRequiredService<TrippingSettingsService>();
                OpenChildForm(new TrippingSettingsForm(trippingService));
            };

            designData.Click += (s, args) =>
            {
                _logger.LogInfo("Design Data menu item selected");
                var masterDataService = _serviceProvider.GetRequiredService<MasterDataService>();
                var designTemplateService = _serviceProvider.GetRequiredService<DesignTemplate>();
                OpenChildForm(new TransformerDesign(designTemplateService, masterDataService));
            };
            menu.Show(btnUtility, new Point(0, btnUtility.Height));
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

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ModernMainForm_Load(object sender, EventArgs e)
        {
            //dgvVoltageRatio.Rows.Add();
            dgvVoltageRatio.AllowUserToAddRows = false;
            dgvVoltageRatio.Columns[0].Width = label12.Width;
            dgvVoltageRatio.Columns[1].Width = label14.Width;
            dgvVoltageRatio.Columns[2].Width = label14.Width;
            dgvVoltageRatio.Columns[3].Width = label14.Width;
            dgvVoltageRatio.ScrollBars = ScrollBars.None;

            var temp=txtTemprature.Text;
            //
            lblResistance.Text = $"Avg Resi. @{temp} °C";
            dgvWindingResistance.AllowUserToAddRows = false;
            dgvWindingResistance.Columns[0].Width = label1.Width;
            dgvWindingResistance.Columns[1].Width = label2.Width;
            dgvWindingResistance.Columns[2].Width = label6.Width;
            dgvWindingResistance.Columns[3].Width = label11.Width;
            dgvWindingResistance.Columns[4].Width = lblResistance.Width;
            dgvWindingResistance.Columns[5].Width = label10.Width;
            dgvWindingResistance.ScrollBars = ScrollBars.None;


            //

            lblLVmilliohms.Text = $"Avg Resi. @{temp} °C";
        }
    }
}