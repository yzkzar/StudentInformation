using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using StudentInformation.Data;
using StudentInformation.Data.Repositories;
using StudentInformation.UI.Common;

namespace StudentInformation.UI.Setup
{
    internal sealed class TermsPage : ModulePage
    {
        private readonly TermRepository repository = new TermRepository();

        public TermsPage()
            : base(
                "Academic terms",
                "School years and semesters. Exactly one term is active at a time and drives enrollment, attendance, and reports.",
                true,
                true,
                true,
                true,
                "New term")
        {
            openButton.Text = "Set active";
        }

        protected override DataTable LoadData(string search)
        {
            return repository.GetAll(search);
        }

        protected override void AfterLoad(DataTable table)
        {
            DataRow active = repository.GetActive();
            statusLabel.Text = active == null
                ? "No active term"
                : "Active: AY " + SqlHelper.AsString(active["SchoolYear"]) + " · " + SqlHelper.AsString(active["Semester"]);
        }

        protected override bool AddRecord()
        {
            return ShowEditor(null);
        }

        protected override bool EditRecord(int id)
        {
            return ShowEditor(id);
        }

        protected override bool OpenRecord(int id)
        {
            DataRow row = repository.GetById(id);

            if (row == null)
            {
                return false;
            }

            repository.Save(
                id,
                SqlHelper.AsString(row["SchoolYear"]),
                SqlHelper.AsString(row["Semester"]),
                Convert.ToDateTime(row["StartDate"]),
                Convert.ToDateTime(row["EndDate"]),
                true);

            return true;
        }

        protected override bool DeleteRecord(int id)
        {
            if (!repository.Delete(id))
            {
                Ui.ShowInfo(this, "This term already has sections or enrollments. Deactivate it instead of deleting.", "Term in use");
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

            FormField schoolYear = new FormField("SchoolYear", "School year", FieldKind.Text)
            {
                Required = true,
                MaxLength = 20,
                Value = row == null ? "2026-2027" : SqlHelper.AsString(row["SchoolYear"]),
                HelpText = "Use the format 2026-2027."
            };

            schoolYear.Validate = value =>
            {
                string text = Convert.ToString(value).Trim();
                return text.Contains("-") && text.Length >= 9
                    ? null
                    : "Enter the school year as 2026-2027.";
            };

            FormField semester = new FormField("Semester", "Semester", FieldKind.Choice)
            {
                Required = true,
                Value = row == null ? (object)AcademicRules.Semesters[0] : SqlHelper.AsString(row["Semester"])
            };

            semester.AddChoices(ChoiceHelper.FromStrings(AcademicRules.Semesters));

            FormField start = new FormField("StartDate", "Start date", FieldKind.Date)
            {
                Required = true,
                Value = row == null ? (object)DateTime.Today : Convert.ToDateTime(row["StartDate"])
            };

            FormField end = new FormField("EndDate", "End date", FieldKind.Date)
            {
                Required = true,
                Value = row == null ? (object)DateTime.Today.AddMonths(4) : Convert.ToDateTime(row["EndDate"])
            };

            FormField active = new FormField("IsActive", "Make this the active term", FieldKind.Check)
            {
                Value = row != null && Convert.ToBoolean(row["IsActive"]),
                HelpText = "Activating this term deactivates the previous one."
            };

            using (RecordEditorDialog dialog = new RecordEditorDialog(
                id.HasValue ? "Edit academic term" : "New academic term",
                "Terms with sections or enrollments cannot be deleted; deactivate them instead.",
                new[] { schoolYear, semester, start, end, active },
                id.HasValue ? "Save changes" : "Create term"))
            {
                dialog.CrossValidate = values =>
                {
                    DateTime from = Convert.ToDateTime(values["StartDate"]);
                    DateTime to = Convert.ToDateTime(values["EndDate"]);
                    return to <= from ? "The end date must be after the start date." : null;
                };

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return false;
                }

                IDictionary<string, object> result = dialog.Values;
                repository.Save(
                    id,
                    Convert.ToString(result["SchoolYear"]),
                    Convert.ToString(result["Semester"]),
                    Convert.ToDateTime(result["StartDate"]),
                    Convert.ToDateTime(result["EndDate"]),
                    Convert.ToBoolean(result["IsActive"]));

                return true;
            }
        }
    }
}
