using Microsoft.Extensions.DependencyInjection;
using System.Drawing.Drawing2D;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;
using Transformer.Infrastructure.Repositories;

namespace Transformer
{
    public partial class ModernMainForm : Form
    {
        private static readonly Color T_SidebarBg   = Color.FromArgb(15,  23,  42);
        private static readonly Color T_SectionHdr  = Color.FromArgb(156, 163, 175);
        private static readonly Color T_ItemText    = Color.FromArgb(229, 231, 235);
        private static readonly Color T_Hover       = Color.FromArgb(30,  41,  59);
        private static readonly Color T_Active      = Color.FromArgb(37,  99,  235);
        private static readonly Color T_Accent      = Color.FromArgb(56,  189, 248);
        private static readonly Color T_Indicator   = Color.FromArgb(56,  189, 248);
        private static readonly Color T_Divider     = Color.FromArgb(30,  41,  59);
        private static readonly Color T_LogoutText  = Color.FromArgb(248, 113, 113);
        private static readonly Color T_LogoutHover = Color.FromArgb(127, 29,  29);

        private static readonly Font F_SectionHdr = new Font("Segoe UI", 9F,  FontStyle.Bold);
        private static readonly Font F_MenuItem   = new Font("Segoe UI", 10F, FontStyle.Regular);
        private static readonly Font F_MenuBold   = new Font("Segoe UI", 10F, FontStyle.Bold);
        private static readonly Font F_Icon       = new Font("Segoe UI", 13F);

        private const int SW           = 260;
        private const int SW_COLLAPSED = 48;
        private const int IH           = 44;   // item height
        private const int GH           = 40;   // group header height
        private const int IND          = 3;    // indicator width
        private const int ICON_W       = 44;   // icon column width
        private const int ITEM_GAP     = 2;    // gap between sub-items
        private const int GROUP_GAP    = 10;   // gap before each group
        private const int SUB_INDENT   = 12;   // extra left indent for sub-items

        private record GroupEntry(Panel Container, Panel SubContainer, Label Chevron, bool Expanded);
        private readonly List<GroupEntry> _groups = new();
        private GroupEntry _pendingGroup;

        private readonly TransformerService _transformerService;
        private readonly IServiceProvider   _serviceProvider;
        private readonly ILogger            _logger;
        private TransformerTest             _currentTransformer;
        private bool                        _isEditMode;

        private Panel  _activeRow;
        private Panel  _activeIndicator;

        private bool   _sidebarExpanded = true;
        private System.Windows.Forms.Timer _collapseTimer;
        private int    _collapseTarget;

        public ModernMainForm()
        {
            InitializeComponent();
        }

        public ModernMainForm(TransformerService transformerService, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _transformerService = transformerService;
            _serviceProvider    = serviceProvider;
            _logger             = new Transformer.Infrastructure.Services.FileLogger();
            InitCollapseTimer();
            BuildSidebar();
        }

        // ── Collapse / Expand ─────────────────────────────────────────────────
        private void InitCollapseTimer()
        {
            _collapseTimer          = new System.Windows.Forms.Timer();
            _collapseTimer.Interval = 12;
            _collapseTimer.Tick    += CollapseTimer_Tick;
        }

        private void CollapseTimer_Tick(object sender, EventArgs e)
        {
            int step = 18;
            if (Math.Abs(pnlSidebar.Width - _collapseTarget) <= step)
            {
                pnlSidebar.Width = _collapseTarget;
                _collapseTimer.Stop();
                SetNavTextVisible(_sidebarExpanded);
                btnToggle.Visible = !_sidebarExpanded;
                btnToggle.BringToFront();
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
            if (!expand) SetNavTextVisible(false);
            _collapseTimer.Start();
        }

        private void SetNavTextVisible(bool visible)
        {
            pnlLogoArea.Visible    = visible;
            pnlLogoDivider.Visible = visible;
            foreach (Control c in pnlNavInner.Controls)
            {
                if (c is Panel row)
                    foreach (Control rc in row.Controls)
                        if (rc is Label lbl && lbl.Tag is string t)
                            lbl.Visible = visible || t == "icon";
            }
        }

        private void AttachCollapseOnClick(Form childForm)
        {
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
            if (_sidebarExpanded) AnimateSidebar(false);
        }

        private void PnlSidebar_MouseEnter(object sender, EventArgs e)
        {
            if (!_sidebarExpanded) AnimateSidebar(true);
        }

        // ── Sidebar Builder ───────────────────────────────────────────────────
        private void BuildSidebar()
        {
            // Replace pnlNavInner with a FlowLayoutPanel so groups reflow automatically
            pnlNavInner.Controls.Clear();
            _groups.Clear();

            BeginGroup("⊞", "TRANSFORMER");
            AddSubItem("⊕", "New Transformer",    () => Open(CreateNewTransformerForm()));
            AddSubItem("◈", "View Transformer",   () => Open(CreateViewTransformerForm()));
            AddSubItem("⚗", "Test Transformer",   () => Open(CreateTestingForm()));
            AddSubItem("⊙", "Temperature Rise",   () => Open(CreateTempRiseForm()));
            EndGroup();

            BeginGroup("⚙", "INSTRUMENTS");
            AddSubItem("⚙", "Instrument Settings", () => Open(CreateInstrumentSettingsForm()));
            AddSubItem("⊡", "Multimeter",           () => Open(new MaterialDesignForm()));
            AddSubItem("⚡", "Power Analyzer",       null);
            AddSubItem("⊟", "Oscilloscope",          null);
            EndGroup();

            BeginGroup("☰", "UTILITIES");
            AddSubItem("☰", "Report Header",     () => Open(CreateReportDetailsForm()));
            AddSubItem("⊕", "User Management",   () => Open(CreateUserManagementForm()));
            AddSubItem("⚠", "Tripping Settings", () => Open(CreateTrippingSettingsForm()));
            AddSubItem("◧", "Design Data",        () => Open(CreateDesignDataForm()));
            EndGroup();

            BeginGroup("⊞", "REPORTS");
            AddSubItem("⊞", "Print Report", () => Open(CreateReportSelectionForm()));
            EndGroup();

            pnlNavInner.Controls.Add(MakeDivider());
            AddLogout();
        }

        // ── Group: self-sizing container ──────────────────────────────────────
        private void BeginGroup(string icon, string title)
        {
            // Outer container — height auto-adjusts as sub-container shows/hides
            var container = new Panel
            {
                Width     = SW,
                Height    = GH + GROUP_GAP,
                BackColor = T_SidebarBg
            };

            // Header row
            var header = new Panel
            {
                Width     = SW,
                Height    = GH,
                Location  = new Point(0, GROUP_GAP),
                BackColor = Color.FromArgb(22, 33, 56),
                Cursor    = Cursors.Hand
            };

            var lblIcon = new Label
            {
                Text      = icon,
                Tag       = "icon",
                Size      = new Size(ICON_W, GH),
                Location  = new Point(IND, 0),
                BackColor = Color.Transparent,
                ForeColor = T_Accent,
                Font      = F_Icon,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblTitle = new Label
            {
                Text      = title,
                Tag       = "text",
                Size      = new Size(SW - IND - ICON_W - 28, GH),
                Location  = new Point(IND + ICON_W, 0),
                BackColor = Color.Transparent,
                ForeColor = T_SectionHdr,
                Font      = F_SectionHdr,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var chevron = new Label
            {
                Text      = "▾",
                Tag       = "chevron",
                Size      = new Size(24, GH),
                Location  = new Point(SW - 28, 0),
                BackColor = Color.Transparent,
                ForeColor = T_SectionHdr,
                Font      = new Font("Segoe UI", 9F),
                TextAlign = ContentAlignment.MiddleCenter
            };

            header.Controls.AddRange(new Control[] { lblIcon, lblTitle, chevron });
            container.Controls.Add(header);

            // Sub-item container stacked directly below header inside the same outer container
            var subContainer = new Panel
            {
                Width     = SW,
                Height    = 0,          // grows as sub-items are added
                Location  = new Point(0, GROUP_GAP + GH),
                BackColor = T_SidebarBg,
                Visible   = true        // always visible; height drives show/hide
            };
            container.Controls.Add(subContainer);

            pnlNavInner.Controls.Add(container);
            _pendingGroup = new GroupEntry(container, subContainer, chevron, true);
        }

        private void EndGroup()
        {
            if (_pendingGroup == null) return;
            _groups.Add(_pendingGroup);
            var g = _pendingGroup;
            _pendingGroup = null;

            // Wire toggle to header panel (first child of container)
            var header = g.Container.Controls.OfType<Panel>().First();
            void Toggle(object s, EventArgs e) => ToggleGroup(g);
            header.Click += Toggle;
            foreach (Control c in header.Controls) c.Click += Toggle;
        }

        private void ToggleGroup(GroupEntry g)
        {
            bool expanding = g.SubContainer.Height == 0;
            int subH = g.SubContainer.Controls.OfType<Panel>()
                         .Sum(p => p.Height + ITEM_GAP);

            g.SubContainer.Height  = expanding ? subH : 0;
            g.Container.Height     = GROUP_GAP + GH + (expanding ? subH : 0);
            g.Chevron.Text         = expanding ? "▾" : "▸";

            // FlowLayoutPanel reflows all groups below automatically
            pnlNavInner.Invalidate();
        }

        // ── Sub-item ──────────────────────────────────────────────────────────
        private void AddSubItem(string icon, string text, Action onClick)
        {
            if (_pendingGroup == null) return;
            var subContainer = _pendingGroup.SubContainer;
            int subY = subContainer.Controls.OfType<Panel>().Sum(p => p.Height + ITEM_GAP);

            var row = new Panel
            {
                Width     = SW,
                Height    = IH,
                Location  = new Point(0, subY),
                BackColor = T_SidebarBg,
                Cursor    = Cursors.Hand
            };

            var indicator = new Panel
            {
                Width     = IND,
                Height    = IH,
                Location  = new Point(0, 0),
                BackColor = Color.Transparent
            };

            var lblIcon = new Label
            {
                Text      = icon,
                Tag       = "icon",
                Size      = new Size(ICON_W, IH),
                Location  = new Point(IND + SUB_INDENT, 0),
                BackColor = Color.Transparent,
                ForeColor = T_ItemText,
                Font      = F_Icon,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor    = Cursors.Hand
            };

            var lblText = new Label
            {
                Text      = text,
                Tag       = "text",
                Size      = new Size(SW - IND - SUB_INDENT - ICON_W, IH),
                Location  = new Point(IND + SUB_INDENT + ICON_W, 0),
                BackColor = Color.Transparent,
                ForeColor = T_ItemText,
                Font      = F_MenuItem,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor    = Cursors.Hand
            };

            row.Controls.AddRange(new Control[] { indicator, lblIcon, lblText });

            void SetHover(bool hover)
            {
                if (row == _activeRow) return;
                row.BackColor     = hover ? T_Hover  : T_SidebarBg;
                lblIcon.ForeColor = hover ? T_Accent : T_ItemText;
                lblText.ForeColor = hover ? T_Accent : T_ItemText;
            }

            row.MouseEnter     += (s, e) => SetHover(true);
            row.MouseLeave     += (s, e) => SetHover(false);
            lblIcon.MouseEnter += (s, e) => SetHover(true);
            lblIcon.MouseLeave += (s, e) => SetHover(false);
            lblText.MouseEnter += (s, e) => SetHover(true);
            lblText.MouseLeave += (s, e) => SetHover(false);

            void Activate()
            {
                if (_activeRow != null)
                {
                    _activeRow.BackColor = T_SidebarBg;
                    if (_activeIndicator != null) _activeIndicator.BackColor = Color.Transparent;
                    foreach (Control rc in _activeRow.Controls)
                        if (rc is Label l) { l.ForeColor = T_ItemText; if ((string)l.Tag == "text") l.Font = F_MenuItem; }
                }
                _activeRow          = row;
                _activeIndicator    = indicator;
                row.BackColor       = T_Active;
                indicator.BackColor = T_Indicator;
                lblIcon.ForeColor   = Color.White;
                lblText.ForeColor   = Color.White;
                lblText.Font        = F_MenuBold;
            }

            void Click(object s, EventArgs e) { if (onClick != null) { Activate(); onClick(); } }
            row.Click     += Click;
            lblIcon.Click += Click;
            lblText.Click += Click;

            subContainer.Controls.Add(row);
            // Grow the outer container and sub-container to include this item
            subContainer.Height          += IH + ITEM_GAP;
            _pendingGroup.Container.Height += IH + ITEM_GAP;
        }

        private void AddLogout()
        {
            var row = new Panel
            {
                Width     = SW,
                Height    = IH,
                BackColor = T_SidebarBg,
                Cursor    = Cursors.Hand
            };

            var lblIcon = new Label
            {
                Text      = "⊗",
                Tag       = "icon",
                Size      = new Size(ICON_W, IH),
                Location  = new Point(IND, 0),
                BackColor = Color.Transparent,
                ForeColor = T_LogoutText,
                Font      = F_Icon,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor    = Cursors.Hand
            };

            var lblText = new Label
            {
                Text      = "Logout",
                Tag       = "text",
                Size      = new Size(SW - IND - ICON_W, IH),
                Location  = new Point(IND + ICON_W, 0),
                BackColor = Color.Transparent,
                ForeColor = T_LogoutText,
                Font      = F_MenuItem,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor    = Cursors.Hand
            };

            row.Controls.Add(lblIcon);
            row.Controls.Add(lblText);

            void Enter(object s, EventArgs e) { row.BackColor = T_LogoutHover; }
            void Leave(object s, EventArgs e) { row.BackColor = T_SidebarBg; }
            row.MouseEnter     += Enter; row.MouseLeave     += Leave;
            lblIcon.MouseEnter += Enter; lblIcon.MouseLeave += Leave;
            lblText.MouseEnter += Enter; lblText.MouseLeave += Leave;

            pnlNavInner.Controls.Add(row);
        }

        private Panel MakeDivider() => new Panel
        {
            Width     = SW,
            Height    = 1,
            BackColor = T_Divider
        };

        // ── Child Form Host ───────────────────────────────────────────────────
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
            btnToggle.BringToFront();
            AttachCollapseOnClick(childForm);
        }

        // ── Form Factories ────────────────────────────────────────────────────
        private Form CreateNewTransformerForm()
        {
            var md = _serviceProvider.GetRequiredService<MasterDataService>();
            var dd = _serviceProvider.GetRequiredService<DesignTemplate>();
            var um = _serviceProvider.GetRequiredService<UserManagementService>();
            return new NewTransformerForm(_transformerService, md, dd, "New Transformer - Entry", um, _logger);
        }

        private Form CreateViewTransformerForm() =>
            new ViewTransformer(
                _serviceProvider.GetRequiredService<TransformerService>(),
                _serviceProvider.GetRequiredService<LotService>(),
                _serviceProvider.GetRequiredService<TestManager>(),
                _serviceProvider);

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
                sp.GetRequiredService<ScannerService>(),
                _serviceProvider.GetRequiredService<IServiceScopeFactory>());
            form.FormClosed += (s, e) => scope.Dispose();
            return form;
        }

        private Form CreateTempRiseForm()
        {
            var md = _serviceProvider.GetRequiredService<MasterDataService>();
            var tr = _serviceProvider.GetRequiredService<TemperatureRiseTestRepository>();
            var xr = _serviceProvider.GetRequiredService<TransformerRepository>();
            var ins = _serviceProvider.GetRequiredService<InstrumentSettingsService>();
            var ch = _serviceProvider.GetRequiredService<Transformer.Applications.Interfaces.ITblChanelRepository>();
            return new TemperatureRiseTestForm(tr, xr, md, ins, ch, _logger);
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
            pnlContent.MouseClick   += ContentArea_Click;
            btnToggle.Click         += (s, ev) => AnimateSidebar(!_sidebarExpanded);
            btnToggle.Visible        = false;
            try
            {
                string imgPath = System.IO.Path.Combine(Application.StartupPath, "Resources", "Backroun_Image.png");
                if (System.IO.File.Exists(imgPath))
                {
                    pnlContent.BackgroundImage       = Image.FromFile(imgPath);
                    pnlContent.BackgroundImageLayout = ImageLayout.Stretch;
                    pnlContent.BackColor             = Color.Transparent;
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
