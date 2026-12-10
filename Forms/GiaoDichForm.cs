using QuanLyChiTieu.Models;
using QuanLyChiTieu.Services;

namespace QuanLyChiTieu.Forms;

/// <summary>Thêm / sửa một giao dịch thu hoặc chi.</summary>
public class GiaoDichForm : Form
{
    private readonly DataStore _store;
    private readonly GiaoDich _item;
    private readonly bool _isEdit;

    private readonly RadioButton _rbChi = new() { Text = "Chi tiêu", AutoSize = true, Checked = true };
    private readonly RadioButton _rbThu = new() { Text = "Thu nhập", AutoSize = true };
    private readonly DateTimePicker _dt = new();
    private readonly ComboBox _cbDanhMuc = new();
    private readonly ComboBox _cbPhuongThuc = new();
    private readonly TextBox _txtTien = new();
    private readonly TextBox _txtNoiDung = new();
    private readonly TextBox _txtNoi = new();
    private readonly TextBox _txtGhiChu = new();
    private readonly Label _lblNoi = new();
    private bool _formatting;

    public GiaoDich Result => _item;

    public GiaoDichForm(DataStore store, GiaoDich? existing)
    {
        _store = store;
        _isEdit = existing != null;
        _item = existing?.Clone() ?? new GiaoDich();

        BuildUi();
        LoadItem();
    }

    private void BuildUi()
    {
        Theme.StyleForm(this);
        Text = _isEdit ? "Sửa giao dịch" : "Thêm giao dịch";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(520, 580);

        var title = new Label
        {
            Text = _isEdit ? "SỬA GIAO DỊCH" : "THÊM GIAO DỊCH",
            Dock = DockStyle.Top,
            Height = 52,
            Font = Theme.F(14, FontStyle.Bold),
            ForeColor = Theme.Pink,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(20, 0, 0, 0)
        };

        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            Padding = new Padding(20, 4, 20, 0)
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        // Loại
        var loaiPanel = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0, 4, 0, 4) };
        foreach (var rb in new[] { _rbChi, _rbThu })
        {
            rb.ForeColor = Theme.Text;
            rb.Font = Theme.F(10, FontStyle.Bold);
            rb.Margin = new Padding(0, 0, 24, 0);
            loaiPanel.Controls.Add(rb);
        }
        _rbThu.CheckedChanged += (_, _) => LoadCategories();
        AddRow(table, "Loại", loaiPanel);

        // Ngày
        Theme.StyleInput(_dt);
        _dt.Width = 160;
        AddRow(table, "Ngày", _dt);

        // Danh mục + nút thêm nhanh
        _cbDanhMuc.DropDownStyle = ComboBoxStyle.DropDownList;
        Theme.StyleInput(_cbDanhMuc);
        _cbDanhMuc.Width = 270;
        var btnAdd = new Button { Text = "＋" };
        Theme.StyleButton(btnAdd);
        btnAdd.AutoSize = false;
        btnAdd.Size = new Size(40, 30);
        btnAdd.Margin = new Padding(6, 0, 0, 0);
        btnAdd.Padding = Padding.Empty;
        btnAdd.Click += (_, _) => QuickAddCategory();
        var dmPanel = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0) };
        dmPanel.Controls.AddRange(new Control[] { _cbDanhMuc, btnAdd });
        AddRow(table, "Danh mục", dmPanel);

        // Số tiền
        Theme.StyleInput(_txtTien);
        _txtTien.MaxLength = 18;
        _txtTien.TextAlign = HorizontalAlignment.Right;
        _txtTien.Font = Theme.F(12, FontStyle.Bold);
        _txtTien.ForeColor = Theme.Pink;
        _txtTien.Width = 230;
        _txtTien.TextChanged += (_, _) => FormatMoneyBox();
        var tienPanel = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0) };
        tienPanel.Controls.Add(_txtTien);
        tienPanel.Controls.Add(new Label
        {
            Text = "₫", AutoSize = true, ForeColor = Theme.Muted,
            Font = Theme.F(12, FontStyle.Bold), Margin = new Padding(6, 4, 0, 0)
        });
        AddRow(table, "Số tiền", tienPanel);

        // Nội dung
        Theme.StyleInput(_txtNoiDung);
        _txtNoiDung.Dock = DockStyle.Fill;
        AddRow(table, "Nội dung / Chi gì", _txtNoiDung);

        // Phương thức
        _cbPhuongThuc.DropDownStyle = ComboBoxStyle.DropDown;
        Theme.StyleInput(_cbPhuongThuc);
        _cbPhuongThuc.Dock = DockStyle.Fill;
        AddRow(table, "Thanh toán bằng", _cbPhuongThuc);

        // Nơi chi tiêu
        Theme.StyleInput(_txtNoi);
        _txtNoi.Dock = DockStyle.Fill;
        _lblNoi.Text = "Nơi chi tiêu";
        AddRow(table, _lblNoi, _txtNoi);

        // Ghi chú
        Theme.StyleInput(_txtGhiChu);
        _txtGhiChu.Multiline = true;
        _txtGhiChu.Height = 80;
        _txtGhiChu.ScrollBars = ScrollBars.Vertical;
        _txtGhiChu.Dock = DockStyle.Fill;
        AddRow(table, "Ghi chú", _txtGhiChu);

        // Nút
        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 66 };
        var btnOk = new Button { Text = _isEdit ? "Lưu thay đổi" : "Lưu giao dịch" };
        var btnCancel = new Button { Text = "Hủy", DialogResult = DialogResult.Cancel };
        Theme.StyleButton(btnOk, true);
        Theme.StyleButton(btnCancel);
        btnOk.AutoSize = false;
        btnCancel.AutoSize = false;
        btnOk.Size = new Size(150, 40);
        btnCancel.Size = new Size(100, 40);
        btnOk.Location = new Point(ClientSize.Width - 20 - 100 - 10 - 150, 12);
        btnCancel.Location = new Point(ClientSize.Width - 20 - 100, 12);
        btnOk.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnOk.Click += (_, _) => Save();
        bottom.Controls.AddRange(new Control[] { btnOk, btnCancel });

        Controls.Add(table);
        Controls.Add(title);
        Controls.Add(bottom);
        AcceptButton = btnOk;
        CancelButton = btnCancel;
    }

    private static void AddRow(TableLayoutPanel t, string label, Control c) =>
        AddRow(t, new Label { Text = label }, c);

    private static void AddRow(TableLayoutPanel t, Label lbl, Control c)
    {
        lbl.AutoSize = true;
        lbl.ForeColor = Theme.Muted;
        lbl.Font = Theme.F(10);
        lbl.Margin = new Padding(0, 9, 0, 0);
        c.Margin = new Padding(0, 4, 0, 8);

        int row = t.RowCount++;
        t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        t.Controls.Add(lbl, 0, row);
        t.Controls.Add(c, 1, row);
    }

    private void LoadItem()
    {
        _rbThu.Checked = _item.Loai == LoaiGiaoDich.Thu;
        _rbChi.Checked = _item.Loai == LoaiGiaoDich.Chi;
        _dt.Value = _item.Ngay < _dt.MinDate ? DateTime.Today : _item.Ngay;
        LoadCategories(_item.DanhMuc);

        _cbPhuongThuc.Items.Clear();
        foreach (var p in _store.Data.PhuongThucs) _cbPhuongThuc.Items.Add(p);
        _cbPhuongThuc.Text = _item.PhuongThuc;

        _txtTien.Text = _item.SoTien > 0 ? _item.SoTien.ToString("N0", Theme.Vn) : "";
        _txtNoiDung.Text = _item.NoiDung;
        _txtNoi.Text = _item.NoiChiTieu;
        _txtGhiChu.Text = _item.GhiChu;
    }

    private LoaiGiaoDich CurrentLoai => _rbThu.Checked ? LoaiGiaoDich.Thu : LoaiGiaoDich.Chi;

    private void LoadCategories(string? select = null)
    {
        select ??= _cbDanhMuc.SelectedItem as string;
        var names = _store.Categories(CurrentLoai);
        if (!string.IsNullOrEmpty(select) && _item.Loai == CurrentLoai &&
            select == _item.DanhMuc && !names.Contains(select))
            names.Add(select); // danh mục cũ đã bị xóa nhưng giao dịch vẫn dùng

        _cbDanhMuc.Items.Clear();
        foreach (var n in names) _cbDanhMuc.Items.Add(n);

        int idx = select != null ? _cbDanhMuc.Items.IndexOf(select) : -1;
        if (idx < 0 && _cbDanhMuc.Items.Count > 0) idx = 0;
        _cbDanhMuc.SelectedIndex = idx;

        _lblNoi.Text = CurrentLoai == LoaiGiaoDich.Thu ? "Nguồn thu" : "Nơi chi tiêu";
    }

    private void QuickAddCategory()
    {
        var name = InputDialog.Show(this, "Thêm danh mục",
            CurrentLoai == LoaiGiaoDich.Thu ? "Tên danh mục thu mới:" : "Tên danh mục chi mới:");
        if (name == null) return;

        _store.AddCategory(name, CurrentLoai);
        _store.Save();
        LoadCategories(name);
    }

    private void FormatMoneyBox()
    {
        if (_formatting) return;
        _formatting = true;
        var v = Theme.ParseMoney(_txtTien.Text);
        _txtTien.Text = v > 0 ? v.ToString("N0", Theme.Vn) : "";
        _txtTien.SelectionStart = _txtTien.Text.Length;
        _formatting = false;
    }

    private void Save()
    {
        var amount = Theme.ParseMoney(_txtTien.Text);
        if (_cbDanhMuc.SelectedItem is not string danhMuc || danhMuc.Length == 0)
        {
            Warn("Vui lòng chọn danh mục.", _cbDanhMuc);
            return;
        }
        if (amount <= 0)
        {
            Warn("Vui lòng nhập số tiền lớn hơn 0.", _txtTien);
            return;
        }
        if (string.IsNullOrWhiteSpace(_txtNoiDung.Text))
        {
            Warn("Vui lòng nhập nội dung (chi vào việc gì / thu từ đâu).", _txtNoiDung);
            return;
        }

        _item.Loai = CurrentLoai;
        _item.Ngay = _dt.Value.Date;
        _item.DanhMuc = danhMuc;
        _item.SoTien = amount;
        _item.NoiDung = _txtNoiDung.Text.Trim();
        _item.PhuongThuc = _cbPhuongThuc.Text.Trim();
        _item.NoiChiTieu = _txtNoi.Text.Trim();
        _item.GhiChu = _txtGhiChu.Text.Trim();

        // Nhớ phương thức thanh toán mới gõ vào
        _store.AddPaymentMethodIfMissing(_item.PhuongThuc);

        DialogResult = DialogResult.OK;
        Close();
    }

    private void Warn(string message, Control focus)
    {
        MessageBox.Show(this, message, "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        focus.Focus();
    }
}
