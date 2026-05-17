// Forms/DashboardForm.cs
using Antique_Collection_System.DAL;
using Antique_Collection_System.Forms;

namespace Antique_Collection_System.Forms
{
    public class DashboardForm : Form
    {
        static readonly Color BG = Color.FromArgb(18, 10, 3);
        static readonly Color SIDE = Color.FromArgb(26, 15, 5);
        static readonly Color TOP = Color.FromArgb(10, 5, 1);
        static readonly Color GOLD = Color.FromArgb(210, 162, 52);
        static readonly Color GDIM = Color.FromArgb(130, 95, 28);
        static readonly Color CREAM = Color.FromArgb(220, 196, 140);
        static readonly Color GREEN = Color.FromArgb(65, 195, 110);
        static readonly Color BLUE = Color.FromArgb(80, 150, 235);
        static readonly Color BORD = Color.FromArgb(52, 32, 8);
        static readonly Color IBGC = Color.FromArgb(38, 22, 7);
        static readonly Color REDD = Color.FromArgb(210, 70, 50);

        readonly AntiqueRepository _ar = new();
        readonly SaleRepository _sr = new();

        Panel _page = null!;
        Panel? _activeNav;

        public DashboardForm() { Shell(); Go("Dashboard"); }

        void Shell()
        {
            Text = "Antique Collection System";
            Size = new Size(1280, 780);
            MinimumSize = new Size(1024, 640);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = BG; Font = new Font("Segoe UI", 9.5f);

            // TOP BAR
            var top = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = TOP };
            top.Controls.Add(new Label { Text = "Piña Antique Collection System", Font = new Font("Segoe UI", 13f, FontStyle.Bold), ForeColor = GOLD, Bounds = new Rectangle(14, 0, 600, 52), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent, AutoSize = false });
            top.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 2, BackColor = BORD });
            Controls.Add(top);

            // SIDEBAR
            var side = new Panel { Dock = DockStyle.Left, Width = 200, BackColor = SIDE };
            side.Paint += (_, e) => { using var p = new Pen(BORD); e.Graphics.DrawLine(p, side.Width - 1, 0, side.Width - 1, side.Height); };
            side.Controls.Add(new Label { Text = "NAVIGATION", Font = new Font("Segoe UI", 7f, FontStyle.Bold), ForeColor = GDIM, Bounds = new Rectangle(14, 14, 172, 16), BackColor = Color.Transparent, AutoSize = false });

            int ny = 38;
            foreach (var pg in new[] { "🏠  Dashboard", "📦  Inventory", "➕  Add Antique", "💰  Sell Item", "📊  Sales Report" })
                SideBtn(side, pg, ref ny);
            Controls.Add(side);

            // PAGE AREA
            _page = new Panel { Dock = DockStyle.Fill, BackColor = BG };
            Controls.Add(_page);
        }

        void SideBtn(Panel side, string text, ref int y)
        {
            var row = new Panel { Bounds = new Rectangle(0, y, 200, 40), BackColor = Color.Transparent, Cursor = Cursors.Hand };
            var bar = new Panel { Bounds = new Rectangle(0, 0, 3, 40), BackColor = GOLD, Visible = false };
            var lbl = new Label { Text = text, Font = new Font("Segoe UI", 10f), ForeColor = CREAM, Bounds = new Rectangle(14, 0, 182, 40), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent, Cursor = Cursors.Hand, AutoSize = false };
            row.Controls.Add(bar); row.Controls.Add(lbl);

            void Click(object? s, EventArgs e)
            {
                if (_activeNav != null)
                {
                    _activeNav.BackColor = Color.Transparent;
                    foreach (Control c in _activeNav.Controls)
                    { if (c is Panel p && p.Width == 3) p.Visible = false; if (c is Label l) l.ForeColor = CREAM; }
                }
                row.BackColor = Color.FromArgb(40, GOLD.R, GOLD.G, GOLD.B);
                bar.Visible = true; lbl.ForeColor = GOLD; _activeNav = row;
                Go(text.Trim());
            }
            row.Click += Click; lbl.Click += Click;
            row.MouseEnter += (_, _) => { if (row != _activeNav) row.BackColor = Color.FromArgb(20, GOLD.R, GOLD.G, GOLD.B); };
            row.MouseLeave += (_, _) => { if (row != _activeNav) row.BackColor = Color.Transparent; };
            lbl.MouseEnter += (_, _) => { if (row != _activeNav) row.BackColor = Color.FromArgb(20, GOLD.R, GOLD.G, GOLD.B); };
            lbl.MouseLeave += (_, _) => { if (row != _activeNav) row.BackColor = Color.Transparent; };
            side.Controls.Add(row);
            y += 40;
        }

        void Go(string nav)
        {
            _page.SuspendLayout();
            _page.Controls.Clear();
            if (nav.Contains("Dashboard")) DashPage();
            else if (nav.Contains("Inventory")) InvPage();
            else if (nav.Contains("Add")) { new AntiqueEditForm(0).ShowDialog(this); Go("📦  Inventory"); return; }
            else if (nav.Contains("Sell")) { new SellItemForm(0).ShowDialog(this); Go("📦  Inventory"); return; }
            else if (nav.Contains("Sales")) SalesPage();
            _page.ResumeLayout(true);
        }

        // ── DASHBOARD ────────────────────────────────────────────────────────
        void DashPage()
        {
            int stock = _ar.GetAll().Count;
            decimal revenue = _sr.GetTotalRevenue();
            int today = _sr.GetSales(DateTime.Today, DateTime.Today).Count;
            string date = DateTime.Now.ToString("MMMM dd, yyyy");

            (string icon, string label, string val, Color ac)[] cards =
            [
                ("📦", "ITEMS IN STOCK", stock.ToString(),              GOLD),
                ("💰", "TOTAL REVENUE",  revenue.ToString("₱#,##0.00"), GREEN),
                ("🛒", "SALES TODAY",    today.ToString(),              BLUE),
                ("📅", "TODAY'S DATE",   date,                          CREAM),
            ];

            var lTitle = Lbl("Dashboard", new Font("Segoe UI", 17f, FontStyle.Bold), GOLD);
            var cardPanel = new Panel { BackColor = Color.Transparent };
            var lblSec = Lbl("Recent Sales", new Font("Segoe UI", 11f, FontStyle.Bold), GOLD);
            var grid = MkGrid();

            var sales = _sr.GetSales().Take(12).ToList();
            if (sales.Count > 0)
                grid.DataSource = sales.Select(s => new { Date = s.SoldAtDisplay, Item = s.AntiqueName, Qty = s.QtySold, Total = s.TotalPriceFormatted, Customer = s.CustomerName }).ToList();

            _page.Controls.AddRange(new Control[] { lTitle, cardPanel, lblSec, grid });

            void Layout()
            {
                int w = _page.Width - 40, pad = 20;
                lTitle.Bounds = new Rectangle(pad, pad, w, 34);
                cardPanel.Bounds = new Rectangle(pad, pad + 38, w, 112);
                lblSec.Bounds = new Rectangle(pad, pad + 158, w, 26);
                grid.Bounds = new Rectangle(pad, pad + 188, w, Math.Max(60, _page.Height - 210));
                DrawCards(cardPanel, cards);
            }
            _page.Resize += (_, _) => Layout();
            Layout();
        }

        static void DrawCards(Panel p, (string icon, string label, string val, Color ac)[] cards)
        {
            p.Controls.Clear();
            if (p.Width < 40) return;
            int n = cards.Length, gap = 10;
            int cw = (p.Width - gap * (n + 1)) / n;
            for (int i = 0; i < n; i++)
            {
                var (icon, label, val, ac) = cards[i]; var a = ac;
                var card = new Panel { Bounds = new Rectangle(gap + i * (cw + gap), 0, cw, p.Height - 4), BackColor = Color.FromArgb(30, 18, 5) };
                card.Paint += (_, e) =>
                {
                    using var b = new SolidBrush(a); e.Graphics.FillRectangle(b, 0, 0, 4, card.Height);
                    using var pn = new Pen(Color.FromArgb(50, a.R, a.G, a.B)); e.Graphics.DrawRectangle(pn, 0, 0, card.Width - 1, card.Height - 1);
                };
                card.Controls.Add(new Label { Text = icon, Font = new Font("Segoe UI", 18f), ForeColor = a, Bounds = new Rectangle(8, 6, 44, 44), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent });
                card.Controls.Add(new Label { Text = label, Font = new Font("Segoe UI", 7f, FontStyle.Bold), ForeColor = GDIM, Bounds = new Rectangle(56, 8, cw - 64, 18), BackColor = Color.Transparent, AutoSize = false });
                card.Controls.Add(new Label { Text = val, Font = new Font("Segoe UI", label == "TODAY'S DATE" ? 12f : 20f, FontStyle.Bold), ForeColor = a, Bounds = new Rectangle(56, 26, cw - 64, 70), BackColor = Color.Transparent, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft });
                p.Controls.Add(card);
            }
        }

        // ── INVENTORY ────────────────────────────────────────────────────────
        void InvPage()
        {
            var lTitle = Lbl("Inventory", new Font("Segoe UI", 17f, FontStyle.Bold), GOLD);
            var bar = new Panel { BackColor = Color.Transparent, Height = 44 };
            var txt = new TextBox { BackColor = IBGC, ForeColor = CREAM, Font = new Font("Segoe UI", 10f), BorderStyle = BorderStyle.FixedSingle, Location = new Point(0, 7), Size = new Size(240, 30) };
            var bS = Btn("🔍 Search", GOLD, IBGC); bS.Bounds = new Rectangle(250, 7, 96, 30);
            var bA = Btn("➕ Add", GOLD, IBGC); bA.Bounds = new Rectangle(356, 7, 86, 30);
            var bE = Btn("✏ Edit", GOLD, IBGC); bE.Bounds = new Rectangle(452, 7, 86, 30);
            var bSl = Btn("💰 Sell", GOLD, IBGC); bSl.Bounds = new Rectangle(548, 7, 86, 30);
            var bD = Btn("🗑 Delete", REDD, Color.FromArgb(65, 18, 8)); bD.Bounds = new Rectangle(644, 7, 90, 30);
            bar.Controls.AddRange(new Control[] { txt, bS, bA, bE, bSl, bD });
            var grid = MkGrid();

            _page.Controls.AddRange(new Control[] { lTitle, bar, grid });

            void Layout()
            {
                int w = _page.Width - 40, pad = 20;
                lTitle.Bounds = new Rectangle(pad, pad, w, 34);
                bar.Bounds = new Rectangle(pad, pad + 38, w, 44);
                grid.Bounds = new Rectangle(pad, pad + 86, w, Math.Max(60, _page.Height - pad - 96));
            }
            _page.Resize += (_, _) => Layout();
            Layout();

            void Load(string term = "")
            {
                grid.DataSource = _ar.GetAll(term).Select(a => new
                {
                    ID = a.AntiqueId,
                    Name = a.ItemName,
                    Category = a.Category,
                    Origin = a.Origin,
                    Era = a.Era,
                    Condition = a.ConditionTag,
                    Price = a.PriceFormatted,
                    Qty = a.Quantity,
                    Date = a.ReceivedAtDisplay
                }).ToList();
                if (grid.Columns.Contains("ID")) grid.Columns["ID"]!.Visible = false;
            }
            Load();
            bS.Click += (_, _) => Load(txt.Text);
            txt.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) Load(txt.Text); };
            bA.Click += (_, _) => { new AntiqueEditForm(0).ShowDialog(this); Load(); };
            bE.Click += (_, _) => { var id = Sel(grid); if (id < 0) return; new AntiqueEditForm(id).ShowDialog(this); Load(); };
            bSl.Click += (_, _) => { var id = Sel(grid); if (id < 0) return; new SellItemForm(id).ShowDialog(this); Load(); };
            bD.Click += (_, _) =>
            {
                var id = Sel(grid); if (id < 0) return;
                if (MessageBox.Show("Permanently delete this record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    _ar.Delete(id); Load();
            };
        }

        // ── SALES REPORT ─────────────────────────────────────────────────────
        void SalesPage()
        {
            var lTitle = Lbl("Sales Report", new Font("Segoe UI", 17f, FontStyle.Bold), GOLD);
            var bar = new Panel { BackColor = Color.Transparent, Height = 44 };
            var lblF = new Label { Text = "From:", ForeColor = GDIM, Bounds = new Rectangle(0, 12, 44, 20), BackColor = Color.Transparent };
            var dtF = new DateTimePicker { Bounds = new Rectangle(48, 7, 138, 28), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(-30) };
            var lblT = new Label { Text = "To:", ForeColor = GDIM, Bounds = new Rectangle(196, 12, 28, 20), BackColor = Color.Transparent };
            var dtT = new DateTimePicker { Bounds = new Rectangle(228, 7, 138, 28), Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            var bF = Btn("Filter", GOLD, IBGC); bF.Bounds = new Rectangle(376, 7, 86, 28);
            bar.Controls.AddRange(new Control[] { lblF, dtF, lblT, dtT, bF });
            var grid = MkGrid();
            var lblTot = new Label { Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = GOLD, BackColor = Color.FromArgb(22, 12, 3), TextAlign = ContentAlignment.MiddleRight, AutoSize = false, Padding = new Padding(0, 0, 12, 0) };

            _page.Controls.AddRange(new Control[] { lTitle, bar, grid, lblTot });

            void Layout()
            {
                int w = _page.Width - 40, h = _page.Height - 20, pad = 20;
                lTitle.Bounds = new Rectangle(pad, pad, w, 34);
                bar.Bounds = new Rectangle(pad, pad + 38, w, 44);
                int gh = Math.Max(60, h - 158);
                grid.Bounds = new Rectangle(pad, pad + 86, w, gh);
                lblTot.Bounds = new Rectangle(pad, pad + 90 + gh, w, 38);
            }
            _page.Resize += (_, _) => Layout();
            Layout();

            void Refresh()
            {
                var list = _sr.GetSales(dtF.Value, dtT.Value);
                decimal tot = _sr.GetTotalRevenue(dtF.Value, dtT.Value);
                grid.DataSource = list.Select(s => new { Date = s.SoldAtDisplay, Item = s.AntiqueName, Qty = s.QtySold, Price = s.UnitPrice.ToString("₱#,##0.00"), Total = s.TotalPriceFormatted, Customer = s.CustomerName }).ToList();
                lblTot.Text = $"TOTAL REVENUE:  {tot:₱#,##0.00}   ({list.Count} sale{(list.Count != 1 ? "s" : "")})";
            }
            bF.Click += (_, _) => Refresh();
            Refresh();
        }

        // ── HELPERS ──────────────────────────────────────────────────────────
        DataGridView MkGrid() => new DataGridView
        {
            BackgroundColor = Color.FromArgb(20, 11, 3),
            GridColor = BORD,
            ReadOnly = true,
            AllowUserToAddRows = false,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            EnableHeadersVisualStyles = false,
            BorderStyle = BorderStyle.None,
            RowTemplate = { Height = 28 },
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(40, 22, 6), ForeColor = GOLD, Font = new Font("Segoe UI", 9f, FontStyle.Bold), Padding = new Padding(4) },
            DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(22, 12, 3), ForeColor = CREAM, SelectionBackColor = Color.FromArgb(70, GOLD.R, GOLD.G, GOLD.B), SelectionForeColor = Color.White, Padding = new Padding(3) },
            AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(28, 16, 4) }
        };

        static Label Lbl(string text, Font font, Color color) =>
            new Label { Text = text, Font = font, ForeColor = color, BackColor = Color.Transparent, AutoSize = false };

        static Button Btn(string text, Color fg, Color bg)
        {
            var b = new Button { Text = text, BackColor = bg, ForeColor = fg, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5f), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderColor = Color.FromArgb(80, fg.R, fg.G, fg.B);
            return b;
        }

        static int Sel(DataGridView g)
        {
            if (g.SelectedRows.Count == 0) { MessageBox.Show("Select a row first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information); return -1; }
            return (int)g.SelectedRows[0].Cells["ID"].Value;
        }
    }
}