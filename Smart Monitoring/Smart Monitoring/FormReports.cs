// FormReports.cs - the Reports screen: choose a report, filter the data, preview the printed page, then
// print it, save it as a PDF, or export it to Excel (CSV).
//
// Built entirely in code. Needs: Theme.cs, ReportDoc.cs, Database.cs (ConnectDB) and the tables made by
// rooms_setup.sql. Show it in your panel with:   LoadChildForm(new FormReports());

using System;

using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Smart_Monitoring
{
    public class FormReports : Form
    {
        private Panel _sidebar;
        private Button _btnToggleFilters;
        private bool _filtersVisible = true;
        // the name of your batch table (change it here if yours is called something else)
        private const string BT = "chbatch";
        private int _userId;
        private static readonly string[] ReportNames =
        {
            "Batch summary", "Feeding records", "Daily monitoring", "Mortality", "Health and vaccines",
            "Arduino sensor readings (hourly average)"
        };
        private static readonly string[] Periods =
        {
            "Today", "Yesterday", "Last 7 days", "Last 30 days", "This month", "Last month", "This year", "All time", "Custom range"
        };
        private static readonly string[] PaperNames = { "A4", "Letter", "Long (8.5 x 13)", "Legal" };
        private static readonly int[][] PaperSizes = { new[] { 827, 1169 }, new[] { 850, 1100 }, new[] { 850, 1300 }, new[] { 850, 1400 } };

        // ---- controls ----
        private readonly Label _title = new Label(), _sub = new Label();
        private Panel _filterCard;
        private readonly ComboBox _cboReport = new ComboBox(), _cboPeriod = new ComboBox(), _cboRoom = new ComboBox(),
                                  _cboBatch = new ComboBox(), _cboStatus = new ComboBox(), _cboUser = new ComboBox(),
                                  _cboPaper = new ComboBox(), _cboOrient = new ComboBox(), _cboZoom = new ComboBox();
        private readonly DateTimePicker _dtpFrom = new DateTimePicker(), _dtpTo = new DateTimePicker();
        private readonly TextBox _txtSearch = new TextBox();
        private readonly PillButton _btnGenerate = new PillButton(), _btnReset = new PillButton(),
                                    _btnPrint = new PillButton(), _btnPdf = new PillButton(), _btnCsv = new PillButton(),
                                    _btnPrev = new PillButton(), _btnNext = new PillButton();
        private readonly Label _lblCount = new Label(), _lblPage = new Label();
        private readonly ReportPreview _preview = new ReportPreview();
        private readonly System.Windows.Forms.Timer _debounce = new System.Windows.Forms.Timer { Interval = 400 };

        private ReportDoc _doc;
        private bool _loading = true;

        private class Filters
        {
            public DateTime From, To;
            public int Room, Batch, User;
            public string Status = "", Search = "";
            public string Period, RoomName, BatchName, UserName;
        }

        private class Item
        {
            public string Label; public Control Control; public int Span;
            public Item(string label, Control control, int span = 1) { Label = label; Control = control; Span = span; }
        }

        public FormReports(int userId)
        {
            _userId = userId;
            Text = "Reports";
            Font = new Font("Segoe UI", 10f);
            BackColor = Theme.Page;
            ForeColor = Theme.Text;
            ClientSize = new Size(1180, 760);

            BuildUi();
            Theme.Apply(this);

            _debounce.Tick += (s, e) => { _debounce.Stop(); Generate(); };
            Load += (s, e) => StartUp();
            Disposed += (s, e) => { try { _debounce.Stop(); _debounce.Dispose(); } catch { } };
        }

        // =====================================================================
        //  The layout
        // =====================================================================
        private void BuildUi()
        {
            var head = new Panel { Dock = DockStyle.Top, Height = 86, Padding = new Padding(24, 18, 24, 0), BackColor = Theme.Page };
            _title.Text = "Reports";
            _title.Font = new Font("Segoe UI", 20f, FontStyle.Bold);
            _title.AutoSize = true;
            _title.Location = new Point(24, 14);
            _sub.Text = "Choose a report, filter the data, check the page preview, then print it or save it.";
            _sub.Font = new Font("Segoe UI", 11f);
            _sub.ForeColor = Theme.Muted;
            _sub.AutoSize = true;
            _sub.Location = new Point(26, 56);
            head.Controls.Add(_title);
            head.Controls.Add(_sub);

            // ---- the filters ----
            _cboReport.Items.AddRange(ReportNames);
            _cboPeriod.Items.AddRange(Periods);
            _cboStatus.Items.AddRange(new object[] { "All", "Active", "Closed" });
            _cboPaper.Items.AddRange(PaperNames);
            _cboOrient.Items.AddRange(new object[] { "Automatic", "Portrait", "Landscape" });
            foreach (var cb in new[] { _cboReport, _cboPeriod, _cboRoom, _cboBatch, _cboStatus, _cboUser, _cboPaper, _cboOrient })
                cb.DropDownStyle = ComboBoxStyle.DropDownList;
            _dtpFrom.Format = _dtpTo.Format = DateTimePickerFormat.Short;

            _btnGenerate.Text = "Generate"; _btnGenerate.Kind = PillKind.Primary; _btnGenerate.Height = 40;
            _btnGenerate.Anchor = AnchorStyles.Left | AnchorStyles.Right; _btnGenerate.Margin = new Padding(0, 6, 14, 0);
            _btnGenerate.Click += (s, e) => { _debounce.Stop(); Generate(); };
            _btnReset.Text = "Reset filters"; _btnReset.Height = 40;
            _btnReset.Anchor = AnchorStyles.Left | AnchorStyles.Right; _btnReset.Margin = new Padding(0, 6, 14, 0);
            _btnReset.Click += (s, e) => ResetFilters();

            _filterCard = FilterCard(new[]
            {
                new Item("Report", _cboReport), new Item("Period", _cboPeriod), new Item("From", _dtpFrom), new Item("To", _dtpTo),
                new Item("Room", _cboRoom), new Item("Batch", _cboBatch), new Item("Batch status", _cboStatus), new Item("Recorded by", _cboUser),
                new Item("Search  (remarks, names, breed, supplier...)", _txtSearch, 2), new Item("Paper", _cboPaper), new Item("Orientation", _cboOrient)
            });

            // ---- report preview toolbar ----
            var bar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Theme.Page,
                Padding = new Padding(24, 8, 24, 4)
            };

            var leftFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                AutoSize = true,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Theme.Page
            };

            _lblCount.AutoSize = true;
            _lblCount.Margin = new Padding(0, 9, 24, 0);
            _lblCount.ForeColor = Theme.Muted;
            _lblCount.Text = "0 records";

            _btnPrev.Text = "\u2039";
            _btnPrev.Size = new Size(40, 36);
            _btnPrev.Margin = new Padding(0, 0, 6, 0);

            _btnNext.Text = "\u203A";
            _btnNext.Size = new Size(40, 36);
            _btnNext.Margin = new Padding(6, 0, 12, 0);

            _lblPage.AutoSize = false;
            _lblPage.Size = new Size(110, 36);
            _lblPage.TextAlign = ContentAlignment.MiddleCenter;
            _lblPage.Text = "Page 0 of 0";

            _cboZoom.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboZoom.Width = 120;
            _cboZoom.Margin = new Padding(0, 4, 0, 0);
            _cboZoom.Items.AddRange(new object[] { "Fit width", "75 %", "100 %", "125 %", "150 %" });
            _cboZoom.SelectedIndex = 0;

            _btnPrev.Click += (s, e) => _preview.GoToPage(_preview.CurrentPage - 1);
            _btnNext.Click += (s, e) => _preview.GoToPage(_preview.CurrentPage + 1);

            _cboZoom.SelectedIndexChanged += (s, e) =>
            {
                _preview.Zoom = new double[] { 0, 0.75, 1, 1.25, 1.5 }[
                    Math.Max(0, _cboZoom.SelectedIndex)];
            };

            leftFlow.Controls.AddRange(new Control[]
            {
    _lblCount, _btnPrev, _lblPage, _btnNext, _cboZoom
            });

            var rightFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Theme.Page
            };

            _btnPrint.Text = "Print";
            _btnPrint.Kind = PillKind.Primary;
            _btnPrint.Size = new Size(110, 38);
            _btnPrint.Margin = new Padding(0, 0, 10, 0);

            _btnPdf.Text = "Save as PDF";
            _btnPdf.Size = new Size(130, 38);
            _btnPdf.Margin = new Padding(0, 0, 10, 0);

            _btnCsv.Text = "Export CSV";
            _btnCsv.Size = new Size(130, 38);

            _btnPrint.Click += (s, e) => PrintReport();
            _btnPdf.Click += (s, e) => SavePdf();
            _btnCsv.Click += (s, e) => ExportCsv();

            rightFlow.Controls.AddRange(new Control[]
            {
    _btnPrint, _btnPdf, _btnCsv
            });

            bar.Controls.Add(leftFlow);
            bar.Controls.Add(rightFlow);

            // ---- document preview ----
            _preview.Dock = DockStyle.Fill;
            _preview.PageChanged += (s, e) => UpdatePageLabel();

            // ---- right-side content area ----
            Panel mainArea = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Page
            };

            mainArea.Controls.Add(_preview);
            mainArea.Controls.Add(bar);

            // ---- left sidebar ----
            _sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 360,
                BackColor = Theme.Card,
                Padding = new Padding(8)
            };

            _btnToggleFilters = new Button
            {
                Text = "☰",
                Dock = DockStyle.Top,
                Height = 45,
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.Card,
                ForeColor = Theme.Text,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            _btnToggleFilters.FlatAppearance.BorderSize = 0;

            _filterCard.Dock = DockStyle.Fill;
            _filterCard.Visible = true;

            _btnToggleFilters.Click += (s, e) =>
            {
                _filtersVisible = !_filtersVisible;

                _filterCard.Visible = _filtersVisible;
                _sidebar.Width = _filtersVisible ? 360 : 48;

                _btnToggleFilters.Text = _filtersVisible
                    ? "☰"
                    : "☰";
            };

            _sidebar.Controls.Add(_filterCard);
            _sidebar.Controls.Add(_btnToggleFilters);

           

            // ---- add everything to the form ----
            Controls.Add(mainArea);
            Controls.Add(_sidebar);
            Controls.Add(head);

            // changing a filter updates the report by itself (after a short pause)
            foreach (var cb in new[] { _cboReport, _cboRoom, _cboBatch, _cboStatus, _cboUser, _cboPaper, _cboOrient })
                cb.SelectedIndexChanged += (s, e) => FilterChanged();
            _dtpFrom.ValueChanged += (s, e) => FilterChanged();
            _dtpTo.ValueChanged += (s, e) => FilterChanged();
            _txtSearch.TextChanged += (s, e) => FilterChanged();
            _cboPeriod.SelectedIndexChanged += (s, e) => { ApplyPeriod(); FilterChanged(); };
            _cboRoom.SelectedIndexChanged += (s, e) => { if (!_loading) LoadBatches(); };
            _cboReport.SelectedIndexChanged += (s, e) => UpdateEnabled();
        }

        private Panel FilterCard(Item[] items)
        {
            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 1,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Theme.Card,
                Padding = new Padding(8)
            };

            table.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            int row = 0;

            foreach (var it in items)
            {
                var lab = new Label
                {
                    Text = it.Label,
                    AutoSize = true,
                    ForeColor = Theme.Muted,
                    Margin = new Padding(0, 10, 0, 4),
                    Dock = DockStyle.Fill
                };

                it.Control.Dock = DockStyle.Fill;
                it.Control.Margin = new Padding(0, 0, 0, 8);
                it.Control.MinimumSize = new Size(0, 30);

                table.Controls.Add(lab, 0, row++);
                table.Controls.Add(it.Control, 0, row++);

                table.RowStyles.Add(
                    new RowStyle(SizeType.AutoSize));

                table.RowStyles.Add(
                    new RowStyle(SizeType.AutoSize));
            }

            // Generate and Reset buttons
            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                Margin = new Padding(0, 12, 0, 0),
                BackColor = Theme.Card
            };

            _btnGenerate.Width = 145;
            _btnGenerate.Height = 42;
            _btnGenerate.Margin = new Padding(0, 5, 8, 5);

            _btnReset.Width = 145;
            _btnReset.Height = 42;
            _btnReset.Margin = new Padding(0, 5, 0, 5);

            buttonPanel.Controls.Add(_btnGenerate);
            buttonPanel.Controls.Add(_btnReset);

            var content = new Panel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Theme.Card
            };

            content.Controls.Add(buttonPanel);
            content.Controls.Add(table);

            var holder = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(8),
                BackColor = Theme.Card
            };

            holder.Controls.Add(content);

            return holder;
        }
        private void StartUp()
        {
            _loading = true;
            try
            {
                _cboReport.SelectedIndex = 0;
                _cboPeriod.SelectedIndex = 3;               // Last 30 days
                _cboStatus.SelectedIndex = 0;
                _cboPaper.SelectedIndex = 0;
                _cboOrient.SelectedIndex = 0;
                FillCombo(_cboRoom, Query("SELECT room_id, room_name FROM rooms ORDER BY room_name"), "room_id", "room_name", "All rooms");
                FillCombo(_cboUser, Query("SELECT id, username FROM users ORDER BY username"), "id", "username", "All users");
                LoadBatches();
                ApplyPeriod();
                UpdateEnabled();
            }
            catch (Exception ex) { Warn("Database error: " + ex.Message); }
            _loading = false;
            Generate();
        }

        private static void FillCombo(ComboBox cb, DataTable source, string idCol, string textCol, string allText)
        {
            var dt = new DataTable();
            dt.Columns.Add("id", typeof(int));
            dt.Columns.Add("text", typeof(string));
            dt.Rows.Add(0, allText);
            foreach (DataRow r in source.Rows) dt.Rows.Add(Convert.ToInt32(r[idCol]), Convert.ToString(r[textCol]));
            cb.DisplayMember = "text";
            cb.ValueMember = "id";
            cb.DataSource = dt;
            cb.SelectedIndex = 0;
        }

        // the batches in the Batch list depend on the chosen room
        private void LoadBatches()
        {
            int room = SelectedId(_cboRoom);
            DataTable t = room > 0
                ? Query("SELECT b.batch_id, CONCAT('#', b.batch_id, '  ', b.breed, '  (', b.status, ')') AS label FROM " + BT + " b WHERE b.room_id = @r ORDER BY b.batch_id DESC", "@r", room)
                : Query("SELECT b.batch_id, CONCAT('#', b.batch_id, '  ', b.breed, '  -  ', IFNULL(r.room_name, '?'), '  (', b.status, ')') AS label FROM " + BT + " b LEFT JOIN rooms r ON r.room_id = b.room_id ORDER BY b.batch_id DESC");
            bool was = _loading;
            _loading = true;
            FillCombo(_cboBatch, t, "batch_id", "label", "All batches");
            _loading = was;
        }

        private static int SelectedId(ComboBox cb)
        {
            var row = cb.SelectedItem as DataRowView;
            return row == null ? 0 : Convert.ToInt32(row["id"]);
        }

        // the Period list sets the From / To dates; only "Custom range" lets you type them
        private void ApplyPeriod()
        {
            bool was = _loading;
            _loading = true;
            DateTime today = DateTime.Today, from = today, to = today;
            switch (_cboPeriod.SelectedIndex)
            {
                case 0: break;
                case 1: from = to = today.AddDays(-1); break;
                case 2: from = today.AddDays(-6); break;
                case 3: from = today.AddDays(-29); break;
                case 4: from = new DateTime(today.Year, today.Month, 1); break;
                case 5: from = new DateTime(today.Year, today.Month, 1).AddMonths(-1); to = from.AddMonths(1).AddDays(-1); break;
                case 6: from = new DateTime(today.Year, 1, 1); break;
                case 7: from = new DateTime(2000, 1, 1); break;
                default: from = _dtpFrom.Value.Date; to = _dtpTo.Value.Date; break;
            }
            if (_cboPeriod.SelectedIndex != 8) { _dtpFrom.Value = from; _dtpTo.Value = to; }
            _dtpFrom.Enabled = _dtpTo.Enabled = _cboPeriod.SelectedIndex == 8;
            _loading = was;
        }

        // some reports do not use every filter
        private void UpdateEnabled()
        {
            bool sensor = _cboReport.SelectedIndex == 5;
            _cboUser.Enabled = !sensor;
            _txtSearch.Enabled = !sensor;
        }

        private void ResetFilters()
        {
            _loading = true;
            _cboPeriod.SelectedIndex = 3;
            _cboRoom.SelectedIndex = 0;
            LoadBatches();
            _cboStatus.SelectedIndex = 0;
            _cboUser.SelectedIndex = 0;
            _txtSearch.Clear();
            _cboOrient.SelectedIndex = 0;
            ApplyPeriod();
            _loading = false;
            Generate();
        }

        private void FilterChanged()
        {
            if (_loading) return;
            _debounce.Stop();
            _debounce.Start();
        }

        // =====================================================================
        //  Database helpers  (uses your Database.ConnectDB())
        // =====================================================================
        private DataTable Query(string sql, params object[] kv)
        {
            using (var con = Database.ConnectDB())
            {
                if (con == null) throw new InvalidOperationException("Could not connect to the database. Is MySQL running in XAMPP?");
                if (con.State != ConnectionState.Open) con.Open();
                using (var cmd = new MySqlCommand(sql, con))
                {
                    for (int i = 0; i + 1 < kv.Length; i += 2) cmd.Parameters.AddWithValue((string)kv[i], kv[i + 1]);
                    var dt = new DataTable();
                    using (var da = new MySqlDataAdapter(cmd)) da.Fill(dt);
                    return dt;
                }
            }
        }

        private void Warn(string m) { MessageBox.Show(m, "Reports", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        private void Info(string m) { MessageBox.Show(m, "Reports", MessageBoxButtons.OK, MessageBoxIcon.Information); }

        // builds "WHERE ..." and its parameters from the filters
        private class Where
        {
            public readonly List<string> Conds = new List<string>();
            public readonly List<object> Args = new List<object>();
            public void Add(string cond, params object[] kv) { Conds.Add(cond); Args.AddRange(kv); }
            public string Sql { get { return Conds.Count == 0 ? "" : " WHERE " + string.Join(" AND ", Conds); } }
            public object[] Params { get { return Args.ToArray(); } }
        }

        private Where Common(Filters f, string dateCol, string roomCol, string batchCol, string statusCol, string userCol, params string[] searchCols)
        {
            var w = new Where();
            if (dateCol != null) w.Add(dateCol + " BETWEEN @from AND @to", "@from", f.From, "@to", f.To);
            if (f.Room > 0) w.Add(roomCol + " = @room", "@room", f.Room);
            if (f.Batch > 0) w.Add(batchCol + " = @batch", "@batch", f.Batch);
            if (f.Status.Length > 0) w.Add(statusCol + " = @status", "@status", f.Status);
            if (f.User > 0 && userCol != null) w.Add(userCol + " = @user", "@user", f.User);
            if (f.Search.Length > 0 && searchCols.Length > 0)
            {
                var parts = new List<string>();
                foreach (var c in searchCols) parts.Add(c + " LIKE @s");
                w.Add("(" + string.Join(" OR ", parts) + ")", "@s", "%" + f.Search + "%");
            }
            return w;
        }

        // =====================================================================
        //  Making the report
        // =====================================================================
        private Filters ReadFilters()
        {
            var f = new Filters();
            f.From = _dtpFrom.Value.Date;
            f.To = _dtpTo.Value.Date.AddDays(1).AddSeconds(-1);
            if (f.To < f.From) f.To = f.From.AddDays(1).AddSeconds(-1);
            f.Room = SelectedId(_cboRoom);
            f.Batch = SelectedId(_cboBatch);
            f.User = _cboUser.Enabled ? SelectedId(_cboUser) : 0;
            f.Status = _cboStatus.SelectedIndex > 0 ? _cboStatus.Text : "";
            f.Search = _txtSearch.Enabled ? _txtSearch.Text.Trim() : "";
            f.Period = _cboPeriod.Text;
            f.RoomName = _cboRoom.Text; f.BatchName = _cboBatch.Text; f.UserName = _cboUser.Enabled ? _cboUser.Text : "-";
            return f;
        }

        private void Generate()
        {
            try
            {
                var f = ReadFilters();
                ReportDoc doc;
                switch (_cboReport.SelectedIndex)
                {
                    case 1: doc = FeedingReport(f); break;
                    case 2: doc = MonitoringReport(f); break;
                    case 3: doc = MortalityReport(f); break;
                    case 4: doc = HealthReport(f); break;
                    case 5: doc = SensorReport(f); break;
                    default: doc = BatchReport(f); break;
                }

                // filters shown on the printed page
                doc.FilterLines.Add("Period: " + f.From.ToString("yyyy-MM-dd") + " to " + f.To.ToString("yyyy-MM-dd") +
                                    (f.Period != "Custom range" ? "   (" + f.Period + ")" : ""));
                doc.FilterLines.Add("Room: " + f.RoomName + "     Batch: " + f.BatchName + "     Batch status: " + (f.Status.Length == 0 ? "All" : f.Status) +
                                    "     Recorded by: " + f.UserName);
                if (f.Search.Length > 0) doc.FilterLines.Add("Search: \"" + f.Search + "\"");

                doc.PreparedBy = string.IsNullOrEmpty(Session.Username) ? "-" : Session.Username;
                doc.Generated = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

                // paper and direction
                int p = Math.Max(0, _cboPaper.SelectedIndex);
                doc.PaperName = PaperNames[p];
                doc.PaperW = PaperSizes[p][0]; doc.PaperH = PaperSizes[p][1];
                doc.Landscape = _cboOrient.SelectedIndex == 2 || (_cboOrient.SelectedIndex <= 0 && doc.Columns.Count >= 8);

                doc.Layout();
                _doc = doc;
                _preview.SetDocument(doc);
                _lblCount.Text = doc.Rows.Count + (doc.Rows.Count == 1 ? " record" : " records");
                UpdatePageLabel();
                _btnPrint.Enabled = _btnPdf.Enabled = _btnCsv.Enabled = true;
            }
            catch (Exception ex)
            {
                Warn("Could not make the report: " + ex.Message);
            }
        }

        private void UpdatePageLabel()
        {
            int n = _preview.PageCount;
            _lblPage.Text = n == 0 ? "Page 0 of 0" : "Page " + (_preview.CurrentPage + 1) + " of " + n;
        }

        // ---------- helpers for turning database values into text ----------
        private static string Txt(object v) { return v == null || v == DBNull.Value ? "" : Convert.ToString(v); }
        private static double Num(object v) { return v == null || v == DBNull.Value ? 0 : Convert.ToDouble(v, CultureInfo.InvariantCulture); }
        private static string Date(object v) { return v == null || v == DBNull.Value ? "-" : Convert.ToDateTime(v).ToString("yyyy-MM-dd"); }
        private static string DateTimeText(object v) { return v == null || v == DBNull.Value ? "-" : Convert.ToDateTime(v).ToString("yyyy-MM-dd HH:mm"); }
        private static string N(double v, string fmt = "0.##") { return v.ToString(fmt, CultureInfo.InvariantCulture); }
        private static string Or(string s) { return s.Length == 0 ? "-" : s; }

        private ReportDoc New(string title)
        {
            var d = new ReportDoc { Title = title };
            return d;
        }

        // ---------- 1. Batch summary ----------
        private ReportDoc BatchReport(Filters f)
        {
            // batches that were running at some time in the period
            var w = new Where();
            w.Add("b.date_arrival <= @to AND (b.date_closed IS NULL OR b.date_closed >= @from)", "@from", f.From, "@to", f.To);
            if (f.Room > 0) w.Add("b.room_id = @room", "@room", f.Room);
            if (f.Batch > 0) w.Add("b.batch_id = @batch", "@batch", f.Batch);
            if (f.Status.Length > 0) w.Add("b.status = @status", "@status", f.Status);
            if (f.User > 0) w.Add("b.care_id = @user", "@user", f.User);
            if (f.Search.Length > 0) w.Add("(b.breed LIKE @s OR b.supplier LIKE @s OR r.room_name LIKE @s)", "@s", "%" + f.Search + "%");

            var dt = Query(
                "SELECT b.batch_id, IFNULL(r.room_name, '-') AS room, b.breed, b.supplier, b.date_arrival, b.date_closed, b.status, b.`count` AS chicks, " +
                " IFNULL((SELECT SUM(m.dead_count) FROM mortality_records m WHERE m.batch_id = b.batch_id), 0) AS dead, " +
                " IFNULL((SELECT SUM(x.quantity_kg) FROM feeding_records x WHERE x.batch_id = b.batch_id), 0) AS feed " +
                "FROM " + BT + " b LEFT JOIN rooms r ON r.room_id = b.room_id" + w.Sql + " ORDER BY b.batch_id", w.Params);

            var d = New("Batch summary");
            d.Columns.AddRange(new[]
            {
                new ReportColumn("Batch", 0.6f), new ReportColumn("Room", 1.1f), new ReportColumn("Breed", 1.1f), new ReportColumn("Supplier", 1.3f),
                new ReportColumn("Arrived", 1f), new ReportColumn("Closed", 1f), new ReportColumn("Status", 0.8f),
                new ReportColumn("Chicks", 0.8f, Align.Right), new ReportColumn("Dead", 0.7f, Align.Right), new ReportColumn("Alive", 0.8f, Align.Right),
                new ReportColumn("Mortality %", 1f, Align.Right), new ReportColumn("Feed (kg)", 0.9f, Align.Right)
            });
            double chicks = 0, dead = 0, feed = 0;
            foreach (DataRow r in dt.Rows)
            {
                double c = Num(r["chicks"]), x = Num(r["dead"]), kg = Num(r["feed"]);
                chicks += c; dead += x; feed += kg;
                d.Rows.Add(new[]
                {
                    "#" + Txt(r["batch_id"]), Txt(r["room"]), Txt(r["breed"]), Or(Txt(r["supplier"])), Date(r["date_arrival"]), Date(r["date_closed"]), Txt(r["status"]),
                    N(c, "0"), N(x, "0"), N(c - x, "0"), c > 0 ? N(x / c * 100) : "-", N(kg)
                });
            }
            double rate = chicks > 0 ? dead / chicks * 100 : 0;
            if (dt.Rows.Count > 0)
                d.Totals = new[] { "Total", "", "", "", "", "", "", N(chicks, "0"), N(dead, "0"), N(chicks - dead, "0"), chicks > 0 ? N(rate) : "-", N(feed) };
            d.Summary.Add(new KeyValuePair<string, string>("Batches", dt.Rows.Count.ToString()));
            d.Summary.Add(new KeyValuePair<string, string>("Chicks started", N(chicks, "0")));
            d.Summary.Add(new KeyValuePair<string, string>("Total dead", N(dead, "0")));
            d.Summary.Add(new KeyValuePair<string, string>("Chicks alive", N(chicks - dead, "0")));
            d.Summary.Add(new KeyValuePair<string, string>("Mortality rate", chicks > 0 ? N(rate) + " %" : "-"));
            d.Summary.Add(new KeyValuePair<string, string>("Feed given", N(feed) + " kg"));
            d.FilterLines.Add("Totals are for the whole life of each batch.");
            return d;
        }

        // ---------- 2. Feeding ----------
        private ReportDoc FeedingReport(Filters f)
        {
            var w = Common(f, "x.feeding_datetime", "b.room_id", "b.batch_id", "b.status", "x.user_id", "x.remarks", "x.feed_type", "b.breed", "r.room_name");
            var dt = Query(
                "SELECT x.feeding_datetime, IFNULL(r.room_name, '-') AS room, CONCAT('#', b.batch_id, ' ', b.breed) AS batch, x.feed_type, x.quantity_kg, x.water_refilled, x.remarks, IFNULL(u.username, '-') AS by_user " +
                "FROM feeding_records x JOIN " + BT + " b ON b.batch_id = x.batch_id LEFT JOIN rooms r ON r.room_id = b.room_id LEFT JOIN users u ON u.id = x.user_id" +
                w.Sql + " ORDER BY x.feeding_datetime", w.Params);

            var d = New("Feeding records");
            d.Columns.AddRange(new[]
            {
                new ReportColumn("Date / time", 1.3f), new ReportColumn("Room", 1f), new ReportColumn("Batch", 1.2f), new ReportColumn("Feed type", 1f),
                new ReportColumn("Quantity (kg)", 1f, Align.Right), new ReportColumn("Water refilled", 1f, Align.Center),
                new ReportColumn("Remarks", 2.2f), new ReportColumn("Recorded by", 1.1f)
            });
            double total = 0;
            foreach (DataRow r in dt.Rows)
            {
                double q = Num(r["quantity_kg"]); total += q;
                d.Rows.Add(new[] { DateTimeText(r["feeding_datetime"]), Txt(r["room"]), Txt(r["batch"]), Or(Txt(r["feed_type"])), N(q),
                                   Num(r["water_refilled"]) > 0 ? "Yes" : "No", Txt(r["remarks"]), Txt(r["by_user"]) });
            }
            if (dt.Rows.Count > 0) d.Totals = new[] { "Total", "", "", "", N(total), "", "", "" };
            d.Summary.Add(new KeyValuePair<string, string>("Records", dt.Rows.Count.ToString()));
            d.Summary.Add(new KeyValuePair<string, string>("Total feed", N(total) + " kg"));
            d.Summary.Add(new KeyValuePair<string, string>("Average per record", dt.Rows.Count > 0 ? N(total / dt.Rows.Count) + " kg" : "-"));
            return d;
        }

        // ---------- 3. Daily monitoring ----------
        private ReportDoc MonitoringReport(Filters f)
        {
            var w = Common(f, "x.record_date", "b.room_id", "b.batch_id", "b.status", "x.user_id", "x.behavior_notes", "b.breed", "r.room_name");
            var dt = Query(
                "SELECT x.record_date, IFNULL(r.room_name, '-') AS room, CONCAT('#', b.batch_id, ' ', b.breed) AS batch, x.temperature, x.humidity, x.avg_weight_g, x.behavior_notes, IFNULL(u.username, '-') AS by_user " +
                "FROM daily_monitoring x JOIN " + BT + " b ON b.batch_id = x.batch_id LEFT JOIN rooms r ON r.room_id = b.room_id LEFT JOIN users u ON u.id = x.user_id" +
                w.Sql + " ORDER BY x.record_date, r.room_name", w.Params);

            var d = New("Daily monitoring");
            d.Columns.AddRange(new[]
            {
                new ReportColumn("Date", 1f), new ReportColumn("Room", 1f), new ReportColumn("Batch", 1.2f),
                new ReportColumn("Temperature (\u00B0C)", 1.1f, Align.Right), new ReportColumn("Humidity (%)", 1f, Align.Right), new ReportColumn("Avg weight (g)", 1.1f, Align.Right),
                new ReportColumn("Behavior notes", 2.2f), new ReportColumn("Recorded by", 1.1f)
            });
            double st = 0, sh = 0, sw = 0; int nt = 0, nh = 0, nw = 0;
            foreach (DataRow r in dt.Rows)
            {
                if (r["temperature"] != DBNull.Value) { st += Num(r["temperature"]); nt++; }
                if (r["humidity"] != DBNull.Value) { sh += Num(r["humidity"]); nh++; }
                if (r["avg_weight_g"] != DBNull.Value) { sw += Num(r["avg_weight_g"]); nw++; }
                d.Rows.Add(new[] { Date(r["record_date"]), Txt(r["room"]), Txt(r["batch"]),
                                   r["temperature"] == DBNull.Value ? "-" : N(Num(r["temperature"]), "0.#"), r["humidity"] == DBNull.Value ? "-" : N(Num(r["humidity"]), "0.#"),
                                   r["avg_weight_g"] == DBNull.Value ? "-" : N(Num(r["avg_weight_g"]), "0.#"), Txt(r["behavior_notes"]), Txt(r["by_user"]) });
            }
            string at = nt > 0 ? N(st / nt, "0.#") : "-", ah = nh > 0 ? N(sh / nh, "0.#") : "-", aw = nw > 0 ? N(sw / nw, "0.#") : "-";
            if (dt.Rows.Count > 0) d.Totals = new[] { "Average", "", "", at, ah, aw, "", "" };
            d.Summary.Add(new KeyValuePair<string, string>("Records", dt.Rows.Count.ToString()));
            d.Summary.Add(new KeyValuePair<string, string>("Average temperature", at == "-" ? "-" : at + " \u00B0C"));
            d.Summary.Add(new KeyValuePair<string, string>("Average humidity", ah == "-" ? "-" : ah + " %"));
            d.Summary.Add(new KeyValuePair<string, string>("Average weight", aw == "-" ? "-" : aw + " g"));
            return d;
        }

        // ---------- 4. Mortality ----------
        private ReportDoc MortalityReport(Filters f)
        {
            var w = Common(f, "x.record_date", "b.room_id", "b.batch_id", "b.status", "x.user_id", "x.remarks", "x.cause", "b.breed", "r.room_name");
            var dt = Query(
                "SELECT x.record_date, IFNULL(r.room_name, '-') AS room, CONCAT('#', b.batch_id, ' ', b.breed) AS batch, x.dead_count, x.cause, x.remarks, IFNULL(u.username, '-') AS by_user " +
                "FROM mortality_records x JOIN " + BT + " b ON b.batch_id = x.batch_id LEFT JOIN rooms r ON r.room_id = b.room_id LEFT JOIN users u ON u.id = x.user_id" +
                w.Sql + " ORDER BY x.record_date, r.room_name", w.Params);

            var d = New("Mortality");
            d.Columns.AddRange(new[]
            {
                new ReportColumn("Date", 1f), new ReportColumn("Room", 1.1f), new ReportColumn("Batch", 1.3f), new ReportColumn("Dead chicks", 1f, Align.Right),
                new ReportColumn("Cause", 1.2f), new ReportColumn("Remarks", 2.4f), new ReportColumn("Recorded by", 1.1f)
            });
            double total = 0;
            var causes = new Dictionary<string, double>();
            foreach (DataRow r in dt.Rows)
            {
                double n = Num(r["dead_count"]); total += n;
                string cause = Or(Txt(r["cause"]));
                double have; causes.TryGetValue(cause, out have); causes[cause] = have + n;
                d.Rows.Add(new[] { Date(r["record_date"]), Txt(r["room"]), Txt(r["batch"]), N(n, "0"), cause, Txt(r["remarks"]), Txt(r["by_user"]) });
            }
            if (dt.Rows.Count > 0) d.Totals = new[] { "Total", "", "", N(total, "0"), "", "", "" };
            string top = "-"; double best = 0;
            foreach (var kv in causes) if (kv.Value > best) { best = kv.Value; top = kv.Key; }
            d.Summary.Add(new KeyValuePair<string, string>("Records", dt.Rows.Count.ToString()));
            d.Summary.Add(new KeyValuePair<string, string>("Total dead", N(total, "0")));
            d.Summary.Add(new KeyValuePair<string, string>("Most common cause", top));
            return d;
        }

        // ---------- 5. Health and vaccines ----------
        private ReportDoc HealthReport(Filters f)
        {
            var w = Common(f, "x.date_given", "b.room_id", "b.batch_id", "b.status", "x.user_id", "x.name", "x.remarks", "x.type", "b.breed", "r.room_name");
            var dt = Query(
                "SELECT x.date_given, IFNULL(r.room_name, '-') AS room, CONCAT('#', b.batch_id, ' ', b.breed) AS batch, x.`type`, x.`name`, x.dosage, x.remarks, IFNULL(u.username, '-') AS by_user " +
                "FROM health_records x JOIN " + BT + " b ON b.batch_id = x.batch_id LEFT JOIN rooms r ON r.room_id = b.room_id LEFT JOIN users u ON u.id = x.user_id" +
                w.Sql + " ORDER BY x.date_given, r.room_name", w.Params);

            var d = New("Health and vaccines");
            d.Columns.AddRange(new[]
            {
                new ReportColumn("Date given", 1f), new ReportColumn("Room", 1f), new ReportColumn("Batch", 1.2f), new ReportColumn("Type", 0.9f),
                new ReportColumn("Name", 1.5f), new ReportColumn("Dosage", 1f), new ReportColumn("Remarks", 2f), new ReportColumn("Recorded by", 1.1f)
            });
            var kinds = new Dictionary<string, int>();
            foreach (DataRow r in dt.Rows)
            {
                string kind = Or(Txt(r["type"]));
                int have; kinds.TryGetValue(kind, out have); kinds[kind] = have + 1;
                d.Rows.Add(new[] { Date(r["date_given"]), Txt(r["room"]), Txt(r["batch"]), kind, Txt(r["name"]), Or(Txt(r["dosage"])), Txt(r["remarks"]), Txt(r["by_user"]) });
            }
            d.Summary.Add(new KeyValuePair<string, string>("Records", dt.Rows.Count.ToString()));
            foreach (var kv in kinds) d.Summary.Add(new KeyValuePair<string, string>(kv.Key, kv.Value.ToString()));
            return d;
        }

        // ---------- 6. Arduino readings, averaged per hour ----------
        private ReportDoc SensorReport(Filters f)
        {
            var w = Common(f, "s.recorded_at", "s.room_id", "s.batch_id", "b.status", null);
            var dt = Query(
                "SELECT DATE_FORMAT(s.recorded_at, '%Y-%m-%d %H:00') AS hr, IFNULL(r.room_name, '-') AS room, " +
                " AVG(s.temperature) AS t_avg, MIN(s.temperature) AS t_min, MAX(s.temperature) AS t_max, AVG(s.humidity) AS h_avg, COUNT(*) AS n " +
                "FROM sensor_readings s LEFT JOIN rooms r ON r.room_id = s.room_id LEFT JOIN " + BT + " b ON b.batch_id = s.batch_id" +
                w.Sql + " GROUP BY hr, s.room_id, r.room_name ORDER BY hr, r.room_name", w.Params);

            var d = New("Arduino sensor readings (hourly average)");
            d.Columns.AddRange(new[]
            {
                new ReportColumn("Hour", 1.4f), new ReportColumn("Room", 1.3f), new ReportColumn("Avg temperature (\u00B0C)", 1.4f, Align.Right),
                new ReportColumn("Min (\u00B0C)", 1f, Align.Right), new ReportColumn("Max (\u00B0C)", 1f, Align.Right),
                new ReportColumn("Avg humidity (%)", 1.3f, Align.Right), new ReportColumn("Readings", 1f, Align.Right)
            });
            double st = 0, sh = 0, lo = double.MaxValue, hi = double.MinValue;
            foreach (DataRow r in dt.Rows)
            {
                st += Num(r["t_avg"]); sh += Num(r["h_avg"]);
                lo = Math.Min(lo, Num(r["t_min"])); hi = Math.Max(hi, Num(r["t_max"]));
                d.Rows.Add(new[] { Txt(r["hr"]), Txt(r["room"]), N(Num(r["t_avg"]), "0.0"), N(Num(r["t_min"]), "0.0"), N(Num(r["t_max"]), "0.0"), N(Num(r["h_avg"]), "0.0"), N(Num(r["n"]), "0") });
            }
            int n = dt.Rows.Count;
            d.Summary.Add(new KeyValuePair<string, string>("Hours listed", n.ToString()));
            d.Summary.Add(new KeyValuePair<string, string>("Average temperature", n > 0 ? N(st / n, "0.0") + " \u00B0C" : "-"));
            d.Summary.Add(new KeyValuePair<string, string>("Lowest", n > 0 ? N(lo, "0.0") + " \u00B0C" : "-"));
            d.Summary.Add(new KeyValuePair<string, string>("Highest", n > 0 ? N(hi, "0.0") + " \u00B0C" : "-"));
            d.Summary.Add(new KeyValuePair<string, string>("Average humidity", n > 0 ? N(sh / n, "0.0") + " %" : "-"));
            return d;
        }

        // =====================================================================
        //  Print, save as PDF, export to Excel
        // =====================================================================
        private PrintDocument MakePrintDocument()
        {
            var pd = new PrintDocument { DocumentName = _doc.Title };
            pd.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
            pd.DefaultPageSettings.PaperSize = new PaperSize(_doc.PaperName, (int)_doc.PaperW, (int)_doc.PaperH);
            pd.DefaultPageSettings.Landscape = _doc.Landscape;
            pd.PrinterSettings.MinimumPage = 1;
            pd.PrinterSettings.MaximumPage = _doc.PageCount;
            pd.PrinterSettings.FromPage = 1;
            pd.PrinterSettings.ToPage = _doc.PageCount;

            int next = 0, last = 0;
            pd.BeginPrint += (s, e) =>
            {
                next = 0; last = _doc.PageCount - 1;
                if (pd.PrinterSettings.PrintRange == PrintRange.SomePages)
                {
                    next = Math.Max(0, pd.PrinterSettings.FromPage - 1);
                    last = Math.Min(last, pd.PrinterSettings.ToPage - 1);
                }
            };
            pd.PrintPage += (s, e) =>
            {
                // the printer's origin is the edge of the printable area, so move it back to the paper's corner
                e.Graphics.TranslateTransform(-e.PageSettings.HardMarginX, -e.PageSettings.HardMarginY);
                _doc.DrawPage(e.Graphics, next);
                next++;
                e.HasMorePages = next <= last;
            };
            return pd;
        }

        private void PrintReport()
        {
            if (_doc == null) return;
            try
            {
                var pd = MakePrintDocument();
                using (var dlg = new PrintDialog { Document = pd, AllowSomePages = true })
                {
                    if (dlg.ShowDialog(this) == DialogResult.OK) pd.Print();
                }
            }
            catch (Exception ex) { Warn("Could not print: " + ex.Message); }
        }

        private void SavePdf()
        {
            if (_doc == null) return;
            using (var dlg = new SaveFileDialog
            {
                Filter = "PDF file (*.pdf)|*.pdf",
                FileName = _doc.Title.Replace(' ', '_') + "_" + DateTime.Now.ToString("yyyyMMdd") + ".pdf"
            })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    var pd = MakePrintDocument();
                    pd.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                    if (!pd.PrinterSettings.IsValid)
                    {
                        Warn("The \"Microsoft Print to PDF\" printer was not found on this computer.\r\nUse Print and choose a PDF printer instead.");
                        return;
                    }
                    pd.PrinterSettings.PrintToFile = true;
                    pd.PrinterSettings.PrintFileName = dlg.FileName;
                    pd.Print();
                    Info("Saved:\r\n" + dlg.FileName);
                }
                catch (Exception ex) { Warn("Could not save the PDF: " + ex.Message); }
            }
        }

        private void ExportCsv()
        {
            if (_doc == null) return;
            using (var dlg = new SaveFileDialog
            {
                Filter = "CSV file for Excel (*.csv)|*.csv",
                FileName = _doc.Title.Replace(' ', '_') + "_" + DateTime.Now.ToString("yyyyMMdd") + ".csv"
            })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    using (var w = new StreamWriter(dlg.FileName, false, new UTF8Encoding(true)))      // with a BOM so Excel reads the symbols
                    {
                        var heads = new List<string>();
                        foreach (var c in _doc.Columns) heads.Add(c.Header);
                        w.WriteLine(Csv(heads));
                        foreach (var r in _doc.Rows) w.WriteLine(Csv(r));
                        if (_doc.Totals != null) w.WriteLine(Csv(_doc.Totals));
                    }
                    Info("Saved:\r\n" + dlg.FileName);
                }
                catch (Exception ex) { Warn("Could not save the file: " + ex.Message); }
            }
        }

        private static string Csv(IEnumerable<string> cells)
        {
            var parts = new List<string>();
            foreach (var c in cells) parts.Add("\"" + (c ?? "").Replace("\"", "\"\"") + "\"");
            return string.Join(",", parts);
        }
    }
}
