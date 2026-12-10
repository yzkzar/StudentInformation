using System;
using System.Data;
using Microsoft.Data.SqlClient;
using StudentInformation.Data;

namespace StudentInformation.Data.Repositories
{
    internal sealed class SectionRepository
    {
        private const string ScheduleSummary =
            "ISNULL(STUFF((SELECT N'; ' + sc.DayOfWeek + N' ' + " +
            "CONVERT(nvarchar(8), CAST(sc.StartTime AS datetime), 100) + N'–' + " +
            "CONVERT(nvarchar(8), CAST(sc.EndTime AS datetime), 100) " +
            "FROM dbo.Schedules sc WHERE sc.SectionId = sec.SectionId " +
            "ORDER BY sc.DayOfWeek, sc.StartTime FOR XML PATH(N''), TYPE).value(N'.', N'nvarchar(max)'), 1, 2, N''), N'No schedule')";

        public DataTable GetAll(int termId, string search, string instructorFilter)
        {
            string query =
                "SELECT sec.SectionId AS Id, sub.Code AS [Subject code], sub.Title AS Subject, " +
                "       sec.SectionCode AS Section, ISNULL(i.LastName + N', ' + i.FirstName, N'Unassigned') AS Instructor, " +
                "       " + ScheduleSummary + " AS [Schedule], ISNULL(sec.Room, N'—') AS Room, sec.Capacity, " +
                "       (SELECT COUNT(*) FROM dbo.EnrollmentDetails ed WHERE ed.SectionId = sec.SectionId AND ed.Status = N'Enrolled') AS Enrolled, " +
                "       sub.Units, sec.SubjectId, sec.InstructorId " +
                "FROM dbo.Sections sec " +
                "INNER JOIN dbo.Subjects sub ON sub.SubjectId = sec.SubjectId " +
                "LEFT JOIN dbo.Instructors i ON i.InstructorId = sec.InstructorId " +
                "WHERE sec.TermId = @termId " +
                "  AND (@search = N'' OR sub.Code LIKE @pattern OR sub.Title LIKE @pattern OR sec.SectionCode LIKE @pattern) " +
                "  AND (@instructorFilter = N'' OR (@instructorFilter = N'unassigned' AND sec.InstructorId IS NULL) " +
                "       OR (@instructorFilter = N'assigned' AND sec.InstructorId IS NOT NULL) " +
                "       OR (@instructorFilter = N'full' AND (SELECT COUNT(*) FROM dbo.EnrollmentDetails ed WHERE ed.SectionId = sec.SectionId AND ed.Status = N'Enrolled') >= sec.Capacity)) " +
                "ORDER BY sub.Code, sec.SectionCode";

            return SqlHelper.Query(
                query,
                SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId),
                SqlHelper.Parameter("@search", SqlDbType.NVarChar, 120, search ?? string.Empty),
                SqlHelper.Parameter("@pattern", SqlDbType.NVarChar, 130, "%" + (search ?? string.Empty).Trim() + "%"),
                SqlHelper.Parameter("@instructorFilter", SqlDbType.NVarChar, 20, instructorFilter ?? string.Empty));
        }

        public DataRow GetById(int id)
        {
            DataTable table = SqlHelper.Query(
                "SELECT SectionId, TermId, SubjectId, InstructorId, SectionCode, Room, Capacity " +
                "FROM dbo.Sections WHERE SectionId = @id",
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, id));

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        public DataTable GetSchedules(int sectionId)
        {
            return SqlHelper.Query(
                "SELECT ScheduleId AS Id, DayOfWeek, StartTime, EndTime, Room " +
                "FROM dbo.Schedules WHERE SectionId = @sectionId ORDER BY DayOfWeek, StartTime",
                SqlHelper.Parameter("@sectionId", SqlDbType.Int, 0, sectionId));
        }

        public DataTable GetLookups(int termId, int? instructorId)
        {
            string query =
                "SELECT sec.SectionId AS Id, sub.Code + N' · ' + sec.SectionCode + N' — ' + sub.Title AS Label " +
                "FROM dbo.Sections sec INNER JOIN dbo.Subjects sub ON sub.SubjectId = sec.SubjectId " +
                "WHERE sec.TermId = @termId " +
                (instructorId.HasValue ? "AND sec.InstructorId = @instructorId " : string.Empty) +
                "ORDER BY sub.Code, sec.SectionCode";

            if (instructorId.HasValue)
            {
                return SqlHelper.Query(
                    query,
                    SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId),
                    SqlHelper.Parameter("@instructorId", SqlDbType.Int, 0, instructorId.Value));
            }

            return SqlHelper.Query(query, SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId));
        }

        public int Save(
            int? id,
            int termId,
            int subjectId,
            int? instructorId,
            string sectionCode,
            string room,
            int capacity)
        {
            if (id.HasValue)
            {
                SqlHelper.Execute(
                    "UPDATE dbo.Sections SET TermId = @termId, SubjectId = @subjectId, InstructorId = @instructorId, " +
                    "SectionCode = @sectionCode, Room = @room, Capacity = @capacity WHERE SectionId = @id",
                    SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId),
                    SqlHelper.Parameter("@subjectId", SqlDbType.Int, 0, subjectId),
                    SqlHelper.Parameter("@instructorId", SqlDbType.Int, 0, (object)instructorId ?? DBNull.Value),
                    SqlHelper.Parameter("@sectionCode", SqlDbType.NVarChar, 30, sectionCode.Trim()),
                    SqlHelper.Parameter("@room", SqlDbType.NVarChar, 30,
                        string.IsNullOrWhiteSpace(room) ? (object)DBNull.Value : room.Trim()),
                    SqlHelper.Parameter("@capacity", SqlDbType.Int, 0, capacity),
                    SqlHelper.Parameter("@id", SqlDbType.Int, 0, id.Value));

                return id.Value;
            }

            object value = SqlHelper.Scalar(
                "INSERT INTO dbo.Sections (TermId, SubjectId, InstructorId, SectionCode, Room, Capacity) " +
                "OUTPUT INSERTED.SectionId VALUES (@termId, @subjectId, @instructorId, @sectionCode, @room, @capacity)",
                SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId),
                SqlHelper.Parameter("@subjectId", SqlDbType.Int, 0, subjectId),
                SqlHelper.Parameter("@instructorId", SqlDbType.Int, 0, (object)instructorId ?? DBNull.Value),
                SqlHelper.Parameter("@sectionCode", SqlDbType.NVarChar, 30, sectionCode.Trim()),
                SqlHelper.Parameter("@room", SqlDbType.NVarChar, 30,
                    string.IsNullOrWhiteSpace(room) ? (object)DBNull.Value : room.Trim()),
                SqlHelper.Parameter("@capacity", SqlDbType.Int, 0, capacity));

            return SqlHelper.AsInt(value);
        }

        public int AddSchedule(int sectionId, string dayOfWeek, TimeSpan start, TimeSpan end, string room)
        {
            object value = SqlHelper.Scalar(
                "INSERT INTO dbo.Schedules (SectionId, DayOfWeek, StartTime, EndTime, Room) " +
                "OUTPUT INSERTED.ScheduleId VALUES (@sectionId, @dayOfWeek, @start, @end, @room)",
                SqlHelper.Parameter("@sectionId", SqlDbType.Int, 0, sectionId),
                SqlHelper.Parameter("@dayOfWeek", SqlDbType.NVarChar, 10, dayOfWeek),
                SqlHelper.Parameter("@start", SqlDbType.Time, 0, start),
                SqlHelper.Parameter("@end", SqlDbType.Time, 0, end),
                SqlHelper.Parameter("@room", SqlDbType.NVarChar, 30,
                    string.IsNullOrWhiteSpace(room) ? (object)DBNull.Value : room.Trim()));

            return SqlHelper.AsInt(value);
        }

        public void DeleteSchedule(int scheduleId)
        {
            SqlHelper.Execute(
                "DELETE FROM dbo.Schedules WHERE ScheduleId = @id",
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, scheduleId));
        }

        public bool Delete(int id)
        {
            object inUse = SqlHelper.Scalar(
                "SELECT COUNT(*) FROM dbo.EnrollmentDetails WHERE SectionId = @id",
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, id));

            if (SqlHelper.AsInt(inUse) > 0)
            {
                return false;
            }

            return SqlHelper.Execute(
                "DELETE FROM dbo.Sections WHERE SectionId = @id",
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, id)) > 0;
        }

        /// <summary>
        /// Sections the student may still add in the selected term, with
        /// capacity and prerequisite information used by enrollment entry.
        /// </summary>
        public DataTable GetOpenSections(int termId, int studentId, int programId, int? yearLevel)
        {
            const string query =
                "SELECT sec.SectionId, sub.Code AS [Subject code], sub.Title AS Subject, sub.Units, " +
                "       sec.SectionCode AS Section, ISNULL(i.LastName + N', ' + i.FirstName, N'Unassigned') AS Instructor, " +
                "       ISNULL(STUFF((SELECT N'; ' + sc.DayOfWeek + N' ' + " +
                "           CONVERT(nvarchar(8), CAST(sc.StartTime AS datetime), 100) + N'–' + " +
                "           CONVERT(nvarchar(8), CAST(sc.EndTime AS datetime), 100) " +
                "           FROM dbo.Schedules sc WHERE sc.SectionId = sec.SectionId " +
                "           ORDER BY sc.DayOfWeek, sc.StartTime FOR XML PATH(N''), TYPE).value(N'.', N'nvarchar(max)'), 1, 2, N''), N'No schedule') AS [Schedule], " +
                "       sec.Room, sec.Capacity, " +
                "       (SELECT COUNT(*) FROM dbo.EnrollmentDetails x WHERE x.SectionId = sec.SectionId AND x.Status = N'Enrolled') AS Enrolled, " +
                "       sec.Capacity - (SELECT COUNT(*) FROM dbo.EnrollmentDetails x WHERE x.SectionId = sec.SectionId AND x.Status = N'Enrolled') AS [Slots left], " +
                "       CASE WHEN EXISTS (SELECT 1 FROM dbo.EnrollmentDetails x " +
                "                         INNER JOIN dbo.Enrollments e2 ON e2.EnrollmentId = x.EnrollmentId " +
                "                         INNER JOIN dbo.Sections s2 ON s2.SectionId = x.SectionId " +
                "                         WHERE e2.StudentId = @studentId AND e2.TermId = @termId AND x.Status = N'Enrolled' " +
                "                           AND s2.SubjectId = sec.SubjectId) THEN 1 ELSE 0 END AS [Already enrolled], " +
                "       CASE WHEN sub.PrerequisiteSubjectId IS NULL THEN 1 " +
                "            WHEN EXISTS (SELECT 1 FROM dbo.Grades g INNER JOIN dbo.EnrollmentDetails x ON x.EnrollmentDetailId = g.EnrollmentDetailId " +
                "                         INNER JOIN dbo.Enrollments e2 ON e2.EnrollmentId = x.EnrollmentId " +
                "                         INNER JOIN dbo.Sections s2 ON s2.SectionId = x.SectionId " +
                "                         WHERE e2.StudentId = @studentId AND s2.SubjectId = sub.PrerequisiteSubjectId " +
                "                           AND g.FinalRating >= 75) THEN 1 ELSE 0 END AS [Prerequisite met], " +
                "       CASE WHEN sub.PrerequisiteSubjectId IS NULL THEN N'' " +
                "            ELSE ISNULL((SELECT p.Code FROM dbo.Subjects p WHERE p.SubjectId = sub.PrerequisiteSubjectId), N'') END AS Prerequisite, " +
                "       sec.SubjectId, sec.InstructorId " +
                "FROM dbo.Sections sec " +
                "INNER JOIN dbo.Subjects sub ON sub.SubjectId = sec.SubjectId " +
                "LEFT JOIN dbo.Instructors i ON i.InstructorId = sec.InstructorId " +
                "WHERE sec.TermId = @termId AND sub.IsActive = 1 " +
                "ORDER BY sub.Code, sec.SectionCode";

            return SqlHelper.Query(
                query,
                SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId),
                SqlHelper.Parameter("@studentId", SqlDbType.Int, 0, studentId),
                SqlHelper.Parameter("@programId", SqlDbType.Int, 0, programId),
                SqlHelper.Parameter("@yearLevel", SqlDbType.Int, 0, yearLevel ?? 0));
        }

        /// <summary>
        /// Returns true when the section meets at the same time as a section
        /// the student is already enrolled in for the term.
        /// </summary>
        public bool HasScheduleConflict(int sectionId, int termId, int studentId)
        {
            const string query =
                "SELECT COUNT(*) FROM dbo.Schedules candidate " +
                "INNER JOIN dbo.Schedules enrolled ON enrolled.DayOfWeek = candidate.DayOfWeek " +
                "    AND candidate.StartTime < enrolled.EndTime AND enrolled.StartTime < candidate.EndTime " +
                "INNER JOIN dbo.EnrollmentDetails ed ON ed.SectionId = enrolled.SectionId AND ed.Status = N'Enrolled' " +
                "INNER JOIN dbo.Enrollments e ON e.EnrollmentId = ed.EnrollmentId " +
                "WHERE candidate.SectionId = @sectionId AND e.TermId = @termId AND e.StudentId = @studentId " +
                "  AND e.Status = N'Enrolled'";

            object value = SqlHelper.Scalar(
                query,
                SqlHelper.Parameter("@sectionId", SqlDbType.Int, 0, sectionId),
                SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId),
                SqlHelper.Parameter("@studentId", SqlDbType.Int, 0, studentId));

            return SqlHelper.AsInt(value) > 0;
        }

        /// <summary>
        /// True when two sections share a day and their time ranges overlap.
        /// </summary>
        public bool SectionsOverlap(int firstSectionId, int secondSectionId)
        {
            const string query =
                "SELECT COUNT(*) FROM dbo.Schedules a " +
                "INNER JOIN dbo.Schedules b ON b.DayOfWeek = a.DayOfWeek " +
                "    AND a.StartTime < b.EndTime AND b.StartTime < a.EndTime " +
                "WHERE a.SectionId = @first AND b.SectionId = @second";

            object value = SqlHelper.Scalar(
                query,
                SqlHelper.Parameter("@first", SqlDbType.Int, 0, firstSectionId),
                SqlHelper.Parameter("@second", SqlDbType.Int, 0, secondSectionId));

            return SqlHelper.AsInt(value) > 0;
        }
    }
}
