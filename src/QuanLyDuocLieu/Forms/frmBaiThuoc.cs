using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyDuocLieu
{
    
    public partial class frmBaiThuoc : Form, ICoTheTaiLai
    {
        DataTable dtDuLieu;   // dữ liệu đang hiển thị trên lưới
        bool dangChon;        // true = đang chọn 1 dòng có sẵn (để Sửa / Xóa)
        bool chanSuKien;      // chặn sự kiện SelectionChanged khi đang nạp lưới

        public frmBaiThuoc()
        {
            InitializeComponent();
        }

        private void frmBaiThuoc_Load(object sender, EventArgs e)
        {
            TienIch.DinhDangLuoi(dgvBaiThuoc);
            Ui.Border(pnlNhap);
            Ui.Border(pnlLuoi);
            TaiLai();
        }

        // ======================= TẢI DỮ LIỆU =======================

        public void TaiLai()
        {
            try
            {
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
            dtDuLieu = CSDL.LayDuLieu(@"SELECT b.MaBaiThuoc, b.TenBaiThuoc, b.CachDung, b.LieuLuong,
                               (SELECT COUNT(*) FROM ThanhPhan t WHERE t.MaBaiThuoc = b.MaBaiThuoc) AS SoVi
                        FROM BaiThuoc b
                        ORDER BY b.MaBaiThuoc");
            chanSuKien = true;
            dgvBaiThuoc.DataSource = dtDuLieu;
            TienIch.TieuDeCot(dgvBaiThuoc,
                "MaBaiThuoc", "Mã BT",
                "TenBaiThuoc", "Tên bài thuốc",
                "CachDung", "Cách dùng",
                "LieuLuong", "Liều lượng",
                "SoVi", "Số vị thuốc");
            TienIch.DoRongCot(dgvBaiThuoc, "MaBaiThuoc", 50);
            TienIch.DoRongCot(dgvBaiThuoc, "CachDung", 280);
            TienIch.DoRongCot(dgvBaiThuoc, "SoVi", 50);
            chanSuKien = false;
            LocDuLieu();
            Ui.Status("Bài thuốc: đã tải " + dtDuLieu.Rows.Count + " bản ghi.");
        }

        void LocDuLieu()
        {
            TienIch.Loc(dtDuLieu, txtTimKiem.Text);
            chanSuKien = true;
            dgvBaiThuoc.ClearSelection();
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
            try { txtMaBaiThuoc.Text = TienIch.MaTiepTheo("BaiThuoc", "MaBaiThuoc", "BT", 3); }
            catch { }
            txtMaBaiThuoc.Enabled = true;
            txtTenBaiThuoc.Clear();
            txtLieuLuong.Clear();
            txtCachDung.Clear();
            chanSuKien = true;
            dgvBaiThuoc.ClearSelection();
            chanSuKien = false;
            CapNhatCheDo();
        }

        void CapNhatCheDo()
        {
            lblCheDo.Text = dangChon ? "✎ Đang chọn bản ghi – có thể Sửa hoặc Xóa" : "＋ Đang nhập bản ghi mới";
            lblCheDo.ForeColor = dangChon ? Theme.Blue : Theme.Accent;
        }

        /// Bấm vào 1 dòng trên lưới -> đổ dữ liệu lên các ô nhập
        private void dgvBaiThuoc_SelectionChanged(object sender, EventArgs e)
        {
            if (chanSuKien || dgvBaiThuoc.SelectedRows.Count == 0) return;
            DataGridViewRow r = dgvBaiThuoc.SelectedRows[0];
            txtMaBaiThuoc.Text = TienIch.S(r.Cells["MaBaiThuoc"].Value);
            txtTenBaiThuoc.Text = TienIch.S(r.Cells["TenBaiThuoc"].Value);
            txtLieuLuong.Text = TienIch.S(r.Cells["LieuLuong"].Value);
            txtCachDung.Text = TienIch.S(r.Cells["CachDung"].Value);
            txtMaBaiThuoc.Enabled = false;   // không cho sửa khóa chính
            dangChon = true;
            CapNhatCheDo();
        }

        /// Kiểm tra dữ liệu nhập trước khi lưu
        bool HopLe()
        {
            if (!TienIch.BatBuoc(txtMaBaiThuoc, "Mã bài thuốc")) return false;
            if (!TienIch.BatBuoc(txtTenBaiThuoc, "Tên bài thuốc")) return false;
            return true;
        }

        // ======================= THÊM =======================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dangChon) { Ui.Info(TienIch.NhacLamMoi); return; }
            if (!HopLe()) return;
            string ma = txtMaBaiThuoc.Text.Trim();
            bool ok = TienIch.Luu(
                @"INSERT INTO BaiThuoc (MaBaiThuoc, TenBaiThuoc, LieuLuong, CachDung)
                  VALUES (@MaBaiThuoc, @TenBaiThuoc, @LieuLuong, @CachDung)",
                "Đã thêm bài thuốc " + ma,
                ("@MaBaiThuoc", ma),
                ("@TenBaiThuoc", TienIch.GT(txtTenBaiThuoc)),
                ("@LieuLuong", TienIch.GT(txtLieuLuong)),
                ("@CachDung", TienIch.GT(txtCachDung)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvBaiThuoc, "MaBaiThuoc", ma);
            }
        }

        // ======================= SỬA =======================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để sửa."); return; }
            if (!HopLe()) return;
            string ma = txtMaBaiThuoc.Text.Trim();
            bool ok = TienIch.Luu(
                @"UPDATE BaiThuoc SET TenBaiThuoc = @TenBaiThuoc, LieuLuong = @LieuLuong, CachDung = @CachDung
                  WHERE MaBaiThuoc = @MaBaiThuoc",
                "Đã cập nhật bài thuốc " + ma,
                ("@MaBaiThuoc", ma),
                ("@TenBaiThuoc", TienIch.GT(txtTenBaiThuoc)),
                ("@LieuLuong", TienIch.GT(txtLieuLuong)),
                ("@CachDung", TienIch.GT(txtCachDung)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvBaiThuoc, "MaBaiThuoc", ma);
            }
        }

        // ======================= XÓA =======================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để xóa."); return; }
            string ma = txtMaBaiThuoc.Text.Trim();
            if (!TienIch.HoiXoa("bài thuốc " + ma + " - " + txtTenBaiThuoc.Text + "\n(kèm thành phần, bệnh chữa, tác dụng phụ)")) return;
            bool ok = TienIch.Luu(
                "DELETE FROM BaiThuoc WHERE MaBaiThuoc = @MaBaiThuoc",
                "Đã xóa bài thuốc " + ma,
                ("@MaBaiThuoc", ma));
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
