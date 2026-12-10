using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using StudentInformation.UI.Theme;

namespace StudentInformation.UI.Common
{
    /// <summary>
    /// Shared list page: title, search/filter toolbar, data grid, empty state,
    /// and one set of add/edit/delete actions. Module pages only implement the
    /// data loading and the editor dialog.
    /// </summary>
    internal class ModulePage : UserControl
    {
        private readonly Timer searchTimer;
        private readonly bool allowAdd;
        private readonly bool allowEdit;
        private readonly bool allowDelete;
        private readonly bool allowOpen;

        protected Label titleLabel;
        protected Label subtitleLabel;
        protected Label statusLabel;
        protected Label filterLabel;
        protected TextBox searchBox;
        protected ComboBox filterBox;
        protected Label secondaryFilterLabel;
        protected ComboBox secondaryFilterBox;
        protected DataGridView grid;
        protected CardPanel card;
        protected RoundedButton addButton;
        protected RoundedButton editButton;
        protected RoundedButton openButton;
        protected RoundedButton deleteButton;
        protected RoundedButton refreshButton;
        private Label emptyLabel;
        private TableLayoutPanel toolbar;
        private ColumnStyle searchColumn;
        private ColumnStyle filterColumn;
        private ColumnStyle secondaryFilterColumn;
        private bool filterVisible;
        private bool secondaryFilterVisible;

        private const float FilterColumnPercent = 18f;
        private const float SecondaryFilterColumnPercent = 18f;
        private const float StatusColumnPercent = 20f;

        protected ModulePage(
            string title,
            string subtitle,
            bool allowAdd,
            bool allowEdit,
            bool allowDelete,
            bool allowOpen,
            string addText)
        {
            this.allowAdd = allowAdd;
            this.allowEdit = allowEdit;
            this.allowDelete = allowDelete;
            this.allowOpen = allowOpen;

            BackColor = AppTheme.PageBackground;
            Font = AppTheme.Font(9.75f);
            Dock = DockStyle.Fill;

            searchTimer = new Timer { Interval = 300 };
            searchTimer.Tick += (sender, args) =>
            {
                searchTimer.Stop();
                Reload();
            };

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = AppTheme.Scale(this, 84),
                BackColor = AppTheme.PageBackground
            };

            titleLabel = new Label
            {
                Text = title,
                AutoSize = true,
                Font = AppTheme.Font(19f, FontStyle.Bold),
                ForeColor = AppTheme.Navy,
                Location = new Point(0, 0)
            };

            subtitleLabel = new Label
            {
                Text = subtitle,
                AutoSize = false,
                Font = AppTheme.Font(9f),
                ForeColor = AppTheme.TextMuted,
                Location = new Point(AppTheme.Scale(this, 2), AppTheme.Scale(this, 34)),
                Size = new Size(AppTheme.Scale(this, 620), AppTheme.Scale(this, 36))
            };

            FlowLayoutPanel actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = AppTheme.PageBackground,
                Padding = new Padding(0, 8, 0, 0)
            };

            addButton = CreateButton(addText, ButtonVariant.Primary, 128);
            editButton = CreateButton("Edit", ButtonVariant.Secondary, 96);
            openButton = CreateButton("Open", ButtonVariant.Secondary, 96);
            deleteButton = CreateButton("Delete", ButtonVariant.Secondary, 96);
            refreshButton = CreateButton("Refresh", ButtonVariant.Ghost, 96);

            addButton.Visible = allowAdd;
            editButton.Visible = allowEdit;
            openButton.Visible = allowOpen;
            deleteButton.Visible = allowDelete;

            addButton.Click += (sender, args) => Run(AddRecord, "The record could not be added.");
            editButton.Click += (sender, args) => Run(EditSelected, "The record could not be updated.");
            openButton.Click += (sender, args) => Run(OpenSelected, "The record could not be opened.");
            deleteButton.Click += (sender, args) => DeleteSelected();
            refreshButton.Click += (sender, args) => Reload();

            actions.Controls.Add(refreshButton);
            actions.Controls.Add(deleteButton);
            actions.Controls.Add(openButton);
            actions.Controls.Add(editButton);
            actions.Controls.Add(addButton);

            header.Controls.Add(titleLabel);
            header.Controls.Add(subtitleLabel);
            header.Controls.Add(actions);
            header.Resize += (sender, args) => actions.Location =
                new Point(Math.Max(0, header.ClientSize.Width - actions.Width), 4);

            toolbar = BuildToolbar();
            UpdateToolbarColumns();

            card = new CardPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0),
                Radius = 12,
                Margin = new Padding(0)
            };

            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = true,
                AllowUserToOrderColumns = true,
                Margin = new Padding(0),
                Tag = "grid"
            };

            AppTheme.StyleDataGrid(grid);
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.CellDoubleClick += (sender, args) =>
            {
                if (args.RowIndex >= 0 && (allowEdit || allowOpen))
                {
                    Run(allowOpen ? (Func<bool>)OpenSelected : EditSelected, "The record could not be opened.");
                }
            };
            grid.DataBindingComplete += (sender, args) => ConfigureColumns();

            emptyLabel = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = AppTheme.Font(9.5f),
                ForeColor = AppTheme.TextMuted,
                Padding = new Padding(24),
                Visible = false
            };

            card.Controls.Add(grid);
            card.Controls.Add(emptyLabel);

            Controls.Add(card);
            Controls.Add(toolbar);
            Controls.Add(header);
        }

        protected virtual DataTable LoadData(string search)
        {
            return new DataTable();
        }

        protected virtual bool AddRecord()
        {
            return false;
        }

        protected virtual bool EditSelected()
        {
            int? id = SelectedId();
            return id.HasValue && EditRecord(id.Value);
        }

        protected virtual bool OpenSelected()
        {
            int? id = SelectedId();
            return id.HasValue && OpenRecord(id.Value);
        }

        protected virtual bool DeleteRecord(int id)
        {
            return false;
        }

        protected virtual string EmptyMessage
        {
            get { return "No records match this filter."; }
        }

        protected virtual string RecordDescription
        {
            get { return "record"; }
        }

        protected virtual string DeleteConfirmationMessage
        {
            get { return "Delete " + SelectedCaption() + "? This cannot be undone."; }
        }

        protected virtual string DeleteDialogTitle
        {
            get { return "Delete " + RecordDescription; }
        }

        public void Reload()
        {
            try
            {
                UseWaitCursor = true;
                DataTable table = LoadData(searchBox.Text.Trim());

                if (table == null)
                {
                    table = new DataTable();
                }

                grid.DataSource = table;
                ConfigureColumns();

                bool hasRows = table.Rows.Count > 0;
                grid.Visible = hasRows;
                emptyLabel.Visible = !hasRows;
                emptyLabel.Text = EmptyMessage;
                statusLabel.Text = hasRows
                    ? string.Format("{0} {1}", table.Rows.Count, table.Rows.Count == 1 ? "record" : "records")
                    : string.Empty;

                UpdateActionState();
                AfterLoad(table);
            }
            catch (Exception exception)
            {
                Ui.ShowDataError(this, "The list could not be loaded.", exception);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        protected virtual void AfterLoad(DataTable table)
        {
        }

        protected void SetFilterLabel(string text)
        {
            filterLabel.Text = text;
            filterVisible = !string.IsNullOrEmpty(text);
            filterLabel.Visible = filterVisible;
            filterBox.Visible = filterVisible;
            UpdateToolbarColumns();
        }

        protected void SetFilterItems(params string[] items)
        {
            filterBox.Items.Clear();

            foreach (string item in items)
            {
                filterBox.Items.Add(item);
            }

            if (filterBox.Items.Count > 0)
            {
                filterBox.SelectedIndex = 0;
            }
        }

        protected void SetSecondaryFilterLabel(string text)
        {
            secondaryFilterLabel.Text = text;
            secondaryFilterVisible = !string.IsNullOrEmpty(text);
            secondaryFilterLabel.Visible = secondaryFilterVisible;
            secondaryFilterBox.Visible = secondaryFilterVisible;
            UpdateToolbarColumns();
        }

        protected void SetSecondaryFilterItems(params string[] items)
        {
            secondaryFilterBox.Items.Clear();

            foreach (string item in items)
            {
                secondaryFilterBox.Items.Add(item);
            }

            if (secondaryFilterBox.Items.Count > 0)
            {
                secondaryFilterBox.SelectedIndex = 0;
            }
        }

        protected int? SelectedId()
        {
            if (grid.CurrentRow == null)
            {
                return null;
            }

            DataRowView view = grid.CurrentRow.DataBoundItem as DataRowView;

            if (view == null)
            {
                return null;
            }

            object value = view.Row.Table.Columns.Contains("Id") ? view.Row["Id"] : null;
            return value == null || value == DBNull.Value ? (int?)null : Convert.ToInt32(value);
        }

        protected string SelectedCaption()
        {
            if (grid.CurrentRow == null)
            {
                return RecordDescription;
            }

            DataRowView view = grid.CurrentRow.DataBoundItem as DataRowView;

            if (view == null)
            {
                return RecordDescription;
            }

            string[] candidates = { "Student", "Name", "Section", "Code", "Username", "Student no." };

            foreach (string candidate in candidates)
            {
                if (view.Row.Table.Columns.Contains(candidate) && view.Row[candidate] != DBNull.Value)
                {
                    return Convert.ToString(view.Row[candidate]);
                }
            }

            return RecordDescription;
        }

        private void DeleteSelected()
        {
            int? id = SelectedId();

            if (!id.HasValue)
            {
                return;
            }

            string caption = SelectedCaption();

            if (!Ui.Confirm(this, DeleteConfirmationMessage, DeleteDialogTitle))
            {
                return;
            }

            try
            {
                if (DeleteRecord(id.Value))
                {
                    Reload();
                }
            }
            catch (Exception exception)
            {
                Ui.ShowDataError(this, "The record could not be deleted.", exception);
            }
        }

        protected virtual bool EditRecord(int id)
        {
            return false;
        }

        protected virtual bool OpenRecord(int id)
        {
            return EditRecord(id);
        }

        private void Run(Func<bool> action, string failureMessage)
        {
            try
            {
                if (action())
                {
                    Reload();
                }
            }
            catch (Exception exception)
            {
                Ui.ShowDataError(this, failureMessage, exception);
            }
        }

        private void UpdateActionState()
        {
            bool hasRows = grid.CurrentRow != null;

            editButton.Enabled = hasRows;
            openButton.Enabled = hasRows;
            deleteButton.Enabled = hasRows;
        }

        private void ConfigureColumns()
        {
            if (grid.Columns.Count == 0)
            {
                return;
            }

            foreach (DataGridViewColumn column in grid.Columns)
            {
                string name = column.Name;
                string dataName = column.DataPropertyName;

                if (string.Equals(name, "Id", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(dataName, "Id", StringComparison.OrdinalIgnoreCase) ||
                    name.EndsWith("Id", StringComparison.OrdinalIgnoreCase))
                {
                    column.Visible = false;
                }
            }

            UpdateActionState();
        }

        private TableLayoutPanel BuildToolbar()
        {
            int gap = AppTheme.Scale(this, 14);
            int verticalMargin = AppTheme.Scale(this, 12);

            TableLayoutPanel panel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 7,
                RowCount = 1,
                BackColor = AppTheme.PageBackground,
                Margin = new Padding(0),
                Padding = new Padding(0, AppTheme.Scale(this, 6), 0, AppTheme.Scale(this, 6))
            };

            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            searchColumn = new ColumnStyle(SizeType.Percent, 100f - StatusColumnPercent);
            filterColumn = new ColumnStyle(SizeType.Percent, 0f);
            secondaryFilterColumn = new ColumnStyle(SizeType.Percent, 0f);

            panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panel.ColumnStyles.Add(searchColumn);
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panel.ColumnStyles.Add(filterColumn);
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panel.ColumnStyles.Add(secondaryFilterColumn);
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, StatusColumnPercent));

            Label searchLabel = new Label
            {
                Text = "Search",
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 0, AppTheme.Scale(this, 10), 0),
                Font = AppTheme.Font(8.5f, FontStyle.Bold),
                ForeColor = AppTheme.Text
            };

            searchBox = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Font = AppTheme.Font(9.5f),
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.Text,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                MinimumSize = new Size(AppTheme.Scale(this, 160), 0),
                Margin = new Padding(0, verticalMargin, gap, verticalMargin),
                AccessibleName = "Search records"
            };

            searchBox.TextChanged += (sender, args) =>
            {
                searchTimer.Stop();
                searchTimer.Start();
            };

            filterLabel = new Label
            {
                Text = string.Empty,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 0, AppTheme.Scale(this, 10), 0),
                Font = AppTheme.Font(8.5f, FontStyle.Bold),
                ForeColor = AppTheme.Text,
                Visible = false
            };

            filterBox = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.Font(9.5f),
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.Text,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                MinimumSize = new Size(AppTheme.Scale(this, 120), 0),
                Margin = new Padding(0, verticalMargin, gap, verticalMargin),
                Visible = false,
                AccessibleName = "Filter"
            };

            filterBox.SelectedIndexChanged += (sender, args) =>
            {
                if (filterBox.Visible)
                {
                    Reload();
                }
            };

            secondaryFilterLabel = new Label
            {
                Text = string.Empty,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 0, AppTheme.Scale(this, 10), 0),
                Font = AppTheme.Font(8.5f, FontStyle.Bold),
                ForeColor = AppTheme.Text,
                Visible = false
            };

            secondaryFilterBox = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.Font(9.5f),
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.Text,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                MinimumSize = new Size(AppTheme.Scale(this, 120), 0),
                Margin = new Padding(0, verticalMargin, gap, verticalMargin),
                Visible = false,
                AccessibleName = "Secondary filter"
            };

            secondaryFilterBox.SelectedIndexChanged += (sender, args) =>
            {
                if (secondaryFilterBox.Visible)
                {
                    Reload();
                }
            };

            statusLabel = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = AppTheme.Font(8f),
                ForeColor = AppTheme.TextMuted,
                Padding = new Padding(0, 0, AppTheme.Scale(this, 4), 0)
            };

            panel.Controls.Add(searchLabel, 0, 0);
            panel.Controls.Add(searchBox, 1, 0);
            panel.Controls.Add(filterLabel, 2, 0);
            panel.Controls.Add(filterBox, 3, 0);
            panel.Controls.Add(secondaryFilterLabel, 4, 0);
            panel.Controls.Add(secondaryFilterBox, 5, 0);
            panel.Controls.Add(statusLabel, 6, 0);

            return panel;
        }

        /// <summary>
        /// Gives the search box the space that hidden filter columns would
        /// otherwise reserve, so pages without filters keep one full-width
        /// search field instead of a dead gap.
        /// </summary>
        private void UpdateToolbarColumns()
        {
            if (toolbar == null || searchColumn == null)
            {
                return;
            }

            filterColumn.Width = filterVisible ? FilterColumnPercent : 0f;
            secondaryFilterColumn.Width = secondaryFilterVisible ? SecondaryFilterColumnPercent : 0f;

            float searchWidth = 100f - StatusColumnPercent;

            if (filterVisible)
            {
                searchWidth -= FilterColumnPercent;
            }

            if (secondaryFilterVisible)
            {
                searchWidth -= SecondaryFilterColumnPercent;
            }

            searchColumn.Width = searchWidth;
        }

        private static RoundedButton CreateButton(string text, ButtonVariant variant, int width)
        {
            return new RoundedButton
            {
                Text = text,
                Variant = variant,
                Width = width,
                Height = 38,
                Margin = new Padding(0, 0, 8, 0)
            };
        }
    }
}
