using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudentInformation.UI.Theme
{
    /// <summary>
    /// Shared visual language for the desktop app, ported from the approved
    /// blue-and-white Student Information System layout.
    /// </summary>
    internal static class AppTheme
    {
        public static readonly Color Primary = FromHex("#2563A6");
        public static readonly Color PrimaryStrong = FromHex("#1C5089");
        public static readonly Color Navy = FromHex("#17365D");
        public static readonly Color Secondary = FromHex("#4A90D9");
        public static readonly Color LightBlue = FromHex("#EAF3FB");
        public static readonly Color LightBlueStrong = FromHex("#D9E9F8");
        public static readonly Color PageBackground = FromHex("#F4F8FC");
        public static readonly Color Surface = FromHex("#FFFFFF");
        public static readonly Color Text = FromHex("#243447");
        public static readonly Color TextMuted = FromHex("#718096");
        public static readonly Color Border = FromHex("#DCE5EF");
        public static readonly Color BorderStrong = FromHex("#C4D3E3");
        public static readonly Color Success = FromHex("#2E8B67");
        public static readonly Color Warning = FromHex("#D69E36");
        public static readonly Color Error = FromHex("#D9534F");
        public static readonly Color ErrorText = FromHex("#B33F3B");
        public static readonly Color ErrorBackground = FromHex("#FBEDEC");
        public static readonly Color ErrorBorder = FromHex("#F0C9C7");
        public static readonly Color SidebarMuted = FromHex("#93A9C2");
        public static readonly Color SidebarHeading = FromHex("#7E97B3");

        public const string BaseFontFamily = "Century Gothic";
        public const string IconFontFamily = "Segoe MDL2 Assets";

        public static Font Font(float size, FontStyle style = FontStyle.Regular)
        {
            return new Font(BaseFontFamily, size, style, GraphicsUnit.Point);
        }

        public static Font IconFont(float size)
        {
            return new Font(IconFontFamily, size, FontStyle.Regular, GraphicsUnit.Point);
        }

        public static Color FromHex(string value)
        {
            return ColorTranslator.FromHtml(value);
        }

        public static Color Mix(Color from, Color to, double amount)
        {
            amount = Math.Max(0d, Math.Min(1d, amount));

            return Color.FromArgb(
                (int)Math.Round(from.R + ((to.R - from.R) * amount)),
                (int)Math.Round(from.G + ((to.G - from.G) * amount)),
                (int)Math.Round(from.B + ((to.B - from.B) * amount)));
        }

        public static GraphicsPath RoundedRectangle(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                return path;
            }

            if (radius <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));

            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }

        /// <summary>
        /// Applies the shared table styling used by dashboard and module lists.
        /// </summary>
        public static void StyleDataGrid(DataGridView grid)
        {
            grid.BackgroundColor = Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = Border;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 40;
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.Font = Font(9f);

            grid.ColumnHeadersDefaultCellStyle.BackColor = PageBackground;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextMuted;
            grid.ColumnHeadersDefaultCellStyle.Font = Font(8.25f, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = PageBackground;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextMuted;

            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = Text;
            grid.DefaultCellStyle.SelectionBackColor = LightBlue;
            grid.DefaultCellStyle.SelectionForeColor = Text;
            grid.DefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            grid.DefaultCellStyle.Font = Font(9f);
        }

        /// <summary>
        /// Converts a designer pixel value to the current DPI scale so fixed
        /// card layouts stay proportional on high-DPI displays.
        /// </summary>
        public static int Scale(Control control, int value)
        {
            if (control == null)
            {
                return value;
            }

            using (Graphics graphics = control.CreateGraphics())
            {
                return (int)Math.Round(value * (graphics.DpiX / 96f));
            }
        }

        public static string Initials(string account)
        {
            if (string.IsNullOrWhiteSpace(account))
            {
                return "?";
            }

            string name = account.Trim();

            int at = name.IndexOf('@');
            if (at > 0)
            {
                name = name.Substring(0, at);
            }

            string[] parts = name.Split(new[] { '.', '_', '-', ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
            {
                return name.Substring(0, 1).ToUpperInvariant();
            }

            if (parts.Length == 1)
            {
                string single = parts[0];
                return single.Length == 1
                    ? single.ToUpperInvariant()
                    : single.Substring(0, 2).ToUpperInvariant();
            }

            return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpperInvariant();
        }
    }
}
