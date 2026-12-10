using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using StudentInformation.Data;
using StudentInformation.Data.Repositories;
using StudentInformation.UI.Theme;

namespace StudentInformation.UI.Records
{
    internal sealed class StudentRecordDialog : Form
    {
        private readonly StudentRepository repository = new StudentRepository();

        public StudentRecordDialog(int studentId)
        {
            DataRow profile = repository.GetProfile(studentId);

            if (profile == null)
            {
                return;
            }

            Text = "Student record — " + SqlHelper.AsString(profile["FirstName"]) + " " + SqlHelper.AsString(profile["LastName"]);
            Font = AppTheme.Font(9.75f);
            BackColor = AppTheme.PageBackground;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1080, 700);
            MinimumSize = new Size(900, 600);
            ShowInTaskbar = false;

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 104,
                BackColor = AppTheme.PageBackground
            };

            Label title = new Label
            {
                Text = SqlHelper.AsString(profile["FirstName"]) + " " + SqlHelper.AsString(profile["MiddleName"]) +
                       " " + SqlHelper.AsString(profile["LastName"]),
                AutoSize = true,
                Font = AppTheme.Font(18f, FontStyle.Bold),
                ForeColor = AppTheme.Navy,
                Location = new Point(24, 14)
            };

            Label subtitle = new Label
            {
                Text = SqlHelper.AsString(profile["StudentNo"]) + " · " + SqlHelper.AsString(profile["Program"]) +
                       " · " + (SqlHelper.AsNullableInt(profile["YearLevel"]).HasValue
                           ? "Year " + SqlHelper.AsString(profile["YearLevel"])
                           : "Year not set") + " · " + SqlHelper.AsString(profile["Status"]),
                AutoSize = false,
                Font = AppTheme.Font(9f),
                ForeColor = AppTheme.TextMuted,
                Location = new Point(26, 48),
                Size = new Size(820, 22)
            };

            Label activeTerm = new Label
            {
                Text = "Active term: " + SqlHelper.AsString(profile["ActiveTerm"]),
                AutoSize = true,
                Font = AppTheme.Font(8.25f, FontStyle.Bold),
                ForeColor = AppTheme.Primary,
                BackColor = AppTheme.LightBlue,
                Padding = new Padding(10, 4, 10, 4),
                Location = new Point(26, 74)
            };

            header.Controls.Add(title);
            header.Controls.Add(subtitle);
            header.Controls.Add(activeTerm);

            int activeTermId = SqlHelper.AsInt(profile["ActiveTermId"]);
            DataTable record = repository.GetAcademicRecord(studentId);
            DataTable current = activeTermId == 0
                ? new DataTable()
                : repository.GetCurrentEnrollment(studentId, activeTermId);

            decimal unitsEarned = 0m;
            decimal weightedPoints = 0m;
            decimal ratedUnits = 0m;
            int passed = 0;
            int rated = 0;

            foreach (DataRow row in record.Rows)
            {
                decimal? rating = SqlHelper.AsNullableDecimal(row["FinalRating"]);

                if (!rating.HasValue)
                {
                    continue;
                }

                decimal units = Convert.ToDecimal(row["Units"]);
                rated++;
                ratedUnits += units;
                weightedPoints += rating.Value * units;

                if (rating.Value >= AcademicRules.PassingGrade)
                {
                    passed++;
                    unitsEarned += units;
                }
            }

            decimal gpa = ratedUnits > 0m ? weightedPoints / ratedUnits : 0m;

            TableLayoutPanel summary = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 54,
                ColumnCount = 3,
                Padding = new Padding(24, 0, 24, 0),
                BackColor = AppTheme.PageBackground
            };
            summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));

            summary.Controls.Add(SummaryLabel("Weighted average", rated == 0 ? "No ratings yet" : gpa.ToString("0.00"), 0), 0, 0);
            summary.Controls.Add(SummaryLabel("Subjects passed", passed + " of " + rated, 1), 1, 0);
            summary.Controls.Add(SummaryLabel("Units earned", unitsEarned.ToString("0"), 2), 2, 0);

            TabControl tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = AppTheme.Font(9.25f),
                Padding = new Point(16, 6)
            };

            Panel currentTab = new Panel { Dock = DockStyle.Fill, Padding = new Padding(2, 6, 2, 2), BackColor = AppTheme.PageBackground };
            CardPanel currentCard = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(0), Radius = 10 };
            DataGridView currentGrid = CreateGrid();
            currentGrid.DataSource = current;
            currentCard.Controls.Add(currentGrid);
            currentTab.Controls.Add(currentCard);

            Panel recordTab = new Panel { Dock = DockStyle.Fill, Padding = new Padding(2, 6, 2, 2), BackColor = AppTheme.PageBackground };
            CardPanel recordCard = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(0), Radius = 10 };
            DataGridView recordGrid = CreateGrid();
            recordGrid.DataSource = record;
            recordCard.Controls.Add(recordGrid);
            recordTab.Controls.Add(recordCard);

            tabs.TabPages.Add(new TabPage("Current enrollment") { BackColor = AppTheme.PageBackground });
            tabs.TabPages[0].Controls.Add(currentTab);
            tabs.TabPages.Add(new TabPage("Academic record") { BackColor = AppTheme.PageBackground });
            tabs.TabPages[1].Controls.Add(recordTab);

            Panel footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = AppTheme.PageBackground
            };

            RoundedButton closeButton = new RoundedButton
            {
                Text = "Close",
                Variant = ButtonVariant.Secondary,
                Size = new Size(110, 40),
                Location = new Point(940, 14),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                DialogResult = DialogResult.Cancel
            };

            footer.Controls.Add(closeButton);
            footer.Resize += (sender, args) =>
                closeButton.Location = new Point(footer.ClientSize.Width - closeButton.Width - 24, 14);

            Controls.Add(tabs);
            Controls.Add(footer);
            Controls.Add(summary);
            Controls.Add(header);

            CancelButton = closeButton;
        }

        private static Panel SummaryLabel(string caption, string value, int column)
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.PageBackground,
                Margin = new Padding(column == 0 ? 0 : 10, 0, 0, 0)
            };

            Label captionLabel = new Label
            {
                Text = caption,
                AutoSize = true,
                Font = AppTheme.Font(7.75f, FontStyle.Bold),
                ForeColor = AppTheme.TextMuted,
                Location = new Point(0, 2)
            };

            Label valueLabel = new Label
            {
                Text = value,
                AutoSize = true,
                Font = AppTheme.Font(12f, FontStyle.Bold),
                ForeColor = AppTheme.Navy,
                Location = new Point(0, 20)
            };

            panel.Controls.Add(captionLabel);
            panel.Controls.Add(valueLabel);
            return panel;
        }

        private static DataGridView CreateGrid()
        {
            DataGridView grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = true
            };

            AppTheme.StyleDataGrid(grid);
            grid.DataBindingComplete += (sender, args) =>
            {
                foreach (DataGridViewColumn column in grid.Columns)
                {
                    if (column.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase))
                    {
                        column.Visible = false;
                    }
                }
            };

            return grid;
        }
    }
}
