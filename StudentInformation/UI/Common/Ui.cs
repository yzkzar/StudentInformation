using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using StudentInformation.Data;

namespace StudentInformation.UI.Common
{
    internal static class Ui
    {
        public static void ShowError(IWin32Window owner, string message, Exception exception = null)
        {
            AppLog.Write(exception, message);

            MessageBox.Show(
                owner,
                message,
                "Student Information System",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        public static void ShowDataError(IWin32Window owner, string action, Exception exception)
        {
            AppLog.Write(exception, action);

            MessageBox.Show(
                owner,
                action + Environment.NewLine + Environment.NewLine + FriendlyMessage(exception),
                "Unable to complete the action",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        public static bool Confirm(IWin32Window owner, string message, string title)
        {
            return MessageBox.Show(
                owner,
                message,
                title,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        public static void ShowInfo(IWin32Window owner, string message, string title)
        {
            MessageBox.Show(owner, message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static string FriendlyMessage(Exception exception)
        {
            SqlException sqlException = exception as SqlException;

            if (sqlException != null)
            {
                switch (sqlException.Number)
                {
                    case 2601:
                    case 2627:
                        return "A record with the same code or number already exists. Use a different value.";
                    case 547:
                        return "This record is still referenced by other records and cannot be removed. Deactivate it instead.";
                    case 208:
                        return "The database tables were not found. Run Database/schema.sql and Database/seed.sql first.";
                    case 4060:
                    case 18456:
                        return "The application could not open the database. Check the SQL Server connection in App.config.";
                }

                return "SQL Server reported an error. Check the values you entered and try again.";
            }

            return string.IsNullOrWhiteSpace(exception.Message)
                ? "An unexpected error occurred. Details were written to the error log."
                : exception.Message;
        }
    }
}
