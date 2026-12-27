using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyDuocLieu
{
   
    public partial class frmThanhPhan : Form, ICoTheTaiLai
    {
        DataTable dtDuLieu;   // dữ liệu đang hiển thị trên lưới
        bool dangChon;        // true = đang chọn 1 dòng có sẵn (để Sửa / Xóa)
        bool chanSuKien;      // chặn sự kiện SelectionChanged khi đang nạp lưới

        public frmThanhPhan()
        {
            InitializeComponent();
        }

        private void frmThanhPhan_Load(object sender, EventArgs e)
        {
            TienIch.DinhDangLuoi(dgvThanhPhan);
            Ui.Border(pnlNhap);
            Ui.Border(pnlLuoi);
            TaiLai();
        }

        // ======================= TẢI DỮ LIỆU =======================

        public void TaiLai()
        {
            try
            {
                TienIch.NapCombo(cboBaiThuoc, "SELECT MaBaiThuoc AS Ma, MaBaiThuoc + ' - ' + TenBaiThuoc AS Ten FROM BaiThuoc ORDER BY MaBaiThuoc");
                TienIch.NapCombo(cboCay, "SELECT MaCay AS Ma, MaCay + ' - ' + TenCay AS Ten FROM CayDuocLieu ORDER BY MaCay");
                TienIch.NapCombo(cboBoPhan, "SELECT MaBoPhan AS Ma, MaBoPhan + ' - ' + TenBoPhan AS Ten FROM BoPhanDung ORDER BY MaBoPhan");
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
            dtDuLieu = CSDL.LayDuLieu(@"SELECT t.MaBaiThuoc, b.TenBaiThuoc, t.MaCay, c.TenCay, t.MaBoPhan, p.TenBoPhan, t.KhoiLuong, t.CachBaoChe
                        FROM ThanhPhan t JOIN BaiThuoc b    ON b.MaBaiThuoc = t.MaBaiThuoc
                                         JOIN CayDuocLieu c ON c.MaCay = t.MaCay
                                         JOIN BoPhanDung p  ON p.MaBoPhan = t.MaBoPhan
                        ORDER BY t.MaBaiThuoc, t.MaCay");
            chanSuKien = true;
            dgvThanhPhan.DataSource = dtDuLieu;
            TienIch.TieuDeCot(dgvThanhPhan,
                "MaBaiThuoc", "Mã BT",
                "TenBaiThuoc", "Tên bài thuốc",
                "MaCay", "Mã cây",
                "TenCay", "Tên cây",
                "MaBoPhan", "Mã BP",
                "TenBoPhan", "Bộ phận",
                "KhoiLuong", "Khối lượng (g)",
                "CachBaoChe", "Cách bào chế");
            TienIch.DoRongCot(dgvThanhPhan, "MaBaiThuoc", 50);
            TienIch.DoRongCot(dgvThanhPhan, "MaCay", 50);
            TienIch.DoRongCot(dgvThanhPhan, "MaBoPhan", 50);
            TienIch.DoRongCot(dgvThanhPhan, "CachBaoChe", 200);
            chanSuKien = false;
            LocDuLieu();
            Ui.Status("Thành phần bài thuốc: đã tải " + dtDuLieu.Rows.Count + " bản ghi.");
        }

        void LocDuLieu()
        {
            TienIch.Loc(dtDuLieu, txtTimKiem.Text);
            chanSuKien = true;
            dgvThanhPhan.ClearSelection();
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
            cboBaiThuoc.SelectedIndex = -1;
            cboBaiThuoc.Enabled = true;
            cboCay.SelectedIndex = -1;
            cboCay.Enabled = true;
            cboBoPhan.SelectedIndex = -1;
            cboBoPhan.Enabled = true;
            numKhoiLuong.Value = numKhoiLuong.Minimum;
            txtCachBaoChe.Clear();
            chanSuKien = true;
            dgvThanhPhan.ClearSelection();
            chanSuKien = false;
            CapNhatCheDo();
        }

        void CapNhatCheDo()
        {
            lblCheDo.Text = dangChon ? "✎ Đang chọn bản ghi – có thể Sửa hoặc Xóa" : "＋ Đang nhập bản ghi mới";
            lblCheDo.ForeColor = dangChon ? Theme.Blue : Theme.Accent;
        }

        /// Bấm vào 1 dòng trên lưới -> đổ dữ liệu lên các ô nhập
        private void dgvThanhPhan_SelectionChanged(object sender, EventArgs e)
        {
            if (chanSuKien || dgvThanhPhan.SelectedRows.Count == 0) return;
            DataGridViewRow r = dgvThanhPhan.SelectedRows[0];
            TienIch.DatCombo(cboBaiThuoc, r.Cells["MaBaiThuoc"].Value);
            TienIch.DatCombo(cboCay, r.Cells["MaCay"].Value);
            TienIch.DatCombo(cboBoPhan, r.Cells["MaBoPhan"].Value);
            TienIch.DatSo(numKhoiLuong, r.Cells["KhoiLuong"].Value);
            txtCachBaoChe.Text = TienIch.S(r.Cells["CachBaoChe"].Value);
            cboBaiThuoc.Enabled = false;   // không cho sửa khóa chính
            cboCay.Enabled = false;   // không cho sửa khóa chính
            cboBoPhan.Enabled = false;   // không cho sửa khóa chính
            dangChon = true;
            CapNhatCheDo();
        }

        /// Kiểm tra dữ liệu nhập trước khi lưu
        bool HopLe()
        {
            if (!TienIch.BatBuoc(cboBaiThuoc, "Bài thuốc")) return false;
            if (!TienIch.BatBuoc(cboCay, "Cây dược liệu")) return false;
            if (!TienIch.BatBuoc(cboBoPhan, "Bộ phận dùng")) return false;
            if (numKhoiLuong.Value <= 0)
            {
                Ui.Warn("Khối lượng phải lớn hơn 0.");
                numKhoiLuong.Focus();
                return false;
            }
            return true;
        }

        // ======================= THÊM =======================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dangChon) { Ui.Info(TienIch.NhacLamMoi); return; }
            if (!HopLe()) return;
            string maBaiThuoc = TienIch.S(cboBaiThuoc.SelectedValue);
            string maCay = TienIch.S(cboCay.SelectedValue);
            string maBoPhan = TienIch.S(cboBoPhan.SelectedValue);
            bool ok = TienIch.Luu(
                @"INSERT INTO ThanhPhan (MaBaiThuoc, MaCay, MaBoPhan, KhoiLuong, CachBaoChe)
                  VALUES (@MaBaiThuoc, @MaCay, @MaBoPhan, @KhoiLuong, @CachBaoChe)",
                "Đã thêm thành phần " + maBaiThuoc + " / " + maCay + " / " + maBoPhan,
                ("@MaBaiThuoc", maBaiThuoc),
                ("@MaCay", maCay),
                ("@MaBoPhan", maBoPhan),
                ("@KhoiLuong", numKhoiLuong.Value),
                ("@CachBaoChe", TienIch.GT(txtCachBaoChe)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvThanhPhan, "MaBaiThuoc", maBaiThuoc, "MaCay", maCay, "MaBoPhan", maBoPhan);
            }
        }

        // ======================= SỬA =======================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để sửa."); return; }
            if (!HopLe()) return;
            string maBaiThuoc = TienIch.S(cboBaiThuoc.SelectedValue);
            string maCay = TienIch.S(cboCay.SelectedValue);
            string maBoPhan = TienIch.S(cboBoPhan.SelectedValue);
            bool ok = TienIch.Luu(
                @"UPDATE ThanhPhan SET KhoiLuong = @KhoiLuong, CachBaoChe = @CachBaoChe
                  WHERE MaBaiThuoc = @MaBaiThuoc AND MaCay = @MaCay AND MaBoPhan = @MaBoPhan",
                "Đã cập nhật thành phần " + maBaiThuoc + " / " + maCay + " / " + maBoPhan,
                ("@MaBaiThuoc", maBaiThuoc),
                ("@MaCay", maCay),
                ("@MaBoPhan", maBoPhan),
                ("@KhoiLuong", numKhoiLuong.Value),
                ("@CachBaoChe", TienIch.GT(txtCachBaoChe)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvThanhPhan, "MaBaiThuoc", maBaiThuoc, "MaCay", maCay, "MaBoPhan", maBoPhan);
            }
        }

        // ======================= XÓA =======================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để xóa."); return; }
            string maBaiThuoc = TienIch.S(cboBaiThuoc.SelectedValue);
            string maCay = TienIch.S(cboCay.SelectedValue);
            string maBoPhan = TienIch.S(cboBoPhan.SelectedValue);
            if (!TienIch.HoiXoa("thành phần: " + cboCay.Text + " (" + cboBoPhan.Text + ") trong bài thuốc " + cboBaiThuoc.Text)) return;
            bool ok = TienIch.Luu(
                "DELETE FROM ThanhPhan WHERE MaBaiThuoc = @MaBaiThuoc AND MaCay = @MaCay AND MaBoPhan = @MaBoPhan",
                "Đã xóa thành phần " + maBaiThuoc + " / " + maCay + " / " + maBoPhan,
                ("@MaBaiThuoc", maBaiThuoc), ("@MaCay", maCay), ("@MaBoPhan", maBoPhan));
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
