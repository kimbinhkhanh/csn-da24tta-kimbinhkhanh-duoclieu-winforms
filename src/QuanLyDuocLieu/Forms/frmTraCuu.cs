using System;
using System.Windows.Forms;

namespace QuanLyDuocLieu
{
  
    public partial class frmTraCuu : Form, ICoTheTaiLai
    {
        bool dangNap;   // chặn sự kiện khi đang nạp ComboBox

        public frmTraCuu()
        {
            InitializeComponent();
        }

        private void frmTraCuu_Load(object sender, EventArgs e)
        {
            TienIch.DinhDangLuoi(dgvBenh);
            TienIch.DinhDangLuoi(dgvCay);
            Ui.Border(pnlBenh);
            Ui.Border(pnlCay);
            TaiLai();
        }

        public void TaiLai()
        {
            try
            {
                NapCombo(cboBenh, "SELECT MaBenh AS Ma, MaBenh + ' - ' + TenBenh AS Ten FROM Benh ORDER BY MaBenh");
                NapCombo(cboCay, "SELECT MaCay AS Ma, MaCay + ' - ' + TenCay AS Ten FROM CayDuocLieu ORDER BY MaCay");
            }
            catch (Exception ex)
            {
                Ui.Error(CSDL.ThongBaoLoi(ex));
            }
            HienThiTheoBenh();
            HienThiTheoCay();
        }

        /// Nạp ComboBox, giữ lại lựa chọn cũ nếu có
        void NapCombo(ComboBox cb, string sql)
        {
            object cu = cb.SelectedValue;
            dangNap = true;
            cb.DisplayMember = "Ten";
            cb.ValueMember = "Ma";
            cb.DataSource = CSDL.LayDuLieu(sql);
            if (cu != null) cb.SelectedValue = cu;
            if (cb.SelectedIndex < 0 && cb.Items.Count > 0) cb.SelectedIndex = 0;
            dangNap = false;
        }

        private void cboBenh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangNap) HienThiTheoBenh();
        }

        private void cboCay_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangNap) HienThiTheoCay();
        }

        // ======================= THEO BỆNH =======================
        void HienThiTheoBenh()
        {
            if (!(cboBenh.SelectedValue is string ma)) return;
            try
            {
                var b = CSDL.LayDuLieu("SELECT TrieuChung, MoTa FROM Benh WHERE MaBenh = @Ma", ("@Ma", ma));
                lblBenh.Text = b.Rows.Count == 0 ? ""
                    : "Triệu chứng: " + b.Rows[0]["TrieuChung"] + "\nMô tả: " + b.Rows[0]["MoTa"];

                dgvBenh.DataSource = CSDL.LayDuLieu("EXEC sp_TraCuuTheoBenh @MaBenh", ("@MaBenh", ma));
                Ui.AutoFormat(dgvBenh);
                TienIch.DoRongCot(dgvBenh, "Thành phần", 200);
                TienIch.DoRongCot(dgvBenh, "Cách dùng", 200);
                dgvBenh.ClearSelection();
                Ui.Status("Tìm thấy " + dgvBenh.Rows.Count + " bài thuốc cho bệnh " + ma + ".");
            }
            catch (Exception ex)
            {
                Ui.Error(CSDL.ThongBaoLoi(ex));
            }
        }

        // ======================= THEO CÂY =======================
        void Dong(string nhan, object giaTri)
        {
            rtbCay.SelectionFont = Theme.Bold;
            rtbCay.SelectionColor = Theme.Primary;
            rtbCay.AppendText("  " + nhan + ": ");
            rtbCay.SelectionFont = Theme.Body;
            rtbCay.SelectionColor = Theme.Text;
            string s = TienIch.S(giaTri);
            rtbCay.AppendText((s == "" ? "—" : s) + "\n");
        }

        void HienThiTheoCay()
        {
            if (!(cboCay.SelectedValue is string ma)) return;
            try
            {
                var t = CSDL.LayDuLieu("SELECT * FROM vw_CayDuocLieu_ChiTiet WHERE MaCay = @Ma", ("@Ma", ma));
                rtbCay.Clear();
                KhoAnh.HienThi(picCay, t.Rows.Count > 0 ? TienIch.S(t.Rows[0]["HinhAnh"]) : null);
                if (t.Rows.Count > 0)
                {
                    var r = t.Rows[0];
                    Dong("Tên cây", r["TenCay"] + "  (" + r["TenKhoaHoc"] + ")");
                    Dong("Tên gọi khác", r["TenGoiKhac"]);
                    Dong("Nhóm", r["MaNhom"] + " - " + r["TenNhom"]);
                    Dong("Giá mới nhất", r["GiaMoiNhat"] == DBNull.Value ? null
                                         : Convert.ToDecimal(r["GiaMoiNhat"]).ToString("N0") + " đ/kg");
                    Dong("Công dụng", r["MoTa"]);
                    Dong("Thân", r["Than"]);
                    Dong("Lá", r["La"]);
                    Dong("Hoa", r["Hoa"]);
                    Dong("Quả", r["Qua"]);
                    Dong("Rễ", r["Re"]);
                    Dong("Cành", r["Canh"]);
                }
                dgvCay.DataSource = CSDL.LayDuLieu("EXEC sp_TraCuuTheoCay @MaCay", ("@MaCay", ma));
                Ui.AutoFormat(dgvCay);
                dgvCay.ClearSelection();
            }
            catch (Exception ex)
            {
                Ui.Error(CSDL.ThongBaoLoi(ex));
            }
        }
    }
}
