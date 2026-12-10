using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudentInformation.UI.Theme
{
    /// <summary>
    /// White card with the moderate corner radius and thin border used
    /// throughout the approved layout.
    /// </summary>
    public class CardPanel : Panel
    {
        private int radius = 12;
        private Color surfaceColor = Color.White;
        private Color borderColor = AppTheme.Border;

        public CardPanel()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            BackColor = Color.White;
            Padding = new Padding(20);
        }

        public int Radius
        {
            get { return radius; }
            set { radius = value; Invalidate(); }
        }

        public Color SurfaceColor
        {
            get { return surfaceColor; }
            set { surfaceColor = value; BackColor = value; Invalidate(); }
        }

        public Color BorderColor
        {
            get { return borderColor; }
            set { borderColor = value; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : AppTheme.PageBackground);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);

            using (GraphicsPath path = AppTheme.RoundedRectangle(bounds, Radius))
            using (SolidBrush brush = new SolidBrush(SurfaceColor))
            using (Pen pen = new Pen(BorderColor, 1f))
            {
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }
        }
    }
}
