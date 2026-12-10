using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using StudentInformation.Data;
using StudentInformation.Data.Repositories;
using StudentInformation.UI.Common;
using StudentInformation.UI.Theme;

namespace StudentInformation.UI.Enrollment
{
    /// <summary>
    /// Core enrollment transaction: choose open sections for a student, check
    /// capacity, duplicates, prerequisites, conflicts, and the unit limit, then
    /// save the enrollment and its details in one transaction.
    /// </summary>
    internal sealed class EnrollmentEntryDialog : Form
    {
        private readonly EnrollmentRepository enrollmentRepository = new EnrollmentRepository();
        private readonly SectionRepository sectionRepository = new SectionRepository();
        private readonly StudentRepository studentRepository = new StudentRepository();
        private readonly int studentId;
        private readonly int termId;
        private readonly int? enrollmentId;
        private readonly DataTable master;
        private readonly DataTable availableTable;
        private readonly DataTable selectedTable;
        private readonly HashSet<int> selectedIds = new HashSet<int>();
        private readonly DataGridView availableGrid;
        private readonly DataGridView selectedGrid;
        private readonly Label unitsLabel;
        private readonly Label noteLabel;

        public EnrollmentEntryDialog(int studentId, int termId, int? enrollmentId)
        {
            this.studentId = studentId;
            this.termId = termId;

            DataRow profile = studentRepository.GetProfile(studentId);
            int programId = 0;
            int? yearLevel = null;

            if (profile != null)
            {
                DataRow student = studentRepository.GetById(studentId);

                if (student != null)
                {
                    programId = SqlHelper.AsInt(student["ProgramId"]);
                    yearLevel = SqlHelper.AsNullableInt(student["YearLevel"]);
                }
            }

            if (!enrollmentId.HasValue)
            {
                DataRow existing = enrollmentRepository.GetByStudentTerm(studentId, termId);

                if (existing != null)
                {
                    enrollmentId = SqlHelper.AsInt(existing["EnrollmentId"]);
                }
            }

            this.enrollmentId = enrollmentId;

            master = sectionRepository.GetOpenSections(termId, studentId, programId, yearLevel);
            availableTable = master.Clone();
            selectedTable = master.Clone();

            if (enrollmentId.HasValue)
            {
                foreach (DataRow row in enrollmentRepository.GetDetails(enrollmentId.Value).Rows)
                {
                    selectedIds.Add(SqlHelper.AsInt(row["SectionId"]));
                }
            }

            Text = "Enrollment entry";
            Font = AppTheme.Font(9.75f);
            BackColor = AppTheme.PageBackground;
            FormBorderStyle = FormBorderStyle.Sizable;
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(1000, 640);
            ClientSize = new Size(1180, 720);
            ShowInTaskbar = false;

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 96,
                BackColor = AppTheme.PageBackground
            };

            Label title = new Label
            {
                Text = "Enrollment entry",
                AutoSize = true,
                Font = AppTheme.Font(18f, FontStyle.Bold),
                ForeColor = AppTheme.Navy,
                Location = new Point(24, 14)
            };

            DataRow term = new TermRepository().GetById(termId);
            string termLabel = term == null
                ? "Term"
                : "AY " + SqlHelper.AsString(term["SchoolYear"]) + " · " + SqlHelper.AsString(term["Semester"]);

            string studentLabel = profile == null
                ? "Student"
                : SqlHelper.AsString(profile["FirstName"]) + " " + SqlHelper.AsString(profile["LastName"]) +
                  " · " + SqlHelper.AsString(profile["StudentNo"]) + " · " + SqlHelper.AsString(profile["Program"]);

            Label subtitle = new Label
            {
                Text = studentLabel,
                AutoSize = false,
                Font = AppTheme.Font(9f),
                ForeColor = AppTheme.TextMuted,
                Location = new Point(26, 48),
                Size = new Size(700, 22)
            };

            Label termBadge = new Label
            {
                Text = termLabel,
                AutoSize = true,
                Font = AppTheme.Font(8.25f, FontStyle.Bold),
                ForeColor = AppTheme.Primary,
                BackColor = AppTheme.LightBlue,
                Padding = new Padding(10, 4, 10, 4),
                Location = new Point(26, 70)
            };

            header.Controls.Add(title);
            header.Controls.Add(subtitle);
            header.Controls.Add(termBadge);

            TableLayoutPanel columns = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(24, 0, 24, 0),
                BackColor = AppTheme.PageBackground
            };

            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56f));
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44f));

            availableGrid = CreateGrid();
            selectedGrid = CreateGrid();

            CardPanel availableCard = BuildCard(
                "Open sections",
                "Only sections with available slots and a met prerequisite are listed.",
                availableGrid,
                out Button addButton);
            availableCard.Margin = new Padding(0, 0, 10, 0);

            CardPanel selectedCard = BuildCard(
                "Selected subjects",
                "Subjects are saved together when you confirm the enrollment.",
                selectedGrid,
                out Button removeButton);
            selectedCard.Margin = new Padding(10, 0, 0, 0);

            columns.Controls.Add(availableCard, 0, 0);
            columns.Controls.Add(selectedCard, 1, 0);

            Panel footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 84,
                BackColor = AppTheme.PageBackground,
                Padding = new Padding(24, 8, 24, 12)
            };

            unitsLabel = new Label
            {
                AutoSize = true,
                Font = AppTheme.Font(9.5f, FontStyle.Bold),
                ForeColor = AppTheme.Navy,
                Location = new Point(26, 16),
                Text = "0 units"
            };

            noteLabel = new Label
            {
                AutoSize = false,
                Font = AppTheme.Font(8f),
                ForeColor = AppTheme.TextMuted,
                Location = new Point(26, 40),
                Size = new Size(700, 28),
                Text = "A student may enroll in more than one section only when the subject code differs and the schedule does not overlap."
            };

            RoundedButton saveButton = new RoundedButton
            {
                Text = "Save enrollment",
                Variant = ButtonVariant.Primary,
                Size = new Size(170, 42),
                Location = new Point(820, 18),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            RoundedButton cancelButton = new RoundedButton
            {
                Text = "Cancel",
                Variant = ButtonVariant.Secondary,
                Size = new Size(110, 42),
                Location = new Point(1002, 18),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                DialogResult = DialogResult.Cancel
            };

            footer.Controls.Add(unitsLabel);
            footer.Controls.Add(noteLabel);
            footer.Controls.Add(saveButton);
            footer.Controls.Add(cancelButton);

            saveButton.Click += (sender, args) => Save();
            addButton.Click += (sender, args) => AddSelectedSection();
            removeButton.Click += (sender, args) => RemoveSelectedSection();

            Controls.Add(columns);
            Controls.Add(footer);
            Controls.Add(header);

            AcceptButton = saveButton;
            CancelButton = cancelButton;

            Rebuild();
        }

        private DataGridView CreateGrid()
        {
            DataGridView grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = true
            };

            AppTheme.StyleDataGrid(grid);
            return grid;
        }

        private CardPanel BuildCard(string title, string subtitle, DataGridView grid, out Button action)
        {
            CardPanel card = new CardPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                Radius = 12
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Margin = new Padding(0),
                BackColor = AppTheme.Surface
            };

            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26f));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36f));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Label heading = new Label
            {
                Text = title,
                Dock = DockStyle.Fill,
                Font = AppTheme.Font(10.5f, FontStyle.Bold),
                ForeColor = AppTheme.Navy,
                Margin = new Padding(0)
            };

            Label helper = new Label
            {
                Text = subtitle,
                Dock = DockStyle.Fill,
                Font = AppTheme.Font(8f),
                ForeColor = AppTheme.TextMuted,
                Margin = new Padding(0)
            };

            Panel body = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
            body.Controls.Add(grid);

            RoundedButton button = new RoundedButton
            {
                Text = title == "Open sections" ? "Add selected subject" : "Remove selected subject",
                Variant = title == "Open sections" ? ButtonVariant.Primary : ButtonVariant.Secondary,
                Dock = DockStyle.Bottom,
                Height = 38
            };

            body.Controls.Add(button);
            button.BringToFront();

            layout.Controls.Add(heading, 0, 0);
            layout.Controls.Add(helper, 0, 1);
            layout.Controls.Add(body, 0, 2);

            card.Controls.Add(layout);
            action = button;
            return card;
        }

        private void Rebuild()
        {
            availableTable.Rows.Clear();
            selectedTable.Rows.Clear();
            decimal units = 0m;

            foreach (DataRow row in master.Rows)
            {
                int sectionId = SqlHelper.AsInt(row["SectionId"]);

                if (selectedIds.Contains(sectionId))
                {
                    selectedTable.ImportRow(row);
                    units += Convert.ToDecimal(row["Units"]);
                }
                else
                {
                    availableTable.ImportRow(row);
                }
            }

            availableGrid.DataSource = availableTable;
            selectedGrid.DataSource = selectedTable;
            ConfigureGrid(availableGrid, false);
            ConfigureGrid(selectedGrid, true);

            unitsLabel.Text = units + (units == 1m ? " unit" : " units") + " · " + selectedIds.Count +
                (selectedIds.Count == 1 ? " subject" : " subjects");

            if (units > AcademicRules.MaxUnitsPerTerm)
            {
                noteLabel.ForeColor = AppTheme.ErrorText;
                noteLabel.Text = "This load exceeds the " + AcademicRules.MaxUnitsPerTerm + "-unit limit for one term.";
            }
            else
            {
                noteLabel.ForeColor = AppTheme.TextMuted;
                noteLabel.Text = "A student may enroll in more than one section only when the subject code differs and the schedule does not overlap.";
            }
        }

        private void ConfigureGrid(DataGridView grid, bool selected)
        {
            foreach (DataGridViewColumn column in grid.Columns)
            {
                string name = column.Name;

                if (name.EndsWith("Id", StringComparison.OrdinalIgnoreCase) ||
                    name == "Already enrolled" || name == "Prerequisite met" ||
                    name == "Capacity" || name == "Enrolled" ||
                    (selected && (name == "Slots left" || name == "Prerequisite")) ||
                    (!selected && name == "Instructor"))
                {
                    column.Visible = false;
                }
            }
        }

        private void AddSelectedSection()
        {
            if (availableGrid.CurrentRow == null)
            {
                return;
            }

            DataRowView view = availableGrid.CurrentRow.DataBoundItem as DataRowView;

            if (view == null)
            {
                return;
            }

            DataRow row = view.Row;
            int sectionId = SqlHelper.AsInt(row["SectionId"]);
            int subjectId = SqlHelper.AsInt(row["SubjectId"]);
            int slotsLeft = SqlHelper.AsInt(row["Slots left"]);

            if (slotsLeft <= 0)
            {
                Ui.ShowInfo(this, "This section is already full.", "No slots left");
                return;
            }

            if (SqlHelper.AsInt(row["Prerequisite met"]) == 0)
            {
                Ui.ShowInfo(
                    this,
                    "The student has not passed " + SqlHelper.AsString(row["Prerequisite"]) +
                    ", the prerequisite for this subject.",
                    "Prerequisite not met");
                return;
            }

            foreach (int id in selectedIds)
            {
                DataRow existing = FindSection(id);

                if (existing != null && SqlHelper.AsInt(existing["SubjectId"]) == subjectId)
                {
                    Ui.ShowInfo(this, "The student is already enrolled in a section of this subject.", "Duplicate subject");
                    return;
                }

                if (sectionRepository.SectionsOverlap(sectionId, id))
                {
                    Ui.ShowInfo(
                        this,
                        "This section meets at the same time as " + SqlHelper.AsString(existing["Section"]) +
                        ". Choose a different section.",
                        "Schedule conflict");
                    return;
                }
            }

            decimal units = 0m;

            foreach (int id in selectedIds)
            {
                DataRow existing = FindSection(id);

                if (existing != null)
                {
                    units += Convert.ToDecimal(existing["Units"]);
                }
            }

            if (units + Convert.ToDecimal(row["Units"]) > AcademicRules.MaxUnitsPerTerm)
            {
                Ui.ShowInfo(
                    this,
                    "This would exceed the " + AcademicRules.MaxUnitsPerTerm + "-unit limit for the term.",
                    "Unit limit reached");
                return;
            }

            selectedIds.Add(sectionId);
            Rebuild();
        }

        private void RemoveSelectedSection()
        {
            if (selectedGrid.CurrentRow == null)
            {
                return;
            }

            DataRowView view = selectedGrid.CurrentRow.DataBoundItem as DataRowView;

            if (view == null)
            {
                return;
            }

            selectedIds.Remove(SqlHelper.AsInt(view.Row["SectionId"]));
            Rebuild();
        }

        private DataRow FindSection(int sectionId)
        {
            foreach (DataRow row in master.Rows)
            {
                if (SqlHelper.AsInt(row["SectionId"]) == sectionId)
                {
                    return row;
                }
            }

            return null;
        }

        private void Save()
        {
            if (selectedIds.Count == 0)
            {
                Ui.ShowInfo(this, "Select at least one subject before saving.", "No subjects selected");
                return;
            }

            try
            {
                List<int> ids = new List<int>(selectedIds);
                enrollmentRepository.SaveEnrollment(
                    studentId,
                    termId,
                    ids,
                    AppSession.Current == null ? "registrar" : AppSession.Current.Username,
                    enrollmentId);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception)
            {
                Ui.ShowDataError(this, "The enrollment could not be saved.", exception);
            }
        }
    }
}
