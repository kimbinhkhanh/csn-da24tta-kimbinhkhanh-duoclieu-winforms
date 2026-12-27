using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyDuocLieu
{
   
    public partial class frmDiaChiTrong : Form, ICoTheTaiLai
    {
        DataTable dtDuLieu;   // dữ liệu đang hiển thị trên lưới
        bool dangChon;        // true = đang chọn 1 dòng có sẵn (để Sửa / Xóa)
        bool chanSuKien;      // chặn sự kiện SelectionChanged khi đang nạp lưới

        public frmDiaChiTrong()
        {
            InitializeComponent();
        }

        private void frmDiaChiTrong_Load(object sender, EventArgs e)
        {
            TienIch.DinhDangLuoi(dgvDiaChiTrong);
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
            dtDuLieu = CSDL.LayDuLieu(@"SELECT d.MaDiaChi, d.DiaChi,
                               (SELECT COUNT(*) FROM VuTrong v WHERE v.MaDiaChi = d.MaDiaChi) AS SoVuTrong
                        FROM DiaChiTrong d
                        ORDER BY d.MaDiaChi");
            chanSuKien = true;
            dgvDiaChiTrong.DataSource = dtDuLieu;
            TienIch.TieuDeCot(dgvDiaChiTrong,
                "MaDiaChi", "Mã địa chỉ",
                "DiaChi", "Địa chỉ",
                "SoVuTrong", "Số vụ trồng");
            TienIch.DoRongCot(dgvDiaChiTrong, "MaDiaChi", 50);
            TienIch.DoRongCot(dgvDiaChiTrong, "DiaChi", 250);
            TienIch.DoRongCot(dgvDiaChiTrong, "SoVuTrong", 50);
            chanSuKien = false;
            LocDuLieu();
            Ui.Status("Địa chỉ trồng: đã tải " + dtDuLieu.Rows.Count + " bản ghi.");
        }

        void LocDuLieu()
        {
            TienIch.Loc(dtDuLieu, txtTimKiem.Text);
            chanSuKien = true;
            dgvDiaChiTrong.ClearSelection();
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
            try { txtMaDiaChi.Text = TienIch.MaTiepTheo("DiaChiTrong", "MaDiaChi", "DC", 3); }
            catch { }
            txtMaDiaChi.Enabled = true;
            txtDiaChi.Clear();
            chanSuKien = true;
            dgvDiaChiTrong.ClearSelection();
            chanSuKien = false;
            CapNhatCheDo();
        }

        void CapNhatCheDo()
        {
            lblCheDo.Text = dangChon ? "✎ Đang chọn bản ghi – có thể Sửa hoặc Xóa" : "＋ Đang nhập bản ghi mới";
            lblCheDo.ForeColor = dangChon ? Theme.Blue : Theme.Accent;
        }

        /// Bấm vào 1 dòng trên lưới -> đổ dữ liệu lên các ô nhập
        private void dgvDiaChiTrong_SelectionChanged(object sender, EventArgs e)
        {
            if (chanSuKien || dgvDiaChiTrong.SelectedRows.Count == 0) return;
            DataGridViewRow r = dgvDiaChiTrong.SelectedRows[0];
            txtMaDiaChi.Text = TienIch.S(r.Cells["MaDiaChi"].Value);
            txtDiaChi.Text = TienIch.S(r.Cells["DiaChi"].Value);
            txtMaDiaChi.Enabled = false;   // không cho sửa khóa chính
            dangChon = true;
            CapNhatCheDo();
        }

        /// Kiểm tra dữ liệu nhập trước khi lưu
        bool HopLe()
        {
            if (!TienIch.BatBuoc(txtMaDiaChi, "Mã địa chỉ")) return false;
            if (!TienIch.BatBuoc(txtDiaChi, "Địa chỉ")) return false;
            return true;
        }

        // ======================= THÊM =======================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dangChon) { Ui.Info(TienIch.NhacLamMoi); return; }
            if (!HopLe()) return;
            string ma = txtMaDiaChi.Text.Trim();
            bool ok = TienIch.Luu(
                @"INSERT INTO DiaChiTrong (MaDiaChi, DiaChi)
                  VALUES (@MaDiaChi, @DiaChi)",
                "Đã thêm địa chỉ " + ma,
                ("@MaDiaChi", ma),
                ("@DiaChi", TienIch.GT(txtDiaChi)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvDiaChiTrong, "MaDiaChi", ma);
            }
        }

        // ======================= SỬA =======================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để sửa."); return; }
            if (!HopLe()) return;
            string ma = txtMaDiaChi.Text.Trim();
            bool ok = TienIch.Luu(
                @"UPDATE DiaChiTrong SET DiaChi = @DiaChi
                  WHERE MaDiaChi = @MaDiaChi",
                "Đã cập nhật địa chỉ " + ma,
                ("@MaDiaChi", ma),
                ("@DiaChi", TienIch.GT(txtDiaChi)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvDiaChiTrong, "MaDiaChi", ma);
            }
        }

        // ======================= XÓA =======================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để xóa."); return; }
            string ma = txtMaDiaChi.Text.Trim();
            if (!TienIch.HoiXoa("địa chỉ " + ma + " - " + txtDiaChi.Text)) return;
            bool ok = TienIch.Luu(
                "DELETE FROM DiaChiTrong WHERE MaDiaChi = @MaDiaChi",
                "Đã xóa địa chỉ " + ma,
                ("@MaDiaChi", ma));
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
