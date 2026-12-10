using System;
using System.Threading;
using System.Windows.Forms;
using StudentInformation.UI.Auth;
using StudentInformation.UI.Common;

namespace StudentInformation
{
    internal static class Program
    {
        private static bool reportingException;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            Application.Run(new LoginForm());
        }

        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            ReportUnexpectedError(e.Exception);
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            ReportUnexpectedError(e.ExceptionObject as Exception);
        }

        /// <summary>
        /// Reports an unexpected error once. The guard prevents a failure inside
        /// the handler from re-entering it and looping.
        /// </summary>
        private static void ReportUnexpectedError(Exception exception)
        {
            if (reportingException)
            {
                return;
            }

            reportingException = true;

            try
            {
                Ui.ShowError(
                    null,
                    "The application hit an unexpected error. Details were written to the error log.",
                    exception);
            }
            catch
            {
                // Reporting must never raise another error.
            }
            finally
            {
                reportingException = false;
            }
        }
    }
}
