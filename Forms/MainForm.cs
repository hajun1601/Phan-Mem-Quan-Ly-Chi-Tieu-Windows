using QuanLyChiTieu.Models;
using QuanLyChiTieu.Services;

namespace QuanLyChiTieu.Forms;

public class MainForm : Form
{
    private readonly DataStore _store = new();

    private readonly DataGridView _grid = new();
    private readonly ComboBox _cbPreset = new();
    private readonly DateTimePicker _dtFrom = new();
    private readonly DateTimePicker _dtTo = new();
    private readonly ComboBox _cbLoai = new();
    private readonly ComboBox _cbDanhMuc = new();
    private readonly TextBox _txtSearch = new();
    private readonly Label _lblThu = new();
    private readonly Label _lblChi = new();
    private readonly Label _lblSoDu = new();
    private readonly Label _lblCount = new();

    private List<GiaoDich> _filtered = new();
    private bool _loading = true;

    public MainForm()
    {
        _store.Load();

        Theme.StyleForm(this);
        Text = "Quản Lý Chi Tiêu";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1240, 760);
        MinimumSize = new Size(1180, 640);
        KeyPreview = true;

        BuildUi();

        _cbPreset.SelectedIndex = 0;
        _cbLoai.SelectedIndex = 0;
        ApplyPreset(0);
        ReloadCategoryFilter();
        _loading = false;
        ApplyFilter();

        KeyDown += (_, e) =>
        {
            if (e.Control && e.KeyCode == Keys.N) { AddItem(); e.Handled = true; }
        };
    }

    // ================================================================== GIAO DIỆN

    private void BuildUi()
    {
        SuspendLayout();

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = Theme.Bg
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));   // header
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));  // thẻ tổng kết
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));   // bộ lọc
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));   // thanh nút
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // bảng

        root.Controls.Add(BuildHeader(), 0, 0);
        root.Controls.Add(BuildCards(), 0, 1);
        root.Controls.Add(BuildFilterBar(), 0, 2);
        root.Controls.Add(BuildToolbar(), 0, 3);
        root.Controls.Add(BuildGrid(), 0, 4);

        Controls.Add(root);
        ResumeLayout();
    }

    private Control BuildHeader()
    {
        var header = new GradientPanel { Dock = DockStyle.Fill, Margin = new Padding(0) };

        var logo = new PictureBox
        {
            Image = Theme.Logo(),
            SizeMode = PictureBoxSizeMode.Zoom,
            Size = new Size(64, 64),
            Location = new Point(18, 10),
            BackColor = Color.Transparent
        };

        var title = new Label
        {
            Text = "QUẢN LÝ CHI TIÊU",
            AutoSize = true,
            Font = Theme.F(20, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            Location = new Point(94, 8)
        };

        var sub = new Label
        {
            Text = "Ghi chép thu – chi  •  Nhiều danh mục  •  Nhập / Xuất CSV",
            AutoSize = true,
            Font = Theme.F(10),
            ForeColor = Color.FromArgb(255, 170, 195),
            BackColor = Color.Transparent,
            Location = new Point(97, 49)
        };

        header.Controls.AddRange(new Control[] { logo, title, sub });
        return header;
    }

    private Control BuildCards()
    {
        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Padding = new Padding(8, 8, 8, 0),
            BackColor = Theme.Bg
        };
        for (int i = 0; i < 3; i++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        table.Controls.Add(MakeCard("TỔNG THU", _lblThu, Theme.Income), 0, 0);
        table.Controls.Add(MakeCard("TỔNG CHI", _lblChi, Theme.Red), 1, 0);
        table.Controls.Add(MakeCard("SỐ DƯ (THU − CHI)", _lblSoDu, Theme.Pink), 2, 0);
        return table;
    }

    private static Control MakeCard(string caption, Label value, Color accent)
    {
        var card = new Panel { Dock = DockStyle.Fill, Margin = new Padding(6), BackColor = Theme.Panel };

        var cap = new Label
        {
            Text = caption,
            AutoSize = true,
            ForeColor = Theme.Muted,
            Font = Theme.F(9, FontStyle.Bold),
            Location = new Point(20, 12),
            BackColor = Color.Transparent
        };

        value.AutoSize = true;
        value.Text = "0 ₫";
        value.ForeColor = Theme.Text;
        value.Font = Theme.F(20, FontStyle.Bold);
        value.Location = new Point(18, 38);
        value.BackColor = Color.Transparent;

        card.Paint += (_, e) =>
        {
            using var b = new SolidBrush(accent);
            e.Graphics.FillRectangle(b, 0, 0, 6, card.Height);
        };

        card.Controls.AddRange(new Control[] { cap, value });
        return card;
    }

    private Control BuildFilterBar()
    {
        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            Padding = new Padding(10, 8, 0, 0),
            BackColor = Theme.Bg,
            Margin = new Padding(0)
        };

        // Thời gian
        _cbPreset.DropDownStyle = ComboBoxStyle.DropDownList;
        _cbPreset.Items.AddRange(new object[] { "Tháng này", "Tháng trước", "Năm nay", "Tất cả", "Tùy chọn" });
        _cbPreset.Width = 120;
        Theme.StyleInput(_cbPreset);
        _cbPreset.SelectedIndexChanged += (_, _) =>
        {
            if (_loading) return;
            ApplyPreset(_cbPreset.SelectedIndex);
            ApplyFilter();
        };

        Theme.StyleInput(_dtFrom);
        Theme.StyleInput(_dtTo);
        _dtFrom.Width = 112;
        _dtTo.Width = 112;
        _dtFrom.ValueChanged += (_, _) => OnDateChanged();
        _dtTo.ValueChanged += (_, _) => OnDateChanged();

        _cbLoai.DropDownStyle = ComboBoxStyle.DropDownList;
        _cbLoai.Items.AddRange(new object[] { "Tất cả", "Thu", "Chi" });
        _cbLoai.Width = 90;
        Theme.StyleInput(_cbLoai);
        _cbLoai.SelectedIndexChanged += (_, _) =>
        {
            if (_loading) return;
            ReloadCategoryFilter();
            ApplyFilter();
        };

        _cbDanhMuc.DropDownStyle = ComboBoxStyle.DropDownList;
        _cbDanhMuc.Width = 160;
        Theme.StyleInput(_cbDanhMuc);
        _cbDanhMuc.SelectedIndexChanged += (_, _) =>
        {
            if (!_loading) ApplyFilter();
        };

        Theme.StyleInput(_txtSearch);
        _txtSearch.Width = 170;
        _txtSearch.TextChanged += (_, _) =>
        {
            if (!_loading) ApplyFilter();
        };

        foreach (var c in new Control[] { _cbPreset, _dtFrom, _dtTo, _cbLoai, _cbDanhMuc, _txtSearch })
            c.Margin = new Padding(3, 4, 3, 3);

        flow.Controls.Add(MakeFilterLabel("Thời gian"));
        flow.Controls.Add(_cbPreset);
        flow.Controls.Add(MakeFilterLabel("Từ"));
        flow.Controls.Add(_dtFrom);
        flow.Controls.Add(MakeFilterLabel("Đến"));
        flow.Controls.Add(_dtTo);
        flow.Controls.Add(MakeFilterLabel("Loại"));
        flow.Controls.Add(_cbLoai);
        flow.Controls.Add(MakeFilterLabel("Danh mục"));
        flow.Controls.Add(_cbDanhMuc);
        flow.Controls.Add(MakeFilterLabel("Tìm kiếm"));
        flow.Controls.Add(_txtSearch);
        return flow;
    }

    private static Label MakeFilterLabel(string text) => new()
    {
        Text = text,
        AutoSize = true,
        ForeColor = Theme.Muted,
        Font = Theme.F(9.5f),
        Margin = new Padding(10, 9, 2, 0)
    };

    private Control BuildToolbar()
    {
        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            Padding = new Padding(8, 2, 0, 0),
            BackColor = Theme.Bg,
            Margin = new Padding(0)
        };

        var btnAdd = MakeButton("＋ Thêm giao dịch", true, (_, _) => AddItem());
        var btnEdit = MakeButton("Sửa", false, (_, _) => EditSelected());
        var btnDel = MakeButton("Xóa", false, (_, _) => DeleteSelected());
        var btnImport = MakeButton("⭳ Nhập CSV", false, (_, _) => ImportCsv());
        var btnExport = MakeButton("⭱ Xuất CSV", false, (_, _) => ExportCsv());
        var btnCat = MakeButton("Danh mục", false, (_, _) => ManageCategories());
        var btnStat = MakeButton("Thống kê", false, (_, _) => ShowStats());

        _lblCount.AutoSize = true;
        _lblCount.ForeColor = Theme.Muted;
        _lblCount.Margin = new Padding(14, 14, 0, 0);

        flow.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDel, btnImport, btnExport, btnCat, btnStat, _lblCount });
        return flow;
    }

    private static Button MakeButton(string text, bool primary, EventHandler onClick)
    {
        var b = new Button { Text = text };
        Theme.StyleButton(b, primary);
        b.Click += onClick;
        return b;
    }

    private Control BuildGrid()
    {
        Theme.StyleGrid(_grid);
        _grid.Dock = DockStyle.Fill;
        _grid.Margin = new Padding(12, 0, 12, 12);
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        AddColumn("Ngay", "Ngày", 10);
        AddColumn("Loai", "Loại", 6);
        AddColumn("DanhMuc", "Danh mục", 14);
        AddColumn("NoiDung", "Nội dung", 22);
        AddColumn("SoTien", "Số tiền", 13, DataGridViewContentAlignment.MiddleRight);
        AddColumn("PhuongThuc", "Thanh toán", 12);
        AddColumn("Noi", "Nơi chi tiêu / Nguồn", 13);
        AddColumn("GhiChu", "Ghi chú", 14);

        _grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0) EditSelected();
        };
        _grid.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Delete) { DeleteSelected(); e.Handled = true; }
            else if (e.KeyCode == Keys.Enter) { EditSelected(); e.Handled = true; }
        };

        return _grid;
    }

    private void AddColumn(string name, string header, float weight,
        DataGridViewContentAlignment align = DataGridViewContentAlignment.MiddleLeft)
    {
        var col = new DataGridViewTextBoxColumn
        {
            Name = name,
            HeaderText = header,
            FillWeight = weight,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        col.DefaultCellStyle.Alignment = align;
        _grid.Columns.Add(col);
    }

    // ================================================================== BỘ LỌC

    private void OnDateChanged()
    {
        if (_loading) return;
        _loading = true;
        _cbPreset.SelectedIndex = 4; // Tùy chọn
        _loading = false;
        ApplyFilter();
    }

    private void ApplyPreset(int index)
    {
        var today = DateTime.Today;
        DateTime from, to;

        switch (index)
        {
            case 0:
                from = new DateTime(today.Year, today.Month, 1);
                to = from.AddMonths(1).AddDays(-1);
                break;
            case 1:
                from = new DateTime(today.Year, today.Month, 1).AddMonths(-1);
                to = from.AddMonths(1).AddDays(-1);
                break;
            case 2:
                from = new DateTime(today.Year, 1, 1);
                to = new DateTime(today.Year, 12, 31);
                break;
            case 3:
                var all = _store.Data.GiaoDichs;
                from = all.Count > 0 ? all.Min(g => g.Ngay).Date : today.AddYears(-1);
                to = all.Count > 0 ? all.Max(g => g.Ngay).Date : today;
                if (to < today) to = today;
                break;
            default:
                return;
        }

        var prev = _loading;
        _loading = true;
        _dtFrom.Value = from;
        _dtTo.Value = to;
        _loading = prev;
    }

    private void ReloadCategoryFilter()
    {
        var prev = _cbDanhMuc.SelectedItem as string;
        var prevLoading = _loading;
        _loading = true;

        var names = _store.Data.DanhMucs
            .Where(d => _cbLoai.SelectedIndex == 0 ||
                        (_cbLoai.SelectedIndex == 1 && d.Loai == LoaiGiaoDich.Thu) ||
                        (_cbLoai.SelectedIndex == 2 && d.Loai == LoaiGiaoDich.Chi))
            .Select(d => d.Ten)
            .Distinct(StringComparer.CurrentCultureIgnoreCase)
            .OrderBy(x => x, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        _cbDanhMuc.Items.Clear();
        _cbDanhMuc.Items.Add("Tất cả");
        foreach (var n in names) _cbDanhMuc.Items.Add(n);

        int idx = prev != null ? _cbDanhMuc.Items.IndexOf(prev) : 0;
        _cbDanhMuc.SelectedIndex = idx >= 0 ? idx : 0;

        _loading = prevLoading;
    }

    private void ApplyFilter()
    {
        var from = _dtFrom.Value.Date;
        var to = _dtTo.Value.Date;

        IEnumerable<GiaoDich> q = _store.Data.GiaoDichs.Where(g => g.Ngay.Date >= from && g.Ngay.Date <= to);

        if (_cbLoai.SelectedIndex == 1) q = q.Where(g => g.Loai == LoaiGiaoDich.Thu);
        else if (_cbLoai.SelectedIndex == 2) q = q.Where(g => g.Loai == LoaiGiaoDich.Chi);

        if (_cbDanhMuc.SelectedIndex > 0 && _cbDanhMuc.SelectedItem is string dm)
            q = q.Where(g => string.Equals(g.DanhMuc, dm, StringComparison.CurrentCultureIgnoreCase));

        var kw = _txtSearch.Text.Trim();
        if (kw.Length > 0)
        {
            q = q.Where(g => Has(g.NoiDung, kw) || Has(g.NoiChiTieu, kw) || Has(g.GhiChu, kw) ||
                             Has(g.DanhMuc, kw) || Has(g.PhuongThuc, kw));
        }

        _filtered = q.OrderByDescending(g => g.Ngay).ToList();
        FillGrid();
        UpdateSummary();
    }

    private static bool Has(string s, string kw) =>
        s.Contains(kw, StringComparison.CurrentCultureIgnoreCase);

    private void FillGrid()
    {
        _grid.SuspendLayout();
        _grid.Rows.Clear();

        foreach (var g in _filtered)
        {
            bool thu = g.Loai == LoaiGiaoDich.Thu;
            int i = _grid.Rows.Add(
                g.Ngay.ToString("dd/MM/yyyy"),
                thu ? "Thu" : "Chi",
                g.DanhMuc,
                g.NoiDung,
                (thu ? "+ " : "− ") + Theme.Money(g.SoTien),
                g.PhuongThuc,
                g.NoiChiTieu,
                g.GhiChu);

            var row = _grid.Rows[i];
            row.Tag = g;
            var color = thu ? Theme.Income : Theme.Pink;
            row.Cells[1].Style.ForeColor = color;
            row.Cells[4].Style.ForeColor = color;
            row.Cells[4].Style.Font = Theme.F(10, FontStyle.Bold);
        }

        _grid.ClearSelection();
        _grid.ResumeLayout();
    }

    private void UpdateSummary()
    {
        decimal thu = _filtered.Where(g => g.Loai == LoaiGiaoDich.Thu).Sum(g => g.SoTien);
        decimal chi = _filtered.Where(g => g.Loai == LoaiGiaoDich.Chi).Sum(g => g.SoTien);
        decimal du = thu - chi;

        _lblThu.Text = Theme.Money(thu);
        _lblThu.ForeColor = Theme.Income;
        _lblChi.Text = Theme.Money(chi);
        _lblChi.ForeColor = Theme.Pink;
        _lblSoDu.Text = (du < 0 ? "− " : "") + Theme.Money(Math.Abs(du));
        _lblSoDu.ForeColor = du < 0 ? Theme.Red : Color.White;
        _lblCount.Text = $"{_filtered.Count} giao dịch";
    }

    // ================================================================== THAO TÁC

    private void AfterDataChanged(DateTime? ensureVisible = null)
    {
        if (ensureVisible.HasValue)
        {
            var d = ensureVisible.Value.Date;
            bool changed = false;
            _loading = true;
            if (d < _dtFrom.Value.Date) { _dtFrom.Value = d; changed = true; }
            if (d > _dtTo.Value.Date) { _dtTo.Value = d; changed = true; }
            if (changed) _cbPreset.SelectedIndex = 4;
            _loading = false;
        }

        ReloadCategoryFilter();
        ApplyFilter();
    }

    private void AddItem()
    {
        using var f = new GiaoDichForm(_store, null);
        if (f.ShowDialog(this) != DialogResult.OK) return;

        _store.Data.GiaoDichs.Add(f.Result);
        _store.Save();
        AfterDataChanged(f.Result.Ngay);
    }

    private List<GiaoDich> SelectedItems() =>
        _grid.SelectedRows.Cast<DataGridViewRow>()
            .OrderBy(r => r.Index)
            .Select(r => r.Tag as GiaoDich)
            .Where(g => g != null)
            .Select(g => g!)
            .ToList();

    private void EditSelected()
    {
        var sel = SelectedItems();
        if (sel.Count == 0)
        {
            MessageBox.Show(this, "Hãy chọn một giao dịch trong bảng để sửa.", "Chưa chọn",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var f = new GiaoDichForm(_store, sel[0]);
        if (f.ShowDialog(this) != DialogResult.OK) return;

        var r = f.Result;
        int idx = _store.Data.GiaoDichs.FindIndex(x => x.Id == r.Id);
        if (idx >= 0) _store.Data.GiaoDichs[idx] = r;
        _store.Save();
        AfterDataChanged(r.Ngay);
    }

    private void DeleteSelected()
    {
        var sel = SelectedItems();
        if (sel.Count == 0)
        {
            MessageBox.Show(this, "Hãy chọn giao dịch cần xóa.", "Chưa chọn",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var msg = sel.Count == 1
            ? $"Xóa giao dịch \"{sel[0].NoiDung}\" ({Theme.Money(sel[0].SoTien)})?"
            : $"Xóa {sel.Count} giao dịch đã chọn?";
        if (MessageBox.Show(this, msg, "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        var ids = sel.Select(s => s.Id).ToHashSet();
        _store.Data.GiaoDichs.RemoveAll(g => ids.Contains(g.Id));
        _store.Save();
        AfterDataChanged();
    }

    private void ManageCategories()
    {
        using var f = new DanhMucForm(_store);
        f.ShowDialog(this);
        AfterDataChanged();
    }

    private void ShowStats()
    {
        var from = _dtFrom.Value.Date;
        var to = _dtTo.Value.Date;
        using var f = new ThongKeForm(_filtered, $"Từ {from:dd/MM/yyyy} đến {to:dd/MM/yyyy}");
        f.ShowDialog(this);
    }

    // ================================================================== NHẬP / XUẤT

    private void ExportCsv()
    {
        if (_store.Data.GiaoDichs.Count == 0)
        {
            MessageBox.Show(this, "Chưa có giao dịch nào để xuất.", "Không có dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        List<GiaoDich> data = _store.Data.GiaoDichs;
        if (_filtered.Count != _store.Data.GiaoDichs.Count)
        {
            var ask = MessageBox.Show(this,
                $"Bạn muốn xuất theo bộ lọc hiện tại ({_filtered.Count} giao dịch)?\n\n" +
                $"Yes = chỉ các giao dịch đang hiển thị\nNo = toàn bộ {_store.Data.GiaoDichs.Count} giao dịch",
                "Xuất CSV", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (ask == DialogResult.Cancel) return;
            if (ask == DialogResult.Yes) data = _filtered;
        }

        using var dlg = new SaveFileDialog
        {
            Title = "Xuất giao dịch ra CSV",
            Filter = "CSV (*.csv)|*.csv",
            FileName = $"ChiTieu_{DateTime.Now:yyyyMMdd_HHmm}.csv"
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            CsvService.Export(dlg.FileName, data);
            MessageBox.Show(this, $"Đã xuất {data.Count} giao dịch.\n{dlg.FileName}\n\n" +
                                  "File mở được bằng Excel (đã hỗ trợ tiếng Việt).",
                "Xuất thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Không ghi được file:\n" + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string Key(GiaoDich g) =>
        $"{g.Ngay:yyyyMMdd}|{g.Loai}|{g.DanhMuc.ToLowerInvariant()}|{g.SoTien}|{g.NoiDung.ToLowerInvariant()}";

    private void ImportCsv()
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Nhập giao dịch từ CSV",
            Filter = "CSV (*.csv)|*.csv|Tất cả (*.*)|*.*"
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        ImportResult result;
        try
        {
            result = CsvService.Import(dlg.FileName);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Không đọc được file:\n" + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // Chỉ so trùng với dữ liệu đã có sẵn (không loại các dòng giống nhau trong cùng file,
        // vì có thể là 2 lần chi giống nhau trong một ngày).
        var existing = new HashSet<string>(_store.Data.GiaoDichs.Select(Key));
        int added = 0, duplicate = 0;
        DateTime? minDate = null, maxDate = null;

        foreach (var g in result.Items)
        {
            if (existing.Contains(Key(g)))
            {
                duplicate++;
                continue;
            }

            _store.AddCategory(g.DanhMuc, g.Loai);
            _store.AddPaymentMethodIfMissing(g.PhuongThuc);
            _store.Data.GiaoDichs.Add(g);
            added++;

            if (minDate == null || g.Ngay < minDate) minDate = g.Ngay;
            if (maxDate == null || g.Ngay > maxDate) maxDate = g.Ngay;
        }

        if (added > 0) _store.Save();

        var msg = $"Đã nhập: {added} giao dịch\nBỏ qua (trùng): {duplicate}\nDòng lỗi: {result.Errors.Count}";
        if (result.Errors.Count > 0)
        {
            msg += "\n\n" + string.Join("\n", result.Errors.Take(8));
            if (result.Errors.Count > 8) msg += $"\n... và {result.Errors.Count - 8} lỗi khác";
        }

        MessageBox.Show(this, msg, "Kết quả nhập CSV", MessageBoxButtons.OK,
            result.Errors.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

        if (added > 0)
        {
            AfterDataChanged(minDate);
            AfterDataChanged(maxDate);
        }
    }
}
