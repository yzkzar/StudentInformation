using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using StudentInformation.Data;
using StudentInformation.Data.Repositories;
using StudentInformation.UI.Common;
using StudentInformation.UI.Theme;

namespace StudentInformation.UI.Dashboard
{
    public partial class DashboardPage : UserControl
    {
        private readonly DashboardRepository repository = new DashboardRepository();
        private readonly StudentRepository studentRepository = new StudentRepository();

        public DashboardPage()
        {
            InitializeComponent();

            AppTheme.StyleDataGrid(studentsGrid);
            AppTheme.StyleDataGrid(sectionsGrid);

            refreshButton.Click += (sender, args) => Reload();
            Load += (sender, args) => Reload();
        }

        /// <summary>
        /// Rebuilds the dashboard from the database. Called when the page is
        /// shown and when the user refreshes.
        /// </summary>
        public void Reload()
        {
            try
            {
                UseWaitCursor = true;

                int termId = repository.GetActiveTermId();
                string termLabel = repository.GetActiveTermLabel();

                previewTag.Text = termLabel.ToUpperInvariant();
                sampleTag.Text = "LIVE DATA";

                AppSession session = AppSession.Current;

                if (session != null && session.IsInstructor)
                {
                    BuildInstructor(session, termId, termLabel);
                }
                else if (session != null && session.IsStudent)
                {
                    BuildStudent(session, termId, termLabel);
                }
                else
                {
                    BuildAdministrator(termId, termLabel);
                }

                refreshStatus.Text = "Live data · updated " + DateTime.Now.ToString("h:mm tt");
            }
            catch (Exception exception)
            {
                Ui.ShowDataError(this, "The dashboard could not be loaded.", exception);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private void BuildAdministrator(int termId, string termLabel)
        {
            titleLabel.Text = "Dashboard";
            subtitleLabel.Text = "Active-term enrollment, section assignments, and grade completion.";
            bannerLabel.Text =
                "Signed in as an administrator. Every count and list on this page comes from the live database for " +
                termLabel + ".";
            summaryTitle.Text = "Academic term overview";
            summarySubtitle.Text = "Counts for " + termLabel + ".";

            DataRow summary = repository.GetAdministratorSummary(termId);

            if (summary == null)
            {
                summaryTable.ResumeLayout();
                return;
            }

            summaryTable.SuspendLayout();
            summaryTable.Controls.Clear();
            AddSummaryRow(0, "Active students", "Student records marked active", SqlHelper.AsString(summary["Active students"]));
            AddSummaryRow(1, "Students without an enrollment", "Active records with no enrolled subjects", SqlHelper.AsString(summary["Without enrollment"]));
            AddSummaryRow(2, "Sections without an instructor", "Sections that still need a faculty assignment", SqlHelper.AsString(summary["Without instructor"]));
            AddSummaryRow(3, "Grades awaiting encoding", "Missing or incomplete ratings this term", SqlHelper.AsString(summary["Grades pending"]));
            summaryTable.ResumeLayout();

            studentsTitle.Text = "Students without an enrollment";
            studentsSubtitle.Text = "Active records with no enrolled subjects this term.";
            SetColumns("Student", "Program / year");
            SetRows(studentsGrid, repository.GetStudentsWithoutEnrollment(termId),
                row => SqlHelper.AsString(row["Student"]),
                row => SqlHelper.AsString(row["Program"]) +
                       (SqlHelper.AsString(row["Year"]) == "—" ? string.Empty : " · " + SqlHelper.AsString(row["Year"])),
                "Every active student has at least one enrolled subject.");

            sectionsTitle.Text = "Sections without an instructor";
            sectionsSubtitle.Text = "Sections that still need a faculty assignment.";
            SetRows(sectionsGrid, repository.GetSectionsWithoutInstructor(termId),
                row => SqlHelper.AsString(row["Section"]),
                row => SqlHelper.AsString(row["Schedule"]),
                "Every section in this term already has an instructor.");
        }

        private void BuildInstructor(AppSession session, int termId, string termLabel)
        {
            titleLabel.Text = "Instructor dashboard";
            subtitleLabel.Text = "Your sections, your students, and the grade sheets that still need attention.";
            bannerLabel.Text =
                "Signed in as an instructor. Attendance and grade encoding are limited to the sections assigned to you in " +
                termLabel + ".";
            summaryTitle.Text = "My teaching load";
            summarySubtitle.Text = "Counts for your sections in " + termLabel + ".";

            if (!session.InstructorId.HasValue)
            {
                summaryTable.Controls.Clear();
                studentsTitle.Text = "My sections";
                sectionsTitle.Text = "Grades awaiting encoding";
                SetColumns("Section", "Schedule");
                SetRows(studentsGrid, null, row => string.Empty, row => string.Empty,
                    "This account is not linked to an instructor record. Ask an administrator to link it.");
                SetRows(sectionsGrid, null, row => string.Empty, row => string.Empty, string.Empty);
                return;
            }

            int instructorId = session.InstructorId.Value;
            DataRow summary = repository.GetInstructorSummary(instructorId, termId);

            summaryTable.SuspendLayout();
            summaryTable.Controls.Clear();

            if (summary == null)
            {
                summaryTable.ResumeLayout();
                return;
            }

            AddSummaryRow(0, "My sections", "Sections assigned to you this term", SqlHelper.AsString(summary["My sections"]));
            AddSummaryRow(1, "My students", "Distinct students in your sections", SqlHelper.AsString(summary["My students"]));
            AddSummaryRow(2, "Grades awaiting encoding", "Students missing a complete rating", SqlHelper.AsString(summary["Grades pending"]));
            AddSummaryRow(3, "Ratings encoded", "Complete final ratings recorded", SqlHelper.AsString(summary["Ratings encoded"]));
            summaryTable.ResumeLayout();

            studentsTitle.Text = "My sections";
            studentsSubtitle.Text = "Sections assigned to you this term, with their meeting schedule.";
            SetColumns("Section", "Schedule");
            SetRows(studentsGrid, repository.GetInstructorSections(instructorId, termId),
                row => SqlHelper.AsString(row["Section"]),
                row => SqlHelper.AsString(row["Schedule"]),
                "No sections are assigned to you this term.");

            sectionsTitle.Text = "Grade sheets awaiting encoding";
            sectionsSubtitle.Text = "Sections where at least one student has no final rating yet.";
            SetRows(sectionsGrid, repository.GetPendingGradeSections(termId, instructorId),
                row => SqlHelper.AsString(row["Section"]),
                row => SqlHelper.AsString(row["Students awaiting grades"]) + " awaiting grades",
                "Every student in your sections has a final rating.");
        }

        private void BuildStudent(AppSession session, int termId, string termLabel)
        {
            titleLabel.Text = "My dashboard";
            subtitleLabel.Text = "Your subjects, ratings, and attendance for the active term.";
            bannerLabel.Text =
                "Signed in as a student. If a subject or rating looks wrong, contact the registrar before the term closes.";
            summaryTitle.Text = "My term at a glance";
            summarySubtitle.Text = "Your enrollment and attendance for " + termLabel + ".";

            if (!session.StudentId.HasValue)
            {
                summaryTable.Controls.Clear();
                studentsTitle.Text = "My subjects";
                sectionsTitle.Text = "Attendance by subject";
                SetColumns("Subject", "Schedule");
                SetRows(studentsGrid, null, row => string.Empty, row => string.Empty,
                    "This account is not linked to a student record. Ask the registrar to link it.");
                SetRows(sectionsGrid, null, row => string.Empty, row => string.Empty, string.Empty);
                return;
            }

            int studentId = session.StudentId.Value;
            DataRow summary = repository.GetStudentSummary(studentId, termId);

            summaryTable.SuspendLayout();
            summaryTable.Controls.Clear();

            if (summary == null)
            {
                summaryTable.ResumeLayout();
                return;
            }

            int sessions = SqlHelper.AsInt(summary["Sessions"]);
            int attended = SqlHelper.AsInt(summary["Attended"]);
            string rate = sessions == 0 ? "—" : ((int)Math.Round((attended / (double)sessions) * 100)) + "%";

            AddSummaryRow(0, "Subjects this term", "Sections you are enrolled in", SqlHelper.AsString(summary["Subjects"]));
            AddSummaryRow(1, "Units enrolled", "Total units for the term", SqlHelper.AsString(summary["Units"]));
            AddSummaryRow(2, "Grades released", "Ratings with a final grade", SqlHelper.AsString(summary["Grades released"]));
            AddSummaryRow(3, "Attendance rate", attended + " of " + sessions + " recorded sessions", rate);
            summaryTable.ResumeLayout();

            studentsTitle.Text = "My subjects this term";
            studentsSubtitle.Text = "Subjects, sections, and meeting schedule.";
            SetColumns("Subject", "Schedule");
            SetRows(studentsGrid, studentRepository.GetCurrentEnrollment(studentId, termId),
                row => SqlHelper.AsString(row["Subject"]),
                row => SqlHelper.AsString(row["Schedule"]),
                "You have no enrolled subjects for the active term.");

            sectionsTitle.Text = "Attendance by subject";
            sectionsSubtitle.Text = "Recorded sessions for each of your subjects.";
            SetRows(sectionsGrid, studentRepository.GetAttendanceSummary(studentId, termId),
                row => SqlHelper.AsString(row["Subject"]),
                row =>
                {
                    int total = SqlHelper.AsInt(row["Sessions"]);
                    int present = SqlHelper.AsInt(row["Present"]) + SqlHelper.AsInt(row["Late"]) + SqlHelper.AsInt(row["Excused"]);
                    return total == 0 ? "No sessions recorded" : present + " of " + total + " sessions attended";
                },
                "No attendance has been recorded for you this term.");
        }

        private void SetColumns(string first, string second)
        {
            studentColumn.HeaderText = first;
            programColumn.HeaderText = second;
        }

        private static void SetRows(
            DataGridView grid,
            DataTable table,
            Func<DataRow, string> first,
            Func<DataRow, string> second,
            string emptyText)
        {
            grid.Rows.Clear();

            if (table != null && table.Rows.Count > 0)
            {
                foreach (DataRow row in table.Rows)
                {
                    grid.Rows.Add(first(row), second(row));
                }
            }
            else if (!string.IsNullOrEmpty(emptyText))
            {
                grid.Rows.Add(emptyText, string.Empty);
            }

            grid.ClearSelection();
        }

        private void AddSummaryRow(int index, string title, string detail, string value)
        {
            Panel row = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                BackColor = AppTheme.Surface
            };

            row.Paint += (sender, args) =>
            {
                using (Pen pen = new Pen(AppTheme.Border, 1f))
                {
                    args.Graphics.DrawLine(pen, 0, row.Height - 1, row.Width, row.Height - 1);
                }
            };

            TableLayoutPanel content = new TableLayoutPanel
            {
                ColumnCount = 1,
                RowCount = 2,
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                BackColor = AppTheme.Surface
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));

            Label titleLabelRow = new Label
            {
                Text = title,
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Font = AppTheme.Font(9.5f),
                ForeColor = AppTheme.Text,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            Label detailLabel = new Label
            {
                Text = detail,
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Font = AppTheme.Font(8.25f),
                ForeColor = AppTheme.TextMuted,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            content.Controls.Add(titleLabelRow, 0, 0);
            content.Controls.Add(detailLabel, 0, 1);

            Label valueLabel = new Label
            {
                Text = value,
                Dock = DockStyle.Right,
                Width = 92,
                Margin = new Padding(0),
                Font = AppTheme.Font(16f, FontStyle.Bold),
                ForeColor = AppTheme.Navy,
                TextAlign = ContentAlignment.MiddleRight,
                AutoEllipsis = true
            };

            row.Controls.Add(content);
            row.Controls.Add(valueLabel);

            summaryTable.Controls.Add(row, 0, index);
        }
    }
}
