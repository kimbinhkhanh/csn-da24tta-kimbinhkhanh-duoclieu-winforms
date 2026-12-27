using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyDuocLieu
{
    
    public partial class frmNhomCay : Form, ICoTheTaiLai
    {
        DataTable dtDuLieu;   // dữ liệu đang hiển thị trên lưới
        bool dangChon;        // true = đang chọn 1 dòng có sẵn (để Sửa / Xóa)
        bool chanSuKien;      // chặn sự kiện SelectionChanged khi đang nạp lưới

        public frmNhomCay()
        {
            InitializeComponent();
        }

        private void frmNhomCay_Load(object sender, EventArgs e)
        {
            TienIch.DinhDangLuoi(dgvNhomCay);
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
            dtDuLieu = CSDL.LayDuLieu(@"SELECT n.MaNhom, n.TenNhom, n.MoTa,
                               (SELECT COUNT(*) FROM CayDuocLieu c WHERE c.MaNhom = n.MaNhom) AS SoCay
                        FROM NhomCayDuocLieu n
                        ORDER BY n.MaNhom");
            chanSuKien = true;
            dgvNhomCay.DataSource = dtDuLieu;
            TienIch.TieuDeCot(dgvNhomCay,
                "MaNhom", "Mã nhóm",
                "TenNhom", "Tên nhóm",
                "MoTa", "Mô tả",
                "SoCay", "Số cây");
            TienIch.DoRongCot(dgvNhomCay, "MaNhom", 60);
            TienIch.DoRongCot(dgvNhomCay, "MoTa", 240);
            TienIch.DoRongCot(dgvNhomCay, "SoCay", 50);
            chanSuKien = false;
            LocDuLieu();
            Ui.Status("Nhóm cây dược liệu: đã tải " + dtDuLieu.Rows.Count + " bản ghi.");
        }

        void LocDuLieu()
        {
            TienIch.Loc(dtDuLieu, txtTimKiem.Text);
            chanSuKien = true;
            dgvNhomCay.ClearSelection();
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
            try { txtMaNhom.Text = TienIch.MaTiepTheo("NhomCayDuocLieu", "MaNhom", "ND", 2); }
            catch { }
            txtMaNhom.Enabled = true;
            txtTenNhom.Clear();
            txtMoTa.Clear();
            chanSuKien = true;
            dgvNhomCay.ClearSelection();
            chanSuKien = false;
            CapNhatCheDo();
        }

        void CapNhatCheDo()
        {
            lblCheDo.Text = dangChon ? "✎ Đang chọn bản ghi – có thể Sửa hoặc Xóa" : "＋ Đang nhập bản ghi mới";
            lblCheDo.ForeColor = dangChon ? Theme.Blue : Theme.Accent;
        }

        /// Bấm vào 1 dòng trên lưới -> đổ dữ liệu lên các ô nhập
        private void dgvNhomCay_SelectionChanged(object sender, EventArgs e)
        {
            if (chanSuKien || dgvNhomCay.SelectedRows.Count == 0) return;
            DataGridViewRow r = dgvNhomCay.SelectedRows[0];
            txtMaNhom.Text = TienIch.S(r.Cells["MaNhom"].Value);
            txtTenNhom.Text = TienIch.S(r.Cells["TenNhom"].Value);
            txtMoTa.Text = TienIch.S(r.Cells["MoTa"].Value);
            txtMaNhom.Enabled = false;   // không cho sửa khóa chính
            dangChon = true;
            CapNhatCheDo();
        }

        /// Kiểm tra dữ liệu nhập trước khi lưu
        bool HopLe()
        {
            if (!TienIch.BatBuoc(txtMaNhom, "Mã nhóm")) return false;
            if (!TienIch.BatBuoc(txtTenNhom, "Tên nhóm")) return false;
            return true;
        }

        // ======================= THÊM =======================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dangChon) { Ui.Info(TienIch.NhacLamMoi); return; }
            if (!HopLe()) return;
            string ma = txtMaNhom.Text.Trim();
            bool ok = TienIch.Luu(
                @"INSERT INTO NhomCayDuocLieu (MaNhom, TenNhom, MoTa)
                  VALUES (@MaNhom, @TenNhom, @MoTa)",
                "Đã thêm nhóm " + ma,
                ("@MaNhom", ma),
                ("@TenNhom", TienIch.GT(txtTenNhom)),
                ("@MoTa", TienIch.GT(txtMoTa)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvNhomCay, "MaNhom", ma);
            }
        }

        // ======================= SỬA =======================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để sửa."); return; }
            if (!HopLe()) return;
            string ma = txtMaNhom.Text.Trim();
            bool ok = TienIch.Luu(
                @"UPDATE NhomCayDuocLieu SET TenNhom = @TenNhom, MoTa = @MoTa
                  WHERE MaNhom = @MaNhom",
                "Đã cập nhật nhóm " + ma,
                ("@MaNhom", ma),
                ("@TenNhom", TienIch.GT(txtTenNhom)),
                ("@MoTa", TienIch.GT(txtMoTa)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvNhomCay, "MaNhom", ma);
            }
        }

        // ======================= XÓA =======================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để xóa."); return; }
            string ma = txtMaNhom.Text.Trim();
            if (!TienIch.HoiXoa("nhóm " + ma + " - " + txtTenNhom.Text)) return;
            bool ok = TienIch.Luu(
                "DELETE FROM NhomCayDuocLieu WHERE MaNhom = @MaNhom",
                "Đã xóa nhóm " + ma,
                ("@MaNhom", ma));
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
