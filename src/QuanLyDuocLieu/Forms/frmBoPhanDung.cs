using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyDuocLieu
{
   
    public partial class frmBoPhanDung : Form, ICoTheTaiLai
    {
        DataTable dtDuLieu;   // dữ liệu đang hiển thị trên lưới
        bool dangChon;        // true = đang chọn 1 dòng có sẵn (để Sửa / Xóa)
        bool chanSuKien;      // chặn sự kiện SelectionChanged khi đang nạp lưới

        public frmBoPhanDung()
        {
            InitializeComponent();
        }

        private void frmBoPhanDung_Load(object sender, EventArgs e)
        {
            TienIch.DinhDangLuoi(dgvBoPhanDung);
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
            dtDuLieu = CSDL.LayDuLieu(@"SELECT MaBoPhan, TenBoPhan, MoTa FROM BoPhanDung ORDER BY MaBoPhan");
            chanSuKien = true;
            dgvBoPhanDung.DataSource = dtDuLieu;
            TienIch.TieuDeCot(dgvBoPhanDung,
                "MaBoPhan", "Mã bộ phận",
                "TenBoPhan", "Tên bộ phận",
                "MoTa", "Mô tả");
            TienIch.DoRongCot(dgvBoPhanDung, "MaBoPhan", 50);
            TienIch.DoRongCot(dgvBoPhanDung, "MoTa", 250);
            chanSuKien = false;
            LocDuLieu();
            Ui.Status("Bộ phận dùng: đã tải " + dtDuLieu.Rows.Count + " bản ghi.");
        }

        void LocDuLieu()
        {
            TienIch.Loc(dtDuLieu, txtTimKiem.Text);
            chanSuKien = true;
            dgvBoPhanDung.ClearSelection();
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
            try { txtMaBoPhan.Text = TienIch.MaTiepTheo("BoPhanDung", "MaBoPhan", "BP", 3); }
            catch { }
            txtMaBoPhan.Enabled = true;
            txtTenBoPhan.Clear();
            txtMoTa.Clear();
            chanSuKien = true;
            dgvBoPhanDung.ClearSelection();
            chanSuKien = false;
            CapNhatCheDo();
        }

        void CapNhatCheDo()
        {
            lblCheDo.Text = dangChon ? "✎ Đang chọn bản ghi – có thể Sửa hoặc Xóa" : "＋ Đang nhập bản ghi mới";
            lblCheDo.ForeColor = dangChon ? Theme.Blue : Theme.Accent;
        }

        /// Bấm vào 1 dòng trên lưới -> đổ dữ liệu lên các ô nhập
        private void dgvBoPhanDung_SelectionChanged(object sender, EventArgs e)
        {
            if (chanSuKien || dgvBoPhanDung.SelectedRows.Count == 0) return;
            DataGridViewRow r = dgvBoPhanDung.SelectedRows[0];
            txtMaBoPhan.Text = TienIch.S(r.Cells["MaBoPhan"].Value);
            txtTenBoPhan.Text = TienIch.S(r.Cells["TenBoPhan"].Value);
            txtMoTa.Text = TienIch.S(r.Cells["MoTa"].Value);
            txtMaBoPhan.Enabled = false;   // không cho sửa khóa chính
            dangChon = true;
            CapNhatCheDo();
        }

        /// Kiểm tra dữ liệu nhập trước khi lưu
        bool HopLe()
        {
            if (!TienIch.BatBuoc(txtMaBoPhan, "Mã bộ phận")) return false;
            if (!TienIch.BatBuoc(txtTenBoPhan, "Tên bộ phận")) return false;
            return true;
        }

        // ======================= THÊM =======================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dangChon) { Ui.Info(TienIch.NhacLamMoi); return; }
            if (!HopLe()) return;
            string ma = txtMaBoPhan.Text.Trim();
            bool ok = TienIch.Luu(
                @"INSERT INTO BoPhanDung (MaBoPhan, TenBoPhan, MoTa)
                  VALUES (@MaBoPhan, @TenBoPhan, @MoTa)",
                "Đã thêm bộ phận " + ma,
                ("@MaBoPhan", ma),
                ("@TenBoPhan", TienIch.GT(txtTenBoPhan)),
                ("@MoTa", TienIch.GT(txtMoTa)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvBoPhanDung, "MaBoPhan", ma);
            }
        }

        // ======================= SỬA =======================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để sửa."); return; }
            if (!HopLe()) return;
            string ma = txtMaBoPhan.Text.Trim();
            bool ok = TienIch.Luu(
                @"UPDATE BoPhanDung SET TenBoPhan = @TenBoPhan, MoTa = @MoTa
                  WHERE MaBoPhan = @MaBoPhan",
                "Đã cập nhật bộ phận " + ma,
                ("@MaBoPhan", ma),
                ("@TenBoPhan", TienIch.GT(txtTenBoPhan)),
                ("@MoTa", TienIch.GT(txtMoTa)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvBoPhanDung, "MaBoPhan", ma);
            }
        }

        // ======================= XÓA =======================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để xóa."); return; }
            string ma = txtMaBoPhan.Text.Trim();
            if (!TienIch.HoiXoa("bộ phận " + ma + " - " + txtTenBoPhan.Text)) return;
            bool ok = TienIch.Luu(
                "DELETE FROM BoPhanDung WHERE MaBoPhan = @MaBoPhan",
                "Đã xóa bộ phận " + ma,
                ("@MaBoPhan", ma));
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
