// Forms/SellItemForm.cs
using Antique_Collection_System.DAL;
using Antique_Collection_System.Models;

namespace Antique_Collection_System.Forms
{
    public class SellItemForm : Form
    {
        static readonly Color BG = Color.FromArgb(22, 12, 3);
        static readonly Color HDR = Color.FromArgb(32, 18, 5);
        static readonly Color GOLD = Color.FromArgb(210, 162, 52);
        static readonly Color GDIM = Color.FromArgb(180, 145, 70);
        static readonly Color GRNN = Color.FromArgb(50, 130, 70);
        static readonly Color IBGC = Color.FromArgb(255, 248, 225);
        static readonly Color IFG = Color.FromArgb(25, 12, 2);
        static readonly Color REDD = Color.FromArgb(210, 70, 50);
        static readonly Color TEAL = Color.FromArgb(65, 195, 110);

        readonly AntiqueRepository _ar = new();
        readonly SaleRepository _sr = new();

        int _preId;
        Antique? _sel;

        ComboBox _cmb = null!;
        Label _lblInfo = null!;
        Label _lblPrice = null!;
        Label _lblStock = null!;
        TextBox _txtQty = null!;
        TextBox _txtCust = null!;
        Label _lblTotal = null!;
        Label _lblErr = null!;

        public SellItemForm(int preId = 0) { _preId = preId; Build(); LoadItems(); }

        void Build()
        {
            Text = "Sell Antique Item";
            Size = new Size(620, 640);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false; MinimizeBox = false;
            BackColor = BG; Font = new Font("Segoe UI", 10f);

            // ── HEADER ───────────────────────────────────────────────────────
            var hdr = new Panel { Dock = DockStyle.Top, Height = 0, BackColor = HDR }; //52
            hdr.Controls.Add(new Label
            {
                Text = "💰  Process Sale",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = GOLD,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0),
                BackColor = Color.Transparent
            });
            hdr.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 2, BackColor = Color.FromArgb(80, 50, 10) });
            Controls.Add(hdr);

            // ── FOOTER ───────────────────────────────────────────────────────
            var ftr = new Panel { Dock = DockStyle.Bottom, Height = 68, BackColor = HDR };
            ftr.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 2, BackColor = Color.FromArgb(80, 50, 10) });

            _lblErr = new Label
            {
                Bounds = new Rectangle(14, 20, 240, 24),
                ForeColor = REDD,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9f)
            };
            ftr.Controls.Add(_lblErr);

            var btnSell = new Button
            {
                Text = "✅   CONFIRM SALE",
                Bounds = new Rectangle(620 - 340, 14, 208, 42),
                BackColor = Color.FromArgb(50, 130, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSell.FlatAppearance.BorderColor = Color.FromArgb(75, 175, 100);
            btnSell.FlatAppearance.BorderSize = 2;
            btnSell.Click += Sell_Click;
            ftr.Controls.Add(btnSell);

            var btnCancel = new Button
            {
                Text = "✕  Cancel",
                Bounds = new Rectangle(620 - 122, 14, 106, 42),
                BackColor = Color.FromArgb(55, 32, 10),
                ForeColor = Color.FromArgb(210, 170, 80),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(120, 90, 30);
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.Click += (_, _) => Close();
            ftr.Controls.Add(btnCancel);
            Controls.Add(ftr);

            // ── BODY ─────────────────────────────────────────────────────────
            var body = new Panel { Dock = DockStyle.Fill, BackColor = BG, Padding = new Padding(24, 16, 24, 8) };
            Controls.Add(body);

            int W = 572, y = 16;

            // ── Select Item ───────────────────────────────────────────────────
            body.Controls.Add(Lbl("Select Antique Item *", 0, y, W)); y += 22;
            _cmb = new ComboBox
            {
                Location = new Point(0, y),
                Size = new Size(W, 36),
                BackColor = IBGC,
                ForeColor = IFG,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11f),
                DropDownStyle = ComboBoxStyle.DropDownList,
                DropDownWidth = 560
            };
            _cmb.SelectedIndexChanged += OnItemChanged;
            body.Controls.Add(_cmb); y += 48;

            // ── Item Info Box ─────────────────────────────────────────────────
            var infoBox = new Panel
            {
                Location = new Point(0, y),
                Size = new Size(W, 52),
                BackColor = Color.FromArgb(30, 18, 5)
            };
            infoBox.Paint += (_, e) =>
            {
                using var p = new Pen(Color.FromArgb(70, GOLD.R, GOLD.G, GOLD.B));
                e.Graphics.DrawRectangle(p, 0, 0, infoBox.Width - 1, infoBox.Height - 1);
            };
            _lblInfo = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(200, 178, 120),
                Font = new Font("Segoe UI", 9f),
                BackColor = Color.Transparent,
                Padding = new Padding(10, 6, 8, 6)
            };
            infoBox.Controls.Add(_lblInfo);
            body.Controls.Add(infoBox); y += 64;

            // ── Price + Stock side-by-side ────────────────────────────────────
            body.Controls.Add(Lbl("Unit Price", 0, y, 280));
            body.Controls.Add(Lbl("In Stock", 296, y, 280));
            y += 22;
            _lblPrice = new Label
            {
                Text = "₱ 0.00",
                Location = new Point(0, y),
                Size = new Size(280, 46),
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 200, 60),
                BackColor = Color.Transparent
            };
            body.Controls.Add(_lblPrice);
            _lblStock = new Label
            {
                Text = "0 pcs available",
                Location = new Point(296, y + 10),
                Size = new Size(280, 30),
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = TEAL,
                BackColor = Color.Transparent
            };
            body.Controls.Add(_lblStock); y += 58;

            // ── Quantity ──────────────────────────────────────────────────────
            body.Controls.Add(Lbl("Quantity to Sell *", 0, y, W)); y += 22;
            _txtQty = new TextBox
            {
                Text = "1",
                Location = new Point(0, y),
                Size = new Size(200, 38),
                BackColor = IBGC,
                ForeColor = IFG,
                Font = new Font("Segoe UI", 14f),
                BorderStyle = BorderStyle.FixedSingle
            };
            _txtQty.TextChanged += (_, _) => RefreshTotal();
            body.Controls.Add(_txtQty); y += 52;

            // ── Customer Name ─────────────────────────────────────────────────
            body.Controls.Add(Lbl("Customer Name (optional)", 0, y, W)); y += 22;
            _txtCust = new TextBox
            {
                Location = new Point(0, y),
                Size = new Size(W, 34),
                BackColor = IBGC,
                ForeColor = IFG,
                Font = new Font("Segoe UI", 11f),
                BorderStyle = BorderStyle.FixedSingle
            };
            body.Controls.Add(_txtCust); y += 48;

            // ── Divider + Total ───────────────────────────────────────────────
            body.Controls.Add(new Panel { Location = new Point(0, y), Size = new Size(W, 2), BackColor = Color.FromArgb(80, GOLD.R, GOLD.G, GOLD.B) }); y += 14;
            body.Controls.Add(Lbl("TOTAL", 0, y, W)); y += 24;
            _lblTotal = new Label
            {
                Text = "₱ 0.00",
                Location = new Point(0, y),
                Size = new Size(W, 62),
                Font = new Font("Segoe UI", 32f, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 200, 60),
                BackColor = Color.Transparent
            };
            body.Controls.Add(_lblTotal);
        }

        void LoadItems()
        {
            var items = _ar.GetAll().Where(a => a.Quantity > 0).ToList();
            _cmb.DataSource = items;
            _cmb.DisplayMember = "ItemName";
            _cmb.ValueMember = "AntiqueId";
            if (_preId > 0)
            {
                var m = items.FirstOrDefault(a => a.AntiqueId == _preId);
                if (m != null) _cmb.SelectedItem = m;
            }
        }

        void OnItemChanged(object? s, EventArgs e)
        {
            if (_cmb.SelectedItem is not Antique a) return;
            _sel = _ar.GetById(a.AntiqueId);
            _lblPrice.Text = a.PriceFormatted;
            _lblStock.Text = $"{a.Quantity} pc{(a.Quantity != 1 ? "s" : "")} available";
            _lblInfo.Text = $"Category: {a.Category}     Origin: {a.Origin}     Era: {a.Era}     Condition: {a.ConditionTag}";
            RefreshTotal();
        }

        void RefreshTotal()
        {
            if (_cmb.SelectedItem is not Antique a) return;
            if (!int.TryParse(_txtQty.Text, out int q) || q < 1) { _lblTotal.Text = "₱ 0.00"; return; }
            _lblTotal.Text = (a.Price * q).ToString("₱#,##0.00");
        }

        void Sell_Click(object? s, EventArgs e)
        {
            _lblErr.Text = "";
            if (_cmb.SelectedItem is not Antique a) { _lblErr.Text = "⚠  Select an item."; return; }
            if (!int.TryParse(_txtQty.Text, out int qty) || qty < 1) { _lblErr.Text = "⚠  Enter a valid quantity."; return; }
            if (qty > a.Quantity) { _lblErr.Text = $"⚠  Only {a.Quantity} in stock."; return; }

            decimal tot = a.Price * qty;
            string cust = _txtCust.Text.Trim() == "" ? "(walk-in)" : _txtCust.Text.Trim();

            if (MessageBox.Show(
                $"Confirm Sale\n\n  Item     :  {a.ItemName}\n  Qty      :  {qty}\n  Total    :  {tot:₱#,##0.00}\n  Customer :  {cust}\n\nProceed?",
                "Confirm Sale", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            bool ok = _sr.RecordSale(new Sale
            {
                AntiqueId = a.AntiqueId,
                AntiqueName = a.ItemName,
                QtySold = qty,
                UnitPrice = a.Price,
                CustomerName = _txtCust.Text.Trim(),
                SoldBy = null
            });

            if (ok)
            {
                MessageBox.Show($"✅  Sale Complete!\n\n{qty}× {a.ItemName}\nTotal: {tot:₱#,##0.00}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK; Close();
            }
            else _lblErr.Text = "✗  Sale failed. Try again.";
        }

        static Label Lbl(string text, int x, int y, int w) =>
            new Label { Text = text, Location = new Point(x, y), Size = new Size(w, 20), ForeColor = GDIM, Font = new Font("Segoe UI", 9f, FontStyle.Bold), BackColor = Color.Transparent };
    }
}