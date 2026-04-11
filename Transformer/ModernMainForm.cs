using Microsoft.Extensions.DependencyInjection;
using System.Drawing.Drawing2D;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;
using Transformer.Infrastructure.Repositories;

namespace Transformer
{
    // ── ContextMenu renderer ─────────────────────────────────────────────────
    internal class MenuRenderer : ToolStripProfessionalRenderer
    {
        public MenuRenderer() : base(new MenuColorTable()) { }
    }

    internal class MenuColorTable : ProfessionalColorTable
    {
        public override Color MenuItemSelected            => Color.FromArgb(37, 99, 235);
        public override Color MenuItemBorder              => Color.Transparent;
        public override Color MenuBorder                  => Color.FromArgb(30, 41, 59);
        public override Color ToolStripDropDownBackground => Color.FromArgb(15, 23, 42);
        public override Color ImageMarginGradientBegin    => Color.FromArgb(15, 23, 42);
        public override Color ImageMarginGradientMiddle   => Color.FromArgb(15, 23, 42);
        public override Color ImageMarginGradientEnd      => Color.FromArgb(15, 23, 42);
    }

    public partial class ModernMainForm : Form
    {
        // ═══════════════════════════════════════════════════════════════════════
        //  DESIGN TOKENS  — Stripe / SaaS dashboard palette
        // ═══════════════════════════════════════════════════════════════════════
        private static readonly Color T_SidebarBg   = Color.FromArgb(15,  23,  42);  // #0F172A
        private static readonly Color T_SectionHdr  = Color.FromArgb(156, 163, 175); // #9CA3AF
        private static readonly Color T_ItemText    = Color.FromArgb(229, 231, 235); // #E5E7EB
        private static readonly Color T_Hover       = Color.FromArgb(30,  41,  59);  // #1E293B
        private static readonly Color T_Active      = Color.FromArgb(37,  99,  235); // #2563EB
        private static readonly Color T_Accent      = Color.FromArgb(56,  189, 248); // #38BDF8
        private static readonly Color T_Indicator   = Color.FromArgb(56,  189, 248); // #38BDF8
        private static readonly Color T_Divider     = Color.FromArgb(30,  41,  59);  // #1E293B
        private static readonly Color T_LogoutText  = Color.FromArgb(248, 113, 113); // #F87171
        private static readonly Color T_LogoutHover = Color.FromArgb(127, 29,  29);  // #7F1D1D

        // Typography
        private static readonly Font F_SectionHdr = new Font("Segoe UI", 8F,  FontStyle.Bold);
        private static readonly Font F_MenuItem   = new Font("Segoe UI", 10F, FontStyle.Regular);
        private static readonly Font F_MenuBold   = new Font("Segoe UI", 10F, FontStyle.Bold);

        // Layout constants
        private const int SW         = 260;   // sidebar expanded width
        private const int SW_COLLAPSED = 48;  // sidebar collapsed width (icon strip)
        private const int IH  = 40;    // menu item height
        private const int SHH = 28;    // section header height
        private const int IND = 3;     // active indicator width (px)

        // ── State ─────────────────────────────────────────────────────────────
        private readonly TransformerService _transformerService;
        private readonly IServiceProvider   _serviceProvider;
        private readonly ILogger            _logger;
        private TransformerTest             _currentTransformer;
        private bool                        _isEditMode;

        // Active item tracking
        private Panel  _activeRow;
        private Panel  _activeIndicator;
        private Button _activeBtn;

        // Collapse/expand state
        private bool   _sidebarExpanded = true;
        private System.Windows.Forms.Timer  _collapseTimer;
        private int    _collapseTarget;

        public ModernMainForm(TransformerService transformerService, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _transformerService = transformerService;
            _serviceProvider    = serviceProvider;
            _logger             = new Transformer.Infrastructure.Services.FileLogger();
            InitCollapseTimer();
            BuildSidebar();
        }

        // ═══════════════════════════════════════════════════════════════════════
        //  COLLAPSE / EXPAND
        // ═══════════════════════════════════════════════════════════════════════
        private void InitCollapseTimer()
        {
            _collapseTimer          = new System.Windows.Forms.Timer();
            _collapseTimer.Interval = 12;   // ~80fps animation
            _collapseTimer.Tick    += CollapseTimer_Tick;
        }

        private void CollapseTimer_Tick(object sender, EventArgs e)
        {
            int step = 18;
            if (Math.Abs(pnlSidebar.Width - _collapseTarget) <= step)
            {
                pnlSidebar.Width = _collapseTarget;
                _collapseTimer.Stop();
                // Show/hide text labels after animation completes
                SetNavTextVisible(_sidebarExpanded);
            }
            else
            {
                pnlSidebar.Width += pnlSidebar.Width < _collapseTarget ? step : -step;
            }
        }

        private void AnimateSidebar(bool expand)
        {
            _sidebarExpanded = expand;
            _collapseTarget  = expand ? SW : SW_COLLAPSED;
            if (!expand) SetNavTextVisible(false);  // hide text immediately on collapse
            _collapseTimer.Start();
        }

        // Show/hide the text portion of every nav button (keep icons visible)
        private void SetNavTextVisible(bool visible)
        {
            pnlLogoArea.Visible   = visible;
            pnlLogoDivider.Visible = visible;
            foreach (Control c in pnlNavInner.Controls)
            {
                if (c is Panel row)
                {
                    foreach (Control rc in row.Controls)
                    {
                        if (rc is Button btn)
                            btn.Text = visible ? (string)btn.Tag : "";
                    }
                }
                if (c is Label lbl)
                    lbl.Visible = visible;
            }
        }

        // Called when user clicks inside the hosted child form
        private void AttachCollapseOnClick(Form childForm)
        {
            // Only auto-collapse on large screens (width > 1400px)
            if (Screen.PrimaryScreen.Bounds.Width <= 1400) return;

            AttachClickRecursive(childForm);
        }

        private void AttachClickRecursive(Control parent)
        {
            parent.MouseClick += ContentArea_Click;
            foreach (Control c in parent.Controls)
                AttachClickRecursive(c);
        }

        private void ContentArea_Click(object sender, MouseEventArgs e)
        {
            if (_sidebarExpanded)
                AnimateSidebar(false);
        }

        // Expand sidebar when user hovers over the collapsed strip
        private void PnlSidebar_MouseEnter(object sender, EventArgs e)
        {
            if (!_sidebarExpanded)
                AnimateSidebar(true);
        }

        // ═══════════════════════════════════════════════════════════════════════
        //  SIDEBAR BUILDER
        // ═══════════════════════════════════════════════════════════════════════
        private void BuildSidebar()
        {
            pnlNavInner.Controls.Clear();

            // ── TRANSFORMER ──────────────────────────────────────────────────
            AddSection("TRANSFORMER");
            AddMenuItem("⊕  New Transformer",  () => Open(CreateNewTransformerForm()));
            AddMenuItem("◈  View Transformer",  () => Open(CreateViewTransformerForm()));
            AddMenuItem("⚗  Test Transformer",  () => Open(CreateTestingForm()));
            AddMenuItem("⊙  Temperature Rise",  () => Open(CreateTempRiseForm()));

            // ── INSTRUMENTS ──────────────────────────────────────────────────
            AddSection("INSTRUMENTS");
            AddMenuItem("⚙  Instrument Settings", () => Open(CreateInstrumentSettingsForm()));
            AddMenuItem("⊡  Multimeter",            () => Open(new MaterialDesignForm()));
            AddMenuItem("⚡  Power Analyzer",        null);
            AddMenuItem("⊟  Oscilloscope",           null);

            // ── UTILITIES ────────────────────────────────────────────────────
            AddSection("UTILITIES");
            AddMenuItem("☰  Report Header",     () => Open(CreateReportDetailsForm()));
            AddMenuItem("⊕  User Management",   () => Open(CreateUserManagementForm()));
            AddMenuItem("⚠  Tripping Settings", () => Open(CreateTrippingSettingsForm()));
            AddMenuItem("◧  Design Data",        () => Open(CreateDesignDataForm()));

            // ── REPORTS ──────────────────────────────────────────────────────
            AddSection("REPORTS");
            AddMenuItem("⊞  Print Report", () => Open(CreateReportSelectionForm()));

            // ── Divider + Logout ─────────────────────────────────────────────
            pnlNavInner.Controls.Add(MakeDivider());
            AddLogout();
        }

        // ── Section header label ──────────────────────────────────────────────
        private void AddSection(string title)
        {
            // Top spacing before each section (except first)
            if (pnlNavInner.Controls.Count > 0)
                pnlNavInner.Controls.Add(new Panel
                {
                    Width     = SW,
                    Height    = 4,
                    BackColor = T_SidebarBg,
                    Margin    = Padding.Empty
                });

            var lbl = new Label
            {
                Text      = title,
                Width     = SW,
                Height    = SHH,
                BackColor = T_SidebarBg,
                ForeColor = T_SectionHdr,
                Font      = F_SectionHdr,
                TextAlign = ContentAlignment.BottomLeft,
                Padding   = new Padding(16, 0, 0, 4),
                Margin    = new Padding(0, 10, 0, 2)
            };
            pnlNavInner.Controls.Add(lbl);
        }

        // ── Reusable menu item builder ────────────────────────────────────────
        // Spec: FlatStyle=Flat, BorderSize=0, TextAlign=MiddleLeft,
        //       left padding, MouseOverBackColor explicit, 3px indicator
        private void AddMenuItem(string text, Action onClick)
        {
            var row = new Panel
            {
                Width     = SW,
                Height    = IH,
                BackColor = T_SidebarBg,
                Margin    = new Padding(0, 2, 0, 2),
                Padding   = Padding.Empty,
                Cursor    = Cursors.Hand
            };

            // 3px left indicator strip (spec: 3–4px accent color for active)
            var indicator = new Panel
            {
                Width     = IND,
                Height    = IH,
                Location  = new Point(0, 0),
                BackColor = Color.Transparent
            };

            // Menu button — store original text in Tag for collapse/expand
            var btn = new Button
            {
                Text     = text,
                Tag      = text,   // preserve text for restore after expand
                Size     = new Size(SW - IND, IH),
                Location = new Point(IND, 0),
                Cursor   = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            StyleMenuButton(btn, T_ItemText, T_SidebarBg);

            row.Controls.Add(indicator);
            row.Controls.Add(btn);

            // ── Hover effect ─────────────────────────────────────────────────
            void Enter(object s, EventArgs e)
            {
                if (row == _activeRow) return;
                row.BackColor = T_Hover;
                btn.BackColor = Color.Transparent;
                btn.ForeColor = T_Accent;   // icon/text accent on hover
            }
            void Leave(object s, EventArgs e)
            {
                if (row == _activeRow) return;
                row.BackColor = T_SidebarBg;
                btn.BackColor = Color.Transparent;
                btn.ForeColor = T_ItemText;
            }

            row.MouseEnter += Enter;
            row.MouseLeave += Leave;
            btn.MouseEnter += Enter;
            btn.MouseLeave += Leave;

            // ── Click — set active ────────────────────────────────────────────
            void Activate()
            {
                // Deactivate previous
                if (_activeRow != null)
                {
                    _activeRow.BackColor = T_SidebarBg;
                    if (_activeIndicator != null) _activeIndicator.BackColor = Color.Transparent;
                    if (_activeBtn != null)
                    {
                        _activeBtn.BackColor = Color.Transparent;
                        _activeBtn.ForeColor = T_ItemText;
                        _activeBtn.Font      = F_MenuItem;
                    }
                }

                // Activate current
                _activeRow              = row;
                _activeIndicator        = indicator;
                _activeBtn              = btn;
                row.BackColor           = T_Active;
                indicator.BackColor     = T_Indicator;
                btn.BackColor           = Color.Transparent;
                btn.ForeColor           = Color.White;
                btn.Font                = F_MenuBold;   // bold when active
            }

            btn.Click += (s, e) => { if (onClick != null) { Activate(); onClick(); } };
            row.Click += (s, e) => { if (onClick != null) { Activate(); onClick(); } };

            pnlNavInner.Controls.Add(row);
        }

        // ── Reusable button styling method (spec requirement) ─────────────────
        private static void StyleMenuButton(Button btn, Color foreColor, Color backColor)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = backColor;
            btn.ForeColor = foreColor;
            btn.Font      = F_MenuItem;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding   = new Padding(12, 0, 0, 0);   // left padding so text doesn't touch edge
            btn.FlatAppearance.BorderSize        = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.Transparent;  // we handle hover manually
            btn.FlatAppearance.MouseDownBackColor = Color.Transparent;
        }

        // ── Logout button ─────────────────────────────────────────────────────
        // Spec: #F87171 text, hover #7F1D1D
        private void AddLogout()
        {
            var row = new Panel
            {
                Width     = SW,
                Height    = IH,
                BackColor = T_SidebarBg,
                Margin    = new Padding(0, 2, 0, 2),
                Padding   = Padding.Empty,
                Cursor    = Cursors.Hand
            };

            var btn = new Button
            {
                Text     = "⊗  Logout",
                Size     = new Size(SW, IH),
                Location = new Point(0, 0),
                Cursor   = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            StyleMenuButton(btn, T_LogoutText, T_SidebarBg);

            row.Controls.Add(btn);

            row.MouseEnter += (s, e) => { row.BackColor = T_LogoutHover; btn.BackColor = Color.Transparent; };
            row.MouseLeave += (s, e) => { row.BackColor = T_SidebarBg;   btn.BackColor = Color.Transparent; };
            btn.MouseEnter += (s, e) => { row.BackColor = T_LogoutHover; btn.BackColor = Color.Transparent; };
            btn.MouseLeave += (s, e) => { row.BackColor = T_SidebarBg;   btn.BackColor = Color.Transparent; };

            pnlNavInner.Controls.Add(row);
        }

        // ── Divider ───────────────────────────────────────────────────────────
        private Panel MakeDivider() => new Panel
        {
            Width     = SW,
            Height    = 1,
            BackColor = T_Divider,
            Margin    = new Padding(0, 8, 0, 8)
        };

        // ═══════════════════════════════════════════════════════════════════════
        //  CHILD FORM HOST
        // ═══════════════════════════════════════════════════════════════════════
        private void Open(Form f) => OpenChildForm(f);

        private void OpenChildForm(Form childForm)
        {
            foreach (Control c in pnlContent.Controls.OfType<Form>().ToList())
                c.Dispose();
            pnlContent.Controls.Clear();

            childForm.TopLevel        = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock            = DockStyle.Fill;

            pnlContent.Controls.Add(childForm);
            childForm.BringToFront();
            childForm.Show();
            childForm.FormClosed += (s, e) => pnlContent.Controls.Remove(childForm);

            // Attach collapse-on-click to the newly opened form
            AttachCollapseOnClick(childForm);
        }

        // ═══════════════════════════════════════════════════════════════════════
        //  FORM FACTORIES
        // ═══════════════════════════════════════════════════════════════════════
        private Form CreateNewTransformerForm()
        {
            var md = _serviceProvider.GetRequiredService<MasterDataService>();
            var dd = _serviceProvider.GetRequiredService<DesignTemplate>();
            var um = _serviceProvider.GetRequiredService<UserManagementService>();
            return new NewTransformerForm(_transformerService, md, dd, "New Transformer - Entry", um, _logger);
        }

        private Form CreateViewTransformerForm() =>
            new ViewTransformer(_serviceProvider.GetRequiredService<TransformerService>(), _serviceProvider);

        private Form CreateTestingForm()
        {
            var scope = _serviceProvider.CreateScope();
            var sp    = scope.ServiceProvider;
            var form  = new TransformerTestingForm(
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
            return form;
        }

        private Form CreateTempRiseForm()
        {
            var md = _serviceProvider.GetRequiredService<MasterDataService>();
            var tr = _serviceProvider.GetRequiredService<TemperatureRiseTestRepository>();
            var xr = _serviceProvider.GetRequiredService<TransformerRepository>();
            return new TemperatureRiseTestForm(tr, xr, md, _logger);
        }

        private Form CreateInstrumentSettingsForm() =>
            new InstrumentSettingsForm(_serviceProvider.GetRequiredService<InstrumentSettingsService>(), _logger);

        private Form CreateReportDetailsForm() =>
            new ReportDetails(_serviceProvider.GetRequiredService<ReportHeaderService>(), _logger);

        private Form CreateUserManagementForm()
        {
            var md = _serviceProvider.GetRequiredService<MasterDataService>();
            var us = _serviceProvider.GetRequiredService<UserManagementService>();
            return new UserManagementForm(us, md, _logger);
        }

        private Form CreateTrippingSettingsForm() =>
            new TrippingSettingsForm(_serviceProvider.GetRequiredService<TrippingSettingsService>(), _logger);

        private Form CreateDesignDataForm()
        {
            var md = _serviceProvider.GetRequiredService<MasterDataService>();
            var ds = _serviceProvider.GetRequiredService<DesignTemplate>();
            return new TransformerDesign(ds, md, _logger);
        }

        private Form CreateReportSelectionForm()
        {
            var scope = _serviceProvider.CreateScope();
            var sp    = scope.ServiceProvider;
            var form  = new FrmReportSelection(
                sp.GetRequiredService<TransformerService>(),
                sp.GetRequiredService<LotService>(),
                sp.GetRequiredService<ReportDataService>(),
                _logger,
                _serviceProvider.GetRequiredService<IServiceScopeFactory>());
            form.FormClosed += (s, e) => scope.Dispose();
            return form;
        }

        private void ModernMainForm_Load(object sender, EventArgs e)
        {
            _isEditMode = false;
            pnlSidebar.MouseEnter   += PnlSidebar_MouseEnter;
            pnlNavScroll.MouseEnter += PnlSidebar_MouseEnter;
            try
            {
                string imgPath = System.IO.Path.Combine(Application.StartupPath, "Resources", "Backroun_Image.png");
                if (System.IO.File.Exists(imgPath))
                {
                    this.BackgroundImage       = Image.FromFile(imgPath);
                    this.BackgroundImageLayout = ImageLayout.Stretch;
                }
            }
            catch { }
        }

        private GraphicsPath GetRoundedRectangle(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d    = radius * 2;
            path.AddArc(rect.X,         rect.Y,          d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y,          d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d,   0, 90);
            path.AddArc(rect.X,         rect.Bottom - d, d, d,  90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
