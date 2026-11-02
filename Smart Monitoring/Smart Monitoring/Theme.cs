// Theme.cs - the dark "Chick Monitor" look, plus a few custom controls.
//
// After you build the project once (Ctrl+Shift+B), these controls appear in the Toolbox
// under "Smart_Monitoring Components":  StatCard, PillButton, Badge, RoundedPanel.

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Smart_Monitoring
{
    public enum PillKind { Secondary, Primary, Danger }

    public static class Theme
    {
        public static readonly Color Page = Color.FromArgb(26, 24, 21);        // window background
        public static readonly Color Card = Color.FromArgb(38, 35, 32);        // cards and panels
        public static readonly Color Line = Color.FromArgb(66, 61, 55);        // borders
        public static readonly Color Input = Color.FromArgb(22, 20, 17);       // text boxes, drop-downs
        public static readonly Color Text = Color.FromArgb(245, 241, 234);
        public static readonly Color Muted = Color.FromArgb(165, 158, 149);
        public static readonly Color Accent = Color.FromArgb(242, 169, 59);    // amber
        public static readonly Color OnAccent = Color.FromArgb(38, 26, 6);     // text on amber / coral
        public static readonly Color AccentBack = Color.FromArgb(60, 46, 18);  // dark amber (badge)
        public static readonly Color AccentText = Color.FromArgb(242, 169, 59); // text written on top of AccentBack
        public static readonly Color Danger = Color.FromArgb(255, 123, 114);   // coral
        public static readonly Color Good = Color.FromArgb(70, 214, 140);      // green
        public static readonly Color VideoBack = Color.FromArgb(14, 22, 18);   // camera area

        // graph colors (the Dashboard)
        public static readonly Color ChartRed = Color.FromArgb(192, 57, 43);
        public static readonly Color[] Series =
        {
            Color.FromArgb(74, 144, 226),   // blue
            Color.FromArgb(242, 169, 59),   // amber
            Color.FromArgb(70, 214, 140),   // green
            Color.FromArgb(167, 139, 250),  // purple
            Color.FromArgb(255, 123, 114),  // coral
            Color.FromArgb(45, 212, 191)    // teal
        };

        public static GraphicsPath RoundRect(RectangleF r, float radius)
        {
            float d = Math.Min(radius * 2f, Math.Min(r.Width, r.Height));
            var p = new GraphicsPath();
            if (d <= 0.5f) { p.AddRectangle(r); return p; }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static Color Lighten(Color c, int amount)
        {
            return Color.FromArgb(c.A, Math.Min(255, c.R + amount), Math.Min(255, c.G + amount), Math.Min(255, c.B + amount));
        }

        // Paint the whole control tree dark. Controls that paint themselves (cards, pills...) are left alone.
        public static void Apply(Control c)
        {
            // objects drawn in the designer carry a Tag so they follow the palette:
            //   "theme" = panel that follows its parent's color, "text" / "muted" = label colors
            string tag = c.Tag as string;
            if (tag == "theme") c.BackColor = c.Parent != null ? c.Parent.BackColor : Page;
            else if (tag == "text") c.ForeColor = Text;
            else if (tag == "muted") c.ForeColor = Muted;

            if (c is Form)
            {
                c.BackColor = Page;
                c.ForeColor = Text;
            }
            else if (c is TabPage)
            {
                var tp = (TabPage)c;
                tp.UseVisualStyleBackColor = false;
                tp.BackColor = Page;
                tp.ForeColor = Text;
            }
            else if (c is DataGridView) StyleGrid((DataGridView)c);
            else if (c is TextBox)
            {
                var t = (TextBox)c; t.BackColor = Input; t.ForeColor = Text; t.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (c is NumericUpDown)
            {
                var n = (NumericUpDown)c; n.BackColor = Input; n.ForeColor = Text; n.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (c is ComboBox)
            {
                var cb = (ComboBox)c; cb.BackColor = Input; cb.ForeColor = Text; cb.FlatStyle = FlatStyle.Flat;
            }
            else if (c is DateTimePicker)
            {
                var d = (DateTimePicker)c;
                d.CalendarMonthBackground = Card; d.CalendarForeColor = Text;
                d.CalendarTitleBackColor = Accent; d.CalendarTitleForeColor = OnAccent;
                d.CalendarTrailingForeColor = Muted;
            }
            else if (c is RoundedPanel) { c.BackColor = Card; c.ForeColor = Text; }
            else if (c is StatCard) { c.BackColor = Card; }
            else if (c is PillButton || c is Badge) { }
            else if (c is Button) StyleButton((Button)c);
            else if (c is GroupBox) { c.ForeColor = Text; }

            foreach (Control child in c.Controls) Apply(child);
        }

        // plain buttons (used in the small dialogs)
        public static void StyleButton(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.UseVisualStyleBackColor = false;
            b.BackColor = Card;
            b.ForeColor = Text;
            b.FlatAppearance.BorderColor = Line;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.MouseOverBackColor = Lighten(Card, 12);
            b.Cursor = Cursors.Hand;
        }

        public static void StyleGrid(DataGridView g)
        {
            g.BackgroundColor = Page;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Line;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 36;
            g.RowTemplate.Height = Math.Max(g.RowTemplate.Height, 32);
            g.DefaultCellStyle.BackColor = Card;
            g.DefaultCellStyle.ForeColor = Text;
            g.DefaultCellStyle.SelectionBackColor = AccentBack;
            g.DefaultCellStyle.SelectionForeColor = AccentText;
            g.ColumnHeadersDefaultCellStyle.BackColor = Input;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Input;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Muted;
        }
    }

    // A rounded panel (the camera card).
    [ToolboxItem(true)]
    public class RoundedPanel : Panel
    {
        private int _radius = 14;
        private Color _border = Theme.Line;

        public RoundedPanel()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Card;
            ForeColor = Theme.Text;
            Padding = new Padding(16, 12, 16, 12);
        }

        [Category("Appearance"), DefaultValue(14)]
        public int CornerRadius { get { return _radius; } set { _radius = value; Invalidate(); } }

        [Category("Appearance"), DefaultValue(typeof(Color), "66, 61, 55")]
        public Color BorderColor { get { return _border; } set { _border = value; Invalidate(); } }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : Theme.Page);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);
            using (var path = Theme.RoundRect(r, _radius))
            using (var fill = new SolidBrush(BackColor))
            using (var pen = new Pen(_border))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }
        }
    }

    // A summary card: big value on top, small caption below ("10 d" / "Current age").
    [ToolboxItem(true)]
    public class StatCard : Control
    {
        private string _value = "-", _caption = "Caption";
        private Color _valueColor = Theme.Text;
        private Font _valueFont, _captionFont;

        public StatCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(190, 92);
            BackColor = Theme.Card;
            _valueFont = new Font("Segoe UI", 18f, FontStyle.Bold);
            _captionFont = new Font("Segoe UI", 9.5f);
        }

        [Category("Appearance"), DefaultValue("-")]
        public string Value { get { return _value; } set { _value = value ?? ""; Invalidate(); } }

        [Category("Appearance"), DefaultValue("Caption")]
        public string Caption { get { return _caption; } set { _caption = value ?? ""; Invalidate(); } }

        [Category("Appearance"), DefaultValue(typeof(Color), "245, 241, 234")]
        public Color ValueColor { get { return _valueColor; } set { _valueColor = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Page);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            var r = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);
            using (var path = Theme.RoundRect(r, 12))
            using (var fill = new SolidBrush(BackColor))
            using (var pen = new Pen(Theme.Line))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }
            TextRenderer.DrawText(g, _value, _valueFont, new Rectangle(16, 12, Width - 24, 36), _valueColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, _caption, _captionFont, new Rectangle(16, Height - 34, Width - 24, 22), Theme.Muted,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _valueFont.Dispose(); _captionFont.Dispose(); }
            base.Dispose(disposing);
        }
    }

    // A small rounded label ("Monitoring" / "Empty").
    [ToolboxItem(true)]
    public class Badge : Control
    {
        private Color _back = Theme.AccentBack, _fore = Theme.AccentText;

        public Badge()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(112, 30);
            Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        }

        [Category("Appearance"), DefaultValue(typeof(Color), "60, 46, 18")]
        public Color BadgeBack { get { return _back; } set { _back = value; Invalidate(); } }

        [Category("Appearance"), DefaultValue(typeof(Color), "242, 169, 59")]
        public Color BadgeFore { get { return _fore; } set { _fore = value; Invalidate(); } }

        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Page);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            var r = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);
            using (var path = Theme.RoundRect(r, 8))
            using (var fill = new SolidBrush(_back))
                g.FillPath(fill, path);
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, _fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    // A rounded button. Kind: Secondary (dark), Primary (amber), Danger (coral).
    // Selected = true paints it amber (used for the active tab pill).
    [ToolboxItem(true)]
    public class PillButton : Button
    {
        private bool _hover, _down, _selected;
        private PillKind _kind = PillKind.Secondary;
        private int _radius = 10;

        public PillButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            Size = new Size(110, 36);
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        }

        [Category("Appearance"), DefaultValue(PillKind.Secondary)]
        public PillKind Kind { get { return _kind; } set { _kind = value; Invalidate(); } }

        [Category("Appearance"), DefaultValue(false)]
        public bool Selected { get { return _selected; } set { _selected = value; Invalidate(); } }

        [Category("Appearance"), DefaultValue(10)]
        public int CornerRadius { get { return _radius; } set { _radius = value; Invalidate(); } }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }
        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Page);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Color fill, border, text;
            if (_selected || _kind == PillKind.Primary) { fill = Theme.Accent; border = Theme.Accent; text = Theme.OnAccent; }
            else if (_kind == PillKind.Danger) { fill = Theme.Danger; border = Theme.Danger; text = Theme.OnAccent; }
            else { fill = Theme.Input; border = Theme.Line; text = Theme.Text; }

            if (!Enabled) { fill = Theme.Card; border = Theme.Line; text = Theme.Muted; }
            else if (_down) fill = Color.FromArgb(Math.Max(0, fill.R - 20), Math.Max(0, fill.G - 20), Math.Max(0, fill.B - 20));
            else if (_hover) { fill = Theme.Lighten(fill, 16); if (_kind == PillKind.Secondary && !_selected) border = Theme.Accent; }

            var r = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);
            using (var path = Theme.RoundRect(r, _radius))
            using (var b = new SolidBrush(fill))
            using (var pen = new Pen(border))
            {
                g.FillPath(b, path);
                g.DrawPath(pen, path);
            }
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}
