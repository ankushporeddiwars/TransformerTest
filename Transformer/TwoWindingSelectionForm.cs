using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace Transformer
{
    public partial class TwoWindingSelectionForm : MaterialForm
    {
        public bool BackClicked { get; private set; } = false;
        public string SelectedSupply { get; private set; } = string.Empty;
        public string SelectedShortCircuit { get; private set; } = string.Empty;

        private readonly List<(string supply, string shortCircuit)> _combinations;

        public TwoWindingSelectionForm(List<(string supply, string shortCircuit)> combinations)
        {
            InitializeComponent();
            _combinations = combinations;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Text = "Select Winding Combination";

            LstCombinations.Items.Clear();
            foreach (var (supply, shortCircuit) in _combinations)
                LstCombinations.Items.Add($"{supply} / {shortCircuit}");

            if (LstCombinations.Items.Count > 0)
                LstCombinations.SelectedIndex = 0;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (LstCombinations.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a combination.");
                return;
            }

            var selected = _combinations[LstCombinations.SelectedIndex];
            SelectedSupply = selected.supply;
            SelectedShortCircuit = selected.shortCircuit;
            BackClicked = false;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            BackClicked = true;
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
