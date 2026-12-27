using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QuanLyDuocLieu
{
    /// <summary>Bảng màu và font dùng chung cho toàn ứng dụng</summary>
    public static class Theme
    {
        public static readonly Color Bg         = ColorTranslator.FromHtml("#F3F6F4");
        public static readonly Color Side       = ColorTranslator.FromHtml("#1B4332");
        public static readonly Color SideHover  = ColorTranslator.FromHtml("#24553F");
        public static readonly Color SideActive = ColorTranslator.FromHtml("#2D6A4F");
        public static readonly Color SideText   = ColorTranslator.FromHtml("#CDE8D6");
        public static readonly Color Primary    = ColorTranslator.FromHtml("#2D6A4F");
        public static readonly Color Accent     = ColorTranslator.FromHtml("#40916C");
        public static readonly Color Text       = ColorTranslator.FromHtml("#1F2D27");
        public static readonly Color Muted      = ColorTranslator.FromHtml("#6B7B73");
        public static readonly Color Line       = ColorTranslator.FromHtml("#DCE5E0");
        public static readonly Color HeaderBg   = ColorTranslator.FromHtml("#E8F3EC");
        public static readonly Color Selected   = ColorTranslator.FromHtml("#D8F3DC");
        public static readonly Color AltRow     = ColorTranslator.FromHtml("#F8FBF9");
        public static readonly Color Blue       = ColorTranslator.FromHtml("#3A7BD5");
        public static readonly Color Red        = ColorTranslator.FromHtml("#D64545");
        public static readonly Color Gray       = ColorTranslator.FromHtml("#7A869A");
        public static readonly Color Orange     = ColorTranslator.FromHtml("#E8930C");
        public static readonly Color Purple     = ColorTranslator.FromHtml("#7B5EA7");

        public static readonly Font Body   = new Font("Segoe UI", 10f);
        public static readonly Font Bold   = new Font("Segoe UI Semibold", 10f);
        public static readonly Font Small  = new Font("Segoe UI", 9f);
        public static readonly Font SmallB = new Font("Segoe UI Semibold", 9f);
        public static readonly Font Title  = new Font("Segoe UI Semibold", 18f);
        public static readonly Font H2     = new Font("Segoe UI Semibold", 12f);
        public static readonly Font Big    = new Font("Segoe UI Semibold", 22f);
    }

    /// <summary>Hàm tiện ích tạo giao diện và hộp thoại</summary>
    public static class Ui
    {
        /// Form chính gán hàm này để hiển thị dòng trạng thái
        public static Action<string> HienTrangThai;
        public static void Status(string s) => HienTrangThai?.Invoke(s);

        public static void Info(string s)  => MessageBox.Show(s, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        public static void Warn(string s)  => MessageBox.Show(s, "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        public static void Error(string s) => MessageBox.Show(s, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        public static bool Confirm(string s) =>
            MessageBox.Show(s, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

        public static Color Darken(Color c, double k) =>
            Color.FromArgb(c.A, (int)(c.R * (1 - k)), (int)(c.G * (1 - k)), (int)(c.B * (1 - k)));

        public static Button Btn(string text, Color color, int width = 112)
        {
            var b = new Button
            {
                Text = text, Width = width, Height = 38, BackColor = color, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = Theme.Bold, Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 8, 0), UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Darken(color, 0.12);
            b.FlatAppearance.MouseDownBackColor = Darken(color, 0.22);
            return b;
        }

        public static Panel Spacer(int h) => new Panel { Dock = DockStyle.Top, Height = h, BackColor = Color.Transparent };

        /// Vẽ viền mảnh quanh 1 panel
        public static void Border(Control p)
        {
            p.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.Line))
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            };
        }

        /// Tiêu đề lớn + dòng mô tả ở đầu mỗi form
        public static Panel Header(string title, string sub)
        {
            var p = new Panel { Dock = DockStyle.Top, Height = 66, BackColor = Color.Transparent };
            p.Controls.Add(new Label { Text = title, Font = Theme.Title, ForeColor = Theme.Text, AutoSize = true, Location = new Point(0, 2) });
            p.Controls.Add(new Label { Text = sub, Font = Theme.Body, ForeColor = Theme.Muted, AutoSize = true, Location = new Point(2, 40) });
            return p;
        }

        /// DataGridView đã định dạng sẵn
        public static DataGridView Grid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
                ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
                RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, GridColor = Theme.Line,
                EnableHeadersVisualStyles = false, ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 42
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Theme.HeaderBg;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Primary;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.HeaderBg;
            g.ColumnHeadersDefaultCellStyle.Font = Theme.SmallB;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            g.DefaultCellStyle.Font = Theme.Body;
            g.DefaultCellStyle.ForeColor = Theme.Text;
            g.DefaultCellStyle.SelectionBackColor = Theme.Selected;
            g.DefaultCellStyle.SelectionForeColor = Theme.Text;
            g.DefaultCellStyle.Padding = new Padding(6, 0, 4, 0);
            g.AlternatingRowsDefaultCellStyle.BackColor = Theme.AltRow;
            g.RowTemplate.Height = 34;
            typeof(DataGridView).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.SetValue(g, true);
            return g;
        }

        /// Định dạng chung cho lưới: số có phân cách nghìn, ngày dd/MM/yyyy
        public static void AutoFormat(DataGridView g)
        {
            foreach (DataGridViewColumn c in g.Columns)
            {
                c.MinimumWidth = 70;
                var t = c.ValueType;
                if (t == typeof(decimal) || t == typeof(double) || t == typeof(int) || t == typeof(long))
                {
                    c.DefaultCellStyle.Format = "#,##0.##";
                    c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (t == typeof(DateTime))
                {
                    c.DefaultCellStyle.Format = "dd/MM/yyyy";
                    c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
        }
    }

    
    public static class KhoAnh
    {
        static string thuMuc;

        /// Tìm thư mục Images cạnh file .exe hoặc ở thư mục project (dò ngược lên tối đa 6 cấp)
        public static string ThuMuc
        {
            get
            {
                if (thuMuc != null) return thuMuc;
                var dir = new DirectoryInfo(AppContext.BaseDirectory);
                for (int i = 0; i < 6 && dir != null; i++, dir = dir.Parent)
                {
                    string p = Path.Combine(dir.FullName, "Images");
                    if (Directory.Exists(p) && Directory.GetFiles(p, "*.jp*g").Length + Directory.GetFiles(p, "*.png").Length > 0)
                        return thuMuc = p;
                }
                thuMuc = Path.Combine(AppContext.BaseDirectory, "Images");
                Directory.CreateDirectory(thuMuc);
                return thuMuc;
            }
        }

        /// Đọc ảnh vào bộ nhớ (không khóa file)
        public static Image Doc(string tenFile)
        {
            if (string.IsNullOrWhiteSpace(tenFile)) return null;
            string path = Path.Combine(ThuMuc, tenFile.Trim());
            if (!File.Exists(path)) return null;
            try { return Image.FromStream(new MemoryStream(File.ReadAllBytes(path))); }
            catch { return null; }
        }

        /// Chép ảnh người dùng chọn vào thư mục Images, trả về tên file
        public static string Nhap(string duongDanNguon, string ma)
        {
            string tenFile = Path.GetFileName(duongDanNguon);
            string thuMucNguon = Path.GetDirectoryName(Path.GetFullPath(duongDanNguon));
            if (string.Equals(thuMucNguon, ThuMuc, StringComparison.OrdinalIgnoreCase))
                return tenFile;                                   // ảnh đã nằm sẵn trong Images
            if (!string.IsNullOrEmpty(ma))
                tenFile = "Images" + ma + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + Path.GetExtension(duongDanNguon).ToLower();
            File.Copy(duongDanNguon, Path.Combine(ThuMuc, tenFile), true);
            return tenFile;
        }

        public static void HienThi(PictureBox pb, string tenFile)
        {
            var cu = pb.Image;
            pb.Image = Doc(tenFile);
            cu?.Dispose();
        }
    }

    /// Form có thể tải lại dữ liệu khi được mở lại từ menu
    public interface ICoTheTaiLai
    {
        void TaiLai();
    }
}
