namespace Transformer
{
    partial class ReportDetails
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            pnlMain = new Panel();
            gbReportFormat = new GroupBox();
            btnPrintLogo = new Button();
            btnSave = new Button();
            btnClose = new Button();
            lblCompanyAddress = new Label();
            lblAuthSignatureTitle = new Label();
            txtCompanyAddress = new TextBox();
            txtAuthSignatureTitle = new TextBox();
            pnlReportFooter = new Panel();
            chkShowWitnessDesignation = new CheckBox();
            rbFormatXofN = new RadioButton();
            rbFormat123 = new RadioButton();
            txtPageNo = new TextBox();
            lblPageNo = new Label();
            txtHOL = new TextBox();
            chkCol4 = new CheckBox();
            txtReviewedBy = new TextBox();
            chkCol3 = new CheckBox();
            txtCol1_2 = new TextBox();
            chkCol1_2 = new CheckBox();
            txtTestedBy = new TextBox();
            chkCol1_1 = new CheckBox();
            txtWitnessedBy = new TextBox();
            chkWitnessedBy = new CheckBox();
            chkReportFooter = new CheckBox();
            gbLogo2 = new GroupBox();
            lblTop2 = new Label();
            lblLeft2 = new Label();
            txtMarginTop2 = new NumericUpDown();
            txtMarginLeft2 = new NumericUpDown();
            lblMargin2 = new Label();
            txtTagLine = new TextBox();
            chkTagLine = new CheckBox();
            btnClear2 = new Button();
            btnLoad2 = new Button();
            pbLogo2 = new PictureBox();
            gbLogo1 = new GroupBox();
            lblTop1 = new Label();
            lblLeft1 = new Label();
            txtMarginTop1 = new NumericUpDown();
            txtMarginLeft1 = new NumericUpDown();
            lblMargin1 = new Label();
            txtCertNo = new TextBox();
            chkCertNo = new CheckBox();
            btnClear1 = new Button();
            btnLoad1 = new Button();
            pbLogo1 = new PictureBox();
            pnlReportHeader = new Panel();
            rbUnit = new RadioButton();
            rbJobRating = new RadioButton();
            lblDate = new Label();
            lblRefStandard = new Label();
            lblSerialNo = new Label();
            lblSalesOrderNo = new Label();
            lblCustomerName = new Label();
            lblCertificateHeader = new Label();
            lblDivision = new Label();
            lblCompanyName = new Label();
            lblRevisionNo = new Label();
            lblDocumentNo = new Label();
            txtDate = new TextBox();
            txtRefStandard = new TextBox();
            txtSerialNo = new TextBox();
            txtSalesOrderNo = new TextBox();
            txtCustomerName = new TextBox();
            txtCertificateHeader = new TextBox();
            txtDivision = new TextBox();
            txtCompanyName = new TextBox();
            txtRevisionNo = new TextBox();
            txtDocumentNo = new TextBox();
            chkReportHeader = new CheckBox();
            pnlHeader.SuspendLayout();
            pnlMain.SuspendLayout();
            gbReportFormat.SuspendLayout();
            pnlReportFooter.SuspendLayout();
            gbLogo2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtMarginTop2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtMarginLeft2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbLogo2).BeginInit();
            gbLogo1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtMarginTop1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtMarginLeft1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbLogo1).BeginInit();
            pnlReportHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(67, 160, 71);
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(2, 30);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1317, 60);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top;
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(508, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(350, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📄 Report Format Configuration";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(248, 250, 252);
            pnlMain.Controls.Add(gbReportFormat);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(2, 90);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(20, 20, 20, 20);
            pnlMain.Size = new Size(1317, 603);
            pnlMain.TabIndex = 1;
            // 
            // gbReportFormat
            // 
            gbReportFormat.BackColor = Color.White;
            gbReportFormat.Controls.Add(btnPrintLogo);
            gbReportFormat.Controls.Add(btnSave);
            gbReportFormat.Controls.Add(btnClose);
            gbReportFormat.Controls.Add(lblCompanyAddress);
            gbReportFormat.Controls.Add(lblAuthSignatureTitle);
            gbReportFormat.Controls.Add(txtCompanyAddress);
            gbReportFormat.Controls.Add(txtAuthSignatureTitle);
            gbReportFormat.Controls.Add(pnlReportFooter);
            gbReportFormat.Controls.Add(chkReportFooter);
            gbReportFormat.Controls.Add(gbLogo2);
            gbReportFormat.Controls.Add(gbLogo1);
            gbReportFormat.Controls.Add(pnlReportHeader);
            gbReportFormat.Controls.Add(chkReportHeader);
            gbReportFormat.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            gbReportFormat.ForeColor = Color.FromArgb(30, 41, 59);
            gbReportFormat.Location = new Point(19, 20);
            gbReportFormat.Name = "gbReportFormat";
            gbReportFormat.Size = new Size(1360, 600);
            gbReportFormat.TabIndex = 0;
            gbReportFormat.TabStop = false;
            gbReportFormat.Text = "Report Format Configuration";
            // 
            // btnPrintLogo
            // 
            btnPrintLogo.BackColor = Color.FromArgb(168, 85, 247);
            btnPrintLogo.FlatAppearance.BorderSize = 0;
            btnPrintLogo.FlatStyle = FlatStyle.Flat;
            btnPrintLogo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnPrintLogo.ForeColor = Color.White;
            btnPrintLogo.Location = new Point(1154, 460);
            btnPrintLogo.Name = "btnPrintLogo";
            btnPrintLogo.Size = new Size(90, 41);
            btnPrintLogo.TabIndex = 12;
            btnPrintLogo.Text = "🖨️ Print Logo";
            btnPrintLogo.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(67, 160, 71);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(1034, 460);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(90, 41);
            btnSave.TabIndex = 11;
            btnSave.Text = "💾 Save";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(244, 67, 54);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(908, 460);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(90, 41);
            btnClose.TabIndex = 10;
            btnClose.Text = "❌ Close";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // lblCompanyAddress
            // 
            lblCompanyAddress.AutoSize = true;
            lblCompanyAddress.Font = new Font("Segoe UI", 10F);
            lblCompanyAddress.Location = new Point(20, 503);
            lblCompanyAddress.Name = "lblCompanyAddress";
            lblCompanyAddress.Size = new Size(124, 19);
            lblCompanyAddress.TabIndex = 9;
            lblCompanyAddress.Text = "Company Address:";
            // 
            // lblAuthSignatureTitle
            // 
            lblAuthSignatureTitle.AutoSize = true;
            lblAuthSignatureTitle.Font = new Font("Segoe UI", 10F);
            lblAuthSignatureTitle.Location = new Point(20, 463);
            lblAuthSignatureTitle.Name = "lblAuthSignatureTitle";
            lblAuthSignatureTitle.Size = new Size(170, 19);
            lblAuthSignatureTitle.TabIndex = 8;
            lblAuthSignatureTitle.Text = "Authorized Signature Title:";
            // 
            // txtCompanyAddress
            // 
            txtCompanyAddress.Font = new Font("Segoe UI", 10F);
            txtCompanyAddress.Location = new Point(200, 500);
            txtCompanyAddress.Multiline = true;
            txtCompanyAddress.Name = "txtCompanyAddress";
            txtCompanyAddress.Size = new Size(400, 60);
            txtCompanyAddress.TabIndex = 7;
            // 
            // txtAuthSignatureTitle
            // 
            txtAuthSignatureTitle.Font = new Font("Segoe UI", 10F);
            txtAuthSignatureTitle.Location = new Point(200, 460);
            txtAuthSignatureTitle.Name = "txtAuthSignatureTitle";
            txtAuthSignatureTitle.Size = new Size(400, 25);
            txtAuthSignatureTitle.TabIndex = 6;
            // 
            // pnlReportFooter
            // 
            pnlReportFooter.BorderStyle = BorderStyle.FixedSingle;
            pnlReportFooter.Controls.Add(chkShowWitnessDesignation);
            pnlReportFooter.Controls.Add(rbFormatXofN);
            pnlReportFooter.Controls.Add(rbFormat123);
            pnlReportFooter.Controls.Add(txtPageNo);
            pnlReportFooter.Controls.Add(lblPageNo);
            pnlReportFooter.Controls.Add(txtHOL);
            pnlReportFooter.Controls.Add(chkCol4);
            pnlReportFooter.Controls.Add(txtReviewedBy);
            pnlReportFooter.Controls.Add(chkCol3);
            pnlReportFooter.Controls.Add(txtCol1_2);
            pnlReportFooter.Controls.Add(chkCol1_2);
            pnlReportFooter.Controls.Add(txtTestedBy);
            pnlReportFooter.Controls.Add(chkCol1_1);
            pnlReportFooter.Controls.Add(txtWitnessedBy);
            pnlReportFooter.Controls.Add(chkWitnessedBy);
            pnlReportFooter.Location = new Point(20, 320);
            pnlReportFooter.Name = "pnlReportFooter";
            pnlReportFooter.Size = new Size(1260, 120);
            pnlReportFooter.TabIndex = 5;
            // 
            // chkShowWitnessDesignation
            // 
            chkShowWitnessDesignation.AutoSize = true;
            chkShowWitnessDesignation.Font = new Font("Segoe UI", 9F);
            chkShowWitnessDesignation.Location = new Point(20, 80);
            chkShowWitnessDesignation.Name = "chkShowWitnessDesignation";
            chkShowWitnessDesignation.Size = new Size(120, 19);
            chkShowWitnessDesignation.TabIndex = 14;
            chkShowWitnessDesignation.Text = "Extra Short Report";
            chkShowWitnessDesignation.UseVisualStyleBackColor = true;
            // 
            // rbFormatXofN
            // 
            rbFormatXofN.AutoSize = true;
            rbFormatXofN.Font = new Font("Segoe UI", 9F);
            rbFormatXofN.Location = new Point(970, 45);
            rbFormatXofN.Name = "rbFormatXofN";
            rbFormatXofN.Size = new Size(58, 19);
            rbFormatXofN.TabIndex = 13;
            rbFormatXofN.TabStop = true;
            rbFormatXofN.Text = "X of N";
            rbFormatXofN.UseVisualStyleBackColor = true;
            // 
            // rbFormat123
            // 
            rbFormat123.AutoSize = true;
            rbFormat123.Font = new Font("Segoe UI", 9F);
            rbFormat123.Location = new Point(970, 20);
            rbFormat123.Name = "rbFormat123";
            rbFormat123.Size = new Size(64, 19);
            rbFormat123.TabIndex = 12;
            rbFormat123.TabStop = true;
            rbFormat123.Text = "1, 2, 3...";
            rbFormat123.UseVisualStyleBackColor = true;
            // 
            // txtPageNo
            // 
            txtPageNo.Font = new Font("Segoe UI", 9F);
            txtPageNo.Location = new Point(850, 45);
            txtPageNo.Name = "txtPageNo";
            txtPageNo.Size = new Size(100, 23);
            txtPageNo.TabIndex = 11;
            // 
            // lblPageNo
            // 
            lblPageNo.AutoSize = true;
            lblPageNo.Font = new Font("Segoe UI", 9F);
            lblPageNo.Location = new Point(850, 20);
            lblPageNo.Name = "lblPageNo";
            lblPageNo.Size = new Size(55, 15);
            lblPageNo.TabIndex = 10;
            lblPageNo.Text = "Page No.";
            // 
            // txtHOL
            // 
            txtHOL.Font = new Font("Segoe UI", 9F);
            txtHOL.Location = new Point(730, 45);
            txtHOL.Name = "txtHOL";
            txtHOL.PlaceholderText = "HOL";
            txtHOL.Size = new Size(100, 23);
            txtHOL.TabIndex = 9;
            // 
            // chkCol4
            // 
            chkCol4.AutoSize = true;
            chkCol4.Font = new Font("Segoe UI", 9F);
            chkCol4.Location = new Point(730, 20);
            chkCol4.Name = "chkCol4";
            chkCol4.Size = new Size(78, 19);
            chkCol4.TabIndex = 8;
            chkCol4.Text = "Column 4";
            chkCol4.UseVisualStyleBackColor = true;
            // 
            // txtReviewedBy
            // 
            txtReviewedBy.Font = new Font("Segoe UI", 9F);
            txtReviewedBy.Location = new Point(530, 45);
            txtReviewedBy.Name = "txtReviewedBy";
            txtReviewedBy.PlaceholderText = "Reviewed & Authorized By";
            txtReviewedBy.Size = new Size(180, 23);
            txtReviewedBy.TabIndex = 7;
            // 
            // chkCol3
            // 
            chkCol3.AutoSize = true;
            chkCol3.Font = new Font("Segoe UI", 9F);
            chkCol3.Location = new Point(530, 20);
            chkCol3.Name = "chkCol3";
            chkCol3.Size = new Size(78, 19);
            chkCol3.TabIndex = 6;
            chkCol3.Text = "Column 3";
            chkCol3.UseVisualStyleBackColor = true;
            // 
            // txtCol1_2
            // 
            txtCol1_2.Font = new Font("Segoe UI", 9F);
            txtCol1_2.Location = new Point(360, 45);
            txtCol1_2.Name = "txtCol1_2";
            txtCol1_2.Size = new Size(150, 23);
            txtCol1_2.TabIndex = 5;
            // 
            // chkCol1_2
            // 
            chkCol1_2.AutoSize = true;
            chkCol1_2.Font = new Font("Segoe UI", 9F);
            chkCol1_2.Location = new Point(360, 20);
            chkCol1_2.Name = "chkCol1_2";
            chkCol1_2.Size = new Size(89, 19);
            chkCol1_2.TabIndex = 4;
            chkCol1_2.Text = "Column 1_2";
            chkCol1_2.UseVisualStyleBackColor = true;
            // 
            // txtTestedBy
            // 
            txtTestedBy.Font = new Font("Segoe UI", 9F);
            txtTestedBy.Location = new Point(190, 45);
            txtTestedBy.Name = "txtTestedBy";
            txtTestedBy.PlaceholderText = "Tested By";
            txtTestedBy.Size = new Size(150, 23);
            txtTestedBy.TabIndex = 3;
            // 
            // chkCol1_1
            // 
            chkCol1_1.AutoSize = true;
            chkCol1_1.Font = new Font("Segoe UI", 9F);
            chkCol1_1.Location = new Point(190, 20);
            chkCol1_1.Name = "chkCol1_1";
            chkCol1_1.Size = new Size(89, 19);
            chkCol1_1.TabIndex = 2;
            chkCol1_1.Text = "Column 1_1";
            chkCol1_1.UseVisualStyleBackColor = true;
            // 
            // txtWitnessedBy
            // 
            txtWitnessedBy.Font = new Font("Segoe UI", 9F);
            txtWitnessedBy.Location = new Point(20, 45);
            txtWitnessedBy.Name = "txtWitnessedBy";
            txtWitnessedBy.Size = new Size(150, 23);
            txtWitnessedBy.TabIndex = 1;
            // 
            // chkWitnessedBy
            // 
            chkWitnessedBy.AutoSize = true;
            chkWitnessedBy.Font = new Font("Segoe UI", 9F);
            chkWitnessedBy.Location = new Point(20, 20);
            chkWitnessedBy.Name = "chkWitnessedBy";
            chkWitnessedBy.Size = new Size(96, 19);
            chkWitnessedBy.TabIndex = 0;
            chkWitnessedBy.Text = "Witnessed By";
            chkWitnessedBy.UseVisualStyleBackColor = true;
            // 
            // chkReportFooter
            // 
            chkReportFooter.AutoSize = true;
            chkReportFooter.Checked = true;
            chkReportFooter.CheckState = CheckState.Checked;
            chkReportFooter.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            chkReportFooter.ForeColor = Color.FromArgb(59, 130, 246);
            chkReportFooter.Location = new Point(20, 290);
            chkReportFooter.Name = "chkReportFooter";
            chkReportFooter.Size = new Size(122, 23);
            chkReportFooter.TabIndex = 4;
            chkReportFooter.Text = "Report Footer";
            chkReportFooter.UseVisualStyleBackColor = true;
            // 
            // gbLogo2
            // 
            gbLogo2.Controls.Add(lblTop2);
            gbLogo2.Controls.Add(lblLeft2);
            gbLogo2.Controls.Add(txtMarginTop2);
            gbLogo2.Controls.Add(txtMarginLeft2);
            gbLogo2.Controls.Add(lblMargin2);
            gbLogo2.Controls.Add(txtTagLine);
            gbLogo2.Controls.Add(chkTagLine);
            gbLogo2.Controls.Add(btnClear2);
            gbLogo2.Controls.Add(btnLoad2);
            gbLogo2.Controls.Add(pbLogo2);
            gbLogo2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbLogo2.Location = new Point(980, 70);
            gbLogo2.Name = "gbLogo2";
            gbLogo2.Size = new Size(300, 197);
            gbLogo2.TabIndex = 3;
            gbLogo2.TabStop = false;
            gbLogo2.Text = "Logo 2";
            // 
            // lblTop2
            // 
            lblTop2.Font = new Font("Segoe UI", 7F);
            lblTop2.Location = new Point(156, 143);
            lblTop2.Name = "lblTop2";
            lblTop2.Size = new Size(43, 17);
            lblTop2.TabIndex = 9;
            lblTop2.Text = "Top:";
            // 
            // lblLeft2
            // 
            lblLeft2.Font = new Font("Segoe UI", 7F);
            lblLeft2.Location = new Point(70, 143);
            lblLeft2.Name = "lblLeft2";
            lblLeft2.Size = new Size(43, 17);
            lblLeft2.TabIndex = 8;
            lblLeft2.Text = "Left:";
            // 
            // txtMarginTop2
            // 
            txtMarginTop2.Font = new Font("Segoe UI", 8F);
            txtMarginTop2.Location = new Point(156, 162);
            txtMarginTop2.Name = "txtMarginTop2";
            txtMarginTop2.Size = new Size(50, 22);
            txtMarginTop2.TabIndex = 7;
            // 
            // txtMarginLeft2
            // 
            txtMarginLeft2.Font = new Font("Segoe UI", 8F);
            txtMarginLeft2.Location = new Point(70, 162);
            txtMarginLeft2.Name = "txtMarginLeft2";
            txtMarginLeft2.Size = new Size(50, 22);
            txtMarginLeft2.TabIndex = 6;
            // 
            // lblMargin2
            // 
            lblMargin2.Font = new Font("Segoe UI", 8F);
            lblMargin2.Location = new Point(20, 143);
            lblMargin2.Name = "lblMargin2";
            lblMargin2.Size = new Size(54, 17);
            lblMargin2.TabIndex = 5;
            lblMargin2.Text = "Margin:";
            // 
            // txtTagLine
            // 
            txtTagLine.Font = new Font("Segoe UI", 8F);
            txtTagLine.Location = new Point(90, 118);
            txtTagLine.Name = "txtTagLine";
            txtTagLine.Size = new Size(180, 22);
            txtTagLine.TabIndex = 4;
            // 
            // chkTagLine
            // 
            chkTagLine.AutoSize = true;
            chkTagLine.Font = new Font("Segoe UI", 8F);
            chkTagLine.Location = new Point(20, 120);
            chkTagLine.Name = "chkTagLine";
            chkTagLine.Size = new Size(67, 17);
            chkTagLine.TabIndex = 3;
            chkTagLine.Text = "Tag Line";
            chkTagLine.UseVisualStyleBackColor = true;
            // 
            // btnClear2
            // 
            btnClear2.BackColor = Color.FromArgb(220, 38, 127);
            btnClear2.FlatStyle = FlatStyle.Flat;
            btnClear2.Font = new Font("Segoe UI", 8F);
            btnClear2.ForeColor = Color.White;
            btnClear2.Location = new Point(210, 25);
            btnClear2.Name = "btnClear2";
            btnClear2.Size = new Size(60, 30);
            btnClear2.TabIndex = 2;
            btnClear2.Text = "Clear";
            btnClear2.UseVisualStyleBackColor = false;
            // 
            // btnLoad2
            // 
            btnLoad2.BackColor = Color.FromArgb(16, 185, 129);
            btnLoad2.FlatStyle = FlatStyle.Flat;
            btnLoad2.Font = new Font("Segoe UI", 8F);
            btnLoad2.ForeColor = Color.White;
            btnLoad2.Location = new Point(140, 25);
            btnLoad2.Name = "btnLoad2";
            btnLoad2.Size = new Size(60, 30);
            btnLoad2.TabIndex = 1;
            btnLoad2.Text = "Load";
            btnLoad2.UseVisualStyleBackColor = false;
            // 
            // pbLogo2
            // 
            pbLogo2.BorderStyle = BorderStyle.FixedSingle;
            pbLogo2.Location = new Point(20, 25);
            pbLogo2.Name = "pbLogo2";
            pbLogo2.Size = new Size(100, 80);
            pbLogo2.SizeMode = PictureBoxSizeMode.StretchImage;
            pbLogo2.TabIndex = 0;
            pbLogo2.TabStop = false;
            // 
            // gbLogo1
            // 
            gbLogo1.Controls.Add(lblTop1);
            gbLogo1.Controls.Add(lblLeft1);
            gbLogo1.Controls.Add(txtMarginTop1);
            gbLogo1.Controls.Add(txtMarginLeft1);
            gbLogo1.Controls.Add(lblMargin1);
            gbLogo1.Controls.Add(txtCertNo);
            gbLogo1.Controls.Add(chkCertNo);
            gbLogo1.Controls.Add(btnClear1);
            gbLogo1.Controls.Add(btnLoad1);
            gbLogo1.Controls.Add(pbLogo1);
            gbLogo1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbLogo1.Location = new Point(650, 70);
            gbLogo1.Name = "gbLogo1";
            gbLogo1.Size = new Size(300, 197);
            gbLogo1.TabIndex = 2;
            gbLogo1.TabStop = false;
            gbLogo1.Text = "Logo 1";
            // 
            // lblTop1
            // 
            lblTop1.Font = new Font("Segoe UI", 7F);
            lblTop1.Location = new Point(156, 143);
            lblTop1.Name = "lblTop1";
            lblTop1.Size = new Size(43, 17);
            lblTop1.TabIndex = 9;
            lblTop1.Text = "Top:";
            // 
            // lblLeft1
            // 
            lblLeft1.Font = new Font("Segoe UI", 7F);
            lblLeft1.Location = new Point(70, 143);
            lblLeft1.Name = "lblLeft1";
            lblLeft1.Size = new Size(43, 17);
            lblLeft1.TabIndex = 8;
            lblLeft1.Text = "Left:";
            // 
            // txtMarginTop1
            // 
            txtMarginTop1.Font = new Font("Segoe UI", 8F);
            txtMarginTop1.Location = new Point(156, 162);
            txtMarginTop1.Name = "txtMarginTop1";
            txtMarginTop1.Size = new Size(50, 22);
            txtMarginTop1.TabIndex = 7;
            // 
            // txtMarginLeft1
            // 
            txtMarginLeft1.Font = new Font("Segoe UI", 8F);
            txtMarginLeft1.Location = new Point(70, 162);
            txtMarginLeft1.Name = "txtMarginLeft1";
            txtMarginLeft1.Size = new Size(50, 22);
            txtMarginLeft1.TabIndex = 6;
            // 
            // lblMargin1
            // 
            lblMargin1.Font = new Font("Segoe UI", 8F);
            lblMargin1.Location = new Point(20, 143);
            lblMargin1.Name = "lblMargin1";
            lblMargin1.Size = new Size(54, 17);
            lblMargin1.TabIndex = 5;
            lblMargin1.Text = "Margin:";
            // 
            // txtCertNo
            // 
            txtCertNo.Font = new Font("Segoe UI", 8F);
            txtCertNo.Location = new Point(120, 118);
            txtCertNo.Name = "txtCertNo";
            txtCertNo.Size = new Size(150, 22);
            txtCertNo.TabIndex = 4;
            // 
            // chkCertNo
            // 
            chkCertNo.AutoSize = true;
            chkCertNo.Font = new Font("Segoe UI", 8F);
            chkCertNo.Location = new Point(20, 120);
            chkCertNo.Name = "chkCertNo";
            chkCertNo.Size = new Size(99, 17);
            chkCertNo.TabIndex = 3;
            chkCertNo.Text = "Certificate No.";
            chkCertNo.UseVisualStyleBackColor = true;
            // 
            // btnClear1
            // 
            btnClear1.BackColor = Color.FromArgb(220, 38, 127);
            btnClear1.FlatStyle = FlatStyle.Flat;
            btnClear1.Font = new Font("Segoe UI", 8F);
            btnClear1.ForeColor = Color.White;
            btnClear1.Location = new Point(210, 25);
            btnClear1.Name = "btnClear1";
            btnClear1.Size = new Size(60, 30);
            btnClear1.TabIndex = 2;
            btnClear1.Text = "Clear";
            btnClear1.UseVisualStyleBackColor = false;
            // 
            // btnLoad1
            // 
            btnLoad1.BackColor = Color.FromArgb(16, 185, 129);
            btnLoad1.FlatStyle = FlatStyle.Flat;
            btnLoad1.Font = new Font("Segoe UI", 8F);
            btnLoad1.ForeColor = Color.White;
            btnLoad1.Location = new Point(140, 25);
            btnLoad1.Name = "btnLoad1";
            btnLoad1.Size = new Size(60, 30);
            btnLoad1.TabIndex = 1;
            btnLoad1.Text = "Load";
            btnLoad1.UseVisualStyleBackColor = false;
            // 
            // pbLogo1
            // 
            pbLogo1.BorderStyle = BorderStyle.FixedSingle;
            pbLogo1.Location = new Point(20, 25);
            pbLogo1.Name = "pbLogo1";
            pbLogo1.Size = new Size(100, 80);
            pbLogo1.SizeMode = PictureBoxSizeMode.StretchImage;
            pbLogo1.TabIndex = 0;
            pbLogo1.TabStop = false;
            // 
            // pnlReportHeader
            // 
            pnlReportHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlReportHeader.Controls.Add(rbUnit);
            pnlReportHeader.Controls.Add(rbJobRating);
            pnlReportHeader.Controls.Add(lblDate);
            pnlReportHeader.Controls.Add(lblRefStandard);
            pnlReportHeader.Controls.Add(lblSerialNo);
            pnlReportHeader.Controls.Add(lblSalesOrderNo);
            pnlReportHeader.Controls.Add(lblCustomerName);
            pnlReportHeader.Controls.Add(lblCertificateHeader);
            pnlReportHeader.Controls.Add(lblDivision);
            pnlReportHeader.Controls.Add(lblCompanyName);
            pnlReportHeader.Controls.Add(lblRevisionNo);
            pnlReportHeader.Controls.Add(lblDocumentNo);
            pnlReportHeader.Controls.Add(txtDate);
            pnlReportHeader.Controls.Add(txtRefStandard);
            pnlReportHeader.Controls.Add(txtSerialNo);
            pnlReportHeader.Controls.Add(txtSalesOrderNo);
            pnlReportHeader.Controls.Add(txtCustomerName);
            pnlReportHeader.Controls.Add(txtCertificateHeader);
            pnlReportHeader.Controls.Add(txtDivision);
            pnlReportHeader.Controls.Add(txtCompanyName);
            pnlReportHeader.Controls.Add(txtRevisionNo);
            pnlReportHeader.Controls.Add(txtDocumentNo);
            pnlReportHeader.Location = new Point(20, 70);
            pnlReportHeader.Name = "pnlReportHeader";
            pnlReportHeader.Size = new Size(600, 200);
            pnlReportHeader.TabIndex = 1;
            // 
            // rbUnit
            // 
            rbUnit.AutoSize = true;
            rbUnit.Font = new Font("Segoe UI", 9F);
            rbUnit.Location = new Point(450, 105);
            rbUnit.Name = "rbUnit";
            rbUnit.Size = new Size(47, 19);
            rbUnit.TabIndex = 11;
            rbUnit.TabStop = true;
            rbUnit.Text = "Unit";
            rbUnit.UseVisualStyleBackColor = true;
            // 
            // rbJobRating
            // 
            rbJobRating.AutoSize = true;
            rbJobRating.Font = new Font("Segoe UI", 9F);
            rbJobRating.Location = new Point(350, 105);
            rbJobRating.Name = "rbJobRating";
            rbJobRating.Size = new Size(80, 19);
            rbJobRating.TabIndex = 10;
            rbJobRating.TabStop = true;
            rbJobRating.Text = "Job Rating";
            rbJobRating.UseVisualStyleBackColor = true;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 9F);
            lblDate.Location = new Point(370, 168);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(34, 15);
            lblDate.TabIndex = 21;
            lblDate.Text = "Date:";
            // 
            // lblRefStandard
            // 
            lblRefStandard.AutoSize = true;
            lblRefStandard.Font = new Font("Segoe UI", 9F);
            lblRefStandard.Location = new Point(15, 168);
            lblRefStandard.Name = "lblRefStandard";
            lblRefStandard.Size = new Size(112, 15);
            lblRefStandard.TabIndex = 20;
            lblRefStandard.Text = "Reference Standard:";
            // 
            // lblSerialNo
            // 
            lblSerialNo.AutoSize = true;
            lblSerialNo.Font = new Font("Segoe UI", 9F);
            lblSerialNo.Location = new Point(350, 138);
            lblSerialNo.Name = "lblSerialNo";
            lblSerialNo.Size = new Size(57, 15);
            lblSerialNo.TabIndex = 19;
            lblSerialNo.Text = "Serial No:";
            // 
            // lblSalesOrderNo
            // 
            lblSalesOrderNo.AutoSize = true;
            lblSalesOrderNo.Font = new Font("Segoe UI", 9F);
            lblSalesOrderNo.Location = new Point(15, 138);
            lblSalesOrderNo.Name = "lblSalesOrderNo";
            lblSalesOrderNo.Size = new Size(88, 15);
            lblSalesOrderNo.TabIndex = 18;
            lblSalesOrderNo.Text = "Sales Order No:";
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.Font = new Font("Segoe UI", 9F);
            lblCustomerName.Location = new Point(15, 108);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(97, 15);
            lblCustomerName.TabIndex = 17;
            lblCustomerName.Text = "Customer Name:";
            // 
            // lblCertificateHeader
            // 
            lblCertificateHeader.AutoSize = true;
            lblCertificateHeader.Font = new Font("Segoe UI", 9F);
            lblCertificateHeader.Location = new Point(15, 78);
            lblCertificateHeader.Name = "lblCertificateHeader";
            lblCertificateHeader.Size = new Size(105, 15);
            lblCertificateHeader.TabIndex = 16;
            lblCertificateHeader.Text = "Certificate Header:";
            // 
            // lblDivision
            // 
            lblDivision.AutoSize = true;
            lblDivision.Font = new Font("Segoe UI", 9F);
            lblDivision.Location = new Point(350, 48);
            lblDivision.Name = "lblDivision";
            lblDivision.Size = new Size(52, 15);
            lblDivision.TabIndex = 15;
            lblDivision.Text = "Division:";
            // 
            // lblCompanyName
            // 
            lblCompanyName.AutoSize = true;
            lblCompanyName.Font = new Font("Segoe UI", 9F);
            lblCompanyName.Location = new Point(15, 48);
            lblCompanyName.Name = "lblCompanyName";
            lblCompanyName.Size = new Size(97, 15);
            lblCompanyName.TabIndex = 14;
            lblCompanyName.Text = "Company Name:";
            // 
            // lblRevisionNo
            // 
            lblRevisionNo.AutoSize = true;
            lblRevisionNo.Font = new Font("Segoe UI", 9F);
            lblRevisionNo.Location = new Point(330, 18);
            lblRevisionNo.Name = "lblRevisionNo";
            lblRevisionNo.Size = new Size(73, 15);
            lblRevisionNo.TabIndex = 13;
            lblRevisionNo.Text = "Revision No:";
            // 
            // lblDocumentNo
            // 
            lblDocumentNo.AutoSize = true;
            lblDocumentNo.Font = new Font("Segoe UI", 9F);
            lblDocumentNo.Location = new Point(15, 18);
            lblDocumentNo.Name = "lblDocumentNo";
            lblDocumentNo.Size = new Size(85, 15);
            lblDocumentNo.TabIndex = 12;
            lblDocumentNo.Text = "Document No:";
            // 
            // txtDate
            // 
            txtDate.Font = new Font("Segoe UI", 9F);
            txtDate.Location = new Point(400, 165);
            txtDate.Name = "txtDate";
            txtDate.Size = new Size(100, 23);
            txtDate.TabIndex = 9;
            // 
            // txtRefStandard
            // 
            txtRefStandard.Font = new Font("Segoe UI", 9F);
            txtRefStandard.Location = new Point(120, 165);
            txtRefStandard.Name = "txtRefStandard";
            txtRefStandard.Size = new Size(200, 23);
            txtRefStandard.TabIndex = 8;
            // 
            // txtSerialNo
            // 
            txtSerialNo.Font = new Font("Segoe UI", 9F);
            txtSerialNo.Location = new Point(400, 135);
            txtSerialNo.Name = "txtSerialNo";
            txtSerialNo.Size = new Size(120, 23);
            txtSerialNo.TabIndex = 7;
            // 
            // txtSalesOrderNo
            // 
            txtSalesOrderNo.Font = new Font("Segoe UI", 9F);
            txtSalesOrderNo.Location = new Point(120, 135);
            txtSalesOrderNo.Name = "txtSalesOrderNo";
            txtSalesOrderNo.Size = new Size(150, 23);
            txtSalesOrderNo.TabIndex = 6;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Font = new Font("Segoe UI", 9F);
            txtCustomerName.Location = new Point(120, 105);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(200, 23);
            txtCustomerName.TabIndex = 5;
            // 
            // txtCertificateHeader
            // 
            txtCertificateHeader.Font = new Font("Segoe UI", 9F);
            txtCertificateHeader.Location = new Point(120, 75);
            txtCertificateHeader.Name = "txtCertificateHeader";
            txtCertificateHeader.Size = new Size(300, 23);
            txtCertificateHeader.TabIndex = 4;
            // 
            // txtDivision
            // 
            txtDivision.Font = new Font("Segoe UI", 9F);
            txtDivision.Location = new Point(400, 45);
            txtDivision.Name = "txtDivision";
            txtDivision.Size = new Size(150, 23);
            txtDivision.TabIndex = 3;
            // 
            // txtCompanyName
            // 
            txtCompanyName.Font = new Font("Segoe UI", 9F);
            txtCompanyName.Location = new Point(120, 45);
            txtCompanyName.Name = "txtCompanyName";
            txtCompanyName.Size = new Size(200, 23);
            txtCompanyName.TabIndex = 2;
            // 
            // txtRevisionNo
            // 
            txtRevisionNo.Font = new Font("Segoe UI", 9F);
            txtRevisionNo.Location = new Point(400, 15);
            txtRevisionNo.Name = "txtRevisionNo";
            txtRevisionNo.Size = new Size(100, 23);
            txtRevisionNo.TabIndex = 1;
            // 
            // txtDocumentNo
            // 
            txtDocumentNo.Font = new Font("Segoe UI", 9F);
            txtDocumentNo.Location = new Point(120, 15);
            txtDocumentNo.Name = "txtDocumentNo";
            txtDocumentNo.Size = new Size(150, 23);
            txtDocumentNo.TabIndex = 0;
            // 
            // chkReportHeader
            // 
            chkReportHeader.AutoSize = true;
            chkReportHeader.Checked = true;
            chkReportHeader.CheckState = CheckState.Checked;
            chkReportHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            chkReportHeader.ForeColor = Color.FromArgb(59, 130, 246);
            chkReportHeader.Location = new Point(20, 40);
            chkReportHeader.Name = "chkReportHeader";
            chkReportHeader.Size = new Size(128, 23);
            chkReportHeader.TabIndex = 0;
            chkReportHeader.Text = "Report Header";
            chkReportHeader.UseVisualStyleBackColor = true;
            // 
            // ReportDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1321, 694);
            Controls.Add(pnlMain);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ReportDetails";
            Padding = new Padding(2, 30, 2, 1);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Report Format Configuration - Transformer Test System";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlMain.ResumeLayout(false);
            gbReportFormat.ResumeLayout(false);
            gbReportFormat.PerformLayout();
            pnlReportFooter.ResumeLayout(false);
            pnlReportFooter.PerformLayout();
            gbLogo2.ResumeLayout(false);
            gbLogo2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtMarginTop2).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtMarginLeft2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbLogo2).EndInit();
            gbLogo1.ResumeLayout(false);
            gbLogo1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtMarginTop1).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtMarginLeft1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbLogo1).EndInit();
            pnlReportHeader.ResumeLayout(false);
            pnlReportHeader.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Label lblTitle;
        private Panel pnlMain;
        private GroupBox gbReportFormat;
        private CheckBox chkReportHeader;
        private Panel pnlReportHeader;
        private TextBox txtDocumentNo;
        private TextBox txtRevisionNo;
        private TextBox txtCompanyName;
        private TextBox txtDivision;
        private TextBox txtCertificateHeader;
        private TextBox txtCustomerName;
        private TextBox txtSalesOrderNo;
        private TextBox txtSerialNo;
        private TextBox txtRefStandard;
        private TextBox txtDate;
        private RadioButton rbJobRating;
        private RadioButton rbUnit;
        private Label lblDocumentNo;
        private Label lblRevisionNo;
        private Label lblCompanyName;
        private Label lblDivision;
        private Label lblCertificateHeader;
        private Label lblCustomerName;
        private Label lblSalesOrderNo;
        private Label lblSerialNo;
        private Label lblRefStandard;
        private Label lblDate;
        private GroupBox gbLogo1;
        private PictureBox pbLogo1;
        private Button btnLoad1;
        private Button btnClear1;
        private CheckBox chkCertNo;
        private TextBox txtCertNo;
        private Label lblMargin1;
        private NumericUpDown txtMarginLeft1;
        private NumericUpDown txtMarginTop1;
        private Label lblLeft1;
        private Label lblTop1;
        private GroupBox gbLogo2;
        private PictureBox pbLogo2;
        private Button btnLoad2;
        private Button btnClear2;
        private CheckBox chkTagLine;
        private TextBox txtTagLine;
        private Label lblMargin2;
        private NumericUpDown txtMarginLeft2;
        private NumericUpDown txtMarginTop2;
        private Label lblLeft2;
        private Label lblTop2;
        private CheckBox chkReportFooter;
        private Panel pnlReportFooter;
        private CheckBox chkWitnessedBy;
        private TextBox txtWitnessedBy;
        private CheckBox chkCol1_1;
        private TextBox txtTestedBy;
        private CheckBox chkCol1_2;
        private TextBox txtCol1_2;
        private CheckBox chkCol3;
        private TextBox txtReviewedBy;
        private CheckBox chkCol4;
        private TextBox txtHOL;
        private Label lblPageNo;
        private TextBox txtPageNo;
        private RadioButton rbFormat123;
        private RadioButton rbFormatXofN;
        private CheckBox chkShowWitnessDesignation;
        private TextBox txtAuthSignatureTitle;
        private TextBox txtCompanyAddress;
        private Label lblAuthSignatureTitle;
        private Label lblCompanyAddress;
        private Button btnClose;
        private Button btnSave;
        private Button btnPrintLogo;
    }
}