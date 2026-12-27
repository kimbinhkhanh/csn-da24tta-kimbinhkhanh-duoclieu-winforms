using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyDuocLieu
{
    
    public partial class frmGiaiDoanPhatTrien : Form, ICoTheTaiLai
    {
        DataTable dtDuLieu;   // dữ liệu đang hiển thị trên lưới
        bool dangChon;        // true = đang chọn 1 dòng có sẵn (để Sửa / Xóa)
        bool chanSuKien;      // chặn sự kiện SelectionChanged khi đang nạp lưới

        public frmGiaiDoanPhatTrien()
        {
            InitializeComponent();
        }

        private void frmGiaiDoanPhatTrien_Load(object sender, EventArgs e)
        {
            TienIch.DinhDangLuoi(dgvGiaiDoan);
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
            dtDuLieu = CSDL.LayDuLieu(@"SELECT g.MaGiaiDoan, g.MaCay, c.TenCay, g.ThuTu, g.TenGiaiDoan, g.ThoiGian, g.DieuKienChamSoc, g.MoTa
                        FROM GiaiDoanPhatTrien g JOIN CayDuocLieu c ON c.MaCay = g.MaCay
                        ORDER BY g.MaCay, g.ThuTu");
            chanSuKien = true;
            dgvGiaiDoan.DataSource = dtDuLieu;
            TienIch.TieuDeCot(dgvGiaiDoan,
                "MaGiaiDoan", "Mã GĐ",
                "MaCay", "Mã cây",
                "TenCay", "Tên cây",
                "ThuTu", "Thứ tự",
                "TenGiaiDoan", "Tên giai đoạn",
                "ThoiGian", "Thời gian",
                "DieuKienChamSoc", "Điều kiện chăm sóc",
                "MoTa", "Mô tả");
            TienIch.DoRongCot(dgvGiaiDoan, "MaGiaiDoan", 55);
            TienIch.DoRongCot(dgvGiaiDoan, "MaCay", 55);
            TienIch.DoRongCot(dgvGiaiDoan, "ThuTu", 45);
            TienIch.DoRongCot(dgvGiaiDoan, "DieuKienChamSoc", 180);
            TienIch.DoRongCot(dgvGiaiDoan, "MoTa", 160);
            chanSuKien = false;
            LocDuLieu();
            Ui.Status("Giai đoạn phát triển: đã tải " + dtDuLieu.Rows.Count + " bản ghi.");
        }

        void LocDuLieu()
        {
            TienIch.Loc(dtDuLieu, txtTimKiem.Text);
            chanSuKien = true;
            dgvGiaiDoan.ClearSelection();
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
            try { txtMaGiaiDoan.Text = TienIch.MaTiepTheo("GiaiDoanPhatTrien", "MaGiaiDoan", "GD", 3); }
            catch { }
            txtMaGiaiDoan.Enabled = true;
            cboCay.SelectedIndex = -1;
            txtTenGiaiDoan.Clear();
            numThuTu.Value = numThuTu.Minimum;
            txtThoiGian.Clear();
            txtDieuKienChamSoc.Clear();
            txtMoTa.Clear();
            chanSuKien = true;
            dgvGiaiDoan.ClearSelection();
            chanSuKien = false;
            CapNhatCheDo();
        }

        void CapNhatCheDo()
        {
            lblCheDo.Text = dangChon ? "✎ Đang chọn bản ghi – có thể Sửa hoặc Xóa" : "＋ Đang nhập bản ghi mới";
            lblCheDo.ForeColor = dangChon ? Theme.Blue : Theme.Accent;
        }

        /// Bấm vào 1 dòng trên lưới -> đổ dữ liệu lên các ô nhập
        private void dgvGiaiDoan_SelectionChanged(object sender, EventArgs e)
        {
            if (chanSuKien || dgvGiaiDoan.SelectedRows.Count == 0) return;
            DataGridViewRow r = dgvGiaiDoan.SelectedRows[0];
            txtMaGiaiDoan.Text = TienIch.S(r.Cells["MaGiaiDoan"].Value);
            TienIch.DatCombo(cboCay, r.Cells["MaCay"].Value);
            txtTenGiaiDoan.Text = TienIch.S(r.Cells["TenGiaiDoan"].Value);
            TienIch.DatSo(numThuTu, r.Cells["ThuTu"].Value);
            txtThoiGian.Text = TienIch.S(r.Cells["ThoiGian"].Value);
            txtDieuKienChamSoc.Text = TienIch.S(r.Cells["DieuKienChamSoc"].Value);
            txtMoTa.Text = TienIch.S(r.Cells["MoTa"].Value);
            txtMaGiaiDoan.Enabled = false;   // không cho sửa khóa chính
            dangChon = true;
            CapNhatCheDo();
        }

        /// Kiểm tra dữ liệu nhập trước khi lưu
        bool HopLe()
        {
            if (!TienIch.BatBuoc(txtMaGiaiDoan, "Mã giai đoạn")) return false;
            if (!TienIch.BatBuoc(cboCay, "Cây dược liệu")) return false;
            if (!TienIch.BatBuoc(txtTenGiaiDoan, "Tên giai đoạn")) return false;
            return true;
        }

        // ======================= THÊM =======================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dangChon) { Ui.Info(TienIch.NhacLamMoi); return; }
            if (!HopLe()) return;
            string ma = txtMaGiaiDoan.Text.Trim();
            bool ok = TienIch.Luu(
                @"INSERT INTO GiaiDoanPhatTrien (MaGiaiDoan, MaCay, TenGiaiDoan, ThuTu, ThoiGian, DieuKienChamSoc, MoTa)
                  VALUES (@MaGiaiDoan, @MaCay, @TenGiaiDoan, @ThuTu, @ThoiGian, @DieuKienChamSoc, @MoTa)",
                "Đã thêm giai đoạn " + ma,
                ("@MaGiaiDoan", ma),
                ("@MaCay", TienIch.GT(cboCay)),
                ("@TenGiaiDoan", TienIch.GT(txtTenGiaiDoan)),
                ("@ThuTu", (int)numThuTu.Value),
                ("@ThoiGian", TienIch.GT(txtThoiGian)),
                ("@DieuKienChamSoc", TienIch.GT(txtDieuKienChamSoc)),
                ("@MoTa", TienIch.GT(txtMoTa)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvGiaiDoan, "MaGiaiDoan", ma);
            }
        }

        // ======================= SỬA =======================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để sửa."); return; }
            if (!HopLe()) return;
            string ma = txtMaGiaiDoan.Text.Trim();
            bool ok = TienIch.Luu(
                @"UPDATE GiaiDoanPhatTrien SET MaCay = @MaCay, TenGiaiDoan = @TenGiaiDoan, ThuTu = @ThuTu, ThoiGian = @ThoiGian, DieuKienChamSoc = @DieuKienChamSoc, MoTa = @MoTa
                  WHERE MaGiaiDoan = @MaGiaiDoan",
                "Đã cập nhật giai đoạn " + ma,
                ("@MaGiaiDoan", ma),
                ("@MaCay", TienIch.GT(cboCay)),
                ("@TenGiaiDoan", TienIch.GT(txtTenGiaiDoan)),
                ("@ThuTu", (int)numThuTu.Value),
                ("@ThoiGian", TienIch.GT(txtThoiGian)),
                ("@DieuKienChamSoc", TienIch.GT(txtDieuKienChamSoc)),
                ("@MoTa", TienIch.GT(txtMoTa)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvGiaiDoan, "MaGiaiDoan", ma);
            }
        }

        // ======================= XÓA =======================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để xóa."); return; }
            string ma = txtMaGiaiDoan.Text.Trim();
            if (!TienIch.HoiXoa("giai đoạn " + ma + " - " + txtTenGiaiDoan.Text)) return;
            bool ok = TienIch.Luu(
                "DELETE FROM GiaiDoanPhatTrien WHERE MaGiaiDoan = @MaGiaiDoan",
                "Đã xóa giai đoạn " + ma,
                ("@MaGiaiDoan", ma));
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
