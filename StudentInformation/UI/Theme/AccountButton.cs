using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudentInformation.UI.Theme
{
    /// <summary>
    /// Topbar identity control showing avatar initials, account name, role,
    /// and the account menu affordance.
    /// </summary>
    public class AccountButton : Control
    {
        private bool hovered;
        private string accountName = string.Empty;
        private string accountRole = string.Empty;

        public AccountButton()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.Selectable,
                true);

            Size = new Size(270, 44);
            Font = AppTheme.Font(9.25f, FontStyle.Bold);
            Cursor = Cursors.Hand;
            TabStop = true;
            AccessibleRole = AccessibleRole.PushButton;
        }

        public string AccountName
        {
            get { return accountName; }
            set
            {
                accountName = value ?? string.Empty;
                AccessibleName = "Account menu for " + accountName;
                Invalidate();
            }
        }

        public string AccountRole
        {
            get { return accountRole; }
            set { accountRole = value ?? string.Empty; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : AppTheme.Surface);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);

            if (hovered)
            {
                using (GraphicsPath path = AppTheme.RoundedRectangle(bounds, 8))
                using (SolidBrush brush = new SolidBrush(AppTheme.PageBackground))
                {
                    e.Graphics.FillPath(brush, path);
                }
            }

            if (Focused && ShowFocusCues)
            {
                Rectangle focusBounds = Rectangle.Inflate(bounds, -3, -3);
                using (GraphicsPath path = AppTheme.RoundedRectangle(focusBounds, 6))
                using (Pen pen = new Pen(Color.FromArgb(150, AppTheme.Secondary), 1f))
                {
                    pen.DashStyle = DashStyle.Dot;
                    e.Graphics.DrawPath(pen, path);
                }
            }

            Rectangle avatar = new Rectangle(8, (Height - 32) / 2, 32, 32);

            using (SolidBrush brush = new SolidBrush(AppTheme.LightBlue))
            {
                e.Graphics.FillEllipse(brush, avatar);
            }

            using (Font initialsFont = AppTheme.Font(9f, FontStyle.Bold))
            {
                TextRenderer.DrawText(
                    e.Graphics,
                    AppTheme.Initials(AccountName),
                    initialsFont,
                    avatar,
                    AppTheme.Primary,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            int textLeft = avatar.Right + 10;
            int chevronWidth = 24;

            using (Font nameFont = AppTheme.Font(9f, FontStyle.Bold))
            using (Font roleFont = AppTheme.Font(8f))
            {
                TextRenderer.DrawText(
                    e.Graphics,
                    AccountName,
                    nameFont,
                    new Rectangle(textLeft, 7, Width - textLeft - chevronWidth - 6, 18),
                    AppTheme.Text,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                TextRenderer.DrawText(
                    e.Graphics,
                    AccountRole,
                    roleFont,
                    new Rectangle(textLeft, 25, Width - textLeft - chevronWidth - 6, 16),
                    AppTheme.TextMuted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }

            using (Font chevronFont = AppTheme.IconFont(9f))
            {
                TextRenderer.DrawText(
                    e.Graphics,
                    "\uE70D",
                    chevronFont,
                    new Rectangle(Width - chevronWidth - 4, 0, chevronWidth, Height),
                    AppTheme.TextMuted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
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
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space || e.KeyCode == Keys.Down)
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
    }
}
