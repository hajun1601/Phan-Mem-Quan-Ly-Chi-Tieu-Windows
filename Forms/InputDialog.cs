namespace QuanLyChiTieu.Forms;

/// <summary>Hộp thoại nhập một dòng chữ (dùng để thêm nhanh danh mục).</summary>
public class InputDialog : Form
{
    private readonly TextBox _txt = new();

    private InputDialog(string title, string label, string initial)
    {
        Theme.StyleForm(this);
        Text = title;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(420, 150);

        var lbl = new Label
        {
            Text = label,
            AutoSize = true,
            Location = new Point(20, 18),
            ForeColor = Theme.Text
        };

        _txt.Location = new Point(20, 50);
        _txt.Width = 380;
        _txt.Text = initial;
        Theme.StyleInput(_txt);

        var ok = new Button { Text = "Đồng ý", DialogResult = DialogResult.OK, Location = new Point(210, 92) };
        var cancel = new Button { Text = "Hủy", DialogResult = DialogResult.Cancel, Location = new Point(310, 92) };
        Theme.StyleButton(ok, true);
        Theme.StyleButton(cancel);
        ok.AutoSize = false;
        cancel.AutoSize = false;
        ok.Size = new Size(92, 38);
        cancel.Size = new Size(90, 38);

        Controls.AddRange(new Control[] { lbl, _txt, ok, cancel });
        AcceptButton = ok;
        CancelButton = cancel;
    }

    /// <summary>Trả về chuỗi người dùng nhập, hoặc null nếu bấm Hủy / để trống.</summary>
    public static string? Show(IWin32Window owner, string title, string label, string initial = "")
    {
        using var dlg = new InputDialog(title, label, initial);
        if (dlg.ShowDialog(owner) != DialogResult.OK) return null;
        var s = dlg._txt.Text.Trim();
        return s.Length == 0 ? null : s;
    }
}
