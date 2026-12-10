namespace StudentInformation.Data
{
    /// <summary>One student's attendance result for a section meeting.</summary>
    internal sealed class AttendanceEntry
    {
        public int EnrollmentDetailId { get; set; }

        public string Status { get; set; }

        public string Remarks { get; set; }
    }

    /// <summary>One student's grade entry for a section.</summary>
    internal sealed class GradeEntry
    {
        public int EnrollmentDetailId { get; set; }

        public decimal? Midterm { get; set; }

        public decimal? Final { get; set; }
    }
}
