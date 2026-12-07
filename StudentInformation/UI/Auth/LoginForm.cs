using System;
using System.Windows.Forms;
using StudentInformation.Data.Repositories;
using StudentInformation.UI.Dashboard;

namespace StudentInformation.UI.Auth
{
    public partial class LoginForm : Form
    {
        private readonly AuthenticationRepository authenticationRepository = new AuthenticationRepository();

        public static LoginForm Instance { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            passwordTextBox.UseSystemPasswordChar = true;
            Instance = this;
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            if (authenticationRepository.ValidateCredentials(emailTextBox.Text, passwordTextBox.Text))
            {
                DashboardForm dashboard = new DashboardForm();
                dashboard.Show();
            }
            else
            {
                MessageBox.Show(
                    "Invalid email or password.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void showPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            passwordTextBox.UseSystemPasswordChar = !showPasswordCheckBox.Checked;
        }
    }
}
