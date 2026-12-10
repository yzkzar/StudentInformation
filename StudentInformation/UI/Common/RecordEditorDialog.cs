using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using StudentInformation.UI.Theme;

namespace StudentInformation.UI.Common
{
    /// <summary>
    /// Small, consistent editor used by the module pages. Fields are declared
    /// with <see cref="FormField"/> so validation and layout stay in one place.
    /// </summary>
    internal sealed class RecordEditorDialog : Form
    {
        private readonly IList<FormField> fields;
        private readonly Dictionary<string, Control> editors = new Dictionary<string, Control>();
        private readonly Label errorLabel;
        private readonly RoundedButton saveButton;
        private readonly RoundedButton cancelButton;

        public RecordEditorDialog(
            string title,
            string subtitle,
            IEnumerable<FormField> fieldDefinitions,
            string primaryText)
        {
            fields = new List<FormField>(fieldDefinitions);

            Text = title;
            Font = AppTheme.Font(9.75f);
            BackColor = AppTheme.PageBackground;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;

            int gutter = AppTheme.Scale(this, 28);

            TableLayoutPanel header = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = AppTheme.PageBackground,
                Padding = new Padding(
                    gutter,
                    AppTheme.Scale(this, 14),
                    gutter,
                    AppTheme.Scale(this, 6)),
                Margin = new Padding(0)
            };

            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            header.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            header.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label titleLabel = new Label
            {
                Text = title,
                AutoSize = true,
                Font = AppTheme.Font(15f, FontStyle.Bold),
                ForeColor = AppTheme.Navy,
                Margin = new Padding(0, 0, 0, AppTheme.Scale(this, 4))
            };

            Label subtitleLabel = new Label
            {
                Text = subtitle ?? string.Empty,
                AutoSize = true,
                Font = AppTheme.Font(8.5f),
                ForeColor = AppTheme.TextMuted,
                Margin = new Padding(0),
                MaximumSize = new Size(AppTheme.Scale(this, 700), 0)
            };

            header.Controls.Add(titleLabel, 0, 0);
            header.Controls.Add(subtitleLabel, 0, 1);
            header.Resize += (sender, args) => FitWrappingLabel(header, subtitleLabel);

            TableLayoutPanel footer = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = AppTheme.PageBackground,
                Padding = new Padding(
                    gutter,
                    AppTheme.Scale(this, 4),
                    gutter,
                    AppTheme.Scale(this, 12)),
                Margin = new Padding(0)
            };

            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            footer.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            footer.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            errorLabel = new Label
            {
                AutoSize = true,
                Font = AppTheme.Font(8.5f),
                ForeColor = AppTheme.ErrorText,
                Margin = new Padding(0, 0, 0, AppTheme.Scale(this, 4)),
                MaximumSize = new Size(AppTheme.Scale(this, 700), 0)
            };

            FlowLayoutPanel buttonRow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                FlowDirection = FlowDirection.RightToLeft,
                BackColor = AppTheme.PageBackground,
                Margin = new Padding(0)
            };

            int buttonHeight = AppTheme.Scale(this, 40);
            int buttonPadding = AppTheme.Scale(this, 18);

            saveButton = new RoundedButton
            {
                Text = string.IsNullOrWhiteSpace(primaryText) ? "Save" : primaryText,
                Variant = ButtonVariant.Primary,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(AppTheme.Scale(this, 120), buttonHeight),
                Padding = new Padding(buttonPadding, 0, buttonPadding, 0),
                Margin = new Padding(AppTheme.Scale(this, 8), 0, 0, 0)
            };

            cancelButton = new RoundedButton
            {
                Text = "Cancel",
                Variant = ButtonVariant.Secondary,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(AppTheme.Scale(this, 100), buttonHeight),
                Padding = new Padding(buttonPadding, 0, buttonPadding, 0),
                Margin = new Padding(0),
                DialogResult = DialogResult.Cancel
            };

            saveButton.Click += SaveButton_Click;

            buttonRow.Controls.Add(cancelButton);
            buttonRow.Controls.Add(saveButton);

            footer.Controls.Add(errorLabel, 0, 0);
            footer.Controls.Add(buttonRow, 0, 1);
            footer.Resize += (sender, args) => FitWrappingLabel(footer, errorLabel);

            Panel content = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = AppTheme.PageBackground,
                Padding = new Padding(
                    gutter,
                    AppTheme.Scale(this, 4),
                    gutter,
                    AppTheme.Scale(this, 8))
            };

            TableLayoutPanel grid = BuildFields();
            grid.Location = new Point(content.Padding.Left, content.Padding.Top);
            content.Controls.Add(grid);

            Controls.Add(content);
            Controls.Add(footer);
            Controls.Add(header);

            AcceptButton = saveButton;
            CancelButton = cancelButton;

            content.Resize += (sender, args) => grid.Width = Math.Max(
                AppTheme.Scale(this, 320),
                content.ClientSize.Width - content.Padding.Horizontal);

            Size workingArea = Screen.PrimaryScreen.WorkingArea.Size;

            int width = Math.Min(
                AppTheme.Scale(this, 816),
                Math.Max(AppTheme.Scale(this, 480), workingArea.Width - AppTheme.Scale(this, 64)));

            // Lay out once at the final width so the auto-sized header and
            // footer report their wrapped heights before the form is sized.
            ClientSize = new Size(width, AppTheme.Scale(this, 420));
            PerformLayout();

            int contentHeight = grid.Height + content.Padding.Vertical + AppTheme.Scale(this, 2);
            int preferredHeight = header.Height + footer.Height + contentHeight;
            int maxHeight = Math.Max(
                AppTheme.Scale(this, 360),
                workingArea.Height - AppTheme.Scale(this, 64));
            int height = Math.Max(
                AppTheme.Scale(this, 280),
                Math.Min(preferredHeight, maxHeight));

            ClientSize = new Size(width, height);
        }

        /// <summary>
        /// Caps a wrapping label to the width currently available so long
        /// subtitles and validation messages grow in height instead of
        /// clipping.
        /// </summary>
        private static void FitWrappingLabel(TableLayoutPanel container, Label label)
        {
            int width = container.ClientSize.Width - container.Padding.Horizontal;

            if (width > 0 && label.MaximumSize.Width != width)
            {
                label.MaximumSize = new Size(width, 0);
            }
        }

        public IDictionary<string, object> Values
        {
            get
            {
                Dictionary<string, object> values = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

                foreach (FormField field in fields)
                {
                    values[field.Name] = ReadValue(field);
                }

                return values;
            }
        }

        /// <summary>
        /// Optional validation across several fields. Return null when the
        /// combination is valid, or a message describing the fix.
        /// </summary>
        public Func<IDictionary<string, object>, string> CrossValidate { get; set; }

        private TableLayoutPanel BuildFields()
        {
            int rowCount = (fields.Count + 1) / 2;
            int rowGap = AppTheme.Scale(this, 8);

            TableLayoutPanel grid = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = Math.Max(1, rowCount),
                AutoSize = false,
                Width = AppTheme.Scale(this, 760),
                Height = AppTheme.Scale(this, 10),
                Margin = new Padding(0),
                BackColor = AppTheme.PageBackground
            };

            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

            int[] rowHeights = new int[rowCount];
            Panel[] panels = new Panel[fields.Count];

            for (int index = 0; index < fields.Count; index++)
            {
                FormField field = fields[index];
                Panel panel = BuildField(field);
                panels[index] = panel;

                int row = index / 2;
                rowHeights[row] = Math.Max(rowHeights[row], panel.Height);
            }

            int totalHeight = 0;

            for (int row = 0; row < rowCount; row++)
            {
                grid.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeights[row] + rowGap));
                totalHeight += rowHeights[row] + rowGap;
            }

            int columnGap = AppTheme.Scale(this, 10);

            for (int index = 0; index < panels.Length; index++)
            {
                Panel panel = panels[index];
                panel.Dock = DockStyle.Fill;
                panel.Margin = new Padding(index % 2 == 0 ? 0 : columnGap, 0, index % 2 == 0 ? columnGap : 0, 0);
                grid.Controls.Add(panel, index % 2, index / 2);
            }

            grid.Height = Math.Max(AppTheme.Scale(this, 10), totalHeight);
            return grid;
        }

        private Panel BuildField(FormField field)
        {
            int editorTop = AppTheme.Scale(this, 22);
            int minimumEditorHeight = AppTheme.Scale(this, 26);

            Panel panel = new Panel
            {
                BackColor = AppTheme.PageBackground,
                Margin = new Padding(0),
                Height = AppTheme.Scale(this, field.Kind == FieldKind.Multiline ? 112 : 78)
            };

            Label label = new Label
            {
                Text = field.Label + (field.Required ? " *" : string.Empty),
                AutoSize = true,
                Font = AppTheme.Font(8.5f, FontStyle.Bold),
                ForeColor = AppTheme.Text,
                Location = new Point(0, 0)
            };

            Control editor = CreateEditor(field);
            editor.Location = new Point(0, editorTop);
            editor.Width = AppTheme.Scale(this, 350);

            if (editor is TextBox && field.Kind != FieldKind.Multiline)
            {
                editor.Height = minimumEditorHeight;
            }

            if (field.Kind == FieldKind.Multiline)
            {
                editor.Height = AppTheme.Scale(this, 58);
            }

            Label help = new Label
            {
                Text = field.HelpText ?? string.Empty,
                AutoSize = false,
                Font = AppTheme.Font(7.5f),
                ForeColor = AppTheme.TextMuted,
                Location = new Point(
                    0,
                    editor.Top + Math.Max(editor.Height, minimumEditorHeight) + AppTheme.Scale(this, 3)),
                Height = AppTheme.Scale(this, 14)
            };

            panel.Controls.Add(label);
            panel.Controls.Add(editor);
            panel.Controls.Add(help);

            panel.Resize += (sender, args) =>
            {
                editor.Width = Math.Max(AppTheme.Scale(this, 120), panel.ClientSize.Width - AppTheme.Scale(this, 4));
                help.Width = Math.Max(AppTheme.Scale(this, 120), panel.ClientSize.Width - AppTheme.Scale(this, 4));
            };

            editors[field.Name] = editor;
            return panel;
        }

        private Control CreateEditor(FormField field)
        {
            switch (field.Kind)
            {
                case FieldKind.Multiline:
                    return new TextBox
                    {
                        Multiline = true,
                        ScrollBars = ScrollBars.Vertical,
                        BorderStyle = BorderStyle.FixedSingle,
                        BackColor = AppTheme.Surface,
                        ForeColor = AppTheme.Text,
                        Font = AppTheme.Font(9.5f),
                        MaxLength = field.MaxLength,
                        Text = field.Value == null ? string.Empty : Convert.ToString(field.Value)
                    };

                case FieldKind.Integer:
                    return new NumericUpDown
                    {
                        Minimum = field.Minimum,
                        Maximum = field.Maximum,
                        DecimalPlaces = 0,
                        BorderStyle = BorderStyle.FixedSingle,
                        BackColor = AppTheme.Surface,
                        ForeColor = AppTheme.Text,
                        Font = AppTheme.Font(9.5f),
                        Value = field.Value == null ? Math.Max(field.Minimum, 0m) : Clamp(field, Convert.ToDecimal(field.Value))
                    };

                case FieldKind.Decimal:
                    return new NumericUpDown
                    {
                        Minimum = field.Minimum,
                        Maximum = field.Maximum,
                        DecimalPlaces = Math.Max(0, field.DecimalPlaces),
                        Increment = field.DecimalPlaces > 0 ? 0.25m : 1m,
                        BorderStyle = BorderStyle.FixedSingle,
                        BackColor = AppTheme.Surface,
                        ForeColor = AppTheme.Text,
                        Font = AppTheme.Font(9.5f),
                        Value = field.Value == null ? Math.Max(field.Minimum, 0m) : Clamp(field, Convert.ToDecimal(field.Value))
                    };

                case FieldKind.Date:
                    DateTimePicker picker = new DateTimePicker
                    {
                        Format = DateTimePickerFormat.Custom,
                        CustomFormat = "MMM d, yyyy",
                        Font = AppTheme.Font(9.5f),
                        ShowCheckBox = !field.Required
                    };

                    DateTime? date = field.Value as DateTime?;

                    if (date.HasValue)
                    {
                        picker.Value = date.Value;
                        picker.Checked = true;
                    }
                    else if (!field.Required)
                    {
                        picker.Checked = false;
                    }
                    else
                    {
                        picker.Value = DateTime.Today;
                    }

                    return picker;

                case FieldKind.Time:
                    DateTimePicker timePicker = new DateTimePicker
                    {
                        Format = DateTimePickerFormat.Custom,
                        CustomFormat = "h:mm tt",
                        ShowUpDown = true,
                        Font = AppTheme.Font(9.5f)
                    };

                    if (field.Value is TimeSpan)
                    {
                        timePicker.Value = DateTime.Today.Add((TimeSpan)field.Value);
                    }
                    else if (field.Value is DateTime)
                    {
                        timePicker.Value = (DateTime)field.Value;
                    }

                    return timePicker;

                case FieldKind.Check:
                    return new CheckBox
                    {
                        Text = field.HelpText ?? "Yes",
                        Checked = field.Value != null && Convert.ToBoolean(field.Value),
                        AutoSize = true,
                        Font = AppTheme.Font(9f),
                        ForeColor = AppTheme.Text,
                        Location = new Point(0, 2)
                    };

                case FieldKind.Choice:
                    ComboBox combo = new ComboBox
                    {
                        DropDownStyle = ComboBoxStyle.DropDownList,
                        FlatStyle = FlatStyle.Flat,
                        BackColor = AppTheme.Surface,
                        ForeColor = AppTheme.Text,
                        Font = AppTheme.Font(9.5f)
                    };

                    foreach (FieldChoice choice in field.Choices)
                    {
                        combo.Items.Add(choice);
                    }

                    combo.SelectedItem = FindChoice(field, field.Value);
                    return combo;

                default:
                    return new TextBox
                    {
                        BorderStyle = BorderStyle.FixedSingle,
                        BackColor = AppTheme.Surface,
                        ForeColor = AppTheme.Text,
                        Font = AppTheme.Font(9.5f),
                        MaxLength = field.MaxLength,
                        UseSystemPasswordChar = field.Secret,
                        Text = field.Value == null ? string.Empty : Convert.ToString(field.Value)
                    };
            }
        }

        private static FieldChoice FindChoice(FormField field, object value)
        {
            foreach (FieldChoice choice in field.Choices)
            {
                if (Equals(choice.Value, value))
                {
                    return choice;
                }
            }

            if (value is int && field.Choices.Count > 0)
            {
                int number = Convert.ToInt32(value);

                foreach (FieldChoice choice in field.Choices)
                {
                    if (choice.Value != null && Convert.ToInt32(choice.Value) == number)
                    {
                        return choice;
                    }
                }
            }

            return field.Choices.Count > 0 ? field.Choices[0] : null;
        }

        private static decimal Clamp(FormField field, decimal value)
        {
            if (value < field.Minimum)
            {
                return field.Minimum;
            }

            if (value > field.Maximum)
            {
                return field.Maximum;
            }

            return value;
        }

        private object ReadValue(FormField field)
        {
            Control editor;

            if (!editors.TryGetValue(field.Name, out editor))
            {
                return null;
            }

            if (editor is NumericUpDown)
            {
                decimal value = ((NumericUpDown)editor).Value;

                if (field.Kind == FieldKind.Integer)
                {
                    return (int)value;
                }

                return value;
            }

            if (editor is DateTimePicker)
            {
                DateTimePicker picker = (DateTimePicker)editor;

                if (field.Kind == FieldKind.Time)
                {
                    return picker.Value.TimeOfDay;
                }

                if (!field.Required && !picker.Checked)
                {
                    return null;
                }

                return picker.Value.Date;
            }

            if (editor is CheckBox)
            {
                return ((CheckBox)editor).Checked;
            }

            if (editor is ComboBox)
            {
                FieldChoice choice = ((ComboBox)editor).SelectedItem as FieldChoice;
                return choice == null ? null : choice.Value;
            }

            return editor.Text;
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            ShowError(null);

            foreach (FormField field in fields)
            {
                object value = ReadValue(field);

                if (field.Required)
                {
                    if (value == null ||
                        (value is string && string.IsNullOrWhiteSpace((string)value)) ||
                        (field.Kind == FieldKind.Choice && value == null))
                    {
                        Reject(field, "Enter " + LowerFirst(field.Label) + ".");
                        return;
                    }
                }

                if (value is string && ((string)value).Trim().Length > field.MaxLength)
                {
                    Reject(field, field.Label + " is too long.");
                    return;
                }

                if (field.Validate != null)
                {
                    string message = field.Validate(value);

                    if (!string.IsNullOrEmpty(message))
                    {
                        Reject(field, message);
                        return;
                    }
                }
            }

            if (CrossValidate != null)
            {
                string crossMessage = CrossValidate(Values);

                if (!string.IsNullOrEmpty(crossMessage))
                {
                    ShowError(crossMessage);
                    return;
                }
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void Reject(FormField field, string message)
        {
            ShowError(message);
            Control editor;

            if (editors.TryGetValue(field.Name, out editor))
            {
                editor.Focus();

                TextBox textBox = editor as TextBox;

                if (textBox != null)
                {
                    textBox.SelectAll();
                }
            }
        }

        /// <summary>
        /// Shows or clears the footer message. The label wraps to the footer
        /// width, so long validation messages grow the footer instead of
        /// clipping.
        /// </summary>
        private void ShowError(string message)
        {
            errorLabel.Text = message ?? string.Empty;
        }

        private static string LowerFirst(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return "a value";
            }

            return char.ToLowerInvariant(value[0]) + value.Substring(1);
        }
    }
}
