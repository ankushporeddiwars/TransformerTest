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
            SetDefaultValues();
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

        private void grpDesignValue_Enter(object sender, EventArgs e)
        {

        }
    }
}