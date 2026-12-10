using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudentInformation.UI.Theme
{
    /// <summary>
    /// Sidebar navigation item with a label, line icon, active state, and an
    /// optional "Soon" marker for modules that are not part of this build yet.
    /// </summary>
    public class NavButton : Control
    {
        private bool active;
        private bool comingSoon;
        private bool hovered;
        private bool pressed;

        public NavButton()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.Selectable,
                true);

            Font = AppTheme.Font(9.25f);
            ForeColor = Color.White;
            Height = 36;
            TabStop = true;
            AccessibleRole = AccessibleRole.PushButton;
            Cursor = Cursors.Hand;
        }

        public string Glyph { get; set; }

        public bool Active
        {
            get { return active; }
            set { active = value; Invalidate(); }
        }

        public bool ComingSoon
        {
            get { return comingSoon; }
            set
            {
                comingSoon = value;
                if (value)
                {
                    Enabled = false;
                }

                Invalidate();
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : AppTheme.Navy);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            Color labelColor;
            Color iconColor;

            if (!Enabled)
            {
                labelColor = AppTheme.FromHex("#6F89A6");
                iconColor = AppTheme.FromHex("#6F89A6");
            }
            else if (Active)
            {
                labelColor = AppTheme.Navy;
                iconColor = AppTheme.Primary;
            }
            else
            {
                labelColor = AppTheme.SidebarMuted;
                iconColor = AppTheme.SidebarMuted;
            }

            if (Active)
            {
                using (GraphicsPath path = AppTheme.RoundedRectangle(bounds, 8))
                using (SolidBrush brush = new SolidBrush(AppTheme.LightBlue))
                {
                    e.Graphics.FillPath(brush, path);
                }
            }
            else if (hovered && Enabled)
            {
                using (GraphicsPath path = AppTheme.RoundedRectangle(bounds, 8))
                using (SolidBrush brush = new SolidBrush(AppTheme.Mix(AppTheme.Navy, Color.White, 0.08)))
                {
                    e.Graphics.FillPath(brush, path);
                }
            }

            if (pressed && Enabled && !Active)
            {
                using (GraphicsPath path = AppTheme.RoundedRectangle(bounds, 8))
                using (SolidBrush brush = new SolidBrush(AppTheme.Mix(AppTheme.Navy, Color.White, 0.13)))
                {
                    e.Graphics.FillPath(brush, path);
                }
            }

            if (Active)
            {
                Rectangle accent = new Rectangle(0, 10, 3, Height - 20);
                using (SolidBrush brush = new SolidBrush(AppTheme.Secondary))
                {
                    e.Graphics.FillRectangle(brush, accent);
                }
            }

            if (Focused && ShowFocusCues)
            {
                Rectangle focusBounds = Rectangle.Inflate(bounds, -3, -3);
                using (GraphicsPath path = AppTheme.RoundedRectangle(focusBounds, 6))
                using (Pen pen = new Pen(Color.FromArgb(140, AppTheme.Secondary), 1f))
                {
                    pen.DashStyle = DashStyle.Dot;
                    e.Graphics.DrawPath(pen, path);
                }
            }

            if (!string.IsNullOrEmpty(Glyph))
            {
                using (Font iconFont = AppTheme.IconFont(11.5f))
                {
                    TextRenderer.DrawText(
                        e.Graphics,
                        Glyph,
                        iconFont,
                        new Rectangle(12, 0, 24, Height),
                        iconColor,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
                }
            }

            int labelRight = Width - 12;
            if (comingSoon)
            {
                labelRight = Width - 48;
                using (Font soonFont = AppTheme.Font(7.25f, FontStyle.Bold))
                {
                    TextRenderer.DrawText(
                        e.Graphics,
                        "SOON",
                        soonFont,
                        new Rectangle(Width - 48, 0, 38, Height),
                        AppTheme.FromHex("#5F7895"),
                        TextFormatFlags.VerticalCenter | TextFormatFlags.Right | TextFormatFlags.NoPadding);
                }
            }

            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                new Rectangle(44, 0, Math.Max(10, labelRight - 44), Height),
                labelColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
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

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (Enabled && (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space))
            {
                OnClick(EventArgs.Empty);
                e.Handled = true;
                return;
            }

            base.OnKeyDown(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            Invalidate();
            base.OnGotFocus(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            Invalidate();
            base.OnLostFocus(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Cursor = Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
            base.OnEnabledChanged(e);
        }
    }
}
