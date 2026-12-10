using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using StudentInformation.Data;
using StudentInformation.Data.Repositories;
using StudentInformation.UI.Common;
using StudentInformation.UI.Theme;

namespace StudentInformation.UI.Setup
{
    /// <summary>
    /// Meeting-slot editor for one section. Each row is one day and time range.
    /// </summary>
    internal sealed class ScheduleEditorDialog : Form
    {
        private readonly SectionRepository repository = new SectionRepository();
        private readonly int sectionId;
        private readonly DataGridView grid;
        private readonly Label statusLabel;

        public ScheduleEditorDialog(int sectionId, string sectionLabel)
        {
            this.sectionId = sectionId;

            Text = "Schedule — " + sectionLabel;
            Font = AppTheme.Font(9.75f);
            BackColor = AppTheme.PageBackground;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(760, 520);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 76,
                BackColor = AppTheme.PageBackground
            };

            Label title = new Label
            {
                Text = "Class schedule",
                AutoSize = true,
                Font = AppTheme.Font(15f, FontStyle.Bold),
                ForeColor = AppTheme.Navy,
                Location = new Point(24, 14)
            };

            Label subtitle = new Label
            {
                Text = sectionLabel + ". Add one row per meeting day.",
                AutoSize = false,
                Font = AppTheme.Font(8.5f),
                ForeColor = AppTheme.TextMuted,
                Location = new Point(26, 44),
                Size = new Size(660, 22)
            };

            header.Controls.Add(title);
            header.Controls.Add(subtitle);

            Panel footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = AppTheme.PageBackground
            };

            RoundedButton addButton = new RoundedButton
            {
                Text = "Add meeting",
                Variant = ButtonVariant.Primary,
                Size = new Size(140, 40),
                Location = new Point(24, 14)
            };

            RoundedButton removeButton = new RoundedButton
            {
                Text = "Remove meeting",
                Variant = ButtonVariant.Secondary,
                Size = new Size(160, 40),
                Location = new Point(172, 14)
            };

            RoundedButton closeButton = new RoundedButton
            {
                Text = "Close",
                Variant = ButtonVariant.Secondary,
                Size = new Size(110, 40),
                Location = new Point(626, 14),
                DialogResult = DialogResult.Cancel
            };

            statusLabel = new Label
            {
                AutoSize = false,
                Font = AppTheme.Font(8f),
                ForeColor = AppTheme.TextMuted,
                Location = new Point(348, 22),
                Size = new Size(266, 24),
                TextAlign = ContentAlignment.MiddleRight
            };

            footer.Controls.Add(addButton);
            footer.Controls.Add(removeButton);
            footer.Controls.Add(statusLabel);
            footer.Controls.Add(closeButton);

            CardPanel card = new CardPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0),
                Radius = 12,
                Margin = new Padding(24, 0, 24, 0)
            };

            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = true
            };

            AppTheme.StyleDataGrid(grid);
            card.Controls.Add(grid);

            Panel content = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24, 0, 24, 8),
                BackColor = AppTheme.PageBackground
            };

            content.Controls.Add(card);

            Controls.Add(content);
            Controls.Add(footer);
            Controls.Add(header);

            AcceptButton = addButton;
            CancelButton = closeButton;

            addButton.Click += (sender, args) => AddMeeting();
            removeButton.Click += (sender, args) => RemoveMeeting();

            Reload();
        }

        private void Reload()
        {
            try
            {
                DataTable table = repository.GetSchedules(sectionId);
                grid.DataSource = table;

                foreach (DataGridViewColumn column in grid.Columns)
                {
                    if (string.Equals(column.Name, "Id", StringComparison.OrdinalIgnoreCase))
                    {
                        column.Visible = false;
                    }
                }

                statusLabel.Text = table.Rows.Count == 0
                    ? "No meetings yet"
                    : table.Rows.Count + (table.Rows.Count == 1 ? " meeting" : " meetings");
            }
            catch (Exception exception)
            {
                UI.Common.Ui.ShowDataError(this, "The schedule could not be loaded.", exception);
            }
        }

        private void AddMeeting()
        {
            FormField day = new FormField("DayOfWeek", "Day", FieldKind.Choice)
            {
                Required = true,
                Value = AcademicRules.DaysOfWeek[0]
            };

            day.AddChoices(ChoiceHelper.FromStrings(AcademicRules.DaysOfWeek));

            FormField start = new FormField("Start", "Start time", FieldKind.Time)
            {
                Required = true,
                Value = TimeSpan.FromHours(8)
            };

            FormField end = new FormField("End", "End time", FieldKind.Time)
            {
                Required = true,
                Value = TimeSpan.FromHours(9.5)
            };

            FormField room = new FormField("Room", "Room", FieldKind.Text)
            {
                MaxLength = 30,
                Value = string.Empty
            };

            using (RecordEditorDialog dialog = new RecordEditorDialog(
                "Add meeting",
                "The end time must be after the start time. Room is optional.",
                new[] { day, start, end, room },
                "Add meeting"))
            {
                dialog.CrossValidate = values =>
                {
                    TimeSpan from = (TimeSpan)values["Start"];
                    TimeSpan to = (TimeSpan)values["End"];
                    return to <= from ? "The end time must be after the start time." : null;
                };

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                IDictionary<string, object> result = dialog.Values;
                repository.AddSchedule(
                    sectionId,
                    Convert.ToString(result["DayOfWeek"]),
                    (TimeSpan)result["Start"],
                    (TimeSpan)result["End"],
                    Convert.ToString(result["Room"]));

                Reload();
            }
        }

        private void RemoveMeeting()
        {
            if (grid.CurrentRow == null)
            {
                return;
            }

            DataRowView view = grid.CurrentRow.DataBoundItem as DataRowView;

            if (view == null)
            {
                return;
            }

            int id = Convert.ToInt32(view.Row["Id"]);

            if (!UI.Common.Ui.Confirm(this, "Remove this meeting from the schedule?", "Remove meeting"))
            {
                return;
            }

            try
            {
                repository.DeleteSchedule(id);
                Reload();
            }
            catch (Exception exception)
            {
                UI.Common.Ui.ShowDataError(this, "The meeting could not be removed.", exception);
            }
        }
    }
}
