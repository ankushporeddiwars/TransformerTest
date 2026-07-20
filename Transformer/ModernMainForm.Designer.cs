namespace Transformer
{
    partial class ModernMainForm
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
            pnlSidebar = new Panel();
            pnlNavScroll = new Panel();
            pnlNavInner = new Panel();
            lblAppVersion = new Label();
            pnlLogoDivider = new Panel();
            pnlLogoArea = new Panel();
            lblAppTitle = new Label();
            pnlContent = new Panel();
            btnToggle = new Button();
            pnlGrpTransformer = new Panel();
            pnlGrpHdrTransformer = new Panel();
            lblGrpIconTransformer = new Label();
            lblGrpTitleTransformer = new Label();
            lblChevronTransformer = new Label();
            pnlSubTransformer = new Panel();
            rowNewTransformer = new Panel();
            lblIconNewTransformer = new Label();
            lblTextNewTransformer = new Label();
            indNewTransformer = new Panel();
            rowViewTransformer = new Panel();
            lblIconViewTransformer = new Label();
            lblTextViewTransformer = new Label();
            indViewTransformer = new Panel();
            rowTestTransformer = new Panel();
            lblIconTestTransformer = new Label();
            lblTextTestTransformer = new Label();
            indTestTransformer = new Panel();
            rowTempRise = new Panel();
            lblIconTempRise = new Label();
            lblTextTempRise = new Label();
            indTempRise = new Panel();
            pnlGrpInstruments = new Panel();
            pnlGrpHdrInstruments = new Panel();
            lblGrpIconInstruments = new Label();
            lblGrpTitleInstruments = new Label();
            lblChevronInstruments = new Label();
            pnlSubInstruments = new Panel();
            rowInstrumentSettings = new Panel();
            lblIconInstrumentSettings = new Label();
            lblTextInstrumentSettings = new Label();
            indInstrumentSettings = new Panel();
            rowMultimeter = new Panel();
            lblIconMultimeter = new Label();
            lblTextMultimeter = new Label();
            indMultimeter = new Panel();
            rowPowerAnalyzer = new Panel();
            lblIconPowerAnalyzer = new Label();
            lblTextPowerAnalyzer = new Label();
            indPowerAnalyzer = new Panel();
            rowOscilloscope = new Panel();
            lblIconOscilloscope = new Label();
            lblTextOscilloscope = new Label();
            indOscilloscope = new Panel();
            pnlGrpUtilities = new Panel();
            pnlGrpHdrUtilities = new Panel();
            lblGrpIconUtilities = new Label();
            lblGrpTitleUtilities = new Label();
            lblChevronUtilities = new Label();
            pnlSubUtilities = new Panel();
            rowReportHeader = new Panel();
            lblIconReportHeader = new Label();
            lblTextReportHeader = new Label();
            indReportHeader = new Panel();
            rowUserManagement = new Panel();
            lblIconUserManagement = new Label();
            lblTextUserManagement = new Label();
            indUserManagement = new Panel();
            rowTrippingSettings = new Panel();
            lblIconTrippingSettings = new Label();
            lblTextTrippingSettings = new Label();
            indTrippingSettings = new Panel();
            rowDesignData = new Panel();
            lblIconDesignData = new Label();
            lblTextDesignData = new Label();
            indDesignData = new Panel();
            rowDatabaseBackup = new Panel();
            lblIconDatabaseBackup = new Label();
            lblTextDatabaseBackup = new Label();
            indDatabaseBackup = new Panel();
            pnlGrpReports = new Panel();
            pnlGrpHdrReports = new Panel();
            lblGrpIconReports = new Label();
            lblGrpTitleReports = new Label();
            lblChevronReports = new Label();
            pnlSubReports = new Panel();
            rowPrintReport = new Panel();
            lblIconPrintReport = new Label();
            lblTextPrintReport = new Label();
            indPrintReport = new Panel();
            rowExportToExcel = new Panel();
            lblIconExportToExcel = new Label();
            lblTextExportToExcel = new Label();
            indExportToExcel = new Panel();
            pnlDivider = new Panel();
            rowLogout = new Panel();
            lblIconLogout = new Label();
            lblTextLogout = new Label();
            pnlSidebar.SuspendLayout();
            pnlNavScroll.SuspendLayout();
            pnlLogoArea.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(15, 23, 42);
            pnlSidebar.Controls.Add(pnlNavScroll);
            pnlSidebar.Controls.Add(pnlLogoDivider);
            pnlSidebar.Controls.Add(pnlLogoArea);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.MinimumSize = new Size(26, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(260, 700);
            pnlSidebar.TabIndex = 1;
            pnlSidebar.MouseEnter += PnlSidebar_MouseEnter;
            // 
            // pnlNavScroll
            // 
            pnlNavScroll.AutoScroll = false;
            pnlNavScroll.BackColor = Color.FromArgb(15, 23, 42);
            pnlNavScroll.Controls.Add(pnlNavInner);
            pnlNavScroll.Controls.Add(lblAppVersion);
            pnlNavScroll.Dock = DockStyle.Fill;
            pnlNavScroll.Location = new Point(0, 51);
            pnlNavScroll.Name = "pnlNavScroll";
            pnlNavScroll.Size = new Size(260, 649);
            pnlNavScroll.TabIndex = 0;
            // 
            // pnlNavInner
            // 
            pnlNavInner.BackColor = Color.FromArgb(15, 23, 42);
            pnlNavInner.Location = new Point(0, 22);
            pnlNavInner.Name = "pnlNavInner";
            pnlNavInner.Size = new Size(245, 700);
            pnlNavInner.TabIndex = 1;
            // 
            // lblAppVersion
            // 
            lblAppVersion.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblAppVersion.ForeColor = Color.FromArgb(100, 116, 139);
            lblAppVersion.Location = new Point(0, 0);
            lblAppVersion.Name = "lblAppVersion";
            lblAppVersion.Size = new Size(260, 20);
            lblAppVersion.TabIndex = 2;
            lblAppVersion.Text = "TechnoClimb IT Solutions";
            lblAppVersion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlLogoDivider
            // 
            pnlLogoDivider.BackColor = Color.FromArgb(30, 41, 59);
            pnlLogoDivider.Dock = DockStyle.Top;
            pnlLogoDivider.Location = new Point(0, 50);
            pnlLogoDivider.Name = "pnlLogoDivider";
            pnlLogoDivider.Size = new Size(260, 1);
            pnlLogoDivider.TabIndex = 1;
            // 
            // pnlLogoArea
            // 
            pnlLogoArea.BackColor = Color.FromArgb(15, 23, 42);
            pnlLogoArea.Controls.Add(lblAppTitle);
            pnlLogoArea.Dock = DockStyle.Top;
            pnlLogoArea.Location = new Point(0, 0);
            pnlLogoArea.Name = "pnlLogoArea";
            pnlLogoArea.Padding = new Padding(9, 0, 9, 0);
            pnlLogoArea.Size = new Size(260, 50);
            pnlLogoArea.TabIndex = 2;
            // 
            // lblAppTitle
            // 
            lblAppTitle.Dock = DockStyle.Fill;
            lblAppTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.Location = new Point(9, 0);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(242, 50);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "⚡ Transformer Test";
            lblAppTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(248, 250, 252);
            pnlContent.Controls.Add(btnToggle);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(260, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(839, 700);
            pnlContent.TabIndex = 0;
            // 
            // btnToggle
            // 
            btnToggle.BackColor = Color.FromArgb(15, 23, 42);
            btnToggle.Cursor = Cursors.Hand;
            btnToggle.FlatAppearance.BorderSize = 0;
            btnToggle.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.Font = new Font("Segoe UI", 14F);
            btnToggle.ForeColor = Color.White;
            btnToggle.Location = new Point(4, 4);
            btnToggle.Name = "btnToggle";
            btnToggle.Size = new Size(22, 19);
            btnToggle.TabIndex = 0;
            btnToggle.Text = "☰";
            btnToggle.UseVisualStyleBackColor = false;
            // 
            // pnlGrpTransformer
            // 
            pnlGrpTransformer.Location = new Point(0, 0);
            pnlGrpTransformer.Name = "pnlGrpTransformer";
            pnlGrpTransformer.Size = new Size(200, 100);
            pnlGrpTransformer.TabIndex = 0;
            // 
            // pnlGrpHdrTransformer
            // 
            pnlGrpHdrTransformer.Location = new Point(0, 0);
            pnlGrpHdrTransformer.Name = "pnlGrpHdrTransformer";
            pnlGrpHdrTransformer.Size = new Size(200, 100);
            pnlGrpHdrTransformer.TabIndex = 0;
            // 
            // lblGrpIconTransformer
            // 
            lblGrpIconTransformer.Location = new Point(0, 0);
            lblGrpIconTransformer.Name = "lblGrpIconTransformer";
            lblGrpIconTransformer.Size = new Size(100, 23);
            lblGrpIconTransformer.TabIndex = 0;
            // 
            // lblGrpTitleTransformer
            // 
            lblGrpTitleTransformer.Location = new Point(0, 0);
            lblGrpTitleTransformer.Name = "lblGrpTitleTransformer";
            lblGrpTitleTransformer.Size = new Size(100, 23);
            lblGrpTitleTransformer.TabIndex = 0;
            // 
            // lblChevronTransformer
            // 
            lblChevronTransformer.Location = new Point(0, 0);
            lblChevronTransformer.Name = "lblChevronTransformer";
            lblChevronTransformer.Size = new Size(100, 23);
            lblChevronTransformer.TabIndex = 0;
            // 
            // pnlSubTransformer
            // 
            pnlSubTransformer.Location = new Point(0, 0);
            pnlSubTransformer.Name = "pnlSubTransformer";
            pnlSubTransformer.Size = new Size(200, 100);
            pnlSubTransformer.TabIndex = 0;
            // 
            // rowNewTransformer
            // 
            rowNewTransformer.Location = new Point(0, 0);
            rowNewTransformer.Name = "rowNewTransformer";
            rowNewTransformer.Size = new Size(200, 100);
            rowNewTransformer.TabIndex = 0;
            // 
            // lblIconNewTransformer
            // 
            lblIconNewTransformer.Location = new Point(0, 0);
            lblIconNewTransformer.Name = "lblIconNewTransformer";
            lblIconNewTransformer.Size = new Size(100, 23);
            lblIconNewTransformer.TabIndex = 0;
            // 
            // lblTextNewTransformer
            // 
            lblTextNewTransformer.Location = new Point(0, 0);
            lblTextNewTransformer.Name = "lblTextNewTransformer";
            lblTextNewTransformer.Size = new Size(100, 23);
            lblTextNewTransformer.TabIndex = 0;
            // 
            // indNewTransformer
            // 
            indNewTransformer.Location = new Point(0, 0);
            indNewTransformer.Name = "indNewTransformer";
            indNewTransformer.Size = new Size(200, 100);
            indNewTransformer.TabIndex = 0;
            // 
            // rowViewTransformer
            // 
            rowViewTransformer.Location = new Point(0, 0);
            rowViewTransformer.Name = "rowViewTransformer";
            rowViewTransformer.Size = new Size(200, 100);
            rowViewTransformer.TabIndex = 0;
            // 
            // lblIconViewTransformer
            // 
            lblIconViewTransformer.Location = new Point(0, 0);
            lblIconViewTransformer.Name = "lblIconViewTransformer";
            lblIconViewTransformer.Size = new Size(100, 23);
            lblIconViewTransformer.TabIndex = 0;
            // 
            // lblTextViewTransformer
            // 
            lblTextViewTransformer.Location = new Point(0, 0);
            lblTextViewTransformer.Name = "lblTextViewTransformer";
            lblTextViewTransformer.Size = new Size(100, 23);
            lblTextViewTransformer.TabIndex = 0;
            // 
            // indViewTransformer
            // 
            indViewTransformer.Location = new Point(0, 0);
            indViewTransformer.Name = "indViewTransformer";
            indViewTransformer.Size = new Size(200, 100);
            indViewTransformer.TabIndex = 0;
            // 
            // rowTestTransformer
            // 
            rowTestTransformer.Location = new Point(0, 0);
            rowTestTransformer.Name = "rowTestTransformer";
            rowTestTransformer.Size = new Size(200, 100);
            rowTestTransformer.TabIndex = 0;
            // 
            // lblIconTestTransformer
            // 
            lblIconTestTransformer.Location = new Point(0, 0);
            lblIconTestTransformer.Name = "lblIconTestTransformer";
            lblIconTestTransformer.Size = new Size(100, 23);
            lblIconTestTransformer.TabIndex = 0;
            // 
            // lblTextTestTransformer
            // 
            lblTextTestTransformer.Location = new Point(0, 0);
            lblTextTestTransformer.Name = "lblTextTestTransformer";
            lblTextTestTransformer.Size = new Size(100, 23);
            lblTextTestTransformer.TabIndex = 0;
            // 
            // indTestTransformer
            // 
            indTestTransformer.Location = new Point(0, 0);
            indTestTransformer.Name = "indTestTransformer";
            indTestTransformer.Size = new Size(200, 100);
            indTestTransformer.TabIndex = 0;
            // 
            // rowTempRise
            // 
            rowTempRise.Location = new Point(0, 0);
            rowTempRise.Name = "rowTempRise";
            rowTempRise.Size = new Size(200, 100);
            rowTempRise.TabIndex = 0;
            // 
            // lblIconTempRise
            // 
            lblIconTempRise.Location = new Point(0, 0);
            lblIconTempRise.Name = "lblIconTempRise";
            lblIconTempRise.Size = new Size(100, 23);
            lblIconTempRise.TabIndex = 0;
            // 
            // lblTextTempRise
            // 
            lblTextTempRise.Location = new Point(0, 0);
            lblTextTempRise.Name = "lblTextTempRise";
            lblTextTempRise.Size = new Size(100, 23);
            lblTextTempRise.TabIndex = 0;
            // 
            // indTempRise
            // 
            indTempRise.Location = new Point(0, 0);
            indTempRise.Name = "indTempRise";
            indTempRise.Size = new Size(200, 100);
            indTempRise.TabIndex = 0;
            // 
            // pnlGrpInstruments
            // 
            pnlGrpInstruments.Location = new Point(0, 0);
            pnlGrpInstruments.Name = "pnlGrpInstruments";
            pnlGrpInstruments.Size = new Size(200, 100);
            pnlGrpInstruments.TabIndex = 0;
            // 
            // pnlGrpHdrInstruments
            // 
            pnlGrpHdrInstruments.Location = new Point(0, 0);
            pnlGrpHdrInstruments.Name = "pnlGrpHdrInstruments";
            pnlGrpHdrInstruments.Size = new Size(200, 100);
            pnlGrpHdrInstruments.TabIndex = 0;
            // 
            // lblGrpIconInstruments
            // 
            lblGrpIconInstruments.Location = new Point(0, 0);
            lblGrpIconInstruments.Name = "lblGrpIconInstruments";
            lblGrpIconInstruments.Size = new Size(100, 23);
            lblGrpIconInstruments.TabIndex = 0;
            // 
            // lblGrpTitleInstruments
            // 
            lblGrpTitleInstruments.Location = new Point(0, 0);
            lblGrpTitleInstruments.Name = "lblGrpTitleInstruments";
            lblGrpTitleInstruments.Size = new Size(100, 23);
            lblGrpTitleInstruments.TabIndex = 0;
            // 
            // lblChevronInstruments
            // 
            lblChevronInstruments.Location = new Point(0, 0);
            lblChevronInstruments.Name = "lblChevronInstruments";
            lblChevronInstruments.Size = new Size(100, 23);
            lblChevronInstruments.TabIndex = 0;
            // 
            // pnlSubInstruments
            // 
            pnlSubInstruments.Location = new Point(0, 0);
            pnlSubInstruments.Name = "pnlSubInstruments";
            pnlSubInstruments.Size = new Size(200, 100);
            pnlSubInstruments.TabIndex = 0;
            // 
            // rowInstrumentSettings
            // 
            rowInstrumentSettings.Location = new Point(0, 0);
            rowInstrumentSettings.Name = "rowInstrumentSettings";
            rowInstrumentSettings.Size = new Size(200, 100);
            rowInstrumentSettings.TabIndex = 0;
            // 
            // lblIconInstrumentSettings
            // 
            lblIconInstrumentSettings.Location = new Point(0, 0);
            lblIconInstrumentSettings.Name = "lblIconInstrumentSettings";
            lblIconInstrumentSettings.Size = new Size(100, 23);
            lblIconInstrumentSettings.TabIndex = 0;
            // 
            // lblTextInstrumentSettings
            // 
            lblTextInstrumentSettings.Location = new Point(0, 0);
            lblTextInstrumentSettings.Name = "lblTextInstrumentSettings";
            lblTextInstrumentSettings.Size = new Size(100, 23);
            lblTextInstrumentSettings.TabIndex = 0;
            // 
            // indInstrumentSettings
            // 
            indInstrumentSettings.Location = new Point(0, 0);
            indInstrumentSettings.Name = "indInstrumentSettings";
            indInstrumentSettings.Size = new Size(200, 100);
            indInstrumentSettings.TabIndex = 0;
            // 
            // rowMultimeter
            // 
            rowMultimeter.Location = new Point(0, 0);
            rowMultimeter.Name = "rowMultimeter";
            rowMultimeter.Size = new Size(200, 100);
            rowMultimeter.TabIndex = 0;
            // 
            // lblIconMultimeter
            // 
            lblIconMultimeter.Location = new Point(0, 0);
            lblIconMultimeter.Name = "lblIconMultimeter";
            lblIconMultimeter.Size = new Size(100, 23);
            lblIconMultimeter.TabIndex = 0;
            // 
            // lblTextMultimeter
            // 
            lblTextMultimeter.Location = new Point(0, 0);
            lblTextMultimeter.Name = "lblTextMultimeter";
            lblTextMultimeter.Size = new Size(100, 23);
            lblTextMultimeter.TabIndex = 0;
            // 
            // indMultimeter
            // 
            indMultimeter.Location = new Point(0, 0);
            indMultimeter.Name = "indMultimeter";
            indMultimeter.Size = new Size(200, 100);
            indMultimeter.TabIndex = 0;
            // 
            // rowPowerAnalyzer
            // 
            rowPowerAnalyzer.Location = new Point(0, 0);
            rowPowerAnalyzer.Name = "rowPowerAnalyzer";
            rowPowerAnalyzer.Size = new Size(200, 100);
            rowPowerAnalyzer.TabIndex = 0;
            // 
            // lblIconPowerAnalyzer
            // 
            lblIconPowerAnalyzer.Location = new Point(0, 0);
            lblIconPowerAnalyzer.Name = "lblIconPowerAnalyzer";
            lblIconPowerAnalyzer.Size = new Size(100, 23);
            lblIconPowerAnalyzer.TabIndex = 0;
            // 
            // lblTextPowerAnalyzer
            // 
            lblTextPowerAnalyzer.Location = new Point(0, 0);
            lblTextPowerAnalyzer.Name = "lblTextPowerAnalyzer";
            lblTextPowerAnalyzer.Size = new Size(100, 23);
            lblTextPowerAnalyzer.TabIndex = 0;
            // 
            // indPowerAnalyzer
            // 
            indPowerAnalyzer.Location = new Point(0, 0);
            indPowerAnalyzer.Name = "indPowerAnalyzer";
            indPowerAnalyzer.Size = new Size(200, 100);
            indPowerAnalyzer.TabIndex = 0;
            // 
            // rowOscilloscope
            // 
            rowOscilloscope.Location = new Point(0, 0);
            rowOscilloscope.Name = "rowOscilloscope";
            rowOscilloscope.Size = new Size(200, 100);
            rowOscilloscope.TabIndex = 0;
            // 
            // lblIconOscilloscope
            // 
            lblIconOscilloscope.Location = new Point(0, 0);
            lblIconOscilloscope.Name = "lblIconOscilloscope";
            lblIconOscilloscope.Size = new Size(100, 23);
            lblIconOscilloscope.TabIndex = 0;
            // 
            // lblTextOscilloscope
            // 
            lblTextOscilloscope.Location = new Point(0, 0);
            lblTextOscilloscope.Name = "lblTextOscilloscope";
            lblTextOscilloscope.Size = new Size(100, 23);
            lblTextOscilloscope.TabIndex = 0;
            // 
            // indOscilloscope
            // 
            indOscilloscope.Location = new Point(0, 0);
            indOscilloscope.Name = "indOscilloscope";
            indOscilloscope.Size = new Size(200, 100);
            indOscilloscope.TabIndex = 0;
            // 
            // pnlGrpUtilities
            // 
            pnlGrpUtilities.Location = new Point(0, 0);
            pnlGrpUtilities.Name = "pnlGrpUtilities";
            pnlGrpUtilities.Size = new Size(200, 100);
            pnlGrpUtilities.TabIndex = 0;
            // 
            // pnlGrpHdrUtilities
            // 
            pnlGrpHdrUtilities.Location = new Point(0, 0);
            pnlGrpHdrUtilities.Name = "pnlGrpHdrUtilities";
            pnlGrpHdrUtilities.Size = new Size(200, 100);
            pnlGrpHdrUtilities.TabIndex = 0;
            // 
            // lblGrpIconUtilities
            // 
            lblGrpIconUtilities.Location = new Point(0, 0);
            lblGrpIconUtilities.Name = "lblGrpIconUtilities";
            lblGrpIconUtilities.Size = new Size(100, 23);
            lblGrpIconUtilities.TabIndex = 0;
            // 
            // lblGrpTitleUtilities
            // 
            lblGrpTitleUtilities.Location = new Point(0, 0);
            lblGrpTitleUtilities.Name = "lblGrpTitleUtilities";
            lblGrpTitleUtilities.Size = new Size(100, 23);
            lblGrpTitleUtilities.TabIndex = 0;
            // 
            // lblChevronUtilities
            // 
            lblChevronUtilities.Location = new Point(0, 0);
            lblChevronUtilities.Name = "lblChevronUtilities";
            lblChevronUtilities.Size = new Size(100, 23);
            lblChevronUtilities.TabIndex = 0;
            // 
            // pnlSubUtilities
            // 
            pnlSubUtilities.Location = new Point(0, 0);
            pnlSubUtilities.Name = "pnlSubUtilities";
            pnlSubUtilities.Size = new Size(200, 100);
            pnlSubUtilities.TabIndex = 0;
            // 
            // rowReportHeader
            // 
            rowReportHeader.Location = new Point(0, 0);
            rowReportHeader.Name = "rowReportHeader";
            rowReportHeader.Size = new Size(200, 100);
            rowReportHeader.TabIndex = 0;
            // 
            // lblIconReportHeader
            // 
            lblIconReportHeader.Location = new Point(0, 0);
            lblIconReportHeader.Name = "lblIconReportHeader";
            lblIconReportHeader.Size = new Size(100, 23);
            lblIconReportHeader.TabIndex = 0;
            // 
            // lblTextReportHeader
            // 
            lblTextReportHeader.Location = new Point(0, 0);
            lblTextReportHeader.Name = "lblTextReportHeader";
            lblTextReportHeader.Size = new Size(100, 23);
            lblTextReportHeader.TabIndex = 0;
            // 
            // indReportHeader
            // 
            indReportHeader.Location = new Point(0, 0);
            indReportHeader.Name = "indReportHeader";
            indReportHeader.Size = new Size(200, 100);
            indReportHeader.TabIndex = 0;
            // 
            // rowUserManagement
            // 
            rowUserManagement.Location = new Point(0, 0);
            rowUserManagement.Name = "rowUserManagement";
            rowUserManagement.Size = new Size(200, 100);
            rowUserManagement.TabIndex = 0;
            // 
            // lblIconUserManagement
            // 
            lblIconUserManagement.Location = new Point(0, 0);
            lblIconUserManagement.Name = "lblIconUserManagement";
            lblIconUserManagement.Size = new Size(100, 23);
            lblIconUserManagement.TabIndex = 0;
            // 
            // lblTextUserManagement
            // 
            lblTextUserManagement.Location = new Point(0, 0);
            lblTextUserManagement.Name = "lblTextUserManagement";
            lblTextUserManagement.Size = new Size(100, 23);
            lblTextUserManagement.TabIndex = 0;
            // 
            // indUserManagement
            // 
            indUserManagement.Location = new Point(0, 0);
            indUserManagement.Name = "indUserManagement";
            indUserManagement.Size = new Size(200, 100);
            indUserManagement.TabIndex = 0;
            // 
            // rowTrippingSettings
            // 
            rowTrippingSettings.Location = new Point(0, 0);
            rowTrippingSettings.Name = "rowTrippingSettings";
            rowTrippingSettings.Size = new Size(200, 100);
            rowTrippingSettings.TabIndex = 0;
            // 
            // lblIconTrippingSettings
            // 
            lblIconTrippingSettings.Location = new Point(0, 0);
            lblIconTrippingSettings.Name = "lblIconTrippingSettings";
            lblIconTrippingSettings.Size = new Size(100, 23);
            lblIconTrippingSettings.TabIndex = 0;
            // 
            // lblTextTrippingSettings
            // 
            lblTextTrippingSettings.Location = new Point(0, 0);
            lblTextTrippingSettings.Name = "lblTextTrippingSettings";
            lblTextTrippingSettings.Size = new Size(100, 23);
            lblTextTrippingSettings.TabIndex = 0;
            // 
            // indTrippingSettings
            // 
            indTrippingSettings.Location = new Point(0, 0);
            indTrippingSettings.Name = "indTrippingSettings";
            indTrippingSettings.Size = new Size(200, 100);
            indTrippingSettings.TabIndex = 0;
            // 
            // rowDesignData
            // 
            rowDesignData.Location = new Point(0, 0);
            rowDesignData.Name = "rowDesignData";
            rowDesignData.Size = new Size(200, 100);
            rowDesignData.TabIndex = 0;
            // 
            // lblIconDesignData
            // 
            lblIconDesignData.Location = new Point(0, 0);
            lblIconDesignData.Name = "lblIconDesignData";
            lblIconDesignData.Size = new Size(100, 23);
            lblIconDesignData.TabIndex = 0;
            // 
            // lblTextDesignData
            // 
            lblTextDesignData.Location = new Point(0, 0);
            lblTextDesignData.Name = "lblTextDesignData";
            lblTextDesignData.Size = new Size(100, 23);
            lblTextDesignData.TabIndex = 0;
            // 
            // indDesignData
            // 
            indDesignData.Location = new Point(0, 0);
            indDesignData.Name = "indDesignData";
            indDesignData.Size = new Size(200, 100);
            indDesignData.TabIndex = 0;
            //
            // rowDatabaseBackup
            //
            rowDatabaseBackup.Location = new Point(0, 0);
            rowDatabaseBackup.Name = "rowDatabaseBackup";
            rowDatabaseBackup.Size = new Size(200, 100);
            rowDatabaseBackup.TabIndex = 0;
            //
            // lblIconDatabaseBackup
            //
            lblIconDatabaseBackup.Location = new Point(0, 0);
            lblIconDatabaseBackup.Name = "lblIconDatabaseBackup";
            lblIconDatabaseBackup.Size = new Size(100, 23);
            lblIconDatabaseBackup.TabIndex = 0;
            //
            // lblTextDatabaseBackup
            //
            lblTextDatabaseBackup.Location = new Point(0, 0);
            lblTextDatabaseBackup.Name = "lblTextDatabaseBackup";
            lblTextDatabaseBackup.Size = new Size(100, 23);
            lblTextDatabaseBackup.TabIndex = 0;
            //
            // indDatabaseBackup
            //
            indDatabaseBackup.Location = new Point(0, 0);
            indDatabaseBackup.Name = "indDatabaseBackup";
            indDatabaseBackup.Size = new Size(200, 100);
            indDatabaseBackup.TabIndex = 0;
            //
            // pnlGrpReports
            // 
            pnlGrpReports.Location = new Point(0, 0);
            pnlGrpReports.Name = "pnlGrpReports";
            pnlGrpReports.Size = new Size(200, 100);
            pnlGrpReports.TabIndex = 0;
            // 
            // pnlGrpHdrReports
            // 
            pnlGrpHdrReports.Location = new Point(0, 0);
            pnlGrpHdrReports.Name = "pnlGrpHdrReports";
            pnlGrpHdrReports.Size = new Size(200, 100);
            pnlGrpHdrReports.TabIndex = 0;
            // 
            // lblGrpIconReports
            // 
            lblGrpIconReports.Location = new Point(0, 0);
            lblGrpIconReports.Name = "lblGrpIconReports";
            lblGrpIconReports.Size = new Size(100, 23);
            lblGrpIconReports.TabIndex = 0;
            // 
            // lblGrpTitleReports
            // 
            lblGrpTitleReports.Location = new Point(0, 0);
            lblGrpTitleReports.Name = "lblGrpTitleReports";
            lblGrpTitleReports.Size = new Size(100, 23);
            lblGrpTitleReports.TabIndex = 0;
            // 
            // lblChevronReports
            // 
            lblChevronReports.Location = new Point(0, 0);
            lblChevronReports.Name = "lblChevronReports";
            lblChevronReports.Size = new Size(100, 23);
            lblChevronReports.TabIndex = 0;
            // 
            // pnlSubReports
            // 
            pnlSubReports.Location = new Point(0, 0);
            pnlSubReports.Name = "pnlSubReports";
            pnlSubReports.Size = new Size(200, 100);
            pnlSubReports.TabIndex = 0;
            // 
            // rowPrintReport
            // 
            rowPrintReport.Location = new Point(0, 0);
            rowPrintReport.Name = "rowPrintReport";
            rowPrintReport.Size = new Size(200, 100);
            rowPrintReport.TabIndex = 0;
            // 
            // lblIconPrintReport
            // 
            lblIconPrintReport.Location = new Point(0, 0);
            lblIconPrintReport.Name = "lblIconPrintReport";
            lblIconPrintReport.Size = new Size(100, 23);
            lblIconPrintReport.TabIndex = 0;
            // 
            // lblTextPrintReport
            // 
            lblTextPrintReport.Location = new Point(0, 0);
            lblTextPrintReport.Name = "lblTextPrintReport";
            lblTextPrintReport.Size = new Size(100, 23);
            lblTextPrintReport.TabIndex = 0;
            //
            // indPrintReport
            //
            indPrintReport.Location = new Point(0, 0);
            indPrintReport.Name = "indPrintReport";
            indPrintReport.Size = new Size(200, 100);
            indPrintReport.TabIndex = 0;
            //
            // rowExportToExcel
            //
            rowExportToExcel.Location = new Point(0, 0);
            rowExportToExcel.Name = "rowExportToExcel";
            rowExportToExcel.Size = new Size(200, 100);
            rowExportToExcel.TabIndex = 0;
            //
            // lblIconExportToExcel
            //
            lblIconExportToExcel.Location = new Point(0, 0);
            lblIconExportToExcel.Name = "lblIconExportToExcel";
            lblIconExportToExcel.Size = new Size(100, 23);
            lblIconExportToExcel.TabIndex = 0;
            //
            // lblTextExportToExcel
            //
            lblTextExportToExcel.Location = new Point(0, 0);
            lblTextExportToExcel.Name = "lblTextExportToExcel";
            lblTextExportToExcel.Size = new Size(100, 23);
            lblTextExportToExcel.TabIndex = 0;
            //
            // indExportToExcel
            //
            indExportToExcel.Location = new Point(0, 0);
            indExportToExcel.Name = "indExportToExcel";
            indExportToExcel.Size = new Size(200, 100);
            indExportToExcel.TabIndex = 0;
            //
            // pnlDivider
            // 
            pnlDivider.Location = new Point(0, 0);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(200, 100);
            pnlDivider.TabIndex = 0;
            // 
            // rowLogout
            // 
            rowLogout.Location = new Point(0, 0);
            rowLogout.Name = "rowLogout";
            rowLogout.Size = new Size(200, 100);
            rowLogout.TabIndex = 0;
            // 
            // lblIconLogout
            // 
            lblIconLogout.Location = new Point(0, 0);
            lblIconLogout.Name = "lblIconLogout";
            lblIconLogout.Size = new Size(100, 23);
            lblIconLogout.TabIndex = 0;
            // 
            // lblTextLogout
            // 
            lblTextLogout.Location = new Point(0, 0);
            lblTextLogout.Name = "lblTextLogout";
            lblTextLogout.Size = new Size(100, 23);
            lblTextLogout.TabIndex = 0;
            // 
            // ModernMainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1099, 700);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Name = "ModernMainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Transformer Test System";
            WindowState = FormWindowState.Maximized;
            Load += ModernMainForm_Load;
            pnlSidebar.ResumeLayout(false);
            pnlNavScroll.ResumeLayout(false);
            pnlLogoArea.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        // ── Field declarations ─────────────────────────────────────────────
        private Panel  pnlSidebar;
        private Panel  pnlLogoArea;
        private Panel  pnlLogoDivider;
        private Label  lblAppTitle;
        private Label  lblAppVersion;
        private Panel  pnlNavScroll;
        private Panel  pnlNavInner;       // now a plain Panel for manual layout
        private Panel  pnlContent;
        private Button btnToggle;

        // TRANSFORMER
        private Panel pnlGrpTransformer, pnlGrpHdrTransformer, pnlSubTransformer;
        private Label lblGrpIconTransformer, lblGrpTitleTransformer, lblChevronTransformer;
        private Panel rowNewTransformer,  indNewTransformer;
        private Label lblIconNewTransformer,  lblTextNewTransformer;
        private Panel rowViewTransformer, indViewTransformer;
        private Label lblIconViewTransformer, lblTextViewTransformer;
        private Panel rowTestTransformer, indTestTransformer;
        private Label lblIconTestTransformer, lblTextTestTransformer;
        private Panel rowTempRise,        indTempRise;
        private Label lblIconTempRise,        lblTextTempRise;

        // INSTRUMENTS
        private Panel pnlGrpInstruments, pnlGrpHdrInstruments, pnlSubInstruments;
        private Label lblGrpIconInstruments, lblGrpTitleInstruments, lblChevronInstruments;
        private Panel rowInstrumentSettings, indInstrumentSettings;
        private Label lblIconInstrumentSettings, lblTextInstrumentSettings;
        private Panel rowMultimeter,  indMultimeter;
        private Label lblIconMultimeter,  lblTextMultimeter;
        private Panel rowPowerAnalyzer, indPowerAnalyzer;
        private Label lblIconPowerAnalyzer, lblTextPowerAnalyzer;
        private Panel rowOscilloscope, indOscilloscope;
        private Label lblIconOscilloscope, lblTextOscilloscope;

        // UTILITIES
        private Panel pnlGrpUtilities, pnlGrpHdrUtilities, pnlSubUtilities;
        private Label lblGrpIconUtilities, lblGrpTitleUtilities, lblChevronUtilities;
        private Panel rowReportHeader,     indReportHeader;
        private Label lblIconReportHeader,     lblTextReportHeader;
        private Panel rowUserManagement,   indUserManagement;
        private Label lblIconUserManagement,   lblTextUserManagement;
        private Panel rowTrippingSettings, indTrippingSettings;
        private Label lblIconTrippingSettings, lblTextTrippingSettings;
        private Panel rowDesignData,       indDesignData;
        private Label lblIconDesignData,       lblTextDesignData;
        private Panel rowDatabaseBackup,   indDatabaseBackup;
        private Label lblIconDatabaseBackup,   lblTextDatabaseBackup;

        // REPORTS
        private Panel pnlGrpReports, pnlGrpHdrReports, pnlSubReports;
        private Label lblGrpIconReports, lblGrpTitleReports, lblChevronReports;
        private Panel rowPrintReport, indPrintReport;
        private Label lblIconPrintReport, lblTextPrintReport;
        private Panel rowExportToExcel, indExportToExcel;
        private Label lblIconExportToExcel, lblTextExportToExcel;

        // Divider + Logout
        private Panel pnlDivider;
        private Panel rowLogout;
        private Label lblIconLogout, lblTextLogout;

        // Compile stubs (kept for compatibility)
        private Panel  pnlNav         => pnlNavInner;
        private Button btnMain        { get; set; }
        private Button btnInstruments { get; set; }
        private Button btnUtility     { get; set; }
        private Button btnReports     { get; set; }
        private Button btnLogout      { get; set; }
        private Label  lblTitle       { get; set; }
    }
}
