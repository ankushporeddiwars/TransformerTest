using Transformer.Applications.DTOs;
using Transformer.Applications.Services;

namespace Transformer
{
    public partial class LogIn : Form
    {
        private readonly AuthService _auth;
        public LogIn(AuthService authService)
        {
            InitializeComponent();
            _auth = authService;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //var result = await _auth.LoginAsync(new LoginRequestDto
            //{
            //    Username = txtUsername.Text,
            //    Password = txtPassword.Text
            //});

            //if (result)
            //    MessageBox.Show("Login Successful!");
            //else
            //    MessageBox.Show("Invalid Username or Password");
        }
    }
}
