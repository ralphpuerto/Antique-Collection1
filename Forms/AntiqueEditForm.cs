// Forms/AntiqueEditForm.cs
using Antique_Collection_System.DAL;
using Antique_Collection_System.Models;
using MySqlX.XDevAPI;

namespace Antique_Collection_System.Forms
{
    public class AntiqueEditForm : Form
    {
        static readonly Color BG = Color.FromArgb(22, 12, 3);
        static readonly Color HDR = Color.FromArgb(32, 18, 5);
        static readonly Color GOLD = Color.FromArgb(210, 162, 52);
        static readonly Color GDIM = Color.FromArgb(180, 145, 70);
        static readonly Color IBGC = Color.FromArgb(255, 248, 225);
        static readonly Color IFG = Color.FromArgb(25, 12, 2);
        static readonly Color REDD = Color.FromArgb(210, 70, 50);

        readonly int _id;
        readonly AntiqueRepository _repo = new();

        TextBox _txtName = null!;
        ComboBox _cmbCat = null!;
        TextBox _txtOrigin = null!;
        TextBox _txtEra = null!;
        TextBox _txtDesc = null!;
        ComboBox _cmbCond = null!;
        TextBox _txtPrice = null!;
        TextBox _txtQty = null!;
        Label _lblErr = null!;

        public AntiqueEditForm(int id) { _id = id; Build(); if (_id > 0) LoadData(); }

        void Build()
        {
            bool isNew = _id == 0;
            Text = isNew ? "Add New Antique" : "Edit Antique";
            Size = new Size(620, 700); //620,790
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false; MinimizeBox = false;
            BackColor = BG; Font = new Font("Segoe UI", 10f);

            // ── HEADER ───────────────────────────────────────────────────────
            var hdr = new Panel { Dock = DockStyle.Top, Height = 0, BackColor = HDR }; //52
            hdr.Controls.Add(new Label
            {
                Text = isNew ? "🏺  Add New Antique" : "✏  Edit Antique",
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

            var btnSave = new Button
            {
                Text = isNew ? "💾   Save Antique" : "💾   Update Antique",
                Bounds = new Rectangle(620 - 340, 14, 208, 42),
                BackColor = Color.FromArgb(50, 130, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderColor = Color.FromArgb(75, 175, 100);
            btnSave.FlatAppearance.BorderSize = 2;
            btnSave.Click += Save_Click;
            ftr.Controls.Add(btnSave);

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
            var body = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = BG,
                Padding = new Padding(24, 16, 24, 8)
            };
            Controls.Add(body);

            int W = 572, y = 16;

            // Item Name
            body.Controls.Add(Lbl("Item Name *", 0, y, W)); y += 21;
            _txtName = Tb(0, y, W, 34); body.Controls.Add(_txtName); y += 46; //46

            // Category
            body.Controls.Add(Lbl("Category *", 0, y, W)); y += 21;
            _cmbCat = Cb(0, y, W, "Pottery", "Religious Art", "Weaponry", "Furniture", "Textiles", "Jewelry", "Coins", "Documents", "Tools", "Other");
            body.Controls.Add(_cmbCat); y += 46;

            // Origin / Location
            body.Controls.Add(Lbl("Origin / Location", 0, y, W)); y += 21;
            _txtOrigin = Tb(0, y, W, 34); body.Controls.Add(_txtOrigin); y += 46;

            // Era / Period
            body.Controls.Add(Lbl("Era / Period", 0, y, W)); y += 21;
            _txtEra = Tb(0, y, W, 34); body.Controls.Add(_txtEra); y += 46;

            // Condition
            body.Controls.Add(Lbl("Condition *", 0, y, W)); y += 21;
            _cmbCond = Cb(0, y, W, "Excellent", "Good", "Fair", "Poor");
            body.Controls.Add(_cmbCond); y += 46;

            // Price + Quantity side-by-side
            int half = (W - 16) / 2;
            body.Controls.Add(Lbl("Price (PHP) *", 0, y, half));
            body.Controls.Add(Lbl("Quantity *", half + 16, y, half));
            y += 21;
            _txtPrice = Tb(0, y, half, 34); body.Controls.Add(_txtPrice);
            _txtQty = Tb(half + 16, y, half, 34); _txtQty.Text = "1"; body.Controls.Add(_txtQty);
            y += 46;

            // Description
            body.Controls.Add(Lbl("Description", 0, y, W)); y += 21;
            _txtDesc = new TextBox
            {
                Location = new Point(0, y),
                Size = new Size(W, 96),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = IBGC,
                ForeColor = IFG,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10f)
            };
            body.Controls.Add(_txtDesc);
        }

        void LoadData()
        {
            var a = _repo.GetById(_id); if (a == null) return;
            _txtName.Text = a.ItemName; _cmbCat.Text = a.Category;
            _txtOrigin.Text = a.Origin; _txtEra.Text = a.Era;
            _txtDesc.Text = a.Description; _cmbCond.Text = a.ConditionTag;
            _txtPrice.Text = a.Price.ToString("F2");
            _txtQty.Text = a.Quantity.ToString();
        }

        void Save_Click(object? s, EventArgs e)
        {
            _lblErr.Text = "";
            if (string.IsNullOrWhiteSpace(_txtName.Text)) { _lblErr.Text = "⚠  Item name required."; return; }
            if (!decimal.TryParse(_txtPrice.Text, out decimal price) || price < 0) { _lblErr.Text = "⚠  Enter a valid price."; return; }
            if (!int.TryParse(_txtQty.Text, out int qty) || qty < 1) { _lblErr.Text = "⚠  Quantity must be ≥ 1."; return; }

            var a = new Antique
            {
                AntiqueId = _id,
                ItemName = _txtName.Text.Trim(),
                Category = _cmbCat.Text.Trim(),
                Origin = _txtOrigin.Text.Trim(),
                Era = _txtEra.Text.Trim(),
                Description = _txtDesc.Text.Trim(),
                ConditionTag = _cmbCond.Text,
                Price = price,
                Quantity = qty,
            };

            bool ok;
            if (_id == 0) { int nid = _repo.Add(a); ok = nid > 0; }
            else ok = _repo.Update(a);

            if (ok)
            {
                MessageBox.Show($"✅  '{a.ItemName}' saved successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK; Close();
            }
            else _lblErr.Text = "✗  Save failed. Please try again.";
        }

        // ── Helpers ───────────────────────────────────────────────────────────
        Label Lbl(string text, int x, int y, int w) =>
            new Label { Text = text, Location = new Point(x, y), Size = new Size(w, 20), ForeColor = GDIM, Font = new Font("Segoe UI", 9f, FontStyle.Bold), BackColor = Color.Transparent };

        TextBox Tb(int x, int y, int w, int h) =>
            new TextBox { Location = new Point(x, y), Size = new Size(w, h), BackColor = IBGC, ForeColor = IFG, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 11f) };

        ComboBox Cb(int x, int y, int w, params string[] items)
        {
            var cb = new ComboBox { Location = new Point(x, y), Size = new Size(w, 34), BackColor = IBGC, ForeColor = IFG, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11f), DropDownStyle = ComboBoxStyle.DropDownList };
            cb.Items.AddRange(items); if (items.Length > 0) cb.SelectedIndex = 0;
            return cb;
        }
    }
}