using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyDuocLieu
{
    
    public partial class frmBenh : Form, ICoTheTaiLai
    {
        DataTable dtDuLieu;   // dữ liệu đang hiển thị trên lưới
        bool dangChon;        // true = đang chọn 1 dòng có sẵn (để Sửa / Xóa)
        bool chanSuKien;      // chặn sự kiện SelectionChanged khi đang nạp lưới

        public frmBenh()
        {
            InitializeComponent();
        }

        private void frmBenh_Load(object sender, EventArgs e)
        {
            TienIch.DinhDangLuoi(dgvBenh);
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
            dtDuLieu = CSDL.LayDuLieu(@"SELECT e.MaBenh, e.TenBenh, e.TrieuChung, e.MoTa,
                               (SELECT COUNT(*) FROM Chua c WHERE c.MaBenh = e.MaBenh) AS SoBaiThuoc
                        FROM Benh e
                        ORDER BY e.MaBenh");
            chanSuKien = true;
            dgvBenh.DataSource = dtDuLieu;
            TienIch.TieuDeCot(dgvBenh,
                "MaBenh", "Mã bệnh",
                "TenBenh", "Tên bệnh",
                "TrieuChung", "Triệu chứng",
                "MoTa", "Mô tả",
                "SoBaiThuoc", "Số bài thuốc");
            TienIch.DoRongCot(dgvBenh, "MaBenh", 50);
            TienIch.DoRongCot(dgvBenh, "TrieuChung", 180);
            TienIch.DoRongCot(dgvBenh, "MoTa", 180);
            TienIch.DoRongCot(dgvBenh, "SoBaiThuoc", 55);
            chanSuKien = false;
            LocDuLieu();
            Ui.Status("Bệnh thông thường: đã tải " + dtDuLieu.Rows.Count + " bản ghi.");
        }

        void LocDuLieu()
        {
            TienIch.Loc(dtDuLieu, txtTimKiem.Text);
            chanSuKien = true;
            dgvBenh.ClearSelection();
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
            try { txtMaBenh.Text = TienIch.MaTiepTheo("Benh", "MaBenh", "BE", 3); }
            catch { }
            txtMaBenh.Enabled = true;
            txtTenBenh.Clear();
            txtTrieuChung.Clear();
            txtMoTa.Clear();
            chanSuKien = true;
            dgvBenh.ClearSelection();
            chanSuKien = false;
            CapNhatCheDo();
        }

        void CapNhatCheDo()
        {
            lblCheDo.Text = dangChon ? "✎ Đang chọn bản ghi – có thể Sửa hoặc Xóa" : "＋ Đang nhập bản ghi mới";
            lblCheDo.ForeColor = dangChon ? Theme.Blue : Theme.Accent;
        }

        /// Bấm vào 1 dòng trên lưới -> đổ dữ liệu lên các ô nhập
        private void dgvBenh_SelectionChanged(object sender, EventArgs e)
        {
            if (chanSuKien || dgvBenh.SelectedRows.Count == 0) return;
            DataGridViewRow r = dgvBenh.SelectedRows[0];
            txtMaBenh.Text = TienIch.S(r.Cells["MaBenh"].Value);
            txtTenBenh.Text = TienIch.S(r.Cells["TenBenh"].Value);
            txtTrieuChung.Text = TienIch.S(r.Cells["TrieuChung"].Value);
            txtMoTa.Text = TienIch.S(r.Cells["MoTa"].Value);
            txtMaBenh.Enabled = false;   // không cho sửa khóa chính
            dangChon = true;
            CapNhatCheDo();
        }

        /// Kiểm tra dữ liệu nhập trước khi lưu
        bool HopLe()
        {
            if (!TienIch.BatBuoc(txtMaBenh, "Mã bệnh")) return false;
            if (!TienIch.BatBuoc(txtTenBenh, "Tên bệnh")) return false;
            return true;
        }

        // ======================= THÊM =======================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dangChon) { Ui.Info(TienIch.NhacLamMoi); return; }
            if (!HopLe()) return;
            string ma = txtMaBenh.Text.Trim();
            bool ok = TienIch.Luu(
                @"INSERT INTO Benh (MaBenh, TenBenh, TrieuChung, MoTa)
                  VALUES (@MaBenh, @TenBenh, @TrieuChung, @MoTa)",
                "Đã thêm bệnh " + ma,
                ("@MaBenh", ma),
                ("@TenBenh", TienIch.GT(txtTenBenh)),
                ("@TrieuChung", TienIch.GT(txtTrieuChung)),
                ("@MoTa", TienIch.GT(txtMoTa)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvBenh, "MaBenh", ma);
            }
        }

        // ======================= SỬA =======================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để sửa."); return; }
            if (!HopLe()) return;
            string ma = txtMaBenh.Text.Trim();
            bool ok = TienIch.Luu(
                @"UPDATE Benh SET TenBenh = @TenBenh, TrieuChung = @TrieuChung, MoTa = @MoTa
                  WHERE MaBenh = @MaBenh",
                "Đã cập nhật bệnh " + ma,
                ("@MaBenh", ma),
                ("@TenBenh", TienIch.GT(txtTenBenh)),
                ("@TrieuChung", TienIch.GT(txtTrieuChung)),
                ("@MoTa", TienIch.GT(txtMoTa)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvBenh, "MaBenh", ma);
            }
        }

        // ======================= XÓA =======================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để xóa."); return; }
            string ma = txtMaBenh.Text.Trim();
            if (!TienIch.HoiXoa("bệnh " + ma + " - " + txtTenBenh.Text)) return;
            bool ok = TienIch.Luu(
                "DELETE FROM Benh WHERE MaBenh = @MaBenh",
                "Đã xóa bệnh " + ma,
                ("@MaBenh", ma));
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
