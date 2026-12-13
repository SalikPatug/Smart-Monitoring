

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Smart_Monitoring
{
    public enum Align { Left, Right, Center }

    public class ReportColumn
    {
        public string Header;
        public float Weight;        // relative width
        public Align Align;
        public ReportColumn(string header, float weight, Align align = Align.Left) { Header = header; Weight = weight; Align = align; }
    }

    public class ReportDoc
    {
        // ---------- content ----------
        public string Org = "Smart Poultry Monitoring and Environmental Control System";
        public string Title = "Report";
        public List<string> FilterLines = new List<string>();      // "Period: ...", "Room: ..." shown under the title
        public string PreparedBy = "";
        public string Generated = "";
        public List<KeyValuePair<string, string>> Summary = new List<KeyValuePair<string, string>>();   // the boxes at the top
        public List<ReportColumn> Columns = new List<ReportColumn>();
        public List<string[]> Rows = new List<string[]>();
        public string[] Totals;                                     // optional last row ("Total" / "Average")
        public bool Signatures = true;                              // "Prepared by / Checked by" lines on the last page

        // ---------- paper (portrait size, in 1/100 inch) ----------
        public string PaperName = "A4";
        public float PaperW = 827, PaperH = 1169;
        public bool Landscape;
        public float PageW { get { return Landscape ? PaperH : PaperW; } }
        public float PageH { get { return Landscape ? PaperW : PaperH; } }

        // ---------- look ----------
        private const float ML = 50, MR = 50, MT = 45, MB = 45;
        private const float PadX = 5, PadY = 4, MinRow = 22, HeaderH = 26, FooterH = 30;
        private static readonly Color Ink = Color.FromArgb(30, 34, 40);
        private static readonly Color Muted = Color.FromArgb(110, 118, 130);
        private static readonly Color Line = Color.FromArgb(205, 210, 218);
        private static readonly Color HeadFill = Color.FromArgb(232, 235, 240);
        private static readonly Color Zebra = Color.FromArgb(247, 248, 250);
        private static readonly Color Amber = Color.FromArgb(242, 169, 59);

        // fonts are measured in the same unit as the page (1/100 inch): 1 point = 100/72 units
        private static Font F(float pt, FontStyle style) { return new Font("Segoe UI", pt * 100f / 72f, style, GraphicsUnit.World); }
        private static readonly Font FOrg = F(8, FontStyle.Bold), FTitle = F(20, FontStyle.Bold), FSub = F(9, FontStyle.Regular),
                                     FBody = F(8.5f, FontStyle.Regular), FBodyB = F(8.5f, FontStyle.Bold), FHead = F(8.5f, FontStyle.Bold),
                                     FSmall = F(7.5f, FontStyle.Regular), FBig = F(14, FontStyle.Bold), FPageTitle = F(11, FontStyle.Bold);

        // ---------- layout results ----------
        private float[] _colW = new float[0];
        private float[] _rowH = new float[0];
        private readonly List<int[]> _pages = new List<int[]>();    // [first row, end row) on each page
        private float _firstTop, _otherTop;

        public int PageCount { get { return Math.Max(1, _pages.Count); } }

        private List<string[]> AllRows()
        {
            var l = new List<string[]>(Rows);
            if (Totals != null) l.Add(Totals);
            return l;
        }

        private float FirstPageTop()
        {
            float y = MT + 16 + 38 + 14;                       // org line, title, rule
            y += FilterLines.Count * 14 + 16;                  // filters + "generated" line
            if (Summary.Count > 0) y += 66;                    // summary boxes
            return y + 8;
        }

        // call after the content (and paper / orientation) is set
        public void Layout()
        {
            float tableW = PageW - ML - MR;
            float sum = 0;
            foreach (var c in Columns) sum += c.Weight;
            if (sum <= 0) sum = 1;
            _colW = new float[Columns.Count];
            for (int i = 0; i < Columns.Count; i++) _colW[i] = tableW * Columns[i].Weight / sum;

            _firstTop = FirstPageTop();
            _otherTop = MT + 34;

            var rows = AllRows();
            _rowH = new float[rows.Count];
            using (var bmp = new Bitmap(1, 1))
            using (var g = Graphics.FromImage(bmp))
            using (var sf = new StringFormat(StringFormat.GenericDefault) { Trimming = StringTrimming.EllipsisWord })
            {
                g.PageUnit = GraphicsUnit.Pixel;
                for (int r = 0; r < rows.Count; r++)
                {
                    Font f = (Totals != null && r == rows.Count - 1) ? FBodyB : FBody;
                    float lineH = f.GetHeight(g);
                    float h = 0;
                    for (int c = 0; c < Columns.Count; c++)
                    {
                        string t = c < rows[r].Length ? rows[r][c] ?? "" : "";
                        var size = g.MeasureString(t, f, (int)Math.Max(10, _colW[c] - 2 * PadX), sf);
                        h = Math.Max(h, Math.Min(size.Height, lineH * 3 + 1));          // at most 3 lines per cell
                    }
                    _rowH[r] = Math.Max(MinRow, h + 2 * PadY);
                }
            }

            // put the rows on pages
            _pages.Clear();
            float bottom = PageH - MB - FooterH;
            int idx = 0, pageNo = 0;
            float lastTop = 0, lastUsed = 0;
            while (true)
            {
                float top = (pageNo == 0 ? _firstTop : _otherTop) + HeaderH;
                float used = 0;
                int start = idx;
                while (idx < rows.Count && (idx == start || used + _rowH[idx] <= bottom - top))
                {
                    used += _rowH[idx];
                    idx++;
                }
                _pages.Add(new[] { start, idx });
                lastTop = top; lastUsed = used;
                pageNo++;
                if (idx >= rows.Count) break;
            }
            // the signature lines need about 1.2 inch; if they do not fit, they get a page of their own
            if (Signatures && rows.Count > 0 && bottom - (lastTop + lastUsed) < 120)
                _pages.Add(new[] { rows.Count, rows.Count });
        }

        // ---------- drawing ----------
        public void DrawPage(Graphics g, int page)
        {
            if (page < 0 || page >= PageCount) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            var rows = AllRows();
            var range = _pages.Count > 0 ? _pages[page] : new[] { 0, 0 };
            bool first = page == 0;
            bool last = page == PageCount - 1;
            bool signaturePageOnly = range[0] == range[1] && rows.Count > 0;
            float tableW = PageW - ML - MR;

            using (var ink = new SolidBrush(Ink))
            using (var muted = new SolidBrush(Muted))
            using (var linePen = new Pen(Line, 0.8f))
            using (var left = new StringFormat { Trimming = StringTrimming.EllipsisWord, Alignment = StringAlignment.Near })
            using (var right = new StringFormat { Trimming = StringTrimming.EllipsisWord, Alignment = StringAlignment.Far })
            using (var center = new StringFormat { Trimming = StringTrimming.EllipsisWord, Alignment = StringAlignment.Center })
            {
                float y;

                // ---- header ----
                if (first)
                {
                    g.DrawString(Org.ToUpperInvariant(), FOrg, muted, ML, MT);
                    g.DrawString(Title, FTitle, ink, ML, MT + 14);
                    y = MT + 14 + 38;
                    g.DrawLine(linePen, ML, y, ML + tableW, y);
                    using (var amber = new SolidBrush(Amber)) g.FillRectangle(amber, ML, y - 1.5f, 70, 3);
                    y += 10;
                    foreach (var line in FilterLines) { g.DrawString(line, FSub, ink, ML, y); y += 14; }
                    g.DrawString("Generated " + Generated + "      Prepared by " + PreparedBy, FSub, muted, ML, y);
                    y += 22;

                    if (Summary.Count > 0)
                    {
                        float gap = 10, bw = (tableW - gap * (Summary.Count - 1)) / Summary.Count;
                        for (int i = 0; i < Summary.Count; i++)
                        {
                            float bx = ML + i * (bw + gap);
                            using (var path = RoundRect(new RectangleF(bx, y, bw, 52), 6))
                            using (var fill = new SolidBrush(Zebra))
                            {
                                g.FillPath(fill, path);
                                g.DrawPath(linePen, path);
                            }
                            g.DrawString(Summary[i].Value, FBig, ink, new RectangleF(bx + 8, y + 5, bw - 12, 24), left);
                            g.DrawString(Summary[i].Key, FSmall, muted, new RectangleF(bx + 8, y + 31, bw - 12, 16), left);
                        }
                    }
                }
                else
                {
                    g.DrawString(Title, FPageTitle, ink, ML, MT);
                    g.DrawString(Org, FSmall, muted, new RectangleF(ML, MT + 2, tableW, 14), right);
                    g.DrawLine(linePen, ML, MT + 22, ML + tableW, MT + 22);
                }

                float tableTop = first ? _firstTop : _otherTop;
                float yEnd = tableTop;

                // ---- table ----
                if (!signaturePageOnly)
                {
                    // header row
                    using (var fill = new SolidBrush(HeadFill)) g.FillRectangle(fill, ML, tableTop, tableW, HeaderH);
                    float x = ML;
                    for (int c = 0; c < Columns.Count; c++)
                    {
                        var sf = Columns[c].Align == Align.Right ? right : Columns[c].Align == Align.Center ? center : left;
                        g.DrawString(Columns[c].Header, FHead, ink, new RectangleF(x + PadX, tableTop + 6, _colW[c] - 2 * PadX, HeaderH - 8), sf);
                        x += _colW[c];
                    }
                    g.DrawLine(linePen, ML, tableTop, ML + tableW, tableTop);
                    g.DrawLine(linePen, ML, tableTop + HeaderH, ML + tableW, tableTop + HeaderH);

                    y = tableTop + HeaderH;
                    if (rows.Count == 0)
                    {
                        g.DrawString("No records match the selected filters.", FSub, muted, new RectangleF(ML, y + 20, tableW, 20), center);
                        y += 50;
                    }

                    for (int r = range[0]; r < range[1]; r++)
                    {
                        bool isTotal = Totals != null && r == rows.Count - 1;
                        float h = _rowH[r];
                        if (isTotal) { using (var fill = new SolidBrush(HeadFill)) g.FillRectangle(fill, ML, y, tableW, h); }
                        else if (r % 2 == 1) { using (var fill = new SolidBrush(Zebra)) g.FillRectangle(fill, ML, y, tableW, h); }

                        x = ML;
                        for (int c = 0; c < Columns.Count; c++)
                        {
                            string t = c < rows[r].Length ? rows[r][c] ?? "" : "";
                            var sf = Columns[c].Align == Align.Right ? right : Columns[c].Align == Align.Center ? center : left;
                            g.DrawString(t, isTotal ? FBodyB : FBody, ink, new RectangleF(x + PadX, y + PadY, _colW[c] - 2 * PadX, h - 2 * PadY), sf);
                            x += _colW[c];
                        }
                        y += h;
                        g.DrawLine(linePen, ML, y, ML + tableW, y);
                    }
                    yEnd = y;
                }

                // ---- signature lines on the last page ----
                if (last && Signatures)
                {
                    float sy = Math.Min(PageH - MB - FooterH - 50, (signaturePageOnly ? _otherTop : yEnd) + 60);
                    float w = Math.Min(220, (tableW - 40) / 2);
                    g.DrawLine(linePen, ML, sy, ML + w, sy);
                    g.DrawString("Prepared by: " + PreparedBy, FSmall, muted, ML, sy + 4);
                    g.DrawLine(linePen, ML + tableW - w, sy, ML + tableW, sy);
                    g.DrawString("Checked by", FSmall, muted, ML + tableW - w, sy + 4);
                }

                // ---- footer ----
                float fy = PageH - MB - FooterH + 10;
                g.DrawLine(linePen, ML, fy, ML + tableW, fy);
                g.DrawString(Org + "  \u00B7  " + Title, FSmall, muted, new RectangleF(ML, fy + 5, tableW - 120, 14), left);
                g.DrawString("Page " + (page + 1) + " of " + PageCount, FSmall, muted, new RectangleF(ML + tableW - 120, fy + 5, 120, 14), right);
            }
        }

        private static GraphicsPath RoundRect(RectangleF r, float radius)
        {
            float d = radius * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    // ------------------------------------------------------------------------------------------
    //  The scrolling page preview: white pages on a gray desk, drawn with the same code as the printer.
    // ------------------------------------------------------------------------------------------
    public class ReportPreview : Panel
    {
        private const float Px = 0.96f;     // screen pixels per 1/100 inch at 100 %
        private const int Gap = 24;

        private ReportDoc _doc;
        private double _zoom;               // 0 = fit the page to the width
        private int _current;
        private bool _inRecalc;

        public event EventHandler PageChanged;

        public ReportPreview()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            AutoScroll = true;
            BackColor = Color.FromArgb(70, 68, 64);
            SetStyle(ControlStyles.Selectable, true);
            TabStop = true;
            MouseEnter += (s, e) => Focus();       // so the mouse wheel scrolls it
        }

        public int CurrentPage { get { return _current; } }
        public int PageCount { get { return _doc == null ? 0 : _doc.PageCount; } }

        // 0 = fit width, otherwise 0.75 = 75 %, 1 = 100 % ...
        public double Zoom { get { return _zoom; } set { _zoom = value; Recalc(); } }

        public void SetDocument(ReportDoc doc)
        {
            _doc = doc;
            _current = 0;
            AutoScrollPosition = new Point(0, 0);
            Recalc();
            RaisePageChanged();
        }

        private float Scale()
        {
            if (_doc == null) return Px;
            if (_zoom <= 0)
            {
                float avail = Math.Max(150, ClientSize.Width - 2 * Gap);
                return avail / _doc.PageW;
            }
            return (float)_zoom * Px;
        }
        private void Recalc()
        {
            if (_inRecalc) return;
            _inRecalc = true;
            try
            {
                if (_doc == null) { AutoScrollMinSize = Size.Empty; }
                else
                {
                    float s = Scale();
                    int pw = (int)(_doc.PageW * s), ph = (int)(_doc.PageH * s);
                    AutoScrollMinSize = new Size(pw + 2 * Gap, Gap + _doc.PageCount * (ph + Gap));
                }
                Invalidate();
            }
            finally { _inRecalc = false; }
        }

        protected override void OnClientSizeChanged(EventArgs e)
        {
            base.OnClientSizeChanged(e);
            if (_zoom <= 0) Recalc();
        }

        public void GoToPage(int index)
        {
            if (_doc == null) return;
            index = Math.Max(0, Math.Min(_doc.PageCount - 1, index));
            int ph = (int)(_doc.PageH * Scale());
            AutoScrollPosition = new Point(Math.Abs(AutoScrollPosition.X), Gap / 2 + index * (ph + Gap));
            Invalidate();
        }

        private void RaisePageChanged()
        {
            var h = PageChanged;
            if (h != null) h(this, EventArgs.Empty);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            if (_doc == null)
            {
                TextRenderer.DrawText(g, "Choose the filters to see the report here.", Font, ClientRectangle, Color.Silver,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            float s = Scale();
            int pw = (int)(_doc.PageW * s), ph = (int)(_doc.PageH * s);
            Point off = AutoScrollPosition;
            int x0 = Math.Max(Gap, (ClientSize.Width - pw) / 2) + off.X;

            for (int i = 0; i < _doc.PageCount; i++)
            {
                int top = Gap + i * (ph + Gap) + off.Y;
                if (top > ClientSize.Height || top + ph < 0) continue;       // not on screen

                using (var shadow = new SolidBrush(Color.FromArgb(80, 0, 0, 0)))
                    g.FillRectangle(shadow, x0 + 4, top + 4, pw, ph);
                g.FillRectangle(Brushes.White, x0, top, pw, ph);

                var state = g.Save();
                g.TranslateTransform(x0, top);
                g.ScaleTransform(s, s);
                g.SetClip(new RectangleF(0, 0, _doc.PageW, _doc.PageH));
                _doc.DrawPage(g, i);
                g.Restore(state);
            }

            // which page is in the middle of the screen?
            int mid = -off.Y + ClientSize.Height / 3 - Gap;
            int cur = Math.Max(0, Math.Min(_doc.PageCount - 1, mid / Math.Max(1, ph + Gap)));
            if (cur != _current)
            {
                _current = cur;
                if (IsHandleCreated) BeginInvoke(new Action(RaisePageChanged));
            }
        }
    }
}
