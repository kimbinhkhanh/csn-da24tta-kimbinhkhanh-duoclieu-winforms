using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyDuocLieu
{
    
    public partial class frmMain : Form
    {
        // Mỗi loại form chỉ tạo 1 lần, lần sau mở lại thì dùng lại
        readonly Dictionary<Type, Form> dsForm = new Dictionary<Type, Form>();
        Button nutDangChon;

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            lblServer.Text = "🟢 Server: " + CSDL.Server + "  •  CSDL: " + CSDL.TenCSDL;
            Ui.HienTrangThai = s => lblTrangThai.Text = s;
        }

        private void frmMain_Shown(object sender, EventArgs e)
        {
            MoForm<frmTongQuan>(btnTongQuan);     // mở màn hình Tổng quan khi khởi động
        }

        /// Mở 1 form chức năng nhúng vào vùng nội dung bên phải
        void MoForm<T>(Button nut) where T : Form, new()
        {
            // Đổi màu nút menu đang chọn
            if (nutDangChon != null)
            {
                nutDangChon.BackColor = Theme.Side;
                nutDangChon.ForeColor = Theme.SideText;
                nutDangChon.Font = Theme.Body;
            }
            nutDangChon = nut;
            nut.BackColor = Theme.SideActive;
            nut.ForeColor = Color.White;
            nut.Font = Theme.Bold;

            bool moLanDau = !dsForm.TryGetValue(typeof(T), out Form f);
            if (moLanDau)
            {
                f = new T();
                f.TopLevel = false;                       // cho phép đặt form vào trong Panel
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                dsForm[typeof(T)] = f;
            }

            pnlNoiDung.SuspendLayout();
            pnlNoiDung.Controls.Clear();
            pnlNoiDung.Controls.Add(f);
            pnlNoiDung.ResumeLayout();
            f.Show();                                     // lần đầu: sự kiện Load tự tải dữ liệu
            if (!moLanDau) (f as ICoTheTaiLai)?.TaiLai(); // mở lại: tải lại để thấy dữ liệu mới
        }

        private void pnlTrangThai_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(Theme.Line))
                e.Graphics.DrawLine(pen, 0, 0, pnlTrangThai.Width, 0);
        }

        // ======================= CÁC NÚT MENU =======================
        private void btnTongQuan_Click(object sender, EventArgs e)
        {
            MoForm<frmTongQuan>(btnTongQuan);
        }

        private void btnTraCuu_Click(object sender, EventArgs e)
        {
            MoForm<frmTraCuu>(btnTraCuu);
        }

        private void btnNhomCay_Click(object sender, EventArgs e)
        {
            MoForm<frmNhomCay>(btnNhomCay);
        }

        private void btnCayDuocLieu_Click(object sender, EventArgs e)
        {
            MoForm<frmCayDuocLieu>(btnCayDuocLieu);
        }

        private void btnDacDiemCay_Click(object sender, EventArgs e)
        {
            MoForm<frmDacDiemCay>(btnDacDiemCay);
        }

        private void btnGiaiDoan_Click(object sender, EventArgs e)
        {
            MoForm<frmGiaiDoanPhatTrien>(btnGiaiDoan);
        }

        private void btnGiaThiTruong_Click(object sender, EventArgs e)
        {
            MoForm<frmGiaThiTruong>(btnGiaThiTruong);
        }

        private void btnDiaChiTrong_Click(object sender, EventArgs e)
        {
            MoForm<frmDiaChiTrong>(btnDiaChiTrong);
        }

        private void btnVuTrong_Click(object sender, EventArgs e)
        {
            MoForm<frmVuTrong>(btnVuTrong);
        }

        private void btnBaiThuoc_Click(object sender, EventArgs e)
        {
            MoForm<frmBaiThuoc>(btnBaiThuoc);
        }

        private void btnBoPhanDung_Click(object sender, EventArgs e)
        {
            MoForm<frmBoPhanDung>(btnBoPhanDung);
        }

        private void btnThanhPhan_Click(object sender, EventArgs e)
        {
            MoForm<frmThanhPhan>(btnThanhPhan);
        }

        private void btnBenh_Click(object sender, EventArgs e)
        {
            MoForm<frmBenh>(btnBenh);
        }

        private void btnChuaBenh_Click(object sender, EventArgs e)
        {
            MoForm<frmChuaBenh>(btnChuaBenh);
        }

        private void btnTacDungPhu_Click(object sender, EventArgs e)
        {
            MoForm<frmTacDungPhu>(btnTacDungPhu);
        }

        private void btnGayRa_Click(object sender, EventArgs e)
        {
            MoForm<frmGayRa>(btnGayRa);
        }
    }
}
