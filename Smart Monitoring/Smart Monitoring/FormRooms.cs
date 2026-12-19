// FormRooms.cs - the CODE for the Rooms screen (dark "Chick Monitor" design).
// The layout lives in FormRooms.Designer.cs, so you can open FormRooms in the designer and move things around.
//
// Needs these files in the project: FormRooms.cs, FormRooms.Designer.cs, Theme.cs,
// Database.cs, Database.Batches.cs, Session.cs, and rooms_setup.sql run once in phpMyAdmin.
// Open it from your main form with:   new FormRooms(Session.UserId).Show();
//
// Camera preview is OFF until you add the symbol USE_CAMERA (see the guide).
using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
#if USE_CAMERA
using LibVLCSharp.Shared;
using LibVLCSharp.WinForms;
#endif

namespace Smart_Monitoring
{
    public partial class FormRooms : Form
    {
        // ---------- easy settings ----------
        private const int SaveEveryMinutes = 5;        // how often a sensor reading is saved automatically
        private const int OfflineAfterSeconds = 15;    // show "waiting for data" if the Arduino is silent this long
                                                       // ---------- behavior / sound / safe ranges (from the "Safe ranges" slide) ----------
        private const decimal TempMin = 24m, TempMax = 28m;          // ideal temperature, C
        private const decimal SoundMinDb = 40m, SoundMaxDb = 60m;    // calm chirping, dB
        private const decimal SoundDbOffset = 20m;                   // calibration for the sound module
        private const decimal LowActivity = 0.5m;     // camera activity (%) below this = very still
        private const decimal HighActivity = 12m;     // above this = restless

        // ---------- when the sensor log saves by itself ----------
        private const int MinSaveGapSeconds = 10;     // never save more often than this
        private const decimal ChangeTemp = 1m;        // save when temperature changes by this (C)
        private const decimal ChangeHum = 3m;         // ... or humidity by this (%)
        private const decimal ChangeDb = 5m;          // ... or sound by this (dB)
        private const int HeartbeatMinutes = 15;      // also save every N minutes (0 = never)
        private const int RetryAfterSeconds = 30;     // after a failed save, wait this long before trying again
        private const string NoCamera = "No camera data";
        private Panel pageScroll;
        // the name of your batch table (change it here if yours is called something else)
        private const string BT = "chbatch";
        private void pnlHeader_Paint(object sender, PaintEventArgs e) { }

        private void flowCams_Paint(object sender, PaintEventArgs e) { }
#if USE_CAMERA
        private static readonly bool CameraBuild = true;
#else
        private static readonly bool CameraBuild = false;
#endif

        // ---------- small helper types ----------
        private class Field
        {
            public string Col, Label, Kind; public bool Required; public string[] Items;
            // Kind: text | int | num | date | datetime | combo | yesno
            public Field(string col, string label, string kind, bool required = false, params string[] items)
            { Col = col; Label = label; Kind = kind; Required = required; Items = items; }
        }

        private class RecDef
        {
            public string Key, Title, Table, IdCol, OrderCol; public Field[] Fields;
            public DataGridView Grid; public Dictionary<string, Control> Ctrls = new Dictionary<string, Control>();
            public RecDef(string key, string title, string table, string idCol, string orderCol, params Field[] fields)
            { Key = key; Title = title; Table = table; IdCol = idCol; OrderCol = orderCol; Fields = fields; }
        }

        private class CamTile
        {
            public int CameraId; public string Name, Angle, Url; public bool Active;
            public Panel Box;
#if USE_CAMERA
            public VideoView View; public MediaPlayer Player;
#endif
        }

        // ---------- the record tabs (the ORDER of the fields = the ORDER of the controls in Bind(...) below) ----------
        private readonly RecDef[] _defs =
        {
            new RecDef("feeding", "Feeding", "feeding_records", "feeding_id", "feeding_datetime",
                new Field("feeding_datetime", "Date / time", "datetime"),
                new Field("feed_type", "Feed type", "combo", false, "Starter", "Grower", "Finisher"),
                new Field("quantity_kg", "Quantity (kg)", "num"),
                new Field("water_refilled", "Water refilled", "yesno"),
                new Field("remarks", "Remarks", "text")),
            new RecDef("mortality", "Mortality", "mortality_records", "mortality_id", "record_date",
                new Field("record_date", "Date", "date"),
                new Field("dead_count", "Dead chicks", "int"),
                new Field("cause", "Cause", "combo", false, "Disease", "Heat stress", "Crushed", "Unknown"),
                new Field("remarks", "Remarks", "text")),
            new RecDef("health", "Health / vaccine", "health_records", "health_id", "date_given",
                new Field("date_given", "Date given", "date"),
                new Field("type", "Type", "combo", false, "Vaccine", "Medicine", "Vitamin"),
                new Field("name", "Name", "text", true),
                new Field("dosage", "Dosage", "text"),
                new Field("remarks", "Remarks", "text"))
        };

        // these column names match the batch table (age, count)
        private readonly Field[] _startFields =
        {
            new Field("breed", "Breed", "text", true),
            new Field("supplier", "Supplier", "text"),
            new Field("date_arrival", "Date arrived", "date"),
            new Field("age", "Age on arrival (days)", "int"),
            new Field("count", "Number of chicks", "int")
        };
        private readonly Dictionary<string, Control> _startCtrls = new Dictionary<string, Control>();

        // ---------- state ----------
        private readonly int _userId;
        private int _roomId, _batchId, _capacity, _alive, _baud = 9600;
        private string _roomName = "";
        private bool _loading;
        private TabPage[] _monPages;
        private readonly List<CamTile> _tiles = new List<CamTile>();

        // Arduino
        private SerialPort _port;
        private string _portName = "", _portError = "";
        private decimal? _temp, _hum;
        private DateTime _lastLine = DateTime.MinValue, _lastSaved = DateTime.MinValue;
        private static readonly Regex NumberRx = new Regex(@"-?\d+(\.\d+)?");
        private static readonly Regex TRx = new Regex(@"(?<![A-Za-z])T:(-?\d+(\.\d+)?)");
        private static readonly Regex HRx = new Regex(@"(?<![A-Za-z])H:(-?\d+(\.\d+)?)");
        private static readonly Regex SRx = new Regex(@"(?<![A-Za-z])S:(\d+(\.\d+)?)");
        private static readonly Regex ActRx = new Regex(@"ACT:(\d+(\.\d+)?)");
        private static readonly Regex PlainRx = new Regex(@"^\s*-?\d+(\.\d+)?\s*[,; ]\s*-?\d+(\.\d+)?\s*$");

        private decimal? _sound, _act;
        private readonly Queue<decimal> _soundQ = new Queue<decimal>();
        private readonly Queue<decimal> _actQ = new Queue<decimal>();
        private DateTime _lastActLine = DateTime.MinValue;
        private string _behavior = NoCamera, _status = "", _statusWhy = "";
        private decimal? _savedT, _savedH, _savedS;
        private string _savedBehavior, _savedStatus;
        private bool _saveErrorShown;
        private Control _cardSound, _cardBehavior, _cardStatus;   // extra Overview cards, made in code
        private int _overviewNeed;                                 // height the Overview tab needs for them
        // NEW: stops the "failed save -> popup -> retry -> popup ..." freeze
        private bool _saving;
        private DateTime _nextRetry = DateTime.MinValue;
        private string _saveError = "";
        private readonly System.Windows.Forms.Timer _sensorTimer = new System.Windows.Forms.Timer { Interval = 2000 };

        public FormRooms() : this(Session.UserId) { }

        public FormRooms(int userId)
        {
            InitializeComponent();          // <- the layout in FormRooms.Designer.cs

            // (removed "this.AutoScroll = true;" - pageScroll does the scrolling, two scrollers fight each other)

            // Allow the tabs to move down with the camera panel
            tabs.Dock = DockStyle.Top;
            tabs.Height = 266;
            _userId = userId > 0 ? userId : Session.UserId;

            InitCamera();
            SetupUi();                      // connects the objects to the code
            EnablePageScrolling();
            BuildAlertPanel();
            _sensorTimer.Tick += (s, e) => { UpdateSensorLabel(); UpdateAlerts(); };
            _sensorTimer.Start();
            Disposed += (s, e) => { try { _sensorTimer.Stop(); } catch { } CloseArduino(); };

            Load += (s, e) =>
            {
                if (_userId <= 0) Warn("You are not logged in, so records cannot be saved. Please log in first.");
                LoadRooms(0);   // opens the FIRST room saved in the database
            };
        }

        private void EnablePageScrolling()
        {
            pageScroll = new Panel
            {
                Name = "pageScroll",
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = this.BackColor
            };

            Control[] controls =
            {
                pnlHeader,
                pnlSensor,
                spacer1,
                cardCameras,
                spacer2,
                flowTabs,
                spacer3,
                tabs
            };

            // Remove the controls from the form.
            foreach (Control control in controls)
                this.Controls.Remove(control);

            // Add the scrolling panel to the form.
            this.Controls.Add(pageScroll);
            pageScroll.SendToBack();

            // Put the original controls inside it.
            foreach (Control control in controls)
            {
                control.Dock = DockStyle.None;
                control.Anchor = AnchorStyles.Top |
                                 AnchorStyles.Left |
                                 AnchorStyles.Right;

                pageScroll.Controls.Add(control);
            }

            // Recalculate positions whenever a section changes visibility.
            foreach (Control control in controls)
                control.VisibleChanged += (s, e) => LayoutScrollablePage();

            pageScroll.Resize += (s, e) => LayoutScrollablePage();

            LayoutScrollablePage();
        }

        private bool _layingOut;

        private void LayoutScrollablePage()
        {
            if (pageScroll == null || _layingOut) return;
            _layingOut = true;
            try
            {
                // how far the page is scrolled down right now
                int scrollY = -pageScroll.AutoScrollPosition.Y;

                int y = 8 - scrollY;
                // always keep room for the vertical scrollbar, so the width never jumps back and forth
                int width = Math.Max(100, pageScroll.ClientSize.Width - 32 - SystemInformation.VerticalScrollBarWidth);

                Control[] controls =
                {
                    pnlHeader,
                    pnlSensor,
                    spacer1,
                    cardCameras,
                    spacer2,
                    flowTabs,
                    spacer3,
                    tabs
                };

                pageScroll.SuspendLayout();

                foreach (Control control in controls)
                {
                    if (!control.Visible)
                        continue;

                    // only change what really changed (stops endless re-layout)
                    if (control.Left != 16) control.Left = 16;
                    if (control.Top != y) control.Top = y;
                    if (control.Width != width) control.Width = width;

                    int tabsHeight = Math.Max(266, _overviewNeed);
                    if (control == tabs && control.Height != tabsHeight)
                        control.Height = tabsHeight;

                    y += control.Height;
                }

                int minH = y + scrollY + 20;
                if (pageScroll.AutoScrollMinSize.Height != minH)
                    pageScroll.AutoScrollMinSize = new Size(0, minH);

                pageScroll.ResumeLayout();
            }
            finally
            {
                _layingOut = false;
            }
        }


        // =====================================================================
        //  Connect the objects on the form
        // =====================================================================
        private void SetupUi()
        {
            // tab names (these become the pill buttons)
            tabStart.Text = "Start";
            tabOverview.Text = "Overview";
            tabFeeding.Text = "Feeding";
            tabMortality.Text = "Mortality";
            tabHealth.Text = "Health";
            tabSnapshots.Text = "Snapshots";
            tabSensors.Text = "Sensor log";

            // header: room picker (with the green dot), badge, buttons
            cboRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoom.DrawMode = DrawMode.OwnerDrawFixed;
            cboRoom.ItemHeight = 30;
            cboRoom.DrawItem += DrawRoomItem;
            cboRoom.SelectedIndexChanged += (s, e) => { if (!_loading) LoadRoom(); };
            btnSettings.Click += (s, e) => ShowSettings();
            btnEnd.Click += (s, e) => EndMonitoring();
            btnEnd.Visible = false;
            lblStatus.Text = "";

            // sensor strip
            btnSaveReading.Click += (s, e) => SaveReading(true);
            btnSaveReading.Enabled = false;
            lblNoCam.Visible = false;

            // camera card
            cardCameras.Visible = false;
            flowCams.AutoScroll = true;
            flowCams.WrapContents = true;
            flowCams.Resize += (s, e) => LayoutTiles();
            cboCols.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCols.Items.Clear();
            cboCols.Items.AddRange(new object[] { "1 per row", "2 per row", "3 per row", "4 per row" });
            cboCols.SelectedIndex = 3;
            cboCols.SelectedIndexChanged += (s, e) => LayoutTiles();
            btnSnapAll.Click += (s, e) => SnapshotAll();

            // overview cards
            cardAge.Caption = "Current age";
            cardAlive.Caption = "Chicks alive";
            cardMortality.Caption = "Total mortality";
            cardFeed.Caption = "Feed given";
            cardTemp.Caption = "Temperature";
            cardHumidity.Caption = "Humidity";

            // "start monitoring" tab (the order matches _startFields)
            BindStart(txtStartBreed, txtStartSupplier, dtpStartArrival, nudStartAge, nudStartCount);
            btnStart.Click += (s, e) => StartMonitoring();

            // record tabs (controls in the SAME ORDER as the fields of each RecDef above)
            Bind(_defs[0], gridFeeding, btnSaveFeeding, dtpFeedDate, cboFeedType, nudFeedKg, cboWater, txtFeedRemarks);
            Bind(_defs[1], gridMortality, btnSaveMortality, dtpMortDate, nudDead, cboCause, txtMortRemarks);
            Bind(_defs[2], gridHealth, btnSaveHealth, dtpHealthDate, cboHealthType, txtHealthName, txtDosage, txtHealthRemarks);

            // sensor log + snapshots
            StyleGrid(gridSensors);
            StyleGrid(gridSnaps);
            GridActions.Attach(gridSensors, null, row => DeleteSimple("sensor_readings", "reading_id", row, "sensor reading"));
            GridActions.Attach(gridSnaps, null, row => DeleteSimple("snapshots", "snapshot_id", row, "snapshot (the picture file stays on the disk)"));
            // Tabs shown when a room is being monitored
            _monPages = new[]
            {
                tabOverview,
                tabFeeding,
                tabMortality,
                tabHealth,
                tabSnapshots,
                tabSensors
            };
            gridSnaps.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                string path = Convert.ToString(gridSnaps.Rows[e.RowIndex].Cells["image_path"].Value);
                if (File.Exists(path)) Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            };

            // tabs: an empty room shows only "tabStart"; a monitored room shows the others.
            // The tab headers themselves are hidden; the pill buttons above switch the pages.
            tabs.SizeMode = TabSizeMode.Fixed;       // make the header strip as thin as possible
            tabs.ItemSize = new Size(1, 1);
            tabs.Padding = new Point(0, 0);
            tabs.SizeChanged += (s, e) => ClipTabs();
            tabs.SelectedIndexChanged += (s, e) => UpdatePills();
            tabs.Visible = false;
            flowTabs.Visible = false;
            BuildSensorCards();
            Theme.Apply(this);
        }

        // hides the TabControl's own header and border: only the page area stays visible
        private void ClipTabs()
        {
            try { if (tabs.IsHandleCreated && tabs.Width > 0 && tabs.Height > 0) tabs.Region = new Region(tabs.DisplayRectangle); }
            catch { }
        }

        // room picker: green dot for a room that is being monitored, gray for an empty room
        private void DrawRoomItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            var cb = (ComboBox)sender;
            string text = cb.GetItemText(cb.Items[e.Index]);
            bool inBox = (e.State & DrawItemState.ComboBoxEdit) != 0;
            bool hot = (e.State & DrawItemState.Selected) != 0 && !inBox;

            using (var back = new SolidBrush(hot ? Theme.AccentBack : Theme.Input))
                e.Graphics.FillRectangle(back, e.Bounds);

            bool monitoring = text.IndexOf("Monitoring", StringComparison.OrdinalIgnoreCase) >= 0;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int d = 12, y = e.Bounds.Top + (e.Bounds.Height - d) / 2;
            using (var dot = new SolidBrush(monitoring ? Theme.Good : Theme.Muted))
                e.Graphics.FillEllipse(dot, e.Bounds.Left + 10, y, d, d);

            TextRenderer.DrawText(e.Graphics, text, cb.Font,
                new Rectangle(e.Bounds.Left + 30, e.Bounds.Top, e.Bounds.Width - 32, e.Bounds.Height),
                Theme.Text, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        // ---------- the pill buttons that switch the tabs ----------
        private void BuildPills()
        {
            flowTabs.SuspendLayout();
            while (flowTabs.Controls.Count > 0)
            {
                var c = flowTabs.Controls[0];
                flowTabs.Controls.RemoveAt(0);
                c.Dispose();
            }
            foreach (TabPage p in tabs.TabPages)
            {
                var b = new PillButton { Text = p.Text, Tag = p, Height = 38, CornerRadius = 100, Margin = new Padding(0, 0, 10, 6) };
                b.Width = TextRenderer.MeasureText(p.Text, b.Font).Width + 40;
                b.Click += (s, e) => { tabs.SelectedTab = (TabPage)((Control)s).Tag; UpdatePills(); };
                flowTabs.Controls.Add(b);
            }
            flowTabs.ResumeLayout();
            UpdatePills();
        }

        private void UpdatePills()
        {
            foreach (Control c in flowTabs.Controls)
            {
                var b = c as PillButton;
                if (b != null) b.Selected = (b.Tag == tabs.SelectedTab);
            }
        }

        private void Bind(RecDef d, DataGridView grid, Button save, params Control[] inputs)
        {
            if (inputs.Length != d.Fields.Length)
                throw new InvalidOperationException(d.Title + " needs " + d.Fields.Length + " input objects but has " + inputs.Length + ".");
            d.Grid = grid;
            StyleGrid(grid);
            GridActions.Attach(grid, row => EditRecord(d, row), row => DeleteRecord(d, row));   // pencil + trash
            for (int i = 0; i < inputs.Length; i++)
            {
                d.Ctrls[d.Fields[i].Col] = inputs[i];
                ConfigureInput(d.Fields[i], inputs[i]);
            }
            save.Click += (s, e) => SaveRecord(d);
        }

        private void BindStart(params Control[] inputs)
        {
            for (int i = 0; i < inputs.Length; i++)
            {
                _startCtrls[_startFields[i].Col] = inputs[i];
                ConfigureInput(_startFields[i], inputs[i]);
            }
        }

        private static T As<T>(Control c) where T : Control
        {
            var t = c as T;
            if (t == null) throw new InvalidOperationException("The object named '" + c.Name + "' must be a " + typeof(T).Name + ".");
            return t;
        }

        // sets formats, ranges and list items so you don't have to in the designer
        private void ConfigureInput(Field f, Control c)
        {
            switch (f.Kind)
            {
                case "date":
                    var d = As<DateTimePicker>(c);
                    d.Format = DateTimePickerFormat.Short;
                    d.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
                    d.Value = DateTime.Today;
                    break;
                case "datetime":
                    var dt = As<DateTimePicker>(c);
                    dt.Format = DateTimePickerFormat.Custom;
                    dt.CustomFormat = "yyyy-MM-dd HH:mm";
                    break;
                case "int":
                    var ni = As<NumericUpDown>(c);
                    ni.DecimalPlaces = 0; ni.Minimum = 0; ni.Maximum = 1000000;
                    break;
                case "num":
                    var nn = As<NumericUpDown>(c);
                    nn.DecimalPlaces = 2; nn.Minimum = 0; nn.Maximum = 100000;
                    break;
                case "yesno":
                case "combo":
                    var cb = As<ComboBox>(c);
                    cb.DropDownStyle = ComboBoxStyle.DropDownList;
                    cb.Items.Clear();
                    cb.Items.AddRange(f.Kind == "yesno" ? new object[] { "Yes", "No" } : f.Items);
                    cb.SelectedIndex = 0;
                    break;
                default:
                    As<TextBox>(c);   // just checks the type
                    break;
            }
        }

        private static void StyleGrid(DataGridView g)
        {
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.RowHeadersVisible = false;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.DataBindingComplete += (s, e) => TidyColumns(g);
            Theme.StyleGrid(g);
        }

        // runs after a grid has loaded its data: hides the id columns and makes friendly headers
        // ("feeding_datetime" -> "Feeding datetime")
        private static void TidyColumns(DataGridView g)
        {
            foreach (DataGridViewColumn c in g.Columns)
            {
                if (c.Name.EndsWith("_id") || c.Name == "created_at") c.Visible = false;
                string s = c.Name.Replace('_', ' ');
                c.HeaderText = s.Length > 0 ? char.ToUpper(s[0]) + s.Substring(1) : s;
            }
        }

        private object GetValue(Control c, Field f)
        {
            switch (f.Kind)
            {
                case "date": return ((DateTimePicker)c).Value.Date;
                case "datetime": return ((DateTimePicker)c).Value;
                case "int": return (int)((NumericUpDown)c).Value;
                case "num": return ((NumericUpDown)c).Value;
                case "yesno": return ((ComboBox)c).Text == "Yes" ? 1 : 0;
                case "combo": return ((ComboBox)c).Text;
                default: return ((TextBox)c).Text.Trim();
            }
        }

        private void ResetInputs(Field[] fields, Dictionary<string, Control> ctrls)
        {
            foreach (var f in fields)
            {
                var c = ctrls[f.Col];
                switch (f.Kind)
                {
                    case "text": ((TextBox)c).Clear(); break;
                    case "int": case "num": ((NumericUpDown)c).Value = 0; break;
                    case "combo": case "yesno": ((ComboBox)c).SelectedIndex = 0; break;
                    case "date": ((DateTimePicker)c).Value = DateTime.Today; break;
                    case "datetime": ((DateTimePicker)c).Value = DateTime.Now; break;
                }
            }
        }

        // show only the start tab (empty room) or all the monitoring tabs
        private void SetTabs(bool monitoring)
        {
            tabs.TabPages.Clear();
            if (monitoring) tabs.TabPages.AddRange(_monPages);
            else tabs.TabPages.Add(tabStart);
            tabs.SelectedIndex = 0;
            flowTabs.Visible = monitoring;
            if (monitoring) BuildPills();
            ClipTabs();
        }

        // =====================================================================
        //  Database helpers  (uses your Database.ConnectDB())
        // =====================================================================
        private MySqlConnection OpenCon()
        {
            var con = Database.ConnectDB();
            if (con == null) throw new InvalidOperationException("Could not connect to the database. Is MySQL running in XAMPP?");
            if (con.State != ConnectionState.Open) con.Open();
            return con;
        }

        private static void AddParams(MySqlCommand cmd, object[] kv)
        {
            for (int i = 0; i + 1 < kv.Length; i += 2) cmd.Parameters.AddWithValue((string)kv[i], kv[i + 1]);
        }

        private DataTable Query(string sql, params object[] kv)
        {
            using (var con = OpenCon())
            using (var cmd = new MySqlCommand(sql, con))
            {
                AddParams(cmd, kv);
                var dt = new DataTable();
                using (var da = new MySqlDataAdapter(cmd)) da.Fill(dt);
                return dt;
            }
        }

        private int Exec(string sql, params object[] kv)
        {
            using (var con = OpenCon())
            using (var cmd = new MySqlCommand(sql, con))
            {
                AddParams(cmd, kv);
                return cmd.ExecuteNonQuery();
            }
        }

        private void Warn(string m) { MessageBox.Show(m, "Rooms", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        private void Info(string m) { MessageBox.Show(m, "Rooms", MessageBoxButtons.OK, MessageBoxIcon.Information); }

        // =====================================================================
        //  Rooms
        // =====================================================================
        private void LoadRooms(int keepRoomId)
        {
            _loading = true;
            try
            {
                var dt = Query(
                    "SELECT r.room_id, r.room_name, " +
                    "IF(EXISTS(SELECT 1 FROM " + BT + " b WHERE b.room_id = r.room_id AND b.status = 'Active'), 1, 0) AS busy " +
                    "FROM rooms r WHERE r.status = 'Active' ORDER BY r.room_id");
                dt.Columns.Add("label", typeof(string));
                foreach (DataRow r in dt.Rows)
                    r["label"] = Convert.ToString(r["room_name"]) + " \u00B7 " + (Convert.ToInt32(r["busy"]) == 1 ? "Monitoring" : "Empty");

                cboRoom.DataSource = null;
                cboRoom.DisplayMember = "label";
                cboRoom.ValueMember = "room_id";
                cboRoom.DataSource = dt;
                if (dt.Rows.Count == 0)
                {
                    _roomId = 0; _batchId = 0;
                    lblStatus.Text = "No rooms";
                    tabs.Visible = false; flowTabs.Visible = false; btnEnd.Visible = false;
                    CloseArduino(); DisposeTiles();
                    cardCameras.Visible = false;
                    UpdateSensorLabel();
                    return;
                }
                cboRoom.SelectedIndex = 0;   // first room saved in the database
                if (keepRoomId > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                        if (Convert.ToInt32(dt.Rows[i]["room_id"]) == keepRoomId) { cboRoom.SelectedIndex = i; break; }
                }
            }
            catch (Exception ex) { Warn("Database error: " + ex.Message); return; }
            finally { _loading = false; }
            LoadRoom();
        }

        private void LoadRoom()
        {
            if (cboRoom.SelectedValue == null || cboRoom.SelectedValue is DataRowView) return;
            try
            {
                _roomId = Convert.ToInt32(cboRoom.SelectedValue);
                var room = Query("SELECT room_name, capacity, arduino_port, arduino_baud FROM rooms WHERE room_id=@r", "@r", _roomId);
                if (room.Rows.Count == 0) return;
                _roomName = Convert.ToString(room.Rows[0]["room_name"]);
                _capacity = Convert.ToInt32(room.Rows[0]["capacity"]);
                string port = Convert.ToString(room.Rows[0]["arduino_port"]);
                _baud = room.Rows[0]["arduino_baud"] == DBNull.Value ? 9600 : Convert.ToInt32(room.Rows[0]["arduino_baud"]);

                var bt = Query("SELECT batch_id FROM " + BT + " WHERE room_id=@r AND status='Active' ORDER BY batch_id DESC LIMIT 1", "@r", _roomId);
                _batchId = bt.Rows.Count > 0 ? Convert.ToInt32(bt.Rows[0][0]) : 0;

                bool monitoring = _batchId > 0;
                lblStatus.Text = monitoring ? "Monitoring" : "Empty";
                lblStatus.BadgeBack = monitoring ? Theme.AccentBack : Theme.Card;
                lblStatus.BadgeFore = monitoring ? Theme.Accent : Theme.Muted;
                btnEnd.Visible = monitoring;
                tabs.Visible = true;
                SetTabs(monitoring);
                if (!monitoring) ResetInputs(_startFields, _startCtrls);

                LoadCameras();
                OpenArduino(port, _baud);
                if (monitoring) RefreshAll();
                LoadAlerts();
            }
            catch (Exception ex) { Warn("Database error: " + ex.Message); }
        }

        private void StartMonitoring()
        {
            if (_roomId == 0) return;
            if (_userId <= 0) { Warn("Please log in first."); return; }
            try
            {
                var vals = new Dictionary<string, object>();
                foreach (var f in _startFields)
                {
                    object v = GetValue(_startCtrls[f.Col], f);
                    if (f.Required && string.IsNullOrWhiteSpace(Convert.ToString(v))) { Warn(f.Label + " is required."); return; }
                    vals[f.Col] = v;
                }
                int count = Convert.ToInt32(vals["count"]);
                if (count < 1) { Warn("Number of chicks must be at least 1."); return; }
                if (count > _capacity) { Warn("This room's capacity is only " + _capacity + ". You can change it in Settings."); return; }

                var busy = Query("SELECT 1 FROM " + BT + " WHERE room_id=@r AND status='Active' LIMIT 1", "@r", _roomId);
                if (busy.Rows.Count > 0) { Warn("This room already has an active group of chicks."); LoadRooms(_roomId); return; }

                Exec("INSERT INTO " + BT + " (room_id, breed, supplier, date_arrival, age, `count`, care_id, status) " +
                     "VALUES (@r, @breed, @sup, @da, @age, @cnt, @u, 'Active')",
                     "@r", _roomId, "@breed", vals["breed"], "@sup", vals["supplier"], "@da", vals["date_arrival"],
                     "@age", vals["age"], "@cnt", count, "@u", _userId);
                Info("Monitoring started.");
                LoadRooms(_roomId);
            }
            catch (Exception ex) { Warn("Database error: " + ex.Message); }
        }

        private string AskReason()
        {
            using (var f = new Form { Text = "End monitoring", Size = new Size(340, 190), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false })
            {
                var cb = new ComboBox { Left = 15, Top = 38, Width = 290, DropDownStyle = ComboBoxStyle.DropDownList };
                cb.Items.AddRange(new object[] { "Harvested", "Sold", "Transferred", "Other" });
                cb.SelectedIndex = 0;
                var ok = new Button { Text = "End monitoring", Left = 15, Top = 84, Width = 140, Height = 34, DialogResult = DialogResult.OK };
                var no = new Button { Text = "Cancel", Left = 165, Top = 84, Width = 140, Height = 34, DialogResult = DialogResult.Cancel };
                f.Controls.AddRange(new Control[] { new Label { Text = "Reason:", Left = 15, Top = 14, AutoSize = true }, cb, ok, no });
                f.AcceptButton = ok; f.CancelButton = no;
                Theme.Apply(f);
                return f.ShowDialog(this) == DialogResult.OK ? cb.Text : null;
            }
        }

        private void EndMonitoring()
        {
            if (_batchId == 0) return;
            string reason = AskReason();
            if (reason == null) return;
            try
            {
                Exec("UPDATE " + BT + " SET status='Closed', date_closed=CURDATE(), close_reason=@why WHERE batch_id=@b", "@why", reason, "@b", _batchId);
                Info("Monitoring ended. The room is now empty and the records are kept as history.");
                LoadRooms(_roomId);
            }
            catch (Exception ex) { Warn("Database error: " + ex.Message); }
        }

        // =====================================================================
        //  Records
        // =====================================================================
        private void SaveRecord(RecDef d)
        {
            if (_batchId == 0) { Warn("Start monitoring first."); return; }
            if (_userId <= 0) { Warn("Please log in first."); return; }
            try
            {
                var cols = new List<string> { "`batch_id`", "`user_id`" };
                var pars = new List<string> { "@batch_id", "@user_id" };
                var kv = new List<object> { "@batch_id", _batchId, "@user_id", _userId };
                var vals = new Dictionary<string, object>();

                foreach (var f in d.Fields)
                {
                    object v = GetValue(d.Ctrls[f.Col], f);
                    if (f.Required && string.IsNullOrWhiteSpace(Convert.ToString(v))) { Warn(f.Label + " is required."); return; }
                    vals[f.Col] = v;
                    cols.Add("`" + f.Col + "`"); pars.Add("@" + f.Col); kv.Add("@" + f.Col); kv.Add(v);
                }

                string problem = CheckRecord(d, vals, 0);
                if (problem != null) { Warn(problem); return; }

                Exec("INSERT INTO " + d.Table + " (" + string.Join(",", cols) + ") VALUES (" + string.Join(",", pars) + ")", kv.ToArray());
                ResetInputs(d.Fields, d.Ctrls);
                RefreshAll();
            }
            catch (Exception ex) { Warn("Database error: " + ex.Message); }
        }

        // checks the values of a record (used when saving a new one and when updating an old one)
        // extraAlive = chicks that are given back when an existing mortality record is edited
        private string CheckRecord(RecDef d, Dictionary<string, object> vals, int extraAlive)
        {
            if (d.Key == "feeding" && Convert.ToDecimal(vals["quantity_kg"]) <= 0) return "Quantity must be more than 0.";
            if (d.Key == "mortality")
            {
                int dead = Convert.ToInt32(vals["dead_count"]);
                if (dead <= 0) return "Enter how many chicks died.";
                if (dead > _alive + extraAlive) return "Dead count is more than the chicks alive (" + (_alive + extraAlive) + ").";
            }
            return null;
        }

        // ---------- the pencil: a form with the saved data, then a Yes / No question ----------
        private void EditRecord(RecDef d, DataGridViewRow row)
        {
            int id = Convert.ToInt32(row.Cells[d.IdCol].Value);
            int oldDead = d.Key == "mortality" && row.Cells["dead_count"].Value != DBNull.Value ? Convert.ToInt32(row.Cells["dead_count"].Value) : 0;

            using (var f = new Form
            {
                Text = "Update " + d.Title.ToLower(),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                Font = Font
            })
            {
                var ctrls = new Dictionary<string, Control>();
                int y = 20;
                foreach (var fld in d.Fields)
                {
                    f.Controls.Add(new Label { Text = fld.Label + (fld.Required ? " *" : ""), Left = 22, Top = y + 5, Width = 150, ForeColor = Theme.Muted });
                    Control c = NewInput(fld);
                    c.Left = 180; c.Top = y; c.Width = 300;
                    ConfigureInput(fld, c);
                    SetInputValue(fld, c, row.Cells[fld.Col].Value);
                    ctrls[fld.Col] = c;
                    f.Controls.Add(c);
                    y += 44;
                }

                var btnUpdate = new PillButton { Text = "Update", Kind = PillKind.Primary, Left = 180, Top = y + 12, Width = 140, Height = 38 };
                var btnCancel = new PillButton { Text = "Cancel", Left = 330, Top = y + 12, Width = 150, Height = 38 };
                f.Controls.Add(btnUpdate);
                f.Controls.Add(btnCancel);
                f.ClientSize = new Size(510, y + 72);
                f.CancelButton = btnCancel;
                btnCancel.Click += (s, e) => f.DialogResult = DialogResult.Cancel;

                btnUpdate.Click += (s, e) =>
                {
                    try
                    {
                        var vals = new Dictionary<string, object>();
                        foreach (var fld in d.Fields)
                        {
                            object v = GetValue(ctrls[fld.Col], fld);
                            if (fld.Required && string.IsNullOrWhiteSpace(Convert.ToString(v))) { Warn(fld.Label + " is required."); return; }
                            vals[fld.Col] = v;
                        }
                        string problem = CheckRecord(d, vals, oldDead);
                        if (problem != null) { Warn(problem); return; }

                        // YES / NO
                        if (MessageBox.Show("Are you sure you want to update this record?", "Confirm update",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                        var sets = new List<string>();
                        var kv = new List<object>();
                        foreach (var fld in d.Fields)
                        {
                            sets.Add("`" + fld.Col + "`=@" + fld.Col);
                            kv.Add("@" + fld.Col); kv.Add(vals[fld.Col]);
                        }
                        kv.Add("@id"); kv.Add(id); kv.Add("@b"); kv.Add(_batchId);
                        Exec("UPDATE " + d.Table + " SET " + string.Join(",", sets) +
                             " WHERE `" + d.IdCol + "`=@id AND batch_id=@b", kv.ToArray());
                        f.DialogResult = DialogResult.OK;
                    }
                    catch (Exception ex) { Warn("Database error: " + ex.Message); }
                };

                Theme.Apply(f);
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    RefreshAll();
                    Info("Record updated.");
                }
            }
        }

        private static Control NewInput(Field f)
        {
            switch (f.Kind)
            {
                case "date":
                case "datetime": return new DateTimePicker();
                case "int":
                case "num": return new NumericUpDown();
                case "yesno":
                case "combo": return new ComboBox();
                default: return new TextBox();
            }
        }

        // puts the saved value into the input of the update form
        private static void SetInputValue(Field f, Control c, object v)
        {
            if (v == null || v == DBNull.Value) return;
            switch (f.Kind)
            {
                case "date":
                case "datetime":
                    var dt = (DateTimePicker)c;
                    DateTime when = Convert.ToDateTime(v);
                    if (when > dt.MaxDate) when = dt.MaxDate;
                    if (when < dt.MinDate) when = dt.MinDate;
                    dt.Value = when;
                    break;
                case "int":
                case "num":
                    var n = (NumericUpDown)c;
                    decimal num = Convert.ToDecimal(v);
                    n.Value = Math.Max(n.Minimum, Math.Min(n.Maximum, num));
                    break;
                case "yesno":
                    ((ComboBox)c).SelectedItem = Convert.ToInt32(v) == 1 ? "Yes" : "No";
                    break;
                case "combo":
                    var cb = (ComboBox)c;
                    string text = Convert.ToString(v);
                    if (!cb.Items.Contains(text)) cb.Items.Add(text);
                    cb.SelectedItem = text;
                    break;
                default:
                    ((TextBox)c).Text = Convert.ToString(v);
                    break;
            }
        }

        // ---------- the trash: a Yes / No question, then delete ----------
        private void DeleteRecord(RecDef d, DataGridViewRow row)
        {
            int id = Convert.ToInt32(row.Cells[d.IdCol].Value);
            if (MessageBox.Show("Are you sure you want to delete this " + d.Title.ToLower() + " record?\r\nThis cannot be undone.",
                    "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            try
            {
                Exec("DELETE FROM " + d.Table + " WHERE `" + d.IdCol + "`=@id AND batch_id=@b", "@id", id, "@b", _batchId);
                RefreshAll();
            }
            catch (Exception ex) { Warn("Database error: " + ex.Message); }
        }

        private void DeleteSimple(string table, string idCol, DataGridViewRow row, string what)
        {
            int id = Convert.ToInt32(row.Cells[idCol].Value);
            if (MessageBox.Show("Are you sure you want to delete this " + what + "?\r\nThis cannot be undone.",
                    "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            try
            {
                Exec("DELETE FROM " + table + " WHERE `" + idCol + "`=@id AND batch_id=@b", "@id", id, "@b", _batchId);
                RefreshAll();
            }
            catch (Exception ex) { Warn("Database error: " + ex.Message); }
        }

        private void RefreshAll()
        {
            RefreshStats();
            foreach (var d in _defs) LoadRecords(d);
            LoadSensorLog();
            LoadSnapshots();
        }

        private void LoadRecords(RecDef d)
        {
            var dt = Query("SELECT r.*, u.username AS recorded_by FROM " + d.Table + " r LEFT JOIN users u ON u.id = r.user_id " +
                           "WHERE r.batch_id=@b ORDER BY r.`" + d.OrderCol + "` DESC, r.`" + d.IdCol + "` DESC", "@b", _batchId);
            d.Grid.DataSource = dt;
        }

        private void LoadSensorLog()
        {
            gridSensors.DataSource = Query(
                                "SELECT reading_id, recorded_at, temperature, humidity, sound_db, activity, behavior, status FROM sensor_readings " +
                "WHERE batch_id=@b AND temperature > 0 AND humidity > 0 ORDER BY reading_id DESC LIMIT 500", "@b", _batchId);
        }

        private void LoadSnapshots()
        {
            gridSnaps.DataSource = Query(
                "SELECT s.snapshot_id, s.captured_at, IFNULL(c.camera_name, '(removed camera)') AS camera_name, c.view_angle, u.username AS taken_by, s.image_path " +
                "FROM snapshots s LEFT JOIN cameras c ON c.camera_id = s.camera_id LEFT JOIN users u ON u.id = s.user_id " +
                "WHERE s.batch_id=@b ORDER BY s.captured_at DESC", "@b", _batchId);
        }

        // the cards on the Overview tab
        // the cards on the Overview tab
        private void RefreshStats()
        {
            var dt = Query(
                "SELECT b.breed, b.`count` AS initial_count, b.date_arrival, " +
                " DATEDIFF(CURDATE(), b.date_arrival) + b.age AS age_days, " +
                " IFNULL((SELECT SUM(dead_count) FROM mortality_records WHERE batch_id=b.batch_id),0) AS dead, " +
                " IFNULL((SELECT SUM(quantity_kg) FROM feeding_records WHERE batch_id=b.batch_id),0) AS feed_kg, " +
                " COALESCE((SELECT temperature FROM sensor_readings WHERE batch_id=b.batch_id AND temperature > 0 AND humidity > 0 ORDER BY reading_id DESC LIMIT 1), " +
                "           (SELECT temperature FROM daily_monitoring WHERE batch_id=b.batch_id ORDER BY record_date DESC, monitor_id DESC LIMIT 1)) AS last_temp, " +
                " COALESCE((SELECT humidity FROM sensor_readings WHERE batch_id=b.batch_id AND temperature > 0 AND humidity > 0 ORDER BY reading_id DESC LIMIT 1), " +
                "           (SELECT humidity FROM daily_monitoring WHERE batch_id=b.batch_id ORDER BY record_date DESC, monitor_id DESC LIMIT 1)) AS last_hum " +
                "FROM " + BT + " b WHERE b.batch_id=@b", "@b", _batchId);
            if (dt.Rows.Count == 0) return;
            var r = dt.Rows[0];
            int initial = Convert.ToInt32(r["initial_count"]);
            int dead = Convert.ToInt32(r["dead"]);
            _alive = initial - dead;

            cardAge.Value = Convert.ToString(r["age_days"]) + " d";
            cardAlive.Value = _alive.ToString();
            cardMortality.Value = dead.ToString();
            cardMortality.ValueColor = dead > 0 ? Theme.Danger : Theme.Text;
            cardFeed.Value = Convert.ToDecimal(r["feed_kg"]).ToString("0.##", CultureInfo.InvariantCulture) + " kg";
            cardTemp.Value = r["last_temp"] == DBNull.Value ? "-" : Convert.ToDecimal(r["last_temp"]).ToString("0.#", CultureInfo.InvariantCulture) + "\u00B0C";
            cardHumidity.Value = r["last_hum"] == DBNull.Value ? "-" : Convert.ToDecimal(r["last_hum"]).ToString("0.#", CultureInfo.InvariantCulture) + "%";
            cardTemp.Caption = "Temperature";
            cardHumidity.Caption = "Humidity";

            // the newest saved sensor row (the same data as the Sensor log tab)
            var last = Query("SELECT sound_db, behavior, status FROM sensor_readings " +
                             "WHERE batch_id=@b AND temperature > 0 AND humidity > 0 ORDER BY reading_id DESC LIMIT 1", "@b", _batchId);
            ShowSavedSensorCards(last.Rows.Count > 0 ? last.Rows[0] : null);
        }

        // =====================================================================
        //  Arduino sensors (USB serial). One line per reading, for example:  28.5,65.2
        // =====================================================================
        private void OpenArduino(string portName, int baud)
        {
            CloseArduino();
            _temp = null; _hum = null;
            _lastLine = DateTime.MinValue;
            _lastSaved = DateTime.MinValue;   // so the first reading is saved right away
            _openedAt = DateTime.Now;
            _since.Clear();
            _clearSince.Clear();
            _nextRetry = DateTime.MinValue;
            _saveError = "";
            _portName = portName ?? "";
            _portError = "";

            if (!string.IsNullOrWhiteSpace(_portName))
            {
                try
                {
                    var p = new SerialPort(_portName, baud) { NewLine = "\n", ReadTimeout = 1500, DtrEnable = true };
                    p.DataReceived += Port_DataReceived;
                    p.Open();
                    _port = p;
                }
                catch (Exception ex) { _port = null; _portError = ex.Message; }
            }
            UpdateSensorLabel();
        }

        private void CloseArduino()
        {
            var p = _port;
            _port = null;
            if (p == null) return;
            try
            {
                p.DataReceived -= Port_DataReceived;
                if (p.IsOpen) p.Close();
                p.Dispose();
            }
            catch { }
        }

        // runs on a background thread: read the line, then hand it to the screen thread
        private void Port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            var p = sender as SerialPort;
            try
            {
                while (p != null && p.IsOpen && p.BytesToRead > 0)
                {
                    string line = p.ReadLine();
                    if (IsDisposed || !IsHandleCreated) return;
                    BeginInvoke(new Action(() => HandleLine(line, p)));
                }
            }
            catch (TimeoutException) { }
            catch (Exception) { }
        }

        // ---------- extra Overview cards: Sound, Behavior, Status ----------
        private static void SetProp(object o, string name, object value)
        {
            var p = o.GetType().GetProperty(name);
            if (p != null && p.CanWrite) p.SetValue(o, value, null);
        }

        private static void SetCard(Control card, string caption, string value, Color color)
        {
            if (card == null) return;
            SetProp(card, "Caption", caption);
            SetProp(card, "Value", value);
            SetProp(card, "ValueColor", color);
        }

        private static Color StatusColor(string s)
        {
            return s == "Stressful" ? Theme.Danger : (s == "Normal" ? Theme.Good : Theme.Text);
        }

        private static Control MakeCard(Control model, string caption)
        {
            var c = (Control)Activator.CreateInstance(model.GetType());
            c.Size = model.Size;
            c.Margin = model.Margin;
            c.Dock = model.Dock;
            if (model.Dock == DockStyle.None) c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            SetProp(c, "Caption", caption);
            SetProp(c, "Value", "-");
            return c;
        }

        private void BuildSensorCards()
        {
            try
            {
                Control host = cardTemp.Parent;
                if (host == null) return;

                _cardSound = MakeCard(cardTemp, "Sound level");
                _cardBehavior = MakeCard(cardTemp, "Behavior");
                _cardStatus = MakeCard(cardTemp, "Status");
                Control[] fresh = { _cardSound, _cardBehavior, _cardStatus };

                if (host is FlowLayoutPanel || host is TableLayoutPanel)
                {
                    foreach (Control c in fresh) host.Controls.Add(c);
                    return;
                }

                Control[] old = { cardAge, cardAlive, cardMortality, cardFeed, cardTemp, cardHumidity };
                int bottom = 0, left = int.MaxValue;
                foreach (Control c in old)
                {
                    bottom = Math.Max(bottom, c.Bottom);
                    left = Math.Min(left, c.Left);
                }
                int gap = Math.Max(8, cardAlive.Left - cardAge.Right);
                int x = left, y = bottom + gap;
                foreach (Control c in fresh)
                {
                    c.Left = x;
                    c.Top = y;
                    host.Controls.Add(c);
                    x += c.Width + gap;
                }
                _overviewNeed = y + fresh[0].Height + 16;
            }
            catch (Exception ex) { Warn("Could not add the sensor cards: " + ex.Message); }
        }

        private void ShowSavedSensorCards(DataRow r)
        {
            if (_cardSound == null) return;
            string snd = "-", beh = "-", st = "-";
            if (r != null)
            {
                if (r["sound_db"] != DBNull.Value) snd = Convert.ToDecimal(r["sound_db"]).ToString("0") + " dB";
                if (r["behavior"] != DBNull.Value) beh = Convert.ToString(r["behavior"]);
                if (r["status"] != DBNull.Value) st = Convert.ToString(r["status"]);
            }
            SetCard(_cardSound, "Sound level", snd, Theme.Text);
            SetCard(_cardBehavior, "Behavior", beh, Theme.Text);
            SetCard(_cardStatus, "Status", st, StatusColor(st));
        }

        private void ShowLiveSensorCards()
        {
            if (_cardSound == null || _batchId == 0 || !_temp.HasValue) return;
            if ((DateTime.Now - _lastLine).TotalSeconds > OfflineAfterSeconds) return;
            SetCard(_cardSound, "Sound level (live)", _sound.HasValue ? _sound.Value.ToString("0") + " dB" : "-", Theme.Text);
            SetCard(_cardBehavior, "Behavior (live)", _behavior == NoCamera ? "-" : _behavior, Theme.Text);
            SetCard(_cardStatus, "Status (live)", _status.Length == 0 ? "-" : _status, StatusColor(_status));
        }
        // =====================================================================
        //  Alerts: recorded in the database and shown on the right side of the screen
        // =====================================================================
        private const int AlertAfterSeconds = 60;    // a problem must last this long before it becomes an alert
        private const int ClearAfterSeconds = 30;    // it must stay fine this long before the alert is cleared
        private static readonly string[] AlertTypes = { "hot", "cold", "loud", "quiet", "huddling", "restless", "dht", "offline" };

        private Panel _alertPanel;
        private Label _alertCount, _alertHint;
        private DataGridView _gridAlerts;
        // Floating notification button
        private Button _alertFab;
        private Label _alertBadge;
        private Point _dragStart;
        private bool _draggingAlert;
        private bool _alertMoved;
        private DateTime _openedAt = DateTime.Now, _nextAlertTry = DateTime.MinValue;
        private readonly Dictionary<string, DateTime> _since = new Dictionary<string, DateTime>();
        private readonly Dictionary<string, DateTime> _clearSince = new Dictionary<string, DateTime>();
        private readonly HashSet<string> _openAlerts = new HashSet<string>();

        private static string AlertSeverity(string type)
        {
            return type == "loud" || type == "quiet" || type == "restless" ? "Warning" : "Urgent";
        }

        private static string AlertAdvice(string type)
        {
            switch (type)
            {
                case "hot": return "Check the fan and ventilation, and make sure the chicks have water.";
                case "cold": return "Check the heater or lamp, and look for drafts.";
                case "loud": return "Check for predators, people or noise near the house.";
                case "quiet": return "Look at the chicks and check that they are active.";
                case "huddling": return "Look at the chicks and check the temperature.";
                case "restless": return "Check for a disturbance, heat, or a predator.";
                case "dht": return "Check the DHT11 wires and the Arduino.";
                default: return "Check the Arduino, its USB cable and the power.";
            }
        }

        private string AlertMessage(string type)
        {
            switch (type)
            {
                case "hot": return "Too hot (" + _temp.Value.ToString("0.#", CultureInfo.InvariantCulture) + " \u00B0C)";
                case "cold": return "Too cold (" + _temp.Value.ToString("0.#", CultureInfo.InvariantCulture) + " \u00B0C)";
                case "loud": return "Too loud (" + _sound.Value.ToString("0") + " dB)";
                case "quiet": return "Too quiet (" + _sound.Value.ToString("0") + " dB)";
                case "huddling": return "Chicks very still (possible huddling)";
                case "restless": return "Chicks restless";
                case "dht": return "DHT11 gives no reading";
                default: return "Arduino offline (no data)";
            }
        }


        private void BuildAlertPanel()
        {
            // FLOATING NOTIFICATION WINDOW
            _alertPanel = new Panel
            {
                Name = "floatingAlertPanel",
                Size = new Size(370, 440),
                BackColor = Theme.Card,
                Padding = new Padding(12),
                Visible = false,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Header
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 38,
                BackColor = Theme.Card
            };

            var title = new Label
            {
                Text = "Notifications",
                Dock = DockStyle.Fill,
                ForeColor = Theme.Text,
                Font = new Font(Font.FontFamily, 13f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var btnClose = new Button
            {
                Text = "X",
                Dock = DockStyle.Right,
                Width = 35,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Theme.Muted,
                BackColor = Theme.Card,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => _alertPanel.Visible = false;

            header.Controls.Add(title);
            header.Controls.Add(btnClose);

            // Alert count
            _alertCount = new Label
            {
                Text = "No active alerts",
                Dock = DockStyle.Top,
                Height = 30,
                ForeColor = Theme.Good,
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Alert history
            _gridAlerts = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Theme.Card,
                BorderStyle = BorderStyle.None
            };

            StyleGrid(_gridAlerts);
            _gridAlerts.SelectionChanged += (s, e) => ShowAlertHint();

            // Alert advice
            _alertHint = new Label
            {
                Text = "Select an alert to see what to check.",
                Dock = DockStyle.Bottom,
                Height = 75,
                ForeColor = Theme.Muted,
                Padding = new Padding(5),
                AutoEllipsis = true
            };

            // Acknowledge
            var btnAck = new PillButton
            {
                Text = "Acknowledge selected",
                Dock = DockStyle.Bottom,
                Height = 40
            };

            btnAck.Click += (s, e) => AckSelectedAlert();

            // Add controls in docking order
            _alertPanel.Controls.Add(_gridAlerts);
            _alertPanel.Controls.Add(_alertHint);
            _alertPanel.Controls.Add(btnAck);
            _alertPanel.Controls.Add(_alertCount);
            _alertPanel.Controls.Add(header);

            // FLOATING BELL BUTTON
            _alertFab = new Button
            {
                Name = "floatingAlertButton",
                Text = "\uD83D\uDD14",
                Size = new Size(62, 62),
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.Accent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Emoji", 21f),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };

            _alertFab.FlatAppearance.BorderSize = 0;

            // Red notification badge
            _alertBadge = new Label
            {
                Text = "",
                Size = new Size(23, 23),
                BackColor = Theme.Danger,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false,
                Cursor = Cursors.Hand
            };

            // Add floating controls directly to the FORM.
            // They will stay above pageScroll and will not scroll with it.
            this.Controls.Add(_alertPanel);
            this.Controls.Add(_alertFab);
            this.Controls.Add(_alertBadge);

            // Initial position: bottom-right corner
            PositionAlertButton();

            // Clicking the bell opens/closes notifications
            _alertFab.Click += (s, e) =>
            {
                if (_alertMoved)
                {
                    _alertMoved = false;
                    return;
                }

                _alertPanel.Visible = !_alertPanel.Visible;

                if (_alertPanel.Visible)
                {
                    PositionAlertPanel();
                    LoadAlerts();
                    _alertPanel.BringToFront();
                    _alertFab.BringToFront();
                    _alertBadge.BringToFront();
                }
            };

            // Badge also opens notifications
            _alertBadge.Click += (s, e) =>
            {
                _alertPanel.Visible = true;
                PositionAlertPanel();
                LoadAlerts();
                _alertPanel.BringToFront();
                _alertFab.BringToFront();
                _alertBadge.BringToFront();
            };

            // DRAG THE FLOATING BUTTON
            _alertFab.MouseDown += AlertDrag_MouseDown;
            _alertFab.MouseMove += AlertDrag_MouseMove;
            _alertFab.MouseUp += AlertDrag_MouseUp;

            // Reposition when the window is resized
            this.Resize += (s, e) =>
            {
                KeepAlertOnScreen();
            };

            _alertFab.BringToFront();
            _alertBadge.BringToFront();
        }

        // Default position
        private void PositionAlertButton()
        {
            if (_alertFab == null) return;

            _alertFab.Location = new Point(
                this.ClientSize.Width - _alertFab.Width - 25,
                this.ClientSize.Height - _alertFab.Height - 35
            );

            UpdateAlertBadgePosition();
        }

        // Position badge above bell
        private void UpdateAlertBadgePosition()
        {
            if (_alertFab == null || _alertBadge == null) return;

            _alertBadge.Location = new Point(
                _alertFab.Right - 17,
                _alertFab.Top - 7
            );
        }

        // Open notification window above the bell
        private void PositionAlertPanel()
        {
            if (_alertPanel == null || _alertFab == null) return;

            int x = _alertFab.Right - _alertPanel.Width;
            int y = _alertFab.Top - _alertPanel.Height - 12;

            x = Math.Max(5, Math.Min(x,
                this.ClientSize.Width - _alertPanel.Width - 5));

            y = Math.Max(5, y);

            _alertPanel.Location = new Point(x, y);
        }

        // Dragging events
        private void AlertDrag_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            _draggingAlert = true;
            _alertMoved = false;
            _dragStart = e.Location;
        }

        private void AlertDrag_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_draggingAlert) return;

            int dx = e.X - _dragStart.X;
            int dy = e.Y - _dragStart.Y;

            if (Math.Abs(dx) + Math.Abs(dy) > 3)
                _alertMoved = true;

            if (!_alertMoved) return;

            int x = _alertFab.Left + dx;
            int y = _alertFab.Top + dy;

            x = Math.Max(0, Math.Min(x,
                this.ClientSize.Width - _alertFab.Width));

            y = Math.Max(0, Math.Min(y,
                this.ClientSize.Height - _alertFab.Height));

            _alertFab.Location = new Point(x, y);

            UpdateAlertBadgePosition();

            if (_alertPanel.Visible)
                PositionAlertPanel();
        }

        private void AlertDrag_MouseUp(object sender, MouseEventArgs e)
        {
            _draggingAlert = false;
        }

        // Keep the floating button inside the form
        private void KeepAlertOnScreen()
        {
            if (_alertFab == null) return;

            int x = Math.Max(0, Math.Min(
                _alertFab.Left,
                this.ClientSize.Width - _alertFab.Width));

            int y = Math.Max(0, Math.Min(
                _alertFab.Top,
                this.ClientSize.Height - _alertFab.Height));

            _alertFab.Location = new Point(x, y);

            UpdateAlertBadgePosition();

            if (_alertPanel.Visible)
                PositionAlertPanel();
        }


        private void LoadAlerts()
        {
            if (_gridAlerts == null) return;
            try
            {
                if (_roomId == 0) { _gridAlerts.DataSource = null; _alertCount.Text = "No room"; return; }

                _openAlerts.Clear();
                if (_batchId > 0)
                {
                    var open = Query("SELECT alert_type FROM alerts WHERE batch_id=@b AND cleared_at IS NULL", "@b", _batchId);
                    foreach (DataRow r in open.Rows) _openAlerts.Add(Convert.ToString(r["alert_type"]));
                }

                var dt = Query(
                    "SELECT alert_id, started_at, IF(cleared_at IS NULL, IF(acknowledged_at IS NULL, 'Active', 'Seen'), 'Cleared') AS status, " +
                    "message, cleared_at, suggestion FROM alerts WHERE room_id=@r ORDER BY alert_id DESC LIMIT 200", "@r", _roomId);
                _gridAlerts.DataSource = dt;

                foreach (DataGridViewColumn c in _gridAlerts.Columns)
                {
                    if (c.Name == "cleared_at" || c.Name == "suggestion") c.Visible = false;
                    if (c.Name == "started_at") { c.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss"; c.FillWeight = 48; }
                    if (c.Name == "status") c.FillWeight = 18;
                    if (c.Name == "message") c.FillWeight = 34;
                }

                int active = 0;
                foreach (DataGridViewRow row in _gridAlerts.Rows)
                {
                    string st = Convert.ToString(row.Cells["status"].Value);
                    if (st != "Cleared") active++;
                    row.DefaultCellStyle.ForeColor = st == "Active" ? Theme.Danger : (st == "Seen" ? Theme.Accent : Theme.Muted);
                }
                _alertCount.Text = active == 0 ? "No active alerts" : active + (active == 1 ? " active alert" : " active alerts");
                // Update floating notification badge
                if (_alertBadge != null)
                {
                    _alertBadge.Text = active > 99 ? "99+" : active.ToString();
                    _alertBadge.Visible = active > 0;
                    _alertBadge.BringToFront();
                }
                _alertCount.ForeColor = active == 0 ? Theme.Good : Theme.Danger;
                ShowAlertHint();
            }
            catch (Exception ex)
            {
                _alertCount.Text = "Alerts unavailable: " + ex.Message;
                _alertCount.ForeColor = Theme.Danger;
            }
        }

        private void ShowAlertHint()
        {
            if (_alertHint == null || _gridAlerts == null) return;
            var row = _gridAlerts.CurrentRow;
            if (row == null || row.Cells["message"].Value == null) { _alertHint.Text = "Select an alert to see what to check."; return; }

            string advice = Convert.ToString(row.Cells["suggestion"].Value);
            string cleared = row.Cells["cleared_at"].Value == DBNull.Value ? "still active"
                           : "cleared " + Convert.ToDateTime(row.Cells["cleared_at"].Value).ToString("yyyy-MM-dd HH:mm:ss");
            _alertHint.Text = "What to check: " + advice + "\r\nStarted " +
                              Convert.ToDateTime(row.Cells["started_at"].Value).ToString("yyyy-MM-dd HH:mm:ss") + ", " + cleared + ".";
        }

        private void AckSelectedAlert()
        {
            var row = _gridAlerts == null ? null : _gridAlerts.CurrentRow;
            if (row == null || row.Cells["alert_id"].Value == null) return;
            try
            {
                Exec("UPDATE alerts SET acknowledged_at=NOW(), acknowledged_by=@u WHERE alert_id=@id AND acknowledged_at IS NULL",
                     "@u", _userId, "@id", Convert.ToInt32(row.Cells["alert_id"].Value));
                LoadAlerts();
            }
            catch (Exception ex) { Warn("Database error: " + ex.Message); }
        }

        // looks at the live readings and opens / clears alerts (called every 2 seconds)
        private void UpdateAlerts()
        {
            if (_batchId == 0 || _roomId == 0 || DateTime.Now < _nextAlertTry) return;
            DateTime now = DateTime.Now;
            bool fresh = _port != null && _lastLine != DateTime.MinValue && (now - _lastLine).TotalSeconds <= OfflineAfterSeconds;

            var active = new HashSet<string>();
            if (_port != null)
            {
                bool never = _lastLine == DateTime.MinValue;
                double silent = never ? (now - _openedAt).TotalSeconds : (now - _lastLine).TotalSeconds;
                if (silent > (never ? 30 : OfflineAfterSeconds)) active.Add("offline");
            }
            if (fresh)
            {
                if (!_temp.HasValue) active.Add("dht");
                else if (_temp.Value > TempMax) active.Add("hot");
                else if (_temp.Value < TempMin) active.Add("cold");

                if (_sound.HasValue)
                {
                    if (_sound.Value > SoundMaxDb) active.Add("loud");
                    else if (_sound.Value < SoundMinDb) active.Add("quiet");
                }
                if (_behavior.StartsWith("Very still")) active.Add("huddling");
                else if (_behavior == "Restless") active.Add("restless");
            }

            bool opened = false, changed = false;
            foreach (string type in AlertTypes)
            {
                if (active.Contains(type))
                {
                    _clearSince.Remove(type);
                    if (!_since.ContainsKey(type)) _since[type] = now;
                    if (!_openAlerts.Contains(type) && (now - _since[type]).TotalSeconds >= AlertAfterSeconds)
                    {
                        if (OpenAlert(type)) { opened = true; changed = true; }
                    }
                }
                else
                {
                    _since.Remove(type);
                    if (_openAlerts.Contains(type))
                    {
                        if (!_clearSince.ContainsKey(type)) _clearSince[type] = now;
                        if ((now - _clearSince[type]).TotalSeconds >= ClearAfterSeconds && CloseAlert(type)) changed = true;
                    }
                }
            }
            if (changed) LoadAlerts();
            if (opened) System.Media.SystemSounds.Exclamation.Play();
        }

        private bool OpenAlert(string type)
        {
            try
            {
                Exec("INSERT INTO alerts (room_id, batch_id, alert_type, severity, message, suggestion) VALUES (@r, @b, @t, @s, @m, @a)",
                     "@r", _roomId, "@b", _batchId, "@t", type, "@s", AlertSeverity(type), "@m", AlertMessage(type), "@a", AlertAdvice(type));
                _openAlerts.Add(type);
                return true;
            }
            catch (Exception ex)
            {
                _nextAlertTry = DateTime.Now.AddSeconds(30);   // do not hammer the database
                _alertCount.Text = "Alerts cannot be saved: " + ex.Message;
                _alertCount.ForeColor = Theme.Danger;
                return false;
            }
        }

        private bool CloseAlert(string type)
        {
            try
            {
                Exec("UPDATE alerts SET cleared_at=NOW() WHERE batch_id=@b AND alert_type=@t AND cleared_at IS NULL", "@b", _batchId, "@t", type);
                _openAlerts.Remove(type);
                _clearSince.Remove(type);
                return true;
            }
            catch (Exception ex)
            {
                _nextAlertTry = DateTime.Now.AddSeconds(30);
                _alertCount.Text = "Alerts cannot be saved: " + ex.Message;
                _alertCount.ForeColor = Theme.Danger;
                return false;
            }
        }
        private void ResetReadings()
        {
            _temp = null; _hum = null; _sound = null; _act = null;
            _soundQ.Clear(); _actQ.Clear();
            _lastActLine = DateTime.MinValue;
            _behavior = NoCamera; _status = ""; _statusWhy = "";
            _savedT = null; _savedH = null; _savedS = null;
            _savedBehavior = null; _savedStatus = null;
            _saveErrorShown = false;
            _saveError = ""; _nextRetry = DateTime.MinValue;
        }

        private static decimal Average(Queue<decimal> q)
        {
            decimal sum = 0;
            foreach (decimal v in q) sum += v;
            return q.Count == 0 ? 0 : sum / q.Count;
        }

        private void HandleLine(string line, SerialPort from)
        {
            if (from != _port) return;   // an old connection (the room was changed)
            line = (line ?? "").Trim();
            if (line.Length == 0) return;

            Match tm = TRx.Match(line), hm = HRx.Match(line);

            // 1) camera activity line, for example  ACT:3.2
            Match am = ActRx.Match(line);
            if (am.Success && !tm.Success)
            {
                decimal a;
                if (decimal.TryParse(am.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out a) && a >= 0 && a <= 100)
                {
                    _actQ.Enqueue(a);
                    while (_actQ.Count > 10) _actQ.Dequeue();
                    _act = Average(_actQ);
                    _lastActLine = DateTime.Now;
                    Evaluate();
                    UpdateSensorLabel();
                    AutoSaveIfChanged();
                }
                return;
            }

            // 2) temperature + humidity (+ sound), for example  to ESP: T:29,H:74,S:12
            string tText = null, hText = null;
            if (tm.Success && hm.Success) { tText = tm.Groups[1].Value; hText = hm.Groups[1].Value; }
            else if (PlainRx.IsMatch(line))
            {
                var nums = Regex.Matches(line, @"-?\d+(\.\d+)?");
                tText = nums[0].Value; hText = nums[1].Value;
            }
            if (tText == null) return;   // boot text, IP line, ...: ignore

            decimal t, h;
            if (!decimal.TryParse(tText, NumberStyles.Float, CultureInfo.InvariantCulture, out t)) return;
            if (!decimal.TryParse(hText, NumberStyles.Float, CultureInfo.InvariantCulture, out h)) return;

            _lastLine = DateTime.Now;

            Match sm = SRx.Match(line);
            decimal raw;
            if (sm.Success && decimal.TryParse(sm.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out raw))
            {
                decimal db = SoundDbOffset + (decimal)(20.0 * Math.Log10((double)raw + 1.0));
                _soundQ.Enqueue(db);
                while (_soundQ.Count > 10) _soundQ.Dequeue();
                _sound = Average(_soundQ);
            }

            // a DHT11 that cannot be read sends 0 and 0: that is "no reading", never a real value
            bool valid = t > 0 && t <= 60 && h > 0 && h <= 100;
            if (!valid)
            {
                _temp = null; _hum = null;
                Evaluate();
                UpdateSensorLabel();
                return;
            }

            _temp = t; _hum = h;
            Evaluate();
            UpdateSensorLabel();

            if (_batchId > 0)
            {
                cardTemp.Value = t.ToString("0.#", CultureInfo.InvariantCulture) + "\u00B0C";
                cardHumidity.Value = h.ToString("0.#", CultureInfo.InvariantCulture) + "%";
                cardTemp.Caption = "Temperature (live)";
                cardHumidity.Caption = "Humidity (live)";
                AutoSaveIfChanged();
            }
        }

        // decides the behavior text and "Normal" / "Stressful"
        private void Evaluate()
        {
            bool camOn = _act.HasValue && (DateTime.Now - _lastActLine).TotalSeconds <= OfflineAfterSeconds;
            if (!camOn) _behavior = NoCamera;
            else if (_act.Value < LowActivity) _behavior = "Very still (possible huddling)";
            else if (_act.Value > HighActivity) _behavior = "Restless";
            else _behavior = "Normal activity";

            if (!_temp.HasValue) { _status = ""; _statusWhy = ""; return; }

            var why = new List<string>();
            if (_temp.Value < TempMin) why.Add("too cold");
            else if (_temp.Value > TempMax) why.Add("too hot");
            if (_sound.HasValue)
            {
                if (_sound.Value < SoundMinDb) why.Add("too quiet");
                else if (_sound.Value > SoundMaxDb) why.Add("too loud");
            }
            if (_behavior.StartsWith("Very still")) why.Add("huddling?");

            _status = why.Count == 0 ? "Normal" : "Stressful";
            _statusWhy = string.Join(", ", why);
        }

        private void UpdateSensorLabel()
        {
            if (lblSensor == null) return;
            bool fresh = _port != null && _lastLine != DateTime.MinValue &&
                         (DateTime.Now - _lastLine).TotalSeconds <= OfflineAfterSeconds;
            bool online = fresh && _temp.HasValue && _hum.HasValue;

            if (_port == null)
            {
                lblSensor.Text = _portError.Length == 0
                    ? "Sensors: no Arduino set up for this room (see Settings)"
                    : "Sensors: cannot open " + _portName + " - " + _portError;
                lblSensor.ForeColor = _portError.Length == 0 ? Theme.Muted : Theme.Danger;
            }
            else if (!fresh)
            {
                lblSensor.Text = "Sensors: waiting for data from " + _portName + " ...";
                lblSensor.ForeColor = Theme.Accent;
            }
            else if (!online)
            {
                lblSensor.Text = "Sensors: Arduino connected, but the DHT11 gives no reading (check its wires). Nothing is saved.";
                lblSensor.ForeColor = Theme.Danger;
            }
            else
            {
                string snd = _sound.HasValue ? _sound.Value.ToString("0") + " dB" : "no sound data";
                lblSensor.Text = "Sensors:   " + _temp.Value.ToString("0.0") + " \u00B0C   |   " +
                                 _hum.Value.ToString("0.0") + " %   |   " + snd + "   |   " + _behavior + "   |   " +
                                 _status + (_statusWhy.Length > 0 ? " (" + _statusWhy + ")" : "") +
                                 "   (" + _lastLine.ToString("HH:mm:ss") + ")";
                lblSensor.ForeColor = Theme.Good;
            }

            // NEW: show the real database error here instead of a popup
            if (_saveError.Length > 0)
            {
                lblSensor.Text += "   [save failed: " + _saveError + "]";
                lblSensor.ForeColor = Theme.Danger;
            }

            btnSaveReading.Enabled = online && _batchId > 0;
            ShowLiveSensorCards();
        }

        // saves only when something really changed (and never a zero or an empty reading)
        private void AutoSaveIfChanged()
        {
            if (_saving || DateTime.Now < _nextRetry) return;   // NEW: no retry storm after a failed save
            if (_batchId == 0 || !_temp.HasValue || !_hum.HasValue) return;
            if (_lastSaved != DateTime.MinValue && (DateTime.Now - _lastSaved).TotalSeconds < MinSaveGapSeconds) return;

            bool changed = !_savedT.HasValue || !_savedH.HasValue
                || Math.Abs(_temp.Value - _savedT.Value) >= ChangeTemp
                || Math.Abs(_hum.Value - _savedH.Value) >= ChangeHum
                || (_sound.HasValue && (!_savedS.HasValue || Math.Abs(_sound.Value - _savedS.Value) >= ChangeDb))
                || _behavior != _savedBehavior
                || _status != _savedStatus;

            bool heartbeat = HeartbeatMinutes > 0 && _lastSaved != DateTime.MinValue &&
                             (DateTime.Now - _lastSaved).TotalMinutes >= HeartbeatMinutes;

            if (changed || heartbeat) SaveReading(false);
        }

        private void SaveReading(bool manual)
        {
            if (_saving) return;
            if (_batchId == 0 || !_temp.HasValue || !_hum.HasValue)
            {
                if (manual) Warn("There is no sensor reading to save yet.");
                return;
            }

            _saving = true;
            string error = null;
            try
            {
                object soundDb = _sound.HasValue ? (object)Math.Round(_sound.Value, 1) : DBNull.Value;
                bool camOn = _behavior != NoCamera;
                object activity = camOn && _act.HasValue ? (object)Math.Round(_act.Value, 2) : DBNull.Value;
                object behavior = camOn ? (object)_behavior : DBNull.Value;

                Exec("INSERT INTO sensor_readings (room_id, batch_id, temperature, humidity, sound_db, activity, behavior, status) " +
                     "VALUES (@r, @b, @t, @h, @s, @a, @bh, @st)",
                     "@r", _roomId, "@b", _batchId, "@t", _temp.Value, "@h", _hum.Value,
                     "@s", soundDb, "@a", activity, "@bh", behavior, "@st", _status);

                _lastSaved = DateTime.Now;
                _savedT = _temp; _savedH = _hum; _savedS = _sound;
                _savedBehavior = _behavior; _savedStatus = _status;
                _saveError = "";
                _nextRetry = DateTime.MinValue;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                _saveError = ex.Message;
                _nextRetry = DateTime.Now.AddSeconds(RetryAfterSeconds);   // do not hammer the database
            }
            finally { _saving = false; }

            if (error == null)
            {
                LoadSensorLog();
                if (manual) Info("Reading saved.");
            }
            else if (manual)
            {
                // automatic saves never open a popup; the error is shown in the sensor strip
                Warn("Database error: " + error + "\r\n(Did the sensor_readings table get the new columns?)");
            }
        }
        // =====================================================================
        //  Settings (capacity, Arduino port, cameras) for the selected room
        // =====================================================================
        private void ShowSettings()
        {
            if (_roomId == 0)
            {
                Warn("There is no room yet. Add a batch and type a room name first, then come back here.");
                return;
            }

            var camIds = new List<int>();

            using (var f = new Form { Text = "Settings - " + _roomName, Size = new Size(570, 610), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false })
            {
                // ---- room + Arduino ----
                var gbRoom = new GroupBox { Text = "Room and Arduino sensor", Left = 12, Top = 10, Width = 530, Height = 160 };
                gbRoom.Controls.Add(new Label { Text = "Capacity (chicks)", Left = 12, Top = 30, AutoSize = true });
                var nudCap = new NumericUpDown { Left = 150, Top = 26, Width = 100, Minimum = 1, Maximum = 1000000, Value = Math.Max(1, _capacity) };
                gbRoom.Controls.Add(nudCap);

                gbRoom.Controls.Add(new Label { Text = "Arduino port", Left = 12, Top = 66, AutoSize = true });
                var cboPort = new ComboBox { Left = 150, Top = 62, Width = 110 };
                cboPort.Items.Add("");
                cboPort.Items.AddRange(SerialPort.GetPortNames());
                cboPort.Text = _portName;
                gbRoom.Controls.Add(cboPort);

                gbRoom.Controls.Add(new Label { Text = "Baud rate", Left = 280, Top = 66, AutoSize = true });
                var cboBaud = new ComboBox { Left = 350, Top = 62, Width = 90 };
                cboBaud.Items.AddRange(new object[] { "9600", "19200", "57600", "115200" });
                cboBaud.Text = _baud.ToString();
                gbRoom.Controls.Add(cboBaud);

                gbRoom.Controls.Add(new Label
                {
                    Text = "Plug in the Arduino and choose its COM port (see Device Manager > Ports).\r\nLeave the port empty if this room has no Arduino.",
                    Left = 12,
                    Top = 100,
                    Width = 500,
                    Height = 40,
                    ForeColor = Theme.Muted
                });
                f.Controls.Add(gbRoom);

                // ---- cameras ----
                var gbCam = new GroupBox { Text = "Cameras (optional)", Left = 12, Top = 180, Width = 530, Height = 330 };
                var lst = new ListBox { Left = 12, Top = 24, Width = 504, Height = 100, BackColor = Theme.Input, ForeColor = Theme.Text, BorderStyle = BorderStyle.FixedSingle };
                var btnRemove = new Button { Text = "Remove selected", Left = 12, Top = 130, Width = 150, Height = 30 };

                gbCam.Controls.Add(new Label { Text = "Camera name", Left = 12, Top = 172, AutoSize = true });
                var txtName = new TextBox { Left = 12, Top = 192, Width = 200 };
                gbCam.Controls.Add(new Label { Text = "View angle", Left = 230, Top = 172, AutoSize = true });
                var cboAngle = new ComboBox { Left = 230, Top = 192, Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
                cboAngle.Items.AddRange(new object[] { "Front", "Back", "Left", "Right", "Top", "Other" });
                cboAngle.SelectedIndex = 0;
                gbCam.Controls.Add(new Label { Text = "Stream address", Left = 12, Top = 226, AutoSize = true });
                var txtUrl = new TextBox { Left = 12, Top = 246, Width = 504 };
                var btnAdd = new Button { Text = "Add camera", Left = 12, Top = 278, Width = 150, Height = 30 };
                gbCam.Controls.Add(new Label
                {
                    Text = CameraBuild
                        ? "Example: http://192.168.1.50:81/stream   or   rtsp://user:pass@192.168.1.60:554/stream"
                        : "Camera preview is switched off in this build. Addresses are saved for later.",
                    Left = 12,
                    Top = 306,
                    Width = 504,
                    AutoSize = false,
                    Height = 20,
                    ForeColor = Theme.Muted
                });
                gbCam.Controls.AddRange(new Control[] { lst, btnRemove, txtName, cboAngle, txtUrl, btnAdd });
                f.Controls.Add(gbCam);

                Action reloadCams = () =>
                {
                    lst.Items.Clear(); camIds.Clear();
                    try
                    {
                        var dt = Query("SELECT camera_id, camera_name, view_angle, stream_url FROM cameras WHERE room_id=@r ORDER BY display_order, camera_id", "@r", _roomId);
                        foreach (DataRow r in dt.Rows)
                        {
                            camIds.Add(Convert.ToInt32(r["camera_id"]));
                            lst.Items.Add(r["camera_name"] + "  -  " + r["view_angle"] + "  -  " + r["stream_url"]);
                        }
                    }
                    catch (Exception ex) { Warn("Database error: " + ex.Message); }
                };
                reloadCams();

                btnAdd.Click += (s, e) =>
                {
                    if (txtName.Text.Trim().Length == 0 || txtUrl.Text.Trim().Length == 0) { Warn("Enter the camera name and its stream address."); return; }
                    try
                    {
                        Exec("INSERT INTO cameras (room_id, camera_name, view_angle, stream_url, status) VALUES (@r, @n, @a, @u, 'Active')",
                             "@r", _roomId, "@n", txtName.Text.Trim(), "@a", cboAngle.Text, "@u", txtUrl.Text.Trim());
                        txtName.Clear(); txtUrl.Clear();
                        reloadCams();
                    }
                    catch (Exception ex) { Warn("Database error: " + ex.Message); }
                };

                btnRemove.Click += (s, e) =>
                {
                    if (lst.SelectedIndex < 0) return;
                    try
                    {
                        Exec("DELETE FROM cameras WHERE camera_id=@c", "@c", camIds[lst.SelectedIndex]);
                        reloadCams();
                    }
                    catch (Exception ex) { Warn("Database error: " + ex.Message); }
                };

                var ok = new Button { Text = "Save", Left = 330, Top = 522, Width = 100, Height = 34, DialogResult = DialogResult.OK };
                var cancel = new Button { Text = "Close", Left = 442, Top = 522, Width = 100, Height = 34, DialogResult = DialogResult.Cancel };
                f.Controls.AddRange(new Control[] { ok, cancel });
                f.AcceptButton = ok; f.CancelButton = cancel;
                Theme.Apply(f);
                ok.BackColor = Theme.Accent; ok.ForeColor = Theme.OnAccent; ok.FlatAppearance.BorderColor = Theme.Accent;

                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    int baud;
                    if (!int.TryParse(cboBaud.Text, out baud)) baud = 9600;
                    string port = cboPort.Text.Trim();
                    try
                    {
                        Exec("UPDATE rooms SET capacity=@c, arduino_port=@p, arduino_baud=@b WHERE room_id=@r",
                             "@c", (int)nudCap.Value, "@p", port.Length == 0 ? (object)DBNull.Value : port, "@b", baud, "@r", _roomId);
                    }
                    catch (Exception ex) { Warn("Database error: " + ex.Message); }
                }
            }

            LoadRoom();   // reconnect the Arduino and rebuild the camera tiles
        }

        // =====================================================================
        //  Cameras (several per room, each with its own view angle)
        // =====================================================================
        private void LoadCameras()
        {
            DisposeTiles();
            var dt = Query("SELECT camera_id, camera_name, view_angle, stream_url, status FROM cameras WHERE room_id=@r ORDER BY display_order, camera_id", "@r", _roomId);
            foreach (DataRow r in dt.Rows) BuildTile(r);

            bool none = _tiles.Count == 0;
            cardCameras.Visible = !none;      // no camera: the card disappears and the records use the whole screen
            lblNoCam.Visible = none;
            lblCamTitle.Text = "Cameras in " + _roomName + " (" + _tiles.Count + ")";

            LayoutTiles();
            foreach (var t in _tiles) StartPlayer(t);   // start AFTER the tiles are on the form
        }

        private void BuildTile(DataRow r)
        {
            var t = new CamTile
            {
                CameraId = Convert.ToInt32(r["camera_id"]),
                Name = Convert.ToString(r["camera_name"]),
                Angle = Convert.ToString(r["view_angle"]),
                Url = Convert.ToString(r["stream_url"]),
                Active = Convert.ToString(r["status"]) == "Active"
            };
            t.Box = new Panel { Margin = new Padding(0, 0, 14, 14), BackColor = Theme.Card };

            // video area
            var video = new Panel { Dock = DockStyle.Fill, BackColor = Theme.VideoBack };
            Control live = t.Active ? MakeVideo(t) : null;
            if (live != null)
                video.Controls.Add(live);
            else
                video.Controls.Add(new Label
                {
                    Text = !t.Active ? "Camera off" : (CameraBuild ? "No signal" : "Preview not enabled"),
                    ForeColor = Theme.Muted,
                    BackColor = Theme.VideoBack,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                });

            // caption strip:  "o LIVE"  ......  "Cam 1A . North wall"
            var cap = new Panel { Dock = DockStyle.Bottom, Height = 28, BackColor = Theme.Card };
            bool live2 = t.Active && CameraBuild;
            cap.Controls.Add(new Label
            {
                Text = "\u25CF " + (!t.Active ? "OFF" : (CameraBuild ? "LIVE" : "NO PREVIEW")),
                ForeColor = live2 ? Theme.Danger : Theme.Muted,
                BackColor = Theme.Card,
                Font = new Font("Consolas", 9f, FontStyle.Bold),
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(2, 5, 0, 0)
            });
            cap.Controls.Add(new Label
            {
                Text = t.Name + " \u00B7 " + t.Angle,
                ForeColor = Theme.Muted,
                BackColor = Theme.Card,
                Dock = DockStyle.Right,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 5, 2, 0)
            });

            // buttons under the picture
            var bar = new Panel { Dock = DockStyle.Bottom, Height = 42, BackColor = Theme.Card };
            var snap = new PillButton { Text = "Snapshot", Left = 0, Top = 4, Width = 110, Height = 34 };
            snap.Click += (s, e) => TakeSnapshot(t, true);
            var big = new PillButton { Text = "Enlarge", Left = 118, Top = 4, Width = 100, Height = 34 };
            big.Click += (s, e) => ShowLarge(t);
            bar.Controls.Add(snap);
            bar.Controls.Add(big);

            t.Box.Controls.Add(video);   // Fill first,
            t.Box.Controls.Add(cap);     // then Bottom (above the buttons),
            t.Box.Controls.Add(bar);     // then Bottom (lowest)

            _tiles.Add(t);
            flowCams.Controls.Add(t.Box);
        }

        private void lblSensor_Click(object sender, EventArgs e)
        {

        }

        // (moved out of the #if so the designer can always find it)
        private void cboCols_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void LayoutTiles()
        {
            if (cboCols == null || flowCams == null || cboCols.SelectedIndex < 0) return;
            int cols = cboCols.SelectedIndex + 1;
            int w = (flowCams.ClientSize.Width - SystemInformation.VerticalScrollBarWidth) / cols - 14;
            if (w < 200) w = 200;
            int h = w * 9 / 16 + 28 + 42;
            foreach (var t in _tiles)
            {
                if (t.Box.Width != w) t.Box.Width = w;
                if (t.Box.Height != h) t.Box.Height = h;
            }
            UpdateCamHeight();
        }

        // the camera card is only as tall as its pictures (but never more than about half the window)
        private void UpdateCamHeight()
        {
            if (_tiles.Count == 0 || cboCols.SelectedIndex < 0) return;
            int cols = cboCols.SelectedIndex + 1;
            int rows = (_tiles.Count + cols - 1) / cols;
            int need = 68 + rows * (_tiles[0].Box.Height + 14);
            int max = Math.Max(260, (int)(ClientSize.Height * 0.55));
            int newH = Math.Min(need, max);
            if (cardCameras.Height != newH) cardCameras.Height = newH;   // only when it really changed
            LayoutScrollablePage();
        }

        private void DisposeTiles()
        {
            foreach (var t in _tiles) StopPlayer(t);
            _tiles.Clear();
            while (flowCams.Controls.Count > 0)
            {
                var c = flowCams.Controls[0];
                flowCams.Controls.RemoveAt(0);
                c.Dispose();
            }
        }

        private void SnapshotAll()
        {
            if (!CameraBuild) { Info("Camera preview is switched off in this build, so there is nothing to capture yet."); return; }
            if (_batchId == 0) { Warn("Start monitoring first to save snapshots."); return; }
            int ok = 0;
            foreach (var t in _tiles) if (TakeSnapshot(t, false)) ok++;
            Info(ok + " of " + _tiles.Count + " snapshots saved.");
        }

#if USE_CAMERA
        // ----- real camera code (needs the LibVLCSharp.WinForms + VideoLAN.LibVLC.Windows packages) -----
        private LibVLC _vlc;

        private void InitCamera()
        {
            try { Core.Initialize(); _vlc = new LibVLC(); }
            catch (Exception ex)
            {
                _vlc = null;
                MessageBox.Show("Video library not available: " + ex.Message +
                    "\nInstall the NuGet package VideoLAN.LibVLC.Windows. Cameras will show 'No signal'.",
                    "Rooms", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private Control MakeVideo(CamTile t)
        {
            if (_vlc == null) return null;
            t.View = new VideoView { Dock = DockStyle.Fill, BackColor = Color.Black };
            return t.View;
        }

        private void StartPlayer(CamTile t)
        {
            if (t.View == null || _vlc == null) return;
            try
            {
                t.Player = new MediaPlayer(_vlc);
                t.View.MediaPlayer = t.Player;
                t.Player.Play(new Media(_vlc, new Uri(t.Url), ":network-caching=300"));
            }
            catch { /* bad address or camera offline: the tile just stays black */ }
        }

        private void StopPlayer(CamTile t)
        {
            try { if (t.Player != null) { t.Player.Stop(); t.Player.Dispose(); t.Player = null; } } catch { }
        }

        private void ShowLarge(CamTile t)
        {
            if (t.View == null || t.Player == null || t.View.IsDisposed)
            {
                Info(t.Name + " has no live video to enlarge.");
                return;
            }

            Control home = t.View.Parent;   // where the video sits in the small tile
            var f = new Form
            {
                Text = t.Name + " - " + t.Angle,
                Size = new Size(960, 580),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Theme.Page
            };

            // move the SAME playing video window into the big form (no second connection to the camera)
            t.View.Parent = f;
            t.View.Dock = DockStyle.Fill;

            // when the big window closes, put the video back into the small tile
            f.FormClosing += (s, e) =>
            {
                try
                {
                    if (t.View != null && !t.View.IsDisposed && home != null && !home.IsDisposed)
                    {
                        t.View.Parent = home;
                        t.View.Dock = DockStyle.Fill;
                    }
                }
                catch { }
            };

            f.Show(this);
        }

        private bool TakeSnapshot(CamTile t, bool showMessage)
        {
            if (_batchId == 0) { if (showMessage) Warn("Start monitoring first to save snapshots."); return false; }
            if (t.Player == null || !t.Player.IsPlaying) { if (showMessage) Warn(t.Name + " has no live video."); return false; }
            try
            {
                string dir = Path.Combine(Application.StartupPath, "snapshots", "room" + _roomId);
                Directory.CreateDirectory(dir);
                string file = Path.Combine(dir, "cam" + t.CameraId + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png");
                if (!t.Player.TakeSnapshot(0, file, 0, 0)) { if (showMessage) Warn("Snapshot failed."); return false; }
                Exec("INSERT INTO snapshots (camera_id, batch_id, user_id, captured_at, image_path) VALUES (@c, @b, @u, NOW(), @p)",
                     "@c", t.CameraId, "@b", _batchId, "@u", _userId, "@p", file);
                LoadSnapshots();
                if (showMessage) Info("Snapshot saved from " + t.Name + ".");
                return true;
            }
            catch (Exception ex) { if (showMessage) Warn("Snapshot error: " + ex.Message); return false; }
        }

        private void DisposeCamera()
        {
            if (_vlc != null) { _vlc.Dispose(); _vlc = null; }
        }
#else
        // ----- camera preview is OFF (no video packages needed). The system still monitors with sensors. -----
        private void InitCamera() { }
        private Control MakeVideo(CamTile t) { return null; }


        private void StartPlayer(CamTile t) { }
        private void StopPlayer(CamTile t) { }
        private void DisposeCamera() { }

        private void ShowLarge(CamTile t)
        {
            Info("Camera preview is switched off in this build.\r\nSee the guide to turn it on when your camera is ready.");
        }

        private bool TakeSnapshot(CamTile t, bool showMessage)
        {
            if (showMessage) Info("Camera preview is switched off in this build, so there is nothing to capture yet.");
            return false;
        }
#endif

        // Used inside a panel: when your menu clears the panel, this form is removed from it.
        // It then closes itself, which frees the Arduino COM port and stops its timer.
        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            if (Parent == null && !TopLevel && IsHandleCreated && !IsDisposed)
                BeginInvoke(new Action(() => { if (!IsDisposed) Close(); }));
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _sensorTimer.Stop();
            _sensorTimer.Dispose();
            CloseArduino();
            DisposeTiles();
            DisposeCamera();
            base.OnFormClosed(e);
        }
    }
}
