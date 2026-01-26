using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;

namespace Transformer
{
    public partial class UserManagementForm : Form
    {
        private readonly UserManagementService _userService;
        private User _currentUser;
        private bool _isEditMode = false;

        public UserManagementForm(UserManagementService userService)
        {
            InitializeComponent();
            _userService = userService;
            SetupForm();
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
                
                // Configure DataGridView columns
                if (dgvUsers.Columns.Count > 0)
                {
                    dgvUsers.Columns["Id"].Visible = false;
                    dgvUsers.Columns["PasswordHash"].Visible = false;
                    dgvUsers.Columns["CreatedDate"].HeaderText = "Created";
                    dgvUsers.Columns["ModifiedDate"].HeaderText = "Modified";
                    dgvUsers.Columns["Username"].HeaderText = "Username";
                    dgvUsers.Columns["FullName"].HeaderText = "Full Name";
                    dgvUsers.Columns["Email"].HeaderText = "Email";
                    dgvUsers.Columns["Role"].HeaderText = "Role";
                    dgvUsers.Columns["IsActive"].HeaderText = "Active";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                _currentUser.FullName = txtFullName.Text.Trim();
                _currentUser.Email = txtEmail.Text.Trim();
                _currentUser.Role = cmbRole.Text;
                _currentUser.IsActive = chkIsActive.Checked;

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
                    await _userService.CreateUserAsync(_currentUser);
                    MessageBox.Show("User created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                await LoadUsersAsync();
                ClearForm();
                SetButtonStates(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                        MessageBox.Show($"Error deleting user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            if (string.IsNullOrWhiteSpace(cmbRole.Text))
            {
                MessageBox.Show("Role is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRole.Focus();
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            txtUsername.Clear();
            txtFullName.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = -1;
            chkIsActive.Checked = true;
        }

        private void PopulateForm(User user)
        {
            txtUsername.Text = user.Username;
            txtFullName.Text = user.FullName;
            txtEmail.Text = user.Email;
            cmbRole.Text = user.Role;
            chkIsActive.Checked = user.IsActive;
            txtPassword.Clear(); // Don't show password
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
        }
    }
}