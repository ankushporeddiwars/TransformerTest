using System;
using System.Drawing;
using System.Windows.Forms;

namespace Transformer
{
    partial class TransformerTestingForm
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
            lblManufacturer = new Label();
            cmbManufacturer = new ComboBox();
            lblLotNo = new Label();
            cmbLotNo = new ComboBox();
            btnGenerateLot = new Button();
            btnEditTransformer = new Button();
            btnPrint = new Button();
            btnClose = new Button();
            pnlNavigation = new Panel();
            btnWindingResistance = new Button();
            btnVoltageRatio = new Button();
            btnInsulationResistance = new Button();
            btnNoLoadLoss = new Button();
            btnLoadLoss = new Button();
            btnIOVTest = new Button();
            btnHVTest = new Button();
            splitContainer = new SplitContainer();
            btnToggleSplitter = new Button();
            pnlLeft = new Panel();
            pnlLeftSlider = new Panel();
            btnRightSlider = new Button();
            pnlRight = new Panel();
            pnlRightSlider = new Panel();
            pnlHeader.SuspendLayout();
            pnlNavigation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(76, 175, 80);
            pnlHeader.Controls.Add(lblManufacturer);
            pnlHeader.Controls.Add(cmbManufacturer);
            pnlHeader.Controls.Add(lblLotNo);
            pnlHeader.Controls.Add(cmbLotNo);
            pnlHeader.Controls.Add(btnGenerateLot);
            pnlHeader.Controls.Add(btnEditTransformer);
            pnlHeader.Controls.Add(btnPrint);
            pnlHeader.Controls.Add(btnClose);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(5);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1950, 128);
            pnlHeader.TabIndex = 0;
            // 
            // lblManufacturer
            // 
            lblManufacturer.AutoSize = true;
            lblManufacturer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblManufacturer.ForeColor = Color.White;
            lblManufacturer.Location = new Point(32, 24);
            lblManufacturer.Margin = new Padding(5, 0, 5, 0);
            lblManufacturer.Name = "lblManufacturer";
            lblManufacturer.Size = new Size(192, 37);
            lblManufacturer.TabIndex = 0;
            lblManufacturer.Text = "Manufacturer";
            // 
            // cmbManufacturer
            // 
            cmbManufacturer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbManufacturer.Font = new Font("Segoe UI", 9F);
            cmbManufacturer.Location = new Point(32, 72);
            cmbManufacturer.Margin = new Padding(5);
            cmbManufacturer.Name = "cmbManufacturer";
            cmbManufacturer.Size = new Size(322, 40);
            cmbManufacturer.TabIndex = 1;
            // 
            // lblLotNo
            // 
            lblLotNo.AutoSize = true;
            lblLotNo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLotNo.ForeColor = Color.White;
            lblLotNo.Location = new Point(406, 24);
            lblLotNo.Margin = new Padding(5, 0, 5, 0);
            lblLotNo.Name = "lblLotNo";
            lblLotNo.Size = new Size(104, 37);
            lblLotNo.TabIndex = 2;
            lblLotNo.Text = "Lot No";
            // 
            // cmbLotNo
            // 
            cmbLotNo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLotNo.Font = new Font("Segoe UI", 9F);
            cmbLotNo.Items.AddRange(new object[] { "1", "2", "3", "4", "5" });
            cmbLotNo.Location = new Point(406, 72);
            cmbLotNo.Margin = new Padding(5);
            cmbLotNo.Name = "cmbLotNo";
            cmbLotNo.Size = new Size(241, 40);
            cmbLotNo.TabIndex = 3;
            cmbLotNo.SelectedIndexChanged += cmbLotNo_SelectedIndexChanged;
            // 
            // btnGenerateLot
            // 
            btnGenerateLot.BackColor = Color.FromArgb(244, 67, 54);
            btnGenerateLot.FlatStyle = FlatStyle.Flat;
            btnGenerateLot.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGenerateLot.ForeColor = Color.White;
            btnGenerateLot.Location = new Point(1138, 40);
            btnGenerateLot.Margin = new Padding(5);
            btnGenerateLot.Name = "btnGenerateLot";
            btnGenerateLot.Size = new Size(195, 56);
            btnGenerateLot.TabIndex = 4;
            btnGenerateLot.Text = "Generate Lot";
            btnGenerateLot.UseVisualStyleBackColor = false;
            // 
            // btnEditTransformer
            // 
            btnEditTransformer.BackColor = Color.FromArgb(244, 67, 54);
            btnEditTransformer.FlatStyle = FlatStyle.Flat;
            btnEditTransformer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditTransformer.ForeColor = Color.White;
            btnEditTransformer.Location = new Point(1349, 40);
            btnEditTransformer.Margin = new Padding(5);
            btnEditTransformer.Name = "btnEditTransformer";
            btnEditTransformer.Size = new Size(195, 56);
            btnEditTransformer.TabIndex = 5;
            btnEditTransformer.Text = "Edit Transformer";
            btnEditTransformer.UseVisualStyleBackColor = false;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.FromArgb(244, 67, 54);
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(1560, 40);
            btnPrint.Margin = new Padding(5);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(130, 56);
            btnPrint.TabIndex = 6;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(244, 67, 54);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(1706, 40);
            btnClose.Margin = new Padding(5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(130, 56);
            btnClose.TabIndex = 7;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // pnlNavigation
            // 
            pnlNavigation.BackColor = Color.FromArgb(248, 250, 252);
            pnlNavigation.Controls.Add(btnWindingResistance);
            pnlNavigation.Controls.Add(btnVoltageRatio);
            pnlNavigation.Controls.Add(btnInsulationResistance);
            pnlNavigation.Controls.Add(btnNoLoadLoss);
            pnlNavigation.Controls.Add(btnLoadLoss);
            pnlNavigation.Controls.Add(btnIOVTest);
            pnlNavigation.Controls.Add(btnHVTest);
            pnlNavigation.Dock = DockStyle.Top;
            pnlNavigation.Location = new Point(0, 128);
            pnlNavigation.Margin = new Padding(5);
            pnlNavigation.Name = "pnlNavigation";
            pnlNavigation.Size = new Size(1950, 96);
            pnlNavigation.TabIndex = 1;
            // 
            // btnWindingResistance
            // 
            btnWindingResistance.BackColor = Color.FromArgb(33, 150, 243);
            btnWindingResistance.FlatStyle = FlatStyle.Flat;
            btnWindingResistance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnWindingResistance.ForeColor = Color.White;
            btnWindingResistance.Location = new Point(16, 16);
            btnWindingResistance.Margin = new Padding(5);
            btnWindingResistance.Name = "btnWindingResistance";
            btnWindingResistance.Size = new Size(244, 64);
            btnWindingResistance.TabIndex = 0;
            btnWindingResistance.Text = "Winding Resistance";
            btnWindingResistance.UseVisualStyleBackColor = false;
            // 
            // btnVoltageRatio
            // 
            btnVoltageRatio.BackColor = Color.FromArgb(33, 150, 243);
            btnVoltageRatio.FlatStyle = FlatStyle.Flat;
            btnVoltageRatio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVoltageRatio.ForeColor = Color.White;
            btnVoltageRatio.Location = new Point(276, 16);
            btnVoltageRatio.Margin = new Padding(5);
            btnVoltageRatio.Name = "btnVoltageRatio";
            btnVoltageRatio.Size = new Size(244, 64);
            btnVoltageRatio.TabIndex = 1;
            btnVoltageRatio.Text = "Voltage Ratio";
            btnVoltageRatio.UseVisualStyleBackColor = false;
            // 
            // btnInsulationResistance
            // 
            btnInsulationResistance.BackColor = Color.FromArgb(33, 150, 243);
            btnInsulationResistance.FlatStyle = FlatStyle.Flat;
            btnInsulationResistance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnInsulationResistance.ForeColor = Color.White;
            btnInsulationResistance.Location = new Point(536, 16);
            btnInsulationResistance.Margin = new Padding(5);
            btnInsulationResistance.Name = "btnInsulationResistance";
            btnInsulationResistance.Size = new Size(244, 64);
            btnInsulationResistance.TabIndex = 2;
            btnInsulationResistance.Text = "Insulation Resistance";
            btnInsulationResistance.UseVisualStyleBackColor = false;
            // 
            // btnNoLoadLoss
            // 
            btnNoLoadLoss.BackColor = Color.FromArgb(33, 150, 243);
            btnNoLoadLoss.FlatStyle = FlatStyle.Flat;
            btnNoLoadLoss.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNoLoadLoss.ForeColor = Color.White;
            btnNoLoadLoss.Location = new Point(796, 16);
            btnNoLoadLoss.Margin = new Padding(5);
            btnNoLoadLoss.Name = "btnNoLoadLoss";
            btnNoLoadLoss.Size = new Size(244, 64);
            btnNoLoadLoss.TabIndex = 3;
            btnNoLoadLoss.Text = "No Load Loss";
            btnNoLoadLoss.UseVisualStyleBackColor = false;
            // 
            // btnLoadLoss
            // 
            btnLoadLoss.BackColor = Color.FromArgb(33, 150, 243);
            btnLoadLoss.FlatStyle = FlatStyle.Flat;
            btnLoadLoss.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLoadLoss.ForeColor = Color.White;
            btnLoadLoss.Location = new Point(1056, 16);
            btnLoadLoss.Margin = new Padding(5);
            btnLoadLoss.Name = "btnLoadLoss";
            btnLoadLoss.Size = new Size(244, 64);
            btnLoadLoss.TabIndex = 4;
            btnLoadLoss.Text = "Load Loss";
            btnLoadLoss.UseVisualStyleBackColor = false;
            // 
            // btnIOVTest
            // 
            btnIOVTest.BackColor = Color.FromArgb(33, 150, 243);
            btnIOVTest.FlatStyle = FlatStyle.Flat;
            btnIOVTest.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnIOVTest.ForeColor = Color.White;
            btnIOVTest.Location = new Point(1316, 16);
            btnIOVTest.Margin = new Padding(5);
            btnIOVTest.Name = "btnIOVTest";
            btnIOVTest.Size = new Size(244, 64);
            btnIOVTest.TabIndex = 5;
            btnIOVTest.Text = "IOV Test";
            btnIOVTest.UseVisualStyleBackColor = false;
            // 
            // btnHVTest
            // 
            btnHVTest.BackColor = Color.FromArgb(33, 150, 243);
            btnHVTest.FlatStyle = FlatStyle.Flat;
            btnHVTest.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHVTest.ForeColor = Color.White;
            btnHVTest.Location = new Point(1576, 16);
            btnHVTest.Margin = new Padding(5);
            btnHVTest.Name = "btnHVTest";
            btnHVTest.Size = new Size(244, 64);
            btnHVTest.TabIndex = 6;
            btnHVTest.Text = "HV Test";
            btnHVTest.UseVisualStyleBackColor = false;
            // 
            // splitContainer
            // 
            splitContainer.BackColor = Color.FromArgb(224, 224, 224);
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Location = new Point(0, 224);
            splitContainer.Margin = new Padding(5);
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(btnToggleSplitter);
            splitContainer.Panel1.Controls.Add(pnlLeft);
            splitContainer.Panel1.Controls.Add(pnlLeftSlider);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(btnRightSlider);
            splitContainer.Panel2.Controls.Add(pnlRight);
            splitContainer.Panel2.Controls.Add(pnlRightSlider);
            splitContainer.Size = new Size(1950, 896);
            splitContainer.SplitterDistance = 975;
            splitContainer.SplitterWidth = 13;
            splitContainer.TabIndex = 2;
            // 
            // btnToggleSplitter
            // 
            btnToggleSplitter.BackColor = Color.FromArgb(76, 175, 80);
            btnToggleSplitter.Cursor = Cursors.Hand;
            btnToggleSplitter.FlatAppearance.BorderSize = 0;
            btnToggleSplitter.FlatStyle = FlatStyle.Flat;
            btnToggleSplitter.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnToggleSplitter.ForeColor = Color.White;
            btnToggleSplitter.Location = new Point(200, 400);
            btnToggleSplitter.Margin = new Padding(5);
            btnToggleSplitter.Name = "btnToggleSplitter";
            btnToggleSplitter.Size = new Size(50, 100);
            btnToggleSplitter.TabIndex = 2;
            btnToggleSplitter.Text = "◀";
            btnToggleSplitter.UseVisualStyleBackColor = false;
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(250, 248, 240);
            pnlLeft.BorderStyle = BorderStyle.FixedSingle;
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Location = new Point(200, 0);
            pnlLeft.Margin = new Padding(5);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(16);
            pnlLeft.Size = new Size(775, 896);
            pnlLeft.TabIndex = 0;
            // 
            // pnlLeftSlider
            // 
            pnlLeftSlider.BackColor = Color.FromArgb(240, 240, 240);
            pnlLeftSlider.BorderStyle = BorderStyle.FixedSingle;
            pnlLeftSlider.Dock = DockStyle.Left;
            pnlLeftSlider.Location = new Point(0, 0);
            pnlLeftSlider.Name = "pnlLeftSlider";
            pnlLeftSlider.Size = new Size(200, 896);
            pnlLeftSlider.TabIndex = 1;
            // 
            // btnRightSlider
            // 
            btnRightSlider.BackColor = Color.FromArgb(76, 175, 80);
            btnRightSlider.Cursor = Cursors.Hand;
            btnRightSlider.FlatAppearance.BorderSize = 0;
            btnRightSlider.FlatStyle = FlatStyle.Flat;
            btnRightSlider.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnRightSlider.ForeColor = Color.White;
            btnRightSlider.Location = new Point(200, 400);
            btnRightSlider.Margin = new Padding(5);
            btnRightSlider.Name = "btnRightSlider";
            btnRightSlider.Size = new Size(50, 100);
            btnRightSlider.TabIndex = 0;
            btnRightSlider.Text = "◀";
            btnRightSlider.UseVisualStyleBackColor = false;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.FromArgb(250, 248, 240);
            pnlRight.BorderStyle = BorderStyle.FixedSingle;
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(200, 0);
            pnlRight.Margin = new Padding(5);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(16);
            pnlRight.Size = new Size(762, 896);
            pnlRight.TabIndex = 0;
            // 
            // pnlRightSlider
            // 
            pnlRightSlider.BackColor = Color.FromArgb(240, 240, 240);
            pnlRightSlider.BorderStyle = BorderStyle.FixedSingle;
            pnlRightSlider.Dock = DockStyle.Left;
            pnlRightSlider.Location = new Point(0, 0);
            pnlRightSlider.Name = "pnlRightSlider";
            pnlRightSlider.Size = new Size(200, 896);
            pnlRightSlider.TabIndex = 1;
            // 
            // TransformerTestingForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1950, 1120);
            Controls.Add(splitContainer);
            Controls.Add(pnlNavigation);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(5);
            Name = "TransformerTestingForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Transformer Testing Management System";
            WindowState = FormWindowState.Maximized;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlNavigation.ResumeLayout(false);
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Label lblManufacturer;
        private ComboBox cmbManufacturer;
        private Label lblLotNo;
        private ComboBox cmbLotNo;
        private Button btnGenerateLot;
        private Button btnEditTransformer;
        private Button btnPrint;
        private Button btnClose;
        private Panel pnlNavigation;
        private Button btnWindingResistance;
        private Button btnVoltageRatio;
        private Button btnInsulationResistance;
        private Button btnNoLoadLoss;
        private Button btnLoadLoss;
        private Button btnIOVTest;
        private Button btnHVTest;
        private SplitContainer splitContainer;
        private Panel pnlLeftSlider;
        private Button btnToggleSplitter;
        private Panel pnlLeft;
        private Panel pnlRightSlider;
        private Button btnRightSlider;
        private Panel pnlRight;
    }
}
