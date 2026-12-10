using QuanLyChiTieu.Models;

namespace QuanLyChiTieu.Forms;

public record BarItem(string Name, decimal Value);

/// <summary>Biểu đồ cột ngang, tự vẽ, có thanh cuộn khi nhiều mục.</summary>
public class BarChartPanel : Panel
{
    private const int RowH = 40;
    private List<BarItem> _items = new();
    private decimal _total;

    public Color BarColor { get; set; } = Theme.Red;

    public BarChartPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        AutoScroll = true;
        BackColor = Theme.Panel;
    }

    public void SetData(IEnumerable<BarItem> items)
    {
        _items = items.OrderByDescending(i => i.Value).ToList();
        _total = _items.Sum(i => i.Value);
        AutoScrollMinSize = new Size(0, _items.Count * RowH + 16);
        Invalidate();
    }

    protected override void OnScroll(ScrollEventArgs se)
    {
        base.OnScroll(se);
        Invalidate();
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;

        if (_items.Count == 0)
        {
            TextRenderer.DrawText(g, "Chưa có dữ liệu", Theme.F(10), ClientRectangle, Theme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        g.TranslateTransform(AutoScrollPosition.X, AutoScrollPosition.Y);

        const int nameW = 150;
        const int valueW = 190;
        int barX = 12 + nameW + 8;
        int barW = Math.Max(40, ClientSize.Width - barX - valueW - 12);
        decimal max = _items.Max(i => i.Value);
        if (max <= 0) max = 1;

        using var track = new SolidBrush(Theme.Panel2);
        using var bar = new SolidBrush(BarColor);

        for (int i = 0; i < _items.Count; i++)
        {
            var it = _items[i];
            int y = 8 + i * RowH;

            TextRenderer.DrawText(g, it.Name, Theme.F(10),
                new Rectangle(12, y, nameW, RowH - 8), Theme.Text,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

            var trackRect = new Rectangle(barX, y + 8, barW, RowH - 24);
            g.FillRectangle(track, trackRect);
            int w = (int)(trackRect.Width * (double)(it.Value / max));
            if (w < 3) w = 3;
            g.FillRectangle(bar, new Rectangle(trackRect.X, trackRect.Y, w, trackRect.Height));

            double pct = _total > 0 ? (double)(it.Value / _total) * 100 : 0;
            TextRenderer.DrawText(g, $"{Theme.Money(it.Value)}  ({pct:0.#}%)", Theme.F(9.5f),
                new Rectangle(barX + barW + 6, y, valueW, RowH - 8), Theme.Text,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
        }
    }
}

/// <summary>Thống kê thu / chi theo danh mục cho danh sách giao dịch đang lọc.</summary>
public class ThongKeForm : Form
{
    public ThongKeForm(List<GiaoDich> items, string periodText)
    {
        Theme.StyleForm(this);
        Text = "Thống kê theo danh mục";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1100, 620);
        MinimumSize = new Size(900, 480);

        decimal thu = items.Where(i => i.Loai == LoaiGiaoDich.Thu).Sum(i => i.SoTien);
        decimal chi = items.Where(i => i.Loai == LoaiGiaoDich.Chi).Sum(i => i.SoTien);

        var summary = new Label
        {
            Dock = DockStyle.Top,
            Height = 78,
            Padding = new Padding(20, 10, 20, 0),
            Font = Theme.F(11),
            ForeColor = Theme.Text,
            Text = $"{periodText}   •   {items.Count} giao dịch\r\n" +
                   $"Tổng thu: {Theme.Money(thu)}     Tổng chi: {Theme.Money(chi)}     " +
                   $"Chênh lệch: {Theme.Money(thu - chi)}"
        };

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(12, 0, 12, 12)
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        grid.Controls.Add(MakeSection("CHI TIÊU THEO DANH MỤC", Theme.Red, Theme.Pink,
            Group(items, LoaiGiaoDich.Chi)), 0, 0);
        grid.Controls.Add(MakeSection("THU NHẬP THEO DANH MỤC", Theme.Income, Theme.Income,
            Group(items, LoaiGiaoDich.Thu)), 1, 0);

        Controls.Add(grid);
        Controls.Add(summary);
    }

    private static List<BarItem> Group(IEnumerable<GiaoDich> items, LoaiGiaoDich loai) =>
        items.Where(i => i.Loai == loai)
            .GroupBy(i => i.DanhMuc)
            .Select(g => new BarItem(g.Key, g.Sum(x => x.SoTien)))
            .ToList();

    private static Control MakeSection(string title, Color barColor, Color titleColor, List<BarItem> data)
    {
        var host = new Panel { Dock = DockStyle.Fill, Margin = new Padding(6), BackColor = Theme.Panel };

        var chart = new BarChartPanel { Dock = DockStyle.Fill, BarColor = barColor };
        chart.SetData(data);

        var lbl = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 44,
            Font = Theme.F(11, FontStyle.Bold),
            ForeColor = titleColor,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 0, 0),
            BackColor = Theme.Panel
        };

        host.Controls.Add(chart);
        host.Controls.Add(lbl);
        return host;
    }
}
