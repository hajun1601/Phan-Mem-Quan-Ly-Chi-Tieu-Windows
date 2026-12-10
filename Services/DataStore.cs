using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using QuanLyChiTieu.Models;

namespace QuanLyChiTieu.Services;

/// <summary>Lưu / đọc dữ liệu ra file JSON trong %AppData%\QuanLyChiTieu\data.json</summary>
public class DataStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() }
    };

    public string FilePath { get; }
    public DuLieuApp Data { get; private set; } = new();

    public DataStore()
    {
        var dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "QuanLyChiTieu");
        Directory.CreateDirectory(dir);
        FilePath = Path.Combine(dir, "data.json");
    }

    public void Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var json = File.ReadAllText(FilePath);
                Data = JsonSerializer.Deserialize<DuLieuApp>(json, Options) ?? new DuLieuApp();
            }
        }
        catch
        {
            // File hỏng: sao lưu lại rồi bắt đầu dữ liệu mới
            try { File.Copy(FilePath, FilePath + ".loi.bak", true); } catch { /* bỏ qua */ }
            Data = new DuLieuApp();
        }

        EnsureDefaults();
    }

    public void Save()
    {
        var tmp = FilePath + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(Data, Options));
        File.Move(tmp, FilePath, true);
    }

    private void EnsureDefaults()
    {
        if (Data.DanhMucs.Count == 0)
        {
            string[] chi =
            {
                "Ăn uống", "Đi lại", "Nhà ở", "Điện nước & Internet", "Mua sắm",
                "Giải trí", "Sức khỏe", "Giáo dục", "Quà tặng & Từ thiện", "Hóa đơn khác", "Khác"
            };
            string[] thu = { "Lương", "Thưởng", "Kinh doanh", "Được cho / tặng", "Lãi đầu tư", "Khác" };

            foreach (var c in chi) Data.DanhMucs.Add(new DanhMucItem { Ten = c, Loai = LoaiGiaoDich.Chi });
            foreach (var t in thu) Data.DanhMucs.Add(new DanhMucItem { Ten = t, Loai = LoaiGiaoDich.Thu });
        }

        if (Data.PhuongThucs.Count == 0)
        {
            Data.PhuongThucs.AddRange(new[]
            {
                "Tiền mặt", "Chuyển khoản", "Thẻ ngân hàng", "Thẻ tín dụng", "Ví điện tử (Momo/ZaloPay...)"
            });
        }
    }

    public List<string> Categories(LoaiGiaoDich loai) =>
        Data.DanhMucs.Where(d => d.Loai == loai)
            .Select(d => d.Ten)
            .OrderBy(x => x, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

    /// <summary>Thêm danh mục. Trả về false nếu đã tồn tại.</summary>
    public bool AddCategory(string name, LoaiGiaoDich loai)
    {
        name = name.Trim();
        if (name.Length == 0) return false;
        if (Data.DanhMucs.Any(d => d.Loai == loai &&
                                   string.Equals(d.Ten, name, StringComparison.CurrentCultureIgnoreCase)))
            return false;
        Data.DanhMucs.Add(new DanhMucItem { Ten = name, Loai = loai });
        return true;
    }

    public void AddPaymentMethodIfMissing(string name)
    {
        name = name.Trim();
        if (name.Length == 0) return;
        if (!Data.PhuongThucs.Any(p => string.Equals(p, name, StringComparison.CurrentCultureIgnoreCase)))
            Data.PhuongThucs.Add(name);
    }
}
