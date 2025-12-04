using System;
using System.Data;
using System.Windows.Forms;

namespace Transformer
{
    public partial class NewTransformerForm : Form
    {
        public NewTransformerForm()
        {
            InitializeComponent();
            InitializeDataGrid();
            SetDefaultValues();
        }

        private void InitializeDataGrid()
        {
            // Setup Winding Resistance DataGridView
            dgvWindingResistance.Columns.Clear();
            dgvWindingResistance.Columns.Add("Winding", "Winding");
            dgvWindingResistance.Columns.Add("Connection", "Connection");
            dgvWindingResistance.Columns.Add("Value", "Value");
            dgvWindingResistance.Columns.Add("Unit", "Unit");
            dgvWindingResistance.Columns.Add("Tolerance", "Tolerance (%)");

            // Add sample rows
            dgvWindingResistance.Rows.Add("HV", "1U-1V", "", "Ω", "");
            dgvWindingResistance.Rows.Add("HV", "1V-1W", "", "Ω", "");
            dgvWindingResistance.Rows.Add("HV", "1W-1U", "", "Ω", "");
            dgvWindingResistance.Rows.Add("LV", "2U-2V", "", "mΩ", "");
            dgvWindingResistance.Rows.Add("LV", "2V-2W", "", "mΩ", "");
            dgvWindingResistance.Rows.Add("LV", "2W-2U", "", "mΩ", "");

            dgvWindingResistance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void SetDefaultValues()
        {
            // Set default values for dropdowns
            cmbTransformerType.SelectedIndex = 0;
            cmbFrequency.SelectedIndex = 0;
            cmbPhase.SelectedIndex = 1;
            cmbWinding.SelectedIndex = 0;
            cmbCondition.SelectedIndex = 0;

            // Set default date
            dtpPODate.Value = DateTime.Now;
            dtpTestDate.Value = DateTime.Now;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Implement save functionality
            MessageBox.Show("Transformer data saved successfully!", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            // Move to next tab or form
            if (tabControl.SelectedIndex < tabControl.TabCount - 1)
            {
                tabControl.SelectedIndex++;
            }
        }

        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Handle transformer type change
        }

        private void cmbTransformerType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Update related fields based on transformer type
            string selectedType = cmbTransformerType.SelectedItem?.ToString();

            switch (selectedType)
            {
                case "Distribution":
                    cmbRefStandard.SelectedIndex = 0;
                    break;
                case "Power":
                    cmbRefStandard.SelectedIndex = 1;
                    break;
                case "Auto":
                    cmbRefStandard.SelectedIndex = 2;
                    break;
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}