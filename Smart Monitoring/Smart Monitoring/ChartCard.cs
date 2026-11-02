// ChartCard.cs - a graph card (bar or line) drawn with GDI+, so no extra packages are needed.
// It follows the colors in Theme.cs, shows a tooltip when you move the mouse over it, and
// passes the mouse wheel to the scrolling page it sits in.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace Smart_Monitoring
{
    public enum ChartKind { Bar, Line }

    public class ChartSeries
    {
        public string Name;
        public Color Color;
        public double?[] Values;      // null = no value (a gap in a line, an empty bar)
        public ChartSeries(string name, Color color, double?[] values) { Name = name; Color = color; Values = values; }
    }

    [ToolboxItem(true)]
    public class ChartCard : Control
    {
        private static readonly Font TitleFont = new Font("Segoe UI", 11f, FontStyle.Bold);
        private static readonly Font SmallFont = new Font("Segoe UI", 9f);
        private static readonly Font TipFont = new Font("Segoe UI", 9f);

        private string[] _cats = new string[0];
        private readonly List<ChartSeries> _series = new List<ChartSeries>();
        private int _hover = -1;
        private Point _mouse;

        [Category("Appearance")] public string Title { get; set; }
        [Category("Appearance")] public ChartKind Kind { get; set; }
        [Category("Appearance")] public string Suffix { get; set; }                 // "%", " kg", "°C"
        [Category("Appearance")] public string Format { get; set; }                 // number format, e.g. "0.##"
        [Category("Appearance")] public bool ZeroBased { get; set; }                // false = the axis fits the data (temperature)
        [Category("Appearance")] public string EmptyText { get; set; }

        public ChartCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(800, 340);
            Title = "Graph";
            Kind = ChartKind.Bar;
            Suffix = "";
            Format = "0.##";
            ZeroBased = true;
            EmptyText = "No data yet";
        }

        public void SetData(string[] categories, params ChartSeries[] series)
        {
            _cats = categories ?? new string[0];
            _series.Clear();
            _series.AddRange(series);
            _hover = -1;
            Invalidate();
        }

        // ------------------------------------------------------------ mouse
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            _mouse = e.Location;
            int idx = IndexAt(e.Location);
            _hover = idx;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = -1;
            Invalidate();
        }

        // the page behind the graph should scroll when the wheel is used over it
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            Control p = Parent;
            while (p != null && !(p is ScrollableControl && ((ScrollableControl)p).AutoScroll)) p = p.Parent;
            var sc = p as ScrollableControl;
            if (sc != null)
                sc.AutoScrollPosition = new Point(0, Math.Max(0, Math.Abs(sc.AutoScrollPosition.Y) - e.Delta));
        }

        private Rectangle PlotArea()
        {
            int top = _series.Count > 1 ? 74 : 56;
            return new Rectangle(64, top, Math.Max(10, Width - 64 - 28), Math.Max(10, Height - top - 46));
        }

        private int IndexAt(Point p)
        {
            if (_cats.Length == 0) return -1;
            var plot = PlotArea();
            if (p.X < plot.Left || p.X > plot.Right || p.Y < plot.Top - 10 || p.Y > plot.Bottom + 10) return -1;
            double slot = plot.Width / (double)_cats.Length;
            int i = (int)((p.X - plot.Left) / slot);
            return (i >= 0 && i < _cats.Length) ? i : -1;
        }

        // ------------------------------------------------------------ scale helpers
        private static double NiceNum(double x, bool round)
        {
            double exp = Math.Floor(Math.Log10(x));
            double f = x / Math.Pow(10, exp);
            double nf;
            if (round) nf = f < 1.5 ? 1 : f < 3 ? 2 : f < 7 ? 5 : 10;
            else nf = f <= 1 ? 1 : f <= 2 ? 2 : f <= 5 ? 5 : 10;
            return nf * Math.Pow(10, exp);
        }

        private static void NiceScale(double min, double max, out double niceMin, out double niceMax, out double step)
        {
            if (max - min < 1e-9) { max = min + 1; }
            double range = NiceNum(max - min, false);
            step = NiceNum(range / 4, true);
            niceMin = Math.Floor(min / step + 1e-9) * step;
            niceMax = Math.Ceiling(max / step - 1e-9) * step;
            if (niceMax - niceMin < step) niceMax = niceMin + step;
        }

        private string Fmt(double v)
        {
            return v.ToString(Format ?? "0.##", CultureInfo.InvariantCulture);
        }

        // ------------------------------------------------------------ painting
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Page);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // the card
            var r = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);
            using (var path = Theme.RoundRect(r, 14))
            using (var fill = new SolidBrush(Theme.Card))
            using (var pen = new Pen(Theme.Line))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }

            TextRenderer.DrawText(g, Title ?? "", TitleFont, new Rectangle(24, 16, Width - 48, 26), Theme.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

            // legend (only when there are several series)
            if (_series.Count > 1)
            {
                int x = 24;
                foreach (var s in _series)
                {
                    using (var b = new SolidBrush(s.Color)) g.FillRectangle(b, x, 50, 10, 10);
                    var size = TextRenderer.MeasureText(s.Name, SmallFont);
                    TextRenderer.DrawText(g, s.Name, SmallFont, new Point(x + 14, 47), Theme.Muted, TextFormatFlags.NoPadding);
                    x += 14 + size.Width + 18;
                }
            }

            // is there anything to draw?
            bool any = false;
            foreach (var s in _series)
                foreach (var v in s.Values)
                    if (v.HasValue && (Kind == ChartKind.Line || Math.Abs(v.Value) > 1e-12)) any = true;   // all-zero bars = nothing to show
            var plot = PlotArea();
            if (_cats.Length == 0 || _series.Count == 0 || !any)
            {
                TextRenderer.DrawText(g, EmptyText ?? "", SmallFont, plot, Theme.Muted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            // value range
            double dMin = double.MaxValue, dMax = double.MinValue;
            foreach (var s in _series) foreach (var v in s.Values) if (v.HasValue) { dMin = Math.Min(dMin, v.Value); dMax = Math.Max(dMax, v.Value); }
            double lo = (Kind == ChartKind.Bar || ZeroBased) ? Math.Min(0, dMin) : dMin;
            double hi = Math.Max(dMax, lo + 1e-9);
            if (Kind == ChartKind.Bar && hi <= 0) hi = 1;
            double nMin, nMax, step;
            NiceScale(lo, hi, out nMin, out nMax, out step);
            double span = nMax - nMin;

            Func<double, float> yOf = v => (float)(plot.Bottom - (v - nMin) / span * plot.Height);

            // grid lines + y labels
            int ticks = (int)Math.Round(span / step);
            using (var gridPen = new Pen(Theme.Line))
            {
                for (int i = 0; i <= ticks; i++)
                {
                    double v = nMin + i * step;
                    float y = yOf(v);
                    g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
                    TextRenderer.DrawText(g, Fmt(v), SmallFont, new Rectangle(0, (int)y - 10, plot.Left - 10, 20), Theme.Muted,
                        TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            }

            // x labels (skip some when they would overlap)
            int n = _cats.Length;
            double slot = plot.Width / (double)n;
            int maxW = 10;
            foreach (var c in _cats) maxW = Math.Max(maxW, TextRenderer.MeasureText(c, SmallFont).Width);
            int every = Math.Max(1, (int)Math.Ceiling((maxW + 10) / slot));
            for (int i = 0; i < n; i += every)
            {
                float cx = (float)(plot.Left + slot * (i + 0.5));
                int w = (int)Math.Max(slot * every, 40);
                TextRenderer.DrawText(g, _cats[i], SmallFont, new Rectangle((int)cx - w / 2, plot.Bottom + 8, w, 20), Theme.Muted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }

            // hover band
            if (_hover >= 0)
            {
                using (var band = new SolidBrush(Color.FromArgb(22, 128, 128, 128)))
                    g.FillRectangle(band, (float)(plot.Left + slot * _hover), plot.Top, (float)slot, plot.Height);
            }

            if (Kind == ChartKind.Bar) DrawBars(g, plot, slot, yOf, nMin);
            else DrawLines(g, plot, slot, yOf, n);

            if (_hover >= 0) DrawTip(g);
        }

        private void DrawBars(Graphics g, Rectangle plot, double slot, Func<double, float> yOf, double nMin)
        {
            int groups = _series.Count;
            double groupW = Math.Min(slot * 0.7, 56 * groups);
            double barW = groupW / groups;
            float baseY = yOf(Math.Max(0, nMin));
            for (int i = 0; i < _cats.Length; i++)
            {
                double x0 = plot.Left + slot * i + (slot - groupW) / 2;
                for (int s = 0; s < groups; s++)
                {
                    double? v = i < _series[s].Values.Length ? _series[s].Values[i] : null;
                    if (!v.HasValue) continue;
                    float y = yOf(v.Value);
                    float top = Math.Min(y, baseY), h = Math.Abs(baseY - y);
                    if (h < 1f) continue;
                    var rect = new RectangleF((float)(x0 + s * barW + 1), top, (float)Math.Max(2, barW - 2), h);
                    Color c = _series[s].Color;
                    if (i == _hover) c = Theme.Lighten(c, 28);
                    using (var path = TopRounded(rect, 3))
                    using (var b = new SolidBrush(c))
                        g.FillPath(b, path);
                }
            }
        }

        private static GraphicsPath TopRounded(RectangleF r, float rad)
        {
            var p = new GraphicsPath();
            float d = Math.Min(rad * 2, Math.Min(r.Width, r.Height));
            if (d < 1f) { p.AddRectangle(r); return p; }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
            p.CloseFigure();
            return p;
        }

        private void DrawLines(Graphics g, Rectangle plot, double slot, Func<double, float> yOf, int n)
        {
            bool dots = n <= 36;
            foreach (var s in _series)
            {
                var run = new List<PointF>();
                using (var pen = new Pen(s.Color, 2.2f) { LineJoin = LineJoin.Round })
                using (var brush = new SolidBrush(s.Color))
                {
                    Action flush = () =>
                    {
                        if (run.Count > 1) g.DrawLines(pen, run.ToArray());
                        run.Clear();
                    };
                    for (int i = 0; i < n; i++)
                    {
                        double? v = i < s.Values.Length ? s.Values[i] : null;
                        if (!v.HasValue) { flush(); continue; }
                        var pt = new PointF((float)(plot.Left + slot * (i + 0.5)), yOf(v.Value));
                        run.Add(pt);
                        if (dots || i == _hover)
                        {
                            float rad = i == _hover ? 4.5f : 3f;
                            g.FillEllipse(brush, pt.X - rad, pt.Y - rad, rad * 2, rad * 2);
                        }
                    }
                    flush();
                }
            }
        }

        private void DrawTip(Graphics g)
        {
            var lines = new List<KeyValuePair<string, Color>>();
            lines.Add(new KeyValuePair<string, Color>(_cats[_hover], Theme.Text));
            foreach (var s in _series)
            {
                double? v = _hover < s.Values.Length ? s.Values[_hover] : null;
                string txt = (_series.Count > 1 ? s.Name + ": " : "") + (v.HasValue ? Fmt(v.Value) + (Suffix ?? "") : "no data");
                lines.Add(new KeyValuePair<string, Color>(txt, _series.Count > 1 ? s.Color : Theme.Muted));
            }

            int w = 0;
            foreach (var l in lines) w = Math.Max(w, TextRenderer.MeasureText(l.Key, TipFont).Width);
            w += 20;
            int h = lines.Count * 19 + 12;
            int x = _mouse.X + 16, y = _mouse.Y - h - 8;
            if (x + w > Width - 6) x = _mouse.X - w - 16;
            if (x < 6) x = 6;
            if (y < 6) y = _mouse.Y + 18;
            if (y + h > Height - 6) y = Height - h - 6;

            using (var path = Theme.RoundRect(new RectangleF(x, y, w, h), 8))
            using (var fill = new SolidBrush(Theme.Input))
            using (var pen = new Pen(Theme.Line))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }
            for (int i = 0; i < lines.Count; i++)
                TextRenderer.DrawText(g, lines[i].Key, TipFont, new Rectangle(x + 10, y + 6 + i * 19, w - 14, 19), lines[i].Value,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}
