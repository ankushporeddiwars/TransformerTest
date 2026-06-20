using System.Drawing.Drawing2D;
using Transformer.Infrastructure.Services;

namespace Transformer
{
    public class DatabaseBackupForm : Form
    {
        private readonly DatabaseBackupService _backupService;

        // ── Backup controls ──────────────────────────────────────────────────
        private TextBox  _txtBackupPath   = null!;
        private Button   _btnBrowseBackup = null!;
        private Button   _btnBackup       = null!;
        private Label    _lblBackupStatus = null!;

        // ── Restore controls ─────────────────────────────────────────────────
        private TextBox  _txtRestorePath   = null!;
        private Button   _btnBrowseRestore = null!;
        private Button   _btnRestore       = null!;
        private Label    _lblRestoreStatus = null!;

        private ProgressBar _progress = null!;
        private CancellationTokenSource? _cts;

        public DatabaseBackupForm(DatabaseBackupService backupService)
        {
            _backupService = backupService;
            BuildUI();
        }

        // ── UI construction ──────────────────────────────────────────────────
        private void BuildUI()
        {
            Text            = "Database Backup & Restore";
            Size            = new Size(620, 540);
            StartPosition   = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            BackColor       = Color.FromArgb(245, 247, 250);
            Font            = new Font("Segoe UI", 9.5F);

            // ── Header bar ──────────────────────────────────────────────────
            var header = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 56,
                BackColor = Color.FromArgb(15, 23, 42)
            };
            var lblTitle = new Label
            {
                Text      = "🗄  Database Backup & Restore",
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 13F, FontStyle.Bold),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(16, 0, 0, 0)
            };
            header.Controls.Add(lblTitle);

            // ── Main content panel ───────────────────────────────────────────
            var content = new Panel
            {
                Dock    = DockStyle.Fill,
                Padding = new Padding(20)
            };

            // ── BACKUP section ───────────────────────────────────────────────
            var grpBackup = CreateCard("💾  Backup Database", Color.FromArgb(37, 99, 235));
            grpBackup.Location = new Point(20, 20);
            grpBackup.Size     = new Size(560, 160);

            var lblBackupPath = Label("Backup file destination:", 16, 44);
            _txtBackupPath    = Textbox(16, 66, 400);
            _btnBrowseBackup  = SmallButton("Browse…", 428, 65, Color.FromArgb(71, 85, 105));
            _btnBackup        = ActionButton("▶  Create Backup", 16, 108, Color.FromArgb(37, 99, 235));
            _lblBackupStatus  = StatusLabel(180, 114);

            _btnBrowseBackup.Click += (s, e) =>
            {
                using var dlg = new SaveFileDialog
                {
                    Title            = "Save Backup File",
                    Filter           = "SQL Server Backup (*.bak)|*.bak|All files (*.*)|*.*",
                    FileName         = $"TransformerDB_{DateTime.Now:yyyyMMdd_HHmmss}.bak",
                    DefaultExt       = "bak"
                };
                if (dlg.ShowDialog() == DialogResult.OK)
                    _txtBackupPath.Text = dlg.FileName;
            };

            _btnBackup.Click += BtnBackup_Click;

            grpBackup.Controls.AddRange(new Control[]
                { lblBackupPath, _txtBackupPath, _btnBrowseBackup, _btnBackup, _lblBackupStatus });

            // ── RESTORE section ──────────────────────────────────────────────
            var grpRestore = CreateCard("🔄  Restore Database", Color.FromArgb(220, 38, 38));
            grpRestore.Location = new Point(20, 200);
            grpRestore.Size     = new Size(560, 190);

            var lblWarn = new Label
            {
                Text      = "⚠  Warning: Restoring will overwrite all current data. " +
                            "Ensure no other users are connected before proceeding.",
                ForeColor = Color.FromArgb(180, 40, 40),
                Font      = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Location  = new Point(16, 44),
                Size      = new Size(528, 34),
                TextAlign = ContentAlignment.MiddleLeft
            };
            var lblRestorePath = Label("Backup file to restore from:", 16, 82);
            _txtRestorePath    = Textbox(16, 104, 400);
            _btnBrowseRestore  = SmallButton("Browse…", 428, 103, Color.FromArgb(71, 85, 105));
            _btnRestore        = ActionButton("▶  Restore Database", 16, 146, Color.FromArgb(220, 38, 38));
            _lblRestoreStatus  = StatusLabel(210, 152);

            _btnBrowseRestore.Click += (s, e) =>
            {
                using var dlg = new OpenFileDialog
                {
                    Title  = "Select Backup File",
                    Filter = "SQL Server Backup (*.bak)|*.bak|All files (*.*)|*.*"
                };
                if (dlg.ShowDialog() == DialogResult.OK)
                    _txtRestorePath.Text = dlg.FileName;
            };

            _btnRestore.Click += BtnRestore_Click;

            grpRestore.Controls.AddRange(new Control[]
                { lblWarn, lblRestorePath, _txtRestorePath, _btnBrowseRestore, _btnRestore, _lblRestoreStatus });

            // ── Progress bar ─────────────────────────────────────────────────
            _progress = new ProgressBar
            {
                Location = new Point(20, 410),
                Size     = new Size(560, 12),
                Style    = ProgressBarStyle.Marquee,
                Visible  = false
            };

            content.Controls.AddRange(new Control[] { grpBackup, grpRestore, _progress });

            Controls.Add(content);
            Controls.Add(header);
        }

        // ── Event handlers ───────────────────────────────────────────────────
        private async void BtnBackup_Click(object sender, EventArgs e)
        {
            string path = _txtBackupPath.Text.Trim();
            if (string.IsNullOrEmpty(path))
            {
                SetStatus(_lblBackupStatus, "Please select a destination file.", Color.OrangeRed);
                return;
            }

            SetBusy(true);
            _cts = new CancellationTokenSource();

            var progress = new Progress<string>(msg => SetStatus(_lblBackupStatus, msg, Color.FromArgb(37, 99, 235)));

            try
            {
                await _backupService.BackupAsync(path, progress, _cts.Token);
                SetStatus(_lblBackupStatus, $"✔  Backup saved to: {Path.GetFileName(path)}", Color.Green);
            }
            catch (OperationCanceledException)
            {
                SetStatus(_lblBackupStatus, "Backup cancelled.", Color.OrangeRed);
            }
            catch (Exception ex)
            {
                SetStatus(_lblBackupStatus, $"✖  Error: {ex.Message}", Color.Red);
                MessageBox.Show(ex.Message, "Backup Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void BtnRestore_Click(object sender, EventArgs e)
        {
            string path = _txtRestorePath.Text.Trim();
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                SetStatus(_lblRestoreStatus, "Please select a valid backup file.", Color.OrangeRed);
                return;
            }

            var confirm = MessageBox.Show(
                "This will OVERWRITE the current database with the selected backup.\n\n" +
                "All unsaved data will be lost. The application must be restarted after restore.\n\n" +
                "Are you sure you want to continue?",
                "Confirm Restore",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirm != DialogResult.Yes) return;

            SetBusy(true);
            _cts = new CancellationTokenSource();

            var progress = new Progress<string>(msg => SetStatus(_lblRestoreStatus, msg, Color.FromArgb(180, 40, 40)));

            try
            {
                await _backupService.RestoreAsync(path, progress, _cts.Token);
                SetStatus(_lblRestoreStatus, "✔  Restore complete. Please restart the application.", Color.Green);
                MessageBox.Show(
                    "Database restored successfully.\nPlease restart the application for changes to take effect.",
                    "Restore Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (OperationCanceledException)
            {
                SetStatus(_lblRestoreStatus, "Restore cancelled.", Color.OrangeRed);
            }
            catch (Exception ex)
            {
                SetStatus(_lblRestoreStatus, $"✖  Error: {ex.Message}", Color.Red);
                MessageBox.Show(ex.Message, "Restore Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _cts?.Cancel();
            base.OnFormClosed(e);
        }

        // ── Helpers ──────────────────────────────────────────────────────────
        private void SetBusy(bool busy)
        {
            if (InvokeRequired) { Invoke(() => SetBusy(busy)); return; }
            _btnBackup.Enabled        = !busy;
            _btnRestore.Enabled       = !busy;
            _btnBrowseBackup.Enabled  = !busy;
            _btnBrowseRestore.Enabled = !busy;
            _progress.Visible         = busy;
        }

        private void SetStatus(Label lbl, string msg, Color color)
        {
            if (InvokeRequired) { Invoke(() => SetStatus(lbl, msg, color)); return; }
            lbl.Text      = msg;
            lbl.ForeColor = color;
        }

        private static Panel CreateCard(string title, Color accent)
        {
            var panel = new Panel { BackColor = Color.White };
            panel.Paint += (s, e) =>
            {
                var g    = e.Graphics;
                var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
                g.DrawRectangle(pen, rect);
                using var bar = new SolidBrush(accent);
                g.FillRectangle(bar, 0, 0, 4, panel.Height);
            };

            var hdr = new Label
            {
                Text      = title,
                Font      = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = accent,
                Location  = new Point(16, 12),
                Size      = new Size(500, 24),
                BackColor = Color.Transparent
            };
            panel.Controls.Add(hdr);
            return panel;
        }

        private static Label Label(string text, int x, int y) => new()
        {
            Text      = text,
            Location  = new Point(x, y),
            Size      = new Size(300, 18),
            ForeColor = Color.FromArgb(55, 65, 81),
            Font      = new Font("Segoe UI", 8.5F),
            BackColor = Color.Transparent
        };

        private static TextBox Textbox(int x, int y, int width) => new()
        {
            Location    = new Point(x, y),
            Size        = new Size(width, 26),
            Font        = new Font("Segoe UI", 9.5F),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor   = Color.FromArgb(248, 250, 252)
        };

        private static Button SmallButton(string text, int x, int y, Color bg)
        {
            var btn = new Button
            {
                Text      = text,
                Location  = new Point(x, y),
                Size      = new Size(116, 26),
                FlatStyle = FlatStyle.Flat,
                BackColor = bg,
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 8.5F),
                Cursor    = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private static Button ActionButton(string text, int x, int y, Color bg)
        {
            var btn = new Button
            {
                Text      = text,
                Location  = new Point(x, y),
                Size      = new Size(150, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = bg,
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private static Label StatusLabel(int x, int y) => new()
        {
            Location  = new Point(x, y),
            Size      = new Size(360, 18),
            ForeColor = Color.Gray,
            Font      = new Font("Segoe UI", 8.5F),
            BackColor = Color.Transparent,
            AutoSize  = false
        };
    }
}
