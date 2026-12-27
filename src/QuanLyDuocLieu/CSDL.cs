using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyDuocLieu
{
    
    public static class CSDL
    {
        public const string Server  = @".\SQLEXPRESS";
        public const string TenCSDL = "QLDuocLieu";

        public static readonly string ChuoiKetNoi =
            @"Data Source=" + Server + ";" +
            "Initial Catalog=" + TenCSDL + ";" +
            "Integrated Security=True;" +
            "Encrypt=True;" +
            "TrustServerCertificate=True;" +
            "Connect Timeout=10";

        public static bool KiemTraKetNoi(out string loi)
        {
            try
            {
                using (var cn = new SqlConnection(ChuoiKetNoi))
                {
                    cn.Open();
                }
                loi = null;
                return true;
            }
            catch (Exception ex)
            {
                loi = ex.Message;
                return false;
            }
        }

        static SqlCommand TaoLenh(SqlConnection cn, string sql, (string Ten, object GiaTri)[] thamSo)
        {
            var cmd = new SqlCommand(sql, cn);
            if (thamSo != null)
            {
                foreach (var p in thamSo)
                    cmd.Parameters.AddWithValue(p.Ten, p.GiaTri ?? DBNull.Value);
            }
            return cmd;
        }

        /// <summary>Chạy câu SELECT, trả về DataTable</summary>
        public static DataTable LayDuLieu(string sql, params (string Ten, object GiaTri)[] thamSo)
        {
            using (var cn = new SqlConnection(ChuoiKetNoi))
            using (var cmd = TaoLenh(cn, sql, thamSo))
            using (var da = new SqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        /// <summary>Chạy INSERT / UPDATE / DELETE, trả về số dòng bị ảnh hưởng</summary>
        public static int ThucThi(string sql, params (string Ten, object GiaTri)[] thamSo)
        {
            using (var cn = new SqlConnection(ChuoiKetNoi))
            using (var cmd = TaoLenh(cn, sql, thamSo))
            {
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Lấy 1 giá trị (COUNT, MAX, SUM...). Trả về null nếu không có</summary>
        public static object LayGiaTri(string sql, params (string Ten, object GiaTri)[] thamSo)
        {
            using (var cn = new SqlConnection(ChuoiKetNoi))
            using (var cmd = TaoLenh(cn, sql, thamSo))
            {
                cn.Open();
                object v = cmd.ExecuteScalar();
                return v == DBNull.Value ? null : v;
            }
        }

        /// <summary>Chuyển lỗi SQL sang thông báo tiếng Việt dễ hiểu</summary>
        public static string ThongBaoLoi(Exception ex)
        {
            if (ex is SqlException se)
            {
                switch (se.Number)
                {
                    case 2627:
                    case 2601:
                        return "Dữ liệu bị trùng: mã (khóa chính) hoặc giá trị duy nhất này đã tồn tại.";
                    case 547:
                        if (se.Message.Contains("CHECK"))
                            return "Giá trị không hợp lệ (vi phạm ràng buộc kiểm tra).\n" +
                                   "Ví dụ: số âm, khối lượng bằng 0, ngày thu hoạch trước ngày trồng...\n\nChi tiết: " + se.Message;
                        return "Không thể thực hiện vì dữ liệu đang được dùng ở bảng khác (ràng buộc khóa ngoại).\n\nChi tiết: " + se.Message;
                    case 2628:
                    case 8152:
                        return "Dữ liệu nhập vào quá dài so với độ dài cho phép.";
                }
                return "Lỗi SQL Server: " + se.Message;
            }
            return ex.Message;
        }
    }
}
