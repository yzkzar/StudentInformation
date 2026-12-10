using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using StudentInformation.Data;
using StudentInformation.Data.Repositories;
using StudentInformation.UI.Common;

namespace StudentInformation.UI.Enrollment
{
    internal sealed class EnrollmentsPage : ModulePage
    {
        private sealed class TermOption
        {
            public int Id { get; set; }

            public string Label { get; set; }

            public bool IsActive { get; set; }
        }

        private readonly EnrollmentRepository repository = new EnrollmentRepository();
        private readonly StudentRepository studentRepository = new StudentRepository();
        private readonly TermRepository termRepository = new TermRepository();
        private readonly List<TermOption> terms = new List<TermOption>();

        public EnrollmentsPage()
            : base(
                "Enrollments",
                "Enrollment records for the selected term. Open a record to add or remove subjects.",
                true,
                false,
                true,
                true,
                "New enrollment")
        {
            openButton.Text = "Manage";
            deleteButton.Text = "Drop";
            SetFilterLabel("Term");
            LoadTerms();
        }

        protected override string RecordDescription
        {
            get { return "enrollment"; }
        }

        protected override string DeleteConfirmationMessage
        {
            get { return "Drop this enrollment? The student's subjects will be marked dropped."; }
        }

        protected override string DeleteDialogTitle
        {
            get { return "Drop enrollment"; }
        }

        private void LoadTerms()
        {
            DataTable table = termRepository.GetLookups();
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
            return SelectedTermId == 0 ? new DataTable() : repository.GetAll(SelectedTermId, search);
        }

        protected override bool AddRecord()
        {
            DataTable students = studentRepository.GetLookups();

            if (students.Rows.Count == 0)
            {
                Ui.ShowInfo(this, "Create an active student first.", "No students");
                return false;
            }

            List<FieldChoice> studentChoices = new List<FieldChoice>();

            foreach (FieldChoice choice in ChoiceHelper.FromTable(students, null))
            {
                studentChoices.Add(choice);
            }

            List<FieldChoice> termChoices = new List<FieldChoice>();

            foreach (TermOption option in terms)
            {
                termChoices.Add(new FieldChoice(option.Id, option.Label));
            }

            FormField student = new FormField("StudentId", "Student", FieldKind.Choice)
            {
                Required = true,
                Value = studentChoices.Count > 0 ? studentChoices[0].Value : null
            };

            student.AddChoices(studentChoices);

            FormField term = new FormField("TermId", "Academic term", FieldKind.Choice)
            {
                Required = true,
                Value = SelectedTermId == 0 && termChoices.Count > 0
                    ? termChoices[0].Value
                    : (object)SelectedTermId
            };

            term.AddChoices(termChoices);

            using (RecordEditorDialog picker = new RecordEditorDialog(
                "New enrollment",
                "Choose the student and the academic term. Subjects are selected on the next screen.",
                new[] { student, term },
                "Continue"))
            {
                if (picker.ShowDialog(this) != DialogResult.OK)
                {
                    return false;
                }

                IDictionary<string, object> values = picker.Values;

                using (EnrollmentEntryDialog entry = new EnrollmentEntryDialog(
                    Convert.ToInt32(values["StudentId"]),
                    Convert.ToInt32(values["TermId"]),
                    null))
                {
                    return entry.ShowDialog(this) == DialogResult.OK;
                }
            }
        }

        protected override bool OpenRecord(int id)
        {
            DataRow row = repository.GetById(id);

            if (row == null)
            {
                return false;
            }

            using (EnrollmentEntryDialog entry = new EnrollmentEntryDialog(
                SqlHelper.AsInt(row["StudentId"]),
                SqlHelper.AsInt(row["TermId"]),
                id))
            {
                return entry.ShowDialog(this) == DialogResult.OK;
            }
        }

        protected override bool DeleteRecord(int id)
        {
            repository.SetStatus(id, "Dropped");
            return true;
        }
    }
}
