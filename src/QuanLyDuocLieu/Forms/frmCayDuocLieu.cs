using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyDuocLieu
{
    
    public partial class frmCayDuocLieu : Form, ICoTheTaiLai
    {
        DataTable dtDuLieu;   // dữ liệu đang hiển thị trên lưới
        bool dangChon;        // true = đang chọn 1 dòng có sẵn (để Sửa / Xóa)
        bool chanSuKien;      // chặn sự kiện SelectionChanged khi đang nạp lưới

        public frmCayDuocLieu()
        {
            InitializeComponent();
        }

        private void frmCayDuocLieu_Load(object sender, EventArgs e)
        {
            TienIch.DinhDangLuoi(dgvCayDuocLieu);
            Ui.Border(pnlNhap);
            Ui.Border(pnlLuoi);
            TaiLai();
        }

        // ======================= TẢI DỮ LIỆU =======================

        public void TaiLai()
        {
            try
            {
                TienIch.NapCombo(cboNhom, "SELECT MaNhom AS Ma, MaNhom + ' - ' + TenNhom AS Ten FROM NhomCayDuocLieu ORDER BY MaNhom");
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
            dtDuLieu = CSDL.LayDuLieu(@"SELECT c.MaCay, c.TenCay, c.TenKhoaHoc, c.TenGoiKhac, c.MaNhom, n.TenNhom, c.MoTa, c.HinhAnh
                        FROM CayDuocLieu c JOIN NhomCayDuocLieu n ON n.MaNhom = c.MaNhom
                        ORDER BY c.MaCay");
            chanSuKien = true;
            dgvCayDuocLieu.DataSource = dtDuLieu;
            TienIch.TieuDeCot(dgvCayDuocLieu,
                "MaCay", "Mã cây",
                "TenCay", "Tên cây",
                "TenKhoaHoc", "Tên khoa học",
                "TenGoiKhac", "Tên gọi khác",
                "MaNhom", "Mã nhóm",
                "TenNhom", "Tên nhóm",
                "MoTa", "Mô tả",
                "HinhAnh", "Hình ảnh");
            TienIch.DoRongCot(dgvCayDuocLieu, "MaCay", 60);
            TienIch.DoRongCot(dgvCayDuocLieu, "MaNhom", 60);
            TienIch.DoRongCot(dgvCayDuocLieu, "MoTa", 220);
            chanSuKien = false;
            LocDuLieu();
            Ui.Status("Cây dược liệu: đã tải " + dtDuLieu.Rows.Count + " bản ghi.");
        }

        void LocDuLieu()
        {
            TienIch.Loc(dtDuLieu, txtTimKiem.Text);
            chanSuKien = true;
            dgvCayDuocLieu.ClearSelection();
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
            try { txtMaCay.Text = TienIch.MaTiepTheo("CayDuocLieu", "MaCay", "CD", 3); }
            catch { }
            txtMaCay.Enabled = true;
            txtTenCay.Clear();
            txtTenKhoaHoc.Clear();
            txtTenGoiKhac.Clear();
            cboNhom.SelectedIndex = -1;
            txtMoTa.Clear();
            txtHinhAnh.Clear();
            chanSuKien = true;
            dgvCayDuocLieu.ClearSelection();
            chanSuKien = false;
            CapNhatCheDo();
        }

        void CapNhatCheDo()
        {
            lblCheDo.Text = dangChon ? "✎ Đang chọn bản ghi – có thể Sửa hoặc Xóa" : "＋ Đang nhập bản ghi mới";
            lblCheDo.ForeColor = dangChon ? Theme.Blue : Theme.Accent;
        }

        /// Bấm vào 1 dòng trên lưới -> đổ dữ liệu lên các ô nhập
        private void dgvCayDuocLieu_SelectionChanged(object sender, EventArgs e)
        {
            if (chanSuKien || dgvCayDuocLieu.SelectedRows.Count == 0) return;
            DataGridViewRow r = dgvCayDuocLieu.SelectedRows[0];
            txtMaCay.Text = TienIch.S(r.Cells["MaCay"].Value);
            txtTenCay.Text = TienIch.S(r.Cells["TenCay"].Value);
            txtTenKhoaHoc.Text = TienIch.S(r.Cells["TenKhoaHoc"].Value);
            txtTenGoiKhac.Text = TienIch.S(r.Cells["TenGoiKhac"].Value);
            TienIch.DatCombo(cboNhom, r.Cells["MaNhom"].Value);
            txtMoTa.Text = TienIch.S(r.Cells["MoTa"].Value);
            txtHinhAnh.Text = TienIch.S(r.Cells["HinhAnh"].Value);
            txtMaCay.Enabled = false;   // không cho sửa khóa chính
            dangChon = true;
            CapNhatCheDo();
        }

        /// Kiểm tra dữ liệu nhập trước khi lưu
        bool HopLe()
        {
            if (!TienIch.BatBuoc(txtMaCay, "Mã cây")) return false;
            if (!TienIch.BatBuoc(txtTenCay, "Tên cây")) return false;
            if (!TienIch.BatBuoc(cboNhom, "Nhóm dược liệu")) return false;
            return true;
        }

        // ======================= THÊM =======================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dangChon) { Ui.Info(TienIch.NhacLamMoi); return; }
            if (!HopLe()) return;
            string ma = txtMaCay.Text.Trim();
            bool ok = TienIch.Luu(
                @"INSERT INTO CayDuocLieu (MaCay, TenCay, TenKhoaHoc, TenGoiKhac, MaNhom, MoTa, HinhAnh)
                  VALUES (@MaCay, @TenCay, @TenKhoaHoc, @TenGoiKhac, @MaNhom, @MoTa, @HinhAnh)",
                "Đã thêm cây " + ma,
                ("@MaCay", ma),
                ("@TenCay", TienIch.GT(txtTenCay)),
                ("@TenKhoaHoc", TienIch.GT(txtTenKhoaHoc)),
                ("@TenGoiKhac", TienIch.GT(txtTenGoiKhac)),
                ("@MaNhom", TienIch.GT(cboNhom)),
                ("@MoTa", TienIch.GT(txtMoTa)),
                ("@HinhAnh", TienIch.GT(txtHinhAnh)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvCayDuocLieu, "MaCay", ma);
            }
        }

        // ======================= SỬA =======================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để sửa."); return; }
            if (!HopLe()) return;
            string ma = txtMaCay.Text.Trim();
            bool ok = TienIch.Luu(
                @"UPDATE CayDuocLieu SET TenCay = @TenCay, TenKhoaHoc = @TenKhoaHoc, TenGoiKhac = @TenGoiKhac, MaNhom = @MaNhom, MoTa = @MoTa, HinhAnh = @HinhAnh
                  WHERE MaCay = @MaCay",
                "Đã cập nhật cây " + ma,
                ("@MaCay", ma),
                ("@TenCay", TienIch.GT(txtTenCay)),
                ("@TenKhoaHoc", TienIch.GT(txtTenKhoaHoc)),
                ("@TenGoiKhac", TienIch.GT(txtTenGoiKhac)),
                ("@MaNhom", TienIch.GT(cboNhom)),
                ("@MoTa", TienIch.GT(txtMoTa)),
                ("@HinhAnh", TienIch.GT(txtHinhAnh)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvCayDuocLieu, "MaCay", ma);
            }
        }

        // ======================= XÓA =======================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để xóa."); return; }
            string ma = txtMaCay.Text.Trim();
            if (!TienIch.HoiXoa("cây " + ma + " - " + txtTenCay.Text + "\n(kèm đặc điểm, giai đoạn, vụ trồng, giá, thành phần bài thuốc)")) return;
            bool ok = TienIch.Luu(
                "DELETE FROM CayDuocLieu WHERE MaCay = @MaCay",
                "Đã xóa cây " + ma,
                ("@MaCay", ma));
            if (ok) TaiLai();
        }

        // ======================= LÀM MỚI =======================
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            TaiLai();
        }

        // ======================= HÌNH ẢNH =======================
        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Chọn hình ảnh";
                dlg.InitialDirectory = KhoAnh.ThuMuc;
                dlg.Filter = "Hình ảnh|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Tất cả|*.*";
                if (dlg.ShowDialog() != DialogResult.OK) return;
                try
                {
                    txtHinhAnh.Text = KhoAnh.Nhap(dlg.FileName, txtMaCay.Text.Trim());
                }
                catch (Exception ex)
                {
                    Ui.Error("Không chép được ảnh: " + ex.Message);
                }
            }
        }

        private void btnBoAnh_Click(object sender, EventArgs e)
        {
            txtHinhAnh.Clear();
        }

        private void txtHinhAnh_TextChanged(object sender, EventArgs e)
        {
            KhoAnh.HienThi(picHinhAnh, txtHinhAnh.Text);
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
