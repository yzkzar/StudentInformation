using System;
using System.Data;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using StudentInformation.Data;
using StudentInformation.UI.Account;
using StudentInformation.UI.Administration;
using StudentInformation.UI.Attendance;
using StudentInformation.UI.Common;
using StudentInformation.UI.Dashboard;
using StudentInformation.UI.Enrollment;
using StudentInformation.UI.Grades;
using StudentInformation.UI.Records;
using StudentInformation.UI.Reports;
using StudentInformation.UI.Setup;
using StudentInformation.UI.Students;
using StudentInformation.UI.Theme;

namespace StudentInformation.UI.Shell
{
    public partial class MainForm : Form
    {
        private readonly string accountName;
        private readonly Dictionary<string, NavButton> navButtons = new Dictionary<string, NavButton>();
        private readonly Dictionary<string, Control> pages = new Dictionary<string, Control>();

        public MainForm()
            : this("admin")
        {
        }

        public MainForm(string accountEmail)
        {
            InitializeComponent();

            AppSession session = AppSession.Current;
            accountName = string.IsNullOrWhiteSpace(accountEmail)
                ? (session == null ? "account" : session.Username)
                : accountEmail.Trim();

            string role = session == null ? AcademicRules.RoleAdministrator : session.Role;

            accountButton.AccountName = accountName;
            accountButton.AccountRole = role;
            accountButton.ContextMenuStrip = accountMenu;

            officeLabel.Text = role == AcademicRules.RoleInstructor
                ? "Faculty Portal"
                : role == AcademicRules.RoleStudent
                    ? "Student Portal"
                    : "Office of the Registrar";

            contextLabel.Text = "Northbridge College · " + role + " account";

            noteTitle.Text = "Live database";
            noteText.Text = "Signed in as " + role + ".";

            BuildNavigation();
            ShowPage("Dashboard", () => new DashboardPage());

            Load += (sender, args) =>
            {
                UpdateAccountPosition();
                UpdateNavigationWidths();
                navFlow.AutoScrollPosition = new Point(0, 0);
            };
            Resize += (sender, args) => UpdateAccountPosition();
            topbar.Resize += (sender, args) => UpdateAccountPosition();
            navFlow.Resize += (sender, args) => UpdateNavigationWidths();
        }

        public bool SignedOut { get; private set; }

        private static AppSession Session
        {
            get { return AppSession.Current; }
        }

        private bool IsAdministrator
        {
            get { return Session == null || Session.IsAdministrator; }
        }

        private void BuildNavigation()
        {
            navFlow.SuspendLayout();
            navFlow.Controls.Clear();
            navButtons.Clear();

            AddSection("Overview");
            AddNav("Dashboard", "\uE80F", (sender, args) => ShowPage("Dashboard", () => new DashboardPage()));

            if (IsAdministrator)
            {
                AddSection("Student management");
                AddNav("Students", "\uE716", (sender, args) => ShowPage("Students", () => new StudentsPage()));
                AddNav("Student records", "\uE8A5", (sender, args) => ShowPage("Student records", () => new StudentRecordsPage()));

                AddSection("Academic setup");
                AddNav("Programs", "\uE8F1", (sender, args) => ShowPage("Programs", () => new ProgramsPage()));
                AddNav("Subjects", "\uE82D", (sender, args) => ShowPage("Subjects", () => new SubjectsPage()));
                AddNav("Instructors", "\uE77B", (sender, args) => ShowPage("Instructors", () => new InstructorsPage()));
                AddNav("Terms", "\uE787", (sender, args) => ShowPage("Terms", () => new TermsPage()));
                AddNav("Class sections", "\uE8FD", (sender, args) => ShowPage("Class sections", () => new SectionsPage()));

                AddSection("Academic operations");
                AddNav("Enrollments", "\uE8A5", (sender, args) => ShowPage("Enrollments", () => new EnrollmentsPage()));
                AddNav("Attendance", "\uE73A", (sender, args) => ShowPage("Attendance", () => new AttendancePage()));
                AddNav("Grades", "\uE8D7", (sender, args) => ShowPage("Grades", () => new GradesPage()));

                AddSection("Administration");
                AddNav("User accounts", "\uE713", (sender, args) => ShowPage("User accounts", () => new UserAccountsPage()));
                AddNav("Reports", "\uE9F9", (sender, args) => ShowPage("Reports", () => new ReportsPage()));
            }
            else if (Session != null && Session.IsInstructor)
            {
                AddSection("Teaching");
                AddNav("Attendance", "\uE73A", (sender, args) => ShowPage("Attendance", () => new AttendancePage()));
                AddNav("Grades", "\uE8D7", (sender, args) => ShowPage("Grades", () => new GradesPage()));
                AddNav("Student records", "\uE8A5", (sender, args) => ShowPage("Student records", () => new StudentRecordsPage()));

                AddSection("Reports");
                AddNav("Reports", "\uE9F9", (sender, args) => ShowPage("Reports", () => new ReportsPage()));
            }
            else
            {
                AddSection("My records");
                AddNav("My record", "\uE8A5", (sender, args) => ShowPage("Student records", () => new StudentRecordsPage()));
            }

            AddSection("Account");
            AddNav("Change password", "\uE72E", OpenChangePassword);
            AddNav("Sign out", "\uE7E8", SignOut);

            navFlow.ResumeLayout();
            UpdateNavigationWidths();
            navFlow.AutoScrollPosition = new Point(0, 0);
        }

        private void AddSection(string title)
        {
            Label label = new Label
            {
                Text = title.ToUpperInvariant(),
                AutoSize = false,
                Height = 24,
                Font = AppTheme.Font(7.5f, FontStyle.Bold),
                ForeColor = AppTheme.SidebarHeading,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(4, 6, 0, 2),
                AccessibleRole = AccessibleRole.StaticText
            };

            navFlow.Controls.Add(label);
        }

        private NavButton AddNav(string label, string glyph, EventHandler onClick)
        {
            NavButton button = new NavButton
            {
                Text = label,
                Glyph = glyph,
                Margin = new Padding(0, 0, 0, 2),
                AccessibleName = label
            };

            if (onClick != null)
            {
                button.Click += onClick;
            }

            navFlow.Controls.Add(button);
            navButtons[label] = button;
            return button;
        }

        private void ShowPage(string key, Func<Control> factory)
        {
            try
            {
                Control page;

                if (!pages.TryGetValue(key, out page))
                {
                    page = factory();
                    page.Dock = DockStyle.Fill;
                    pages[key] = page;
                }

                if (pageHost.Controls.Count == 0 || pageHost.Controls[0] != page)
                {
                    pageHost.SuspendLayout();
                    pageHost.Controls.Clear();
                    pageHost.Controls.Add(page);
                    pageHost.ResumeLayout();
                }

                DashboardPage dashboard = page as DashboardPage;

                if (dashboard != null)
                {
                    dashboard.Reload();
                }

                ModulePage module = page as ModulePage;

                if (module != null)
                {
                    module.Reload();
                }

                foreach (KeyValuePair<string, NavButton> entry in navButtons)
                {
                    entry.Value.Active = string.Equals(entry.Key, key, StringComparison.Ordinal);
                }
            }
            catch (Exception exception)
            {
                Ui.ShowDataError(this, "The page could not be opened.", exception);
            }
        }

        private void UpdateNavigationWidths()
        {
            // Reserve the vertical scrollbar width up front so showing it never
            // introduces a horizontal scrollbar.
            int available = navFlow.ClientSize.Width
                - navFlow.Padding.Horizontal
                - SystemInformation.VerticalScrollBarWidth
                - 2;

            available = Math.Max(140, available);

            foreach (Control control in navFlow.Controls)
            {
                control.Width = available;
            }
        }

        private void UpdateAccountPosition()
        {
            accountButton.Left = Math.Max(12, topbar.ClientSize.Width - accountButton.Width - 20);
            accountButton.Top = Math.Max(6, (topbar.ClientSize.Height - accountButton.Height) / 2);
        }

        private void accountButton_Click(object sender, EventArgs e)
        {
            Size preferred = accountMenu.PreferredSize;
            accountMenu.Show(
                accountButton,
                new Point(Math.Max(0, accountButton.Width - preferred.Width), accountButton.Height + 6));
        }

        private void changePasswordItem_Click(object sender, EventArgs e)
        {
            OpenChangePassword(sender, e);
        }

        private void OpenChangePassword(object sender, EventArgs e)
        {
            using (ChangePasswordForm dialog = new ChangePasswordForm(accountName))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    MessageBox.Show(
                        this,
                        "Your password has been updated. Use the new password the next time you sign in.",
                        "Password updated",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        private void signOutItem_Click(object sender, EventArgs e)
        {
            SignOut(sender, e);
        }

        private void SignOut(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                this,
                "Sign out of the Student Information System?",
                "Sign out",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                return;
            }

            SignedOut = true;
            Close();
        }
    }
}
