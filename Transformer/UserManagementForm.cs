using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;
using User = Transformer.Domain.Entities.User;

namespace Transformer
{
    public partial class UserManagementForm : MaterialSkin.Controls.MaterialForm
    {
        private readonly UserManagementService _userService;
        private readonly ILogger _logger;
        private User _currentUser;
        private bool _isEditMode = false;
        private readonly MasterDataService _masterDataService;
        // MaterialButton references created at runtime
        private MaterialSkin.Controls.MaterialButton _mbNew;
        private MaterialSkin.Controls.MaterialButton _mbEdit;
        private MaterialSkin.Controls.MaterialButton _mbSave;
        private MaterialSkin.Controls.MaterialButton _mbDelete;
        private MaterialSkin.Controls.MaterialButton _mbCancel;
        public UserManagementForm(UserManagementService userService, MasterDataService masterDataService, ILogger logger)
        {
            InitializeComponent();
            _userService = userService;
            _logger = logger;
            _masterDataService = masterDataService;
            SetupMaterialDesign();
            SetupForm();
        }

        private void SetupMaterialDesign()
        {
            var mgr = MaterialSkin.MaterialSkinManager.Instance;
            mgr.AddFormToManage(this);
            mgr.Theme = MaterialSkin.MaterialSkinManager.Themes.LIGHT;
            mgr.ColorScheme = new MaterialSkin.ColorScheme(
                MaterialSkin.Primary.Green600, MaterialSkin.Primary.Green700,
                MaterialSkin.Primary.Green200, MaterialSkin.Accent.Green200,
                MaterialSkin.TextShade.WHITE);

            // Title bar buttons (same pattern as NewTransformerForm)
            int btnW = 90, btnH = 30, btnY0 = 27, gap = 6;

            Button MakeTitleBtn(string text, Color back) => new Button
            {
                Text                    = text,
                Size                    = new Size(btnW, btnH),
                BackColor               = back,
                ForeColor               = Color.White,
                FlatStyle               = FlatStyle.Flat,
                Font                    = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor                  = Cursors.Hand,
                Anchor                  = AnchorStyles.Top | AnchorStyles.Right,
                UseVisualStyleBackColor = false,
                FlatAppearance          = { BorderSize = 0, MouseOverBackColor = Color.Transparent }
            };

            var hClose = MakeTitleBtn("✖ Close", Color.FromArgb(244, 67, 54));
            hClose.Click += (s, e) => Close();

            void LayoutTitleBtns()
            {
                int x = this.ClientSize.Width - 100 - gap;
                x -= hClose.Width;
                hClose.Location = new Point(x, btnY0);
            }

            this.Controls.Add(hClose);
            this.Resize += (s, e) => LayoutTitleBtns();
            LayoutTitleBtns();

            // Font (same as NewTransformerForm)
            SetFontRecursive(pnlMain, 10F);
        }

        private static void SetFontRecursive(Control parent, float size)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is MaterialSkin.Controls.MaterialButton ||
                    c is MaterialSkin.Controls.MaterialLabel  ||
                    c is MaterialSkin.Controls.MaterialTextBox)
                    continue;
                var savedSize = c.Size;
                c.Font = new Font(c.Font.FontFamily, size, c.Font.Style);
                c.Size = savedSize;
                if (c.HasChildren) SetFontRecursive(c, size);
            }
        }

        private void SetupForm()
        {
            this.Load += UserManagementForm_Load;
            btnNew.Click += BtnNew_Click;
            btnEdit.Click += BtnEdit_Click;
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnCancel.Click += BtnCancel_Click;
            dgvUsers.SelectionChanged += DgvUsers_SelectionChanged;

            SetButtonStates(false);
        }

        private async void UserManagementForm_Load(object sender, EventArgs e)
        {
            await LoadUsersAsync();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            // Set white background on all inputs (same as NewTransformerForm)
            SetInputBackColorRecursive(this);
            // Replace plain bottom buttons with MaterialButtons
            ReplacePanelButtonsWithMaterial();
        }

        private static void SetInputBackColorRecursive(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox || c is ComboBox || c is RichTextBox)
                    c.BackColor = Color.White;
                if (c.HasChildren) SetInputBackColorRecursive(c);
            }
        }

        private void ReplacePanelButtonsWithMaterial()
        {
            pnlButtons.Controls.Clear();

            int btnW = 120, btnH = 44, gap = 12;

            MaterialSkin.Controls.MaterialButton MakeMBtn(string text) =>
                new MaterialSkin.Controls.MaterialButton
                {
                    Text           = text,
                    Size           = new Size(btnW, btnH),
                    HighEmphasis   = true,
                    Type           = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained,
                    UseAccentColor = false,
                    MouseState     = MaterialSkin.MouseState.HOVER,
                    Anchor         = AnchorStyles.None
                };

            var mbNew    = MakeMBtn("New");
            var mbEdit   = MakeMBtn("Edit");
            var mbSave   = MakeMBtn("Save");
            var mbDelete = MakeMBtn("Delete");
            var mbCancel = MakeMBtn("Cancel");

            mbNew.Click    += BtnNew_Click;
            mbEdit.Click   += BtnEdit_Click;
            mbSave.Click   += BtnSave_Click;
            mbDelete.Click += BtnDelete_Click;
            mbCancel.Click += BtnCancel_Click;

            var buttons = new[] { mbNew, mbEdit, mbSave, mbDelete, mbCancel };
            pnlButtons.Controls.AddRange(buttons);

            void LayoutButtons()
            {
                int totalWidth = buttons.Length * btnW + (buttons.Length - 1) * gap;
                int startX     = (pnlButtons.Width - totalWidth) / 2;
                int y          = (pnlButtons.Height - btnH) / 2;
                int x          = startX;
                foreach (var b in buttons)
                {
                    b.Location = new Point(x, y);
                    x += btnW + gap;
                }
            }

            pnlButtons.Resize += (s, e) => LayoutButtons();
            LayoutButtons();

            _mbNew    = mbNew;
            _mbEdit   = mbEdit;
            _mbSave   = mbSave;
            _mbDelete = mbDelete;
            _mbCancel = mbCancel;

            SetButtonStates(false);
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();
                dgvUsers.DataSource = users.ToList();

                var userNames = users.Select(x => new Dropdown
                {
                    Id = x.Id,
                    Value = x.Username
                }).ToList();

                if (userNames != null && userNames.Any())
                {
                    cmbexistingUser.DataSource = userNames;
                    cmbexistingUser.DisplayMember = "Value";
                    cmbexistingUser.ValueMember = "Id";
                }
                BindComboBox<Dropdown>(cmbRole,
                   (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("Role"),
                   "Value", "Id");
                BindComboBox<Dropdown>(cmbSecurityQuestions,
                  (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("Security"),
                  "Value", "Id");


                // Configure DataGridView columns
                if (dgvUsers.Columns.Count > 0)
                {
                    dgvUsers.Columns["Id"].Visible = false;
                    dgvUsers.Columns["PasswordHash"].Visible = false;
                    dgvUsers.Columns["ConfirmPassword"].Visible = false;
                    dgvUsers.Columns["SecurityAnswer"].Visible = false;
                    dgvUsers.Columns["CreatedDate"].HeaderText = "Created";
                    dgvUsers.Columns["ModifiedDate"].HeaderText = "Modified";
                    dgvUsers.Columns["Username"].HeaderText = "Username";
                    dgvUsers.Columns["FullName"].HeaderText = "Full Name";
                    dgvUsers.Columns["Email"].HeaderText = "Email";
                    dgvUsers.Columns["Role"].HeaderText = "Role";
                    dgvUsers.Columns["Designation"].HeaderText = "Designation";
                    dgvUsers.Columns["PhoneNumber"].HeaderText = "Phone";
                    dgvUsers.Columns["Gender"].HeaderText = "Gender";
                    dgvUsers.Columns["IsActive"].HeaderText = "Active";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("UserManagementForm: Error loading users", ex);
            }
        }

        private void BtnNew_Click(object sender, EventArgs e)
        {
            _isEditMode = false;
            _currentUser = new User();
            ClearForm();
            SetButtonStates(true);
            txtUsername.Focus();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                _isEditMode = true;
                var selectedUser = (User)dgvUsers.SelectedRows[0].DataBoundItem;
                _currentUser = selectedUser;
                PopulateForm(selectedUser);
                SetButtonStates(true);
                txtUsername.Focus();
            }
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                _currentUser.Username         = txtUsername.Text.Trim();
                _currentUser.FullName         = txtFullName.Text.Trim();
                _currentUser.Email            = txtEmail.Text.Trim();
                _currentUser.Role             = cmbRole.Text;
                _currentUser.Designation      = txtDesignation.Text.Trim();
                _currentUser.PhoneNumber      = txtPhoneNumber.Text.Trim();
                _currentUser.Gender           = rdbMale.Checked ? "Male" : "Female";
                _currentUser.SecurityQuestion = cmbSecurityQuestions.Text;
                _currentUser.SecurityAnswer   = txtSecurityAnswer.Text.Trim();
                _currentUser.IsActive         = chkIsActive.Checked;
                _currentUser.ModifiedDate     = DateTime.Now;

                if (_isEditMode)
                {
                    if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                    {
                        // Password changed — hash before saving
                        string hashed = _userService.HashPassword(txtPassword.Text.Trim());
                        _currentUser.PasswordHash    = hashed;
                        _currentUser.ConfirmPassword = hashed;
                    }
                    // else: keep existing PasswordHash loaded from PopulateForm

                    await _userService.UpdateUserAsync(_currentUser);
                    MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // New user — pass plain text; CreateUserAsync hashes it
                    _currentUser.PasswordHash    = txtPassword.Text.Trim();
                    _currentUser.ConfirmPassword = _currentUser.PasswordHash;
                    _currentUser.CreatedDate     = DateTime.Now;
                    await _userService.CreateUserAsync(_currentUser);
                    MessageBox.Show("User created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                await LoadUsersAsync();
                ClearForm();
                SetButtonStates(false);
            }
            catch (Exception ex)
            {
                _logger.LogError("UserManagementForm: Error saving user", ex);
            }
        }

        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                var selectedUser = (User)dgvUsers.SelectedRows[0].DataBoundItem;

                var result = MessageBox.Show($"Are you sure you want to delete user '{selectedUser.Username}'?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        await _userService.DeleteUserAsync(selectedUser.Id);
                        MessageBox.Show("User deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadUsersAsync();
                        ClearForm();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError("UserManagementForm: Error deleting user", ex);
                    }
                }
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
            SetButtonStates(false);
        }

        private void DgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = dgvUsers.SelectedRows.Count > 0;
            btnEdit.Enabled   = hasSelection;
            btnDelete.Enabled = hasSelection;
            if (_mbEdit   != null) _mbEdit.Enabled   = hasSelection;
            if (_mbDelete != null) _mbDelete.Enabled = hasSelection;
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Username is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            if (!_isEditMode && string.Equals(txtUsername.Text.Trim(), "admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Username 'admin' is reserved and cannot be used. Please choose a different username.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Full Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            if (!_isEditMode && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Password is required for new users.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtPassword.Text) && txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Password and Confirm Password do not match.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPassword.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbRole.Text))
            {
                MessageBox.Show("Role is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRole.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void ClearForm()
        {
            txtUsername.Clear();
            txtFullName.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            txtDesignation.Clear();
            txtPhoneNumber.Clear();
            txtSecurityAnswer.Clear();
            cmbRole.SelectedIndex = -1;
            rdbMale.Checked = false;
            rdbFemale.Checked = false;
            cmbSecurityQuestions.SelectedIndex = -1;
            chkIsActive.Checked = true;

            if (!_isEditMode)
            {
                _currentUser = new User
                {
                    CreatedDate = DateTime.Now,
                    IsActive = true
                };
            }
        }

        private void PopulateForm(User user)
        {
            txtUsername.Text = user.Username ?? "";
            txtFullName.Text = user.FullName ?? "";
            txtEmail.Text = user.Email ?? "";
            txtDesignation.Text = user.Designation ?? "";
            txtPhoneNumber.Text = user.PhoneNumber ?? "";
            txtSecurityAnswer.Text = user.SecurityAnswer ?? "";
            var roleItems = cmbRole.DataSource as List<Dropdown>;
            var roleMatch = roleItems?.FirstOrDefault(r => string.Equals(r.Value, user.Role, StringComparison.OrdinalIgnoreCase));
            if (roleMatch != null) cmbRole.SelectedValue = roleMatch.Id;
            else cmbRole.SelectedIndex = -1;
            rdbMale.Checked = user.Gender == "Male";
            rdbFemale.Checked = user.Gender == "Female";
            cmbSecurityQuestions.Text = user.SecurityQuestion ?? "";
            chkIsActive.Checked = user.IsActive;
            txtPassword.Clear();
            txtConfirmPassword.Clear();

            _currentUser = new User
            {
                Id = user.Id,
                Username = user.Username,
                PasswordHash = user.PasswordHash,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                Designation = user.Designation,
                PhoneNumber = user.PhoneNumber,
                Gender = user.Gender,
                SecurityQuestion = user.SecurityQuestion,
                SecurityAnswer = user.SecurityAnswer,
                IsActive = user.IsActive,
                CreatedDate = user.CreatedDate,
                ModifiedDate = user.ModifiedDate
            };
        }

        private void SetButtonStates(bool isEditing)
        {
            btnNew.Enabled    = !isEditing;
            btnEdit.Enabled   = !isEditing && dgvUsers.SelectedRows.Count > 0;
            btnSave.Enabled   = isEditing;
            btnCancel.Enabled = isEditing;
            btnDelete.Enabled = !isEditing && dgvUsers.SelectedRows.Count > 0;

            // Also update MaterialButtons if they exist
            if (_mbNew    != null) _mbNew.Enabled    = !isEditing;
            if (_mbEdit   != null) _mbEdit.Enabled   = !isEditing && dgvUsers.SelectedRows.Count > 0;
            if (_mbSave   != null) _mbSave.Enabled   = isEditing;
            if (_mbCancel != null) _mbCancel.Enabled = isEditing;
            if (_mbDelete != null) _mbDelete.Enabled = !isEditing && dgvUsers.SelectedRows.Count > 0;

            txtUsername.Enabled        = isEditing;
            txtFullName.Enabled        = isEditing;
            txtEmail.Enabled           = isEditing;
            txtPassword.Enabled        = isEditing;
            cmbRole.Enabled            = isEditing;
            chkIsActive.Enabled        = isEditing;
            txtDesignation.Enabled     = isEditing;
            txtPhoneNumber.Enabled     = isEditing;
            txtSecurityAnswer.Enabled  = isEditing;
            rdbMale.Enabled            = isEditing;
            rdbFemale.Enabled          = isEditing;
            cmbSecurityQuestions.Enabled = isEditing;
            txtConfirmPassword.Clear();
        }
        public static void BindComboBox<T>(ComboBox comboBox, IList<T> data, string displayMember, string valueMember)
        {
            //if (addDefaultItem)
            //{
            if (data != null && data.Any())
            {
                var list = data.ToList();

                //var defaultItem = Activator.CreateInstance<T>();

                ////typeof(T).GetProperty(displayMember)?.SetValue(defaultItem, defaultText);
                //typeof(T).GetProperty(valueMember)?.SetValue(defaultItem, 0);

                //list.Insert(0, defaultItem);
                comboBox.DataSource = list;
                //}
                //else
                //{
                //    comboBox.DataSource = data;
                //}

                comboBox.DisplayMember = displayMember;
                comboBox.ValueMember = valueMember;
                if (comboBox.Items.Count > 1)
                    comboBox.SelectedIndex = 1;
                else
                    comboBox.SelectedIndex = 0;
            }
        }
    }
}