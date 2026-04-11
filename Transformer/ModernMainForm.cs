using Microsoft.Extensions.DependencyInjection;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;
using Transformer.Infrastructure.Repositories;

namespace Transformer
{
    /// <summary>
    /// ViewTransformer - Complete CRUD Implementation for TransformerTest Entity
    /// 
    /// Features:
    /// - CREATE: Add new transformer test records
    /// - READ: Load and display transformer data from database
    /// - UPDATE: Edit existing transformer test records
    /// - DELETE: Remove transformer test records (via context menu)
    /// - Data Binding: cmbTransformers dropdown populated from TransformerTest entity
    /// - Form Validation: Ensures data integrity before saving
    /// - Error Handling: Comprehensive error handling with user feedback
    /// - Logging: All operations are logged for debugging
    /// 
    /// Usage:
    /// 1. Select transformer from dropdown to view data
    /// 2. Click 'New' to create new transformer
    /// 3. Click 'Edit' to modify existing transformer
    /// 4. Click 'Save' to persist changes
    /// 5. Right-click dropdown to delete transformer
    /// </summary>
    internal class MenuRenderer : ToolStripProfessionalRenderer
    {
        public MenuRenderer() : base(new MenuColorTable()) { }
    }

    internal class MenuColorTable : ProfessionalColorTable
    {
        public override Color MenuItemSelected => Color.FromArgb(59, 130, 246);
        public override Color MenuItemBorder => Color.Transparent;
        public override Color MenuBorder => Color.FromArgb(226, 232, 240);
        public override Color ToolStripDropDownBackground => Color.White;
        public override Color ImageMarginGradientBegin => Color.White;
        public override Color ImageMarginGradientMiddle => Color.White;
        public override Color ImageMarginGradientEnd => Color.White;
    }

    public partial class ModernMainForm : Form
    {
        private readonly TransformerService _transformerService;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger _logger;
        private TransformerTest _currentTransformer;
        private bool _isEditMode = false;
        public ModernMainForm(TransformerService transformerService, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _transformerService = transformerService;
            _serviceProvider = serviceProvider;
            _logger = new Transformer.Infrastructure.Services.FileLogger();
            _logger.LogInfo("ViewTransformer initialized");
            SetupModernStyling();
            SetupEventHandlers();
        }

        private void SetupModernStyling()
        {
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
            var menu = BuildStyledMenu();
            menu.Items.Add(BuildMenuItem("➕ New Transformer", Color.FromArgb(59, 130, 246), (s, args) =>
            {
                var masterDataService = _serviceProvider.GetRequiredService<MasterDataService>();
                var designDataService = _serviceProvider.GetRequiredService<DesignTemplate>();
                var userManagementService = _serviceProvider.GetRequiredService<UserManagementService>();
                OpenChildForm(new NewTransformerForm(_transformerService, masterDataService, designDataService, "New Transformer - Entry", userManagementService, _logger));
            }));
            menu.Items.Add(BuildMenuItem("✏️ View Transformer", Color.FromArgb(59, 130, 246), (s, args) =>
            {
                var svc = _serviceProvider.GetRequiredService<TransformerService>();
                OpenChildForm(new ViewTransformer(svc, _serviceProvider));
            }));
            menu.Items.Add(BuildMenuItem("🧪 Test Transformer", Color.FromArgb(59, 130, 246), (gs, gargs) =>
            {
                var scope = _serviceProvider.CreateScope();
                var sp = scope.ServiceProvider;
                var form = new TransformerTestingForm(
                    sp.GetRequiredService<TransformerService>(),
                    sp.GetRequiredService<MasterDataService>(),
                    sp.GetRequiredService<TestManager>(),
                    sp.GetRequiredService<LotService>(),
                    sp.GetRequiredService<InstrumentSettingsService>(),
                    sp.GetRequiredService<DesignTemplate>(),
                    sp.GetRequiredService<TrippingSettingsService>(),
                    sp.GetRequiredService<Transformer.Infrastructure.Data.AppDbContext>(),
                    sp.GetRequiredService<Transformer.Applications.Interfaces.ILogger>(),
                    sp.GetRequiredService<UserManagementService>(),
                    _serviceProvider.GetRequiredService<IServiceScopeFactory>());
                form.FormClosed += (s, e) => scope.Dispose();
                OpenChildForm(form);
            }));
            menu.Items.Add(BuildMenuItem("🌡️ Temperature Rise Test", Color.FromArgb(59, 130, 246), (s, args) =>
            {
                var masterDataService = _serviceProvider.GetRequiredService<MasterDataService>();
                var transformerRepository = _serviceProvider.GetRequiredService<TransformerRepository>();
                var tempratureRiseTestRepository = _serviceProvider.GetRequiredService<TemperatureRiseTestRepository>();
                OpenChildForm(new TemperatureRiseTestForm(tempratureRiseTestRepository, transformerRepository, masterDataService, _logger));
            }));
            menu.Show(btnMain, new Point(0, btnMain.Height));
        }

        private void OpenChildForm(Form childForm)
        {
            // Close any existing child forms
            foreach (Control c in pnlContent.Controls.OfType<Form>().ToList())
                c.Dispose();
            pnlContent.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(childForm);
            childForm.BringToFront();
            childForm.Show();

            childForm.FormClosed += (s, e) => pnlContent.Controls.Remove(childForm);
        }

        private void btnInstruments_Click(object sender, EventArgs e)
        {
            var menu = BuildStyledMenu();
            menu.Items.Add(BuildMenuItem("🔧 Instrument Settings", Color.FromArgb(16, 185, 129), (s, args) =>
            {
                var instrumentService = _serviceProvider.GetRequiredService<InstrumentSettingsService>();
                OpenChildForm(new InstrumentSettingsForm(instrumentService, _logger));
            }));
            menu.Items.Add(BuildMenuItem("🔌 Multimeter", Color.FromArgb(16, 185, 129), (s, args) => OpenChildForm(new MaterialDesignForm())));
            menu.Items.Add(BuildMenuItem("⚡ Power Analyzer", Color.FromArgb(16, 185, 129), null));
            menu.Items.Add(BuildMenuItem("🔋 Oscilloscope", Color.FromArgb(16, 185, 129), null));
            menu.Show(btnInstruments, new Point(0, btnInstruments.Height));
        }

        private void btnUtility_Click(object sender, EventArgs e)
        {
            _logger.LogInfo("Utilities button clicked - showing context menu");
            var menu = BuildStyledMenu();
            menu.Items.Add(BuildMenuItem("📄 Report Header", Color.FromArgb(168, 85, 247), (s, args) =>
            {
                var reportHeaderService = _serviceProvider.GetRequiredService<ReportHeaderService>();
                OpenChildForm(new ReportDetails(reportHeaderService, _logger));
            }));
            menu.Items.Add(BuildMenuItem("👥 User Management", Color.FromArgb(168, 85, 247), (s, args) =>
            {
                var masterDataService = _serviceProvider.GetRequiredService<MasterDataService>();
                var userService = _serviceProvider.GetRequiredService<UserManagementService>();
                OpenChildForm(new UserManagementForm(userService, masterDataService, _logger));
            }));
            menu.Items.Add(BuildMenuItem("⚠️ Tripping Settings", Color.FromArgb(168, 85, 247), (s, args) =>
            {
                var trippingService = _serviceProvider.GetRequiredService<TrippingSettingsService>();
                OpenChildForm(new TrippingSettingsForm(trippingService, _logger));
            }));
            menu.Items.Add(BuildMenuItem("📊 Design Data", Color.FromArgb(168, 85, 247), (s, args) =>
            {
                var masterDataService = _serviceProvider.GetRequiredService<MasterDataService>();
                var designTemplateService = _serviceProvider.GetRequiredService<DesignTemplate>();
                OpenChildForm(new TransformerDesign(designTemplateService, masterDataService, _logger));
            }));
            menu.Show(btnUtility, new Point(0, btnUtility.Height));
        }

        private ContextMenuStrip BuildStyledMenu()
        {
            var menu = new ContextMenuStrip();
            menu.Renderer = new MenuRenderer();
            menu.Font = new Font("Segoe UI", 11F);
            menu.Padding = new Padding(0, 4, 0, 4);
            return menu;
        }

        private ToolStripMenuItem BuildMenuItem(string text, Color accentColor, EventHandler onClick)
        {
            var item = new ToolStripMenuItem(text);
            item.Font = new Font("Segoe UI", 11F);
            item.Padding = new Padding(12, 6, 20, 6);
            item.ForeColor = Color.FromArgb(30, 41, 59);
            item.BackColor = Color.White;
            item.MouseEnter += (s, e) => { item.BackColor = accentColor; item.ForeColor = Color.White; };
            item.MouseLeave += (s, e) => { item.BackColor = Color.White; item.ForeColor = Color.FromArgb(30, 41, 59); };
            if (onClick != null) item.Click += onClick;
            return item;
        }

        private void SetupEventHandlers()
        {
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            var menu = BuildStyledMenu();
            menu.Items.Add(BuildMenuItem("🖨️ Print Report", Color.FromArgb(234, 88, 12), (s, args) =>
            {
                var scope = _serviceProvider.CreateScope();
                var sp = scope.ServiceProvider;
                var form = new FrmReportSelection(
                    sp.GetRequiredService<TransformerService>(),
                    sp.GetRequiredService<LotService>(),
                    sp.GetRequiredService<ReportDataService>(),
                    _logger,
                    _serviceProvider.GetRequiredService<IServiceScopeFactory>());
                form.FormClosed += (s2, e2) => scope.Dispose();
                OpenChildForm(form);
            }));
            menu.Show(btnReports, new Point(0, btnReports.Height));
        }

        private void ModernMainForm_Load(object sender, EventArgs e)
        {
            try
            {
                SetFormMode(false);
            }
            catch (Exception ex)
            {
                _logger.LogError("ViewTransformer: Error on load", ex);
            }
        }

        private void SetFormMode(bool editMode)
        {
            _isEditMode = editMode;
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