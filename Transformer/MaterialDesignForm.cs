using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace Transformer
{
    public partial class MaterialDesignForm : MaterialForm
    {
        public MaterialDesignForm()
        {
            InitializeComponent();
            SetupMaterialDesign();
        }

        private void SetupMaterialDesign()
        {
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Green600, Primary.Green700,
                Primary.Green200, Accent.Green200,
                TextShade.WHITE
            );
        }

        private void InitializeComponent()
        {
            tabControl = new MaterialTabControl();
            tabEmployees = new TabPage();
            tabAnalytics = new TabPage();
            tabSchedule = new TabPage();
            tabDataInput = new TabPage();
            txtFirstName = new MaterialTextBox();
            txtLastName = new MaterialTextBox();
            chkMale = new MaterialCheckbox();
            chkFemale = new MaterialCheckbox();
            dtpBirthDate = new DateTimePicker();
            cmbDesiredJob = new MaterialComboBox();
            trackSalary = new TrackBar();
            lblSalary = new MaterialLabel();
            numLowerValue = new NumericUpDown();
            numUpperValue = new NumericUpDown();
            lblLower = new MaterialLabel();
            lblUpper = new MaterialLabel();
            btnSubmit = new MaterialButton();
            btnClear = new MaterialButton();
            tabControl.SuspendLayout();
            tabDataInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackSalary).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numLowerValue).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numUpperValue).BeginInit();
            SuspendLayout();
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabEmployees);
            tabControl.Controls.Add(tabAnalytics);
            tabControl.Controls.Add(tabSchedule);
            tabControl.Controls.Add(tabDataInput);
            tabControl.Depth = 0;
            tabControl.Dock = DockStyle.Fill;
            tabControl.Location = new Point(3, 64);
            tabControl.MouseState = MouseState.HOVER;
            tabControl.Multiline = true;
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 3;
            tabControl.Size = new Size(794, 533);
            tabControl.TabIndex = 0;
            // 
            // tabEmployees
            // 
            tabEmployees.Location = new Point(8, 46);
            tabEmployees.Name = "tabEmployees";
            tabEmployees.Size = new Size(778, 479);
            tabEmployees.TabIndex = 0;
            tabEmployees.Text = "Employees";
            tabEmployees.UseVisualStyleBackColor = true;
            // 
            // tabAnalytics
            // 
            tabAnalytics.Location = new Point(8, 46);
            tabAnalytics.Name = "tabAnalytics";
            tabAnalytics.Size = new Size(778, 479);
            tabAnalytics.TabIndex = 1;
            tabAnalytics.Text = "Analytics";
            tabAnalytics.UseVisualStyleBackColor = true;
            // 
            // tabSchedule
            // 
            tabSchedule.Location = new Point(8, 46);
            tabSchedule.Name = "tabSchedule";
            tabSchedule.Size = new Size(778, 479);
            tabSchedule.TabIndex = 2;
            tabSchedule.Text = "Schedule";
            tabSchedule.UseVisualStyleBackColor = true;
            // 
            // tabDataInput
            // 
            tabDataInput.Controls.Add(txtFirstName);
            tabDataInput.Controls.Add(txtLastName);
            tabDataInput.Controls.Add(chkMale);
            tabDataInput.Controls.Add(chkFemale);
            tabDataInput.Controls.Add(dtpBirthDate);
            tabDataInput.Controls.Add(cmbDesiredJob);
            tabDataInput.Controls.Add(trackSalary);
            tabDataInput.Controls.Add(lblSalary);
            tabDataInput.Controls.Add(numLowerValue);
            tabDataInput.Controls.Add(numUpperValue);
            tabDataInput.Controls.Add(lblLower);
            tabDataInput.Controls.Add(lblUpper);
            tabDataInput.Controls.Add(btnSubmit);
            tabDataInput.Controls.Add(btnClear);
            tabDataInput.Location = new Point(8, 46);
            tabDataInput.Name = "tabDataInput";
            tabDataInput.Size = new Size(778, 479);
            tabDataInput.TabIndex = 3;
            tabDataInput.Text = "Data Input";
            tabDataInput.UseVisualStyleBackColor = true;
            // 
            // txtFirstName
            // 
            txtFirstName.AnimateReadOnly = false;
            txtFirstName.BorderStyle = BorderStyle.None;
            txtFirstName.Depth = 0;
            txtFirstName.Font = new Font("Roboto", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtFirstName.Hint = "First Name";
            txtFirstName.LeadingIcon = null;
            txtFirstName.Location = new Point(30, 30);
            txtFirstName.MaxLength = 50;
            txtFirstName.MouseState = MouseState.OUT;
            txtFirstName.Multiline = false;
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(200, 50);
            txtFirstName.TabIndex = 0;
            txtFirstName.Text = "";
            txtFirstName.TrailingIcon = null;
            // 
            // txtLastName
            // 
            txtLastName.AnimateReadOnly = false;
            txtLastName.BorderStyle = BorderStyle.None;
            txtLastName.Depth = 0;
            txtLastName.Font = new Font("Roboto", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtLastName.Hint = "Last Name";
            txtLastName.LeadingIcon = null;
            txtLastName.Location = new Point(250, 30);
            txtLastName.MaxLength = 50;
            txtLastName.MouseState = MouseState.OUT;
            txtLastName.Multiline = false;
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(200, 50);
            txtLastName.TabIndex = 1;
            txtLastName.Text = "";
            txtLastName.TrailingIcon = null;
            // 
            // chkMale
            // 
            chkMale.Depth = 0;
            chkMale.Location = new Point(30, 100);
            chkMale.Margin = new Padding(0);
            chkMale.MouseLocation = new Point(-1, -1);
            chkMale.MouseState = MouseState.HOVER;
            chkMale.Name = "chkMale";
            chkMale.ReadOnly = false;
            chkMale.Ripple = true;
            chkMale.Size = new Size(100, 30);
            chkMale.TabIndex = 2;
            chkMale.Text = "Male";
            // 
            // chkFemale
            // 
            chkFemale.Depth = 0;
            chkFemale.Location = new Point(150, 100);
            chkFemale.Margin = new Padding(0);
            chkFemale.MouseLocation = new Point(-1, -1);
            chkFemale.MouseState = MouseState.HOVER;
            chkFemale.Name = "chkFemale";
            chkFemale.ReadOnly = false;
            chkFemale.Ripple = true;
            chkFemale.Size = new Size(100, 30);
            chkFemale.TabIndex = 3;
            chkFemale.Text = "Female";
            // 
            // dtpBirthDate
            // 
            dtpBirthDate.Format = DateTimePickerFormat.Short;
            dtpBirthDate.Location = new Point(30, 150);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(200, 39);
            dtpBirthDate.TabIndex = 4;
            // 
            // cmbDesiredJob
            // 
            cmbDesiredJob.AutoResize = false;
            cmbDesiredJob.BackColor = Color.FromArgb(255, 255, 255);
            cmbDesiredJob.Depth = 0;
            cmbDesiredJob.DrawMode = DrawMode.OwnerDrawVariable;
            cmbDesiredJob.DropDownHeight = 174;
            cmbDesiredJob.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDesiredJob.DropDownWidth = 121;
            cmbDesiredJob.Font = new Font("Roboto Medium", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cmbDesiredJob.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cmbDesiredJob.Hint = "Desired Job";
            cmbDesiredJob.IntegralHeight = false;
            cmbDesiredJob.ItemHeight = 43;
            cmbDesiredJob.Items.AddRange(new object[] { "Developer", "Designer", "Manager", "Analyst" });
            cmbDesiredJob.Location = new Point(250, 150);
            cmbDesiredJob.MaxDropDownItems = 4;
            cmbDesiredJob.MouseState = MouseState.OUT;
            cmbDesiredJob.Name = "cmbDesiredJob";
            cmbDesiredJob.Size = new Size(200, 49);
            cmbDesiredJob.StartIndex = 0;
            cmbDesiredJob.TabIndex = 5;
            // 
            // trackSalary
            // 
            trackSalary.Location = new Point(30, 250);
            trackSalary.Maximum = 5000;
            trackSalary.Minimum = 500;
            trackSalary.Name = "trackSalary";
            trackSalary.Size = new Size(300, 90);
            trackSalary.TabIndex = 6;
            trackSalary.TickFrequency = 500;
            trackSalary.Value = 2750;
            trackSalary.ValueChanged += TrackSalary_ValueChanged;
            // 
            // lblSalary
            // 
            lblSalary.Depth = 0;
            lblSalary.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblSalary.Location = new Point(30, 220);
            lblSalary.MouseState = MouseState.HOVER;
            lblSalary.Name = "lblSalary";
            lblSalary.Size = new Size(200, 20);
            lblSalary.TabIndex = 7;
            lblSalary.Text = "Desired Salary: 500 - 5000";
            // 
            // numLowerValue
            // 
            numLowerValue.Location = new Point(30, 350);
            numLowerValue.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numLowerValue.Name = "numLowerValue";
            numLowerValue.Size = new Size(100, 39);
            numLowerValue.TabIndex = 8;
            // 
            // numUpperValue
            // 
            numUpperValue.Location = new Point(150, 350);
            numUpperValue.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numUpperValue.Name = "numUpperValue";
            numUpperValue.Size = new Size(100, 39);
            numUpperValue.TabIndex = 9;
            // 
            // lblLower
            // 
            lblLower.Depth = 0;
            lblLower.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblLower.Location = new Point(30, 320);
            lblLower.MouseState = MouseState.HOVER;
            lblLower.Name = "lblLower";
            lblLower.Size = new Size(100, 20);
            lblLower.TabIndex = 10;
            lblLower.Text = "Lower Value";
            // 
            // lblUpper
            // 
            lblUpper.Depth = 0;
            lblUpper.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblUpper.Location = new Point(150, 320);
            lblUpper.MouseState = MouseState.HOVER;
            lblUpper.Name = "lblUpper";
            lblUpper.Size = new Size(100, 20);
            lblUpper.TabIndex = 11;
            lblUpper.Text = "Upper Value";
            // 
            // btnSubmit
            // 
            btnSubmit.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSubmit.Density = MaterialButton.MaterialButtonDensity.Default;
            btnSubmit.Depth = 0;
            btnSubmit.HighEmphasis = true;
            btnSubmit.Icon = null;
            btnSubmit.Location = new Point(30, 400);
            btnSubmit.Margin = new Padding(4, 6, 4, 6);
            btnSubmit.MouseState = MouseState.HOVER;
            btnSubmit.Name = "btnSubmit";
            btnSubmit.NoAccentTextColor = Color.Empty;
            btnSubmit.Size = new Size(75, 36);
            btnSubmit.TabIndex = 12;
            btnSubmit.Text = "SUBMIT";
            btnSubmit.Type = MaterialButton.MaterialButtonType.Contained;
            btnSubmit.UseAccentColor = false;
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += BtnSubmit_Click;
            // 
            // btnClear
            // 
            btnClear.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnClear.Density = MaterialButton.MaterialButtonDensity.Default;
            btnClear.Depth = 0;
            btnClear.HighEmphasis = true;
            btnClear.Icon = null;
            btnClear.Location = new Point(150, 400);
            btnClear.Margin = new Padding(4, 6, 4, 6);
            btnClear.MouseState = MouseState.HOVER;
            btnClear.Name = "btnClear";
            btnClear.NoAccentTextColor = Color.Empty;
            btnClear.Size = new Size(66, 36);
            btnClear.TabIndex = 13;
            btnClear.Text = "CLEAR";
            btnClear.Type = MaterialButton.MaterialButtonType.Outlined;
            btnClear.UseAccentColor = false;
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += BtnClear_Click;
            // 
            // MaterialDesignForm
            // 
            ClientSize = new Size(800, 600);
            Controls.Add(tabControl);
            Name = "MaterialDesignForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Material Theme Designer";
            tabControl.ResumeLayout(false);
            tabDataInput.ResumeLayout(false);
            tabDataInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackSalary).EndInit();
            ((System.ComponentModel.ISupportInitialize)numLowerValue).EndInit();
            ((System.ComponentModel.ISupportInitialize)numUpperValue).EndInit();
            ResumeLayout(false);
        }

        private void TrackSalary_ValueChanged(object sender, EventArgs e)
        {
            lblSalary.Text = $"Desired Salary: {trackSalary.Value}";
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Data submitted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtFirstName.Text = "";
            txtLastName.Text = "";
            chkMale.Checked = false;
            chkFemale.Checked = false;
            dtpBirthDate.Value = DateTime.Now;
            cmbDesiredJob.SelectedIndex = -1;
            trackSalary.Value = 2750;
            numLowerValue.Value = 0;
            numUpperValue.Value = 0;
        }

        private MaterialTabControl tabControl;
        private TabPage tabEmployees;
        private TabPage tabAnalytics;
        private TabPage tabSchedule;
        private TabPage tabDataInput;
        private MaterialTextBox txtFirstName;
        private MaterialTextBox txtLastName;
        private MaterialCheckbox chkMale;
        private MaterialCheckbox chkFemale;
        private DateTimePicker dtpBirthDate;
        private MaterialComboBox cmbDesiredJob;
        private TrackBar trackSalary;
        private NumericUpDown numLowerValue;
        private NumericUpDown numUpperValue;
        private MaterialButton btnSubmit;
        private MaterialButton btnClear;
        private MaterialLabel lblSalary;
        private MaterialLabel lblLower;
        private MaterialLabel lblUpper;
    }
}