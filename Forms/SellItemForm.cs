using Antique_Collection_System.Models;
// Forms/SellItemForm.cs
// Records a sale (removes item from available stock = business "delete")

using Antique_Collection_System.DAL;
using Antique_Collection_System.Models;
using System;

namespace Antique_Collection_System.Forms
{
    public class SellItemForm : Form
    {
        private static readonly Color Dark = Color.FromArgb(22, 11, 2);
        private static readonly Color Gold = Color.FromArgb(204, 153, 51);
        private static readonly Color Green = Color.FromArgb(60, 180, 90);
        private static readonly Color Panel1 = Color.FromArgb(35, 18, 4);
        private static readonly Color InputBg = Color.FromArgb(48, 26, 6);
        private static readonly Color InputFg = Color.FromArgb(230, 205, 145);

        private readonly AntiqueRepository _antiqueRepo = new();
        private readonly SaleRepository _saleRepo = new();
        private readonly UserRepository _userRepo = new();

        private int _selectedAntiqueId;
        private Antique? _selectedAntique;

        private ComboBox _cmbItems = null!;
        private PictureBox _pbxImage = null!;
        private Label _lblInfo = null!;
        private Label _lblPrice = null!;
        private Label _lblStock = null!;
        private TextBox _txtQty = null!;
        private TextBox _txtCustomer = null!;
        private Label _lblTotal = null!;
        private Button _btnSell = null!;
        private Label _lblStatus = null!;

        public SellItemForm(int preSelectedId = 0)
        {
            _selectedAntiqueId = preSelectedId;
            BuildUI();
            LoadItems();
        }

        private void BuildUI()
        {
            Text = "💰  Sell Antique Item";
            Size = new Size(740, 580);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Dark;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var titleBar = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Panel1 };
            var lTitle = new Label { Text = "💰  Process Sale", Font = new Font("Segoe UI", 13f, FontStyle.Bold), ForeColor = Gold, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(16, 0, 0, 0), BackColor = Color.Transparent };
            titleBar.Controls.Add(lTitle);
            Controls.Add(titleBar);

            // ── LEFT: item selector + image ───────────────────────────────────
            var left = new Panel { Bounds = new Rectangle(20, 66, 300, 440), BackColor = Color.Transparent };
            Controls.Add(left);

            AddLbl(left, "Select Antique Item *", 0, 0);
            _cmbItems = new ComboBox
            {
                Bounds = new Rectangle(0, 22, 295, 30),
                BackColor = InputBg,
                ForeColor = InputFg,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f),
                DropDownStyle = ComboBoxStyle.DropDownList,
                DropDownWidth = 400
            };
            _cmbItems.SelectedIndexChanged += CmbItems_Changed;
            left.Controls.Add(_cmbItems);

            _pbxImage = new PictureBox
            {
                Bounds = new Rectangle(0, 62, 295, 220),
                BackColor = Color.FromArgb(38, 20, 4),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };
            left.Controls.Add(_pbxImage);

            _lblInfo = new Label
            {
                Bounds = new Rectangle(0, 292, 295, 100),
                ForeColor = Color.FromArgb(190, 165, 100),
                Font = new Font("Segoe UI", 9f),
                BackColor = Color.Transparent
            };
            left.Controls.Add(_lblInfo);

            // ── RIGHT: sale details ───────────────────────────────────────────
            var right = new Panel { Bounds = new Rectangle(340, 66, 370, 440), BackColor = Color.Transparent };
            Controls.Add(right);

            int y = 0;
            AddLbl(right, "Unit Price", 0, y);
            _lblPrice = new Label { Bounds = new Rectangle(0, y + 22, 360, 36), ForeColor = Gold, Font = new Font("Segoe UI", 18f, FontStyle.Bold), BackColor = Color.Transparent, Text = "₱ 0.00" };
            right.Controls.Add(_lblPrice);
            y += 64;

            AddLbl(right, "In Stock", 0, y);
            _lblStock = new Label { Bounds = new Rectangle(0, y + 22, 200, 24), ForeColor = Green, Font = new Font("Segoe UI", 11f, FontStyle.Bold), BackColor = Color.Transparent, Text = "0 pcs" };
            right.Controls.Add(_lblStock);
            y += 54;

            AddLbl(right, "Quantity to Sell *", 0, y);
            _txtQty = new TextBox { Bounds = new Rectangle(0, y + 22, 200, 32), BackColor = InputBg, ForeColor = InputFg, Font = new Font("Segoe UI", 11f), BorderStyle = BorderStyle.FixedSingle, Text = "1" };
            _txtQty.TextChanged += UpdateTotal;
            right.Controls.Add(_txtQty);
            y += 64;

            AddLbl(right, "Customer Name (optional)", 0, y);
            _txtCustomer = new TextBox { Bounds = new Rectangle(0, y + 22, 360, 32), BackColor = InputBg, ForeColor = InputFg, Font = new Font("Segoe UI", 10f), BorderStyle = BorderStyle.FixedSingle };
            right.Controls.Add(_txtCustomer);
            y += 64;

            // Total
            var divider = new Panel { Bounds = new Rectangle(0, y, 360, 1), BackColor = Color.FromArgb(80, Gold.R, Gold.G, Gold.B) };
            right.Controls.Add(divider);
            y += 14;

            var lblTotalCaption = new Label { Text = "TOTAL", Bounds = new Rectangle(0, y, 180, 22), ForeColor = Color.FromArgb(160, 130, 60), Font = new Font("Segoe UI", 9f, FontStyle.Bold), BackColor = Color.Transparent };
            right.Controls.Add(lblTotalCaption);
            y += 24;

            _lblTotal = new Label { Text = "₱ 0.00", Bounds = new Rectangle(0, y, 360, 50), ForeColor = Gold, Font = new Font("Segoe UI", 22f, FontStyle.Bold), BackColor = Color.Transparent };
            right.Controls.Add(_lblTotal);
            y += 60;

            _lblStatus = new Label { Bounds = new Rectangle(0, y, 360, 22), ForeColor = Color.FromArgb(220, 80, 60), BackColor = Color.Transparent };
            right.Controls.Add(_lblStatus);

            // ── Sell button ───────────────────────────────────────────────────
            _btnSell = new Button
            {
                Text = "✅  CONFIRM SALE",
                Bounds = new Rectangle(340, 520, 370, 46),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                BackColor = Color.FromArgb(30, 100, 50),
                ForeColor = Color.FromArgb(100, 240, 140),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnSell.FlatAppearance.BorderColor = Green;
            _btnSell.Click += BtnSell_Click;
            Controls.Add(_btnSell);

            var btnCancel = new Button
            {
                Text = "Cancel",
                Bounds = new Rectangle(20, 520, 100, 46),
                BackColor = Color.FromArgb(50, 28, 5),
                ForeColor = Color.FromArgb(180, 150, 80),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(100, 80, 30);
            btnCancel.Click += (_, _) => Close();
            Controls.Add(btnCancel);
        }

        private void LoadItems()
        {
            var items = _antiqueRepo.GetAll().Where(a => a.Quantity > 0).ToList();
            _cmbItems.DataSource = items;
            _cmbItems.DisplayMember = "ItemName";
            _cmbItems.ValueMember = "AntiqueId";

            if (_selectedAntiqueId > 0)
            {
                var match = items.FirstOrDefault(a => a.AntiqueId == _selectedAntiqueId);
                if (match != null) _cmbItems.SelectedItem = match;
            }
        }

        private void CmbItems_Changed(object? sender, EventArgs e)
        {
            if (_cmbItems.SelectedItem is not Antique a) return;

            _selectedAntique = _antiqueRepo.GetById(a.AntiqueId);
            _selectedAntiqueId = a.AntiqueId;

            _lblPrice.Text = a.PriceFormatted;
            _lblStock.Text = $"{a.Quantity} pc{(a.Quantity != 1 ? "s" : "")} available";
            _lblInfo.Text = $"Category: {a.Category}\nOrigin: {a.Origin}\nEra: {a.Era}\nCondition: {a.ConditionTag}";

            _pbxImage.Image = null;
            if (_selectedAntique?.ImageData != null)
            {
                try
                {
                    using var ms = new MemoryStream(_selectedAntique.ImageData);
                    _pbxImage.Image = Image.FromStream(ms);
                }
                catch { /* skip corrupt */ }
            }

            UpdateTotal(null, EventArgs.Empty);
        }

        private void UpdateTotal(object? sender, EventArgs e)
        {
            if (_cmbItems.SelectedItem is not Antique a) return;
            if (!int.TryParse(_txtQty.Text, out int q) || q < 1) { _lblTotal.Text = "₱ 0.00"; return; }
            decimal tot = a.Price * q;
            _lblTotal.Text = tot.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("fil-PH"));
        }

        private void BtnSell_Click(object? sender, EventArgs e)
        {
            _lblStatus.Text = "";
            if (_cmbItems.SelectedItem is not Antique a) { _lblStatus.Text = "⚠ Select an item."; return; }
            if (!int.TryParse(_txtQty.Text, out int qty) || qty < 1)
            { _lblStatus.Text = "⚠ Enter a valid quantity."; return; }
            if (qty > a.Quantity)
            { _lblStatus.Text = $"⚠ Only {a.Quantity} in stock."; return; }

            decimal total = a.Price * qty;
            string confirm = $"Sell {qty}× '{a.ItemName}'\n\nUnit Price : {a.PriceFormatted}\nTotal       : {total:C2}\nCustomer   : {(_txtCustomer.Text.Trim() == "" ? "(walk-in)" : _txtCustomer.Text.Trim())}\n\nProceed?";

            if (MessageBox.Show(confirm, "Confirm Sale", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var sale = new Sale
            {
                AntiqueId = a.AntiqueId,
                AntiqueName = a.ItemName,
                QtySold = qty,
                UnitPrice = a.Price,
                CustomerName = _txtCustomer.Text.Trim(),
                SoldBy = Session.CurrentUser?.UserId
            };

            bool ok = _saleRepo.RecordSale(sale);
            if (ok)
            {
                _userRepo.Log(Session.CurrentUser?.UserId, "SALE",
                    $"Sold {qty}× '{a.ItemName}' for {total:C2} to '{sale.CustomerName}'");

                MessageBox.Show($"✅ Sale recorded!\n\n{qty}× {a.ItemName}\nTotal: {total:C2}",
                    "Sale Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                _lblStatus.Text = "✗ Failed to record sale. Try again.";
            }
        }

        private static void AddLbl(Control p, string text, int x, int y)
        {
            p.Controls.Add(new Label
            {
                Text = text,
                Bounds = new Rectangle(x, y, 360, 20),
                ForeColor = Color.FromArgb(160, 130, 60),
                Font = new Font("Segoe UI", 8.5f),
                BackColor = Color.Transparent
            });
        }
    }
}
