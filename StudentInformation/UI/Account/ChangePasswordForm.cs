using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;
using StudentInformation.Data;
using StudentInformation.Data.Repositories;
using StudentInformation.UI.Theme;

namespace StudentInformation.UI.Account
{
    public partial class ChangePasswordForm : Form
    {
        private readonly UserRepository userRepository = new UserRepository();
        private readonly string accountEmail;
        private readonly int userId;

        public ChangePasswordForm()
            : this("admin")
        {
        }

        public ChangePasswordForm(string accountEmail)
        {
            InitializeComponent();

            this.accountEmail = accountEmail;

            if (AppSession.Current != null)
            {
                userId = AppSession.Current.UserId;
                this.accountEmail = AppSession.Current.Username;
            }

            subtitleLabel.Text = "Signed in as " + this.accountEmail +
                ". Enter your current password, then choose a new one with at least 8 characters.";

            Shown += (sender, args) => currentField.FocusInput();
        }

        private async void updateButton_Click(object sender, EventArgs e)
        {
            ClearAlert();

            string current = currentField.Text;
            string updated = newField.Text;
            string confirm = confirmField.Text;

            if (string.IsNullOrEmpty(current))
            {
                ShowAlert("Enter your current password.", currentField);
                return;
            }

            if (string.IsNullOrEmpty(updated))
            {
                ShowAlert("Enter a new password.", newField);
                return;
            }

            if (updated.Length < 8)
            {
                ShowAlert("The new password must be at least 8 characters.", newField);
                return;
            }

            if (string.Equals(current, updated, StringComparison.Ordinal))
            {
                ShowAlert("Choose a password different from your current one.", newField);
                return;
            }

            if (!string.Equals(updated, confirm, StringComparison.Ordinal))
            {
                ShowAlert("The new passwords do not match.", confirmField);
                return;
            }

            SetBusy(true);

            try
            {
                bool changed = await Task.Run(
                    () => userRepository.ChangePassword(userId, current, updated));

                if (!changed)
                {
                    ShowAlert("The current password is incorrect.", currentField);
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception)
            {
                Debug.WriteLine(exception);
                ShowAlert(
                    "Unable to update the password. Check the SQL Server connection and try again.",
                    null);
            }
            finally
            {
                if (Visible)
                {
                    SetBusy(false);
                }
            }
        }

        private void Field_InputTextChanged(object sender, EventArgs e)
        {
            FlatTextBox field = sender as FlatTextBox;

            if (field != null)
            {
                field.IsInvalid = false;
            }

            ClearAlert();
        }

        private void SetBusy(bool busy)
        {
            UseWaitCursor = busy;
            updateButton.Enabled = !busy;
            updateButton.Text = busy ? "Updating…" : "Update password";
            currentField.Enabled = !busy;
            newField.Enabled = !busy;
            confirmField.Enabled = !busy;
            cancelButton.Enabled = !busy;
        }

        private void ShowAlert(string message, FlatTextBox field)
        {
            alertLabel.Text = message;
            alertPanel.Visible = !string.IsNullOrEmpty(message);

            if (field != null)
            {
                field.IsInvalid = true;
                field.FocusInput();
            }
        }

        private void ClearAlert()
        {
            alertPanel.Visible = false;
            alertLabel.Text = string.Empty;
        }
    }
}
