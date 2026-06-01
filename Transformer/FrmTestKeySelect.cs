namespace Transformer
{
    internal class FrmTestKeySelect : Form
    {
        public string SelectedKey   { get; private set; } = string.Empty;
        public string SelectedPhase { get; private set; } = string.Empty;

        private readonly ListBox  _lstKey;
        private readonly ComboBox _cmbPhase;
        private readonly Label    _lblPhase;

        public FrmTestKeySelect(IReadOnlyList<string> keys, IReadOnlyList<string>? phases = null)
        {
            bool showKey   = keys   != null && keys.Count   > 1;
            bool showPhase = phases != null && phases.Count > 1;

            Text            = "Select Options";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition   = FormStartPosition.CenterParent;
            MaximizeBox     = false;
            MinimizeBox     = false;
            Font            = new Font("Segoe UI", 10F);

            // Layout constants
            const int margin  = 12;
            const int btnH    = 30;
            const int spacing = 10;

            int keyBlockH   = showKey   ? 20 + 4 + 130 + spacing : 0;   // label + gap + listbox + bottom-spacing
            int phaseBlockH = showPhase ? 20 + 4 + 28  + spacing : 0;   // label + gap + combo   + bottom-spacing
            int btnY        = margin + keyBlockH + phaseBlockH;
            int formH       = btnY + btnH + margin + 40;                 // +40 for title bar chrome
            Size            = new Size(340, formH);

            // ── Keys ListBox ──────────────────────────────────────────────────
            int keyTop = margin;

            var lblKey = new Label
            {
                Text     = "Multiple test keys found. Select one:",
                AutoSize = false,
                Location = new Point(margin, keyTop),
                Size     = new Size(300, 20),
                Visible  = showKey,
            };

            _lstKey = new ListBox
            {
                Location = new Point(margin, keyTop + 24),
                Size     = new Size(300, 130),
                Font     = new Font("Segoe UI", 10F),
                Visible  = showKey,
            };
            if (keys != null)
            {
                foreach (var k in keys) _lstKey.Items.Add(k);
                if (_lstKey.Items.Count > 0) _lstKey.SelectedIndex = 0;
            }
            _lstKey.DoubleClick += (s, e) => Confirm();

            // ── Phase ComboBox ────────────────────────────────────────────────
            int phaseTop = margin + keyBlockH;

            _lblPhase = new Label
            {
                Text     = "Select Phase:",
                AutoSize = false,
                Location = new Point(margin, phaseTop),
                Size     = new Size(300, 20),
                Visible  = showPhase,
            };

            _cmbPhase = new ComboBox
            {
                Location      = new Point(margin, phaseTop + 24),
                Size          = new Size(300, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = new Font("Segoe UI", 10F),
                Visible       = showPhase,
            };
            if (phases != null)
            {
                foreach (var p in phases) _cmbPhase.Items.Add(p);
                if (_cmbPhase.Items.Count > 0) _cmbPhase.SelectedIndex = 0;

                // Auto-select single phase even when hidden
                if (phases.Count == 1) SelectedPhase = phases[0];
            }

            // ── Buttons ───────────────────────────────────────────────────────
            var btnOk = new Button
            {
                Text      = "✔  OK",
                Location  = new Point(148, btnY),
                Size      = new Size(80, btnH),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(67, 160, 71),
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 9F, FontStyle.Bold),
            };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += (s, e) => Confirm();

            var btnCancel = new Button
            {
                Text         = "✖  Cancel",
                Location     = new Point(240, btnY),
                Size         = new Size(80, btnH),
                FlatStyle    = FlatStyle.Flat,
                BackColor    = Color.FromArgb(158, 158, 158),
                ForeColor    = Color.White,
                Font         = new Font("Segoe UI", 9F, FontStyle.Bold),
                DialogResult = DialogResult.Cancel,
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            Controls.AddRange(new Control[] { lblKey, _lstKey, _lblPhase, _cmbPhase, btnOk, btnCancel });
            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }

        private void Confirm()
        {
            if (_lstKey.Visible && _lstKey.SelectedItem == null) return;
            if (_lstKey.Visible)
                SelectedKey = _lstKey.SelectedItem!.ToString()!;
            if (_cmbPhase.Visible && _cmbPhase.SelectedItem != null)
                SelectedPhase = _cmbPhase.SelectedItem.ToString()!;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
