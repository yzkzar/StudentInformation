using System;
using System.Collections.Generic;
using System.Data;
using StudentInformation.Data;
using StudentInformation.Data.Repositories;
using StudentInformation.UI.Common;

namespace StudentInformation.UI.Setup
{
    internal sealed class ProgramsPage : ModulePage
    {
        private readonly ProgramRepository repository = new ProgramRepository();

        public ProgramsPage()
            : base(
                "Programs",
                "Degree programs offered by the college. Deactivate a program instead of deleting it once students are assigned.",
                true,
                true,
                true,
                false,
                "New program")
        {
        }

        protected override DataTable LoadData(string search)
        {
            return repository.GetAll(search);
        }

        protected override bool AddRecord()
        {
            return ShowEditor(null);
        }

        protected override bool EditRecord(int id)
        {
            return ShowEditor(id);
        }

        protected override bool DeleteRecord(int id)
        {
            if (!repository.Delete(id))
            {
                Ui.ShowInfo(this, "This program is assigned to students. Deactivate it instead of deleting.", "Program in use");
                return false;
            }

            return true;
        }

        private bool ShowEditor(int? id)
        {
            DataRow row = id.HasValue ? repository.GetById(id.Value) : null;

            if (id.HasValue && row == null)
            {
                return false;
            }

            FormField code = new FormField("Code", "Program code", FieldKind.Text)
            {
                Required = true,
                MaxLength = 20,
                Value = row == null ? string.Empty : SqlHelper.AsString(row["Code"]),
                HelpText = "For example BSIT."
            };

            FormField name = new FormField("Name", "Program name", FieldKind.Text)
            {
                Required = true,
                MaxLength = 120,
                Value = row == null ? string.Empty : SqlHelper.AsString(row["Name"])
            };

            FormField description = new FormField("Description", "Description", FieldKind.Multiline)
            {
                MaxLength = 400,
                Value = row == null ? string.Empty : SqlHelper.AsString(row["Description"])
            };

            FormField active = new FormField("IsActive", "Available for new students", FieldKind.Check)
            {
                Value = row == null || Convert.ToBoolean(row["IsActive"])
            };

            using (RecordEditorDialog dialog = new RecordEditorDialog(
                id.HasValue ? "Edit program" : "New program",
                "Program codes are unique. Keep the description short and specific.",
                new[] { code, name, description, active },
                id.HasValue ? "Save changes" : "Create program"))
            {
                if (dialog.ShowDialog(this) != System.Windows.Forms.DialogResult.OK)
                {
                    return false;
                }

                IDictionary<string, object> values = dialog.Values;
                repository.Save(
                    id,
                    Convert.ToString(values["Code"]),
                    Convert.ToString(values["Name"]),
                    Convert.ToString(values["Description"]),
                    Convert.ToBoolean(values["IsActive"]));

                return true;
            }
        }
    }
}
