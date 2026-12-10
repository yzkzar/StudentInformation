using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace StudentInformation.UI.Theme
{
    /// <summary>
    /// Single-line input with the thin rounded outline, focus accent, cue text,
    /// and inline invalid state used by the sign-in and password forms.
    /// </summary>
    public class FlatTextBox : Panel
    {
        private const int EmSetCueBanner = 0x1501;

        private readonly TextBox input;
        private bool invalid;
        private string placeholderText;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        public FlatTextBox()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            Height = 42;
            BackColor = Color.White;
            Padding = new Padding(12, 0, 12, 0);
            TabStop = false;

            input = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = AppTheme.Font(10f),
                BackColor = Color.White,
                ForeColor = AppTheme.Text
            };

            input.TextChanged += InputOnTextChanged;
            input.GotFocus += (sender, args) => Invalidate();
            input.LostFocus += (sender, args) => Invalidate();
            input.HandleCreated += (sender, args) => ApplyCueBanner();

            Controls.Add(input);
        }

        public new string Text
        {
            get { return input.Text; }
            set { input.Text = value; }
        }

        public string PlaceholderText
        {
            get { return placeholderText; }
            set
            {
                placeholderText = value;
                ApplyCueBanner();
            }
        }

        public bool UseSystemPasswordChar
        {
            get { return input.UseSystemPasswordChar; }
            set { input.UseSystemPasswordChar = value; }
        }

        public bool ReadOnly
        {
            get { return input.ReadOnly; }
            set { input.ReadOnly = value; }
        }

        public int MaxLength
        {
            get { return input.MaxLength; }
            set { input.MaxLength = value; }
        }

        public bool IsInvalid
        {
            get { return invalid; }
            set { invalid = value; Invalidate(); }
        }

        public string InputAccessibleName
        {
            set { input.AccessibleName = value; }
        }

        public event EventHandler InputTextChanged;

        public void FocusInput()
        {
            input.Focus();
            input.SelectAll();
        }

        public void Clear()
        {
            input.Clear();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (input != null)
            {
                input.SetBounds(
                    Padding.Left,
                    Math.Max(0, (Height - input.PreferredHeight) / 2),
                    Math.Max(10, Width - Padding.Horizontal),
                    input.PreferredHeight);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            input.Focus();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : AppTheme.Surface);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            Color borderColor = IsInvalid
                ? AppTheme.Error
                : (input.Focused ? AppTheme.Secondary : AppTheme.Border);

            using (GraphicsPath path = AppTheme.RoundedRectangle(bounds, 8))
            using (SolidBrush brush = new SolidBrush(Color.White))
            using (Pen pen = new Pen(borderColor, input.Focused || IsInvalid ? 1.6f : 1f))
            {
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }
        }

        private void InputOnTextChanged(object sender, EventArgs e)
        {
            if (invalid)
            {
                invalid = false;
            }

            Invalidate();

            EventHandler handler = InputTextChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void ApplyCueBanner()
        {
            if (input.IsHandleCreated && !string.IsNullOrEmpty(placeholderText))
            {
                SendMessage(input.Handle, EmSetCueBanner, new IntPtr(1), placeholderText);
            }
        }
    }
}
