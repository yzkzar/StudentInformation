using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudentInformation.UI.Theme
{
    public enum ButtonVariant
    {
        Primary,
        Secondary,
        Ghost,
        Danger
    }

    /// <summary>
    /// Flat button with the rounded corners, restrained hover states, and
    /// visible keyboard focus ring used by the desktop layout.
    /// </summary>
    public class RoundedButton : Button
    {
        private ButtonVariant variant = ButtonVariant.Primary;
        private int radius = 8;
        private bool hovered;
        private bool pressed;

        public RoundedButton()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.Transparent;
            Font = AppTheme.Font(9.25f, FontStyle.Bold);
            Height = 40;
            Cursor = Cursors.Hand;
            UseVisualStyleBackColor = false;
        }

        public ButtonVariant Variant
        {
            get { return variant; }
            set { variant = value; Invalidate(); }
        }

        public int Radius
        {
            get { return radius; }
            set { radius = value; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : AppTheme.PageBackground);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            Color background;
            Color foreground;
            Color border = Color.Empty;

            GetColors(out background, out foreground, out border);

            using (GraphicsPath path = AppTheme.RoundedRectangle(bounds, Radius))
            {
                using (SolidBrush brush = new SolidBrush(background))
                {
                    e.Graphics.FillPath(brush, path);
                }

                if (border != Color.Empty)
                {
                    using (Pen pen = new Pen(border, 1f))
                    {
                        e.Graphics.DrawPath(pen, path);
                    }
                }

                if (Focused && ShowFocusCues)
                {
                    Rectangle focusBounds = Rectangle.Inflate(bounds, -4, -4);
                    using (GraphicsPath focusPath = AppTheme.RoundedRectangle(focusBounds, Math.Max(2, Radius - 3)))
                    using (Pen pen = new Pen(Color.FromArgb(150, AppTheme.Secondary), 1f))
                    {
                        pen.DashStyle = DashStyle.Dot;
                        e.Graphics.DrawPath(pen, focusPath);
                    }
                }
            }

            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                ClientRectangle,
                foreground,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void GetColors(out Color background, out Color foreground, out Color border)
        {
            background = AppTheme.Primary;
            foreground = Color.White;
            border = Color.Empty;

            switch (Variant)
            {
                case ButtonVariant.Secondary:
                    background = hovered ? AppTheme.LightBlue : AppTheme.Surface;
                    foreground = AppTheme.Text;
                    border = pressed ? AppTheme.Secondary : AppTheme.Border;
                    break;
                case ButtonVariant.Ghost:
                    background = hovered ? AppTheme.LightBlue : AppTheme.Surface;
                    foreground = AppTheme.Primary;
                    border = Color.Empty;
                    break;
                case ButtonVariant.Danger:
                    background = hovered ? AppTheme.FromHex("#C7433F") : AppTheme.Error;
                    foreground = Color.White;
                    border = Color.Empty;
                    break;
                default:
                    background = hovered ? AppTheme.PrimaryStrong : AppTheme.Primary;
                    foreground = Color.White;
                    border = Color.Empty;
                    break;
            }

            if (pressed && Variant == ButtonVariant.Primary)
            {
                background = AppTheme.Navy;
            }

            if (!Enabled)
            {
                background = Variant == ButtonVariant.Secondary
                    ? AppTheme.PageBackground
                    : AppTheme.FromHex("#E3EAF2");
                foreground = AppTheme.FromHex("#98A6B8");
                border = Variant == ButtonVariant.Secondary ? AppTheme.Border : Color.Empty;
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hovered = false;
            pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            pressed = true;
            Invalidate();
            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            pressed = false;
            Invalidate();
            base.OnMouseUp(mevent);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Cursor = Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
            base.OnEnabledChanged(e);
        }
    }
}
