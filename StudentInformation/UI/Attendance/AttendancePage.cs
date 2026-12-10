using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using StudentInformation.Data;
using StudentInformation.Data.Repositories;
using StudentInformation.UI.Common;
using StudentInformation.UI.Theme;

namespace StudentInformation.UI.Attendance
{
    internal sealed class AttendancePage : UserControl
    {
        private readonly AttendanceRepository repository = new AttendanceRepository();
        private readonly SectionRepository sectionRepository = new SectionRepository();
        private readonly TermRepository termRepository = new TermRepository();
        private readonly ComboBox termBox;
        private readonly ComboBox sectionBox;
        private readonly DateTimePicker datePicker;
        private readonly DataGridView grid;
        private readonly DataGridView summaryGrid;
        private readonly Label statusLabel;
        private readonly Label summaryLabel;
        private readonly RoundedButton saveButton;
        private bool loading;
        private bool saving;
        private bool dirty;
        private int appliedTermIndex = -1;
        private int appliedSectionIndex = -1;
        private DateTime appliedDate = DateTime.Today;

        public AttendancePage()
        {
            BackColor = AppTheme.PageBackground;
            Font = AppTheme.Font(9.75f);
            Dock = DockStyle.Fill;

            Panel header = new Panel { Dock = DockStyle.Top, Height = 84, BackColor = AppTheme.PageBackground };
            Label title = new Label
            {
                Text = "Attendance",
                AutoSize = true,
                Font = AppTheme.Font(19f, FontStyle.Bold),
                ForeColor = AppTheme.Navy,
                Location = new Point(0, 0)
            };
            Label subtitle = new Label
            {
                Text = "Record one meeting at a time. The term-to-date summary updates after each save.",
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
                ColumnCount = 9,
                RowCount = 1,
                BackColor = AppTheme.PageBackground
            };

            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14f));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32f));

            Label termLabel = CreateToolbarLabel("Term");
            termBox = CreateCombo(150);
            termBox.SelectedIndexChanged += (sender, args) => ChangeTerm();

            Label sectionLabel = CreateToolbarLabel("Section");
            sectionBox = CreateCombo(220);
            sectionBox.SelectedIndexChanged += (sender, args) => ChangeSection();

            Label dateLabel = CreateToolbarLabel("Date");
            datePicker = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "MMM d, yyyy",
                Font = AppTheme.Font(9.5f),
                AutoSize = true,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                MinimumSize = new Size(150, 0),
                Margin = new Padding(0, 0, 12, 0),
                MaxDate = DateTime.Today
            };
            datePicker.ValueChanged += (sender, args) => ChangeDate();

            RoundedButton refreshButton = CreateToolbarButton("Refresh", ButtonVariant.Ghost);
            refreshButton.Click += (sender, args) => RefreshSheet();

            saveButton = CreateToolbarButton("Save sheet", ButtonVariant.Primary);
            saveButton.Click += (sender, args) => SaveSheet();

            statusLabel = new Label
            {
                TextAlign = ContentAlignment.MiddleRight,
                Font = AppTheme.Font(8f),
                ForeColor = AppTheme.TextMuted,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(700, 8),
                Size = new Size(240, 20)
            };

            header.Controls.Add(statusLabel);
            header.Resize += (sender, args) =>
                statusLabel.Location = new Point(Math.Max(0, header.ClientSize.Width - statusLabel.Width - 4), 8);

            toolbar.Controls.Add(termLabel, 0, 0);
            toolbar.Controls.Add(termBox, 1, 0);
            toolbar.Controls.Add(sectionLabel, 2, 0);
            toolbar.Controls.Add(sectionBox, 3, 0);
            toolbar.Controls.Add(dateLabel, 4, 0);
            toolbar.Controls.Add(datePicker, 5, 0);
            toolbar.Controls.Add(refreshButton, 6, 0);
            toolbar.Controls.Add(saveButton, 7, 0);

            grid = new DataGridView { Dock = DockStyle.Fill };
            AppTheme.StyleDataGrid(grid);
            grid.ReadOnly = false;
            grid.AutoGenerateColumns = false;
            BuildColumns();

            CardPanel entryCard = new CardPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0),
                Radius = 12,
                Margin = new Padding(0, 0, 0, 10)
            };
            entryCard.Controls.Add(grid);

            summaryGrid = new DataGridView { Dock = DockStyle.Fill };
            AppTheme.StyleDataGrid(summaryGrid);

            CardPanel summaryCard = new CardPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                Radius = 12,
                Margin = new Padding(0)
            };

            TableLayoutPanel summaryLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0),
                BackColor = AppTheme.Surface
            };
            summaryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
            summaryLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            summaryLabel = new Label
            {
                Text = "Term-to-date summary",
                Dock = DockStyle.Fill,
                Font = AppTheme.Font(10f, FontStyle.Bold),
                ForeColor = AppTheme.Navy,
                Margin = new Padding(0)
            };

            summaryLayout.Controls.Add(summaryLabel, 0, 0);
            summaryLayout.Controls.Add(summaryGrid, 0, 1);
            summaryCard.Controls.Add(summaryLayout);

            TableLayoutPanel body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = AppTheme.PageBackground
            };
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 196f));
            body.Controls.Add(entryCard, 0, 0);
            body.Controls.Add(summaryCard, 0, 1);

            Controls.Add(body);
            Controls.Add(toolbar);
            Controls.Add(header);

            Load += (sender, args) =>
            {
                LoadTerms();
                ReloadSections();
            };
        }

        private static Label CreateToolbarLabel(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Font = AppTheme.Font(8.5f, FontStyle.Bold),
                ForeColor = AppTheme.Text,
                Margin = new Padding(0, 0, 8, 0)
            };
        }

        private static ComboBox CreateCombo(int minimumWidth)
        {
            return new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.Font(9.5f),
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.Text,
                AutoSize = true,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                MinimumSize = new Size(minimumWidth, 0),
                Margin = new Padding(0, 0, 12, 0)
            };
        }

        private static RoundedButton CreateToolbarButton(string text, ButtonVariant variant)
        {
            return new RoundedButton
            {
                Text = text,
                Variant = variant,
                Height = 38,
                MinimumSize = new Size(84, 38),
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowOnly,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 0, 8, 0)
            };
        }

        private bool ConfirmDiscard()
        {
            return !dirty || Ui.Confirm(this, "Discard the unsaved values on this sheet?", "Unsaved changes");
        }

        private void RestoreComboSelection(ComboBox combo, int index)
        {
            if (index < 0 || index >= combo.Items.Count)
            {
                return;
            }

            loading = true;

            try
            {
                combo.SelectedIndex = index;
            }
            finally
            {
                loading = false;
            }
        }

        private void ChangeTerm()
        {
            if (loading)
            {
                return;
            }

            if (!ConfirmDiscard())
            {
                RestoreComboSelection(termBox, appliedTermIndex);
                return;
            }

            LoadSections();
        }

        private void ChangeSection()
        {
            if (loading)
            {
                return;
            }

            if (!ConfirmDiscard())
            {
                RestoreComboSelection(sectionBox, appliedSectionIndex);
                return;
            }

            LoadSheet();
        }

        private void ChangeDate()
        {
            if (loading)
            {
                return;
            }

            if (!ConfirmDiscard())
            {
                loading = true;

                try
                {
                    datePicker.Value = appliedDate;
                }
                finally
                {
                    loading = false;
                }

                return;
            }

            LoadSheet();
        }

        private void RefreshSheet()
        {
            if (!ConfirmDiscard())
            {
                return;
            }

            LoadSheet();
        }

        private void Grid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (loading || e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            string column = grid.Columns[e.ColumnIndex].Name;

            if (column == "Status" || column == "Remarks")
            {
                dirty = true;
            }
        }

        private void Grid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (!grid.IsCurrentCellDirty || grid.CurrentCell == null || grid.CurrentCell.ColumnIndex < 0)
            {
                return;
            }

            DataGridViewComboBoxColumn column = grid.Columns[grid.CurrentCell.ColumnIndex] as DataGridViewComboBoxColumn;

            if (column != null)
            {
                grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void BuildColumns()
        {
            grid.Columns.Clear();

            DataGridViewTextBoxColumn number = new DataGridViewTextBoxColumn
            {
                Name = "StudentNo",
                DataPropertyName = "StudentNo",
                HeaderText = "Student no.",
                ReadOnly = true,
                FillWeight = 22
            };

            DataGridViewTextBoxColumn name = new DataGridViewTextBoxColumn
            {
                Name = "Student",
                DataPropertyName = "Student",
                HeaderText = "Student",
                ReadOnly = true,
                FillWeight = 42
            };

            DataGridViewComboBoxColumn status = new DataGridViewComboBoxColumn
            {
                Name = "Status",
                DataPropertyName = "Status",
                HeaderText = "Status",
                FillWeight = 18,
                FlatStyle = FlatStyle.Flat
            };

            status.Items.AddRange(AcademicRules.AttendanceStatuses);

            DataGridViewTextBoxColumn remarks = new DataGridViewTextBoxColumn
            {
                Name = "Remarks",
                DataPropertyName = "Remarks",
                HeaderText = "Remarks",
                FillWeight = 46
            };

            grid.Columns.Add(number);
            grid.Columns.Add(name);
            grid.Columns.Add(status);
            grid.Columns.Add(remarks);
            grid.CellValueChanged += Grid_CellValueChanged;
            grid.CurrentCellDirtyStateChanged += Grid_CurrentCellDirtyStateChanged;
            grid.DataError += (sender, args) => args.ThrowException = false;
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
                    FieldChoice choice = new FieldChoice(SqlHelper.AsInt(row["Id"]), SqlHelper.AsString(row["Label"]));

                    if (Convert.ToBoolean(row["IsActive"]))
                    {
                        selectedIndex = termBox.Items.Count;
                    }

                    termBox.Items.Add(choice);
                }

                if (termBox.Items.Count > 0)
                {
                    termBox.SelectedIndex = selectedIndex;
                }

                appliedTermIndex = termBox.SelectedIndex;
            }
            finally
            {
                loading = false;
            }
        }

        private void ReloadSections()
        {
            LoadSections();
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
                int termId = SelectedTermId;

                if (termId == 0)
                {
                    return;
                }

                appliedTermIndex = termBox.SelectedIndex;

                int? instructorId = AppSession.Current != null && AppSession.Current.IsInstructor
                    ? AppSession.Current.InstructorId
                    : null;

                DataTable table = sectionRepository.GetLookups(termId, instructorId);

                foreach (DataRow row in table.Rows)
                {
                    sectionBox.Items.Add(new FieldChoice(SqlHelper.AsInt(row["Id"]), SqlHelper.AsString(row["Label"])));
                }

                if (sectionBox.Items.Count > 0)
                {
                    sectionBox.SelectedIndex = 0;
                }
            }
            finally
            {
                loading = false;
                LoadSheet();
            }
        }

        private int SelectedTermId
        {
            get
            {
                FieldChoice choice = termBox.SelectedItem as FieldChoice;
                return choice == null ? 0 : Convert.ToInt32(choice.Value);
            }
        }

        private int SelectedSectionId
        {
            get
            {
                FieldChoice choice = sectionBox.SelectedItem as FieldChoice;
                return choice == null ? 0 : Convert.ToInt32(choice.Value);
            }
        }

        private void LoadSheet()
        {
            if (loading)
            {
                return;
            }

            int sectionId = SelectedSectionId;

            if (sectionId == 0)
            {
                grid.DataSource = null;
                summaryGrid.DataSource = null;
                dirty = false;
                appliedSectionIndex = -1;

                statusLabel.Text = SelectedTermId == 0
                    ? "Select a term to load a section"
                    : "No sections for this term";

                return;
            }

            loading = true;

            try
            {
                DataTable table = repository.GetSheet(sectionId, datePicker.Value.Date);
                grid.DataSource = table;
                grid.ReadOnly = false;

                statusLabel.Text = table.Rows.Count == 0
                    ? "No students enrolled in this section"
                    : table.Rows.Count + (table.Rows.Count == 1 ? " student" : " students");

                LoadSummary(sectionId);
                dirty = false;
                appliedSectionIndex = sectionBox.SelectedIndex;
                appliedDate = datePicker.Value.Date;
            }
            catch (Exception exception)
            {
                Ui.ShowDataError(this, "The attendance sheet could not be loaded.", exception);
            }
            finally
            {
                loading = false;
            }
        }

        private void LoadSummary(int sectionId)
        {
            try
            {
                summaryGrid.DataSource = repository.GetSummary(sectionId);
            }
            catch (Exception exception)
            {
                Ui.ShowDataError(this, "The attendance summary could not be loaded.", exception);
            }
        }

        private void SaveSheet()
        {
            if (saving)
            {
                return;
            }

            int sectionId = SelectedSectionId;

            if (sectionId == 0 || grid.DataSource == null)
            {
                return;
            }

            DataRow term = termRepository.GetById(SelectedTermId);

            if (term != null)
            {
                DateTime start = Convert.ToDateTime(term["StartDate"]);
                DateTime end = Convert.ToDateTime(term["EndDate"]);

                if (datePicker.Value.Date < start || datePicker.Value.Date > end)
                {
                    Ui.ShowInfo(this, "Attendance can only be recorded inside the term dates.", "Date outside the term");
                    return;
                }
            }

            if (datePicker.Value.Date > DateTime.Today)
            {
                Ui.ShowInfo(this, "Attendance cannot be recorded for a future date.", "Future date");
                return;
            }

            List<AttendanceEntry> entries = new List<AttendanceEntry>();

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

                string status = Convert.ToString(row.Cells["Status"].Value);

                if (Array.IndexOf(AcademicRules.AttendanceStatuses, status) < 0)
                {
                    Ui.ShowInfo(this, "Choose Present, Absent, Late, or Excused for every student.", "Status required");
                    return;
                }

                entries.Add(new AttendanceEntry
                {
                    EnrollmentDetailId = SqlHelper.AsInt(view.Row["EnrollmentDetailId"]),
                    Status = status,
                    Remarks = Convert.ToString(row.Cells["Remarks"].Value)
                });
            }

            saving = true;
            saveButton.Enabled = false;

            try
            {
                repository.SaveSheet(sectionId, datePicker.Value.Date, entries);
                dirty = false;
                LoadSheet();
                statusLabel.Text = "Saved " + DateTime.Now.ToString("h:mm tt");
            }
            catch (Exception exception)
            {
                Ui.ShowDataError(this, "The attendance sheet could not be saved.", exception);
            }
            finally
            {
                saving = false;
                saveButton.Enabled = true;
            }
        }
    }
}
