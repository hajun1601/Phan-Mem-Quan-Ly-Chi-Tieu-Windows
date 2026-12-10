using QuanLyChiTieu.Models;
using QuanLyChiTieu.Services;

namespace QuanLyChiTieu.Forms;

/// <summary>Quản lý danh mục chi, danh mục thu và phương thức thanh toán.</summary>
public class DanhMucForm : Form
{
    private readonly DataStore _store;
    private readonly RadioButton _rbChi = new() { Text = "Danh mục chi", AutoSize = true, Checked = true };
    private readonly RadioButton _rbThu = new() { Text = "Danh mục thu", AutoSize = true };
    private readonly RadioButton _rbPt = new() { Text = "Phương thức thanh toán", AutoSize = true };
    private readonly ListBox _list = new();
    private readonly TextBox _txt = new();
    private readonly Label _info = new();

    // 0 = chi, 1 = thu, 2 = phương thức thanh toán
    private int Mode => _rbChi.Checked ? 0 : _rbThu.Checked ? 1 : 2;
    private LoaiGiaoDich Loai => Mode == 1 ? LoaiGiaoDich.Thu : LoaiGiaoDich.Chi;

    public DanhMucForm(DataStore store)
    {
        _store = store;
        BuildUi();
        Reload();
    }

    private void BuildUi()
    {
        Theme.StyleForm(this);
        Text = "Quản lý danh mục";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(560, 560);

        var modes = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 52,
            Padding = new Padding(16, 12, 0, 0),
            WrapContents = false
        };
        foreach (var rb in new[] { _rbChi, _rbThu, _rbPt })
        {
            rb.ForeColor = Theme.Text;
            rb.Font = Theme.F(10, FontStyle.Bold);
            rb.Margin = new Padding(0, 0, 20, 0);
            rb.CheckedChanged += (_, _) => { if (((RadioButton)rb).Checked) Reload(); };
            modes.Controls.Add(rb);
        }

        _list.Dock = DockStyle.Fill;
        _list.Font = Theme.F(11);
        _list.ItemHeight = 28;
        _list.DrawMode = DrawMode.OwnerDrawFixed;
        _list.DrawItem += DrawListItem;
        Theme.StyleInput(_list);
        _list.Font = Theme.F(11);
        _list.BackColor = Theme.Panel;
        _list.SelectedIndexChanged += (_, _) =>
        {
            if (_list.SelectedItem is string s) _txt.Text = s;
            UpdateInfo();
        };

        var listHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 4, 16, 8) };
        listHost.Controls.Add(_list);

        _info.Dock = DockStyle.Bottom;
        _info.Height = 26;
        _info.ForeColor = Theme.Muted;
        _info.Padding = new Padding(16, 0, 0, 0);
        _info.TextAlign = ContentAlignment.MiddleLeft;

        // Khu vực nhập + nút
        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 118 };
        Theme.StyleInput(_txt);
        _txt.Location = new Point(16, 12);
        _txt.Width = 528;
        _txt.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        var btnAdd = MakeButton("＋ Thêm mới", true);
        var btnRename = MakeButton("Đổi tên mục đang chọn", false);
        var btnDelete = MakeButton("Xóa", false);
        var btnClose = MakeButton("Đóng", false);
        btnAdd.Click += (_, _) => AddItem();
        btnRename.Click += (_, _) => RenameItem();
        btnDelete.Click += (_, _) => DeleteItem();
        btnClose.DialogResult = DialogResult.OK;

        var buttons = new FlowLayoutPanel
        {
            Location = new Point(10, 52),
            Size = new Size(540, 54),
            WrapContents = false
        };
        buttons.Controls.AddRange(new Control[] { btnAdd, btnRename, btnDelete, btnClose });
        bottom.Controls.AddRange(new Control[] { _txt, buttons });

        Controls.Add(listHost);
        Controls.Add(_info);
        Controls.Add(bottom);
        Controls.Add(modes);
        AcceptButton = null;
        CancelButton = btnClose;
    }

    private static Button MakeButton(string text, bool primary)
    {
        var b = new Button { Text = text };
        Theme.StyleButton(b, primary);
        return b;
    }

    private void DrawListItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0) return;
        bool selected = (e.State & DrawItemState.Selected) != 0;
        using var back = new SolidBrush(selected ? Color.FromArgb(125, 22, 55) : (e.Index % 2 == 0 ? Theme.Panel : Color.FromArgb(35, 21, 27)));
        e.Graphics.FillRectangle(back, e.Bounds);
        TextRenderer.DrawText(e.Graphics, _list.Items[e.Index]?.ToString() ?? "", _list.Font,
            new Rectangle(e.Bounds.X + 10, e.Bounds.Y, e.Bounds.Width - 10, e.Bounds.Height),
            selected ? Color.White : Theme.Text,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
    }

    // ------------------------------------------------------------------ dữ liệu

    private List<string> Names() => Mode switch
    {
        0 => _store.Data.DanhMucs.Where(d => d.Loai == LoaiGiaoDich.Chi).Select(d => d.Ten).ToList(),
        1 => _store.Data.DanhMucs.Where(d => d.Loai == LoaiGiaoDich.Thu).Select(d => d.Ten).ToList(),
        _ => _store.Data.PhuongThucs.ToList()
    };

    private static bool Eq(string a, string b) =>
        string.Equals(a, b, StringComparison.CurrentCultureIgnoreCase);

    private int UsedCount(string name) => Mode == 2
        ? _store.Data.GiaoDichs.Count(g => Eq(g.PhuongThuc, name))
        : _store.Data.GiaoDichs.Count(g => g.Loai == Loai && Eq(g.DanhMuc, name));

    private void Reload(string? select = null)
    {
        _list.Items.Clear();
        foreach (var n in Names().OrderBy(x => x, StringComparer.CurrentCultureIgnoreCase))
            _list.Items.Add(n);

        if (select != null)
        {
            int idx = _list.Items.IndexOf(select);
            if (idx >= 0) _list.SelectedIndex = idx;
        }
        else
        {
            _txt.Clear();
        }
        UpdateInfo();
    }

    private void UpdateInfo()
    {
        if (_list.SelectedItem is string s)
            _info.Text = $"\"{s}\" đang được dùng trong {UsedCount(s)} giao dịch.";
        else
            _info.Text = $"Tổng cộng {_list.Items.Count} mục. Chọn một mục để đổi tên hoặc xóa.";
    }

    private void AddItem()
    {
        var name = _txt.Text.Trim();
        if (name.Length == 0)
        {
            MessageBox.Show(this, "Hãy nhập tên cần thêm.", "Thiếu tên", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _txt.Focus();
            return;
        }
        if (Names().Any(n => Eq(n, name)))
        {
            MessageBox.Show(this, "Tên này đã tồn tại.", "Trùng tên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (Mode == 2) _store.Data.PhuongThucs.Add(name);
        else _store.Data.DanhMucs.Add(new DanhMucItem { Ten = name, Loai = Loai });

        _store.Save();
        Reload(name);
        _txt.Clear();
        _txt.Focus();
    }

    private void RenameItem()
    {
        if (_list.SelectedItem is not string old)
        {
            MessageBox.Show(this, "Hãy chọn một mục trong danh sách trước.", "Chưa chọn", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var name = _txt.Text.Trim();
        if (name.Length == 0 || name == old) return;
        if (Names().Any(n => Eq(n, name) && !Eq(n, old)))
        {
            MessageBox.Show(this, "Tên này đã tồn tại.", "Trùng tên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (Mode == 2)
        {
            int i = _store.Data.PhuongThucs.FindIndex(p => Eq(p, old));
            if (i >= 0) _store.Data.PhuongThucs[i] = name;
            foreach (var g in _store.Data.GiaoDichs.Where(g => Eq(g.PhuongThuc, old))) g.PhuongThuc = name;
        }
        else
        {
            var dm = _store.Data.DanhMucs.FirstOrDefault(d => d.Loai == Loai && Eq(d.Ten, old));
            if (dm != null) dm.Ten = name;
            foreach (var g in _store.Data.GiaoDichs.Where(g => g.Loai == Loai && Eq(g.DanhMuc, old))) g.DanhMuc = name;
        }

        _store.Save();
        Reload(name);
    }

    private void DeleteItem()
    {
        if (_list.SelectedItem is not string name)
        {
            MessageBox.Show(this, "Hãy chọn một mục trong danh sách trước.", "Chưa chọn", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        int used = UsedCount(name);
        if (used > 0)
        {
            MessageBox.Show(this,
                $"\"{name}\" đang được dùng trong {used} giao dịch nên không thể xóa.\n" +
                "Bạn có thể dùng \"Đổi tên\" để sửa tên (các giao dịch cũ sẽ tự cập nhật theo), " +
                "hoặc sửa / xóa các giao dịch đó trước.",
                "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show(this, $"Xóa \"{name}\"?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        if (Mode == 2) _store.Data.PhuongThucs.RemoveAll(p => Eq(p, name));
        else _store.Data.DanhMucs.RemoveAll(d => d.Loai == Loai && Eq(d.Ten, name));

        _store.Save();
        Reload();
    }
}
