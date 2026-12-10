using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudentInformation.UI.Theme
{
    /// <summary>
    /// Draws the Northbridge College open-book mark without external assets.
    /// </summary>
    public class BrandMark : Control
    {
        public BrandMark()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            Size = new Size(44, 44);
            BackColor = Color.Transparent;
            AccessibleRole = AccessibleRole.Graphic;
            AccessibleName = "Northbridge College";
        }

        public Color MarkColor { get; set; } = AppTheme.Navy;

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : AppTheme.PageBackground);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            float size = System.Math.Min(Width, Height);
            float offsetX = (Width - size) / 2f;
            float offsetY = (Height - size) / 2f;

            RectangleF square = new RectangleF(offsetX, offsetY, size, size);

            using (GraphicsPath squarePath = AppTheme.RoundedRectangle(
                Rectangle.Round(square),
                (int)System.Math.Round(size * 0.208f)))
            using (SolidBrush brush = new SolidBrush(MarkColor))
            {
                e.Graphics.FillPath(brush, squarePath);
            }

            // Coordinates mirror assets/images/brand-mark.svg (48 x 48 view box).
            float ScaleX(float x) { return offsetX + (x / 48f * size); }
            float ScaleY(float y) { return offsetY + (y / 48f * size); }

            float left = ScaleX(11.5f);
            float right = ScaleX(36.5f);
            float middle = ScaleX(24f);
            float top = ScaleY(17.75f);
            float bottom = ScaleY(31.25f);
            float lift = ScaleY(2.05f) - ScaleY(0f);
            float drop = ScaleY(1.9f) - ScaleY(0f);

            using (GraphicsPath book = new GraphicsPath())
            {
                book.StartFigure();
                book.AddBezier(
                    new PointF(left, top),
                    new PointF(left + ((middle - left) * 0.34f), top - lift),
                    new PointF(left + ((middle - left) * 0.76f), top - lift),
                    new PointF(middle, top));
                book.AddBezier(
                    new PointF(middle, top),
                    new PointF(middle + ((right - middle) * 0.24f), top - lift),
                    new PointF(middle + ((right - middle) * 0.66f), top - lift),
                    new PointF(right, top));
                book.AddLine(new PointF(right, top), new PointF(right, bottom));
                book.AddBezier(
                    new PointF(right, bottom),
                    new PointF(right - ((right - middle) * 0.34f), bottom - drop),
                    new PointF(right - ((right - middle) * 0.76f), bottom - drop),
                    new PointF(middle, bottom));
                book.AddBezier(
                    new PointF(middle, bottom),
                    new PointF(middle - ((middle - left) * 0.24f), bottom - drop),
                    new PointF(middle - ((middle - left) * 0.66f), bottom - drop),
                    new PointF(left, bottom));
                book.CloseFigure();

                using (Pen pen = new Pen(Color.White, System.Math.Max(1.4f, size * 0.042f)))
                {
                    pen.LineJoin = LineJoin.Round;
                    e.Graphics.DrawPath(pen, book);
                }
            }

            using (Pen pen = new Pen(Color.White, System.Math.Max(1.4f, size * 0.042f)))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                e.Graphics.DrawLine(pen, middle, top, middle, bottom);
            }
        }
    }
}
