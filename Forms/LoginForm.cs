using Antique_Collection_System.Forms;
// Forms/LoginForm.cs
// Philippine-themed login screen

using Antique_Collection_System.DAL;
using System;

namespace Antique_Collection_System.Forms
{
    public class LoginForm : Form
    {
        // ── Controls ──────────────────────────────────────────────────────────
        private Panel _pnlCard = null!;
        private PictureBox _pbxLogo = null!;
        private Label _lblTitle = null!;
        private Label _lblSub = null!;
        private Label _lblUser = null!;
        private TextBox _txtUsername = null!;
        private Label _lblPass = null!;
        private TextBox _txtPassword = null!;
        private CheckBox _chkShow = null!;
        private Button _btnLogin = null!;
        private Label _lblError = null!;
        private Label _lblFooter = null!;

        private readonly UserRepository _userRepo = new();

        // ── Colors ────────────────────────────────────────────────────────────
        private static readonly Color BgTop = Color.FromArgb(26, 15, 5);
        private static readonly Color BgBot = Color.FromArgb(60, 30, 0);
        private static readonly Color Gold = Color.FromArgb(204, 153, 51);
        private static readonly Color CardBg = Color.FromArgb(38, 20, 5);
        private static readonly Color InputBg = Color.FromArgb(50, 30, 8);
        private static readonly Color InputFg = Color.FromArgb(240, 220, 170);

        public LoginForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            // ── Form ──────────────────────────────────────────────────────────
            Text = "Pina Antique — Login";
            Size = new Size(480, 640);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = BgTop;
            Font = new Font("Segoe UI", 9.5f);

            // Gradient background via Paint
            Paint += (_, e) =>
            {
                using var br = new System.Drawing.Drawing2D.LinearGradientBrush(
                    ClientRectangle, BgTop, BgBot,
                    System.Drawing.Drawing2D.LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(br, ClientRectangle);
            };

            // ── Gold accent bar at top ────────────────────────────────────────
            var topBar = new Panel { Dock = DockStyle.Top, Height = 6, BackColor = Gold };
            Controls.Add(topBar);

            // ── Card ──────────────────────────────────────────────────────────
            _pnlCard = new Panel
            {
                Size = new Size(380, 490),
                BackColor = CardBg,
                Location = new Point(50, 60)
            };
            _pnlCard.Paint += (_, e) =>
            {
                // Rounded border effect
                using var pen = new Pen(Color.FromArgb(120, Gold.R, Gold.G, Gold.B), 1.5f);
                e.Graphics.DrawRectangle(pen, 0, 0, _pnlCard.Width - 1, _pnlCard.Height - 1);
            };
            Controls.Add(_pnlCard);

            int y = 30;

            // Logo placeholder (Burnay jar ASCII art as label)
            _lblTitle = new Label
            {
                Text = "Antique Collection Shop",
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = Gold,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, y, 380, 50)
            };
            _pnlCard.Controls.Add(_lblTitle);
            y += 55;

            _lblSub = new Label
            {
                Text = "COLLECTION SYSTEM",
                Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                ForeColor = Color.FromArgb(180, 150, 80),
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, y, 380, 20),
                Padding = new Padding(0)
            };
            _pnlCard.Controls.Add(_lblSub);
            y += 30;

            // Divider
            var div = new Panel { Bounds = new Rectangle(40, y, 300, 1), BackColor = Color.FromArgb(80, Gold.R, Gold.G, Gold.B) };
            _pnlCard.Controls.Add(div);
            y += 20;

            // Username
            AddLabel(_pnlCard, "Username", 30, y, out _lblUser);
            y += 22;
            _txtUsername = AddTextBox(_pnlCard, 30, y, "Username");
            y += 50;

            // Password
            AddLabel(_pnlCard, "Password", 30, y, out _lblPass);
            y += 22;
            _txtPassword = AddTextBox(_pnlCard, 30, y, "Password", isPassword: true);
            y += 45;

            // Show password checkbox
            _chkShow = new CheckBox
            {
                Text = "Show Password",
                ForeColor = Color.FromArgb(170, 140, 70),
                Bounds = new Rectangle(30, y, 160, 22),
                BackColor = Color.Transparent
            };
            _chkShow.CheckedChanged += (_, _) =>
                _txtPassword.PasswordChar = _chkShow.Checked ? '\0' : '●';
            _pnlCard.Controls.Add(_chkShow);
            y += 40;

            // Error label
            _lblError = new Label
            {
                Text = "",
                ForeColor = Color.FromArgb(220, 80, 60),
                Bounds = new Rectangle(30, y, 320, 22),
                Font = new Font("Segoe UI", 9f),
                BackColor = Color.Transparent
            };
            _pnlCard.Controls.Add(_lblError);
            y += 30;

            // Login button
            _btnLogin = new Button
            {
                Text = "LOGIN",
                Bounds = new Rectangle(30, y, 320, 46),
                BackColor = Gold,
                ForeColor = Color.FromArgb(20, 10, 0),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnLogin.FlatAppearance.BorderSize = 0;
            _btnLogin.Click += BtnLogin_Click;
            _pnlCard.Controls.Add(_btnLogin);

            // Footer
            _lblFooter = new Label
            {
                Text = "© 2026 Antique Collection Shop  •  Cebu, Philippines",
                ForeColor = Color.FromArgb(100, 80, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 580, 480, 30),
                Font = new Font("Segoe UI", 8f),
                BackColor = Color.Transparent
            };
            Controls.Add(_lblFooter);

            // Allow Enter key on password
            _txtPassword.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) BtnLogin_Click(null!, null!); };
            _txtUsername.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) _txtPassword.Focus(); };
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            _lblError.Text = "";
            string user = _txtUsername.Text.Trim();
            string pass = _txtPassword.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                _lblError.Text = " Please enter username and password.";
                return;
            }

            _btnLogin.Enabled = false;
            _btnLogin.Text = "Verifying…";

            try
            {
                var loggedUser = _userRepo.Login(user, pass);
                if (loggedUser == null)
                {
                    _lblError.Text = " Invalid username or password.";
                    _txtPassword.Clear();
                    _txtPassword.Focus();
                    return;
                }

                Session.Login(loggedUser);
                _userRepo.Log(loggedUser.UserId, "LOGIN", $"User '{user}' logged in.");

                var dashboard = new DashboardForm();
                dashboard.FormClosed += (_, _) => Application.Exit();
                dashboard.Show();
                Hide();
            }
            catch (Exception ex)
            {
                _lblError.Text = $" DB Error: {ex.Message}";
            }
            finally
            {
                _btnLogin.Enabled = true;
                _btnLogin.Text = "LOGIN";
            }
        }

        // ── UI builder helpers ────────────────────────────────────────────────

        private static void AddLabel(Control parent, string text, int x, int y, out Label lbl)
        {
            lbl = new Label
            {
                Text = text,
                ForeColor = Color.FromArgb(180, 150, 80),
                Bounds = new Rectangle(x, y, 200, 18),
                Font = new Font("Segoe UI", 8.5f),
                BackColor = Color.Transparent
            };
            parent.Controls.Add(lbl);
        }

        private static TextBox AddTextBox(Control parent, int x, int y, string placeholder, bool isPassword = false)
        {
            var tb = new TextBox
            {
                Bounds = new Rectangle(x, y, 320, 34),
                BackColor = Color.FromArgb(50, 30, 8),
                ForeColor = Color.FromArgb(240, 220, 170),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10f),
                PasswordChar = isPassword ? '●' : '\0',
                Text = placeholder,
               
            };

            tb.GotFocus += (_, _) => { if (tb.ForeColor == Color.FromArgb(120, 100, 50)) { tb.Text = ""; tb.ForeColor = Color.FromArgb(240, 220, 170); } };
            tb.LostFocus += (_, _) => { if (string.IsNullOrEmpty(tb.Text)) { tb.Text = placeholder; tb.ForeColor = Color.FromArgb(120, 100, 50); } };

            parent.Controls.Add(tb);
            return tb;
        }
    }
}