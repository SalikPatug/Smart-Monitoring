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


// =====================================================================
// RoundedPanel: dark card with a subtle rounded border
// =====================================================================
public class RoundedPanel : Panel
{
    public int CornerRadius { get; set; } = 22;

    public RoundedPanel()
    {
        SetStyle(ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer, true);
        BackColor = Color.FromArgb(38, 37, 34);
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        using (var path = CreateRoundPath(new Rectangle(0, 0, Width, Height), CornerRadius))
            Region = new Region(path);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using (var path = CreateRoundPath(new Rectangle(0, 0, Width - 1, Height - 1), CornerRadius))
        using (var pen = new Pen(Color.FromArgb(61, 59, 52), 1f))
            e.Graphics.DrawPath(pen, path);
    }

    internal static GraphicsPath CreateRoundPath(Rectangle r, int radius)
    {
        int d = Math.Max(2, radius * 2);
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

// =====================================================================
// ChickAnimation: a small looping chick animation (pecking + wing fluffs)
// =====================================================================
public class ChickAnimation : Control
{
    private readonly Timer _timer = new Timer { Interval = 45 };
    private double _phase;

    public ChickAnimation()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        _timer.Tick += (s, e) =>
        {
            _phase += 0.16;
            if (_phase > Math.PI * 2) _phase -= Math.PI * 2;
            Invalidate();
        };
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (Visible) _timer.Start();
        else _timer.Stop();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        float scale = Math.Min(Width / 72f, Height / 72f);
        if (scale <= 0) return;

        g.TranslateTransform((Width - 72 * scale) / 2f, (Height - 72 * scale) / 2f);
        g.ScaleTransform(scale, scale);

        // Gentle bounce, periodic peck, and quick wing fluff.
        float bounce = (float)Math.Sin(_phase * 1.4) * 1.8f;
        float peck = (float)Math.Max(0, Math.Sin(_phase * 1.4 - 0.7));
        float wing = (float)Math.Sin(_phase * 2.2);
        float headDrop = peck * 5f;

        using (var bodyBrush = new SolidBrush(Color.FromArgb(255, 190, 27)))
        using (var headBrush = new SolidBrush(Color.FromArgb(255, 207, 42)))
        using (var wingBrush = new SolidBrush(Color.FromArgb(255, 174, 22)))
        using (var beakBrush = new SolidBrush(Color.FromArgb(245, 132, 35)))
        using (var legPen = new Pen(Color.FromArgb(238, 119, 66), 3f))
        using (var eyeBrush = new SolidBrush(Color.FromArgb(65, 48, 32)))
        {
            float by = 23 + bounce;

            // Feet
            g.DrawLine(legPen, 31, 55 + bounce, 29, 62 + bounce);
            g.DrawLine(legPen, 29, 62 + bounce, 24, 62 + bounce);
            g.DrawLine(legPen, 43, 55 + bounce, 45, 62 + bounce);
            g.DrawLine(legPen, 45, 62 + bounce, 50, 62 + bounce);

            // Body
            g.FillEllipse(bodyBrush, 16, by + 13, 42, 34);

            // Wings rotate outward and back to create a fluffing motion.
            g.TranslateTransform(20, by + 29);
            g.RotateTransform(-18 - wing * 24);
            g.FillEllipse(wingBrush, -11, -7, 19, 13);
            g.ResetTransform();
            g.TranslateTransform((Width - 72 * scale) / 2f, (Height - 72 * scale) / 2f);
            g.ScaleTransform(scale, scale);
            g.TranslateTransform(53, by + 29);
            g.RotateTransform(18 + wing * 24);
            g.FillEllipse(wingBrush, -1, -7, 19, 13);
            g.ResetTransform();
            g.TranslateTransform((Width - 72 * scale) / 2f, (Height - 72 * scale) / 2f);
            g.ScaleTransform(scale, scale);

            // Head and face dip forward during the peck.
            g.FillEllipse(headBrush, 22, 4 + bounce + headDrop, 30, 29);
            g.FillEllipse(eyeBrush, 30, 16 + bounce + headDrop, 3.2f, 3.2f);
            g.FillEllipse(eyeBrush, 43, 16 + bounce + headDrop, 3.2f, 3.2f);

            PointF[] beak =
            {
                new PointF(35, 23 + bounce + headDrop),
                new PointF(42, 26 + bounce + headDrop),
                new PointF(35, 29 + bounce + headDrop)
            };
            g.FillPolygon(beakBrush, beak);

            // Tiny crest feathers
            g.FillEllipse(headBrush, 29, 1 + bounce + headDrop, 6, 8);
            g.FillEllipse(headBrush, 36, 0 + bounce + headDrop, 6, 8);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _timer.Dispose();
        base.Dispose(disposing);
    }
}

// =====================================================================
// AuthForm: Login, Register, Forgot password, Reset password (all flip)
// =====================================================================
public class AuthForm : Form
{
    private readonly RoundedPanel pnlLogin = new RoundedPanel();
    private readonly RoundedPanel pnlRegister = new RoundedPanel();
    private readonly RoundedPanel pnlForgot = new RoundedPanel();
    private readonly RoundedPanel pnlReset = new RoundedPanel();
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
        this.FormBorderStyle = FormBorderStyle.None;
        this.ControlBox = false;
        this.Text = "Account";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(27, 26, 23);
        this.Font = new Font("Segoe UI", 11f);
        this.ClientSize = new Size(400, 460);

        // Transparent form background
        this.BackColor = Color.Fuchsia;
        this.TransparencyKey = Color.Fuchsia;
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

        
    }

    // ---------------- Build panels ----------------
    private void BuildLoginPanel()
    {
        SetupPanel(pnlLogin);

        var chick = new ChickAnimation
        {
            Size = new Size(56, 56),
            Location = new Point((pnlLogin.Width - 56) / 2, 18),
            BackColor = Color.Transparent
        };

        AddTitle(pnlLogin, "Poultry Monitoring", 76, 21);
        var subtitle = new Label
        {
            Text = "Sign in to continue",
            Font = new Font("Segoe UI", 13f),
            ForeColor = Color.FromArgb(166, 160, 149),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(20, 116),
            Size = new Size(pnlLogin.Width - 40, 28)
        };

        AddLabel(pnlLogin, "Username", 151);
        SetupTextBox(txtLoginUser, 174);
        AddLabel(pnlLogin, "Password", 226);
        SetupTextBox(txtLoginPass, 249, password: true);

        SetupButton(btnLogin, "Sign in", 307, primary: true);
        

        var footer = new Label
        {
           
            Font = new Font("Segoe UI", 9f),
            ForeColor = Color.FromArgb(166, 160, 149),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(12, 410),
            Size = new Size(pnlLogin.Width - 24, 20)
        };

        // Keep account recovery and registration available without crowding the reference layout.
        lnkForgot.Text = "Forgot password?";
        lnkForgot.AutoSize = true;
        lnkForgot.LinkColor = Color.FromArgb(242, 169, 51);
        lnkForgot.Location = new Point(18, 385);

        lnkToRegister.Text = "Create an account";
        lnkToRegister.AutoSize = true;
        lnkToRegister.LinkColor = Color.FromArgb(242, 169, 51);
        lnkToRegister.Location = new Point(pnlLogin.Width - 145, 385);
        footer.Location = new Point(12, 414);
        footer.Size = new Size(pnlLogin.Width - 24, 20);

        pnlLogin.Controls.AddRange(new Control[]
        {
            chick, subtitle, txtLoginUser, txtLoginPass, btnLogin,
            lnkForgot, lnkToRegister, footer
        });
    }


    private void BuildRegisterPanel()
    {
        SetupPanel(pnlRegister);

        AddTitle(pnlRegister, "Create account", 25, 22);

        AddLabel(pnlRegister, "Username", 95);
        SetupTextBox(txtRegUser, 118);

        AddLabel(pnlRegister, "Email", 170);
        SetupTextBox(txtRegEmail, 193);

        AddLabel(pnlRegister, "Password", 245);
        SetupTextBox(txtRegPass, 268, password: true);

        // Registration button
        SetupButton(btnRegister, "Register", 326, primary: true);

        lnkToLogin.Text = "Already have an account? Sign in";
        lnkToLogin.AutoSize = true;
        lnkToLogin.LinkColor = Color.FromArgb(242, 169, 51);
        lnkToLogin.Location = new Point(75, 390);

        pnlRegister.Controls.AddRange(new Control[]
        {
        txtRegUser,
        txtRegEmail,
        txtRegPass,
        btnRegister,
        lnkToLogin
        });
    }


    private void BuildForgotPanel()
    {
        SetupPanel(pnlForgot);
        AddTitle(pnlForgot, "Forgot password", 40, 22);

        var explanation = new Label
        {
            Text = "Enter your account email and we'll send you a verification code.",
            Font = new Font("Segoe UI", 11f),
            ForeColor = Color.FromArgb(166, 160, 149),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(25, 110),
            Size = new Size(pnlForgot.Width - 50, 58)
        };

        AddLabel(pnlForgot, "Email", 205);
        SetupTextBox(txtForgotEmail, 228);
        SetupButton(btnSendCode, "Send code", 290, primary: true);

        lnkForgotBack.Text = "Back to sign in";
        lnkForgotBack.AutoSize = true;
        lnkForgotBack.LinkColor = Color.FromArgb(242, 169, 51);
        lnkForgotBack.Location = new Point(30, 350);

        pnlForgot.Controls.AddRange(new Control[]
        {
            explanation, txtForgotEmail, btnSendCode, lnkForgotBack
        });
    }

    private void BuildResetPanel()
    {
        SetupPanel(pnlReset);
        AddTitle(pnlReset, "Reset password", 25, 22);

        AddLabel(pnlReset, "Verification code", 95);
        SetupTextBox(txtCode, 118);
        txtCode.MaxLength = 6;
        AddLabel(pnlReset, "New password", 170);
        SetupTextBox(txtNewPass, 193, password: true);
        AddLabel(pnlReset, "Confirm password", 245);
        SetupTextBox(txtConfirmPass, 268, password: true);
        SetupButton(btnReset, "Reset password", 326, primary: true);

        lnkResetBack.Text = "Back to sign in";
        lnkResetBack.AutoSize = true;
        lnkResetBack.LinkColor = Color.FromArgb(242, 169, 51);
        lnkResetBack.Location = new Point(30, 385);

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
            MessageBox.Show("Please enter your username and password.","Invalid",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            return;
        }

        if (Database.Login(txtLoginUser.Text, txtLoginPass.Text, out string error))
        {
            Session.Username = txtLoginUser.Text.Trim();   // remembers who logged in

            txtLoginUser.Clear();
            txtLoginPass.Clear();

            Hide();                                        // hide the login form
            var main = new Main();                         // <- change to your form's name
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
            MessageBox.Show(error);
    }

    private void BtnRegister_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtRegUser.Text) ||
            string.IsNullOrWhiteSpace(txtRegEmail.Text) ||
            string.IsNullOrEmpty(txtRegPass.Text))
        {
            MessageBox.Show("Please fill in all fields.","Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!IsValidEmail(txtRegEmail.Text))
        {
            MessageBox.Show("Please enter a valid email address.","Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (txtRegPass.Text.Length < 6)
        {
            MessageBox.Show("Password must be at least 6 characters.","Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (Database.Register(txtRegUser.Text, txtRegEmail.Text, txtRegPass.Text, out string error))
        {
            MessageBox.Show("Account created! You can log in now.","Successfully created", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            txtRegUser.Clear(); txtRegEmail.Clear(); txtRegPass.Clear();
            _flip.Flip(pnlRegister, pnlLogin);
        }
        else
            MessageBox.Show(error);
    }

    // Step 1: create a code and email it
    private async void BtnSendCode_Click(object sender, EventArgs e)
    {
        string email = txtForgotEmail.Text.Trim();
        if (!IsValidEmail(email))
        {
            MessageBox.Show("Please enter a valid email address.","Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            MessageBox.Show(error);
            return;
        }

        // Same message whether or not the email exists, so nobody can probe for accounts
        MessageBox.Show("If that email is registered, a 6-digit code has been sent. It expires in 10 minutes.","", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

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
            MessageBox.Show("Please fill in all fields.","Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (txtNewPass.Text.Length < 6)
        {
            MessageBox.Show("Password must be at least 6 characters.","Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (txtNewPass.Text != txtConfirmPass.Text)
        {
            MessageBox.Show("Passwords do not match.","Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (Database.ResetPassword(_resetEmail, txtCode.Text, txtNewPass.Text, out string error))
        {
            MessageBox.Show("Password changed! You can log in with your new password.","Successfully updated", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtForgotEmail.Clear(); txtCode.Clear(); txtNewPass.Clear(); txtConfirmPass.Clear();
            _flip.Flip(pnlReset, pnlLogin);
        }
        else
            MessageBox.Show(error);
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
    private static void SetupPanel(RoundedPanel p)
    {
        p.Location = new Point(20, 10);
        p.Size = new Size(360, 440);
        p.BackColor = Color.FromArgb(38, 37, 34);
        p.Padding = new Padding(0);
        p.CornerRadius = 20;
    }

    private static void AddTitle(Panel p, string text, int y, float fontSize)
    {
        p.Controls.Add(new Label
        {
            Text = text,
            Font = new Font("Segoe UI", fontSize, FontStyle.Bold),
            ForeColor = Color.FromArgb(246, 242, 232),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(18, y),
            Size = new Size(p.Width - 36, 44)
        });
    }

    private static void AddLabel(Panel p, string text, int y)
    {
        p.Controls.Add(new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 12f),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(174, 168, 157),
            Location = new Point(30, y),
            Size = new Size(p.Width - 60, 24)
        });
    }

    private static void SetupTextBox(TextBox t, int y, bool password = false)
    {
        t.Location = new Point(30, y);
        t.Size = new Size(300, 42);
        t.Multiline = false;
        t.Font = new Font("Segoe UI", 12f);
        t.BackColor = Color.FromArgb(27, 26, 23);
        t.ForeColor = Color.FromArgb(246, 242, 232);
        t.BorderStyle = BorderStyle.FixedSingle;

        if (password)
        {
            t.Multiline = false;
            t.UseSystemPasswordChar = false;
            t.PasswordChar = '*';
        }
    }

    private static void SetupButton(Button b, string text, int y, bool primary)
    {
        b.Text = text;
        b.Location = new Point(30, y);
        b.Size = new Size(300, 46);
        b.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = primary ? 0 : 1;
        b.FlatAppearance.BorderColor = Color.FromArgb(61, 59, 52);
        b.BackColor = primary
            ? Color.FromArgb(242, 169, 51)
            : Color.FromArgb(38, 37, 34);
        b.ForeColor = primary
            ? Color.FromArgb(28, 25, 20)
            : Color.FromArgb(246, 242, 232);
        b.Cursor = Cursors.Hand;
    }
}
