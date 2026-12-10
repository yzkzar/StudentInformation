using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using StudentInformation.Data;
using StudentInformation.Data.Repositories;
using StudentInformation.UI.Common;
using StudentInformation.UI.Theme;

namespace StudentInformation.UI.Grades
{
    internal sealed class GradesPage : UserControl
    {
        private readonly GradeRepository repository = new GradeRepository();
        private readonly SectionRepository sectionRepository = new SectionRepository();
        private readonly TermRepository termRepository = new TermRepository();
        private readonly ComboBox termBox;
        private readonly ComboBox sectionBox;
        private readonly DataGridView grid;
        private readonly Label statusLabel;
        private readonly Label summaryLabel;
        private readonly RoundedButton saveButton;
        private readonly RoundedButton submitButton;
        private readonly RoundedButton reopenButton;
        private bool loading;
        private bool locked;

        public GradesPage()
        {
            BackColor = AppTheme.PageBackground;
            Font = AppTheme.Font(9.75f);
            Dock = DockStyle.Fill;

            Panel header = new Panel { Dock = DockStyle.Top, Height = 84, BackColor = AppTheme.PageBackground };
            Label title = new Label
            {
                Text = "Grades",
                AutoSize = true,
                Font = AppTheme.Font(19f, FontStyle.Bold),
                ForeColor = AppTheme.Navy,
                Location = new Point(0, 0)
            };
            Label subtitle = new Label
            {
                Text = "Encode midterm and final ratings. The final rating is 30% midterm and 70% final; 75 is passing.",
                AutoSize = false,
                Font = AppTheme.Font(9f),
                ForeColor = AppTheme.TextMuted,
                Location = new Point(2, 34),
                Size = new Size(720, 36)
            };
            header.Controls.Add(title);
            header.Controls.Add(subtitle);

            TableLayoutPanel toolbar = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 60,
                ColumnCount = 8,
                RowCount = 1,
                BackColor = AppTheme.PageBackground
            };

            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56f));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180f));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62f));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 290f));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 106f));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 106f));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 106f));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

            Label termLabel = CreateToolbarLabel("Term");
            termBox = CreateCombo();
            termBox.SelectedIndexChanged += (sender, args) => LoadSections();

            Label sectionLabel = CreateToolbarLabel("Section");
            sectionBox = CreateCombo();
            sectionBox.SelectedIndexChanged += (sender, args) => LoadSheet();

            saveButton = CreateToolbarButton("Save drafts", ButtonVariant.Primary);
            submitButton = CreateToolbarButton("Submit", ButtonVariant.Secondary);
            reopenButton = CreateToolbarButton("Reopen", ButtonVariant.Ghost);

            saveButton.Click += (sender, args) => SaveSheet();
            submitButton.Click += (sender, args) => SubmitSheet();
            reopenButton.Click += (sender, args) => ReopenSheet();

            toolbar.Controls.Add(termLabel, 0, 0);
            toolbar.Controls.Add(termBox, 1, 0);
            toolbar.Controls.Add(sectionLabel, 2, 0);
            toolbar.Controls.Add(sectionBox, 3, 0);
            toolbar.Controls.Add(saveButton, 4, 0);
            toolbar.Controls.Add(submitButton, 5, 0);
            toolbar.Controls.Add(reopenButton, 6, 0);

            statusLabel = new Label
            {
                TextAlign = ContentAlignment.MiddleRight,
                Font = AppTheme.Font(8f),
                ForeColor = AppTheme.TextMuted,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(800, 8),
                Size = new Size(200, 20)
            };

            header.Controls.Add(statusLabel);
            header.Resize += (sender, args) =>
                statusLabel.Location = new Point(Math.Max(0, header.ClientSize.Width - statusLabel.Width - 4), 8);

            grid = new DataGridView { Dock = DockStyle.Fill };
            AppTheme.StyleDataGrid(grid);
            grid.ReadOnly = false;
            grid.AutoGenerateColumns = false;
            BuildColumns();

            CardPanel card = new CardPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0),
                Radius = 12,
                Margin = new Padding(0, 0, 0, 10)
            };
            card.Controls.Add(grid);

            CardPanel summaryCard = new CardPanel
            {
                Dock = DockStyle.Bottom,
                Height = 62,
                Padding = new Padding(18, 10, 18, 10),
                Radius = 12,
                Margin = new Padding(0)
            };

            summaryLabel = new Label
            {
                Dock = DockStyle.Fill,
                Font = AppTheme.Font(9f),
                ForeColor = AppTheme.Text,
                TextAlign = ContentAlignment.MiddleLeft,
                Text = "Select a section to see class results."
            };

            summaryCard.Controls.Add(summaryLabel);

            Controls.Add(card);
            Controls.Add(summaryCard);
            Controls.Add(toolbar);
            Controls.Add(header);

            Load += (sender, args) =>
            {
                LoadTerms();
                LoadSections();
            };
        }

        private static Label CreateToolbarLabel(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = AppTheme.Font(8.5f, FontStyle.Bold),
                ForeColor = AppTheme.Text
            };
        }

        private static ComboBox CreateCombo()
        {
            return new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.Font(9.5f),
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.Text,
                Margin = new Padding(0, 12, 12, 12)
            };
        }

        private static RoundedButton CreateToolbarButton(string text, ButtonVariant variant)
        {
            return new RoundedButton
            {
                Text = text,
                Variant = variant,
                Height = 38,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 10, 8, 10)
            };
        }

        private void BuildColumns()
        {
            grid.Columns.Clear();

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "EnrollmentDetailId",
                DataPropertyName = "EnrollmentDetailId",
                Visible = false
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "StudentNo",
                DataPropertyName = "StudentNo",
                HeaderText = "Student no.",
                ReadOnly = true,
                FillWeight = 20
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Student",
                DataPropertyName = "Student",
                HeaderText = "Student",
                ReadOnly = true,
                FillWeight = 42
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Midterm",
                DataPropertyName = "Midterm",
                HeaderText = "Midterm",
                FillWeight = 14
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Final",
                DataPropertyName = "Final",
                HeaderText = "Final",
                FillWeight = 14
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FinalRating",
                DataPropertyName = "FinalRating",
                HeaderText = "Final rating",
                ReadOnly = true,
                FillWeight = 16
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Remarks",
                DataPropertyName = "Remarks",
                HeaderText = "Remarks",
                ReadOnly = true,
                FillWeight = 14
            });

            grid.CellValidating += Grid_CellValidating;
            grid.CellEndEdit += Grid_CellEndEdit;
            grid.DataError += (sender, args) => args.ThrowException = false;
        }

        private void Grid_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            string column = grid.Columns[e.ColumnIndex].Name;

            if (column != "Midterm" && column != "Final")
            {
                return;
            }

            string text = Convert.ToString(e.FormattedValue).Trim();

            if (text.Length == 0)
            {
                return;
            }

            decimal value;

            if (!decimal.TryParse(text, out value) || value < 0m || value > 100m)
            {
                e.Cancel = true;
                grid.Rows[e.RowIndex].ErrorText = "Enter a rating from 0 to 100, or leave it blank.";
            }
        }

        private void Grid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = grid.Rows[e.RowIndex];
            row.ErrorText = string.Empty;

            decimal? midterm = ParseNullable(row.Cells["Midterm"].Value);
            decimal? final = ParseNullable(row.Cells["Final"].Value);
            decimal? rating = AcademicRules.ComputeFinalRating(midterm, final);

            row.Cells["FinalRating"].Value = rating.HasValue ? (object)rating.Value : DBNull.Value;
            row.Cells["Remarks"].Value = AcademicRules.GradeRemarks(rating) ?? (object)DBNull.Value;
        }

        private static decimal? ParseNullable(object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return null;
            }

            string text = Convert.ToString(value).Trim();
            decimal parsed;

            if (text.Length == 0 || !decimal.TryParse(text, out parsed))
            {
                return null;
            }

            return parsed;
        }

        private void LoadTerms()
        {
            loading = true;

            try
            {
                termBox.Items.Clear();
                DataTable table = termRepository.GetLookups();
                int selectedIndex = 0;

                foreach (DataRow row in table.Rows)
                {
                    if (Convert.ToBoolean(row["IsActive"]))
                    {
                        selectedIndex = termBox.Items.Count;
                    }

                    termBox.Items.Add(new FieldChoice(SqlHelper.AsInt(row["Id"]), SqlHelper.AsString(row["Label"])));
                }

                if (termBox.Items.Count > 0)
                {
                    termBox.SelectedIndex = selectedIndex;
                }
            }
            finally
            {
                loading = false;
            }
        }

        private void LoadSections()
        {
            if (loading)
            {
                return;
            }

            loading = true;

            try
            {
                sectionBox.Items.Clear();
                FieldChoice term = termBox.SelectedItem as FieldChoice;

                if (term == null)
                {
                    return;
                }

                int? instructorId = AppSession.Current != null && AppSession.Current.IsInstructor
                    ? AppSession.Current.InstructorId
                    : null;

                DataTable table = sectionRepository.GetLookups(Convert.ToInt32(term.Value), instructorId);

                foreach (DataRow row in table.Rows)
                {
                    sectionBox.Items.Add(new FieldChoice(SqlHelper.AsInt(row["Id"]), SqlHelper.AsString(row["Label"])));
                }

                if (sectionBox.Items.Count > 0)
                {
                    sectionBox.SelectedIndex = 0;
                }
                else
                {
                    grid.DataSource = null;
                    summaryLabel.Text = "No sections for this term.";
                }
            }
            finally
            {
                loading = false;
                LoadSheet();
            }
        }

        private void LoadSheet()
        {
            if (loading)
            {
                return;
            }

            FieldChoice section = sectionBox.SelectedItem as FieldChoice;

            if (section == null)
            {
                return;
            }

            try
            {
                int sectionId = Convert.ToInt32(section.Value);
                DataTable table = repository.GetSheet(sectionId);
                grid.DataSource = table;
                locked = repository.IsLocked(sectionId);

                grid.ReadOnly = locked;
                saveButton.Enabled = !locked;
                submitButton.Enabled = !locked;
                reopenButton.Enabled = locked && AppSession.Current != null && AppSession.Current.IsAdministrator;

                statusLabel.Text = locked ? "Submitted · read-only" : "Draft";

                foreach (DataGridViewRow row in grid.Rows)
                {
                    DataRowView view = row.DataBoundItem as DataRowView;

                    if (view != null)
                    {
                        row.Cells["FinalRating"].Value = view.Row["FinalRating"] == DBNull.Value
                            ? (object)DBNull.Value
                            : view.Row["FinalRating"];
                        row.Cells["Remarks"].Value = view.Row["Remarks"] == DBNull.Value
                            ? (object)DBNull.Value
                            : view.Row["Remarks"];
                    }
                }

                LoadSummary(sectionId);
            }
            catch (Exception exception)
            {
                Ui.ShowDataError(this, "The grade sheet could not be loaded.", exception);
            }
        }

        private void LoadSummary(int sectionId)
        {
            DataRow summary = repository.GetClassSummary(sectionId);

            if (summary == null)
            {
                summaryLabel.Text = "No grade records yet.";
                return;
            }

            int encoded = SqlHelper.AsInt(summary["Ratings encoded"]);
            int passed = SqlHelper.AsInt(summary["Passed"]);
            int failed = SqlHelper.AsInt(summary["Failed"]);
            decimal average = SqlHelper.AsNullableDecimal(summary["Class average"]) ?? 0m;

            if (encoded == 0)
            {
                summaryLabel.Text = "No final ratings yet. Save drafts as the term progresses.";
                return;
            }

            int rate = (int)Math.Round((passed / (double)encoded) * 100);
            summaryLabel.Text = string.Format(
                "Class average {0:0.00}  ·  {1} of {2} passed ({3}%)  ·  {4} failed",
                average,
                passed,
                encoded,
                rate,
                failed);
        }

        private void SaveSheet()
        {
            FieldChoice section = sectionBox.SelectedItem as FieldChoice;

            if (section == null || grid.DataSource == null)
            {
                return;
            }

            List<GradeEntry> entries = new List<GradeEntry>();

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                DataRowView view = row.DataBoundItem as DataRowView;

                if (view == null)
                {
                    continue;
                }

                entries.Add(new GradeEntry
                {
                    EnrollmentDetailId = SqlHelper.AsInt(view.Row["EnrollmentDetailId"]),
                    Midterm = ParseNullable(row.Cells["Midterm"].Value),
                    Final = ParseNullable(row.Cells["Final"].Value)
                });
            }

            try
            {
                repository.SaveSheet(
                    Convert.ToInt32(section.Value),
                    entries,
                    AppSession.Current == null ? "registrar" : AppSession.Current.Username);

                LoadSheet();
                statusLabel.Text = "Drafts saved " + DateTime.Now.ToString("h:mm tt");
            }
            catch (Exception exception)
            {
                Ui.ShowDataError(this, "The grades could not be saved.", exception);
            }
        }

        private void SubmitSheet()
        {
            FieldChoice section = sectionBox.SelectedItem as FieldChoice;

            if (section == null || grid.DataSource == null)
            {
                return;
            }

            List<string> incomplete = new List<string>();

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                DataRowView view = row.DataBoundItem as DataRowView;

                if (view == null)
                {
                    continue;
                }

                if (ParseNullable(row.Cells["Midterm"].Value) == null || ParseNullable(row.Cells["Final"].Value) == null)
                {
                    incomplete.Add(Convert.ToString(view.Row["Student"]));
                }
            }

            if (incomplete.Count > 0)
            {
                Ui.ShowInfo(
                    this,
                    "Complete both the midterm and final rating for every student before submitting. Missing: " +
                    string.Join(", ", incomplete.ToArray()) + ".",
                    "Incomplete grade sheet");
                return;
            }

            if (!Ui.Confirm(this, "Submit this grade sheet? It becomes read-only until a registrar reopens it.", "Submit grades"))
            {
                return;
            }

            try
            {
                repository.Submit(
                    Convert.ToInt32(section.Value),
                    AppSession.Current == null ? "registrar" : AppSession.Current.Username);

                LoadSheet();
            }
            catch (Exception exception)
            {
                Ui.ShowDataError(this, "The grade sheet could not be submitted.", exception);
            }
        }

        private void ReopenSheet()
        {
            FieldChoice section = sectionBox.SelectedItem as FieldChoice;

            if (section == null)
            {
                return;
            }

            if (!Ui.Confirm(this, "Reopen this submitted grade sheet for editing?", "Reopen grades"))
            {
                return;
            }

            try
            {
                repository.Reopen(Convert.ToInt32(section.Value));
                LoadSheet();
            }
            catch (Exception exception)
            {
                Ui.ShowDataError(this, "The grade sheet could not be reopened.", exception);
            }
        }
    }
}
