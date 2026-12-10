using QuanLyChiTieu.Forms;

namespace QuanLyChiTieu;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
