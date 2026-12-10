using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using QuanLyChiTieu.Models;

namespace QuanLyChiTieu.Services;

public class ImportResult
{
    public List<GiaoDich> Items { get; } = new();
    public List<string> Errors { get; } = new();
}

/// <summary>
/// Nhập / xuất CSV. Cột: Ngày, Loại, Danh mục, Số tiền, Phương thức, Nội dung, Nơi chi tiêu, Ghi chú
/// File xuất có dòng "sep=," ở đầu và BOM UTF-8 để Excel mở đúng tiếng Việt.
/// </summary>
public static class CsvService
{
    public static readonly string[] Headers =
    {
        "Ngày", "Loại", "Danh mục", "Số tiền", "Phương thức", "Nội dung", "Nơi chi tiêu", "Ghi chú"
    };

    private static readonly string[] DateFormats =
    {
        "yyyy-MM-dd", "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy", "yyyy/MM/dd",
        "yyyy-MM-dd HH:mm:ss", "dd/MM/yyyy HH:mm", "dd/MM/yyyy HH:mm:ss"
    };

    // ---------------------------------------------------------------- XUẤT

    public static void Export(string path, IEnumerable<GiaoDich> items)
    {
        var sb = new StringBuilder();
        sb.AppendLine("sep=,");
        sb.AppendLine(string.Join(",", Headers.Select(Escape)));

        foreach (var g in items.OrderBy(x => x.Ngay))
        {
            var fields = new[]
            {
                g.Ngay.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                g.Loai == LoaiGiaoDich.Thu ? "Thu" : "Chi",
                g.DanhMuc,
                g.SoTien.ToString("0.##", CultureInfo.InvariantCulture),
                g.PhuongThuc,
                g.NoiDung,
                g.NoiChiTieu,
                g.GhiChu
            };
            sb.AppendLine(string.Join(",", fields.Select(Escape)));
        }

        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
    }

    private static string Escape(string? s)
    {
        s ??= "";
        if (s.IndexOfAny(new[] { ',', ';', '"', '\r', '\n' }) >= 0)
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        return s;
    }

    // ---------------------------------------------------------------- NHẬP

    public static ImportResult Import(string path)
    {
        var result = new ImportResult();
        var text = File.ReadAllText(path, Encoding.UTF8);
        if (text.Length > 0 && text[0] == '\uFEFF') text = text[1..];

        char delimiter = ',';
        // Dòng "sep=x" (Excel)
        var firstLineEnd = text.IndexOf('\n');
        var firstLine = (firstLineEnd >= 0 ? text[..firstLineEnd] : text).Trim();
        if (firstLine.StartsWith("sep=", StringComparison.OrdinalIgnoreCase) && firstLine.Length >= 5)
        {
            delimiter = firstLine[4];
            text = firstLineEnd >= 0 ? text[(firstLineEnd + 1)..] : "";
        }
        else
        {
            int commas = firstLine.Count(c => c == ',');
            int semis = firstLine.Count(c => c == ';');
            int tabs = firstLine.Count(c => c == '\t');
            if (semis > commas && semis >= tabs) delimiter = ';';
            else if (tabs > commas) delimiter = '\t';
        }

        var rows = ParseCsv(text, delimiter);
        for (int i = 0; i < rows.Count; i++)
        {
            var r = rows[i];
            int lineNo = i + 1;
            if (r.All(string.IsNullOrWhiteSpace)) continue;

            // Bỏ qua dòng tiêu đề
            if (i == 0 && !TryParseDate(r[0], out _)) continue;

            if (r.Count < 4)
            {
                result.Errors.Add($"Dòng {lineNo}: thiếu cột (cần tối thiểu Ngày, Loại, Danh mục, Số tiền).");
                continue;
            }

            while (r.Count < 8) r.Add("");

            if (!TryParseDate(r[0], out var date))
            {
                result.Errors.Add($"Dòng {lineNo}: ngày không hợp lệ \"{r[0]}\".");
                continue;
            }

            var amount = ParseAmount(r[3]);
            if (amount <= 0)
            {
                result.Errors.Add($"Dòng {lineNo}: số tiền không hợp lệ \"{r[3]}\".");
                continue;
            }

            var loaiText = r[1].Trim().ToLowerInvariant();
            var loai = loaiText.StartsWith("thu") ? LoaiGiaoDich.Thu : LoaiGiaoDich.Chi;

            var danhMuc = r[2].Trim();
            if (danhMuc.Length == 0) danhMuc = "Khác";

            result.Items.Add(new GiaoDich
            {
                Ngay = date,
                Loai = loai,
                DanhMuc = danhMuc,
                SoTien = amount,
                PhuongThuc = r[4].Trim(),
                NoiDung = r[5].Trim(),
                NoiChiTieu = r[6].Trim(),
                GhiChu = r[7].Trim()
            });
        }

        return result;
    }

    private static bool TryParseDate(string s, out DateTime date) =>
        DateTime.TryParseExact(s.Trim(), DateFormats, CultureInfo.InvariantCulture,
            DateTimeStyles.None, out date);

    private static decimal ParseAmount(string raw)
    {
        var s = new string(raw.Where(c => char.IsDigit(c) || c == '.' || c == ',').ToArray());
        if (s.Length == 0) return 0;

        // 1.500.000 hoặc 1,500,000 -> dấu phân cách hàng nghìn
        if (Regex.IsMatch(s, @"^\d{1,3}([.,]\d{3})+$"))
            return decimal.Parse(new string(s.Where(char.IsDigit).ToArray()), CultureInfo.InvariantCulture);

        if (decimal.TryParse(s.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var v))
            return v;

        return 0;
    }

    private static List<List<string>> ParseCsv(string text, char delimiter)
    {
        var rows = new List<List<string>>();
        var row = new List<string>();
        var sb = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"') { sb.Append('"'); i++; }
                    else inQuotes = false;
                }
                else sb.Append(c);
            }
            else
            {
                if (c == '"') inQuotes = true;
                else if (c == delimiter) { row.Add(sb.ToString()); sb.Clear(); }
                else if (c == '\r') { /* bỏ qua */ }
                else if (c == '\n')
                {
                    row.Add(sb.ToString());
                    sb.Clear();
                    rows.Add(row);
                    row = new List<string>();
                }
                else sb.Append(c);
            }
        }

        if (sb.Length > 0 || row.Count > 0)
        {
            row.Add(sb.ToString());
            rows.Add(row);
        }

        return rows;
    }
}
