using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Smart_Monitoring;
public class FlipOverlay : Control
{
    private Bitmap _from, _to;
    private double _t;
    private readonly Timer _timer = new Timer { Interval = 15 };
    private DateTime _start;
    private Action _onDone;

    public int DurationMs { get; set; } = 450;
    public bool IsFlipping => _timer.Enabled;

    public FlipOverlay()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer, true);
        Visible = false;
        _timer.Tick += (s, e) => Step();
    }

    public void Flip(Control from, Control to)
    {
        if (IsFlipping || from == to) return;

        _from?.Dispose();
        _to?.Dispose();
        _from = Snapshot(from);

        bool wasVisible = to.Visible;
        to.Visible = true;
        _to = Snapshot(to);
        to.Visible = wasVisible;

        Bounds = from.Bounds;
        BackColor = from.Parent?.BackColor ?? SystemColors.Control;
        from.Visible = false;
        to.Visible = false;
        Visible = true;
        BringToFront();

        _onDone = () =>
        {
            to.Visible = true;
            to.BringToFront();
        };

        _t = 0;
        _start = DateTime.Now;
        _timer.Start();
    }

    private static Bitmap Snapshot(Control c)
    {
        var bmp = new Bitmap(c.Width, c.Height);
        c.DrawToBitmap(bmp, new Rectangle(Point.Empty, c.Size));
        return bmp;
    }

    private void Step()
    {
        _t = (DateTime.Now - _start).TotalMilliseconds / DurationMs;
        if (_t >= 1)
        {
            _t = 1;
            _timer.Stop();
            Visible = false;
            _onDone?.Invoke();
            return;
        }
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);
        if (_from == null || _to == null) return;

        Bitmap img = _t < 0.5 ? _from : _to;
        double scale = Math.Abs(Math.Cos(_t * Math.PI));
        int w = Math.Max(1, (int)(Width * scale));
        int x = (Width - w) / 2;

        g.InterpolationMode = InterpolationMode.HighQualityBilinear;
        g.DrawImage(img, new Rectangle(x, 0, w, Height));
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Dispose();
            _from?.Dispose();
            _to?.Dispose();
        }
        base.Dispose(disposing);
    }
}


public class AuthForm : Form
{
    private readonly Panel pnlLogin = new Panel();
    private readonly Panel pnlRegister = new Panel();
    private readonly Panel pnlForgot = new Panel();
    private readonly Panel pnlReset = new Panel();
    private readonly FlipOverlay _flip = new FlipOverlay();

    // Login
    private readonly TextBox txtLoginUser = new TextBox();
    private readonly TextBox txtLoginPass = new TextBox();
    private readonly Button btnLogin = new Button();
    private readonly LinkLabel lnkForgot = new LinkLabel();
    private readonly LinkLabel lnkToRegister = new LinkLabel();

    // Register
    private readonly TextBox txtRegUser = new TextBox();
    private readonly TextBox txtRegEmail = new TextBox();
    private readonly TextBox txtRegPass = new TextBox();
    private readonly Button btnRegister = new Button();
    private readonly LinkLabel lnkToLogin = new LinkLabel();

    // Forgot password (step 1: enter email)
    private readonly TextBox txtForgotEmail = new TextBox();
    private readonly Button btnSendCode = new Button();
    private readonly LinkLabel lnkForgotBack = new LinkLabel();

    // Reset password (step 2: enter code + new password)
    private readonly TextBox txtCode = new TextBox();
    private readonly TextBox txtNewPass = new TextBox();
    private readonly TextBox txtConfirmPass = new TextBox();
    private readonly Button btnReset = new Button();
    private readonly LinkLabel lnkResetBack = new LinkLabel();

    private string _resetEmail = "";

    public AuthForm()
    {
        Text = "Account";
        ClientSize = new Size(400, 460);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.None;
        BackColor = Color.FromArgb(235, 238, 243);
        Font = new Font("Segoe UI", 10f);

        BuildLoginPanel();
        BuildRegisterPanel();
        BuildForgotPanel();
        BuildResetPanel();

        Controls.AddRange(new Control[] { pnlLogin, pnlRegister, pnlForgot, pnlReset, _flip });

        pnlLogin.Visible = true;
        pnlRegister.Visible = false;
        pnlForgot.Visible = false;
        pnlReset.Visible = false;

        // Flip navigation
        lnkToRegister.LinkClicked += (s, e) => _flip.Flip(pnlLogin, pnlRegister);
        lnkToLogin.LinkClicked    += (s, e) => _flip.Flip(pnlRegister, pnlLogin);
        lnkForgot.LinkClicked     += (s, e) => _flip.Flip(pnlLogin, pnlForgot);
        lnkForgotBack.LinkClicked += (s, e) => _flip.Flip(pnlForgot, pnlLogin);
        lnkResetBack.LinkClicked  += (s, e) => _flip.Flip(pnlReset, pnlLogin);

        // Actions
        btnLogin.Click    += BtnLogin_Click;
        btnRegister.Click += BtnRegister_Click;
        btnSendCode.Click += BtnSendCode_Click;
        btnReset.Click    += BtnReset_Click;

        AcceptButton = btnLogin;

        // Close button (the form has no title bar)
        var btnClose = new Label
        {
            Text = "✕",
            AutoSize = true,
            Cursor = Cursors.Hand,
            ForeColor = Color.DimGray,
            Location = new Point(ClientSize.Width - 30, 8)
        };
        btnClose.Click += (s, e) => Application.Exit();
        Controls.Add(btnClose);
        btnClose.BringToFront();
    }

    // ---------------- Build panels ----------------
    private void BuildLoginPanel()
    {
        SetupPanel(pnlLogin);
        AddTitle(pnlLogin, "Log in");

        AddLabel(pnlLogin, "Username", 90);
        SetupTextBox(txtLoginUser, 115);

        AddLabel(pnlLogin, "Password", 160);
        SetupTextBox(txtLoginPass, 185, password: true);

        SetupButton(btnLogin, "Log in", 240);

        lnkForgot.Text = "Forgot password?";
        lnkForgot.AutoSize = true;
        lnkForgot.Location = new Point(95, 295);

        lnkToRegister.Text = "Create an account";
        lnkToRegister.AutoSize = true;
        lnkToRegister.Location = new Point(88, 325);

        pnlLogin.Controls.AddRange(new Control[]
        {
            txtLoginUser, txtLoginPass, btnLogin, lnkForgot, lnkToRegister
        });
    }

    private void BuildRegisterPanel()
    {
        SetupPanel(pnlRegister);
        AddTitle(pnlRegister, "Create account");

        AddLabel(pnlRegister, "Username", 75);
        SetupTextBox(txtRegUser, 98);

        AddLabel(pnlRegister, "Email", 140);
        SetupTextBox(txtRegEmail, 163);

        AddLabel(pnlRegister, "Password", 205);
        SetupTextBox(txtRegPass, 228, password: true);

        SetupButton(btnRegister, "Register", 285);

        lnkToLogin.Text = "Back to login";
        lnkToLogin.AutoSize = true;
        lnkToLogin.Location = new Point(105, 345);

        pnlRegister.Controls.AddRange(new Control[]
        {
            txtRegUser, txtRegEmail, txtRegPass, btnRegister, lnkToLogin
        });
    }

    private void BuildForgotPanel()
    {
        SetupPanel(pnlForgot);
        AddTitle(pnlForgot, "Forgot password");

        AddLabel(pnlForgot, "Enter your account email and we'll", 80);
        AddLabel(pnlForgot, "send you a verification code.", 102);

        AddLabel(pnlForgot, "Email", 145);
        SetupTextBox(txtForgotEmail, 168);

        SetupButton(btnSendCode, "Send code", 225);

        lnkForgotBack.Text = "Back to login";
        lnkForgotBack.AutoSize = true;
        lnkForgotBack.Location = new Point(105, 290);

        pnlForgot.Controls.AddRange(new Control[]
        {
            txtForgotEmail, btnSendCode, lnkForgotBack
        });
    }

    private void BuildResetPanel()
    {
        SetupPanel(pnlReset);
        AddTitle(pnlReset, "Reset password");

        AddLabel(pnlReset, "Verification code", 75);
        SetupTextBox(txtCode, 98);
        txtCode.MaxLength = 6;

        AddLabel(pnlReset, "New password", 140);
        SetupTextBox(txtNewPass, 163, password: true);

        AddLabel(pnlReset, "Confirm password", 205);
        SetupTextBox(txtConfirmPass, 228, password: true);

        SetupButton(btnReset, "Reset password", 285);

        lnkResetBack.Text = "Back to login";
        lnkResetBack.AutoSize = true;
        lnkResetBack.Location = new Point(105, 345);

        pnlReset.Controls.AddRange(new Control[]
        {
            txtCode, txtNewPass, txtConfirmPass, btnReset, lnkResetBack
        });
    }

    // ---------------- Handlers ----------------
    private void BtnLogin_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtLoginUser.Text) || string.IsNullOrEmpty(txtLoginPass.Text))
        {
            MessageBox.Show("Please enter your username and password.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (Database.Login(txtLoginUser.Text, txtLoginPass.Text, out string error))
        {
            Session.Username = txtLoginUser.Text.Trim();   // remembers who logged in

            txtLoginUser.Clear();
            txtLoginPass.Clear();

            Hide();                                        // hide the login form
            var main = new Main();                        
            main.FormClosed += (s, args) =>
            {
                if (Session.LoggingOut)
                {
                    Session.Clear();
                    Show();                                // back to the login screen
                }
                else
                    Application.Exit();                    // closed with the X: quit the app
            };
            main.Show();
        }
        else
            MessageBox.Show(error,"Warning",MessageBoxButtons.OK,MessageBoxIcon.Warning);
    }

    private void BtnRegister_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtRegUser.Text) ||
            string.IsNullOrWhiteSpace(txtRegEmail.Text) ||
            string.IsNullOrEmpty(txtRegPass.Text))
        {
            MessageBox.Show("Please fill in all fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!IsValidEmail(txtRegEmail.Text))
        {
            MessageBox.Show("Please enter a valid email address.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (txtRegPass.Text.Length < 6)
        {
            MessageBox.Show("Password must be at least 6 characters.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (Database.Register(txtRegUser.Text, txtRegEmail.Text, txtRegPass.Text, out string error))
        {
            MessageBox.Show("Account created! You can log in now.", "Successfully created", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            txtRegUser.Clear(); txtRegEmail.Clear(); txtRegPass.Clear();
            _flip.Flip(pnlRegister, pnlLogin);
        }
        else
            MessageBox.Show(error, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    // Step 1: create a code and email it
    private async void BtnSendCode_Click(object sender, EventArgs e)
    {
        string email = txtForgotEmail.Text.Trim();
        if (!IsValidEmail(email))
        {
            MessageBox.Show("Please enter a valid email address.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnSendCode.Enabled = false;
        btnSendCode.Text = "Sending...";

        string code = null, error = null;
        try
        {
            // run on a background thread so the form doesn't freeze
            await Task.Run(() =>
            {
                code = Database.CreateResetCode(email, out error);
                if (code != null)
                    EmailService.SendCode(email, code);
            });
        }
        catch (Exception ex)
        {
            error = "Could not send the email: " + ex.Message;
        }
        finally
        {
            btnSendCode.Enabled = true;
            btnSendCode.Text = "Send code";
        }

        if (error != null)
        {
            MessageBox.Show(error, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Same message whether or not the email exists, so nobody can probe for accounts
        MessageBox.Show("A 6-digit code has been sent. It expires in 10 minutes.", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

        _resetEmail = email;
        txtCode.Clear(); txtNewPass.Clear(); txtConfirmPass.Clear();
        _flip.Flip(pnlForgot, pnlReset);
    }

    // Step 2: check the code and save the new password
    private void BtnReset_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtCode.Text) ||
            string.IsNullOrEmpty(txtNewPass.Text) ||
            string.IsNullOrEmpty(txtConfirmPass.Text))
        {
            MessageBox.Show("Please fill in all fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (txtNewPass.Text.Length < 6)
        {
            MessageBox.Show("Password must be at least 6 characters.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (txtNewPass.Text != txtConfirmPass.Text)
        {
            MessageBox.Show("Passwords do not match.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (Database.ResetPassword(_resetEmail, txtCode.Text, txtNewPass.Text, out string error))
        {
            MessageBox.Show("Password changed! You can log in with your new password.");
            txtForgotEmail.Clear(); txtCode.Clear(); txtNewPass.Clear(); txtConfirmPass.Clear();
            _flip.Flip(pnlReset, pnlLogin);
        }
        else
            MessageBox.Show(error, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private static bool IsValidEmail(string s)
    {
        try { return new MailAddress(s.Trim()).Address == s.Trim(); }
        catch { return false; }
    }

    // ---------------- Drag the borderless window ----------------
    [DllImport("user32.dll")] private static extern bool ReleaseCapture();
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left)
        {
            ReleaseCapture();
            SendMessage(Handle, 0xA1, 0x2, 0);
        }
    }

    // ---------------- UI helpers ----------------
    private static void SetupPanel(Panel p)
    {
        p.Location = new Point(50, 40);
        p.Size = new Size(300, 380);
        p.BackColor = Color.White;
        p.BorderStyle = BorderStyle.None;
    }

    private static void AddTitle(Panel p, string text)
    {
        p.Controls.Add(new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 16f, FontStyle.Bold),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(0, 20),
            Size = new Size(p.Width, 40)
        });
    }

    private static void AddLabel(Panel p, string text, int y)
    {
        p.Controls.Add(new Label
        {
            Text = text,
            AutoSize = true,
            ForeColor = Color.DimGray,
            Location = new Point(30, y)
        });
    }

    private static void SetupTextBox(TextBox t, int y, bool password = false)
    {
        t.Location = new Point(30, y);
        t.Size = new Size(238, 27);
        t.UseSystemPasswordChar = password;
    }

    private static void SetupButton(Button b, string text, int y)
    {
        b.Text = text;
        b.Location = new Point(30, y);
        b.Size = new Size(238, 38);
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 0;
        b.BackColor = Color.FromArgb(52, 120, 246);
        b.ForeColor = Color.White;
        b.Cursor = Cursors.Hand;
    }
}
