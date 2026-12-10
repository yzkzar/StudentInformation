using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using StudentInformation.Data;
using StudentInformation.Data.Repositories;
using StudentInformation.UI.Common;

namespace StudentInformation.UI.Setup
{
    internal sealed class SectionsPage : ModulePage
    {
        private sealed class TermOption
        {
            public int Id { get; set; }

            public string Label { get; set; }

            public bool IsActive { get; set; }
        }

        private readonly SectionRepository repository = new SectionRepository();
        private readonly SubjectRepository subjectRepository = new SubjectRepository();
        private readonly InstructorRepository instructorRepository = new InstructorRepository();
        private readonly List<TermOption> terms = new List<TermOption>();

        public SectionsPage()
            : base(
                "Class sections",
                "Sections for the selected term, with instructor assignment, capacity, and meeting schedule.",
                true,
                true,
                true,
                true,
                "New section")
        {
            openButton.Text = "Schedules";

            SetFilterLabel("Term");
            LoadTerms();
            SetSecondaryFilterLabel("Show");
            SetSecondaryFilterItems("All sections", "Unassigned", "Full");
        }

        private void LoadTerms()
        {
            DataTable table = new TermRepository().GetLookups();
            List<string> labels = new List<string>();
            terms.Clear();

            foreach (DataRow row in table.Rows)
            {
                TermOption option = new TermOption
                {
                    Id = SqlHelper.AsInt(row["Id"]),
                    Label = SqlHelper.AsString(row["Label"]),
                    IsActive = Convert.ToBoolean(row["IsActive"])
                };

                terms.Add(option);
                labels.Add(option.Label);
            }

            SetFilterItems(labels.ToArray());

            for (int index = 0; index < terms.Count; index++)
            {
                if (terms[index].IsActive)
                {
                    filterBox.SelectedIndex = index;
                    break;
                }
            }
        }

        private int SelectedTermId
        {
            get
            {
                int index = filterBox.SelectedIndex;
                return index >= 0 && index < terms.Count ? terms[index].Id : 0;
            }
        }

        protected override DataTable LoadData(string search)
        {
            if (SelectedTermId == 0)
            {
                return new DataTable();
            }

            string filter = filterBox.SelectedIndex < 0
                ? string.Empty
                : Convert.ToString(secondaryFilterBox.SelectedItem);

            return repository.GetAll(
                SelectedTermId,
                search,
                filter == "Unassigned" ? "unassigned" : filter == "Full" ? "full" : string.Empty);
        }

        protected override bool AddRecord()
        {
            if (SelectedTermId == 0)
            {
                Ui.ShowInfo(this, "Create an academic term first, then add sections to it.", "No academic term");
                return false;
            }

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

            DataRow subject = subjectRepository.GetById(SqlHelper.AsInt(row["SubjectId"]));
            string subjectCode = subject == null ? string.Empty : SqlHelper.AsString(subject["Code"]);

            using (ScheduleEditorDialog dialog = new ScheduleEditorDialog(
                id,
                subjectCode + " · " + SqlHelper.AsString(row["SectionCode"])))
            {
                dialog.ShowDialog(this);
            }

            return false;
        }

        protected override bool DeleteRecord(int id)
        {
            if (!repository.Delete(id))
            {
                Ui.ShowInfo(this, "Students are already enrolled in this section. Drop the enrollment first.", "Section in use");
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

            List<string> termLabels = new List<string>();
            List<FieldChoice> termChoices = new List<FieldChoice>();
            List<FieldChoice> subjectChoices = new List<FieldChoice>();
            List<FieldChoice> instructorChoices = new List<FieldChoice>();

            foreach (TermOption term in terms)
            {
                termLabels.Add(term.Label);
                termChoices.Add(new FieldChoice(term.Id, term.Label));
            }

            foreach (FieldChoice choice in ChoiceHelper.FromTable(subjectRepository.GetLookups(false), null))
            {
                subjectChoices.Add(choice);
            }

            instructorChoices.Add(new FieldChoice(null, "Unassigned"));

            foreach (FieldChoice choice in ChoiceHelper.FromTable(instructorRepository.GetLookups(false), null))
            {
                instructorChoices.Add(choice);
            }

            FormField termField = new FormField("TermId", "Academic term", FieldKind.Choice)
            {
                Required = true,
                Value = row == null ? (object)SelectedTermId : SqlHelper.AsInt(row["TermId"])
            };

            termField.AddChoices(termChoices);

            FormField subjectField = new FormField("SubjectId", "Subject", FieldKind.Choice)
            {
                Required = true,
                Value = row == null ? null : (object)SqlHelper.AsInt(row["SubjectId"])
            };

            subjectField.AddChoices(subjectChoices);

            FormField instructorField = new FormField("InstructorId", "Instructor", FieldKind.Choice)
            {
                Value = row == null ? null : (object)SqlHelper.AsNullableInt(row["InstructorId"])
            };

            instructorField.AddChoices(instructorChoices);

            FormField code = new FormField("SectionCode", "Section code", FieldKind.Text)
            {
                Required = true,
                MaxLength = 30,
                Value = row == null ? string.Empty : SqlHelper.AsString(row["SectionCode"]),
                HelpText = "For example IT101-A."
            };

            FormField room = new FormField("Room", "Room", FieldKind.Text)
            {
                MaxLength = 30,
                Value = row == null ? string.Empty : SqlHelper.AsString(row["Room"])
            };

            FormField capacity = new FormField("Capacity", "Capacity", FieldKind.Integer)
            {
                Required = true,
                Minimum = 1m,
                Maximum = 200m,
                Value = row == null ? (object)40 : SqlHelper.AsInt(row["Capacity"])
            };

            using (RecordEditorDialog dialog = new RecordEditorDialog(
                id.HasValue ? "Edit section" : "New section",
                "A section is one subject offered in one term. Add meeting days from the Schedules action.",
                new[] { termField, subjectField, instructorField, code, room, capacity },
                id.HasValue ? "Save changes" : "Create section"))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return false;
                }

                IDictionary<string, object> values = dialog.Values;
                int? instructorId = values["InstructorId"] == null
                    ? (int?)null
                    : Convert.ToInt32(values["InstructorId"]);

                int sectionId = repository.Save(
                    id,
                    Convert.ToInt32(values["TermId"]),
                    Convert.ToInt32(values["SubjectId"]),
                    instructorId,
                    Convert.ToString(values["SectionCode"]),
                    Convert.ToString(values["Room"]),
                    Convert.ToInt32(values["Capacity"]));

                if (!id.HasValue)
                {
                    string subjectCode = string.Empty;

                    foreach (FieldChoice choice in subjectChoices)
                    {
                        if (choice.Value != null && Convert.ToInt32(choice.Value) == Convert.ToInt32(values["SubjectId"]))
                        {
                            subjectCode = choice.Label;
                            break;
                        }
                    }

                    using (ScheduleEditorDialog schedule = new ScheduleEditorDialog(
                        sectionId,
                        subjectCode + " · " + Convert.ToString(values["SectionCode"])))
                    {
                        schedule.ShowDialog(this);
                    }
                }

                return true;
            }
        }
    }
}
