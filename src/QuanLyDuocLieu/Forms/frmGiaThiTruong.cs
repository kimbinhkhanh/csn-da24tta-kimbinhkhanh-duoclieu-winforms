using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyDuocLieu
{
   
    public partial class frmGiaThiTruong : Form, ICoTheTaiLai
    {
        DataTable dtDuLieu;   // dữ liệu đang hiển thị trên lưới
        bool dangChon;        // true = đang chọn 1 dòng có sẵn (để Sửa / Xóa)
        bool chanSuKien;      // chặn sự kiện SelectionChanged khi đang nạp lưới

        public frmGiaThiTruong()
        {
            InitializeComponent();
        }

        private void frmGiaThiTruong_Load(object sender, EventArgs e)
        {
            TienIch.DinhDangLuoi(dgvGiaThiTruong);
            Ui.Border(pnlNhap);
            Ui.Border(pnlLuoi);
            TaiLai();
        }

        // ======================= TẢI DỮ LIỆU =======================

        public void TaiLai()
        {
            try
            {
                TienIch.NapCombo(cboCay, "SELECT MaCay AS Ma, MaCay + ' - ' + TenCay AS Ten FROM CayDuocLieu ORDER BY MaCay");
                TaiLuoi();
            }
            catch (Exception ex)
            {
                Ui.Error(CSDL.ThongBaoLoi(ex));
            }
            NhapMoi();
        }

        void TaiLuoi()
        {
            dtDuLieu = CSDL.LayDuLieu(@"SELECT g.MaGia, g.MaCay, c.TenCay, g.NgayCapNhat, g.GiaBan
                        FROM GiaThiTruong g JOIN CayDuocLieu c ON c.MaCay = g.MaCay
                        ORDER BY g.NgayCapNhat DESC, g.MaCay");
            chanSuKien = true;
            dgvGiaThiTruong.DataSource = dtDuLieu;
            TienIch.TieuDeCot(dgvGiaThiTruong,
                "MaGia", "Mã giá",
                "MaCay", "Mã cây",
                "TenCay", "Tên cây",
                "NgayCapNhat", "Ngày cập nhật",
                "GiaBan", "Giá bán (đ/kg)");
            TienIch.CotTien(dgvGiaThiTruong, "GiaBan");
            chanSuKien = false;
            LocDuLieu();
            Ui.Status("Giá thị trường: đã tải " + dtDuLieu.Rows.Count + " bản ghi.");
        }

        void LocDuLieu()
        {
            TienIch.Loc(dtDuLieu, txtTimKiem.Text);
            chanSuKien = true;
            dgvGiaThiTruong.ClearSelection();
            chanSuKien = false;
            if (dtDuLieu != null)
                lblSoDong.Text = dtDuLieu.DefaultView.Count + " / " + dtDuLieu.Rows.Count + " bản ghi";
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            LocDuLieu();
        }

        // ======================= NHẬP MỚI / HIỂN THỊ =======================

        /// Xóa trắng ô nhập để nhập bản ghi mới
        void NhapMoi()
        {
            dangChon = false;
            try { txtMaGia.Text = TienIch.MaTiepTheo("GiaThiTruong", "MaGia", "MG", 3); }
            catch { }
            txtMaGia.Enabled = true;
            cboCay.SelectedIndex = -1;
            TienIch.DatNgay(dtpNgayCapNhat, null);
            numGiaBan.Value = numGiaBan.Minimum;
            chanSuKien = true;
            dgvGiaThiTruong.ClearSelection();
            chanSuKien = false;
            CapNhatCheDo();
        }

        void CapNhatCheDo()
        {
            lblCheDo.Text = dangChon ? "✎ Đang chọn bản ghi – có thể Sửa hoặc Xóa" : "＋ Đang nhập bản ghi mới";
            lblCheDo.ForeColor = dangChon ? Theme.Blue : Theme.Accent;
        }

        /// Bấm vào 1 dòng trên lưới -> đổ dữ liệu lên các ô nhập
        private void dgvGiaThiTruong_SelectionChanged(object sender, EventArgs e)
        {
            if (chanSuKien || dgvGiaThiTruong.SelectedRows.Count == 0) return;
            DataGridViewRow r = dgvGiaThiTruong.SelectedRows[0];
            txtMaGia.Text = TienIch.S(r.Cells["MaGia"].Value);
            TienIch.DatCombo(cboCay, r.Cells["MaCay"].Value);
            TienIch.DatNgay(dtpNgayCapNhat, r.Cells["NgayCapNhat"].Value);
            TienIch.DatSo(numGiaBan, r.Cells["GiaBan"].Value);
            txtMaGia.Enabled = false;   // không cho sửa khóa chính
            dangChon = true;
            CapNhatCheDo();
        }

        /// Kiểm tra dữ liệu nhập trước khi lưu
        bool HopLe()
        {
            if (!TienIch.BatBuoc(txtMaGia, "Mã giá")) return false;
            if (!TienIch.BatBuoc(cboCay, "Cây dược liệu")) return false;
            return true;
        }

        // ======================= THÊM =======================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dangChon) { Ui.Info(TienIch.NhacLamMoi); return; }
            if (!HopLe()) return;
            string ma = txtMaGia.Text.Trim();
            bool ok = TienIch.Luu(
                @"INSERT INTO GiaThiTruong (MaGia, MaCay, NgayCapNhat, GiaBan)
                  VALUES (@MaGia, @MaCay, @NgayCapNhat, @GiaBan)",
                "Đã thêm giá " + ma,
                ("@MaGia", ma),
                ("@MaCay", TienIch.GT(cboCay)),
                ("@NgayCapNhat", TienIch.GT(dtpNgayCapNhat)),
                ("@GiaBan", numGiaBan.Value));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvGiaThiTruong, "MaGia", ma);
            }
        }

        // ======================= SỬA =======================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để sửa."); return; }
            if (!HopLe()) return;
            string ma = txtMaGia.Text.Trim();
            bool ok = TienIch.Luu(
                @"UPDATE GiaThiTruong SET MaCay = @MaCay, NgayCapNhat = @NgayCapNhat, GiaBan = @GiaBan
                  WHERE MaGia = @MaGia",
                "Đã cập nhật giá " + ma,
                ("@MaGia", ma),
                ("@MaCay", TienIch.GT(cboCay)),
                ("@NgayCapNhat", TienIch.GT(dtpNgayCapNhat)),
                ("@GiaBan", numGiaBan.Value));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvGiaThiTruong, "MaGia", ma);
            }
        }

        // ======================= XÓA =======================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để xóa."); return; }
            string ma = txtMaGia.Text.Trim();
            if (!TienIch.HoiXoa("giá " + ma + " - " + cboCay.Text)) return;
            bool ok = TienIch.Luu(
                "DELETE FROM GiaThiTruong WHERE MaGia = @MaGia",
                "Đã xóa giá " + ma,
                ("@MaGia", ma));
            if (ok) TaiLai();
        }

        // ======================= LÀM MỚI =======================
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            TaiLai();
        }

        // ======================= PHÍM TẮT =======================
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Control | Keys.F: txtTimKiem.Focus(); txtTimKiem.SelectAll(); return true;
                case Keys.Control | Keys.S: (dangChon ? btnSua : btnThem).PerformClick(); return true;
                case Keys.Escape: NhapMoi(); return true;
                case Keys.F5: TaiLai(); return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
