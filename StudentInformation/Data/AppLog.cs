using System;
using System.IO;

namespace StudentInformation.Data
{
    /// <summary>
    /// Writes unexpected errors to a file under %LOCALAPPDATA% so the UI can
    /// show a friendly message without a stack trace.
    /// </summary>
    internal static class AppLog
    {
        public static void Write(Exception exception, string context)
        {
            if (exception == null)
            {
                return;
            }

            try
            {
                string folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "NorthbridgeSIS");
                Directory.CreateDirectory(folder);

                string path = Path.Combine(folder, "error.log");
                string line = string.Format(
                    "[{0:yyyy-MM-dd HH:mm:ss}] {1}{2}{3}{4}",
                    DateTime.Now,
                    context ?? "Error",
                    Environment.NewLine,
                    exception,
                    Environment.NewLine + new string('-', 80) + Environment.NewLine);

                File.AppendAllText(path, line);
            }
            catch
            {
                // Logging must never mask the original failure.
            }
        }
    }
}
