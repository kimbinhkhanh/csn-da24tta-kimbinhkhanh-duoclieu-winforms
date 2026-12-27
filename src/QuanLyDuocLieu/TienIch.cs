using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QuanLyDuocLieu
{
   
    /// Các hàm dùng chung cho mọi form quản lý:
    /// định dạng lưới, tìm kiếm, sinh mã, đọc/ghi giá trị ô nhập, lưu CSDL.
   
    public static class TienIch
    {
        // ================= LƯỚI DỮ LIỆU =================

        /// Tô màu, font, chiều cao dòng cho DataGridView
        public static void DinhDangLuoi(DataGridView g)
        {
            g.EnableHeadersVisualStyles = false;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Theme.Line;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 42;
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
        }

        /// Đặt tiêu đề cột: TieuDeCot(dgv, "MaCay", "Mã cây", "TenCay", "Tên cây", ...)
        public static void TieuDeCot(DataGridView g, params string[] cap)
        {
            Ui.AutoFormat(g);
            for (int i = 0; i + 1 < cap.Length; i += 2)
                if (g.Columns.Contains(cap[i])) g.Columns[cap[i]].HeaderText = cap[i + 1];
        }

        /// Định dạng cột tiền: 1.500.000
        public static void CotTien(DataGridView g, params string[] cot)
        {
            foreach (var c in cot)
                if (g.Columns.Contains(c)) g.Columns[c].DefaultCellStyle.Format = "N0";
        }

        /// Độ rộng tương đối của cột (mặc định 100)
        public static void DoRongCot(DataGridView g, string cot, float doRong)
        {
            if (g.Columns.Contains(cot)) g.Columns[cot].FillWeight = doRong;
        }

        /// Lọc DataTable theo từ khóa trên mọi cột
        public static void Loc(DataTable dt, string tuKhoa)
        {
            if (dt == null) return;
            string q = (tuKhoa ?? "").Trim();
            if (q == "") { dt.DefaultView.RowFilter = ""; return; }
            var sb = new StringBuilder();
            foreach (char ch in q)
            {
                if (ch == '[' || ch == ']' || ch == '*' || ch == '%') sb.Append('[').Append(ch).Append(']');
                else if (ch == '\'') sb.Append("''");
                else sb.Append(ch);
            }
            string k = sb.ToString();
            dt.DefaultView.RowFilter = string.Join(" OR ",
                dt.Columns.Cast<DataColumn>().Select(c => "CONVERT([" + c.ColumnName + "], 'System.String') LIKE '%" + k + "%'"));
        }

        /// Chọn lại dòng sau khi thêm/sửa: ChonDong(dgv, "MaCay", "CD016")  hoặc nhiều cột khóa
        public static void ChonDong(DataGridView g, params string[] cotVaGiaTri)
        {
            foreach (DataGridViewRow r in g.Rows)
            {
                bool khop = true;
                for (int i = 0; i + 1 < cotVaGiaTri.Length; i += 2)
                    if (S(r.Cells[cotVaGiaTri[i]].Value) != cotVaGiaTri[i + 1]) { khop = false; break; }
                if (!khop) continue;
                g.CurrentCell = r.Cells[0];
                r.Selected = true;
                if (!r.Displayed) g.FirstDisplayedScrollingRowIndex = r.Index;
                return;
            }
        }

        // ================= COMBOBOX =================

        /// Nạp ComboBox từ câu SELECT có 2 cột: Ma (giá trị) và Ten (hiển thị)
        public static void NapCombo(ComboBox cb, string sql)
        {
            cb.DisplayMember = "Ten";
            cb.ValueMember = "Ma";
            cb.DataSource = CSDL.LayDuLieu(sql);
            cb.SelectedIndex = -1;
        }

        /// Chọn giá trị cho ComboBox (dùng được cho cả ComboBox nạp từ CSDL và ComboBox danh sách cố định)
        public static void DatCombo(ComboBox cb, object v)
        {
            if (v == null || v == DBNull.Value) { cb.SelectedIndex = -1; return; }
            if (cb.DataSource != null) cb.SelectedValue = v.ToString();
            else cb.SelectedItem = v.ToString();
            if (cb.SelectedItem == null) cb.SelectedIndex = -1;
        }

        // ================= ĐỌC / GHI GIÁ TRỊ =================

        /// Lấy giá trị control để truyền vào SQL (rỗng -> NULL)
        public static object GT(Control c)
        {
            switch (c)
            {
                case NumericUpDown n:
                    return n.Value;
                case DateTimePicker d:
                    return d.ShowCheckBox && !d.Checked ? DBNull.Value : (object)d.Value.Date;
                case ComboBox cb when cb.DropDownStyle == ComboBoxStyle.DropDownList:
                    if (cb.DataSource != null) return cb.SelectedValue ?? DBNull.Value;
                    return cb.SelectedItem ?? DBNull.Value;
                default:
                    string s = c.Text.Trim();
                    return s == "" ? DBNull.Value : (object)s;
            }
        }

        /// Đổi giá trị ô lưới sang chuỗi (NULL -> "")
        public static string S(object v) => v == null || v == DBNull.Value ? "" : v.ToString();

        public static void DatSo(NumericUpDown n, object v) =>
            n.Value = v == null || v == DBNull.Value ? n.Minimum : Math.Max(n.Minimum, Math.Min(n.Maximum, Convert.ToDecimal(v)));

        public static void DatNgay(DateTimePicker d, object v)
        {
            bool rong = v == null || v == DBNull.Value;
            d.Value = rong ? DateTime.Today : Convert.ToDateTime(v);
            if (d.ShowCheckBox) d.Checked = !rong;
        }

        // ================= KIỂM TRA & LƯU =================

        /// Kiểm tra ô bắt buộc nhập
        public static bool BatBuoc(Control c, string tenO)
        {
            if (GT(c) != DBNull.Value) return true;
            Ui.Warn("Vui lòng nhập / chọn \"" + tenO + "\".");
            c.Focus();
            return false;
        }

        /// Sinh mã kế tiếp, ví dụ CD015 -> CD016
        public static string MaTiepTheo(string bang, string cot, string tienTo, int doDai)
        {
            var max = CSDL.LayGiaTri("SELECT MAX(" + cot + ") FROM " + bang + " WHERE " + cot + " LIKE @p", ("@p", tienTo + "%")) as string;
            int so = 0;
            if (max != null)
            {
                string phanSo = max.Substring(tienTo.Length);
                doDai = Math.Max(doDai, phanSo.Length);
                int.TryParse(phanSo, out so);
            }
            return tienTo + (so + 1).ToString().PadLeft(doDai, '0');
        }

        /// Chạy INSERT / UPDATE / DELETE, tự báo lỗi bằng tiếng Việt
        public static bool Luu(string sql, string thongBao, params (string, object)[] thamSo)
        {
            try
            {
                CSDL.ThucThi(sql, thamSo);
                Ui.Status("✔ " + thongBao);
                return true;
            }
            catch (Exception ex)
            {
                Ui.Error(CSDL.ThongBaoLoi(ex));
                return false;
            }
        }

        public static bool HoiXoa(string noiDung) =>
            Ui.Confirm("Bạn có chắc muốn xóa " + noiDung + "?\n\nLưu ý: các dữ liệu phụ thuộc (nếu có) cũng sẽ bị xóa theo.");

        public const string NhacLamMoi =
            "Bạn đang chọn một bản ghi có sẵn.\nNhấn \"Làm mới\" (hoặc Esc) để nhập bản ghi mới rồi bấm \"Thêm\".";
    }
}
