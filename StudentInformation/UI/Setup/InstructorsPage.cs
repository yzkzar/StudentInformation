using System;
using System.Collections.Generic;
using System.Data;
using StudentInformation.Data;
using StudentInformation.Data.Repositories;
using StudentInformation.UI.Common;

namespace StudentInformation.UI.Setup
{
    internal sealed class InstructorsPage : ModulePage
    {
        private readonly InstructorRepository repository = new InstructorRepository();

        public InstructorsPage()
            : base(
                "Instructors",
                "Faculty records. Assign instructors to sections from the Class sections page.",
                true,
                true,
                true,
                false,
                "New instructor")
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
                Ui.ShowInfo(this, "This instructor is assigned to sections or linked to an account. Deactivate instead of deleting.", "Instructor in use");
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

            FormField employeeNo = new FormField("EmployeeNo", "Employee number", FieldKind.Text)
            {
                Required = true,
                MaxLength = 20,
                Value = row == null ? string.Empty : SqlHelper.AsString(row["EmployeeNo"]),
                HelpText = "For example INS-014."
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

            FormField email = new FormField("Email", "E-mail address", FieldKind.Text)
            {
                MaxLength = 255,
                Value = row == null ? string.Empty : SqlHelper.AsString(row["Email"])
            };

            email.Validate = value => ValidateEmail(value);

            FormField active = new FormField("IsActive", "Available for section assignment", FieldKind.Check)
            {
                Value = row == null || Convert.ToBoolean(row["IsActive"])
            };

            using (RecordEditorDialog dialog = new RecordEditorDialog(
                id.HasValue ? "Edit instructor" : "New instructor",
                "Employee numbers are unique. Middle names are optional.",
                new[] { employeeNo, firstName, middleName, lastName, email, active },
                id.HasValue ? "Save changes" : "Create instructor"))
            {
                if (dialog.ShowDialog(this) != System.Windows.Forms.DialogResult.OK)
                {
                    return false;
                }

                IDictionary<string, object> values = dialog.Values;
                repository.Save(
                    id,
                    Convert.ToString(values["EmployeeNo"]),
                    Convert.ToString(values["FirstName"]),
                    Convert.ToString(values["MiddleName"]),
                    Convert.ToString(values["LastName"]),
                    Convert.ToString(values["Email"]),
                    Convert.ToBoolean(values["IsActive"]));

                return true;
            }
        }

        internal static string ValidateEmail(object value)
        {
            string email = Convert.ToString(value);

            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            int at = email.IndexOf('@');

            if (at <= 0 || at == email.Length - 1 || email.IndexOf(' ', at) >= 0)
            {
                return "Enter a valid e-mail address, or leave the field blank.";
            }

            return null;
        }
    }
}
