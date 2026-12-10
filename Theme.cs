using System.Drawing.Drawing2D;
using System.Globalization;
using System.Reflection;

namespace QuanLyChiTieu;

/// <summary>Màu sắc & style dùng chung: đen – đỏ – hồng.</summary>
public static class Theme
{
    public static readonly Color Bg = Color.FromArgb(14, 9, 12);
    public static readonly Color Panel = Color.FromArgb(28, 17, 22);
    public static readonly Color Panel2 = Color.FromArgb(42, 25, 32);
    public static readonly Color Red = Color.FromArgb(225, 29, 72);
    public static readonly Color RedDark = Color.FromArgb(150, 20, 52);
    public static readonly Color Pink = Color.FromArgb(255, 105, 150);
    public static readonly Color Text = Color.FromArgb(250, 232, 238);
    public static readonly Color Muted = Color.FromArgb(165, 138, 148);
    public static readonly Color Income = Color.FromArgb(74, 222, 128);
    public static readonly Color Border = Color.FromArgb(78, 38, 52);

    public static readonly CultureInfo Vn = new("vi-VN");

    private static Icon? _icon;

    public static Font F(float size, FontStyle style = FontStyle.Regular) => new("Segoe UI", size, style);

    public static string Money(decimal v) => v.ToString("N0", Vn) + " ₫";

    /// <summary>Lấy số từ chuỗi người dùng nhập (bỏ dấu chấm, phẩy, khoảng trắng).</summary>
    public static decimal ParseMoney(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return 0;
        var digits = new string(s.Where(char.IsDigit).ToArray());
        if (digits.Length == 0 || digits.Length > 15) return 0;
        return decimal.Parse(digits, CultureInfo.InvariantCulture);
    }

    private static Stream? Res(string name) =>
        Assembly.GetExecutingAssembly().GetManifestResourceStream("QuanLyChiTieu.Assets." + name);

    public static Icon? AppIcon()
    {
        if (_icon != null) return _icon;
        using var s = Res("app.ico");
        if (s == null) return null;
        _icon = new Icon(s, new Size(32, 32));
        return _icon;
    }

    public static Image? Logo()
    {
        using var s = Res("logo_circle.png");
        if (s == null) return null;
        var ms = new MemoryStream();
        s.CopyTo(ms);
        ms.Position = 0;
        return Image.FromStream(ms);
    }

    public static void StyleForm(Form f)
    {
        f.AutoScaleDimensions = new SizeF(96F, 96F);
        f.AutoScaleMode = AutoScaleMode.Dpi;
        f.BackColor = Bg;
        f.ForeColor = Text;
        f.Font = F(10);
        f.Icon = AppIcon();
    }

    public static void StyleButton(Button b, bool primary = false)
    {
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = primary ? 0 : 1;
        b.FlatAppearance.BorderColor = Border;
        b.BackColor = primary ? Red : Panel2;
        b.ForeColor = Color.White;
        b.FlatAppearance.MouseOverBackColor = primary ? Color.FromArgb(244, 63, 105) : Color.FromArgb(70, 36, 49);
        b.FlatAppearance.MouseDownBackColor = RedDark;
        b.Font = F(10, primary ? FontStyle.Bold : FontStyle.Regular);
        b.Cursor = Cursors.Hand;
        b.UseVisualStyleBackColor = false;
        b.AutoSize = true;
        b.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        b.MinimumSize = new Size(0, 38);
        b.Padding = new Padding(10, 0, 10, 0);
        b.Margin = new Padding(4, 6, 4, 6);
    }

    public static void StyleInput(Control c)
    {
        c.BackColor = Panel2;
        c.ForeColor = Text;
        c.Font = F(10);
        if (c is TextBox tb) tb.BorderStyle = BorderStyle.FixedSingle;
        if (c is ComboBox cb) cb.FlatStyle = FlatStyle.Flat;
        if (c is DateTimePicker dt)
        {
            dt.Format = DateTimePickerFormat.Custom;
            dt.CustomFormat = "dd/MM/yyyy";
            dt.CalendarMonthBackground = Panel2;
            dt.CalendarForeColor = Text;
            dt.CalendarTitleBackColor = RedDark;
            dt.CalendarTitleForeColor = Color.White;
            dt.CalendarTrailingForeColor = Muted;
        }
        if (c is ListBox lb) lb.BorderStyle = BorderStyle.FixedSingle;
    }

    public static void StyleGrid(DataGridView g)
    {
        g.BackgroundColor = Panel;
        g.BorderStyle = BorderStyle.None;
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = 40;
        g.ColumnHeadersDefaultCellStyle.BackColor = RedDark;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = RedDark;
        g.ColumnHeadersDefaultCellStyle.Font = F(10, FontStyle.Bold);
        g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
        g.DefaultCellStyle.BackColor = Panel;
        g.DefaultCellStyle.ForeColor = Text;
        g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(125, 22, 55);
        g.DefaultCellStyle.SelectionForeColor = Color.White;
        g.DefaultCellStyle.Font = F(10);
        g.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(35, 21, 27);
        g.GridColor = Border;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.RowHeadersVisible = false;
        g.RowTemplate.Height = 36;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.ReadOnly = true;
        g.MultiSelect = true;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    }
}

/// <summary>Panel có nền chuyển màu đen → đỏ sẫm, dùng cho phần đầu ứng dụng.</summary>
public class GradientPanel : Panel
{
    public GradientPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (Width <= 0 || Height <= 0) return;
        using var br = new LinearGradientBrush(ClientRectangle,
            Color.FromArgb(12, 8, 10), Color.FromArgb(140, 16, 50), LinearGradientMode.Horizontal);
        e.Graphics.FillRectangle(br, ClientRectangle);

        using var line = new Pen(Theme.Pink, 2);
        e.Graphics.DrawLine(line, 0, Height - 1, Width, Height - 1);
    }
}
