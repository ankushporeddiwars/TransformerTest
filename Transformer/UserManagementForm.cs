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
        public UserManagementForm(UserManagementService userService, MasterDataService masterDataService, ILogger logger)
        {
            InitializeComponent();
            MaterialSkin.MaterialSkinManager.Instance.AddFormToManage(this);
            _userService = userService;
            _logger = logger;
            SetupForm();
            _masterDataService = masterDataService;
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
                _currentUser.Username = txtUsername.Text.Trim();
                _currentUser.PasswordHash = txtPassword.Text.Trim();
                _currentUser.ConfirmPassword = _currentUser.PasswordHash;
                _currentUser.FullName = txtFullName.Text.Trim();
                _currentUser.Email = txtEmail.Text.Trim();
                _currentUser.Role = cmbRole.Text;
                _currentUser.Designation = txtDesignation.Text.Trim();
                _currentUser.PhoneNumber = txtPhoneNumber.Text.Trim();
                _currentUser.Gender = rdbMale.Checked ? "Male" : "Female";
                _currentUser.SecurityQuestion = cmbSecurityQuestions.Text;
                _currentUser.SecurityAnswer = txtSecurityAnswer.Text.Trim();
                _currentUser.IsActive = chkIsActive.Checked;
                _currentUser.ModifiedDate = DateTime.Now;

                if (!_isEditMode || !string.IsNullOrEmpty(txtPassword.Text))
                {
                    _currentUser.PasswordHash = txtPassword.Text;
                }

                if (_isEditMode)
                {
                    await _userService.UpdateUserAsync(_currentUser);
                    MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _currentUser.CreatedDate = DateTime.Now;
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
            btnEdit.Enabled = dgvUsers.SelectedRows.Count > 0;
            btnDelete.Enabled = dgvUsers.SelectedRows.Count > 0;
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Username is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            if (!_isEditMode && txtPassword.Text != txtConfirmPassword.Text)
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
            cmbRole.Text = user.Role ?? "";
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
            btnNew.Enabled = !isEditing;
            btnEdit.Enabled = !isEditing && dgvUsers.SelectedRows.Count > 0;
            btnSave.Enabled = isEditing;
            btnCancel.Enabled = isEditing;
            btnDelete.Enabled = !isEditing && dgvUsers.SelectedRows.Count > 0;

            // Enable/disable form controls
            txtUsername.Enabled = isEditing;
            txtFullName.Enabled = isEditing;
            txtEmail.Enabled = isEditing;
            txtPassword.Enabled = isEditing;
            cmbRole.Enabled = isEditing;
            chkIsActive.Enabled = isEditing;
            txtDesignation.Enabled = isEditing;
            txtPhoneNumber.Enabled = isEditing;
            txtSecurityAnswer.Enabled = isEditing;
            cmbRole.Enabled = isEditing;
            rdbMale.Enabled = isEditing;
            rdbFemale.Enabled = isEditing;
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