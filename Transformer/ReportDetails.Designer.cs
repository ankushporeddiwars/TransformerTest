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
            pnlHeader.Location = new Point(3, 64);
            pnlHeader.Margin = new Padding(6);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(2584, 126);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top;
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(1014, 32);
            lblTitle.Margin = new Padding(6, 0, 6, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(684, 59);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📄 Report Format Configuration";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(248, 250, 252);
            pnlMain.Controls.Add(gbReportFormat);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(3, 190);
            pnlMain.Margin = new Padding(6);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(37, 43, 37, 43);
            pnlMain.Size = new Size(2584, 1371);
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
            gbReportFormat.Location = new Point(36, 43);
            gbReportFormat.Margin = new Padding(6);
            gbReportFormat.Name = "gbReportFormat";
            gbReportFormat.Padding = new Padding(6);
            gbReportFormat.Size = new Size(2526, 1280);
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
            btnPrintLogo.Location = new Point(2143, 981);
            btnPrintLogo.Margin = new Padding(6);
            btnPrintLogo.Name = "btnPrintLogo";
            btnPrintLogo.Size = new Size(167, 88);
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
            btnSave.Location = new Point(1921, 981);
            btnSave.Margin = new Padding(6);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(167, 88);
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
            btnClose.Location = new Point(1686, 981);
            btnClose.Margin = new Padding(6);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(167, 88);
            btnClose.TabIndex = 10;
            btnClose.Text = "❌ Close";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // lblCompanyAddress
            // 
            lblCompanyAddress.AutoSize = true;
            lblCompanyAddress.Font = new Font("Segoe UI", 10F);
            lblCompanyAddress.Location = new Point(37, 1073);
            lblCompanyAddress.Margin = new Padding(6, 0, 6, 0);
            lblCompanyAddress.Name = "lblCompanyAddress";
            lblCompanyAddress.Size = new Size(238, 37);
            lblCompanyAddress.TabIndex = 9;
            lblCompanyAddress.Text = "Company Address:";
            // 
            // lblAuthSignatureTitle
            // 
            lblAuthSignatureTitle.AutoSize = true;
            lblAuthSignatureTitle.Font = new Font("Segoe UI", 10F);
            lblAuthSignatureTitle.Location = new Point(37, 988);
            lblAuthSignatureTitle.Margin = new Padding(6, 0, 6, 0);
            lblAuthSignatureTitle.Name = "lblAuthSignatureTitle";
            lblAuthSignatureTitle.Size = new Size(331, 37);
            lblAuthSignatureTitle.TabIndex = 8;
            lblAuthSignatureTitle.Text = "Authorized Signature Title:";
            // 
            // txtCompanyAddress
            // 
            txtCompanyAddress.Font = new Font("Segoe UI", 10F);
            txtCompanyAddress.Location = new Point(371, 1067);
            txtCompanyAddress.Margin = new Padding(6);
            txtCompanyAddress.Multiline = true;
            txtCompanyAddress.Name = "txtCompanyAddress";
            txtCompanyAddress.Size = new Size(739, 123);
            txtCompanyAddress.TabIndex = 7;
            // 
            // txtAuthSignatureTitle
            // 
            txtAuthSignatureTitle.Font = new Font("Segoe UI", 10F);
            txtAuthSignatureTitle.Location = new Point(371, 981);
            txtAuthSignatureTitle.Margin = new Padding(6);
            txtAuthSignatureTitle.Name = "txtAuthSignatureTitle";
            txtAuthSignatureTitle.Size = new Size(739, 43);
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
            pnlReportFooter.Location = new Point(37, 683);
            pnlReportFooter.Margin = new Padding(6);
            pnlReportFooter.Name = "pnlReportFooter";
            pnlReportFooter.Size = new Size(2338, 254);
            pnlReportFooter.TabIndex = 5;
            // 
            // chkShowWitnessDesignation
            // 
            chkShowWitnessDesignation.AutoSize = true;
            chkShowWitnessDesignation.Font = new Font("Segoe UI", 9F);
            chkShowWitnessDesignation.Location = new Point(37, 171);
            chkShowWitnessDesignation.Margin = new Padding(6);
            chkShowWitnessDesignation.Name = "chkShowWitnessDesignation";
            chkShowWitnessDesignation.Size = new Size(238, 36);
            chkShowWitnessDesignation.TabIndex = 14;
            chkShowWitnessDesignation.Text = "Extra Short Report";
            chkShowWitnessDesignation.UseVisualStyleBackColor = true;
            // 
            // rbFormatXofN
            // 
            rbFormatXofN.AutoSize = true;
            rbFormatXofN.Font = new Font("Segoe UI", 9F);
            rbFormatXofN.Location = new Point(1801, 96);
            rbFormatXofN.Margin = new Padding(6);
            rbFormatXofN.Name = "rbFormatXofN";
            rbFormatXofN.Size = new Size(113, 36);
            rbFormatXofN.TabIndex = 13;
            rbFormatXofN.TabStop = true;
            rbFormatXofN.Text = "X of N";
            rbFormatXofN.UseVisualStyleBackColor = true;
            // 
            // rbFormat123
            // 
            rbFormat123.AutoSize = true;
            rbFormat123.Font = new Font("Segoe UI", 9F);
            rbFormat123.Location = new Point(1801, 43);
            rbFormat123.Margin = new Padding(6);
            rbFormat123.Name = "rbFormat123";
            rbFormat123.Size = new Size(123, 36);
            rbFormat123.TabIndex = 12;
            rbFormat123.TabStop = true;
            rbFormat123.Text = "1, 2, 3...";
            rbFormat123.UseVisualStyleBackColor = true;
            // 
            // txtPageNo
            // 
            txtPageNo.Font = new Font("Segoe UI", 9F);
            txtPageNo.Location = new Point(1579, 96);
            txtPageNo.Margin = new Padding(6);
            txtPageNo.Name = "txtPageNo";
            txtPageNo.Size = new Size(182, 39);
            txtPageNo.TabIndex = 11;
            // 
            // lblPageNo
            // 
            lblPageNo.AutoSize = true;
            lblPageNo.Font = new Font("Segoe UI", 9F);
            lblPageNo.Location = new Point(1579, 43);
            lblPageNo.Margin = new Padding(6, 0, 6, 0);
            lblPageNo.Name = "lblPageNo";
            lblPageNo.Size = new Size(109, 32);
            lblPageNo.TabIndex = 10;
            lblPageNo.Text = "Page No.";
            // 
            // txtHOL
            // 
            txtHOL.Font = new Font("Segoe UI", 9F);
            txtHOL.Location = new Point(1356, 96);
            txtHOL.Margin = new Padding(6);
            txtHOL.Name = "txtHOL";
            txtHOL.PlaceholderText = "HOL";
            txtHOL.Size = new Size(182, 39);
            txtHOL.TabIndex = 9;
            // 
            // chkCol4
            // 
            chkCol4.AutoSize = true;
            chkCol4.Font = new Font("Segoe UI", 9F);
            chkCol4.Location = new Point(1356, 43);
            chkCol4.Margin = new Padding(6);
            chkCol4.Name = "chkCol4";
            chkCol4.Size = new Size(150, 36);
            chkCol4.TabIndex = 8;
            chkCol4.Text = "Column 4";
            chkCol4.UseVisualStyleBackColor = true;
            // 
            // txtReviewedBy
            // 
            txtReviewedBy.Font = new Font("Segoe UI", 9F);
            txtReviewedBy.Location = new Point(984, 96);
            txtReviewedBy.Margin = new Padding(6);
            txtReviewedBy.Name = "txtReviewedBy";
            txtReviewedBy.PlaceholderText = "Reviewed & Authorized By";
            txtReviewedBy.Size = new Size(331, 39);
            txtReviewedBy.TabIndex = 7;
            // 
            // chkCol3
            // 
            chkCol3.AutoSize = true;
            chkCol3.Font = new Font("Segoe UI", 9F);
            chkCol3.Location = new Point(984, 43);
            chkCol3.Margin = new Padding(6);
            chkCol3.Name = "chkCol3";
            chkCol3.Size = new Size(150, 36);
            chkCol3.TabIndex = 6;
            chkCol3.Text = "Column 3";
            chkCol3.UseVisualStyleBackColor = true;
            // 
            // txtCol1_2
            // 
            txtCol1_2.Font = new Font("Segoe UI", 9F);
            txtCol1_2.Location = new Point(669, 96);
            txtCol1_2.Margin = new Padding(6);
            txtCol1_2.Name = "txtCol1_2";
            txtCol1_2.Size = new Size(275, 39);
            txtCol1_2.TabIndex = 5;
            // 
            // chkCol1_2
            // 
            chkCol1_2.AutoSize = true;
            chkCol1_2.Font = new Font("Segoe UI", 9F);
            chkCol1_2.Location = new Point(669, 43);
            chkCol1_2.Margin = new Padding(6);
            chkCol1_2.Name = "chkCol1_2";
            chkCol1_2.Size = new Size(173, 36);
            chkCol1_2.TabIndex = 4;
            chkCol1_2.Text = "Column 1_2";
            chkCol1_2.UseVisualStyleBackColor = true;
            // 
            // txtTestedBy
            // 
            txtTestedBy.Font = new Font("Segoe UI", 9F);
            txtTestedBy.Location = new Point(353, 96);
            txtTestedBy.Margin = new Padding(6);
            txtTestedBy.Name = "txtTestedBy";
            txtTestedBy.PlaceholderText = "Tested By";
            txtTestedBy.Size = new Size(275, 39);
            txtTestedBy.TabIndex = 3;
            // 
            // chkCol1_1
            // 
            chkCol1_1.AutoSize = true;
            chkCol1_1.Font = new Font("Segoe UI", 9F);
            chkCol1_1.Location = new Point(353, 43);
            chkCol1_1.Margin = new Padding(6);
            chkCol1_1.Name = "chkCol1_1";
            chkCol1_1.Size = new Size(173, 36);
            chkCol1_1.TabIndex = 2;
            chkCol1_1.Text = "Column 1_1";
            chkCol1_1.UseVisualStyleBackColor = true;
            // 
            // txtWitnessedBy
            // 
            txtWitnessedBy.Font = new Font("Segoe UI", 9F);
            txtWitnessedBy.Location = new Point(37, 96);
            txtWitnessedBy.Margin = new Padding(6);
            txtWitnessedBy.Name = "txtWitnessedBy";
            txtWitnessedBy.Size = new Size(275, 39);
            txtWitnessedBy.TabIndex = 1;
            // 
            // chkWitnessedBy
            // 
            chkWitnessedBy.AutoSize = true;
            chkWitnessedBy.Font = new Font("Segoe UI", 9F);
            chkWitnessedBy.Location = new Point(37, 43);
            chkWitnessedBy.Margin = new Padding(6);
            chkWitnessedBy.Name = "chkWitnessedBy";
            chkWitnessedBy.Size = new Size(189, 36);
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
            chkReportFooter.Location = new Point(37, 619);
            chkReportFooter.Margin = new Padding(6);
            chkReportFooter.Name = "chkReportFooter";
            chkReportFooter.Size = new Size(230, 41);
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
            gbLogo2.Location = new Point(1820, 149);
            gbLogo2.Margin = new Padding(6);
            gbLogo2.Name = "gbLogo2";
            gbLogo2.Padding = new Padding(6);
            gbLogo2.Size = new Size(557, 420);
            gbLogo2.TabIndex = 3;
            gbLogo2.TabStop = false;
            gbLogo2.Text = "Logo 2";
            // 
            // lblTop2
            // 
            lblTop2.AutoSize = false;
            lblTop2.Font = new Font("Segoe UI", 7F);
            lblTop2.Location = new Point(290, 305);
            lblTop2.Margin = new Padding(6, 0, 6, 0);
            lblTop2.Name = "lblTop2";
            lblTop2.Size = new Size(80, 36);
            lblTop2.TabIndex = 9;
            lblTop2.Text = "Top:";
            // 
            // lblLeft2
            // 
            lblLeft2.AutoSize = false;
            lblLeft2.Font = new Font("Segoe UI", 7F);
            lblLeft2.Location = new Point(130, 305);
            lblLeft2.Margin = new Padding(6, 0, 6, 0);
            lblLeft2.Name = "lblLeft2";
            lblLeft2.Size = new Size(80, 36);
            lblLeft2.TabIndex = 8;
            lblLeft2.Text = "Left:";
            // 
            // txtMarginTop2
            // 
            txtMarginTop2.Font = new Font("Segoe UI", 8F);
            txtMarginTop2.Location = new Point(290, 345);
            txtMarginTop2.Margin = new Padding(6);
            txtMarginTop2.Name = "txtMarginTop2";
            txtMarginTop2.Size = new Size(93, 36);
            txtMarginTop2.TabIndex = 7;
            // 
            // txtMarginLeft2
            // 
            txtMarginLeft2.Font = new Font("Segoe UI", 8F);
            txtMarginLeft2.Location = new Point(130, 345);
            txtMarginLeft2.Margin = new Padding(6);
            txtMarginLeft2.Name = "txtMarginLeft2";
            txtMarginLeft2.Size = new Size(93, 36);
            txtMarginLeft2.TabIndex = 6;
            // 
            // lblMargin2
            // 
            lblMargin2.AutoSize = false;
            lblMargin2.Font = new Font("Segoe UI", 8F);
            lblMargin2.Location = new Point(37, 305);
            lblMargin2.Margin = new Padding(6, 0, 6, 0);
            lblMargin2.Name = "lblMargin2";
            lblMargin2.Size = new Size(100, 36);
            lblMargin2.TabIndex = 5;
            lblMargin2.Text = "Margin:";
            // 
            // txtTagLine
            // 
            txtTagLine.Font = new Font("Segoe UI", 8F);
            txtTagLine.Location = new Point(167, 252);
            txtTagLine.Margin = new Padding(6);
            txtTagLine.Name = "txtTagLine";
            txtTagLine.Size = new Size(331, 36);
            txtTagLine.TabIndex = 4;
            // 
            // chkTagLine
            // 
            chkTagLine.AutoSize = true;
            chkTagLine.Font = new Font("Segoe UI", 8F);
            chkTagLine.Location = new Point(37, 256);
            chkTagLine.Margin = new Padding(6);
            chkTagLine.Name = "chkTagLine";
            chkTagLine.Size = new Size(124, 34);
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
            btnClear2.Location = new Point(390, 53);
            btnClear2.Margin = new Padding(6);
            btnClear2.Name = "btnClear2";
            btnClear2.Size = new Size(111, 64);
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
            btnLoad2.Location = new Point(260, 53);
            btnLoad2.Margin = new Padding(6);
            btnLoad2.Name = "btnLoad2";
            btnLoad2.Size = new Size(111, 64);
            btnLoad2.TabIndex = 1;
            btnLoad2.Text = "Load";
            btnLoad2.UseVisualStyleBackColor = false;
            // 
            // pbLogo2
            // 
            pbLogo2.BorderStyle = BorderStyle.FixedSingle;
            pbLogo2.Location = new Point(37, 53);
            pbLogo2.Margin = new Padding(6);
            pbLogo2.Name = "pbLogo2";
            pbLogo2.Size = new Size(184, 168);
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
            gbLogo1.Location = new Point(1207, 149);
            gbLogo1.Margin = new Padding(6);
            gbLogo1.Name = "gbLogo1";
            gbLogo1.Padding = new Padding(6);
            gbLogo1.Size = new Size(557, 420);
            gbLogo1.TabIndex = 2;
            gbLogo1.TabStop = false;
            gbLogo1.Text = "Logo 1";
            // 
            // lblTop1
            // 
            lblTop1.AutoSize = false;
            lblTop1.Font = new Font("Segoe UI", 7F);
            lblTop1.Location = new Point(290, 305);
            lblTop1.Margin = new Padding(6, 0, 6, 0);
            lblTop1.Name = "lblTop1";
            lblTop1.Size = new Size(80, 36);
            lblTop1.TabIndex = 9;
            lblTop1.Text = "Top:";
            // 
            // lblLeft1
            // 
            lblLeft1.AutoSize = false;
            lblLeft1.Font = new Font("Segoe UI", 7F);
            lblLeft1.Location = new Point(130, 305);
            lblLeft1.Margin = new Padding(6, 0, 6, 0);
            lblLeft1.Name = "lblLeft1";
            lblLeft1.Size = new Size(80, 36);
            lblLeft1.TabIndex = 8;
            lblLeft1.Text = "Left:";
            // 
            // txtMarginTop1
            // 
            txtMarginTop1.Font = new Font("Segoe UI", 8F);
            txtMarginTop1.Location = new Point(290, 345);
            txtMarginTop1.Margin = new Padding(6);
            txtMarginTop1.Name = "txtMarginTop1";
            txtMarginTop1.Size = new Size(93, 36);
            txtMarginTop1.TabIndex = 7;
            // 
            // txtMarginLeft1
            // 
            txtMarginLeft1.Font = new Font("Segoe UI", 8F);
            txtMarginLeft1.Location = new Point(130, 345);
            txtMarginLeft1.Margin = new Padding(6);
            txtMarginLeft1.Name = "txtMarginLeft1";
            txtMarginLeft1.Size = new Size(93, 36);
            txtMarginLeft1.TabIndex = 6;
            // 
            // lblMargin1
            // 
            lblMargin1.AutoSize = false;
            lblMargin1.Font = new Font("Segoe UI", 8F);
            lblMargin1.Location = new Point(37, 305);
            lblMargin1.Margin = new Padding(6, 0, 6, 0);
            lblMargin1.Name = "lblMargin1";
            lblMargin1.Size = new Size(100, 36);
            lblMargin1.TabIndex = 5;
            lblMargin1.Text = "Margin:";
            // 
            // txtCertNo
            // 
            txtCertNo.Font = new Font("Segoe UI", 8F);
            txtCertNo.Location = new Point(223, 252);
            txtCertNo.Margin = new Padding(6);
            txtCertNo.Name = "txtCertNo";
            txtCertNo.Size = new Size(275, 36);
            txtCertNo.TabIndex = 4;
            // 
            // chkCertNo
            // 
            chkCertNo.AutoSize = true;
            chkCertNo.Font = new Font("Segoe UI", 8F);
            chkCertNo.Location = new Point(37, 256);
            chkCertNo.Margin = new Padding(6);
            chkCertNo.Name = "chkCertNo";
            chkCertNo.Size = new Size(183, 34);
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
            btnClear1.Location = new Point(390, 53);
            btnClear1.Margin = new Padding(6);
            btnClear1.Name = "btnClear1";
            btnClear1.Size = new Size(111, 64);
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
            btnLoad1.Location = new Point(260, 53);
            btnLoad1.Margin = new Padding(6);
            btnLoad1.Name = "btnLoad1";
            btnLoad1.Size = new Size(111, 64);
            btnLoad1.TabIndex = 1;
            btnLoad1.Text = "Load";
            btnLoad1.UseVisualStyleBackColor = false;
            // 
            // pbLogo1
            // 
            pbLogo1.BorderStyle = BorderStyle.FixedSingle;
            pbLogo1.Location = new Point(37, 53);
            pbLogo1.Margin = new Padding(6);
            pbLogo1.Name = "pbLogo1";
            pbLogo1.Size = new Size(184, 168);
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
            pnlReportHeader.Location = new Point(37, 149);
            pnlReportHeader.Margin = new Padding(6);
            pnlReportHeader.Name = "pnlReportHeader";
            pnlReportHeader.Size = new Size(1113, 424);
            pnlReportHeader.TabIndex = 1;
            // 
            // rbUnit
            // 
            rbUnit.AutoSize = true;
            rbUnit.Font = new Font("Segoe UI", 9F);
            rbUnit.Location = new Point(836, 224);
            rbUnit.Margin = new Padding(6);
            rbUnit.Name = "rbUnit";
            rbUnit.Size = new Size(89, 36);
            rbUnit.TabIndex = 11;
            rbUnit.TabStop = true;
            rbUnit.Text = "Unit";
            rbUnit.UseVisualStyleBackColor = true;
            // 
            // rbJobRating
            // 
            rbJobRating.AutoSize = true;
            rbJobRating.Font = new Font("Segoe UI", 9F);
            rbJobRating.Location = new Point(650, 224);
            rbJobRating.Margin = new Padding(6);
            rbJobRating.Name = "rbJobRating";
            rbJobRating.Size = new Size(157, 36);
            rbJobRating.TabIndex = 10;
            rbJobRating.TabStop = true;
            rbJobRating.Text = "Job Rating";
            rbJobRating.UseVisualStyleBackColor = true;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 9F);
            lblDate.Location = new Point(687, 358);
            lblDate.Margin = new Padding(6, 0, 6, 0);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(69, 32);
            lblDate.TabIndex = 21;
            lblDate.Text = "Date:";
            // 
            // lblRefStandard
            // 
            lblRefStandard.AutoSize = true;
            lblRefStandard.Font = new Font("Segoe UI", 9F);
            lblRefStandard.Location = new Point(28, 358);
            lblRefStandard.Margin = new Padding(6, 0, 6, 0);
            lblRefStandard.Name = "lblRefStandard";
            lblRefStandard.Size = new Size(226, 32);
            lblRefStandard.TabIndex = 20;
            lblRefStandard.Text = "Reference Standard:";
            // 
            // lblSerialNo
            // 
            lblSerialNo.AutoSize = true;
            lblSerialNo.Font = new Font("Segoe UI", 9F);
            lblSerialNo.Location = new Point(650, 294);
            lblSerialNo.Margin = new Padding(6, 0, 6, 0);
            lblSerialNo.Name = "lblSerialNo";
            lblSerialNo.Size = new Size(116, 32);
            lblSerialNo.TabIndex = 19;
            lblSerialNo.Text = "Serial No:";
            // 
            // lblSalesOrderNo
            // 
            lblSalesOrderNo.AutoSize = true;
            lblSalesOrderNo.Font = new Font("Segoe UI", 9F);
            lblSalesOrderNo.Location = new Point(28, 294);
            lblSalesOrderNo.Margin = new Padding(6, 0, 6, 0);
            lblSalesOrderNo.Name = "lblSalesOrderNo";
            lblSalesOrderNo.Size = new Size(180, 32);
            lblSalesOrderNo.TabIndex = 18;
            lblSalesOrderNo.Text = "Sales Order No:";
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.Font = new Font("Segoe UI", 9F);
            lblCustomerName.Location = new Point(28, 230);
            lblCustomerName.Margin = new Padding(6, 0, 6, 0);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(193, 32);
            lblCustomerName.TabIndex = 17;
            lblCustomerName.Text = "Customer Name:";
            // 
            // lblCertificateHeader
            // 
            lblCertificateHeader.AutoSize = true;
            lblCertificateHeader.Font = new Font("Segoe UI", 9F);
            lblCertificateHeader.Location = new Point(28, 166);
            lblCertificateHeader.Margin = new Padding(6, 0, 6, 0);
            lblCertificateHeader.Name = "lblCertificateHeader";
            lblCertificateHeader.Size = new Size(211, 32);
            lblCertificateHeader.TabIndex = 16;
            lblCertificateHeader.Text = "Certificate Header:";
            // 
            // lblDivision
            // 
            lblDivision.AutoSize = true;
            lblDivision.Font = new Font("Segoe UI", 9F);
            lblDivision.Location = new Point(650, 102);
            lblDivision.Margin = new Padding(6, 0, 6, 0);
            lblDivision.Name = "lblDivision";
            lblDivision.Size = new Size(104, 32);
            lblDivision.TabIndex = 15;
            lblDivision.Text = "Division:";
            // 
            // lblCompanyName
            // 
            lblCompanyName.AutoSize = true;
            lblCompanyName.Font = new Font("Segoe UI", 9F);
            lblCompanyName.Location = new Point(28, 102);
            lblCompanyName.Margin = new Padding(6, 0, 6, 0);
            lblCompanyName.Name = "lblCompanyName";
            lblCompanyName.Size = new Size(192, 32);
            lblCompanyName.TabIndex = 14;
            lblCompanyName.Text = "Company Name:";
            // 
            // lblRevisionNo
            // 
            lblRevisionNo.AutoSize = true;
            lblRevisionNo.Font = new Font("Segoe UI", 9F);
            lblRevisionNo.Location = new Point(613, 38);
            lblRevisionNo.Margin = new Padding(6, 0, 6, 0);
            lblRevisionNo.Name = "lblRevisionNo";
            lblRevisionNo.Size = new Size(146, 32);
            lblRevisionNo.TabIndex = 13;
            lblRevisionNo.Text = "Revision No:";
            // 
            // lblDocumentNo
            // 
            lblDocumentNo.AutoSize = true;
            lblDocumentNo.Font = new Font("Segoe UI", 9F);
            lblDocumentNo.Location = new Point(28, 38);
            lblDocumentNo.Margin = new Padding(6, 0, 6, 0);
            lblDocumentNo.Name = "lblDocumentNo";
            lblDocumentNo.Size = new Size(170, 32);
            lblDocumentNo.TabIndex = 12;
            lblDocumentNo.Text = "Document No:";
            // 
            // txtDate
            // 
            txtDate.Font = new Font("Segoe UI", 9F);
            txtDate.Location = new Point(743, 352);
            txtDate.Margin = new Padding(6);
            txtDate.Name = "txtDate";
            txtDate.Size = new Size(182, 39);
            txtDate.TabIndex = 9;
            // 
            // txtRefStandard
            // 
            txtRefStandard.Font = new Font("Segoe UI", 9F);
            txtRefStandard.Location = new Point(223, 352);
            txtRefStandard.Margin = new Padding(6);
            txtRefStandard.Name = "txtRefStandard";
            txtRefStandard.Size = new Size(368, 39);
            txtRefStandard.TabIndex = 8;
            // 
            // txtSerialNo
            // 
            txtSerialNo.Font = new Font("Segoe UI", 9F);
            txtSerialNo.Location = new Point(743, 288);
            txtSerialNo.Margin = new Padding(6);
            txtSerialNo.Name = "txtSerialNo";
            txtSerialNo.Size = new Size(219, 39);
            txtSerialNo.TabIndex = 7;
            // 
            // txtSalesOrderNo
            // 
            txtSalesOrderNo.Font = new Font("Segoe UI", 9F);
            txtSalesOrderNo.Location = new Point(223, 288);
            txtSalesOrderNo.Margin = new Padding(6);
            txtSalesOrderNo.Name = "txtSalesOrderNo";
            txtSalesOrderNo.Size = new Size(275, 39);
            txtSalesOrderNo.TabIndex = 6;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Font = new Font("Segoe UI", 9F);
            txtCustomerName.Location = new Point(223, 224);
            txtCustomerName.Margin = new Padding(6);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(368, 39);
            txtCustomerName.TabIndex = 5;
            // 
            // txtCertificateHeader
            // 
            txtCertificateHeader.Font = new Font("Segoe UI", 9F);
            txtCertificateHeader.Location = new Point(223, 160);
            txtCertificateHeader.Margin = new Padding(6);
            txtCertificateHeader.Name = "txtCertificateHeader";
            txtCertificateHeader.Size = new Size(554, 39);
            txtCertificateHeader.TabIndex = 4;
            // 
            // txtDivision
            // 
            txtDivision.Font = new Font("Segoe UI", 9F);
            txtDivision.Location = new Point(743, 96);
            txtDivision.Margin = new Padding(6);
            txtDivision.Name = "txtDivision";
            txtDivision.Size = new Size(275, 39);
            txtDivision.TabIndex = 3;
            // 
            // txtCompanyName
            // 
            txtCompanyName.Font = new Font("Segoe UI", 9F);
            txtCompanyName.Location = new Point(223, 96);
            txtCompanyName.Margin = new Padding(6);
            txtCompanyName.Name = "txtCompanyName";
            txtCompanyName.Size = new Size(368, 39);
            txtCompanyName.TabIndex = 2;
            // 
            // txtRevisionNo
            // 
            txtRevisionNo.Font = new Font("Segoe UI", 9F);
            txtRevisionNo.Location = new Point(743, 32);
            txtRevisionNo.Margin = new Padding(6);
            txtRevisionNo.Name = "txtRevisionNo";
            txtRevisionNo.Size = new Size(182, 39);
            txtRevisionNo.TabIndex = 1;
            // 
            // txtDocumentNo
            // 
            txtDocumentNo.Font = new Font("Segoe UI", 9F);
            txtDocumentNo.Location = new Point(223, 32);
            txtDocumentNo.Margin = new Padding(6);
            txtDocumentNo.Name = "txtDocumentNo";
            txtDocumentNo.Size = new Size(275, 39);
            txtDocumentNo.TabIndex = 0;
            // 
            // chkReportHeader
            // 
            chkReportHeader.AutoSize = true;
            chkReportHeader.Checked = true;
            chkReportHeader.CheckState = CheckState.Checked;
            chkReportHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            chkReportHeader.ForeColor = Color.FromArgb(59, 130, 246);
            chkReportHeader.Location = new Point(37, 85);
            chkReportHeader.Margin = new Padding(6);
            chkReportHeader.Name = "chkReportHeader";
            chkReportHeader.Size = new Size(239, 41);
            chkReportHeader.TabIndex = 0;
            chkReportHeader.Text = "Report Header";
            chkReportHeader.UseVisualStyleBackColor = true;
            // 
            // ReportDetails
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(2590, 1564);
            Controls.Add(pnlMain);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(6);
            MaximizeBox = false;
            Name = "ReportDetails";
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