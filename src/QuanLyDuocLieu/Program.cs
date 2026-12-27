using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace QuanLyDuocLieu
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Định dạng số, ngày theo kiểu Việt Nam (35.000 ; 03/12/2026)
            var vi = new CultureInfo("vi-VN");
            Thread.CurrentThread.CurrentCulture = vi;
            Thread.CurrentThread.CurrentUICulture = vi;

            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Kiểm tra kết nối tới SQL Server trước khi mở ứng dụng
            if (!CSDL.KiemTraKetNoi(out string loi))
            {
                MessageBox.Show(
                    "Không kết nối được tới CSDL '" + CSDL.TenCSDL + "' trên server '" + CSDL.Server + "'.\n\n" +
                    "• Hãy chạy file QLDuocLieu.sql trong SSMS trước.\n" +
                    "• Kiểm tra dịch vụ SQL Server (SQLEXPRESS) đang chạy.\n" +
                    "• Nếu server khác, sửa hằng số Server trong file CSDL.cs.\n\n" +
                    "Chi tiết: " + loi,
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new frmMain());
        }
    }
}
