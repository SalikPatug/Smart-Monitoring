

using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Net.Mail;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Smart_Monitoring
{
    public class FormSetup : Form 
    {
        // the name of your batch table (change it here if yours is called something else)
        private const string BT = "chbatch";
        private readonly int _userId;
        private static readonly string[] Angles = { "Front", "Back", "Left", "Right", "Top", "Other" };
        private static readonly string[] Roles = { "Caretaker", "Admin" };
        private static readonly string[] Bauds = { "9600", "19200", "57600", "115200" };

        private readonly ScrollFlow _flow = new ScrollFlow();
        private readonly Label _title = new Label(), _sub = new Label(), _banner = new Label();

        private RoundedPanel _cardAddRoom, _cardRooms, _cardAddCam, _cardCams, _cardAddUser, _cardUsers;
        private Label _lblRooms, _lblCams, _lblUsers;
        private DataGridView _gridRooms, _gridCams, _gridUsers;
        private TextBox _txtRoomName, _txtRoomCap, _txtCamName, _txtCamUrl, _txtUser, _txtEmail, _txtPass;
        private ComboBox _cboCamRoom, _cboCamAngle, _cboRole;

        private readonly Dictionary<string, int> _roomIds = new Dictionary<string, int>();
        private bool _isAdmin, _errorShown;

        private class Item
        {
            public string Label; public Control Control; public int Span;
            public Item(string label, Control control, int span = 1) { Label = label; Control = control; Span = span; }
        }

        public FormSetup(int userId = 0)
        {
            _userId = userId > 0 ? userId : Session.UserId;
            Text = "Setup";
            Font = new Font("Segoe UI", 10f);
            BackColor = Theme.Page;
            ForeColor = Theme.Text;
            ClientSize = new Size(1180, 760);

            BuildUi();
            Theme.Apply(this);
            StyleGrids();

            Load += (s, e) => { FitWidths(); StartUp(); };
        }
       
        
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

            _title.Text = "Setup";
            _title.Font = new Font("Segoe UI", 20f, FontStyle.Bold);
            _title.AutoSize = true;
            _title.Margin = new Padding(0, 0, 0, 8);
            _title.ForeColor = Theme.Text;
            _flow.Controls.Add(_title);

            _sub.Text = "Add rooms, then add as many cameras as each room needs, each with its own view angle.";
            _sub.Font = new Font("Segoe UI", 11f);
            _sub.AutoSize = true;
            _sub.Margin = new Padding(0, 0, 0, 16);
            _sub.ForeColor = Theme.Muted;
            _flow.Controls.Add(_sub);

            _banner.Text = "You are signed in as a Caretaker, so this page is read-only. Ask an Admin to change rooms, cameras or users.";
            _banner.AutoSize = true;
            _banner.Padding = new Padding(10);
            _banner.Margin = new Padding(0, 0, 0, 16);
            _banner.BackColor = Theme.AccentBack;
            _banner.ForeColor = Theme.AccentText;
            _banner.Visible = false;
            _flow.Controls.Add(_banner);

            // ---- rooms ----
            _txtRoomName = new TextBox();
            _txtRoomCap = new TextBox();
            _cardAddRoom = FormCard("Add room", 2,
                new[] { new Item("Room name", _txtRoomName), new Item("Capacity (chicks)", _txtRoomCap) },
                "Save", (s, e) => AddRoom());

            _gridRooms = NewGrid();
            _cardRooms = ListCard("Rooms (0)", _gridRooms, out _lblRooms);

            // ---- cameras ----
            _cboCamRoom = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            _txtCamName = new TextBox();
            _cboCamAngle = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            _cboCamAngle.Items.AddRange(Angles);
            _cboCamAngle.SelectedIndex = 0;
            _txtCamUrl = new TextBox();
            _cardAddCam = FormCard("Add camera", 3,
                new[]
                {
                    new Item("Room", _cboCamRoom), new Item("Camera name", _txtCamName), new Item("View angle", _cboCamAngle),
                    new Item("Stream address  (for example  http://192.168.1.50:81/stream  or  rtsp://user:pass@192.168.1.60:554/stream)", _txtCamUrl, 3)
                },
                "Save", (s, e) => AddCamera());

            _gridCams = NewGrid();
            _cardCams = ListCard("Cameras (0)", _gridCams, out _lblCams);

            // ---- users ----
            _txtUser = new TextBox();
            _txtEmail = new TextBox();
            _txtPass = new TextBox { UseSystemPasswordChar = true };
            _cboRole = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            _cboRole.Items.AddRange(Roles);
            _cboRole.SelectedIndex = 0;
            _cardAddUser = FormCard("Add user", 2,
                new[]
                {
                    new Item("Username", _txtUser), new Item("Email (used to send the password reset code)", _txtEmail),
                    new Item("Password (at least 6 characters)", _txtPass), new Item("Role", _cboRole)
                },
                "Save", (s, e) => AddUser());

            _gridUsers = NewGrid();
            _cardUsers = ListCard("Users (0)", _gridUsers, out _lblUsers);

            Controls.Add(_flow);
            _flow.ClientSizeChanged += (s, e) => FitWidths();   // also fires when the scroll bar appears
        }

        // a card with the labels and boxes in a table, and a Save button
        private RoundedPanel FormCard(string title, int cols, Item[] items, string buttonText, EventHandler onSave)
        {
            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = cols };
            for (int c = 0; c < cols; c++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / cols));

            int row = 0, col = 0;
            foreach (var it in items)
            {
                if (col + it.Span > cols) { row += 2; col = 0; }
                var lab = new Label { Text = it.Label, AutoSize = true, ForeColor = Theme.Muted, Margin = new Padding(0, 8, 0, 4) };
                it.Control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                it.Control.Margin = new Padding(0, 0, 14, 8);
                table.Controls.Add(lab, col, row);
                table.SetColumnSpan(lab, it.Span);
                table.Controls.Add(it.Control, col, row + 1);
                table.SetColumnSpan(it.Control, it.Span);
                col += it.Span;
                if (col >= cols) { row += 2; col = 0; }
            }
            if (col != 0) row += 2;

            var save = new PillButton { Text = buttonText, Kind = PillKind.Primary, Height = 46, Anchor = AnchorStyles.Left | AnchorStyles.Right, Margin = new Padding(0, 12, 14, 12) };
            save.Click += onSave;
            table.Controls.Add(save, 0, row);

            table.RowCount = row + 1;
            table.RowStyles.Clear();
            for (int r = 0; r <= row; r++) table.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label lbl;
            var card = NewCard(title, table, out lbl);
            card.Height = card.Padding.Vertical + 34 + table.GetPreferredSize(new Size(900, 0)).Height + 20;
            return card;
        }

        // a card with a table (grid) of what was added
        private RoundedPanel ListCard(string title, DataGridView grid, out Label lbl)
        {
            var card = NewCard(title, grid, out lbl);
            card.Height = card.Padding.Vertical + 34 + 90;
            return card;
        }

        private RoundedPanel NewCard(string title, Control content, out Label lbl)
        {
            var card = new RoundedPanel { Padding = new Padding(24, 18, 24, 18), Margin = new Padding(0, 0, 0, 16) };
            lbl = new Label
            {
                Text = title, Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = Theme.Text,
                AutoSize = false, Height = 34, Dock = DockStyle.Top, TextAlign = ContentAlignment.MiddleLeft
            };
            content.Dock = DockStyle.Fill;
            card.Controls.Add(content);   // Fill first,
            card.Controls.Add(lbl);       // then Top
            _flow.Controls.Add(card);
            return card;
        }

        private static DataGridView NewGrid()
        {
            return new DataGridView
            {
                ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false,
                MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AllowUserToResizeRows = false
            };
        }

        // the look of the lists: header and rows blend into the card, with thin lines between rows
        private void StyleGrids()
        {
            foreach (var g in new[] { _gridRooms, _gridCams, _gridUsers })
            {
                g.BackgroundColor = Theme.Card;
                g.DefaultCellStyle.BackColor = Theme.Card;
                g.DefaultCellStyle.SelectionBackColor = Theme.Card;
                g.DefaultCellStyle.SelectionForeColor = Theme.Text;
                g.DefaultCellStyle.Padding = new Padding(4, 0, 0, 0);
                g.ColumnHeadersDefaultCellStyle.BackColor = Theme.Card;
                g.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Muted;
                g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Card;
                g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Muted;
                g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
                g.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 0, 0);
                g.ColumnHeadersHeight = 38;
                g.RowTemplate.Height = 46;
                g.ScrollBars = ScrollBars.Vertical;
                g.DataBindingComplete += (s, e) => Tidy((DataGridView)s);
                g.CellFormatting += GridCellFormatting;
            }
        }

        // hide the id columns; show the room status in color
        private static void Tidy(DataGridView g)
        {
            foreach (DataGridViewColumn c in g.Columns)
                if (c.Name.EndsWith("_id")) c.Visible = false;
        }

        private void GridCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var g = (DataGridView)sender;
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return;
            string name = g.Columns[e.ColumnIndex].Name;
            string v = Convert.ToString(e.Value);
            if (name == "Status")
            {
                if (v == "Monitoring" || v == "Active") e.CellStyle.ForeColor = Theme.Good;
                else e.CellStyle.ForeColor = Theme.Muted;
            }
            else if (name == "Role" && v == "Admin") e.CellStyle.ForeColor = Theme.AccentText;
        }

        // every card is as wide as the page
        private void FitWidths()
        {
            if (_cardUsers == null) return;                      // still building
            int w = Math.Max(420, _flow.ClientSize.Width - _flow.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth);
            _sub.MaximumSize = new Size(w, 0);
            _banner.MaximumSize = new Size(w, 0);
            foreach (var c in new Control[] { _cardAddRoom, _cardRooms, _cardAddCam, _cardCams, _cardAddUser, _cardUsers })
                c.Width = w;
        }

        // =====================================================================
        //  Start up: who is logged in, then load the lists
        // =====================================================================
        private void StartUp()
        {
            try
            {
                string role = Database.GetRole(Session.UserId);
                _isAdmin = string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception ex)
            {
                _isAdmin = false;
                Warn("Could not read your role: " + ex.Message + "\r\nRun setup_page.sql in phpMyAdmin first.");
            }

            _banner.Visible = !_isAdmin;
            _cardAddRoom.Visible = _cardAddCam.Visible = _cardAddUser.Visible = _cardUsers.Visible = _isAdmin;

            if (_isAdmin)
            {
                GridActions.Attach(_gridRooms, EditRoom, DeleteRoom);
                GridActions.Attach(_gridCams, EditCamera, DeleteCamera);
                GridActions.Attach(_gridUsers, EditUser, DeleteUser);
            }
            LoadAll();
        }

        private void LoadAll()
        {
            try
            {
                LoadRooms();
                LoadCameras();
                if (_isAdmin) LoadUsers();
                _errorShown = false;
            }
            catch (Exception ex)
            {
                if (!_errorShown) { _errorShown = true; Warn("Database error: " + ex.Message); }
            }
        }

        // makes a list card exactly as tall as its rows (up to 12 rows, then it scrolls inside)
        private void SizeList(RoundedPanel card, DataGridView g, int rows)
        {
            int shown = Math.Max(1, Math.Min(12, rows));
            card.Height = card.Padding.Vertical + 34 + g.ColumnHeadersHeight + shown * g.RowTemplate.Height + 4;
        }

        private void LoadRooms()
        {
            var dt = Query(
                "SELECT r.room_id, r.room_name AS `Room name`, r.capacity AS `Capacity`, " +
                " IFNULL(NULLIF(r.arduino_port, ''), '-') AS `Arduino`, " +
                " (SELECT COUNT(*) FROM cameras c WHERE c.room_id = r.room_id) AS `Cameras`, " +
                " IF(EXISTS(SELECT 1 FROM " + BT + " b WHERE b.room_id = r.room_id AND b.status = 'Active'), 'Monitoring', 'Empty') AS `Status` " +
                "FROM rooms r WHERE r.status = 'Active' ORDER BY r.room_id DESC");
            _gridRooms.DataSource = dt;
            _lblRooms.Text = "Rooms (" + dt.Rows.Count + ")";
            SizeList(_cardRooms, _gridRooms, dt.Rows.Count);

            // the room list in the "Add camera" form
            string keep = _cboCamRoom.Text;
            _roomIds.Clear();
            _cboCamRoom.Items.Clear();
            for (int i = dt.Rows.Count - 1; i >= 0; i--)           // oldest room first
            {
                string name = Convert.ToString(dt.Rows[i]["Room name"]);
                _roomIds[name] = Convert.ToInt32(dt.Rows[i]["room_id"]);
                _cboCamRoom.Items.Add(name);
            }
            int idx = _cboCamRoom.Items.IndexOf(keep);
            if (idx >= 0) _cboCamRoom.SelectedIndex = idx;
            else if (_cboCamRoom.Items.Count > 0) _cboCamRoom.SelectedIndex = 0;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // FormSetup
            // 
            this.ClientSize = new System.Drawing.Size(278, 244);
            this.Name = "FormSetup";
            this.Load += new System.EventHandler(this.FormSetup_Load);
            this.ResumeLayout(false);

        }

        private void FormSetup_Load(object sender, EventArgs e)
        {

        }

        private void LoadCameras()
        {
            var dt = Query(
                "SELECT c.camera_id, IFNULL(r.room_name, '(deleted room)') AS `Room`, c.camera_name AS `Camera`, " +
                " c.view_angle AS `View angle`, c.stream_url AS `Stream address`, c.status AS `Status` " +
                "FROM cameras c LEFT JOIN rooms r ON r.room_id = c.room_id ORDER BY c.camera_id DESC");
            _gridCams.DataSource = dt;
            _lblCams.Text = "Cameras (" + dt.Rows.Count + ")";
            SizeList(_cardCams, _gridCams, dt.Rows.Count);
        }

        private void LoadUsers()
        {
            var dt = Query(
                "SELECT id AS user_id, username AS `Username`, email AS `Email`, role AS `Role`, " +
                " DATE_FORMAT(created_at, '%Y-%m-%d') AS `Added` FROM users ORDER BY id");
            _gridUsers.DataSource = dt;
            _lblUsers.Text = "Users (" + dt.Rows.Count + ")";
            SizeList(_cardUsers, _gridUsers, dt.Rows.Count);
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

        private int Exec(string sql, params object[] kv)
        {
            using (var con = Database.ConnectDB())
            {
                if (con == null) throw new InvalidOperationException("Could not connect to the database. Is MySQL running in XAMPP?");
                if (con.State != ConnectionState.Open) con.Open();
                using (var cmd = new MySqlCommand(sql, con))
                {
                    for (int i = 0; i + 1 < kv.Length; i += 2) cmd.Parameters.AddWithValue((string)kv[i], kv[i + 1]);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        private static string S(DataGridViewCell c) { return c.Value == null || c.Value == DBNull.Value ? "" : Convert.ToString(c.Value); }
        private void Warn(string m) { MessageBox.Show(m, "Setup", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        private void Info(string m) { MessageBox.Show(m, "Setup", MessageBoxButtons.OK, MessageBoxIcon.Information); }

        private bool Ask(string question, string title, bool warning)
        {
            return MessageBox.Show(question, title, MessageBoxButtons.YesNo,
                warning ? MessageBoxIcon.Warning : MessageBoxIcon.Question,
                warning ? MessageBoxDefaultButton.Button2 : MessageBoxDefaultButton.Button1) == DialogResult.Yes;
        }

        // =====================================================================
        //  Rooms
        // =====================================================================
        private void AddRoom()
        {
            string name = _txtRoomName.Text.Trim();
            int cap;
            if (name.Length == 0) { Warn("Enter the room name."); return; }
            if (!int.TryParse(_txtRoomCap.Text.Trim(), out cap) || cap < 1) { Warn("Capacity must be a whole number of at least 1."); return; }
            try
            {
                Exec("INSERT INTO rooms (room_name, capacity) VALUES (@n, @c)", "@n", name, "@c", cap);
                _txtRoomName.Clear(); _txtRoomCap.Clear();
                LoadAll();
            }
            catch (MySqlException ex) when (ex.Number == 1062) { Warn("A room with that name already exists (it may be archived)."); }
            catch (Exception ex) { Warn("Database error: " + ex.Message); }
        }

        private void EditRoom(DataGridViewRow row)
        {
            int id = Convert.ToInt32(row.Cells["room_id"].Value);
            string port = S(row.Cells["Arduino"]); if (port == "-") port = "";
            string baud = "9600";
            try
            {
                var b = Query("SELECT arduino_baud FROM rooms WHERE room_id = @r", "@r", id);
                if (b.Rows.Count > 0 && b.Rows[0][0] != DBNull.Value) baud = Convert.ToString(b.Rows[0][0]);
            }
            catch { }

            var ports = new List<string> { "" };
            ports.AddRange(SerialPort.GetPortNames());
            if (port.Length > 0 && !ports.Contains(port)) ports.Add(port);

            bool done = Edit("Update room", true, vals =>
            {
                int cap, baudRate;
                if (vals["name"].Length == 0) return "Enter the room name.";
                if (!int.TryParse(vals["capacity"], out cap) || cap < 1) return "Capacity must be a whole number of at least 1.";
                if (!int.TryParse(vals["baud"], out baudRate)) baudRate = 9600;
                var used = Query("SELECT IFNULL(SUM(`count`), 0) FROM " + BT + " WHERE room_id = @r AND status = 'Active'", "@r", id);
                int chicks = Convert.ToInt32(used.Rows[0][0]);
                if (cap < chicks) return "This room already has " + chicks + " chicks, so its capacity cannot be smaller than that.";
                try
                {
                    Exec("UPDATE rooms SET room_name = @n, capacity = @c, arduino_port = @p, arduino_baud = @b WHERE room_id = @r",
                         "@n", vals["name"], "@c", cap, "@p", vals["port"].Length == 0 ? (object)DBNull.Value : vals["port"], "@b", baudRate, "@r", id);
                    return null;
                }
                catch (MySqlException ex) when (ex.Number == 1062) { return "A room with that name already exists."; }
                catch (Exception ex) { return "Database error: " + ex.Message; }
            },
            new DlgField("name", "Room name", "text", S(row.Cells["Room name"]), true),
            new DlgField("capacity", "Capacity (chicks)", "text", S(row.Cells["Capacity"]), true),
            new DlgField("port", "Arduino port", "combo-edit", port, false, ports.ToArray()),
            new DlgField("baud", "Baud rate", "combo-edit", baud, false, Bauds));
            if (done) LoadAll();
        }

        private void DeleteRoom(DataGridViewRow row)
        {
            int id = Convert.ToInt32(row.Cells["room_id"].Value);
            string name = S(row.Cells["Room name"]);
            try
            {
                var counts = Query("SELECT COUNT(*) AS total, IFNULL(SUM(status = 'Active'), 0) AS active FROM " + BT + " WHERE room_id = @r", "@r", id);
                int total = Convert.ToInt32(counts.Rows[0]["total"]);
                int active = Convert.ToInt32(counts.Rows[0]["active"]);

                if (active > 0)
                {
                    Warn(name + " has chicks being monitored right now.\r\nEnd the monitoring in the Rooms screen first, then remove the room.");
                    return;
                }

                if (total == 0)
                {
                    if (!Ask("Are you sure you want to delete the room \"" + name + "\"?\r\nIts cameras are deleted too.", "Confirm delete", true)) return;
                    Exec("DELETE FROM cameras WHERE room_id = @r", "@r", id);
                    Exec("DELETE FROM rooms WHERE room_id = @r", "@r", id);
                }
                else
                {
                    if (!Ask("The room \"" + name + "\" has " + total + " finished batch(es) in its history.\r\n" +
                             "It will be hidden from the lists (archived) so the history stays.\r\n\r\nContinue?", "Confirm remove", true)) return;
                    Exec("UPDATE rooms SET status = 'Inactive' WHERE room_id = @r", "@r", id);
                }
                LoadAll();
            }
            catch (Exception ex) { Warn("Database error: " + ex.Message); }
        }

        // =====================================================================
        //  Cameras
        // =====================================================================
        private void AddCamera()
        {
            string room = _cboCamRoom.Text;
            string name = _txtCamName.Text.Trim(), url = _txtCamUrl.Text.Trim();
            if (!_roomIds.ContainsKey(room)) { Warn("Choose a room first. Add a room above if the list is empty."); return; }
            if (name.Length == 0) { Warn("Enter the camera name."); return; }
            if (url.Length == 0) { Warn("Enter the stream address."); return; }
            if (!url.Contains("://")) { Warn("The stream address should start with http:// or rtsp://"); return; }
            try
            {
                Exec("INSERT INTO cameras (room_id, camera_name, view_angle, stream_url, status) VALUES (@r, @n, @a, @u, 'Active')",
                     "@r", _roomIds[room], "@n", name, "@a", _cboCamAngle.Text, "@u", url);
                _txtCamName.Clear(); _txtCamUrl.Clear();
                LoadAll();
            }
            catch (Exception ex) { Warn("Database error: " + ex.Message); }
        }

        private void EditCamera(DataGridViewRow row)
        {
            int id = Convert.ToInt32(row.Cells["camera_id"].Value);
            var roomNames = new List<string>(_roomIds.Keys);
            string current = S(row.Cells["Room"]);
            if (!roomNames.Contains(current)) roomNames.Insert(0, current);

            bool done = Edit("Update camera", true, vals =>
            {
                int roomId;
                if (!_roomIds.TryGetValue(vals["room"], out roomId)) return "Choose a room.";
                if (vals["name"].Length == 0) return "Enter the camera name.";
                if (vals["url"].Length == 0) return "Enter the stream address.";
                if (!vals["url"].Contains("://")) return "The stream address should start with http:// or rtsp://";
                try
                {
                    Exec("UPDATE cameras SET room_id = @r, camera_name = @n, view_angle = @a, stream_url = @u, status = @s WHERE camera_id = @id",
                         "@r", roomId, "@n", vals["name"], "@a", vals["angle"], "@u", vals["url"], "@s", vals["status"], "@id", id);
                    return null;
                }
                catch (Exception ex) { return "Database error: " + ex.Message; }
            },
            new DlgField("room", "Room", "combo", current, true, roomNames.ToArray()),
            new DlgField("name", "Camera name", "text", S(row.Cells["Camera"]), true),
            new DlgField("angle", "View angle", "combo", S(row.Cells["View angle"]), false, Angles),
            new DlgField("url", "Stream address", "text", S(row.Cells["Stream address"]), true),
            new DlgField("status", "Status", "combo", S(row.Cells["Status"]), false, "Active", "Off"));
            if (done) LoadAll();
        }

        private void DeleteCamera(DataGridViewRow row)
        {
            int id = Convert.ToInt32(row.Cells["camera_id"].Value);
            if (!Ask("Are you sure you want to delete the camera \"" + S(row.Cells["Camera"]) + "\" (" + S(row.Cells["Room"]) + ")?\r\n" +
                     "Pictures it already saved stay in the Snapshots list.", "Confirm delete", true)) return;
            try
            {
                Exec("DELETE FROM cameras WHERE camera_id = @c", "@c", id);
                LoadAll();
            }
            catch (Exception ex) { Warn("Database error: " + ex.Message); }
        }

        // =====================================================================
        //  Users
        // =====================================================================
        private static bool GoodEmail(string s)
        {
            try { return new MailAddress(s.Trim()).Address == s.Trim(); }
            catch { return false; }
        }

        private void AddUser()
        {
            string user = _txtUser.Text.Trim(), email = _txtEmail.Text.Trim(), pass = _txtPass.Text;
            if (user.Length == 0) { Warn("Enter the username."); return; }
            if (!GoodEmail(email)) { Warn("Enter a valid email address."); return; }
            if (pass.Length < 6) { Warn("The password must be at least 6 characters."); return; }

            string error;
            if (Database.AddUser(user, email, pass, _cboRole.Text, out error))
            {
                _txtUser.Clear(); _txtEmail.Clear(); _txtPass.Clear(); _cboRole.SelectedIndex = 0;
                LoadAll();
            }
            else Warn(error);
        }

        private void EditUser(DataGridViewRow row)
        {
            int id = Convert.ToInt32(row.Cells["user_id"].Value);
            bool done = Edit("Update user", true, vals =>
            {
                if (!GoodEmail(vals["email"])) return "Enter a valid email address.";
                if (vals["password"].Length > 0 && vals["password"].Length < 6) return "The new password must be at least 6 characters.";
                if (id == Session.UserId && vals["role"] != "Admin") return "You cannot take the Admin role away from the account you are using.";
                string error;
                return Database.UpdateUser(id, vals["email"], vals["role"], vals["password"], out error) ? null : error;
            },
            new DlgField("username", "Username", "label", S(row.Cells["Username"])),
            new DlgField("email", "Email", "text", S(row.Cells["Email"]), true),
            new DlgField("role", "Role", "combo", S(row.Cells["Role"]), false, Roles),
            new DlgField("password", "New password", "password", "", false));
            if (done) LoadAll();
        }

        private void DeleteUser(DataGridViewRow row)
        {
            int id = Convert.ToInt32(row.Cells["user_id"].Value);
            if (id == Session.UserId) { Warn("You cannot delete the account you are logged in with."); return; }
            if (!Ask("Are you sure you want to delete the user \"" + S(row.Cells["Username"]) + "\"?\r\n" +
                     "Records this person saved stay, but \"Recorded by\" will be empty.", "Confirm delete", true)) return;
            string error;
            if (Database.DeleteUser(id, out error)) LoadAll();
            else Warn(error);
        }

        // =====================================================================
        //  A small form with the saved data, an Update button and a Yes / No question
        // =====================================================================
        private class DlgField
        {
            public string Key, Label, Kind, Value; public string[] Items; public bool Required;
            // Kind: text | password | combo | combo-edit | label
            public DlgField(string key, string label, string kind, string value, bool required = false, params string[] items)
            { Key = key; Label = label; Kind = kind; Value = value ?? ""; Required = required; Items = items; }
        }

        // apply() saves the values and returns null if it worked, or a message if it did not (the form then stays open)
        private bool Edit(string title, bool confirm, Func<Dictionary<string, string>, string> apply, params DlgField[] fields)
        {
            bool applied = false;
            using (var f = new Form
            {
                Text = title, FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, Font = Font
            })
            {
                var ctrls = new Dictionary<string, Control>();
                int y = 22;
                foreach (var d in fields)
                {
                    f.Controls.Add(new Label { Text = d.Label + (d.Required ? " *" : ""), Left = 22, Top = y + 5, Width = 150, ForeColor = Theme.Muted });
                    Control c;
                    switch (d.Kind)
                    {
                        case "password": c = new TextBox { UseSystemPasswordChar = true }; break;
                        case "label": c = new Label { Text = d.Value, ForeColor = Theme.Text, TextAlign = ContentAlignment.MiddleLeft, Height = 29 }; break;
                        case "combo":
                        case "combo-edit":
                            var cb = new ComboBox { DropDownStyle = d.Kind == "combo" ? ComboBoxStyle.DropDownList : ComboBoxStyle.DropDown };
                            cb.Items.AddRange(d.Items);
                            cb.Text = d.Value;
                            if (d.Kind == "combo" && cb.SelectedIndex < 0 && cb.Items.Count > 0) cb.SelectedIndex = 0;
                            c = cb;
                            break;
                        default: c = new TextBox { Text = d.Value }; break;
                    }
                    c.Left = 180; c.Top = y; c.Width = 330;
                    ctrls[d.Key] = c;
                    f.Controls.Add(c);
                    y += 46;
                }
                if (fields.Length > 0 && fields[fields.Length - 1].Kind == "password")
                    f.Controls.Add(new Label { Text = "Leave empty to keep the current password.", Left = 180, Top = y - 18, Width = 330, ForeColor = Theme.Muted, Font = new Font(Font.FontFamily, 8.5f) });

                var btnOk = new PillButton { Text = "Update", Kind = PillKind.Primary, Left = 180, Top = y + 14, Width = 150, Height = 40 };
                var btnNo = new PillButton { Text = "Cancel", Left = 340, Top = y + 14, Width = 170, Height = 40 };
                f.Controls.Add(btnOk);
                f.Controls.Add(btnNo);
                f.ClientSize = new Size(540, y + 76);
                f.CancelButton = btnNo;
                btnNo.Click += (s, e) => f.DialogResult = DialogResult.Cancel;

                btnOk.Click += (s, e) =>
                {
                    var vals = new Dictionary<string, string>();
                    foreach (var d in fields)
                    {
                        var c = ctrls[d.Key];
                        string v = c is TextBox ? ((TextBox)c).Text.Trim() : c is ComboBox ? ((ComboBox)c).Text.Trim() : c.Text;
                        if (d.Kind == "password") v = ((TextBox)c).Text;
                        if (d.Required && v.Length == 0) { Warn(d.Label + " is required."); return; }
                        vals[d.Key] = v;
                    }

                    // YES / NO
                    if (confirm && !Ask("Are you sure you want to update this?", "Confirm update", false)) return;

                    string problem = apply(vals);
                    if (problem != null) { Warn(problem); return; }
                    applied = true;
                    f.DialogResult = DialogResult.OK;
                };

                Theme.Apply(f);
                f.ShowDialog(this);
            }
            return applied;
        }
    }
}
