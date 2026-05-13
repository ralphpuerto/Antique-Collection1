// Forms/DashboardForm.cs
// Main navigation hub after login

using Antique_Collection_System.Forms;
using Antique_Collection_System.DAL;
using Antique_Collection_System.Models;
using Antique_Collection_System;

namespace Antique_Collection_System.Forms
{
    public class DashboardForm : Form
    {
        // ── Colors ────────────────────────────────────────────────────────────
        private static readonly Color Dark = Color.FromArgb(20, 10, 2);
        private static readonly Color Panel1 = Color.FromArgb(35, 18, 4);
        private static readonly Color Gold = Color.FromArgb(204, 153, 51);
        private static readonly Color GoldDim = Color.FromArgb(130, 95, 25);
        private static readonly Color White80 = Color.FromArgb(220, 200, 155);

        private readonly AntiqueRepository _antiqueRepo = new();
        private readonly SaleRepository _saleRepo = new();
        private readonly UserRepository _userRepo = new();

        // ── Main panels ───────────────────────────────────────────────────────
        private Panel _sidebar = null!;
        private Panel _content = null!;
        private Label _lblTitle = null!;
        private Panel _activeBtn = null!;

        public DashboardForm()
        {
            BuildUI();
            LoadDashboardCards();
        }

        private void BuildUI()
        {
            Text = "Piña Antique Collection System";
            Size = new Size(1200, 760);
            MinimumSize = new Size(1000, 640);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Dark;
            Font = new Font("Segoe UI", 9.5f);

            // ── TOP BAR ───────────────────────────────────────────────────────
            var topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.FromArgb(15, 7, 0)
            };
            Controls.Add(topBar);

            var lblApp = new Label
            {
                Text = "🏺  Piña Antique Collection System",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Gold,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Bounds = new Rectangle(16, 0, 450, 56),
                BackColor = Color.Transparent
            };
            topBar.Controls.Add(lblApp);

            var lblUser = new Label
            {
                Text = $"👤  {Session.CurrentUser?.FullName}  [{Session.CurrentUser?.Role}]",
                Font = new Font("Segoe UI", 9f),
                ForeColor = GoldDim,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Bounds = new Rectangle(topBar.Width - 340, 0, 310, 56),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.Transparent
            };
            topBar.Controls.Add(lblUser);

            var btnLogout = new Button
            {
                Text = "Logout",
                Bounds = new Rectangle(topBar.Width - 100, 12, 80, 32),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(80, 40, 5),
                ForeColor = Gold,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5f),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderColor = GoldDim;
            btnLogout.Click += (_, _) =>
            {
                _userRepo.Log(Session.CurrentUser?.UserId, "LOGOUT", "User logged out.");
                Session.Logout();
                new LoginForm().Show();
                Close();
            };
            topBar.Controls.Add(btnLogout);

            var topBorder = new Panel { Dock = DockStyle.Bottom, Height = 2, BackColor = Color.FromArgb(80, Gold.R, Gold.G, Gold.B) };
            topBar.Controls.Add(topBorder);

            // ── SIDEBAR ───────────────────────────────────────────────────────
            _sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 210,
                BackColor = Panel1
            };
            Controls.Add(_sidebar);

            var sideTitle = new Label
            {
                Text = "NAVIGATION",
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = GoldDim,
                Bounds = new Rectangle(16, 18, 180, 20),
                BackColor = Color.Transparent
            };
            _sidebar.Controls.Add(sideTitle);

            string[] navItems = { "🏠  Dashboard", "📦  Inventory", "➕  Add Antique", "💰  Sell Item", "📊  Sales Report" };
            if (Session.IsAdmin) navItems = [.. navItems, "👥  Manage Users"];

            int ny = 48;
            foreach (var item in navItems)
            {
                AddNavButton(item, ny);
                ny += 50;
            }

            // ── CONTENT AREA ──────────────────────────────────────────────────
            _content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Dark,
                Padding = new Padding(20)
            };
            Controls.Add(_content);

            _lblTitle = new Label
            {
                Text = "Dashboard",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Gold,
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.Transparent
            };
            _content.Controls.Add(_lblTitle);
        }

        private void AddNavButton(string text, int y)
        {
            var btn = new Panel
            {
                Bounds = new Rectangle(0, y, 210, 44),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };

            var lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 10f),
                ForeColor = White80,
                Bounds = new Rectangle(16, 0, 180, 44),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };

            btn.Controls.Add(lbl);

            EventHandler clickHandler = (_, _) =>
            {
                // Unhighlight previous
                if (_activeBtn != null) _activeBtn.BackColor = Color.Transparent;
                btn.BackColor = Color.FromArgb(60, Gold.R, Gold.G, Gold.B);
                _activeBtn = btn;

                NavigateTo(text.Trim());
            };

            btn.Click += clickHandler;
            lbl.Click += clickHandler;
            btn.MouseEnter += (_, _) => { if (btn != _activeBtn) btn.BackColor = Color.FromArgb(30, Gold.R, Gold.G, Gold.B); };
            btn.MouseLeave += (_, _) => { if (btn != _activeBtn) btn.BackColor = Color.Transparent; };
            lbl.MouseEnter += (_, _) => { if (btn != _activeBtn) btn.BackColor = Color.FromArgb(30, Gold.R, Gold.G, Gold.B); };
            lbl.MouseLeave += (_, _) => { if (btn != _activeBtn) btn.BackColor = Color.Transparent; };

            _sidebar.Controls.Add(btn);
        }

        private void NavigateTo(string nav)
        {
            _content.SuspendLayout();
            // Remove previous sub-panels (keep _lblTitle)
            for (int i = _content.Controls.Count - 1; i >= 0; i--)
                if (_content.Controls[i] != _lblTitle) _content.Controls.RemoveAt(i);

            if (nav.Contains("Dashboard")) { _lblTitle.Text = "Dashboard"; LoadDashboardCards(); }
            else if (nav.Contains("Inventory")) { _lblTitle.Text = "Inventory"; LoadInventoryPanel(); }
            else if (nav.Contains("Add Antique")) { _lblTitle.Text = "Add New Antique"; LoadAddAntiquePanel(); }
            else if (nav.Contains("Sell")) { _lblTitle.Text = "Sell Item"; LoadSellPanel(); }
            else if (nav.Contains("Sales")) { _lblTitle.Text = "Sales Report"; LoadSalesReport(); }
            else if (nav.Contains("Users")) { _lblTitle.Text = "Manage Users"; LoadUsersPanel(); }

            _content.ResumeLayout();
        }

        // ── Dashboard cards ───────────────────────────────────────────────────

        private void LoadDashboardCards()
        {
            int totalItems = _antiqueRepo.GetAll().Count;
            decimal revenue = _saleRepo.GetTotalRevenue();

            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                AutoScroll = true,
                Padding = new Padding(0, 10, 0, 0)
            };

            DashCard(panel, "📦  Items In Stock", totalItems.ToString(), Gold);
            DashCard(panel, "💰  Total Revenue", revenue.ToString("C0", System.Globalization.CultureInfo.GetCultureInfo("fil-PH")), Color.FromArgb(80, 200, 120));
            DashCard(panel, "🛒  Sales Today", _saleRepo.GetSales(DateTime.Today, DateTime.Today).Count.ToString(), Color.FromArgb(100, 160, 240));
            DashCard(panel, "📅  Date", DateTime.Now.ToString("MMMM dd, yyyy"), White80);

            // Recent sales table
            var lblRecent = new Label
            {
                Text = "Recent Sales",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Gold,
                AutoSize = true,
                Margin = new Padding(6, 20, 0, 6)
            };
            panel.Controls.Add(lblRecent);
            panel.SetFlowBreak(lblRecent, true);

            var grid = BuildSalesGrid(_saleRepo.GetSales().Take(10).ToList());
            grid.Width = _content.Width - 60;
            grid.Height = 260;
            grid.Margin = new Padding(6, 0, 0, 0);
            panel.Controls.Add(grid);

            _content.Controls.Add(panel);
        }

        private static void DashCard(FlowLayoutPanel parent, string title, string value, Color accent)
        {
            var card = new Panel
            {
                Size = new Size(220, 110),
                BackColor = Color.FromArgb(38, 20, 5),
                Margin = new Padding(6)
            };

            card.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(80, accent.R, accent.G, accent.B), 1.5f);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                // Left accent stripe
                using var br = new SolidBrush(accent);
                e.Graphics.FillRectangle(br, 0, 0, 4, card.Height);
            };

            var lTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(160, 135, 70),
                Bounds = new Rectangle(14, 18, 200, 20),
                BackColor = Color.Transparent
            };

            var lValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = accent,
                Bounds = new Rectangle(14, 42, 200, 52),
                BackColor = Color.Transparent
            };

            card.Controls.Add(lTitle);
            card.Controls.Add(lValue);
            parent.Controls.Add(card);
        }

        // ── Inventory Panel ───────────────────────────────────────────────────

        private void LoadInventoryPanel()
        {
            var mainPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

            // Search bar
            var searchPanel = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.Transparent };

            var txtSearch = new TextBox
            {
                Bounds = new Rectangle(0, 10, 280, 30),
                BackColor = Color.FromArgb(45, 25, 5),
                ForeColor = Color.FromArgb(230, 200, 140),
                Font = new Font("Segoe UI", 10f),
                BorderStyle = BorderStyle.FixedSingle
            };

            var btnSearch = MakeButton("🔍 Search", 290, 10, 90, 30);
            var btnAdd = MakeButton("➕ Add", 390, 10, 80, 30);

            searchPanel.Controls.AddRange(new Control[] { txtSearch, btnSearch, btnAdd });

            // Grid
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(25, 12, 2),
                GridColor = Color.FromArgb(60, 40, 10),
                ForeColor = Color.FromArgb(220, 200, 150),
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(60, 35, 5),
                    ForeColor = Gold,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold)
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(28, 14, 2),
                    ForeColor = Color.FromArgb(215, 190, 135),
                    SelectionBackColor = Color.FromArgb(80, Gold.R, Gold.G, Gold.B),
                    SelectionForeColor = Color.White
                },
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(35, 18, 4)
                },
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                EnableHeadersVisualStyles = false
            };

            // Action buttons panel
            var actionPanel = new Panel { Dock = DockStyle.Bottom, Height = 44, BackColor = Color.Transparent };
            var btnEdit = MakeButton("✏ Edit", 0, 6, 100, 32);
            var btnSell = MakeButton("💰 Sell", 110, 6, 100, 32);
            var btnDelete = MakeButton("🗑 Delete", 220, 6, 100, 32, danger: true);
            actionPanel.Controls.AddRange(new Control[] { btnEdit, btnSell, btnDelete });

            mainPanel.Controls.Add(grid);
            mainPanel.Controls.Add(actionPanel);
            mainPanel.Controls.Add(searchPanel);
            _content.Controls.Add(mainPanel);

            // Load data
            void RefreshGrid(string term = "")
            {
                var items = _antiqueRepo.GetAll(term);
                grid.DataSource = items.Select(a => new
                {
                    ID = a.AntiqueId,
                    Name = a.ItemName,
                    Category = a.Category,
                    Origin = a.Origin,
                    Era = a.Era,
                    Condition = a.ConditionTag,
                    Price = a.PriceFormatted,
                    Qty = a.Quantity,
                    ReceivedBy = a.ReceivedByName,
                    Date = a.ReceivedAtDisplay
                }).ToList();
            }

            RefreshGrid();

            btnSearch.Click += (_, _) => RefreshGrid(txtSearch.Text);
            txtSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) RefreshGrid(txtSearch.Text); };

            btnAdd.Click += (_, _) =>
            {
                NavigateTo("➕  Add Antique");
            };

            btnEdit.Click += (_, _) =>
            {
                if (grid.SelectedRows.Count == 0) { MsgWarn("Select an item first."); return; }
                int id = (int)grid.SelectedRows[0].Cells["ID"].Value;
                var frm = new AntiqueEditForm(id);
                frm.ShowDialog(this);
                RefreshGrid();
            };

            btnSell.Click += (_, _) =>
            {
                if (grid.SelectedRows.Count == 0) { MsgWarn("Select an item first."); return; }
                int id = (int)grid.SelectedRows[0].Cells["ID"].Value;
                var frm = new SellItemForm(id);
                frm.ShowDialog(this);
                RefreshGrid();
            };

            btnDelete.Click += (_, _) =>
            {
                if (!Session.IsAdmin) { MsgWarn("Only Admins can delete records."); return; }
                if (grid.SelectedRows.Count == 0) { MsgWarn("Select an item first."); return; }
                int id = (int)grid.SelectedRows[0].Cells["ID"].Value;
                if (MessageBox.Show("Permanently delete this antique record?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    _antiqueRepo.Delete(id);
                    _userRepo.Log(Session.CurrentUser?.UserId, "DELETE_ANTIQUE", $"Deleted antique id={id}");
                    RefreshGrid();
                }
            };
        }

        // ── Add Antique Panel ─────────────────────────────────────────────────

        private void LoadAddAntiquePanel()
        {
            var frm = new AntiqueEditForm(0); // 0 = new
            frm.ShowDialog(this);
        }

        // ── Sell Panel ────────────────────────────────────────────────────────

        private void LoadSellPanel()
        {
            var frm = new SellItemForm(0);
            frm.ShowDialog(this);
        }

        // ── Sales Report ──────────────────────────────────────────────────────

        private void LoadSalesReport()
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

            // Date filter bar
            var filterBar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.Transparent };

            var lblFrom = new Label { Text = "From:", ForeColor = GoldDim, Bounds = new Rectangle(0, 16, 42, 22), BackColor = Color.Transparent };
            var dtFrom = new DateTimePicker { Bounds = new Rectangle(48, 12, 140, 28), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(-30), BackColor = Color.FromArgb(45, 25, 5), ForeColor = White80, CalendarForeColor = White80 };
            var lblTo = new Label { Text = "To:", ForeColor = GoldDim, Bounds = new Rectangle(200, 16, 30, 22), BackColor = Color.Transparent };
            var dtTo = new DateTimePicker { Bounds = new Rectangle(236, 12, 140, 28), Format = DateTimePickerFormat.Short, Value = DateTime.Today, BackColor = Color.FromArgb(45, 25, 5), ForeColor = White80 };
            var btnFilter = MakeButton("Filter", 390, 12, 80, 28);

            filterBar.Controls.AddRange(new Control[] { lblFrom, dtFrom, lblTo, dtTo, btnFilter });

            // Summary label
            var lblTotal = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 42,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Gold,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                BackColor = Color.FromArgb(35, 18, 4),
                Padding = new Padding(0, 0, 20, 0)
            };

            var grid = BuildSalesGrid(new List<Models.Sale>());
            grid.Dock = DockStyle.Fill;

            panel.Controls.Add(grid);
            panel.Controls.Add(lblTotal);
            panel.Controls.Add(filterBar);
            _content.Controls.Add(panel);

            void Refresh()
            {
                var sales = _saleRepo.GetSales(dtFrom.Value, dtTo.Value);
                decimal tot = _saleRepo.GetTotalRevenue(dtFrom.Value, dtTo.Value);
                grid.DataSource = sales.Select(s => new
                {
                    ID = s.SaleId,
                    Date = s.SoldAtDisplay,
                    Item = s.AntiqueName,
                    Qty = s.QtySold,
                    UnitPrice = s.UnitPrice.ToString("N2"),
                    Total = s.TotalPriceFormatted,
                    Customer = s.CustomerName,
                    SoldBy = s.SoldByName
                }).ToList();
                lblTotal.Text = $"TOTAL REVENUE:  {tot:C2}  ({sales.Count} transaction{(sales.Count != 1 ? "s" : "")})";
            }

            btnFilter.Click += (_, _) => Refresh();
            Refresh();
        }

        // ── Users Panel (Admin only) ───────────────────────────────────────────

        private void LoadUsersPanel()
        {
            var users = _userRepo.GetAll();
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(25, 12, 2),
                ForeColor = White80,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(60, 35, 5),
                    ForeColor = Gold,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold)
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(28, 14, 2),
                    ForeColor = White80,
                    SelectionBackColor = Color.FromArgb(80, Gold.R, Gold.G, Gold.B)
                }
            };

            grid.DataSource = users.Select(u => new
            {
                ID = u.UserId,
                Username = u.Username,
                FullName = u.FullName,
                Role = u.Role,
                Active = u.IsActive ? "Yes" : "No",
                Joined = u.CreatedAt.ToString("MMM dd, yyyy")
            }).ToList();

            _content.Controls.Add(grid);
        }

        // ── Shared helpers ────────────────────────────────────────────────────

        private static DataGridView BuildSalesGrid(List<Models.Sale> sales)
        {
            var g = new DataGridView
            {
                BackgroundColor = Color.FromArgb(25, 12, 2),
                GridColor = Color.FromArgb(55, 35, 8),
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(60, 35, 5),
                    ForeColor = Color.FromArgb(204, 153, 51),
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold)
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(28, 14, 2),
                    ForeColor = Color.FromArgb(215, 190, 135),
                    SelectionBackColor = Color.FromArgb(80, 204, 153, 51)
                }
            };

            if (sales.Count > 0)
                g.DataSource = sales.Select(s => new
                {
                    Date = s.SoldAtDisplay,
                    Item = s.AntiqueName,
                    Qty = s.QtySold,
                    Total = s.TotalPriceFormatted,
                    Customer = s.CustomerName,
                    By = s.SoldByName
                }).ToList();

            return g;
        }

        private static Button MakeButton(string text, int x, int y, int w, int h, bool danger = false)
        {
            var b = new Button
            {
                Text = text,
                Bounds = new Rectangle(x, y, w, h),
                BackColor = danger ? Color.FromArgb(90, 25, 15) : Color.FromArgb(70, 40, 5),
                ForeColor = danger ? Color.FromArgb(240, 100, 70) : Color.FromArgb(204, 153, 51),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5f),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = danger ? Color.FromArgb(140, 50, 30) : Color.FromArgb(130, 95, 25);
            return b;
        }

        private static void MsgWarn(string msg) =>
            MessageBox.Show(msg, "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
