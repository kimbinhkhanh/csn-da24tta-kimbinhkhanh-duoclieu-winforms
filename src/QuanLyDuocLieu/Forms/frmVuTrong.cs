using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyDuocLieu
{

    public partial class frmVuTrong : Form, ICoTheTaiLai
    {
        DataTable dtDuLieu;   // dữ liệu đang hiển thị trên lưới
        bool dangChon;        // true = đang chọn 1 dòng có sẵn (để Sửa / Xóa)
        bool chanSuKien;      // chặn sự kiện SelectionChanged khi đang nạp lưới

        public frmVuTrong()
        {
            InitializeComponent();
        }

        private void frmVuTrong_Load(object sender, EventArgs e)
        {
            TienIch.DinhDangLuoi(dgvVuTrong);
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
                TienIch.NapCombo(cboDiaChi, "SELECT MaDiaChi AS Ma, MaDiaChi + ' - ' + DiaChi AS Ten FROM DiaChiTrong ORDER BY MaDiaChi");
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
            dtDuLieu = CSDL.LayDuLieu(@"SELECT v.MaVuTrong, v.MaCay, c.TenCay, v.MaDiaChi, d.DiaChi, v.NgayTrong, v.NgayThuHoach,
                               v.QuyMo, v.DienTich, v.ChiPhi, v.DoanhThu, (v.DoanhThu - v.ChiPhi) AS LoiNhuan
                        FROM VuTrong v JOIN CayDuocLieu c ON c.MaCay = v.MaCay
                                       JOIN DiaChiTrong d ON d.MaDiaChi = v.MaDiaChi
                        ORDER BY v.MaVuTrong");
            chanSuKien = true;
            dgvVuTrong.DataSource = dtDuLieu;
            TienIch.TieuDeCot(dgvVuTrong,
                "MaVuTrong", "Mã vụ",
                "MaCay", "Mã cây",
                "TenCay", "Tên cây",
                "MaDiaChi", "Mã ĐC",
                "DiaChi", "Địa chỉ",
                "NgayTrong", "Ngày trồng",
                "NgayThuHoach", "Ngày thu hoạch",
                "QuyMo", "Quy mô",
                "DienTich", "Diện tích (m²)",
                "ChiPhi", "Chi phí",
                "DoanhThu", "Doanh thu",
                "LoiNhuan", "Lợi nhuận");
            TienIch.CotTien(dgvVuTrong, "ChiPhi", "DoanhThu", "LoiNhuan");
            TienIch.DoRongCot(dgvVuTrong, "MaVuTrong", 55);
            TienIch.DoRongCot(dgvVuTrong, "MaCay", 55);
            TienIch.DoRongCot(dgvVuTrong, "MaDiaChi", 55);
            TienIch.DoRongCot(dgvVuTrong, "DiaChi", 150);
            chanSuKien = false;
            LocDuLieu();
            Ui.Status("Vụ trồng: đã tải " + dtDuLieu.Rows.Count + " bản ghi.");
        }

        void LocDuLieu()
        {
            TienIch.Loc(dtDuLieu, txtTimKiem.Text);
            chanSuKien = true;
            dgvVuTrong.ClearSelection();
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
            try { txtMaVuTrong.Text = TienIch.MaTiepTheo("VuTrong", "MaVuTrong", "VT", 3); }
            catch { }
            txtMaVuTrong.Enabled = true;
            cboCay.SelectedIndex = -1;
            cboDiaChi.SelectedIndex = -1;
            TienIch.DatNgay(dtpNgayTrong, null);
            TienIch.DatNgay(dtpNgayThuHoach, null);
            cboQuyMo.Text = "";
            numDienTich.Value = numDienTich.Minimum;
            numChiPhi.Value = numChiPhi.Minimum;
            numDoanhThu.Value = numDoanhThu.Minimum;
            chanSuKien = true;
            dgvVuTrong.ClearSelection();
            chanSuKien = false;
            CapNhatCheDo();
        }

        void CapNhatCheDo()
        {
            lblCheDo.Text = dangChon ? "✎ Đang chọn bản ghi – có thể Sửa hoặc Xóa" : "＋ Đang nhập bản ghi mới";
            lblCheDo.ForeColor = dangChon ? Theme.Blue : Theme.Accent;
        }

        /// Bấm vào 1 dòng trên lưới -> đổ dữ liệu lên các ô nhập
        private void dgvVuTrong_SelectionChanged(object sender, EventArgs e)
        {
            if (chanSuKien || dgvVuTrong.SelectedRows.Count == 0) return;
            DataGridViewRow r = dgvVuTrong.SelectedRows[0];
            txtMaVuTrong.Text = TienIch.S(r.Cells["MaVuTrong"].Value);
            TienIch.DatCombo(cboCay, r.Cells["MaCay"].Value);
            TienIch.DatCombo(cboDiaChi, r.Cells["MaDiaChi"].Value);
            TienIch.DatNgay(dtpNgayTrong, r.Cells["NgayTrong"].Value);
            TienIch.DatNgay(dtpNgayThuHoach, r.Cells["NgayThuHoach"].Value);
            cboQuyMo.Text = TienIch.S(r.Cells["QuyMo"].Value);
            TienIch.DatSo(numDienTich, r.Cells["DienTich"].Value);
            TienIch.DatSo(numChiPhi, r.Cells["ChiPhi"].Value);
            TienIch.DatSo(numDoanhThu, r.Cells["DoanhThu"].Value);
            txtMaVuTrong.Enabled = false;   // không cho sửa khóa chính
            dangChon = true;
            CapNhatCheDo();
        }

        /// Kiểm tra dữ liệu nhập trước khi lưu
        bool HopLe()
        {
            if (!TienIch.BatBuoc(txtMaVuTrong, "Mã vụ trồng")) return false;
            if (!TienIch.BatBuoc(cboCay, "Cây dược liệu")) return false;
            if (!TienIch.BatBuoc(cboDiaChi, "Địa chỉ trồng")) return false;
            if (dtpNgayThuHoach.Checked && dtpNgayThuHoach.Value.Date < dtpNgayTrong.Value.Date)
            {
                Ui.Warn("Ngày thu hoạch phải sau hoặc bằng ngày trồng.");
                dtpNgayThuHoach.Focus();
                return false;
            }
            return true;
        }

        // ======================= THÊM =======================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dangChon) { Ui.Info(TienIch.NhacLamMoi); return; }
            if (!HopLe()) return;
            string ma = txtMaVuTrong.Text.Trim();
            bool ok = TienIch.Luu(
                @"INSERT INTO VuTrong (MaVuTrong, MaCay, MaDiaChi, NgayTrong, NgayThuHoach, QuyMo, DienTich, ChiPhi, DoanhThu)
                  VALUES (@MaVuTrong, @MaCay, @MaDiaChi, @NgayTrong, @NgayThuHoach, @QuyMo, @DienTich, @ChiPhi, @DoanhThu)",
                "Đã thêm vụ trồng " + ma,
                ("@MaVuTrong", ma),
                ("@MaCay", TienIch.GT(cboCay)),
                ("@MaDiaChi", TienIch.GT(cboDiaChi)),
                ("@NgayTrong", TienIch.GT(dtpNgayTrong)),
                ("@NgayThuHoach", TienIch.GT(dtpNgayThuHoach)),
                ("@QuyMo", TienIch.GT(cboQuyMo)),
                ("@DienTich", numDienTich.Value),
                ("@ChiPhi", numChiPhi.Value),
                ("@DoanhThu", numDoanhThu.Value));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvVuTrong, "MaVuTrong", ma);
            }
        }

        // ======================= SỬA =======================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để sửa."); return; }
            if (!HopLe()) return;
            string ma = txtMaVuTrong.Text.Trim();
            bool ok = TienIch.Luu(
                @"UPDATE VuTrong SET MaCay = @MaCay, MaDiaChi = @MaDiaChi, NgayTrong = @NgayTrong, NgayThuHoach = @NgayThuHoach, QuyMo = @QuyMo, DienTich = @DienTich, ChiPhi = @ChiPhi, DoanhThu = @DoanhThu
                  WHERE MaVuTrong = @MaVuTrong",
                "Đã cập nhật vụ trồng " + ma,
                ("@MaVuTrong", ma),
                ("@MaCay", TienIch.GT(cboCay)),
                ("@MaDiaChi", TienIch.GT(cboDiaChi)),
                ("@NgayTrong", TienIch.GT(dtpNgayTrong)),
                ("@NgayThuHoach", TienIch.GT(dtpNgayThuHoach)),
                ("@QuyMo", TienIch.GT(cboQuyMo)),
                ("@DienTich", numDienTich.Value),
                ("@ChiPhi", numChiPhi.Value),
                ("@DoanhThu", numDoanhThu.Value));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvVuTrong, "MaVuTrong", ma);
            }
        }

        // ======================= XÓA =======================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để xóa."); return; }
            string ma = txtMaVuTrong.Text.Trim();
            if (!TienIch.HoiXoa("vụ trồng " + ma + " - " + cboCay.Text)) return;
            bool ok = TienIch.Luu(
                "DELETE FROM VuTrong WHERE MaVuTrong = @MaVuTrong",
                "Đã xóa vụ trồng " + ma,
                ("@MaVuTrong", ma));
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
