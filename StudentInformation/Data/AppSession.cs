using System;

namespace StudentInformation.Data
{
    /// <summary>
    /// The signed-in account for the current process. Populated by the login
    /// form before the shell opens and cleared on sign out.
    /// </summary>
    internal sealed class AppSession
    {
        public int UserId { get; set; }

        public string Username { get; set; }

        public string Email { get; set; }

        public string DisplayName { get; set; }

        public string Role { get; set; }

        public int? StudentId { get; set; }

        public int? InstructorId { get; set; }

        public bool IsAdministrator
        {
            get { return string.Equals(Role, AcademicRules.RoleAdministrator, StringComparison.OrdinalIgnoreCase); }
        }

        public bool IsInstructor
        {
            get { return string.Equals(Role, AcademicRules.RoleInstructor, StringComparison.OrdinalIgnoreCase); }
        }

        public bool IsStudent
        {
            get { return string.Equals(Role, AcademicRules.RoleStudent, StringComparison.OrdinalIgnoreCase); }
        }

        public static AppSession Current { get; private set; }

        public static void Start(AppSession session)
        {
            Current = session;
        }

        public static void End()
        {
            Current = null;
        }
    }
}
