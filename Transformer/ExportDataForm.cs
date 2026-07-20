using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Text.Json;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;
using Transformer.Infrastructure.Services;

namespace Transformer
{
    public class ExportDataForm : Form
    {
        private readonly IExportTemplateRepository _templateRepo;
        private readonly ExcelExportService _exportService;
        private readonly ILogger _logger;

        private ComboBox _cmbTemplates = null!;
        private Button _btnLoadTemplate = null!;
        private Button _btnDeleteTemplate = null!;
        private TextBox _txtTemplateName = null!;
        private Button _btnSaveTemplate = null!;

        private DateTimePicker _dtpFrom = null!;
        private DateTimePicker _dtpTo = null!;

        private CheckBox _chkSelectAll = null!;
        private TreeView _trvSelection = null!;
        private Label _lblStatus = null!;
        private Button _btnExport = null!;
        private Button _btnExportDtr = null!;
        private Button _btnClose = null!;

        private bool _suppressCheckEvents;

        public ExportDataForm(IExportTemplateRepository templateRepo, ExcelExportService exportService, ILogger logger)
        {
            _templateRepo = templateRepo;
            _exportService = exportService;
            _logger = logger;
            BuildUI();
            PopulateTree();
            Load += async (s, e) => await LoadTemplatesAsync();
        }

        // ── UI construction ──────────────────────────────────────────────────
        private void BuildUI()
        {
            Text = "Export to Excel";
            Size = new Size(860, 700);
            MinimumSize = new Size(700, 560);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9.5F);

            var header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.FromArgb(15, 23, 42) };
            header.Controls.Add(new Label
            {
                Text = "📤  Export to Excel",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0)
            });

            var bottomBar = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.FromArgb(245, 247, 250) };
            _btnClose     = SmallButton("Close",          0, 14, Color.FromArgb(71, 85, 105));
            _btnExportDtr = ActionButton("📋 DTR Format", 0, 12, Color.FromArgb(5, 150, 105));
            _btnExport    = ActionButton("▶  Export",     0, 12, Color.FromArgb(37, 99, 235));
            _lblStatus = new Label
            {
                Location = new Point(20, 20),
                Size = new Size(500, 20),
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8.5F),
                BackColor = Color.Transparent
            };
            bottomBar.Resize += (s, e) =>
            {
                _btnExport.Location    = new Point(bottomBar.Width - 130, 12);
                _btnExportDtr.Location = new Point(bottomBar.Width - 260, 12);
                _btnClose.Location     = new Point(bottomBar.Width - 380, 14);
            };
            bottomBar.Controls.AddRange(new Control[] { _lblStatus, _btnClose, _btnExportDtr, _btnExport });

            _btnClose.Click     += (s, e) => Close();
            _btnExportDtr.Click += BtnExportDtr_Click;
            _btnExport.Click    += BtnExport_Click;

            var filterCard = CreateCard("🗂  Selection & Date Range", Color.FromArgb(37, 99, 235));
            filterCard.Dock = DockStyle.Top;
            filterCard.Height = 166;

            var lblTemplate = Label("Template:", 16, 44);
            _cmbTemplates = new ComboBox
            {
                Location = new Point(100, 41),
                Size = new Size(260, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "Name",
                Font = new Font("Segoe UI", 9.5F)
            };
            _btnLoadTemplate = SmallButton("Load", 368, 40, Color.FromArgb(37, 99, 235));
            _btnDeleteTemplate = SmallButton("Delete", 480, 40, Color.FromArgb(220, 38, 38));

            var lblTemplateName = Label("Save current selection as:", 16, 78);
            _txtTemplateName = Textbox(16, 100, 260);
            _btnSaveTemplate = SmallButton("Save As Template", 290, 99, Color.FromArgb(5, 150, 105));

            var lblFrom = Label("From Date:", 460, 78);
            _dtpFrom = new DateTimePicker
            {
                Location = new Point(460, 100),
                Size = new Size(140, 26),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Now.AddMonths(-1)
            };
            var lblTo = Label("To Date:", 620, 78);
            _dtpTo = new DateTimePicker
            {
                Location = new Point(620, 100),
                Size = new Size(140, 26),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Now
            };

            _btnLoadTemplate.Click += BtnLoadTemplate_Click;
            _btnDeleteTemplate.Click += BtnDeleteTemplate_Click;
            _btnSaveTemplate.Click += BtnSaveTemplate_Click;

            filterCard.Controls.AddRange(new Control[]
            {
                lblTemplate, _cmbTemplates, _btnLoadTemplate, _btnDeleteTemplate,
                lblTemplateName, _txtTemplateName, _btnSaveTemplate,
                lblFrom, _dtpFrom, lblTo, _dtpTo
            });

            var treeCard = CreateCard("✅  Select Test Types & Columns", Color.FromArgb(5, 150, 105));
            treeCard.Dock = DockStyle.Fill;

            _chkSelectAll = new CheckBox
            {
                Text = "Select All",
                Location = new Point(16, 38),
                Size = new Size(120, 22),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            _chkSelectAll.CheckedChanged += ChkSelectAll_CheckedChanged;
            treeCard.Controls.Add(_chkSelectAll);

            _trvSelection = new TreeView
            {
                Location = new Point(16, 64),
                Size = new Size(780, 376),
                CheckBoxes = true,
                Font = new Font("Segoe UI", 9.5F),
                BorderStyle = BorderStyle.None
            };
            treeCard.Controls.Add(_trvSelection);
            treeCard.Resize += (s, e) =>
            {
                _trvSelection.Size = new Size(Math.Max(200, treeCard.Width - 32), Math.Max(100, treeCard.Height - 80));
            };
            _trvSelection.AfterCheck += TrvSelection_AfterCheck;

            var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 20, 20, 8) };
            content.Controls.Add(treeCard);
            content.Controls.Add(filterCard);

            Controls.Add(content);
            Controls.Add(bottomBar);
            Controls.Add(header);
        }

        private void PopulateTree()
        {
            _trvSelection.Nodes.Clear();
            foreach (var testType in ExportColumnCatalog.TestTypes)
            {
                var parent = new TreeNode(testType.DisplayName) { Tag = testType.Key };
                foreach (var column in testType.Columns)
                    parent.Nodes.Add(new TreeNode(column.DisplayLabel) { Tag = column.PropertyName });

                _trvSelection.Nodes.Add(parent);
            }
            _trvSelection.ExpandAll();
        }

        // ── Select-all propagation ───────────────────────────────────────────
        private void ChkSelectAll_CheckedChanged(object? sender, EventArgs e)
        {
            if (_suppressCheckEvents) return;

            _suppressCheckEvents = true;
            try
            {
                foreach (TreeNode parent in _trvSelection.Nodes)
                {
                    parent.Checked = _chkSelectAll.Checked;
                    foreach (TreeNode child in parent.Nodes)
                        child.Checked = _chkSelectAll.Checked;
                }
            }
            finally
            {
                _suppressCheckEvents = false;
            }
        }

        // ── Tree check propagation ───────────────────────────────────────────
        private void TrvSelection_AfterCheck(object? sender, TreeViewEventArgs e)
        {
            if (_suppressCheckEvents || e.Node == null) return;

            _suppressCheckEvents = true;
            try
            {
                if (e.Node.Nodes.Count > 0)
                {
                    foreach (TreeNode child in e.Node.Nodes)
                        child.Checked = e.Node.Checked;
                }
                else if (e.Node.Parent != null)
                {
                    var siblings = e.Node.Parent.Nodes.Cast<TreeNode>().ToList();
                    e.Node.Parent.Checked = siblings.All(n => n.Checked);
                }

                var allNodes = _trvSelection.Nodes.Cast<TreeNode>().ToList();
                _chkSelectAll.Checked = allNodes.Count > 0 && allNodes.All(n => n.Checked);
            }
            finally
            {
                _suppressCheckEvents = false;
            }
        }

        // ── Selection <-> tree helpers ───────────────────────────────────────
        private Dictionary<string, List<string>> BuildSelection()
        {
            var result = new Dictionary<string, List<string>>();
            foreach (TreeNode parent in _trvSelection.Nodes)
            {
                var cols = parent.Nodes.Cast<TreeNode>()
                    .Where(n => n.Checked)
                    .Select(n => (string)n.Tag!)
                    .ToList();
                if (cols.Count > 0)
                    result[(string)parent.Tag!] = cols;
            }
            return result;
        }

        private void ApplySelection(Dictionary<string, List<string>> selection)
        {
            foreach (TreeNode parent in _trvSelection.Nodes)
            {
                var key = (string)parent.Tag!;
                var cols = selection.TryGetValue(key, out var list) ? list : new List<string>();
                foreach (TreeNode child in parent.Nodes)
                    child.Checked = cols.Contains((string)child.Tag!);
            }
        }

        // ── Template handling ────────────────────────────────────────────────
        private List<ExportTemplate> _templates = new();

        private async Task LoadTemplatesAsync()
        {
            try
            {
                _templates = (await _templateRepo.GetAllAsync()).ToList();
                _cmbTemplates.DataSource = null;
                _cmbTemplates.DataSource = _templates;
                _cmbTemplates.DisplayMember = "Name";
            }
            catch (Exception ex)
            {
                _logger.LogError("ExportDataForm: failed to load templates", ex);
            }
        }

        private async void BtnSaveTemplate_Click(object? sender, EventArgs e)
        {
            string name = _txtTemplateName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Enter a name for the template.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selection = BuildSelection();
            if (selection.Count == 0)
            {
                MessageBox.Show("Check at least one column before saving a template.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string json = JsonSerializer.Serialize(selection);
                var existing = await _templateRepo.GetByNameAsync(name);
                if (existing != null)
                {
                    existing.SelectionJson = json;
                    await _templateRepo.UpdateAsync(existing);
                }
                else
                {
                    await _templateRepo.AddAsync(new ExportTemplate { Name = name, SelectionJson = json });
                }

                await LoadTemplatesAsync();
                SetStatus($"Template '{name}' saved.", Color.FromArgb(5, 150, 105));
            }
            catch (Exception ex)
            {
                _logger.LogError("ExportDataForm: failed to save template", ex);
                MessageBox.Show($"Could not save template: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLoadTemplate_Click(object? sender, EventArgs e)
        {
            if (_cmbTemplates.SelectedItem is not ExportTemplate template)
            {
                MessageBox.Show("Select a template to load.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var selection = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(template.SelectionJson)
                                ?? new Dictionary<string, List<string>>();
                ApplySelection(selection);
                _txtTemplateName.Text = template.Name;
                SetStatus($"Template '{template.Name}' loaded.", Color.FromArgb(37, 99, 235));
            }
            catch (Exception ex)
            {
                _logger.LogError("ExportDataForm: failed to load template", ex);
                MessageBox.Show($"Could not load template: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnDeleteTemplate_Click(object? sender, EventArgs e)
        {
            if (_cmbTemplates.SelectedItem is not ExportTemplate template)
            {
                MessageBox.Show("Select a template to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Delete template '{template.Name}'?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (confirm != DialogResult.Yes) return;

            try
            {
                await _templateRepo.DeleteAsync(template.Id);
                await LoadTemplatesAsync();
                SetStatus($"Template '{template.Name}' deleted.", Color.Gray);
            }
            catch (Exception ex)
            {
                _logger.LogError("ExportDataForm: failed to delete template", ex);
                MessageBox.Show($"Could not delete template: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Export ────────────────────────────────────────────────────────────

        private async void BtnExportDtr_Click(object? sender, EventArgs e)
        {
            var from = DateOnly.FromDateTime(_dtpFrom.Value.Date);
            var to   = DateOnly.FromDateTime(_dtpTo.Value.Date);
            if (from > to)
            {
                MessageBox.Show("From Date must not be later than To Date.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dlg = new SaveFileDialog
            {
                Title      = "Save DTR Register Excel",
                Filter     = "Excel Files (*.xlsx)|*.xlsx",
                FileName   = $"DTR_Register_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx",
                DefaultExt = "xlsx"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            SetBusy(true);
            try
            {
                int rows = await _exportService.ExportDtrFormatAsync(dlg.FileName, from, to);
                SetStatus($"DTR export: {rows} row(s) written to {Path.GetFileName(dlg.FileName)}.",
                          Color.FromArgb(5, 150, 105));

                var open = MessageBox.Show(
                    $"Exported {rows} row(s):\n{dlg.FileName}\n\nOpen the file now?",
                    "DTR Export Complete", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (open == DialogResult.Yes)
                    Process.Start(new ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                _logger.LogError("ExportDataForm: DTR export failed", ex);
                SetStatus("DTR export failed.", Color.Red);
                MessageBox.Show($"DTR export failed: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void BtnExport_Click(object? sender, EventArgs e)
        {
            var selection = BuildSelection();
            if (selection.Count == 0)
            {
                MessageBox.Show("Check at least one test type and column to export.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var from = DateOnly.FromDateTime(_dtpFrom.Value.Date);
            var to = DateOnly.FromDateTime(_dtpTo.Value.Date);
            if (from > to)
            {
                MessageBox.Show("From Date must not be later than To Date.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dlg = new SaveFileDialog
            {
                Title = "Save Exported Excel File",
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                FileName = $"Export_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx",
                DefaultExt = "xlsx"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            SetBusy(true);
            try
            {
                int rows = await _exportService.ExportAsync(dlg.FileName, from, to, selection);
                SetStatus($"Exported {rows} row(s) to {Path.GetFileName(dlg.FileName)}.", Color.FromArgb(5, 150, 105));

                var open = MessageBox.Show(
                    $"Exported {rows} row(s) to:\n{dlg.FileName}\n\nOpen the file now?",
                    "Export Complete", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (open == DialogResult.Yes)
                    Process.Start(new ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                _logger.LogError("ExportDataForm: export failed", ex);
                SetStatus("Export failed.", Color.Red);
                MessageBox.Show($"Export failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void SetBusy(bool busy)
        {
            _btnExport.Enabled = !busy;
            _btnLoadTemplate.Enabled = !busy;
            _btnSaveTemplate.Enabled = !busy;
            _btnDeleteTemplate.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }

        private void SetStatus(string message, Color color)
        {
            _lblStatus.Text = message;
            _lblStatus.ForeColor = color;
        }

        // ── Style helpers (mirrors DatabaseBackupForm) ───────────────────────
        private static Panel CreateCard(string title, Color accent)
        {
            var panel = new Panel { BackColor = Color.White };
            panel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
                g.DrawRectangle(pen, rect);
                using var bar = new SolidBrush(accent);
                g.FillRectangle(bar, 0, 0, 4, panel.Height);
            };

            panel.Controls.Add(new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = accent,
                Location = new Point(16, 12),
                Size = new Size(500, 24),
                BackColor = Color.Transparent
            });
            return panel;
        }

        private static Label Label(string text, int x, int y) => new()
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(160, 18),
            ForeColor = Color.FromArgb(55, 65, 81),
            Font = new Font("Segoe UI", 8.5F),
            BackColor = Color.Transparent
        };

        private static TextBox Textbox(int x, int y, int width) => new()
        {
            Location = new Point(x, y),
            Size = new Size(width, 26),
            Font = new Font("Segoe UI", 9.5F),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(248, 250, 252)
        };

        private static Button SmallButton(string text, int x, int y, Color bg)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(100, 26),
                FlatStyle = FlatStyle.Flat,
                BackColor = bg,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5F),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private static Button ActionButton(string text, int x, int y, Color bg)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(110, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = bg,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}
