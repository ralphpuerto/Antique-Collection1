
using Antique_Collection_System.DAL;
using Antique_Collection_System.Models;
using System;
using Antique_Collection_System;

namespace Antique_Collection_System.Forms
{
    public class AntiqueEditForm : Form
    {
        // ── Colors ────────────────────────────────────────────────────────────
        private static readonly Color Dark = Color.FromArgb(22, 11, 2);
        private static readonly Color Gold = Color.FromArgb(204, 153, 51);
        private static readonly Color Panel1 = Color.FromArgb(35, 18, 4);
        private static readonly Color InputBg = Color.FromArgb(48, 26, 6);
        private static readonly Color InputFg = Color.FromArgb(230, 205, 145);

        private readonly int _antiqueId;
        private readonly AntiqueRepository _repo = new();
        private readonly UserRepository _userRepo = new();

        private byte[]? _imageBytes;
        private string _imageType = "";

        // Controls
        private TextBox _txtName = null!;
        private ComboBox _cmbCat = null!;
        private TextBox _txtOrigin = null!;
        private TextBox _txtEra = null!;
        private TextBox _txtDesc = null!;
        private ComboBox _cmbCond = null!;
        private TextBox _txtPrice = null!;
        private TextBox _txtQty = null!;
        private PictureBox _pbxImg = null!;
        private Button _btnImg = null!;
        private Button _btnSave = null!;
        private Button _btnCancel = null!;
        private Label _lblStatus = null!;

        public AntiqueEditForm(int antiqueId)
        {
            _antiqueId = antiqueId;
            BuildUI();
            if (_antiqueId > 0) LoadExisting();
        }

        private void BuildUI()
        {
            bool isNew = _antiqueId == 0;
            Text = isNew ? "Add New Antique" : "Edit Antique";
            Size = new Size(800, 640);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Dark;
            Font = new Font("Segoe UI", 9.5f);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            // Gold title bar
            var titleBar = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Panel1 };
            var lTitle = new Label
            {
                Text = isNew ? "🏺  Add New Antique" : "✏  Edit Antique",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Gold,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0),
                BackColor = Color.Transparent
            };
            titleBar.Controls.Add(lTitle);
            Controls.Add(titleBar);

            // ── Two-column layout ─────────────────────────────────────────────
            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                BackColor = Color.Transparent,
                Padding = new Padding(20, 14, 20, 10)
            };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            Controls.Add(body);

            // LEFT column
            var left = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            body.Controls.Add(left, 0, 0);

            int y = 0;
            _txtName = Field(left, "Item Name *", ref y, 34);
            _cmbCat = DropDown(left, "Category *", ref y,
                new[] { "Pottery", "Religious Art", "Weaponry", "Furniture", "Textiles", "Jewelry", "Coins", "Documents", "Tools", "Other" });
            _txtOrigin = Field(left, "Origin / Location", ref y, 34);
            _txtEra = Field(left, "Era / Period", ref y, 34);
            _cmbCond = DropDown(left, "Condition *", ref y,
                new[] { "Excellent", "Good", "Fair", "Poor" });
            _txtPrice = Field(left, "Price (PHP) *", ref y, 34);
            _txtQty = Field(left, "Quantity *", ref y, 34);
            _txtQty.Text = "1";

            Label(left, "Description", ref y);
            _txtDesc = new TextBox
            {
                Multiline = true,
                Bounds = new Rectangle(0, y, left.Width - 10, 80),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = InputBg,
                ForeColor = InputFg,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5f),
                ScrollBars = ScrollBars.Vertical
            };
            left.Controls.Add(_txtDesc);
            y += 90;

            // Status label
            _lblStatus = new Label { Bounds = new Rectangle(0, y, 360, 22), ForeColor = Color.FromArgb(220, 80, 60), BackColor = Color.Transparent };
            left.Controls.Add(_lblStatus);

            // RIGHT column — image
            var right = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            body.Controls.Add(right, 1, 0);

            var lblImg = new Label { Text = "Item Photo", Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Gold, Bounds = new Rectangle(10, 0, 200, 22), BackColor = Color.Transparent };
            right.Controls.Add(lblImg);

            _pbxImg = new PictureBox
            {
                Bounds = new Rectangle(10, 26, 280, 260),
                BackColor = Color.FromArgb(40, 22, 5),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };
            _pbxImg.Paint += (_, e) =>
            {
                if (_pbxImg.Image == null)
                {
                    using var pen = new Pen(Color.FromArgb(70, Gold.R, Gold.G, Gold.B));
                    using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    e.Graphics.DrawString("📷\nNo Image", new Font("Segoe UI", 11f), new SolidBrush(Color.FromArgb(100, Gold.R, Gold.G, Gold.B)),
                        new RectangleF(0, 0, _pbxImg.Width, _pbxImg.Height), sf);
                }
            };
            right.Controls.Add(_pbxImg);

            _btnImg = new Button
            {
                Text = "📁  Choose Photo",
                Bounds = new Rectangle(10, 296, 280, 36),
                BackColor = Color.FromArgb(55, 32, 6),
                ForeColor = Gold,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f),
                Cursor = Cursors.Hand
            };
            _btnImg.FlatAppearance.BorderColor = Color.FromArgb(120, Gold.R, Gold.G, Gold.B);
            _btnImg.Click += BtnImg_Click;
            right.Controls.Add(_btnImg);

            // ── Bottom bar ────────────────────────────────────────────────────
            var botBar = new Panel { Dock = DockStyle.Bottom, Height = 54, BackColor = Panel1 };

            _btnSave = new Button
            {
                Text = isNew ? "💾  Save Antique" : "💾  Update Antique",
                Bounds = new Rectangle(20, 10, 180, 36),
                BackColor = Color.FromArgb(80, 55, 5),
                ForeColor = Gold,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnSave.FlatAppearance.BorderColor = Gold;
            _btnSave.Click += BtnSave_Click;
            botBar.Controls.Add(_btnSave);

            _btnCancel = new Button
            {
                Text = "Cancel",
                Bounds = new Rectangle(210, 10, 100, 36),
                BackColor = Color.FromArgb(50, 28, 5),
                ForeColor = Color.FromArgb(180, 150, 80),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f),
                Cursor = Cursors.Hand
            };
            _btnCancel.FlatAppearance.BorderColor = Color.FromArgb(100, 80, 30);
            _btnCancel.Click += (_, _) => Close();
            botBar.Controls.Add(_btnCancel);

            Controls.Add(botBar);
        }

        private void LoadExisting()
        {
            var a = _repo.GetById(_antiqueId);
            if (a == null) return;

            _txtName.Text = a.ItemName;
            _cmbCat.Text = a.Category;
            _txtOrigin.Text = a.Origin;
            _txtEra.Text = a.Era;
            _txtDesc.Text = a.Description;
            _cmbCond.Text = a.ConditionTag;
            _txtPrice.Text = a.Price.ToString("F2");
            _txtQty.Text = a.Quantity.ToString();

            if (a.ImageData != null)
            {
                _imageBytes = a.ImageData;
                _imageType = a.ImageType;
                try
                {
                    using var ms = new MemoryStream(a.ImageData);
                    _pbxImg.Image = Image.FromStream(ms);
                }
                catch { /* corrupt image – skip */ }
            }
        }

        private void BtnImg_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Choose Item Photo",
                Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            _imageBytes = File.ReadAllBytes(ofd.FileName);
            _imageType = Path.GetExtension(ofd.FileName).TrimStart('.').ToLower();
            _pbxImg.Image = Image.FromFile(ofd.FileName);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            _lblStatus.Text = "";

            // Validate
            if (string.IsNullOrWhiteSpace(_txtName.Text)) { _lblStatus.Text = "⚠ Item name is required."; return; }
            if (string.IsNullOrWhiteSpace(_cmbCat.Text)) { _lblStatus.Text = "⚠ Category is required."; return; }
            if (!decimal.TryParse(_txtPrice.Text, out decimal price) || price < 0)
            { _lblStatus.Text = "⚠ Enter a valid price."; return; }
            if (!int.TryParse(_txtQty.Text, out int qty) || qty < 1)
            { _lblStatus.Text = "⚠ Quantity must be ≥ 1."; return; }

            var antique = new Antique
            {
                AntiqueId = _antiqueId,
                ItemName = _txtName.Text.Trim(),
                Category = _cmbCat.Text.Trim(),
                Origin = _txtOrigin.Text.Trim(),
                Era = _txtEra.Text.Trim(),
                Description = _txtDesc.Text.Trim(),
                ConditionTag = _cmbCond.Text,
                Price = price,
                Quantity = qty,
                ImageData = _imageBytes,
                ImageType = _imageType,
                ReceivedBy = Session.CurrentUser?.UserId
            };

            bool ok;
            if (_antiqueId == 0)
            {
                int newId = _repo.Add(antique);
                ok = newId > 0;
                if (ok) _userRepo.Log(Session.CurrentUser?.UserId, "ADD_ANTIQUE", $"Added '{antique.ItemName}' (id={newId})");
            }
            else
            {
                ok = _repo.Update(antique);
                if (ok) _userRepo.Log(Session.CurrentUser?.UserId, "UPDATE_ANTIQUE", $"Updated '{antique.ItemName}' (id={_antiqueId})");
            }

            if (ok)
            {
                MessageBox.Show($"✅ Antique '{antique.ItemName}' saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                _lblStatus.Text = "✗ Failed to save. Please try again.";
            }
        }

        // ── UI helpers ────────────────────────────────────────────────────────

        private static void Label(Control parent, string text, ref int y)
        {
            var l = new System.Windows.Forms.Label
            {
                Text = text,
                ForeColor = Color.FromArgb(160, 130, 60),
                Bounds = new Rectangle(0, y, 350, 18),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 8.5f)
            };
            parent.Controls.Add(l);
            y += 20;
        }

        private TextBox Field(Control parent, string label, ref int y, int h)
        {
            Label(parent, label, ref y);
            var tb = new TextBox
            {
                Bounds = new Rectangle(0, y, parent.Width - 10, h),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = InputBg,
                ForeColor = InputFg,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10f)
            };
            parent.Controls.Add(tb);
            y += h + 10;
            return tb;
        }

        private ComboBox DropDown(Control parent, string label, ref int y, string[] items)
        {
            Label(parent, label, ref y);
            var cb = new ComboBox
            {
                Bounds = new Rectangle(0, y, parent.Width - 10, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = InputBg,
                ForeColor = InputFg,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cb.Items.AddRange(items);
            if (items.Length > 0) cb.SelectedIndex = 0;
            parent.Controls.Add(cb);
            y += 40;
            return cb;
        }
    }
}