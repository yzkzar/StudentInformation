using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using StudentInformation.Data;
using StudentInformation.Data.Repositories;
using StudentInformation.UI.Common;

namespace StudentInformation.UI.Setup
{
    internal sealed class SubjectsPage : ModulePage
    {
        private readonly SubjectRepository repository = new SubjectRepository();

        public SubjectsPage()
            : base(
                "Subjects",
                "Subjects, units, and prerequisites used by sections and enrollment.",
                true,
                true,
                true,
                false,
                "New subject")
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
                Ui.ShowInfo(this, "This subject is used by one or more sections. Deactivate it instead of deleting.", "Subject in use");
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

            DataTable lookup = repository.GetLookups(false);
            IList<FieldChoice> choices = new List<FieldChoice>();

            foreach (FieldChoice choice in ChoiceHelper.FromTable(lookup, "— None —"))
            {
                if (id.HasValue && choice.Value != null && Convert.ToInt32(choice.Value) == id.Value)
                {
                    continue;
                }

                choices.Add(choice);
            }

            FormField code = new FormField("Code", "Subject code", FieldKind.Text)
            {
                Required = true,
                MaxLength = 20,
                Value = row == null ? string.Empty : SqlHelper.AsString(row["Code"]),
                HelpText = "For example IT101."
            };

            FormField title = new FormField("Title", "Descriptive title", FieldKind.Text)
            {
                Required = true,
                MaxLength = 160,
                Value = row == null ? string.Empty : SqlHelper.AsString(row["Title"])
            };

            FormField units = new FormField("Units", "Units", FieldKind.Integer)
            {
                Required = true,
                Minimum = 1m,
                Maximum = 12m,
                Value = row == null ? (object)3 : SqlHelper.AsInt(row["Units"])
            };

            FormField prerequisite = new FormField("Prerequisite", "Prerequisite", FieldKind.Choice)
            {
                Value = row == null ? null : (object)SqlHelper.AsNullableInt(row["PrerequisiteSubjectId"]),
                HelpText = "Leave blank when the subject has no prerequisite."
            };

            prerequisite.AddChoices(choices);

            FormField active = new FormField("IsActive", "Available for new sections", FieldKind.Check)
            {
                Value = row == null || Convert.ToBoolean(row["IsActive"])
            };

            using (RecordEditorDialog dialog = new RecordEditorDialog(
                id.HasValue ? "Edit subject" : "New subject",
                "Subject codes are unique. Prerequisites must already exist and cannot form a cycle.",
                new[] { code, title, units, prerequisite, active },
                id.HasValue ? "Save changes" : "Create subject"))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return false;
                }

                IDictionary<string, object> values = dialog.Values;
                int? prerequisiteId = values["Prerequisite"] == null
                    ? (int?)null
                    : Convert.ToInt32(values["Prerequisite"]);

                if (id.HasValue && repository.WouldCreateCycle(id.Value, prerequisiteId))
                {
                    throw new InvalidOperationException("That prerequisite would create a cycle between subjects.");
                }

                repository.Save(
                    id,
                    Convert.ToString(values["Code"]),
                    Convert.ToString(values["Title"]),
                    Convert.ToInt32(values["Units"]),
                    prerequisiteId,
                    Convert.ToBoolean(values["IsActive"]));

                return true;
            }
        }
    }
}
