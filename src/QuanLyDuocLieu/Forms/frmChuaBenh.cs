using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyDuocLieu
{
   
    public partial class frmChuaBenh : Form, ICoTheTaiLai
    {
        DataTable dtDuLieu;   // dữ liệu đang hiển thị trên lưới
        bool dangChon;        // true = đang chọn 1 dòng có sẵn (để Sửa / Xóa)
        bool chanSuKien;      // chặn sự kiện SelectionChanged khi đang nạp lưới

        public frmChuaBenh()
        {
            InitializeComponent();
        }

        private void frmChuaBenh_Load(object sender, EventArgs e)
        {
            TienIch.DinhDangLuoi(dgvChuaBenh);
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
                TienIch.NapCombo(cboBenh, "SELECT MaBenh AS Ma, MaBenh + ' - ' + TenBenh AS Ten FROM Benh ORDER BY MaBenh");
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
            dtDuLieu = CSDL.LayDuLieu(@"SELECT ch.MaBaiThuoc, b.TenBaiThuoc, ch.MaBenh, e.TenBenh, ch.MucDoHieuQua
                        FROM Chua ch JOIN BaiThuoc b ON b.MaBaiThuoc = ch.MaBaiThuoc
                                     JOIN Benh e     ON e.MaBenh = ch.MaBenh
                        ORDER BY ch.MaBaiThuoc, ch.MaBenh");
            chanSuKien = true;
            dgvChuaBenh.DataSource = dtDuLieu;
            TienIch.TieuDeCot(dgvChuaBenh,
                "MaBaiThuoc", "Mã BT",
                "TenBaiThuoc", "Tên bài thuốc",
                "MaBenh", "Mã bệnh",
                "TenBenh", "Tên bệnh",
                "MucDoHieuQua", "Mức độ hiệu quả");
            TienIch.DoRongCot(dgvChuaBenh, "MaBaiThuoc", 50);
            TienIch.DoRongCot(dgvChuaBenh, "MaBenh", 50);
            TienIch.DoRongCot(dgvChuaBenh, "MucDoHieuQua", 70);
            chanSuKien = false;
            LocDuLieu();
            Ui.Status("Bài thuốc chữa bệnh: đã tải " + dtDuLieu.Rows.Count + " bản ghi.");
        }

        void LocDuLieu()
        {
            TienIch.Loc(dtDuLieu, txtTimKiem.Text);
            chanSuKien = true;
            dgvChuaBenh.ClearSelection();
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
            cboBenh.SelectedIndex = -1;
            cboBenh.Enabled = true;
            cboMucDoHieuQua.SelectedIndex = -1;
            chanSuKien = true;
            dgvChuaBenh.ClearSelection();
            chanSuKien = false;
            CapNhatCheDo();
        }

        void CapNhatCheDo()
        {
            lblCheDo.Text = dangChon ? "✎ Đang chọn bản ghi – có thể Sửa hoặc Xóa" : "＋ Đang nhập bản ghi mới";
            lblCheDo.ForeColor = dangChon ? Theme.Blue : Theme.Accent;
        }

        /// Bấm vào 1 dòng trên lưới -> đổ dữ liệu lên các ô nhập
        private void dgvChuaBenh_SelectionChanged(object sender, EventArgs e)
        {
            if (chanSuKien || dgvChuaBenh.SelectedRows.Count == 0) return;
            DataGridViewRow r = dgvChuaBenh.SelectedRows[0];
            TienIch.DatCombo(cboBaiThuoc, r.Cells["MaBaiThuoc"].Value);
            TienIch.DatCombo(cboBenh, r.Cells["MaBenh"].Value);
            TienIch.DatCombo(cboMucDoHieuQua, r.Cells["MucDoHieuQua"].Value);
            cboBaiThuoc.Enabled = false;   // không cho sửa khóa chính
            cboBenh.Enabled = false;   // không cho sửa khóa chính
            dangChon = true;
            CapNhatCheDo();
        }

        /// Kiểm tra dữ liệu nhập trước khi lưu
        bool HopLe()
        {
            if (!TienIch.BatBuoc(cboBaiThuoc, "Bài thuốc")) return false;
            if (!TienIch.BatBuoc(cboBenh, "Bệnh")) return false;
            return true;
        }

        // ======================= THÊM =======================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dangChon) { Ui.Info(TienIch.NhacLamMoi); return; }
            if (!HopLe()) return;
            string maBaiThuoc = TienIch.S(cboBaiThuoc.SelectedValue);
            string maBenh = TienIch.S(cboBenh.SelectedValue);
            bool ok = TienIch.Luu(
                @"INSERT INTO Chua (MaBaiThuoc, MaBenh, MucDoHieuQua)
                  VALUES (@MaBaiThuoc, @MaBenh, @MucDoHieuQua)",
                "Đã thêm liên kết " + maBaiThuoc + " / " + maBenh,
                ("@MaBaiThuoc", maBaiThuoc),
                ("@MaBenh", maBenh),
                ("@MucDoHieuQua", TienIch.GT(cboMucDoHieuQua)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvChuaBenh, "MaBaiThuoc", maBaiThuoc, "MaBenh", maBenh);
            }
        }

        // ======================= SỬA =======================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để sửa."); return; }
            if (!HopLe()) return;
            string maBaiThuoc = TienIch.S(cboBaiThuoc.SelectedValue);
            string maBenh = TienIch.S(cboBenh.SelectedValue);
            bool ok = TienIch.Luu(
                @"UPDATE Chua SET MucDoHieuQua = @MucDoHieuQua
                  WHERE MaBaiThuoc = @MaBaiThuoc AND MaBenh = @MaBenh",
                "Đã cập nhật liên kết " + maBaiThuoc + " / " + maBenh,
                ("@MaBaiThuoc", maBaiThuoc),
                ("@MaBenh", maBenh),
                ("@MucDoHieuQua", TienIch.GT(cboMucDoHieuQua)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvChuaBenh, "MaBaiThuoc", maBaiThuoc, "MaBenh", maBenh);
            }
        }

        // ======================= XÓA =======================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để xóa."); return; }
            string maBaiThuoc = TienIch.S(cboBaiThuoc.SelectedValue);
            string maBenh = TienIch.S(cboBenh.SelectedValue);
            if (!TienIch.HoiXoa("liên kết: " + cboBaiThuoc.Text + "  ↔  " + cboBenh.Text)) return;
            bool ok = TienIch.Luu(
                "DELETE FROM Chua WHERE MaBaiThuoc = @MaBaiThuoc AND MaBenh = @MaBenh",
                "Đã xóa liên kết " + maBaiThuoc + " / " + maBenh,
                ("@MaBaiThuoc", maBaiThuoc), ("@MaBenh", maBenh));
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
