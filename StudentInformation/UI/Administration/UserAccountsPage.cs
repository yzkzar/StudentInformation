using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using StudentInformation.Data;
using StudentInformation.Data.Repositories;
using StudentInformation.UI.Common;

namespace StudentInformation.UI.Administration
{
    internal sealed class UserAccountsPage : ModulePage
    {
        private readonly UserRepository repository = new UserRepository();
        private readonly StudentRepository studentRepository = new StudentRepository();
        private readonly InstructorRepository instructorRepository = new InstructorRepository();

        public UserAccountsPage()
            : base(
                "User accounts",
                "Sign-in accounts for administrators, instructors, and students. Link student and instructor accounts to their academic record.",
                true,
                true,
                true,
                true,
                "New account")
        {
            openButton.Text = "Reset password";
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

        protected override bool OpenRecord(int id)
        {
            return ResetPassword(id);
        }

        protected override bool DeleteRecord(int id)
        {
            if (!repository.Delete(id))
            {
                Ui.ShowInfo(
                    this,
                    "The last active administrator cannot be deleted. Activate or create another administrator first.",
                    "Account in use");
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

            List<FieldChoice> students = new List<FieldChoice>();
            students.Add(new FieldChoice(null, "— Not linked —"));

            foreach (DataRow student in studentRepository.GetAll(string.Empty, null, null, string.Empty).Rows)
            {
                students.Add(new FieldChoice(
                    SqlHelper.AsInt(student["Id"]),
                    SqlHelper.AsString(student["StudentNo"]) + " — " + SqlHelper.AsString(student["Student"])));
            }

            List<FieldChoice> instructors = new List<FieldChoice>();
            instructors.Add(new FieldChoice(null, "— Not linked —"));

            foreach (FieldChoice choice in ChoiceHelper.FromTable(instructorRepository.GetLookups(false), null))
            {
                instructors.Add(choice);
            }

            FormField username = new FormField("Username", "Username", FieldKind.Text)
            {
                Required = true,
                MaxLength = 80,
                Value = row == null ? string.Empty : SqlHelper.AsString(row["Username"]),
                HelpText = "Sign-in name. Must be unique."
            };

            FormField email = new FormField("Email", "E-mail address", FieldKind.Text)
            {
                MaxLength = 255,
                Value = row == null ? string.Empty : SqlHelper.AsString(row["Email"]),
                HelpText = "Optional. Students and instructors can also sign in with it."
            };

            email.Validate = value => Setup.InstructorsPage.ValidateEmail(value);

            FormField role = new FormField("Role", "Role", FieldKind.Choice)
            {
                Required = true,
                Value = row == null ? AcademicRules.Roles[2] : SqlHelper.AsString(row["Role"])
            };

            role.AddChoices(ChoiceHelper.FromStrings(AcademicRules.Roles));

            FormField studentLink = new FormField("StudentId", "Linked student", FieldKind.Choice)
            {
                Value = row == null ? null : (object)SqlHelper.AsNullableInt(row["StudentId"]),
                HelpText = "Required for student accounts."
            };

            studentLink.AddChoices(students);

            FormField instructorLink = new FormField("InstructorId", "Linked instructor", FieldKind.Choice)
            {
                Value = row == null ? null : (object)SqlHelper.AsNullableInt(row["InstructorId"]),
                HelpText = "Required for instructor accounts."
            };

            instructorLink.AddChoices(instructors);

            FormField active = new FormField("IsActive", "Account is active", FieldKind.Check)
            {
                Value = row == null || Convert.ToBoolean(row["IsActive"])
            };

            List<FormField> fields = new List<FormField>
            {
                username, email, role, studentLink, instructorLink, active
            };

            FormField password = null;
            FormField confirm = null;

            if (!id.HasValue)
            {
                password = new FormField("Password", "Initial password", FieldKind.Text)
                {
                    Required = true,
                    Secret = true,
                    MaxLength = 128,
                    HelpText = "At least 8 characters. Share it with the account holder."
                };

                password.Validate = ValidatePassword;

                confirm = new FormField("Confirm", "Confirm password", FieldKind.Text)
                {
                    Required = true,
                    Secret = true,
                    MaxLength = 128
                };

                fields.Add(password);
                fields.Add(confirm);
            }

            using (RecordEditorDialog dialog = new RecordEditorDialog(
                id.HasValue ? "Edit account" : "New account",
                "Students and instructors can only sign in after their account is linked to their record.",
                fields,
                id.HasValue ? "Save changes" : "Create account"))
            {
                dialog.CrossValidate = values =>
                {
                    string selectedRole = Convert.ToString(values["Role"]);
                    bool hasStudent = values["StudentId"] != null;
                    bool hasInstructor = values["InstructorId"] != null;

                    if (selectedRole == AcademicRules.RoleStudent && !hasStudent)
                    {
                        return "Choose the student record this account belongs to.";
                    }

                    if (selectedRole == AcademicRules.RoleInstructor && !hasInstructor)
                    {
                        return "Choose the instructor record this account belongs to.";
                    }

                    if (selectedRole == AcademicRules.RoleAdministrator && (hasStudent || hasInstructor))
                    {
                        return "Administrator accounts are not linked to a student or instructor record.";
                    }

                    if (id.HasValue && AppSession.Current != null && id.Value == AppSession.Current.UserId)
                    {
                        if (selectedRole != AcademicRules.RoleAdministrator)
                        {
                            return "Keep your own account as an administrator, or ask another administrator to change it.";
                        }

                        if (!Convert.ToBoolean(values["IsActive"]))
                        {
                            return "Your own account cannot be deactivated while you are signed in.";
                        }
                    }

                    if (password != null &&
                        !string.Equals(Convert.ToString(values["Password"]), Convert.ToString(values["Confirm"]), StringComparison.Ordinal))
                    {
                        return "The two passwords do not match.";
                    }

                    return null;
                };

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return false;
                }

                IDictionary<string, object> result = dialog.Values;
                string roleValue = Convert.ToString(result["Role"]);
                int? studentId = result["StudentId"] == null ? (int?)null : Convert.ToInt32(result["StudentId"]);
                int? instructorId = result["InstructorId"] == null ? (int?)null : Convert.ToInt32(result["InstructorId"]);

                if (roleValue != AcademicRules.RoleStudent)
                {
                    studentId = null;
                }

                if (roleValue != AcademicRules.RoleInstructor)
                {
                    instructorId = null;
                }

                if (id.HasValue)
                {
                    return repository.Update(
                        id.Value,
                        Convert.ToString(result["Username"]),
                        Convert.ToString(result["Email"]),
                        roleValue,
                        studentId,
                        instructorId,
                        Convert.ToBoolean(result["IsActive"]));
                }

                repository.Create(
                    Convert.ToString(result["Username"]),
                    Convert.ToString(result["Email"]),
                    Convert.ToString(result["Password"]),
                    roleValue,
                    studentId,
                    instructorId,
                    Convert.ToBoolean(result["IsActive"]));

                return true;
            }
        }

        private bool ResetPassword(int id)
        {
            if (AppSession.Current != null && id == AppSession.Current.UserId)
            {
                Ui.ShowInfo(
                    this,
                    "Use Change password from the account menu to change your own password. It asks for your current password first.",
                    "Use Change password");
                return false;
            }

            FormField password = new FormField("Password", "New password", FieldKind.Text)
            {
                Required = true,
                Secret = true,
                MaxLength = 128,
                HelpText = "At least 8 characters."
            };

            password.Validate = ValidatePassword;

            FormField confirm = new FormField("Confirm", "Confirm password", FieldKind.Text)
            {
                Required = true,
                Secret = true,
                MaxLength = 128
            };

            using (RecordEditorDialog dialog = new RecordEditorDialog(
                "Reset password",
                "The account holder is not required to enter the old password. Share the new password securely.",
                new[] { password, confirm },
                "Reset password"))
            {
                dialog.CrossValidate = values =>
                    string.Equals(Convert.ToString(values["Password"]), Convert.ToString(values["Confirm"]), StringComparison.Ordinal)
                        ? null
                        : "The two passwords do not match.";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return false;
                }

                repository.ResetPassword(id, Convert.ToString(dialog.Values["Password"]));
                return true;
            }
        }

        private static string ValidatePassword(object value)
        {
            string password = Convert.ToString(value);

            return password.Length < 8
                ? "Use at least 8 characters for the password."
                : null;
        }
    }
}
