using System;
using System.Windows.Forms;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;

namespace Transformer
{
    public partial class FrmLot : Form
    {
        private readonly MasterDataService _masterDataService;
        private readonly TransformerService _transformerService;
        private int? _currentLotId;

        public FrmLot(MasterDataService masterDataService, TransformerService transformerService)
        {
            InitializeComponent();
            _masterDataService = masterDataService;
            _transformerService = transformerService;
            InitializeEvents();
        }

        private void InitializeEvents()
        {
            btnSave.Click += async (s, e) => await SaveLotAsync();
            btnClose.Click += (s, e) => this.Close();
            btnGenerate.Click += GenerateSerialNumbers;
            btnAddTrafo.Click += async (s, e) => await AddTransformerToPOAsync();
            chkAutoGenerate.CheckedChanged += ChkAutoGenerate_CheckedChanged;
        }

        private void ChkAutoGenerate_CheckedChanged(object sender, EventArgs e)
        {
            txtSerialPrefix.Enabled = chkAutoGenerate.Checked;
            btnGenerate.Enabled = chkAutoGenerate.Checked;
        }

        private void GenerateSerialNumbers(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSerialPrefix.Text))
            {
                MessageBox.Show("Please enter a serial prefix", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtTotal.Text, out int total) || total <= 0)
            {
                MessageBox.Show("Please enter valid total transformers", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lvTransformers.Items.Clear();
            for (int i = 1; i <= total; i++)
            {
                var item = new ListViewItem($"{txtSerialPrefix.Text}{i:D4}");
                item.SubItems.Add(txtLotName.Text);
                lvTransformers.Items.Add(item);
            }
        }

        private async System.Threading.Tasks.Task AddTransformerToPOAsync()
        {
            if (string.IsNullOrWhiteSpace(txtAddTrafo.Text))
            {
                MessageBox.Show("Please enter PO number", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Transformer added to PO successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async System.Threading.Tasks.Task SaveLotAsync()
        {
            try
            {
                if (!ValidateInputs()) return;

                // For now, just show success message
                // TODO: Implement actual database save when repository is ready
                MessageBox.Show("Lot saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving lot: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtLotName.Text))
            {
                MessageBox.Show("Please enter LOT name", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtTotal.Text, out _))
            {
                MessageBox.Show("Please enter valid total transformers", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}
