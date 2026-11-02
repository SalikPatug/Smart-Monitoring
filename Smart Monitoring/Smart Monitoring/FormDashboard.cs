// FormDashboard.cs - "All rooms at a glance": summary cards and graphs on one page you scroll down.
//
// The whole screen is built in code (nothing to drag in the designer). Needs: Theme.cs, ChartCard.cs,
// Database.cs (ConnectDB) and the tables made by rooms_setup.sql.
// Show it in your panel with:   LoadChildForm(new FormDashboard());

using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Smart_Monitoring
{
    // a scrolling column that can take the keyboard focus, so the mouse wheel scrolls it
    public class ScrollFlow : FlowLayoutPanel
    {
        public ScrollFlow()
        {
            SetStyle(ControlStyles.Selectable, true);
            TabStop = true;
        }
    }

    public class FormDashboard : Form
    {
        // the name of your batch table (change it here if yours is called something else)
        private const string BT = "chbatch";

        private const int RefreshSeconds = 60;                 // the page updates itself
        private static readonly int[] RangeDays = { 7, 14, 30, 60, 90 };

        private readonly ScrollFlow _flow = new ScrollFlow();
        private readonly Panel _head = new Panel();
        private readonly Label _title = new Label(), _sub = new Label();
        private readonly ComboBox _cboRange = new ComboBox();
        private readonly PillButton _btnRefresh = new PillButton();
        private readonly FlowLayoutPanel _cards = new FlowLayoutPanel();
        private readonly System.Windows.Forms.Timer _timer = new System.Windows.Forms.Timer { Interval = RefreshSeconds * 1000 };

        private readonly StatCard _cRooms = new StatCard(), _cAlive = new StatCard(), _cDead = new StatCard(),
                                  _cFeed = new StatCard(), _cCams = new StatCard();
        private StatCard[] _cardList;

        private readonly ChartCard _chRate = new ChartCard(), _chLost = new ChartCard(), _chAlive = new ChartCard(),
                                   _chFeed = new ChartCard(), _chTemp = new ChartCard(), _chHum = new ChartCard();
        private ChartCard[] _charts;

        private bool _errorShown;

        public FormDashboard()
        {
            Text = "Dashboard";
            Font = new Font("Segoe UI", 10f);
            BackColor = Theme.Page;
            ForeColor = Theme.Text;
            ClientSize = new Size(1180, 760);

            BuildUi();
            Theme.Apply(this);

            Load += (s, e) => { FitWidths(); LoadAll(); };
            _timer.Tick += (s, e) => LoadAll();
            _timer.Start();
            Disposed += (s, e) => { try { _timer.Stop(); } catch { } };
        }

        // =====================================================================
        //  The layout
        // =====================================================================
        private void BuildUi()
        {
            _flow.Dock = DockStyle.Fill;
            _flow.FlowDirection = FlowDirection.TopDown;
            _flow.WrapContents = false;
            _flow.AutoScroll = false;                       // (this order hides the sideways scroll bar)
            _flow.HorizontalScroll.Enabled = false;
            _flow.HorizontalScroll.Visible = false;
            _flow.HorizontalScroll.Maximum = 0;
            _flow.AutoScroll = true;
            _flow.BackColor = Theme.Page;
            _flow.Padding = new Padding(24, 20, 24, 24);
            _flow.ClientSizeChanged += (s, e) => FitWidths();   // also fires when the scroll bar appears

            // title row: "Dashboard" + subtitle, and the range / refresh controls on the right
            _head.Height = 74;
            _head.Margin = new Padding(0, 0, 0, 12);
            _head.BackColor = Theme.Page;

            _title.Text = "Dashboard";
            _title.Font = new Font("Segoe UI", 20f, FontStyle.Bold);
            _title.AutoSize = true;
            _title.Location = new Point(0, 0);
            _title.ForeColor = Theme.Text;

            _sub.Text = "All rooms at a glance.";
            _sub.Font = new Font("Segoe UI", 11f);
            _sub.AutoSize = true;
            _sub.Location = new Point(2, 44);
            _sub.ForeColor = Theme.Muted;

            _btnRefresh.Text = "Refresh";
            _btnRefresh.Size = new Size(110, 38);
            _btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnRefresh.Click += (s, e) => LoadAll();

            _cboRange.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboRange.Width = 150;
            _cboRange.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            foreach (int d in RangeDays) _cboRange.Items.Add("Last " + d + " days");
            _cboRange.SelectedIndex = 2;                                  // 30 days
            _cboRange.SelectedIndexChanged += (s, e) => LoadAll();

            _head.Controls.Add(_title);
            _head.Controls.Add(_sub);
            _head.Controls.Add(_cboRange);
            _head.Controls.Add(_btnRefresh);
            _flow.Controls.Add(_head);

            // summary cards
            _cards.AutoSize = true;
            _cards.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _cards.WrapContents = true;
            _cards.Margin = new Padding(0, 0, 0, 8);
            _cards.BackColor = Theme.Page;
            _cRooms.Caption = "Rooms monitoring";
            _cAlive.Caption = "Chicks alive (all rooms)";
            _cDead.Caption = "Dead today";
            _cFeed.Caption = "Feed given today";
            _cCams.Caption = "Cameras active";
            _cardList = new[] { _cRooms, _cAlive, _cDead, _cFeed, _cCams };
            foreach (var c in _cardList) _cards.Controls.Add(c);
            _flow.Controls.Add(_cards);

            // graphs
            _charts = new[] { _chRate, _chLost, _chAlive, _chFeed, _chTemp, _chHum };

            _chRate.Kind = ChartKind.Bar;  _chRate.Suffix = "%";   _chRate.Format = "0.##";
            _chLost.Kind = ChartKind.Bar;  _chLost.Suffix = " chicks"; _chLost.Format = "0";
            _chAlive.Kind = ChartKind.Bar; _chAlive.Suffix = " chicks"; _chAlive.Format = "0";
            _chFeed.Kind = ChartKind.Bar;  _chFeed.Suffix = " kg"; _chFeed.Format = "0.##";
            _chTemp.Kind = ChartKind.Line; _chTemp.Suffix = "\u00B0C"; _chTemp.Format = "0.#"; _chTemp.ZeroBased = false;
            _chHum.Kind = ChartKind.Line;  _chHum.Suffix = "%";   _chHum.Format = "0.#"; _chHum.ZeroBased = false;
            _chRate.EmptyText = "No chicks died in this period";
            _chLost.EmptyText = "No chicks lost in this period";
            _chAlive.EmptyText = "No chicks in the rooms yet";
            _chFeed.EmptyText = "No feed recorded in this period";
            _chTemp.EmptyText = _chHum.EmptyText = "No Arduino readings in the last 24 hours";

            foreach (var ch in _charts)
            {
                ch.Height = 340;
                ch.Margin = new Padding(0, 0, 0, 16);
                _flow.Controls.Add(ch);
            }

            Controls.Add(_flow);

            // the mouse wheel scrolls the page from anywhere on it
            _flow.MouseEnter += (s, e) => _flow.Focus();
            foreach (var c in _cardList) c.MouseEnter += (s, e) => _flow.Focus();
            foreach (var ch in _charts) ch.MouseEnter += (s, e) => _flow.Focus();
            _head.MouseEnter += (s, e) => _flow.Focus();
        }

        // every block is as wide as the page (the cards share the first rows equally)
        private void FitWidths()
        {
            if (_cardList == null || _charts == null) return;     // the page is still being built
            if (_flow.ClientSize.Width <= 0) return;
            // keep room for the scroll bar, so the page never needs a sideways one
            int w = Math.Max(320, _flow.ClientSize.Width - _flow.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth);

            _head.Width = w;
            _btnRefresh.Location = new Point(w - _btnRefresh.Width, 2);
            _cboRange.Location = new Point(w - _btnRefresh.Width - 12 - _cboRange.Width, 6);

            _cards.MinimumSize = new Size(w, 0);               // an auto-sizing flow panel needs a fixed width to wrap
            _cards.MaximumSize = new Size(w, 0);
            _cards.Width = w;
            int gap = 14;
            int perRow = Math.Max(1, Math.Min(_cardList.Length, w / (200 + gap)));
            int cw = (w - 2) / perRow - gap;
            foreach (var c in _cardList) { c.Width = cw; c.Height = 96; c.Margin = new Padding(0, 0, gap, gap); }

            foreach (var ch in _charts) ch.Width = w;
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

        private static double Num(object v) { return (v == null || v == DBNull.Value) ? 0 : Convert.ToDouble(v, CultureInfo.InvariantCulture); }

        // =====================================================================
        //  Loading the data
        // =====================================================================
        private void LoadAll()
        {
            try
            {
                LoadCards();
                LoadCharts();
                _sub.Text = "All rooms at a glance.  Updated " + DateTime.Now.ToString("HH:mm:ss");
                _errorShown = false;
            }
            catch (Exception ex)
            {
                _sub.Text = "Could not load the data.";
                if (!_errorShown)      // show the message once, not every minute
                {
                    _errorShown = true;
                    MessageBox.Show("Database error: " + ex.Message, "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void LoadCards()
        {
            var t = Query(
                "SELECT " +
                " (SELECT COUNT(*) FROM rooms WHERE status = 'Active') AS rooms_total, " +
                " (SELECT COUNT(DISTINCT room_id) FROM " + BT + " WHERE status = 'Active') AS rooms_busy, " +
                " (SELECT IFNULL(SUM(`count`), 0) FROM " + BT + " WHERE status = 'Active') AS initial_count, " +
                " (SELECT IFNULL(SUM(m.dead_count), 0) FROM mortality_records m JOIN " + BT + " b ON b.batch_id = m.batch_id WHERE b.status = 'Active') AS dead_active, " +
                " (SELECT IFNULL(SUM(dead_count), 0) FROM mortality_records WHERE record_date = CURDATE()) AS dead_today, " +
                " (SELECT IFNULL(SUM(quantity_kg), 0) FROM feeding_records WHERE feeding_datetime >= CURDATE()) AS feed_today, " +
                " (SELECT COUNT(*) FROM cameras) AS cams_total, " +
                " (SELECT COUNT(*) FROM cameras WHERE status = 'Active') AS cams_active");
            var r = t.Rows[0];

            _cRooms.Value = (int)Num(r["rooms_busy"]) + "/" + (int)Num(r["rooms_total"]);
            _cAlive.Value = ((int)(Num(r["initial_count"]) - Num(r["dead_active"]))).ToString("N0", CultureInfo.InvariantCulture);
            double deadToday = Num(r["dead_today"]);
            _cDead.Value = ((int)deadToday).ToString();
            _cDead.ValueColor = deadToday > 0 ? Theme.Danger : Theme.Text;
            _cFeed.Value = Num(r["feed_today"]).ToString("0.##", CultureInfo.InvariantCulture) + " kg";
            _cCams.Value = (int)Num(r["cams_active"]) + "/" + (int)Num(r["cams_total"]);
        }

        private void LoadCharts()
        {
            int days = RangeDays[Math.Max(0, _cboRange.SelectedIndex)];
            DateTime start = DateTime.Today.AddDays(-(days - 1));

            var dayList = new List<DateTime>();
            var dayNames = new List<string>();
            for (int i = 0; i < days; i++)
            {
                DateTime d = start.AddDays(i);
                dayList.Add(d);
                dayNames.Add(d.ToString("d MMM", CultureInfo.InvariantCulture));
            }

            // 1) average daily mortality rate: chicks that died that day / chicks in the batches running that day
            var dead = Query("SELECT record_date AS d, SUM(dead_count) AS n FROM mortality_records WHERE record_date >= @from GROUP BY record_date", "@from", start);
            var deadByDay = new Dictionary<DateTime, double>();
            foreach (DataRow row in dead.Rows) deadByDay[Convert.ToDateTime(row["d"]).Date] = Num(row["n"]);

            var batches = Query("SELECT `count` AS c, date_arrival, date_closed FROM " + BT);
            var rate = new double?[days];
            for (int i = 0; i < days; i++)
            {
                double inRooms = 0;
                foreach (DataRow b in batches.Rows)
                {
                    DateTime arrived = Convert.ToDateTime(b["date_arrival"]).Date;
                    bool open = b["date_closed"] == DBNull.Value || Convert.ToDateTime(b["date_closed"]).Date >= dayList[i];
                    if (arrived <= dayList[i] && open) inRooms += Num(b["c"]);
                }
                double died;
                deadByDay.TryGetValue(dayList[i], out died);
                rate[i] = inRooms > 0 ? died / inRooms * 100.0 : (double?)null;
            }
            _chRate.Title = "Average daily mortality rate, all rooms (%)";
            _chRate.SetData(dayNames.ToArray(), new ChartSeries("Mortality rate", Theme.ChartRed, rate));

            // 2) chicks lost per room in that period
            var lost = Query(
                "SELECT r.room_name, IFNULL(SUM(m.dead_count), 0) AS n FROM rooms r " +
                "LEFT JOIN " + BT + " b ON b.room_id = r.room_id " +
                "LEFT JOIN mortality_records m ON m.batch_id = b.batch_id AND m.record_date >= @from " +
                "WHERE r.status = 'Active' GROUP BY r.room_id, r.room_name ORDER BY r.room_id", "@from", start);
            _chLost.Title = "Chicks lost per room, last " + days + " days";
            _chLost.SetData(Names(lost, "room_name"), new ChartSeries("Chicks lost", Theme.ChartRed, Values(lost, "n")));

            // 3) chicks alive per room right now
            var alive = Query(
                "SELECT r.room_name, IFNULL(SUM(b.`count` - IFNULL((SELECT SUM(m.dead_count) FROM mortality_records m WHERE m.batch_id = b.batch_id), 0)), 0) AS n " +
                "FROM rooms r LEFT JOIN " + BT + " b ON b.room_id = r.room_id AND b.status = 'Active' " +
                "WHERE r.status = 'Active' GROUP BY r.room_id, r.room_name ORDER BY r.room_id");
            _chAlive.Title = "Chicks alive per room";
            _chAlive.SetData(Names(alive, "room_name"), new ChartSeries("Chicks alive", Theme.Series[2], Values(alive, "n")));

            // 4) feed given per day
            var feed = Query("SELECT DATE(feeding_datetime) AS d, SUM(quantity_kg) AS n FROM feeding_records WHERE feeding_datetime >= @from GROUP BY DATE(feeding_datetime)", "@from", start);
            var feedByDay = new Dictionary<DateTime, double>();
            foreach (DataRow row in feed.Rows) feedByDay[Convert.ToDateTime(row["d"]).Date] = Num(row["n"]);
            var feedValues = new double?[days];
            for (int i = 0; i < days; i++)
            {
                double kg;
                feedValues[i] = feedByDay.TryGetValue(dayList[i], out kg) ? kg : 0;
            }
            _chFeed.Title = "Feed given per day, all rooms (kg)";
            _chFeed.SetData(dayNames.ToArray(), new ChartSeries("Feed", Theme.Series[1], feedValues));

            // 5 + 6) temperature and humidity per room, last 24 hours (Arduino readings, averaged per hour)
            DateTime from = DateTime.Now.AddHours(-23);
            from = new DateTime(from.Year, from.Month, from.Day, from.Hour, 0, 0);
            var hours = new List<string>();
            var keys = new List<string>();
            for (int i = 0; i < 24; i++)
            {
                DateTime h = from.AddHours(i);
                keys.Add(h.ToString("yyyy-MM-dd HH", CultureInfo.InvariantCulture));
                hours.Add(h.ToString("HH:00", CultureInfo.InvariantCulture));
            }
            var rooms = Query("SELECT room_id, room_name FROM rooms WHERE status = 'Active' ORDER BY room_id");
            var sens = Query("SELECT room_id, DATE_FORMAT(recorded_at, '%Y-%m-%d %H') AS h, AVG(temperature) AS t, AVG(humidity) AS hu " +
                             "FROM sensor_readings WHERE recorded_at >= @from GROUP BY room_id, h", "@from", from);

            var tempSeries = new List<ChartSeries>();
            var humSeries = new List<ChartSeries>();
            int color = 0;
            foreach (DataRow room in rooms.Rows)
            {
                var tv = new double?[24];
                var hv = new double?[24];
                bool has = false;
                foreach (DataRow s in sens.Rows)
                {
                    if (Convert.ToInt32(s["room_id"]) != Convert.ToInt32(room["room_id"])) continue;
                    int idx = keys.IndexOf(Convert.ToString(s["h"]));
                    if (idx < 0) continue;
                    tv[idx] = Num(s["t"]);
                    hv[idx] = Num(s["hu"]);
                    has = true;
                }
                if (!has) continue;
                Color c = Theme.Series[color++ % Theme.Series.Length];
                string name = Convert.ToString(room["room_name"]);
                tempSeries.Add(new ChartSeries(name, c, tv));
                humSeries.Add(new ChartSeries(name, c, hv));
            }
            _chTemp.Title = "Temperature per room, last 24 hours (\u00B0C)";
            _chHum.Title = "Humidity per room, last 24 hours (%)";
            _chTemp.SetData(hours.ToArray(), tempSeries.ToArray());
            _chHum.SetData(hours.ToArray(), humSeries.ToArray());
        }

        private static string[] Names(DataTable t, string col)
        {
            var list = new List<string>();
            foreach (DataRow r in t.Rows) list.Add(Convert.ToString(r[col]));
            return list.ToArray();
        }

        private static double?[] Values(DataTable t, string col)
        {
            var list = new List<double?>();
            foreach (DataRow r in t.Rows) list.Add(Num(r[col]));
            return list.ToArray();
        }
    }
}
