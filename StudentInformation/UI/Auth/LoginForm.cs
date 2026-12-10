using StudentInformation.Data;
using StudentInformation.Data.Repositories;
using StudentInformation.UI.Shell;
using StudentInformation.UI.Theme;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentInformation.UI.Auth
{
    public partial class LoginForm : Form
    {
        private const int MaximumAttempts = 5;
        private static readonly TimeSpan LockoutDuration = TimeSpan.FromSeconds(30);

        private readonly UserRepository userRepository = new UserRepository();
        private readonly Timer lockoutTimer;
        private int failedAttempts;
        private DateTime lockedUntil = DateTime.MinValue;

        public static LoginForm Instance { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            Instance = this;

            lockoutTimer = new Timer { Interval = 500 };
            lockoutTimer.Tick += LockoutTimer_Tick;

            Resize += (sender, args) => CenterCard();
            LayoutCardContent();

            Shown += (sender, args) =>
            {
                AppSession.End();
                emailField.FocusInput();
            };
        }

        private async void loginButton_Click(object sender, EventArgs e)
        {
            ClearAlert();

            if (IsLockedOut())
            {
                ShowAlert(BuildLockoutMessage(), true);
                return;
            }

            if (!ValidateFields())
            {
                return;
            }

            SetBusy(true);
            ShowAlert("Checking your credentials…", false);

            string account = emailField.Text.Trim();
            string password = passwordField.Text;
            AppSession session;

            try
            {
                session = await Task.Run(() => userRepository.Authenticate(account, password));
            }
            catch (Exception exception)
            {
                Debug.WriteLine(exception);
                SetBusy(false);
                ShowAlert(
                    "Unable to connect to the database. Check the SQL Server connection and try again.",
                    true);
                return;
            }

            if (session == null)
            {
                RegisterFailure();
                SetBusy(false);
                ShowAlert(
                    IsLockedOut()
                        ? BuildLockoutMessage()
                        : "Email or password is incorrect. Check your details and try again.",
                    true);
                passwordField.Clear();

                if (!IsLockedOut())
                {
                    passwordField.FocusInput();
                }

                return;
            }

            failedAttempts = 0;
            AppSession.Start(session);

            SetBusy(false);
            ShowAlert("Signing you in…", false);

            try
            {
                OpenShell(session.DisplayName);
            }
            catch (Exception exception)
            {
                Debug.WriteLine(exception);
                AppSession.End();
                ShowAlert("The main window could not be opened. Restart the application and try again.", true);
            }
        }

        private void RegisterFailure()
        {
            failedAttempts++;

            if (failedAttempts < MaximumAttempts)
            {
                return;
            }

            failedAttempts = 0;
            lockedUntil = DateTime.Now.Add(LockoutDuration);
            lockoutTimer.Start();
            UpdateLockoutState();
        }

        private bool IsLockedOut()
        {
            return DateTime.Now < lockedUntil;
        }

        private string BuildLockoutMessage()
        {
            int seconds = Math.Max(1, (int)Math.Ceiling((lockedUntil - DateTime.Now).TotalSeconds));
            return string.Format("Too many failed attempts. Try again in {0} second{1}.", seconds, seconds == 1 ? string.Empty : "s");
        }

        private void LockoutTimer_Tick(object sender, EventArgs e)
        {
            if (!IsLockedOut())
            {
                lockoutTimer.Stop();
                lockedUntil = DateTime.MinValue;
                UpdateLockoutState();
                ClearAlert();
                return;
            }

            UpdateLockoutState();
            ShowAlert(BuildLockoutMessage(), true);
        }

        private void UpdateLockoutState()
        {
            bool locked = IsLockedOut();

            loginButton.Enabled = !locked;
            emailField.Enabled = !locked;
            passwordField.Enabled = !locked;
            showPasswordCheckBox.Enabled = !locked;
            loginButton.Text = locked
                ? "Try again in " + Math.Max(1, (int)Math.Ceiling((lockedUntil - DateTime.Now).TotalSeconds)) + "s"
                : "Sign in";
        }

        private void showPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            passwordField.UseSystemPasswordChar = !showPasswordCheckBox.Checked;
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

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(emailField.Text))
            {
                emailField.IsInvalid = true;
                ShowAlert("Enter your email or username.", true);
                emailField.FocusInput();
                return false;
            }

            if (string.IsNullOrEmpty(passwordField.Text))
            {
                passwordField.IsInvalid = true;
                ShowAlert("Enter your password.", true);
                passwordField.FocusInput();
                return false;
            }

            return true;
        }

        private void OpenShell(string account)
        {
            lockoutTimer.Stop();
            MainForm shell = new MainForm(account);
            shell.FormClosed += Shell_FormClosed;

            Hide();
            shell.Show();
        }

        private void Shell_FormClosed(object sender, FormClosedEventArgs e)
        {
            MainForm shell = sender as MainForm;

            if (shell != null && shell.SignedOut)
            {
                AppSession.End();
                passwordField.Clear();
                showPasswordCheckBox.Checked = false;
                Show();
                Activate();
                emailField.FocusInput();
                return;
            }

            Close();
        }

        private void SetBusy(bool busy)
        {
            UseWaitCursor = busy;
            emailField.Enabled = !busy;
            passwordField.Enabled = !busy;
            showPasswordCheckBox.Enabled = !busy;

            if (!busy)
            {
                UpdateLockoutState();
                return;
            }

            loginButton.Enabled = false;
            loginButton.Text = "Signing in…";
        }

        private void ShowAlert(string message, bool isError)
        {
            alertLabel.Text = message;
            alertPanel.SurfaceColor = isError ? AppTheme.ErrorBackground : AppTheme.LightBlue;
            alertPanel.BorderColor = isError ? AppTheme.ErrorBorder : AppTheme.FromHex("#CFE2F5");
            alertLabel.ForeColor = isError ? AppTheme.ErrorText : AppTheme.Primary;
            alertPanel.Visible = !string.IsNullOrEmpty(message);
            LayoutCardContent();
        }

        private void ClearAlert()
        {
            alertPanel.Visible = false;
            alertLabel.Text = string.Empty;
            LayoutCardContent();
        }

        /// <summary>
        /// Keeps the form tight when no message is shown, and pushes the fields
        /// down only while the inline alert occupies the card.
        /// </summary>
        private void LayoutCardContent()
        {
            if (card == null || emailLabel == null)
            {
                return;
            }

            int offset = alertPanel.Visible ? AppTheme.Scale(this, 62) : 0;

            emailLabel.Top = AppTheme.Scale(this, 206) + offset;
            emailField.Top = AppTheme.Scale(this, 228) + offset;
            passwordLabel.Top = AppTheme.Scale(this, 284) + offset;
            passwordField.Top = AppTheme.Scale(this, 306) + offset;
            showPasswordCheckBox.Top = AppTheme.Scale(this, 360) + offset;
            loginButton.Top = AppTheme.Scale(this, 396) + offset;
            noticeLabel.Top = AppTheme.Scale(this, 456) + offset;

            card.Height = AppTheme.Scale(this, 534) + offset;

            CenterCard();
        }

        private void CenterCard()
        {
            int top = Math.Max(12, ((ClientSize.Height - card.Height) / 2) - 14);

            card.Location = new Point((ClientSize.Width - card.Width) / 2, top);

            footerLabel.Left = (ClientSize.Width - footerLabel.Width) / 2;
            footerLabel.Top = card.Bottom + 12;
        }

        private void brandName_Click(object sender, EventArgs e)
        {

        }

        private void headingLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
