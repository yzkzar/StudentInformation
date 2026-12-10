using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using StudentInformation.Data;
using StudentInformation.Data.Repositories;
using StudentInformation.UI.Common;
using StudentInformation.UI.Theme;

namespace StudentInformation.UI.Reports
{
    /// <summary>
    /// Printable term reports. The preview grid and the printed page share the
    /// same DataTable, so what is on screen is what leaves the printer.
    /// </summary>
    internal sealed class ReportsPage : UserControl
    {
        private sealed class ReportOption
        {
            public string Key { get; set; }

            public string Title { get; set; }

            public string Description { get; set; }

            public bool AdministratorOnly { get; set; }
        }

        private readonly ReportRepository repository = new ReportRepository();
        private readonly TermRepository termRepository = new TermRepository();
        private readonly StudentRepository studentRepository = new StudentRepository();

        private readonly FlowLayoutPanel toolbar;
        private readonly ComboBox reportBox;
        private readonly Label termLabel;
        private readonly ComboBox termBox;
        private readonly Label studentLabel;
        private readonly ComboBox studentBox;
        private readonly RoundedButton previewButton;
        private readonly RoundedButton printButton;
        private readonly DataGridView grid;
        private readonly Label emptyLabel;
        private readonly Label statusLabel;
        private readonly Label descriptionLabel;

        private readonly List<ReportOption> reports = new List<ReportOption>();
        private readonly List<ReportOption> visibleReports = new List<ReportOption>();
        private readonly List<FieldChoice> terms = new List<FieldChoice>();
        private readonly List<FieldChoice> students = new List<FieldChoice>();

        private DataTable reportTable = new DataTable();
        private string reportTitle = "Report";
        private string reportSubtitle = string.Empty;
        private bool loading;

        public ReportsPage()
        {
            BackColor = AppTheme.PageBackground;
            Font = AppTheme.Font(9.75f);
            Dock = DockStyle.Fill;

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 84,
                BackColor = AppTheme.PageBackground
            };

            Label title = new Label
            {
                Text = "Reports",
                AutoSize = true,
                Font = AppTheme.Font(19f, FontStyle.Bold),
                ForeColor = AppTheme.Navy,
                Location = new Point(0, 0)
            };

            Label subtitle = new Label
            {
                Text = "Preview a term report, then send it to a printer. Printed pages include the report title, term, and generation time.",
                AutoSize = false,
                Font = AppTheme.Font(9f),
                ForeColor = AppTheme.TextMuted,
                Location = new Point(2, 34),
                Size = new Size(780, 36)
            };

            statusLabel = new Label
            {
                TextAlign = ContentAlignment.TopRight,
                Font = AppTheme.Font(8f),
                ForeColor = AppTheme.TextMuted,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(846, 6),
                Size = new Size(210, 20)
            };

            header.Controls.Add(title);
            header.Controls.Add(subtitle);
            header.Controls.Add(statusLabel);
            header.Resize += (sender, args) =>
                statusLabel.Location = new Point(Math.Max(0, header.ClientSize.Width - statusLabel.Width), 6);

            toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 62,
                BackColor = AppTheme.PageBackground,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 0, 0, 6)
            };

            reportBox = CreateCombo(270);
            reportBox.SelectedIndexChanged += (sender, args) => ApplyReportSelection();

            termLabel = CreateLabel("Term");
            termBox = CreateCombo(220);
            termBox.SelectedIndexChanged += (sender, args) => LoadReport();

            studentLabel = CreateLabel("Student");
            studentBox = CreateCombo(300);
            studentBox.SelectedIndexChanged += (sender, args) => LoadReport();

            previewButton = CreateButton("Print preview", ButtonVariant.Secondary);
            previewButton.Click += (sender, args) => ShowPreview();

            printButton = CreateButton("Print", ButtonVariant.Primary);
            printButton.Click += (sender, args) => PrintReport();

            reportBox.Visible = true;

            toolbar.Controls.Add(CreateLabel("Report"));
            toolbar.Controls.Add(reportBox);
            toolbar.Controls.Add(termLabel);
            toolbar.Controls.Add(termBox);
            toolbar.Controls.Add(studentLabel);
            toolbar.Controls.Add(studentBox);
            toolbar.Controls.Add(previewButton);
            toolbar.Controls.Add(printButton);

            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = true
            };

            AppTheme.StyleDataGrid(grid);
            grid.DataBindingComplete += (sender, args) =>
            {
                foreach (DataGridViewColumn column in grid.Columns)
                {
                    column.SortMode = DataGridViewColumnSortMode.NotSortable;

                    if (column.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase))
                    {
                        column.Visible = false;
                    }
                }
            };

            emptyLabel = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = AppTheme.Font(9.5f),
                ForeColor = AppTheme.TextMuted,
                Padding = new Padding(24),
                Text = "Choose a report to preview.",
                Visible = false
            };

            CardPanel card = new CardPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0),
                Radius = 12,
                Margin = new Padding(0)
            };

            card.Controls.Add(grid);
            card.Controls.Add(emptyLabel);

            descriptionLabel = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 42,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = AppTheme.Font(8.25f),
                ForeColor = AppTheme.TextMuted,
                Padding = new Padding(2, 0, 0, 0),
                Text = string.Empty
            };

            Controls.Add(card);
            Controls.Add(descriptionLabel);
            Controls.Add(toolbar);
            Controls.Add(header);

            Load += (sender, args) => Reload();
        }

        private static Label CreateLabel(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = AppTheme.Font(8.5f, FontStyle.Bold),
                ForeColor = AppTheme.Text,
                Margin = new Padding(0, 22, 8, 0)
            };
        }

        private static ComboBox CreateCombo(int width)
        {
            return new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.Font(9.5f),
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.Text,
                Width = width,
                Margin = new Padding(0, 17, 18, 0)
            };
        }

        private static RoundedButton CreateButton(string text, ButtonVariant variant)
        {
            return new RoundedButton
            {
                Text = text,
                Variant = variant,
                Width = 132,
                Height = 38,
                Margin = new Padding(0, 15, 8, 0)
            };
        }

        private void Reload()
        {
            loading = true;

            try
            {
                BuildReports();
                LoadTerms();
                LoadStudents();
            }
            finally
            {
                loading = false;
            }

            ApplyReportSelection();
        }

        private void BuildReports()
        {
            if (reports.Count > 0)
            {
                return;
            }

            reports.Add(new ReportOption
            {
                Key = "enrollment",
                Title = "Enrollment summary by section",
                Description = "Every section in the term with its instructor, enrolled count, capacity, and units."
            });

            reports.Add(new ReportOption
            {
                Key = "grades",
                Title = "Grade summary by section",
                Description = "Encoded ratings, class average, and pass/fail counts for each section."
            });

            reports.Add(new ReportOption
            {
                Key = "attendance",
                Title = "Attendance summary by section",
                Description = "Sessions recorded per section, grouped into present, late, excused, and absent."
            });

            reports.Add(new ReportOption
            {
                Key = "without-enrollment",
                Title = "Students without an enrollment",
                Description = "Active students who have no enrolled subjects in the selected term.",
                AdministratorOnly = true
            });

            reports.Add(new ReportOption
            {
                Key = "without-instructor",
                Title = "Sections without an instructor",
                Description = "Sections that still need a faculty assignment before classes start.",
                AdministratorOnly = true
            });

            reports.Add(new ReportOption
            {
                Key = "student-record",
                Title = "Student academic record",
                Description = "All completed and in-progress subjects for one student, with ratings and remarks."
            });

            foreach (ReportOption report in reports)
            {
                if (report.AdministratorOnly && AppSession.Current != null && AppSession.Current.IsInstructor)
                {
                    continue;
                }

                visibleReports.Add(report);
                reportBox.Items.Add(report.Title);
            }

            if (reportBox.Items.Count > 0)
            {
                reportBox.SelectedIndex = 0;
            }
        }

        private void LoadTerms()
        {
            termBox.Items.Clear();
            terms.Clear();

            DataTable table = termRepository.GetLookups();
            int selected = 0;

            foreach (DataRow row in table.Rows)
            {
                FieldChoice choice = new FieldChoice(SqlHelper.AsInt(row["Id"]), SqlHelper.AsString(row["Label"]));

                if (Convert.ToBoolean(row["IsActive"]))
                {
                    selected = terms.Count;
                }

                terms.Add(choice);
                termBox.Items.Add(choice);
            }

            if (termBox.Items.Count > 0)
            {
                termBox.SelectedIndex = selected;
            }
        }

        private void LoadStudents()
        {
            studentBox.Items.Clear();
            students.Clear();

            bool scopedToInstructor = InstructorScope != -1;
            DataTable table = scopedToInstructor
                ? studentRepository.GetAll(string.Empty, null, null, "Active", InstructorScope)
                : studentRepository.GetLookups();

            foreach (DataRow row in table.Rows)
            {
                string label = scopedToInstructor
                    ? SqlHelper.AsString(row["StudentNo"]) + " — " + SqlHelper.AsString(row["Student"])
                    : SqlHelper.AsString(row["Label"]);

                FieldChoice choice = new FieldChoice(SqlHelper.AsInt(row["Id"]), label);
                students.Add(choice);
                studentBox.Items.Add(choice);
            }

            if (studentBox.Items.Count > 0)
            {
                studentBox.SelectedIndex = 0;
            }
        }

        private ReportOption SelectedReport
        {
            get
            {
                int index = reportBox.SelectedIndex;
                return index >= 0 && index < visibleReports.Count ? visibleReports[index] : null;
            }
        }

        private void ApplyReportSelection()
        {
            if (loading)
            {
                return;
            }

            ReportOption report = SelectedReport;
            bool isStudentRecord = report != null && report.Key == "student-record";
            bool needsTerm = report != null && report.Key != "student-record";

            termLabel.Visible = needsTerm;
            termBox.Visible = needsTerm;
            studentLabel.Visible = isStudentRecord;
            studentBox.Visible = isStudentRecord;

            if (report != null)
            {
                descriptionLabel.Text = report.Description;
            }

            LoadReport();
        }

        private int SelectedTermId
        {
            get
            {
                FieldChoice choice = termBox.SelectedItem as FieldChoice;
                return choice == null ? 0 : Convert.ToInt32(choice.Value);
            }
        }

        private int? SelectedStudentId
        {
            get
            {
                FieldChoice choice = studentBox.SelectedItem as FieldChoice;
                return choice == null ? (int?)null : Convert.ToInt32(choice.Value);
            }
        }

        /// <summary>
        /// Administrators see every section (-1). Instructors only see their own
        /// sections; an unlinked instructor account sees none.
        /// </summary>
        private static int InstructorScope
        {
            get
            {
                AppSession session = AppSession.Current;

                if (session == null || !session.IsInstructor)
                {
                    return -1;
                }

                return session.InstructorId ?? 0;
            }
        }

        private void LoadReport()
        {
            ReportOption report = SelectedReport;

            if (report == null)
            {
                return;
            }

            try
            {
                UseWaitCursor = true;

                if (report.Key == "student-record")
                {
                    if (!SelectedStudentId.HasValue)
                    {
                        reportTable = new DataTable();
                        reportTitle = report.Title;
                        reportSubtitle = "No student selected";
                    }
                    else
                    {
                        int studentId = SelectedStudentId.Value;
                        DataRow profile = studentRepository.GetProfile(studentId);

                        reportTable = repository.GetStudentRecord(studentId);
                        reportTitle = report.Title;
                        reportSubtitle = profile == null
                            ? string.Empty
                            : SqlHelper.AsString(profile["StudentNo"]) + " · " +
                              SqlHelper.AsString(profile["FirstName"]) + " " + SqlHelper.AsString(profile["LastName"]) +
                              " · " + SqlHelper.AsString(profile["Program"]);
                    }
                }
                else
                {
                    if (SelectedTermId == 0)
                    {
                        reportTable = new DataTable();
                        reportTitle = report.Title;
                        reportSubtitle = "No term selected";
                    }
                    else
                    {
                        DataRow term = repository.GetTerm(SelectedTermId);

                        reportTitle = report.Title;
                        reportSubtitle = term == null
                            ? string.Empty
                            : "AY " + SqlHelper.AsString(term["SchoolYear"]) + " · " + SqlHelper.AsString(term["Semester"]);

                        switch (report.Key)
                        {
                            case "grades":
                                reportTable = repository.GetGradeSummary(SelectedTermId, InstructorScope);
                                break;
                            case "attendance":
                                reportTable = repository.GetAttendanceSummary(SelectedTermId, InstructorScope);
                                break;
                            case "without-enrollment":
                                reportTable = repository.GetStudentsWithoutEnrollment(SelectedTermId);
                                break;
                            case "without-instructor":
                                reportTable = repository.GetSectionsWithoutInstructor(SelectedTermId);
                                break;
                            default:
                                reportTable = repository.GetEnrollmentSummary(SelectedTermId, InstructorScope);
                                break;
                        }
                    }
                }

                PresentReport();
            }
            catch (Exception exception)
            {
                Ui.ShowDataError(this, "The report could not be loaded.", exception);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private void PresentReport()
        {
            if (reportTable == null)
            {
                reportTable = new DataTable();
            }

            grid.DataSource = reportTable;

            bool hasRows = reportTable.Rows.Count > 0;
            grid.Visible = hasRows;
            emptyLabel.Visible = !hasRows;
            emptyLabel.Text = "No records match this report for the selected filters.";

            statusLabel.Text = hasRows
                ? string.Format("{0} {1}", reportTable.Rows.Count, reportTable.Rows.Count == 1 ? "row" : "rows")
                : "No rows";

            previewButton.Enabled = hasRows;
            printButton.Enabled = hasRows;
        }

        private void ShowPreview()
        {
            using (PrintDocument document = BuildDocument())
            using (PrintPreviewDialog preview = new PrintPreviewDialog
            {
                Document = document,
                Width = 960,
                Height = 720,
                UseAntiAlias = true,
                Text = "Print preview — " + reportTitle
            })
            {
                preview.ShowDialog(this);
            }
        }

        private void PrintReport()
        {
            using (PrintDocument document = BuildDocument())
            using (PrintDialog dialog = new PrintDialog
            {
                Document = document,
                UseEXDialog = true
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    document.Print();
                    statusLabel.Text = "Sent to printer " + DateTime.Now.ToString("h:mm tt");
                }
                catch (Exception exception)
                {
                    Ui.ShowDataError(this, "The report could not be printed.", exception);
                }
            }
        }

        private PrintDocument BuildDocument()
        {
            TablePrinter printer = new TablePrinter(reportTitle, reportSubtitle, reportTable);

            PrintDocument document = new PrintDocument();
            document.DocumentName = reportTitle;
            document.DefaultPageSettings.Margins = new Margins(60, 60, 60, 60);
            document.PrintPage += printer.PrintPage;

            return document;
        }

        /// <summary>
        /// Draws a report table over as many pages as needed, repeating the
        /// title and column headers on every page.
        /// </summary>
        private sealed class TablePrinter
        {
            private readonly string title;
            private readonly string subtitle;
            private readonly DataTable table;
            private readonly int[] widths;
            private int nextRow;
            private int pageNumber;

            public TablePrinter(string title, string subtitle, DataTable table)
            {
                this.title = title;
                this.subtitle = subtitle;
                this.table = table ?? new DataTable();
                widths = BuildWidths(this.table);
            }

            public void PrintPage(object sender, PrintPageEventArgs e)
            {
                Graphics graphics = e.Graphics;
                Rectangle bounds = e.MarginBounds;
                pageNumber++;

                float y = bounds.Top;
                using (Font titleFont = new Font("Century Gothic", 14f, FontStyle.Bold))
                using (Font subtitleFont = new Font("Century Gothic", 9f))
                using (Font headerFont = new Font("Century Gothic", 8f, FontStyle.Bold))
                using (Font bodyFont = new Font("Century Gothic", 8f))
                using (Pen line = new Pen(Color.FromArgb(200, 210, 222), 1f))
                using (SolidBrush headerBrush = new SolidBrush(Color.FromArgb(238, 243, 249)))
                using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(36, 52, 71)))
                using (SolidBrush mutedBrush = new SolidBrush(Color.FromArgb(113, 128, 150)))
                {
                    graphics.DrawString(title, titleFont, textBrush, bounds.Left, y);
                    y += titleFont.GetHeight(graphics) + 2;

                    if (!string.IsNullOrEmpty(subtitle))
                    {
                        graphics.DrawString(subtitle, subtitleFont, mutedBrush, bounds.Left, y);
                        y += subtitleFont.GetHeight(graphics) + 2;
                    }

                    graphics.DrawString(
                        "Generated " + DateTime.Now.ToString("MMM d, yyyy h:mm tt"),
                        subtitleFont,
                        mutedBrush,
                        bounds.Left,
                        y);
                    y += subtitleFont.GetHeight(graphics) + 8;

                    graphics.DrawLine(line, bounds.Left, y, bounds.Right, y);
                    y += 6;

                    float headerHeight = 22f;
                    graphics.FillRectangle(headerBrush, bounds.Left, y, bounds.Width, headerHeight);
                    DrawRow(graphics, headerFont, textBrush, bounds, y, true);
                    y += headerHeight;
                    graphics.DrawLine(line, bounds.Left, y, bounds.Right, y);

                    if (table.Rows.Count == 0)
                    {
                        y += 10;
                        graphics.DrawString("No records to report.", bodyFont, mutedBrush, bounds.Left + 6, y);
                        e.HasMorePages = false;
                        DrawFooter(graphics, bodyFont, mutedBrush, bounds);
                        return;
                    }

                    float rowHeight = 20f;
                    float bottom = bounds.Bottom - 24f;

                    while (nextRow < table.Rows.Count)
                    {
                        if (y + rowHeight > bottom)
                        {
                            e.HasMorePages = true;
                            DrawFooter(graphics, bodyFont, mutedBrush, bounds);
                            return;
                        }

                        DrawRow(graphics, bodyFont, textBrush, bounds, y, false);
                        y += rowHeight;
                        nextRow++;

                        if (nextRow % 2 == 0)
                        {
                            graphics.DrawLine(line, bounds.Left, y, bounds.Right, y);
                        }
                    }

                    e.HasMorePages = false;
                    DrawFooter(graphics, bodyFont, mutedBrush, bounds);
                }
            }

            private void DrawFooter(Graphics graphics, Font font, Brush brush, Rectangle bounds)
            {
                string text = "Page " + pageNumber;
                SizeF size = graphics.MeasureString(text, font);

                graphics.DrawString(
                    text,
                    font,
                    brush,
                    bounds.Right - size.Width,
                    bounds.Bottom + 4);
            }

            private void DrawRow(Graphics graphics, Font font, Brush brush, Rectangle bounds, float y, bool header)
            {
                float x = bounds.Left;
                using (StringFormat format = new StringFormat
                {
                    Trimming = StringTrimming.EllipsisCharacter,
                    FormatFlags = StringFormatFlags.NoWrap,
                    LineAlignment = StringAlignment.Center
                })
                {
                    for (int index = 0; index < table.Columns.Count; index++)
                    {
                        int width = widths[index];
                        string text = header
                            ? table.Columns[index].ColumnName
                            : FormatValue(table.Rows[nextRow][index]);

                        RectangleF cell = new RectangleF(x + 6, y, width - 10, header ? 22f : 20f);
                        graphics.DrawString(text, font, brush, cell, format);

                        x += width;
                    }
                }
            }

            private static string FormatValue(object value)
            {
                if (value == null || value == DBNull.Value)
                {
                    return string.Empty;
                }

                decimal number;

                if (value is decimal && decimal.TryParse(Convert.ToString(value), out number))
                {
                    return number.ToString("0.##");
                }

                return Convert.ToString(value);
            }

            private static int[] BuildWidths(DataTable table)
            {
                int count = Math.Max(1, table.Columns.Count);
                int[] weights = new int[count];
                int total = 0;

                for (int index = 0; index < count; index++)
                {
                    int longest = table.Columns[index].ColumnName.Length;

                    foreach (DataRow row in table.Rows)
                    {
                        int length = FormatValue(row[index]).Length;

                        if (length > longest)
                        {
                            longest = length;
                        }
                    }

                    weights[index] = Math.Max(4, Math.Min(38, longest));
                    total += weights[index];
                }

                int[] widths = new int[count];
                const int printableWidth = 690;

                for (int index = 0; index < count; index++)
                {
                    widths[index] = Math.Max(40, (int)((printableWidth / (float)total) * weights[index]));
                }

                return widths;
            }
        }
    }
}
