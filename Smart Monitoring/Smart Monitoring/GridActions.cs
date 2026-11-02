// GridActions.cs - adds an "Actions" column with a pencil (update) and a trash (delete) button
// on every row of ANY DataGridView, like the picture.
//
// Use:   GridActions.Attach(myGrid, EditRow, DeleteRow);
//        void EditRow(DataGridViewRow row)   { ... open the update form ... }
//        void DeleteRow(DataGridViewRow row) { ... ask Yes/No, then delete ... }
//
// Pass null for onEdit (or onDelete) to show only one button.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Smart_Monitoring
{
    public static class GridActions
    {
        public const string ColumnName = "Actions";
        private const int BtnW = 32, BtnH = 32, Gap = 8, Pad = 10;

        private class State { public int HotRow = -1, HotBtn = -1; }

        public static void Attach(DataGridView g, Action<DataGridViewRow> onEdit, Action<DataGridViewRow> onDelete)
        {
            var st = new State();
            bool hasEdit = onEdit != null, hasDel = onDelete != null;

            g.RowTemplate.Height = Math.Max(g.RowTemplate.Height, 42);   // room for the buttons

            g.CellPainting += (s, e) => PaintCell(g, e, hasEdit, hasDel, st);

            g.CellMouseMove += (s, e) =>
            {
                if (e.RowIndex < 0 || !IsActionsColumn(g, e.ColumnIndex)) { ClearHot(g, st); return; }
                int hit = Hit(e.Location, g.Rows[e.RowIndex].Height, hasEdit, hasDel);
                if (hit != st.HotBtn || e.RowIndex != st.HotRow)
                {
                    int oldRow = st.HotRow;
                    st.HotRow = e.RowIndex; st.HotBtn = hit;
                    if (oldRow >= 0 && oldRow < g.RowCount) g.InvalidateCell(e.ColumnIndex, oldRow);
                    g.InvalidateCell(e.ColumnIndex, e.RowIndex);
                }
                g.Cursor = hit >= 0 ? Cursors.Hand : Cursors.Default;
            };

            g.CellMouseLeave += (s, e) => ClearHot(g, st);

            g.CellMouseClick += (s, e) =>
            {
                if (e.Button != MouseButtons.Left || e.RowIndex < 0 || !IsActionsColumn(g, e.ColumnIndex)) return;
                int hit = Hit(e.Location, g.Rows[e.RowIndex].Height, hasEdit, hasDel);
                if (hit < 0) return;
                var row = g.Rows[e.RowIndex];
                Action<DataGridViewRow> act = hit == 0 ? onEdit : onDelete;
                g.BeginInvoke(new Action(() => act(row)));   // run after the click finishes
            };

            // re-binding the data can remove the column, so make sure it is always there
            g.DataBindingComplete += (s, e) => EnsureColumn(g, hasEdit, hasDel);
            EnsureColumn(g, hasEdit, hasDel);
        }

        private static void EnsureColumn(DataGridView g, bool hasEdit, bool hasDel)
        {
            if (g.Columns.Contains(ColumnName))
            {
                // data was loaded after the column was added: it must be the LAST column, so add it again at the end
                if (g.Columns[g.Columns.Count - 1].Name == ColumnName) return;
                g.Columns.Remove(ColumnName);
            }
            int buttons = (hasEdit ? 1 : 0) + (hasDel ? 1 : 0);
            int width = Pad * 2 + BtnW * buttons + Gap * Math.Max(0, buttons - 1);
            var col = new DataGridViewTextBoxColumn
            {
                Name = ColumnName,
                HeaderText = "Actions",
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Resizable = DataGridViewTriState.False,
                MinimumWidth = width,
                Width = width
            };
            g.Columns.Add(col);
        }

        private static bool IsActionsColumn(DataGridView g, int index)
        {
            return index >= 0 && index < g.Columns.Count && g.Columns[index].Name == ColumnName;
        }

        private static void ClearHot(DataGridView g, State st)
        {
            if (st.HotRow < 0) { g.Cursor = Cursors.Default; return; }
            int oldRow = st.HotRow;
            st.HotRow = -1; st.HotBtn = -1;
            g.Cursor = Cursors.Default;
            if (g.Columns.Contains(ColumnName) && oldRow < g.RowCount)
                g.InvalidateCell(g.Columns[ColumnName].Index, oldRow);
        }

        // which button is under the mouse? 0 = pencil, 1 = trash, -1 = none  (p is relative to the cell)
        private static int Hit(Point p, int cellHeight, bool hasEdit, bool hasDel)
        {
            int y = (cellHeight - BtnH) / 2, x = Pad;
            var kinds = new List<int>();
            if (hasEdit) kinds.Add(0);
            if (hasDel) kinds.Add(1);
            foreach (int k in kinds)
            {
                if (new Rectangle(x, y, BtnW, BtnH).Contains(p)) return k;
                x += BtnW + Gap;
            }
            return -1;
        }

        private static void PaintCell(DataGridView g, DataGridViewCellPaintingEventArgs e, bool hasEdit, bool hasDel, State st)
        {
            if (e.RowIndex < 0 || !IsActionsColumn(g, e.ColumnIndex)) return;

            e.PaintBackground(e.ClipBounds, true);
            var gr = e.Graphics;
            gr.SmoothingMode = SmoothingMode.AntiAlias;

            int y = e.CellBounds.Y + (e.CellBounds.Height - BtnH) / 2, x = e.CellBounds.X + Pad;
            bool hotRow = st.HotRow == e.RowIndex;
            if (hasEdit)
            {
                DrawButton(gr, new Rectangle(x, y, BtnW, BtnH), false, hotRow && st.HotBtn == 0);
                x += BtnW + Gap;
            }
            if (hasDel)
                DrawButton(gr, new Rectangle(x, y, BtnW, BtnH), true, hotRow && st.HotBtn == 1);

            e.Handled = true;
        }

        private static void DrawButton(Graphics gr, Rectangle r, bool isDelete, bool hot)
        {
            Color fill = Color.FromArgb(108, 117, 125);                       // slate gray, like the picture
            if (hot) fill = isDelete ? Color.FromArgb(214, 78, 78) : Color.FromArgb(80, 90, 102);

            using (var path = Theme.RoundRect(new RectangleF(r.X, r.Y, r.Width - 1, r.Height - 1), 6))
            using (var b = new SolidBrush(fill))
                gr.FillPath(b, path);

            float cx = r.X + r.Width / 2f, cy = r.Y + r.Height / 2f;
            using (var white = new SolidBrush(Color.White))
            {
                if (!isDelete)
                {
                    // pencil: a rotated body with a tip and an end cap
                    var saved = gr.Save();
                    gr.TranslateTransform(cx, cy);
                    gr.RotateTransform(45);
                    gr.FillRectangle(white, -2.6f, -8.2f, 5.2f, 3f);
                    gr.FillRectangle(white, -2.6f, -4.4f, 5.2f, 9.6f);
                    gr.FillPolygon(white, new[] { new PointF(-2.6f, 5.8f), new PointF(2.6f, 5.8f), new PointF(0f, 9.8f) });
                    gr.Restore(saved);
                }
                else
                {
                    // trash can: handle, lid, body with two lines
                    gr.FillRectangle(white, cx - 2.5f, cy - 9f, 5f, 2.4f);
                    gr.FillRectangle(white, cx - 7f, cy - 6.6f, 14f, 2.2f);
                    gr.FillPolygon(white, new[]
                    {
                        new PointF(cx - 5.5f, cy - 3.4f), new PointF(cx + 5.5f, cy - 3.4f),
                        new PointF(cx + 4.5f, cy + 8.2f), new PointF(cx - 4.5f, cy + 8.2f)
                    });
                    using (var pen = new Pen(fill, 1.4f))
                    {
                        gr.DrawLine(pen, cx - 1.7f, cy - 0.6f, cx - 1.7f, cy + 5.6f);
                        gr.DrawLine(pen, cx + 1.7f, cy - 0.6f, cx + 1.7f, cy + 5.6f);
                    }
                }
            }
        }
    }
}
