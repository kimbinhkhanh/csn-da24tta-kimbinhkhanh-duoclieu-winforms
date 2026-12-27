using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyDuocLieu
{
    
    public partial class frmDacDiemCay : Form, ICoTheTaiLai
    {
        DataTable dtDuLieu;   // dữ liệu đang hiển thị trên lưới
        bool dangChon;        // true = đang chọn 1 dòng có sẵn (để Sửa / Xóa)
        bool chanSuKien;      // chặn sự kiện SelectionChanged khi đang nạp lưới

        public frmDacDiemCay()
        {
            InitializeComponent();
        }

        private void frmDacDiemCay_Load(object sender, EventArgs e)
        {
            TienIch.DinhDangLuoi(dgvDacDiemCay);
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
            dtDuLieu = CSDL.LayDuLieu(@"SELECT d.MaDacDiem, d.MaCay, c.TenCay, d.Than, d.La, d.Hoa, d.Qua, d.Re, d.Canh
                        FROM DacDiemCay d JOIN CayDuocLieu c ON c.MaCay = d.MaCay
                        ORDER BY d.MaDacDiem");
            chanSuKien = true;
            dgvDacDiemCay.DataSource = dtDuLieu;
            TienIch.TieuDeCot(dgvDacDiemCay,
                "MaDacDiem", "Mã ĐĐ",
                "MaCay", "Mã cây",
                "TenCay", "Tên cây",
                "Than", "Thân",
                "La", "Lá",
                "Hoa", "Hoa",
                "Qua", "Quả",
                "Re", "Rễ",
                "Canh", "Cành");
            TienIch.DoRongCot(dgvDacDiemCay, "MaDacDiem", 55);
            TienIch.DoRongCot(dgvDacDiemCay, "MaCay", 55);
            chanSuKien = false;
            LocDuLieu();
            Ui.Status("Đặc điểm cây: đã tải " + dtDuLieu.Rows.Count + " bản ghi.");
        }

        void LocDuLieu()
        {
            TienIch.Loc(dtDuLieu, txtTimKiem.Text);
            chanSuKien = true;
            dgvDacDiemCay.ClearSelection();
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
            try { txtMaDacDiem.Text = TienIch.MaTiepTheo("DacDiemCay", "MaDacDiem", "DD", 3); }
            catch { }
            txtMaDacDiem.Enabled = true;
            cboCay.SelectedIndex = -1;
            txtThan.Clear();
            txtLa.Clear();
            txtHoa.Clear();
            txtQua.Clear();
            txtRe.Clear();
            txtCanh.Clear();
            chanSuKien = true;
            dgvDacDiemCay.ClearSelection();
            chanSuKien = false;
            CapNhatCheDo();
        }

        void CapNhatCheDo()
        {
            lblCheDo.Text = dangChon ? "✎ Đang chọn bản ghi – có thể Sửa hoặc Xóa" : "＋ Đang nhập bản ghi mới";
            lblCheDo.ForeColor = dangChon ? Theme.Blue : Theme.Accent;
        }

        /// Bấm vào 1 dòng trên lưới -> đổ dữ liệu lên các ô nhập
        private void dgvDacDiemCay_SelectionChanged(object sender, EventArgs e)
        {
            if (chanSuKien || dgvDacDiemCay.SelectedRows.Count == 0) return;
            DataGridViewRow r = dgvDacDiemCay.SelectedRows[0];
            txtMaDacDiem.Text = TienIch.S(r.Cells["MaDacDiem"].Value);
            TienIch.DatCombo(cboCay, r.Cells["MaCay"].Value);
            txtThan.Text = TienIch.S(r.Cells["Than"].Value);
            txtLa.Text = TienIch.S(r.Cells["La"].Value);
            txtHoa.Text = TienIch.S(r.Cells["Hoa"].Value);
            txtQua.Text = TienIch.S(r.Cells["Qua"].Value);
            txtRe.Text = TienIch.S(r.Cells["Re"].Value);
            txtCanh.Text = TienIch.S(r.Cells["Canh"].Value);
            txtMaDacDiem.Enabled = false;   // không cho sửa khóa chính
            dangChon = true;
            CapNhatCheDo();
        }

        /// Kiểm tra dữ liệu nhập trước khi lưu
        bool HopLe()
        {
            if (!TienIch.BatBuoc(txtMaDacDiem, "Mã đặc điểm")) return false;
            if (!TienIch.BatBuoc(cboCay, "Cây dược liệu")) return false;
            return true;
        }

        // ======================= THÊM =======================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dangChon) { Ui.Info(TienIch.NhacLamMoi); return; }
            if (!HopLe()) return;
            string ma = txtMaDacDiem.Text.Trim();
            bool ok = TienIch.Luu(
                @"INSERT INTO DacDiemCay (MaDacDiem, MaCay, Than, La, Hoa, Qua, Re, Canh)
                  VALUES (@MaDacDiem, @MaCay, @Than, @La, @Hoa, @Qua, @Re, @Canh)",
                "Đã thêm đặc điểm " + ma,
                ("@MaDacDiem", ma),
                ("@MaCay", TienIch.GT(cboCay)),
                ("@Than", TienIch.GT(txtThan)),
                ("@La", TienIch.GT(txtLa)),
                ("@Hoa", TienIch.GT(txtHoa)),
                ("@Qua", TienIch.GT(txtQua)),
                ("@Re", TienIch.GT(txtRe)),
                ("@Canh", TienIch.GT(txtCanh)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvDacDiemCay, "MaDacDiem", ma);
            }
        }

        // ======================= SỬA =======================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để sửa."); return; }
            if (!HopLe()) return;
            string ma = txtMaDacDiem.Text.Trim();
            bool ok = TienIch.Luu(
                @"UPDATE DacDiemCay SET MaCay = @MaCay, Than = @Than, La = @La, Hoa = @Hoa, Qua = @Qua, Re = @Re, Canh = @Canh
                  WHERE MaDacDiem = @MaDacDiem",
                "Đã cập nhật đặc điểm " + ma,
                ("@MaDacDiem", ma),
                ("@MaCay", TienIch.GT(cboCay)),
                ("@Than", TienIch.GT(txtThan)),
                ("@La", TienIch.GT(txtLa)),
                ("@Hoa", TienIch.GT(txtHoa)),
                ("@Qua", TienIch.GT(txtQua)),
                ("@Re", TienIch.GT(txtRe)),
                ("@Canh", TienIch.GT(txtCanh)));
            if (ok)
            {
                TaiLai();
                TienIch.ChonDong(dgvDacDiemCay, "MaDacDiem", ma);
            }
        }

        // ======================= XÓA =======================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!dangChon) { Ui.Info("Hãy chọn một dòng trong bảng để xóa."); return; }
            string ma = txtMaDacDiem.Text.Trim();
            if (!TienIch.HoiXoa("đặc điểm " + ma + " - " + cboCay.Text)) return;
            bool ok = TienIch.Luu(
                "DELETE FROM DacDiemCay WHERE MaDacDiem = @MaDacDiem",
                "Đã xóa đặc điểm " + ma,
                ("@MaDacDiem", ma));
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
