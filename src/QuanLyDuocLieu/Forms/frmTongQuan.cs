using System;
using System.Windows.Forms;

namespace QuanLyDuocLieu
{
    
    public partial class frmTongQuan : Form, ICoTheTaiLai
    {
        public frmTongQuan()
        {
            InitializeComponent();
        }

        private void frmTongQuan_Load(object sender, EventArgs e)
        {
            TienIch.DinhDangLuoi(dgvNhom);
            TienIch.DinhDangLuoi(dgvVuTrong);
            foreach (Control c in new Control[] { pnlNhom, pnlVuTrong, pnlTheNhom, pnlTheCay, pnlTheBaiThuoc,
                                                  pnlTheBenh, pnlTheVuTrong, pnlTheLoiNhuan })
                Ui.Border(c);
            TaiLai();
        }

        static string Dem(string bang)
        {
            return Convert.ToDecimal(CSDL.LayGiaTri("SELECT COUNT(*) FROM " + bang) ?? 0m).ToString("N0");
        }

        public void TaiLai()
        {
            try
            {
                // ----- Thẻ thống kê
                lblSoNhom.Text     = Dem("NhomCayDuocLieu");
                lblSoCay.Text      = Dem("CayDuocLieu");
                lblSoBaiThuoc.Text = Dem("BaiThuoc");
                lblSoBenh.Text     = Dem("Benh");
                lblSoVuTrong.Text  = Dem("VuTrong");
                decimal loiNhuan = Convert.ToDecimal(CSDL.LayGiaTri(
                    "SELECT SUM(DoanhThu - ChiPhi) FROM VuTrong WHERE NgayThuHoach IS NOT NULL") ?? 0m);
                lblSoLoiNhuan.Text = (loiNhuan / 1000000m).ToString("N0");

                // ----- Số cây theo nhóm
                dgvNhom.DataSource = CSDL.LayDuLieu(
                    @"SELECT n.MaNhom AS [Mã nhóm], n.TenNhom AS [Tên nhóm], COUNT(c.MaCay) AS [Số cây],
                             ISNULL(STRING_AGG(c.TenCay, N', '), N'') AS [Các cây]
                      FROM NhomCayDuocLieu n LEFT JOIN CayDuocLieu c ON c.MaNhom = n.MaNhom
                      GROUP BY n.MaNhom, n.TenNhom
                      ORDER BY n.MaNhom");
                Ui.AutoFormat(dgvNhom);
                TienIch.DoRongCot(dgvNhom, "Các cây", 260);
                TienIch.DoRongCot(dgvNhom, "Số cây", 60);

                // ----- Hiệu quả kinh tế vụ trồng
                dgvVuTrong.DataSource = CSDL.LayDuLieu(
                    @"SELECT TenCay AS [Cây], DiaChi AS [Địa chỉ], DienTich AS [Diện tích (m²)],
                             ChiPhi AS [Chi phí], DoanhThu AS [Doanh thu], LoiNhuan AS [Lợi nhuận]
                      FROM vw_HieuQuaVuTrong
                      WHERE NgayThuHoach IS NOT NULL
                      ORDER BY LoiNhuan DESC");
                Ui.AutoFormat(dgvVuTrong);
                TienIch.CotTien(dgvVuTrong, "Chi phí", "Doanh thu", "Lợi nhuận");

                dgvNhom.ClearSelection();
                dgvVuTrong.ClearSelection();
                Ui.Status("Tổng quan đã cập nhật.");
            }
            catch (Exception ex)
            {
                Ui.Error(CSDL.ThongBaoLoi(ex));
            }
        }
    }
}
