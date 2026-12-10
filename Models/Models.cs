namespace QuanLyChiTieu.Models;

public enum LoaiGiaoDich
{
    Chi,
    Thu
}

/// <summary>Một khoản thu hoặc chi.</summary>
public class GiaoDich
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime Ngay { get; set; } = DateTime.Today;
    public LoaiGiaoDich Loai { get; set; } = LoaiGiaoDich.Chi;
    public string DanhMuc { get; set; } = "";
    public decimal SoTien { get; set; }
    public string PhuongThuc { get; set; } = "";
    public string NoiDung { get; set; } = "";
    public string NoiChiTieu { get; set; } = "";
    public string GhiChu { get; set; } = "";

    public GiaoDich Clone() => (GiaoDich)MemberwiseClone();
}

public class DanhMucItem
{
    public string Ten { get; set; } = "";
    public LoaiGiaoDich Loai { get; set; }
}

public class DuLieuApp
{
    public List<GiaoDich> GiaoDichs { get; set; } = new();
    public List<DanhMucItem> DanhMucs { get; set; } = new();
    public List<string> PhuongThucs { get; set; } = new();
}
