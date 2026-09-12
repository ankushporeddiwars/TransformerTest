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



        private readonly TransformerService _transformerService;
        private readonly IServiceProvider   _serviceProvider;
        private readonly ILogger            _logger;
        private readonly User               _currentUser;
        private TransformerTest             _currentTransformer;
        private bool                        _isEditMode;

        private Panel  _activeRow;
        private Panel  _activeIndicator;
        private Form   _currentChildForm;
        private readonly HashSet<Panel> _disabledRows = new();

        private bool   _sidebarExpanded = true;
        private System.Windows.Forms.Timer _collapseTimer;
        private int    _collapseTarget;

        public ModernMainForm()
        {
            InitializeComponent();
            SetupNavigation();
        }

        public ModernMainForm(TransformerService transformerService, IServiceProvider serviceProvider, User currentUser)
        {
            InitializeComponent();
            SetupNavigation();
            _transformerService = transformerService;
            _serviceProvider    = serviceProvider;
            _currentUser        = currentUser;
            _logger             = new Transformer.Infrastructure.Services.FileLogger();
            InitCollapseTimer();
            WireSidebar();
            ApplyRoleRestrictions();
        }

        private void SetupNavigation()
        {
            var bgSidebar  = Color.FromArgb(15, 23, 42);
            var bgHdr      = Color.FromArgb(22, 33, 56);
            var clrSection = Color.FromArgb(156, 163, 175);
            var clrItem    = Color.FromArgb(229, 231, 235);
            var clrAccent  = Color.FromArgb(56, 189, 248);
            var fIcon      = new Font("Segoe UI", 13F);
            var fSection   = new Font("Segoe UI", 9F, FontStyle.Bold);
            var fItem      = new Font("Segoe UI", 10F);

            int y = 10;

            SetupGroupHeader(pnlGrpHdrTransformer, lblGrpIconTransformer, "⚡",
                             lblGrpTitleTransformer, "TRANSFORMER",
                             lblChevronTransformer, bgHdr, clrSection, clrAccent, fIcon, fSection, y);
            y += 40;

            SetupSubItem(rowNewTransformer,  indNewTransformer,  lblIconNewTransformer,  "🆕", lblTextNewTransformer,  "New Transformer",    bgSidebar, clrItem, fIcon, fItem, y); y += 36;
            SetupSubItem(rowViewTransformer, indViewTransformer, lblIconViewTransformer, "👁", lblTextViewTransformer, "View Transformer",   bgSidebar, clrItem, fIcon, fItem, y); y += 36;
            SetupSubItem(rowTestTransformer, indTestTransformer, lblIconTestTransformer, "🔬", lblTextTestTransformer, "Test Transformer",   bgSidebar, clrItem, fIcon, fItem, y); y += 36;
            SetupSubItem(rowTempRise,        indTempRise,        lblIconTempRise,        "🌡", lblTextTempRise,        "Temperature Rise",   bgSidebar, clrItem, fIcon, fItem, y); y += 36;
            SetupSubItem(rowDesignData,      indDesignData,      lblIconDesignData,      "📐", lblTextDesignData,      "Design Data",        bgSidebar, clrItem, fIcon, fItem, y); y += 36;

            y += 6;

            SetupGroupHeader(pnlGrpHdrInstruments, lblGrpIconInstruments, "🔧",
                             lblGrpTitleInstruments, "INSTRUMENTS",
                             lblChevronInstruments, bgHdr, clrSection, clrAccent, fIcon, fSection, y);
            y += 40;

            SetupSubItem(rowInstrumentSettings, indInstrumentSettings, lblIconInstrumentSettings, "⚙",  lblTextInstrumentSettings, "Instrument Settings", bgSidebar, clrItem, fIcon, fItem, y); y += 36;
            rowMultimeter.Visible    = false;
            rowPowerAnalyzer.Visible = false;
            rowOscilloscope.Visible  = false;

            y += 6;

            SetupGroupHeader(pnlGrpHdrUtilities, lblGrpIconUtilities, "🛠",
                             lblGrpTitleUtilities, "UTILITIES",
                             lblChevronUtilities, bgHdr, clrSection, clrAccent, fIcon, fSection, y);
            y += 40;

            SetupSubItem(rowReportHeader,     indReportHeader,     lblIconReportHeader,     "📄", lblTextReportHeader,     "Report Header",     bgSidebar, clrItem, fIcon, fItem, y); y += 36;
            SetupSubItem(rowUserManagement,   indUserManagement,   lblIconUserManagement,   "👤", lblTextUserManagement,   "User Management",   bgSidebar, clrItem, fIcon, fItem, y); y += 36;
            SetupSubItem(rowTrippingSettings, indTrippingSettings, lblIconTrippingSettings, "⚡", lblTextTrippingSettings, "Tripping Settings", bgSidebar, clrItem, fIcon, fItem, y); y += 36;
            SetupSubItem(rowDatabaseBackup,   indDatabaseBackup,   lblIconDatabaseBackup,   "🗄", lblTextDatabaseBackup,   "DB Backup & Restore", bgSidebar, clrItem, fIcon, fItem, y); y += 36;

            y += 6;

            SetupGroupHeader(pnlGrpHdrReports, lblGrpIconReports, "📊",
                             lblGrpTitleReports, "REPORTS",
                             lblChevronReports, bgHdr, clrSection, clrAccent, fIcon, fSection, y);
            y += 40;

            SetupSubItem(rowPrintReport, indPrintReport, lblIconPrintReport, "🖨", lblTextPrintReport, "Print Report", bgSidebar, clrItem, fIcon, fItem, y); y += 36;
            SetupSubItem(rowExportToExcel, indExportToExcel, lblIconExportToExcel, "📤", lblTextExportToExcel, "Export to Excel", bgSidebar, clrItem, fIcon, fItem, y); y += 36;

            y += 6;

            pnlDivider.BackColor = Color.FromArgb(30, 41, 59);
            pnlDivider.Location  = new Point(0, y);
            pnlDivider.Name      = "pnlDivider";
            pnlDivider.Size      = new Size(260, 1);
            y += 5;

            rowLogout.BackColor = bgSidebar;
            rowLogout.Cursor    = Cursors.Hand;
            rowLogout.Location  = new Point(0, y);
            rowLogout.Name      = "rowLogout";
            rowLogout.Size      = new Size(260, 36);

            lblIconLogout.Text      = "🚪";
            lblIconLogout.Tag       = "icon";
            lblIconLogout.Size      = new Size(44, 36);
            lblIconLogout.Location  = new Point(3, 0);
            lblIconLogout.BackColor = Color.Transparent;
            lblIconLogout.ForeColor = Color.FromArgb(248, 113, 113);
            lblIconLogout.Font      = fIcon;
            lblIconLogout.TextAlign = ContentAlignment.MiddleCenter;
            lblIconLogout.Cursor    = Cursors.Hand;
            lblIconLogout.Name      = "lblIconLogout";

            lblTextLogout.Text      = "Logout";
            lblTextLogout.Tag       = "text";
            lblTextLogout.Size      = new Size(210, 36);
            lblTextLogout.Location  = new Point(50, 0);
            lblTextLogout.BackColor = Color.Transparent;
            lblTextLogout.ForeColor = Color.FromArgb(248, 113, 113);
            lblTextLogout.Font      = fItem;
            lblTextLogout.TextAlign = ContentAlignment.MiddleLeft;
            lblTextLogout.Cursor    = Cursors.Hand;
            lblTextLogout.Name      = "lblTextLogout";

            rowLogout.Controls.Add(lblIconLogout);
            rowLogout.Controls.Add(lblTextLogout);

            pnlNavInner.Controls.AddRange(new Control[]
            {
                pnlGrpHdrTransformer,
                rowNewTransformer, rowViewTransformer, rowTestTransformer, rowTempRise, rowDesignData,
                pnlGrpHdrInstruments,
                rowInstrumentSettings, rowMultimeter, rowPowerAnalyzer, rowOscilloscope,
                pnlGrpHdrUtilities,
                rowReportHeader, rowUserManagement, rowTrippingSettings, rowDatabaseBackup,
                pnlGrpHdrReports,
                rowPrintReport, rowExportToExcel,
                pnlDivider,
                rowLogout
            });

            pnlNavScroll.AutoScroll = false;
        }

        private static void SetupGroupHeader(
            Panel hdr, Label icon, string iconText,
            Label title, string titleText,
            Label chevron,
            Color bgHdr, Color clrSection, Color clrAccent,
            Font fIcon, Font fSection, int y)
        {
            hdr.BackColor = bgHdr;
            hdr.Cursor    = Cursors.Hand;
            hdr.Location  = new Point(0, y);
            hdr.Size      = new Size(260, 40);
            hdr.Name      = "pnlGrpHdr_" + titleText;

            icon.Text      = iconText;
            icon.Tag       = "icon";
            icon.Size      = new Size(44, 40);
            icon.Location  = new Point(3, 0);
            icon.BackColor = Color.Transparent;
            icon.ForeColor = clrAccent;
            icon.Font      = fIcon;
            icon.TextAlign = ContentAlignment.MiddleCenter;
            icon.Cursor    = Cursors.Hand;

            title.Text      = titleText;
            title.Tag       = "text";
            title.Size      = new Size(185, 40);
            title.Location  = new Point(50, 0);
            title.BackColor = Color.Transparent;
            title.ForeColor = clrSection;
            title.Font      = fSection;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.Cursor    = Cursors.Hand;

            chevron.Text      = "▾";
            chevron.Tag       = "chevron";
            chevron.Size      = new Size(22, 40);
            chevron.Location  = new Point(232, 0);
            chevron.BackColor = Color.Transparent;
            chevron.ForeColor = clrSection;
            chevron.Font      = new Font("Segoe UI", 9F);
            chevron.TextAlign = ContentAlignment.MiddleCenter;

            hdr.Controls.AddRange(new Control[] { icon, title, chevron });
        }

        private static void SetupSubItem(
            Panel row, Panel indicator, Label icon, string iconText,
            Label text, string labelText,
            Color bgSidebar, Color clrItem,
            Font fIcon, Font fItem, int y)
        {
            row.BackColor = bgSidebar;
            row.Cursor    = Cursors.Hand;
            row.Location  = new Point(0, y);
            row.Size      = new Size(260, 36);
            row.Name      = "row_" + labelText.Replace(" ", "");

            indicator.Width     = 3;
            indicator.Height    = 36;
            indicator.Location  = new Point(0, 0);
            indicator.BackColor = Color.Transparent;
            indicator.Name      = "ind_" + labelText.Replace(" ", "");

            icon.Text      = iconText;
            icon.Tag       = "icon";
            icon.Size      = new Size(44, 36);
            icon.Location  = new Point(15, 0);
            icon.BackColor = Color.Transparent;
            icon.ForeColor = clrItem;
            icon.Font      = fIcon;
            icon.TextAlign = ContentAlignment.MiddleCenter;
            icon.Cursor    = Cursors.Hand;
            icon.Name      = "lblIcon_" + labelText.Replace(" ", "");

            text.Text      = labelText;
            text.Tag       = "text";
            text.Size      = new Size(198, 36);
            text.Location  = new Point(62, 0);
            text.BackColor = Color.Transparent;
            text.ForeColor = clrItem;
            text.Font      = fItem;
            text.TextAlign = ContentAlignment.MiddleLeft;
            text.Cursor    = Cursors.Hand;
            text.Name      = "lblText_" + labelText.Replace(" ", "");

            row.Controls.AddRange(new Control[] { indicator, icon, text });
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
                if (c is Panel row && row.Visible)   // skip role-hidden panels
                    foreach (Control rc in row.Controls)
                        if (rc is Label lbl && lbl.Tag is string t)
                            lbl.Visible = visible || t == "icon";
            }
        }

        private void AttachExpandRecursive(Control parent)
        {
            parent.MouseEnter += PnlSidebar_MouseEnter;
            foreach (Control c in parent.Controls)
                AttachExpandRecursive(c);
        }

        private void AttachLeaveRecursive(Control parent)
        {
            parent.MouseLeave += PnlSidebar_MouseLeave;
            foreach (Control c in parent.Controls)
                AttachLeaveRecursive(c);
        }

        private void AttachCollapseOnEnterRecursive(Control parent)
        {
            parent.MouseEnter += ContentArea_MouseEnter;
            foreach (Control c in parent.Controls)
                AttachCollapseOnEnterRecursive(c);
        }

        private void ContentArea_MouseEnter(object sender, EventArgs e)
        {
            if (_sidebarExpanded) AnimateSidebar(false);
        }

        private void PnlSidebar_MouseEnter(object sender, EventArgs e)
        {
            if (!_sidebarExpanded) AnimateSidebar(true);
        }

        private void PnlSidebar_MouseLeave(object sender, EventArgs e)
        {
            // MouseLeave fires even when moving between child controls inside the sidebar,
            // so check the real cursor position before collapsing.
            bool stillInSidebar = pnlSidebar.RectangleToScreen(pnlSidebar.ClientRectangle)
                                             .Contains(Cursor.Position);
            if (!stillInSidebar && _sidebarExpanded)
                AnimateSidebar(false);
        }

        private void ContentArea_Click(object sender, MouseEventArgs e)
        {
            if (_sidebarExpanded) AnimateSidebar(false);
        }

        private void PnlSidebar_Click(object sender, EventArgs e)
        {
            if (!_sidebarExpanded) AnimateSidebar(true);
        }

        // ── Sidebar Builder ───────────────────────────────────────────────────
        private void WireSidebar()
        {
            // expand on click when sidebar is collapsed
            pnlSidebar.Click  += PnlSidebar_Click;
            btnToggle.Click   += PnlSidebar_Click;
            pnlNavScroll.Click += PnlSidebar_Click;
            pnlNavInner.Click  += PnlSidebar_Click;

            // TRANSFORMER
            WireRow(rowNewTransformer,  indNewTransformer,  lblIconNewTransformer,  lblTextNewTransformer,  () => Open(CreateNewTransformerForm()));
            WireRow(rowViewTransformer, indViewTransformer, lblIconViewTransformer, lblTextViewTransformer, () => Open(CreateViewTransformerForm()));
            WireRow(rowTestTransformer, indTestTransformer, lblIconTestTransformer, lblTextTestTransformer, () => Open(CreateTestingForm()));
            WireRow(rowTempRise,        indTempRise,        lblIconTempRise,        lblTextTempRise,        () => Open(CreateTempRiseForm()));
            WireRow(rowDesignData,      indDesignData,      lblIconDesignData,      lblTextDesignData,      () => Open(CreateDesignDataForm()));
            WireGroupHeader(pnlGrpHdrTransformer, lblChevronTransformer,
                new[] { rowNewTransformer, rowViewTransformer, rowTestTransformer, rowTempRise, rowDesignData });

            // INSTRUMENTS
            WireRow(rowInstrumentSettings, indInstrumentSettings, lblIconInstrumentSettings, lblTextInstrumentSettings, () => Open(CreateInstrumentSettingsForm()));
            WireRow(rowMultimeter,         indMultimeter,         lblIconMultimeter,         lblTextMultimeter,         () => Open(new MaterialDesignForm()));
            WireRow(rowPowerAnalyzer,      indPowerAnalyzer,      lblIconPowerAnalyzer,      lblTextPowerAnalyzer,      null);
            WireRow(rowOscilloscope,       indOscilloscope,       lblIconOscilloscope,       lblTextOscilloscope,       null);
            WireGroupHeader(pnlGrpHdrInstruments, lblChevronInstruments,
                new[] { rowInstrumentSettings });

            // UTILITIES
            WireRow(rowReportHeader,     indReportHeader,     lblIconReportHeader,     lblTextReportHeader,     () => Open(CreateReportDetailsForm()));
            WireRow(rowUserManagement,   indUserManagement,   lblIconUserManagement,   lblTextUserManagement,   () => Open(CreateUserManagementForm()));
            WireRow(rowTrippingSettings, indTrippingSettings, lblIconTrippingSettings, lblTextTrippingSettings, () => Open(CreateTrippingSettingsForm()));
            WireRow(rowDatabaseBackup,   indDatabaseBackup,   lblIconDatabaseBackup,   lblTextDatabaseBackup,   () => Open(CreateDatabaseBackupForm()));
            WireGroupHeader(pnlGrpHdrUtilities, lblChevronUtilities,
                new[] { rowReportHeader, rowUserManagement, rowTrippingSettings, rowDatabaseBackup });

            // REPORTS
            WireRow(rowPrintReport, indPrintReport, lblIconPrintReport, lblTextPrintReport, () => Open(CreateReportSelectionForm()));
            WireRow(rowExportToExcel, indExportToExcel, lblIconExportToExcel, lblTextExportToExcel, () => Open(CreateExportDataForm()));
            WireGroupHeader(pnlGrpHdrReports, lblChevronReports, new[] { rowPrintReport, rowExportToExcel });

            // LOGOUT
            var logoutBg    = Color.FromArgb(15, 23, 42);
            var logoutHover = Color.FromArgb(127, 29, 29);
            void LogoutEnter(object s, EventArgs e) { rowLogout.BackColor = logoutHover; }
            void LogoutLeave(object s, EventArgs e) { rowLogout.BackColor = logoutBg; }
            void LogoutClick(object s, EventArgs e) { this.DialogResult = DialogResult.OK; this.Close(); }
            rowLogout.MouseEnter     += LogoutEnter; rowLogout.MouseLeave     += LogoutLeave;
            lblIconLogout.MouseEnter += LogoutEnter; lblIconLogout.MouseLeave += LogoutLeave;
            lblTextLogout.MouseEnter += LogoutEnter; lblTextLogout.MouseLeave += LogoutLeave;
            rowLogout.Click          += LogoutClick;
            lblIconLogout.Click      += LogoutClick;
            lblTextLogout.Click      += LogoutClick;
        }

        // Wire hover + active + click onto a static sub-item row
        private void WireRow(Panel row, Panel indicator, Label icon, Label text, Action onClick)
        {
            var bgSidebar = Color.FromArgb(15, 23, 42);
            var bgHover   = Color.FromArgb(30, 41, 59);
            var bgActive  = Color.FromArgb(37, 99, 235);
            var clrItem   = Color.FromArgb(229, 231, 235);
            var clrAccent = Color.FromArgb(56, 189, 248);
            var fItem     = new Font("Segoe UI", 10F);
            var fBold     = new Font("Segoe UI", 10F, FontStyle.Bold);

            void SetHover(bool hover)
            {
                if (row == _activeRow || _disabledRows.Contains(row)) return;
                row.BackColor  = hover ? bgHover  : bgSidebar;
                icon.ForeColor = hover ? clrAccent : clrItem;
                text.ForeColor = hover ? clrAccent : clrItem;
            }

            row.MouseEnter  += (s, e) => SetHover(true);
            row.MouseLeave  += (s, e) => SetHover(false);
            icon.MouseEnter += (s, e) => SetHover(true);
            icon.MouseLeave += (s, e) => SetHover(false);
            text.MouseEnter += (s, e) => SetHover(true);
            text.MouseLeave += (s, e) => SetHover(false);

            void Activate()
            {
                if (_activeRow != null)
                {
                    _activeRow.BackColor = bgSidebar;
                    if (_activeIndicator != null) _activeIndicator.BackColor = Color.Transparent;
                    foreach (Control rc in _activeRow.Controls)
                        if (rc is Label l)
                        {
                            l.ForeColor = clrItem;
                            if ((string)l.Tag == "text") l.Font = fItem;
                        }
                }
                _activeRow              = row;
                _activeIndicator        = indicator;
                row.BackColor           = bgActive;
                indicator.BackColor     = clrAccent;
                icon.ForeColor          = Color.White;
                text.ForeColor          = Color.White;
                text.Font               = fBold;
            }

            void Click(object s, EventArgs e) { if (onClick != null && !_disabledRows.Contains(row)) { Activate(); onClick(); } }
            row.Click  += Click;
            icon.Click += Click;
            text.Click += Click;
        }

        // Wire collapse/expand toggle onto a group header
        private void WireGroupHeader(Panel header, Label chevron, Panel[] rows)
        {
            bool expanded = true;

            void Toggle(object s, EventArgs e)
            {
                if (!header.Visible) return; // section hidden by role — ignore clicks
                expanded = !expanded;
                foreach (var r in rows) r.Visible = expanded;
                chevron.Text = expanded ? "▾" : "▸";
                RelayoutNav();
            }

            header.Click += Toggle;
            foreach (Control c in header.Controls) c.Click += Toggle;
        }

        private void RelayoutNav()
        {
            const int GH        = 40;
            const int IH        = 36;
            const int GROUP_GAP = 6;
            int y = 10;

            void Place(Control c, int h) { c.Location = new Point(0, y); y += h; }

            Place(pnlGrpHdrTransformer, GH);
            if (rowNewTransformer.Visible)  Place(rowNewTransformer,  IH);
            if (rowViewTransformer.Visible) Place(rowViewTransformer, IH);
            if (rowTestTransformer.Visible) Place(rowTestTransformer, IH);
            if (rowTempRise.Visible)        Place(rowTempRise,        IH);
            if (rowDesignData.Visible)      Place(rowDesignData,      IH);
            y += GROUP_GAP;

            Place(pnlGrpHdrInstruments, GH);
            if (rowInstrumentSettings.Visible) Place(rowInstrumentSettings, IH);
            y += GROUP_GAP;

            Place(pnlGrpHdrUtilities, GH);
            if (rowReportHeader.Visible)     Place(rowReportHeader,     IH);
            if (rowUserManagement.Visible)   Place(rowUserManagement,   IH);
            if (rowTrippingSettings.Visible) Place(rowTrippingSettings, IH);
            if (rowDatabaseBackup.Visible)   Place(rowDatabaseBackup,   IH);
            y += GROUP_GAP;

            Place(pnlGrpHdrReports, GH);
            if (rowPrintReport.Visible) Place(rowPrintReport, IH);
            y += GROUP_GAP;

            pnlDivider.Location = new Point(0, y); y += 5;
            rowLogout.Location  = new Point(0, y); y += IH;

            pnlNavInner.Size = new Size(260, y + 10);
        }

        // Open a child form in the content panel
        private void Open(Form childForm)
        {
            // Close existing child form
            if (_currentChildForm != null)
            {
                _currentChildForm.Close();
                _currentChildForm.Dispose();
                pnlContent.Controls.Clear();
            }

            // Set up the new child form
            _currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            // Add to content panel
            pnlContent.Controls.Add(childForm);
            childForm.Show();

            // Collapse sidebar whenever the cursor enters the child form
            AttachCollapseOnEnterRecursive(childForm);
        }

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
            // Own DI scope per form instance — TemperatureRiseTestForm previously pulled all
            // these (Scoped) repositories from the root provider, so every open instance of
            // this form shared ONE AppDbContext for the app's whole lifetime. Concurrent async
            // calls on that shared context (e.g. the Timer1 auto-save racing a combo/tab change)
            // threw "A second operation was started on this context instance...". Scoping it
            // like CreateTestingForm does gives this form its own AppDbContext.
            var scope = _serviceProvider.CreateScope();
            var sp    = scope.ServiceProvider;
            var md = sp.GetRequiredService<MasterDataService>();
            var tr = sp.GetRequiredService<ITemperatureRiseTestRepository>();
            var xr = sp.GetRequiredService<ITransformerRepository>();
            var lot = sp.GetRequiredService<Transformer.Applications.Interfaces.ILotRepository>();
            var wr = sp.GetRequiredService<Transformer.Applications.Interfaces.IWindingResistanceTestRepository>();
            var nll = sp.GetRequiredService<Transformer.Applications.Interfaces.INoLoadLossTestRepository>();
            var ll  = sp.GetRequiredService<Transformer.Applications.Interfaces.ILoadLossTestRepository>();
            var ins = sp.GetRequiredService<InstrumentSettingsService>();
            var ch = sp.GetRequiredService<Transformer.Applications.Interfaces.ITblChanelRepository>();
            var trtHdr    = sp.GetRequiredService<Transformer.Applications.Interfaces.ITrtHeaderRepository>();
            var trtReport = sp.GetRequiredService<Transformer.Applications.Interfaces.ITempTrtReportRepository>();
            var rptSvc    = sp.GetRequiredService<Transformer.Applications.Services.ReportDataService>();
            var form = new TemperatureRiseTestForm(tr, trtHdr, trtReport, xr, lot, wr, nll, ll, md, rptSvc, ins, ch, _logger);
            form.FormClosed += (s, e) => scope.Dispose();
            return form;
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

        private Form CreateDatabaseBackupForm() =>
            new DatabaseBackupForm(_serviceProvider.GetRequiredService<Transformer.Infrastructure.Services.DatabaseBackupService>());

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
                sp.GetRequiredService<ITemperatureRiseTestRepository>(),
                _logger,
                _serviceProvider.GetRequiredService<IServiceScopeFactory>());
            form.FormClosed += (s, e) => scope.Dispose();
            return form;
        }

        private Form CreateExportDataForm()
        {
            var scope = _serviceProvider.CreateScope();
            var sp = scope.ServiceProvider;
            var form = new ExportDataForm(
                sp.GetRequiredService<Transformer.Applications.Interfaces.IExportTemplateRepository>(),
                sp.GetRequiredService<Transformer.Infrastructure.Services.ExcelExportService>(),
                _logger);
            form.FormClosed += (s, e) => scope.Dispose();
            return form;
        }

        private void ApplyRoleRestrictions()
        {
            bool isAdmin = string.Equals(_currentUser?.Role, "Admin", StringComparison.OrdinalIgnoreCase);
            if (!isAdmin)
            {
                DisableRow(rowInstrumentSettings);
                DisableRow(rowReportHeader);
                DisableRow(rowUserManagement);
                DisableRow(rowTrippingSettings);
                DisableRow(rowDatabaseBackup);
            }

            if (Transformer.Utility.UtilityClass.IsTTP())
            {
                DisableRow(rowNewTransformer);
                DisableRow(rowViewTransformer);
                DisableRow(rowTestTransformer);
                DisableRow(rowDesignData);
                DisableRow(rowUserManagement);
                DisableRow(rowTrippingSettings);
            }
            else
            {
                DisableRow(rowTempRise);
            }
        }

        private void DisableRow(Panel row)
        {
            _disabledRows.Add(row);
            row.Cursor = Cursors.Default;
            foreach (Control c in row.Controls)
                if (c is Label lbl)
                {
                    lbl.ForeColor = Color.FromArgb(75, 85, 99);
                    lbl.Cursor    = Cursors.Default;
                }
        }

        private void ModernMainForm_Load(object sender, EventArgs e)
        {
            _isEditMode = false;
            AttachExpandRecursive(pnlSidebar);
            AttachLeaveRecursive(pnlSidebar);
            btnToggle.MouseEnter    += PnlSidebar_MouseEnter;
            btnToggle.MouseLeave    += PnlSidebar_MouseLeave;
            btnToggle.Click         += (s, ev) => AnimateSidebar(!_sidebarExpanded);
            btnToggle.Visible        = false;
            pnlContent.MouseEnter   += ContentArea_MouseEnter;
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
