using System;
using System.Data;
using StudentInformation.Data;
using StudentInformation.Data.Repositories;
using StudentInformation.UI.Common;

namespace StudentInformation.UI.Records
{
    internal sealed class StudentRecordsPage : ModulePage
    {
        private readonly StudentRepository repository = new StudentRepository();
        private readonly bool studentView;
        private readonly int instructorScope;

        public StudentRecordsPage()
            : base(
                "Student records",
                "Read-only academic record with the current enrollment, completed subjects, weighted average, and units earned.",
                false,
                false,
                false,
                true,
                "New student")
        {
            openButton.Text = "Open record";

            AppSession session = AppSession.Current;
            studentView = session != null && session.IsStudent;
            instructorScope = session != null && session.IsInstructor
                ? session.InstructorId ?? -1
                : 0;

            if (studentView)
            {
                titleLabel.Text = "My record";
                subtitleLabel.Text = "Your enrollment, completed subjects, weighted average, and units earned. Contact the registrar to correct a record.";
                openButton.Text = "Open my record";
                deleteButton.Visible = false;
            }
            else if (instructorScope != 0)
            {
                subtitleLabel.Text = "Records for students enrolled in your sections. Contact the registrar to correct a record.";
            }
        }

        protected override DataTable LoadData(string search)
        {
            if (studentView)
            {
                int studentId = AppSession.Current == null || !AppSession.Current.StudentId.HasValue
                    ? 0
                    : AppSession.Current.StudentId.Value;

                if (studentId == 0)
                {
                    return new DataTable();
                }

                DataTable own = repository.GetAll(search, null, null, string.Empty);

                DataView view = own.DefaultView;
                view.RowFilter = "Id = " + studentId;
                return view.ToTable();
            }

            return repository.GetAll(search, null, null, string.Empty, instructorScope);
        }

        protected override bool OpenRecord(int id)
        {
            if (studentView &&
                (AppSession.Current == null || !AppSession.Current.StudentId.HasValue || AppSession.Current.StudentId.Value != id))
            {
                return false;
            }

            using (StudentRecordDialog dialog = new StudentRecordDialog(id))
            {
                dialog.ShowDialog(this);
            }

            return false;
        }
    }
}
