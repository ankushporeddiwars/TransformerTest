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
            ContextMenuStrip menu = new ContextMenuStrip();
            var newItem = menu.Items.Add("➕ New Transformer");
            var editItem = menu.Items.Add("✏️ View Transformer");
            var test = menu.Items.Add("✏️ Test Transformer");
            var Tempraturetest = menu.Items.Add("🌡️ Temperature Rise Test");

            newItem.Click += (s, args) =>
            {
                _logger.LogInfo("New Transformer menu item selected");
                var masterDataService = _serviceProvider.GetRequiredService<MasterDataService>();
                var designDataService = _serviceProvider.GetRequiredService<DesignTemplate>();
                var userManagementService = _serviceProvider.GetRequiredService<UserManagementService>();
                OpenChildForm(new NewTransformerForm(_transformerService, masterDataService, designDataService, "New Transformer - Entry", userManagementService, _logger));
            };
            Tempraturetest.Click += (s, args) =>
            {
                _logger.LogInfo("Temperature Rise Test menu item selected");
                var masterDataService = _serviceProvider.GetRequiredService<MasterDataService>();
                var transformerRepository = _serviceProvider.GetRequiredService<TransformerRepository>();
                var tempratureRiseTestRepository = _serviceProvider.GetRequiredService<TemperatureRiseTestRepository>();
                OpenChildForm(new TemperatureRiseTestForm(tempratureRiseTestRepository, transformerRepository, masterDataService, _logger));
            };
            editItem.Click += (s, args) =>
            {
                _logger.LogInfo("Temperature Rise Test menu item selected");
                var _transformerService = _serviceProvider.GetRequiredService<TransformerService>();
                OpenChildForm(new ViewTransformer(_transformerService, _serviceProvider));
            };
            test.Click += (gs, gargs) =>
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
            };
            menu.Show(btnMain, new Point(0, btnMain.Height));
        }

        private void OpenChildForm(Form childForm)
        {
            // Hide existing content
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
                OpenChildForm(new InstrumentSettingsForm(instrumentService, _logger));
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
                OpenChildForm(new ReportDetails(reportHeaderService, _logger));
            };

            userManagement.Click += (s, args) =>
            {
                _logger.LogInfo("User Management menu item selected");
                var masterDataService = _serviceProvider.GetRequiredService<MasterDataService>();
                var userService = _serviceProvider.GetRequiredService<UserManagementService>();
                OpenChildForm(new UserManagementForm(userService, masterDataService, _logger));
            };

            trippingSettings.Click += (s, args) =>
            {
                _logger.LogInfo("Tripping Settings menu item selected");
                var trippingService = _serviceProvider.GetRequiredService<TrippingSettingsService>();
                OpenChildForm(new TrippingSettingsForm(trippingService, _logger));
            };

            designData.Click += (s, args) =>
            {
                _logger.LogInfo("Design Data menu item selected");
                var masterDataService = _serviceProvider.GetRequiredService<MasterDataService>();
                var designTemplateService = _serviceProvider.GetRequiredService<DesignTemplate>();
                OpenChildForm(new TransformerDesign(designTemplateService, masterDataService, _logger));
            };
            menu.Show(btnUtility, new Point(0, btnUtility.Height));
        }

        private void SetupEventHandlers()
        {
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