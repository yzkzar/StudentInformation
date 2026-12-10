using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using StudentInformation.Data;
using StudentInformation.Data.Repositories;
using StudentInformation.UI.Common;

namespace StudentInformation.UI.Students
{
    internal sealed class StudentsPage : ModulePage
    {
        private readonly StudentRepository repository = new StudentRepository();
        private readonly ProgramRepository programRepository = new ProgramRepository();
        private readonly List<FieldChoice> programOptions = new List<FieldChoice>();

        public StudentsPage()
            : base(
                "Students",
                "Student registration records. Search by student number, name, or e-mail, then filter by program and status.",
                true,
                true,
                true,
                false,
                "New student")
        {
            SetFilterLabel("Program");
            LoadPrograms();
            SetSecondaryFilterLabel("Status");
            SetSecondaryFilterItems(
                new[] { "All statuses", AcademicRules.StudentStatuses[0], AcademicRules.StudentStatuses[1],
                        AcademicRules.StudentStatuses[2], AcademicRules.StudentStatuses[3] });
        }

        private void LoadPrograms()
        {
            programOptions.Clear();
            programOptions.Add(new FieldChoice(null, "All programs"));

            foreach (FieldChoice choice in ChoiceHelper.FromTable(programRepository.GetLookups(false), null))
            {
                programOptions.Add(choice);
            }

            List<string> labels = new List<string>();

            foreach (FieldChoice choice in programOptions)
            {
                labels.Add(choice.Label);
            }

            SetFilterItems(labels.ToArray());
        }

        protected override DataTable LoadData(string search)
        {
            int? programId = null;

            if (filterBox.SelectedIndex >= 0 && filterBox.SelectedIndex < programOptions.Count)
            {
                object value = programOptions[filterBox.SelectedIndex].Value;
                programId = value == null ? (int?)null : Convert.ToInt32(value);
            }

            string status = secondaryFilterBox.SelectedIndex <= 0
                ? string.Empty
                : Convert.ToString(secondaryFilterBox.SelectedItem);

            return repository.GetAll(search, programId, null, status);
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
                Ui.ShowInfo(this, "This student has enrollment records or a user account and cannot be deleted. Set the status to Inactive instead.", "Student in use");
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

            List<FieldChoice> programs = new List<FieldChoice>();
            programs.Add(new FieldChoice(null, "— No program —"));

            foreach (FieldChoice choice in ChoiceHelper.FromTable(programRepository.GetLookups(false), null))
            {
                programs.Add(choice);
            }

            List<FieldChoice> genders = new List<FieldChoice>();
            genders.Add(new FieldChoice(null, "Not specified"));

            foreach (FieldChoice choice in ChoiceHelper.FromStrings(AcademicRules.Genders))
            {
                genders.Add(choice);
            }

            List<FieldChoice> years = new List<FieldChoice>();
            years.Add(new FieldChoice(null, "—"));

            for (int year = 1; year <= 6; year++)
            {
                years.Add(new FieldChoice(year, "Year " + year));
            }

            FormField studentNo = new FormField("StudentNo", "Student number", FieldKind.Text)
            {
                Required = true,
                MaxLength = 20,
                Value = row == null ? string.Empty : SqlHelper.AsString(row["StudentNo"]),
                HelpText = "For example 2025-0117."
            };

            FormField firstName = new FormField("FirstName", "First name", FieldKind.Text)
            {
                Required = true,
                MaxLength = 80,
                Value = row == null ? string.Empty : SqlHelper.AsString(row["FirstName"])
            };

            FormField middleName = new FormField("MiddleName", "Middle name", FieldKind.Text)
            {
                MaxLength = 80,
                Value = row == null ? string.Empty : SqlHelper.AsString(row["MiddleName"])
            };

            FormField lastName = new FormField("LastName", "Last name", FieldKind.Text)
            {
                Required = true,
                MaxLength = 80,
                Value = row == null ? string.Empty : SqlHelper.AsString(row["LastName"])
            };

            FormField birthDate = new FormField("BirthDate", "Birth date", FieldKind.Date)
            {
                Value = row == null ? null : (object)SqlHelper.AsNullableDate(row["BirthDate"])
            };

            FormField gender = new FormField("Gender", "Gender", FieldKind.Choice)
            {
                Value = row == null ? null : SqlHelper.AsString(row["Gender"])
            };

            gender.AddChoices(genders);

            FormField address = new FormField("Address", "Address", FieldKind.Multiline)
            {
                MaxLength = 255,
                Value = row == null ? string.Empty : SqlHelper.AsString(row["Address"])
            };

            FormField contactNo = new FormField("ContactNo", "Contact number", FieldKind.Text)
            {
                MaxLength = 30,
                Value = row == null ? string.Empty : SqlHelper.AsString(row["ContactNo"])
            };

            FormField email = new FormField("Email", "E-mail address", FieldKind.Text)
            {
                MaxLength = 255,
                Value = row == null ? string.Empty : SqlHelper.AsString(row["Email"])
            };

            email.Validate = value => Setup.InstructorsPage.ValidateEmail(value);

            FormField program = new FormField("ProgramId", "Program", FieldKind.Choice)
            {
                Value = row == null ? null : (object)SqlHelper.AsNullableInt(row["ProgramId"])
            };

            program.AddChoices(programs);

            FormField yearLevel = new FormField("YearLevel", "Year level", FieldKind.Choice)
            {
                Value = row == null ? null : (object)SqlHelper.AsNullableInt(row["YearLevel"])
            };

            yearLevel.AddChoices(years);

            FormField status = new FormField("Status", "Status", FieldKind.Choice)
            {
                Required = true,
                Value = row == null ? AcademicRules.StudentStatuses[0] : SqlHelper.AsString(row["Status"])
            };

            status.AddChoices(ChoiceHelper.FromStrings(AcademicRules.StudentStatuses));

            using (RecordEditorDialog dialog = new RecordEditorDialog(
                id.HasValue ? "Edit student" : "New student",
                "Student numbers are unique. The status controls whether the student appears in active lists.",
                new[]
                {
                    studentNo, firstName, middleName, lastName, birthDate, gender,
                    address, contactNo, email, program, yearLevel, status
                },
                id.HasValue ? "Save changes" : "Create student"))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return false;
                }

                IDictionary<string, object> values = dialog.Values;
                repository.Save(
                    id,
                    Convert.ToString(values["StudentNo"]),
                    Convert.ToString(values["FirstName"]),
                    Convert.ToString(values["MiddleName"]),
                    Convert.ToString(values["LastName"]),
                    values["BirthDate"] == null ? (DateTime?)null : Convert.ToDateTime(values["BirthDate"]),
                    Convert.ToString(values["Gender"]),
                    Convert.ToString(values["Address"]),
                    Convert.ToString(values["ContactNo"]),
                    Convert.ToString(values["Email"]),
                    values["ProgramId"] == null ? (int?)null : Convert.ToInt32(values["ProgramId"]),
                    values["YearLevel"] == null ? (int?)null : Convert.ToInt32(values["YearLevel"]),
                    Convert.ToString(values["Status"]));

                return true;
            }
        }
    }
}
