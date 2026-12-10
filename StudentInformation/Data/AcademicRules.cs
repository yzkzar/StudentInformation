using System;
using System.Globalization;

namespace StudentInformation.Data
{
    /// <summary>
    /// Single place for the academic rules shared by enrollment, attendance,
    /// grades, records, and reports.
    /// </summary>
    internal static class AcademicRules
    {
        public const string RoleAdministrator = "Administrator";
        public const string RoleInstructor = "Instructor";
        public const string RoleStudent = "Student";

        public const decimal PassingGrade = 75m;
        public const int MaxUnitsPerTerm = 24;

        public const string StatusPresent = "Present";
        public const string StatusAbsent = "Absent";
        public const string StatusLate = "Late";
        public const string StatusExcused = "Excused";

        public static readonly string[] AttendanceStatuses =
        {
            StatusPresent, StatusAbsent, StatusLate, StatusExcused
        };

        public static readonly string[] StudentStatuses =
        {
            "Active", "Inactive", "Graduated", "Dropped"
        };

        public static readonly string[] Genders =
        {
            "Female", "Male"
        };

        public static readonly string[] Semesters =
        {
            "First Semester", "Second Semester", "Summer"
        };

        public static readonly string[] DaysOfWeek =
        {
            "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"
        };

        public static readonly string[] Roles =
        {
            RoleAdministrator, RoleInstructor, RoleStudent
        };

        /// <summary>
        /// Midterm is 30 percent and the final examination is 70 percent of the
        /// final rating. Returns null until both ratings have been encoded.
        /// </summary>
        public static decimal? ComputeFinalRating(decimal? midterm, decimal? final)
        {
            if (!midterm.HasValue || !final.HasValue)
            {
                return null;
            }

            return Math.Round((midterm.Value * 0.30m) + (final.Value * 0.70m), 2);
        }

        public static string GradeRemarks(decimal? finalRating)
        {
            if (!finalRating.HasValue)
            {
                return null;
            }

            return finalRating.Value >= PassingGrade ? "Passed" : "Failed";
        }

        public static bool IsPassing(decimal? finalRating)
        {
            return finalRating.HasValue && finalRating.Value >= PassingGrade;
        }

        public static string FormatSchoolYear(int startYear)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0}-{1}", startYear, startYear + 1);
        }
    }
}