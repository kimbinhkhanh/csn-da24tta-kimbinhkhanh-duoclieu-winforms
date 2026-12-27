using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyDuocLieu
{
   
    public partial class frmGayRa : Form, ICoTheTaiLai
    {
        DataTable dtDuLieu;   // dữ liệu đang hiển thị trên lưới
        bool dangChon;        // true = đang chọn 1 dòng có sẵn (để Sửa / Xóa)
        bool chanSuKien;      // chặn sự kiện SelectionChanged khi đang nạp lưới

        public frmGayRa()
        {
            InitializeComponent();
        }

        private void frmGayRa_Load(object sender, EventArgs e)
        {
            TienIch.DinhDangLuoi(dgvGayRa);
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
                TienIch.NapCombo(cboTDP, "SELECT MaTDP AS Ma, MaTDP + ' - ' + TenTDP AS Ten FROM TacDungPhu ORDER BY MaTDP");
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
            dtDuLieu = CSDL.LayDuLieu(@"SELECT g.MaBaiThuoc, b.TenBaiThuoc, g.MaTDP, t.TenTDP, t.MucDo
                        FROM GayRa g JOIN BaiThuoc b   ON b.MaBaiThuoc = g.MaBaiThuoc
                                     JOIN TacDungPhu t ON t.MaTDP = g.MaTDP
                        ORDER BY g.MaBaiThuoc, g.MaTDP");
            chanSuKien = true;
            dgvGayRa.DataSource = dtDuLieu;
            TienIch.TieuDeCot(dgvGayRa,
                "MaBaiThuoc", "Mã BT",
                "TenBaiThuoc", "Tên bài thuốc",
                "MaTDP", "Mã TDP",
                "TenTDP", "Tác dụng phụ",
                "MucDo", "Mức độ");
            TienIch.DoRongCot(dgvGayRa, "MaBaiThuoc", 50);
            TienIch.DoRongCot(dgvGayRa, "MaTDP", 50);
            TienIch.DoRongCot(dgvGayRa, "MucDo", 60);
            chanSuKien = false;
            LocDuLieu();
            Ui.Status("Bài thuốc gây tác dụng phụ: đã tải " + dtDuLieu.Rows.Count + " bản ghi.");
        }

        void LocDuLieu()
        {
            TienIch.Loc(dtDuLieu, txtTimKiem.Text);
            chanSuKien = true;
            dgvGayRa.ClearSelection();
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
            cboTDP.SelectedIndex = -1;
            cboTDP.Enabled = true;
            chanSuKien = true;
            dgvGayRa.ClearSelection();
            chanSuKien = false;
            CapNhatCheDo();
        }

        void CapNhatCheDo()
        {
            lblCheDo.Text = dangChon ? "✎ Đang chọn bản ghi – có thể Sửa hoặc Xóa" : "＋ Đang nhập bản ghi mới";
            lblCheDo.ForeColor = dangChon ? Theme.Blue : Theme.Accent;
        }

        /// Bấm vào 1 dòng trên lưới -> đổ dữ liệu lên các ô nhập
        private void dgvGayRa_SelectionChanged(object sender, EventArgs e)
        {
            if (chanSuKien || dgvGayRa.SelectedRows.Count == 0) return;
            DataGridViewRow r = dgvGayRa.SelectedRows[0];
            TienIch.DatCombo(cboBaiThuoc, r.Cells["MaBaiThuoc"].Value);
            TienIch.DatCombo(cboTDP, r.Cells["MaTDP"].Value);
            cboBaiThuoc.Enabled = false;   // không cho sửa khóa chính
            cboTDP.Enabled = false;   // không cho sửa khóa chính
            dangChon = true;
            CapNhatCheDo();
        }

        /// Kiểm tra dữ liệu nhập trước khi lưu
        bool HopLe()
        {
            if (!TienIch.BatBuoc(cboBaiThuoc, "Bài thuốc")) return false;
            if (!TienIch.BatBuoc(cboTDP, "Tác dụng phụ")) return false;
            return true;
        }

        // ======================= THÊM =======================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dangChon) { Ui.Info(TienIch.NhacLamMoi); return; }
            if (!HopLe()) return;
            string maBaiThuoc = TienIch.S(cboBaiThuoc.SelectedValue);
            string maTDP = TienIch.S(cboTDP.SelectedValue);
            bool ok = TienIch.Luu(
                @"INSERT INTO GayRa (MaBaiThuoc, MaTDP)
                  VALUES (@MaBaiThuoc, @MaTDP)",
                "Đã thêm liên kết " + maBaiThuoc + " / " + maTDP,
                ("@MaBaiThuoc", maBaiThuoc),
                ("@MaTDP", maTDP));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvGayRa, "MaBaiThuoc", maBaiThuoc, "MaTDP", maTDP);
            }
        }

        // ======================= SỬA =======================
        private void btnSua_Click(object sender, EventArgs e)
        {
            Ui.Info("Bảng này chỉ gồm các cột khóa nên không có thông tin để sửa.\nHãy Xóa rồi Thêm lại.");
        }

        // ======================= XÓA =======================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để xóa."); return; }
            string maBaiThuoc = TienIch.S(cboBaiThuoc.SelectedValue);
            string maTDP = TienIch.S(cboTDP.SelectedValue);
            if (!TienIch.HoiXoa("liên kết: " + cboBaiThuoc.Text + "  ↔  " + cboTDP.Text)) return;
            bool ok = TienIch.Luu(
                "DELETE FROM GayRa WHERE MaBaiThuoc = @MaBaiThuoc AND MaTDP = @MaTDP",
                "Đã xóa liên kết " + maBaiThuoc + " / " + maTDP,
                ("@MaBaiThuoc", maBaiThuoc), ("@MaTDP", maTDP));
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
