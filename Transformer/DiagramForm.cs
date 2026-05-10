using System;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace Transformer
{
    public partial class DiagramForm : MaterialForm
    {
        private readonly string _testKey;

        public DiagramForm(string testKey)
        {
            InitializeComponent();
            _testKey = testKey;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Text = $"Wiring Diagram — {_testKey}";
            LblTestKey.Text = _testKey;
            // TODO: load diagram image for this test key from resources or database
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
