using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyDuocLieu
{
   
    public partial class frmTacDungPhu : Form, ICoTheTaiLai
    {
        DataTable dtDuLieu;   // dữ liệu đang hiển thị trên lưới
        bool dangChon;        // true = đang chọn 1 dòng có sẵn (để Sửa / Xóa)
        bool chanSuKien;      // chặn sự kiện SelectionChanged khi đang nạp lưới

        public frmTacDungPhu()
        {
            InitializeComponent();
        }

        private void frmTacDungPhu_Load(object sender, EventArgs e)
        {
            TienIch.DinhDangLuoi(dgvTacDungPhu);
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
            dtDuLieu = CSDL.LayDuLieu(@"SELECT t.MaTDP, t.TenTDP, t.MucDo, t.MoTa,
                               (SELECT COUNT(*) FROM GayRa g WHERE g.MaTDP = t.MaTDP) AS SoBaiThuoc
                        FROM TacDungPhu t
                        ORDER BY t.MaTDP");
            chanSuKien = true;
            dgvTacDungPhu.DataSource = dtDuLieu;
            TienIch.TieuDeCot(dgvTacDungPhu,
                "MaTDP", "Mã TDP",
                "TenTDP", "Tên tác dụng phụ",
                "MucDo", "Mức độ",
                "MoTa", "Mô tả",
                "SoBaiThuoc", "Số bài thuốc gây ra");
            TienIch.DoRongCot(dgvTacDungPhu, "MaTDP", 50);
            TienIch.DoRongCot(dgvTacDungPhu, "MucDo", 60);
            TienIch.DoRongCot(dgvTacDungPhu, "MoTa", 220);
            TienIch.DoRongCot(dgvTacDungPhu, "SoBaiThuoc", 70);
            chanSuKien = false;
            LocDuLieu();
            Ui.Status("Tác dụng phụ: đã tải " + dtDuLieu.Rows.Count + " bản ghi.");
        }

        void LocDuLieu()
        {
            TienIch.Loc(dtDuLieu, txtTimKiem.Text);
            chanSuKien = true;
            dgvTacDungPhu.ClearSelection();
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
            try { txtMaTDP.Text = TienIch.MaTiepTheo("TacDungPhu", "MaTDP", "TDP", 3); }
            catch { }
            txtMaTDP.Enabled = true;
            txtTenTDP.Clear();
            cboMucDo.SelectedIndex = -1;
            txtMoTa.Clear();
            chanSuKien = true;
            dgvTacDungPhu.ClearSelection();
            chanSuKien = false;
            CapNhatCheDo();
        }

        void CapNhatCheDo()
        {
            lblCheDo.Text = dangChon ? "✎ Đang chọn bản ghi – có thể Sửa hoặc Xóa" : "＋ Đang nhập bản ghi mới";
            lblCheDo.ForeColor = dangChon ? Theme.Blue : Theme.Accent;
        }

        /// Bấm vào 1 dòng trên lưới -> đổ dữ liệu lên các ô nhập
        private void dgvTacDungPhu_SelectionChanged(object sender, EventArgs e)
        {
            if (chanSuKien || dgvTacDungPhu.SelectedRows.Count == 0) return;
            DataGridViewRow r = dgvTacDungPhu.SelectedRows[0];
            txtMaTDP.Text = TienIch.S(r.Cells["MaTDP"].Value);
            txtTenTDP.Text = TienIch.S(r.Cells["TenTDP"].Value);
            TienIch.DatCombo(cboMucDo, r.Cells["MucDo"].Value);
            txtMoTa.Text = TienIch.S(r.Cells["MoTa"].Value);
            txtMaTDP.Enabled = false;   // không cho sửa khóa chính
            dangChon = true;
            CapNhatCheDo();
        }

        /// Kiểm tra dữ liệu nhập trước khi lưu
        bool HopLe()
        {
            if (!TienIch.BatBuoc(txtMaTDP, "Mã TDP")) return false;
            if (!TienIch.BatBuoc(txtTenTDP, "Tên tác dụng phụ")) return false;
            return true;
        }

        // ======================= THÊM =======================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dangChon) { Ui.Info(TienIch.NhacLamMoi); return; }
            if (!HopLe()) return;
            string ma = txtMaTDP.Text.Trim();
            bool ok = TienIch.Luu(
                @"INSERT INTO TacDungPhu (MaTDP, TenTDP, MucDo, MoTa)
                  VALUES (@MaTDP, @TenTDP, @MucDo, @MoTa)",
                "Đã thêm tác dụng phụ " + ma,
                ("@MaTDP", ma),
                ("@TenTDP", TienIch.GT(txtTenTDP)),
                ("@MucDo", TienIch.GT(cboMucDo)),
                ("@MoTa", TienIch.GT(txtMoTa)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvTacDungPhu, "MaTDP", ma);
            }
        }

        // ======================= SỬA =======================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để sửa."); return; }
            if (!HopLe()) return;
            string ma = txtMaTDP.Text.Trim();
            bool ok = TienIch.Luu(
                @"UPDATE TacDungPhu SET TenTDP = @TenTDP, MucDo = @MucDo, MoTa = @MoTa
                  WHERE MaTDP = @MaTDP",
                "Đã cập nhật tác dụng phụ " + ma,
                ("@MaTDP", ma),
                ("@TenTDP", TienIch.GT(txtTenTDP)),
                ("@MucDo", TienIch.GT(cboMucDo)),
                ("@MoTa", TienIch.GT(txtMoTa)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvTacDungPhu, "MaTDP", ma);
            }
        }

        // ======================= XÓA =======================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để xóa."); return; }
            string ma = txtMaTDP.Text.Trim();
            if (!TienIch.HoiXoa("tác dụng phụ " + ma + " - " + txtTenTDP.Text)) return;
            bool ok = TienIch.Luu(
                "DELETE FROM TacDungPhu WHERE MaTDP = @MaTDP",
                "Đã xóa tác dụng phụ " + ma,
                ("@MaTDP", ma));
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
