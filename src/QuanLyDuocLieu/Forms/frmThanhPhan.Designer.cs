namespace QuanLyDuocLieu
{
    partial class frmThanhPhan
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlLuoi = new System.Windows.Forms.Panel();
            this.dgvThanhPhan = new System.Windows.Forms.DataGridView();
            this.pnlKhoang2 = new System.Windows.Forms.Panel();
            this.pnlNut = new System.Windows.Forms.Panel();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblSoDong = new System.Windows.Forms.Label();
            this.pnlKhoang1 = new System.Windows.Forms.Panel();
            this.pnlNhap = new System.Windows.Forms.Panel();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.lblCheDo = new System.Windows.Forms.Label();
            this.lblPhimTat = new System.Windows.Forms.Label();
            this.lblBaiThuoc = new System.Windows.Forms.Label();
            this.cboBaiThuoc = new System.Windows.Forms.ComboBox();
            this.lblCay = new System.Windows.Forms.Label();
            this.cboCay = new System.Windows.Forms.ComboBox();
            this.lblBoPhan = new System.Windows.Forms.Label();
            this.cboBoPhan = new System.Windows.Forms.ComboBox();
            this.lblKhoiLuong = new System.Windows.Forms.Label();
            this.numKhoiLuong = new System.Windows.Forms.NumericUpDown();
            this.lblCachBaoChe = new System.Windows.Forms.Label();
            this.txtCachBaoChe = new System.Windows.Forms.TextBox();
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.lblTenForm = new System.Windows.Forms.Label();
            this.lblGioiThieu = new System.Windows.Forms.Label();
            this.pnlLuoi.SuspendLayout();
            this.pnlKhoang2.SuspendLayout();
            this.pnlNut.SuspendLayout();
            this.pnlKhoang1.SuspendLayout();
            this.pnlNhap.SuspendLayout();
            this.pnlTieuDe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThanhPhan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKhoiLuong)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlLuoi
            // 
            this.pnlLuoi.Controls.Add(this.dgvThanhPhan);
            this.pnlLuoi.BackColor = System.Drawing.Color.White;
            this.pnlLuoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLuoi.Location = new System.Drawing.Point(24, 300);
            this.pnlLuoi.Name = "pnlLuoi";
            this.pnlLuoi.Padding = new System.Windows.Forms.Padding(1, 1, 1, 1);
            this.pnlLuoi.Size = new System.Drawing.Size(1132, 424);
            this.pnlLuoi.TabIndex = 0;
            // 
            // dgvThanhPhan
            // 
            this.dgvThanhPhan.AllowUserToAddRows = false;
            this.dgvThanhPhan.AllowUserToDeleteRows = false;
            this.dgvThanhPhan.AllowUserToResizeRows = false;
            this.dgvThanhPhan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvThanhPhan.BackgroundColor = System.Drawing.Color.White;
            this.dgvThanhPhan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvThanhPhan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvThanhPhan.Location = new System.Drawing.Point(1, 1);
            this.dgvThanhPhan.MultiSelect = false;
            this.dgvThanhPhan.Name = "dgvThanhPhan";
            this.dgvThanhPhan.ReadOnly = true;
            this.dgvThanhPhan.RowHeadersVisible = false;
            this.dgvThanhPhan.RowHeadersWidth = 51;
            this.dgvThanhPhan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvThanhPhan.Size = new System.Drawing.Size(600, 300);
            this.dgvThanhPhan.TabIndex = 1;
            this.dgvThanhPhan.SelectionChanged += new System.EventHandler(this.dgvThanhPhan_SelectionChanged);
            // 
            // pnlKhoang2
            // 
            this.pnlKhoang2.BackColor = System.Drawing.Color.Transparent;
            this.pnlKhoang2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKhoang2.Name = "pnlKhoang2";
            this.pnlKhoang2.Size = new System.Drawing.Size(1132, 10);
            this.pnlKhoang2.TabIndex = 2;
            // 
            // pnlNut
            // 
            this.pnlNut.Controls.Add(this.btnThem);
            this.pnlNut.Controls.Add(this.btnSua);
            this.pnlNut.Controls.Add(this.btnXoa);
            this.pnlNut.Controls.Add(this.btnLamMoi);
            this.pnlNut.Controls.Add(this.txtTimKiem);
            this.pnlNut.Controls.Add(this.lblSoDong);
            this.pnlNut.BackColor = System.Drawing.Color.FromArgb(243, 246, 244);
            this.pnlNut.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlNut.Location = new System.Drawing.Point(24, 240);
            this.pnlNut.Name = "pnlNut";
            this.pnlNut.Size = new System.Drawing.Size(1132, 50);
            this.pnlNut.TabIndex = 3;
            // 
            // btnThem
            // 
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(49, 113, 84);
            this.btnThem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(56, 127, 95);
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(64, 145, 108);
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(0, 6);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(110, 38);
            this.btnThem.TabIndex = 4;
            this.btnThem.Text = "＋  Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.FlatAppearance.BorderSize = 0;
            this.btnSua.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(45, 95, 166);
            this.btnSua.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 108, 187);
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(58, 123, 213);
            this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(118, 6);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(110, 38);
            this.btnSua.TabIndex = 5;
            this.btnSua.Text = "✎  Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.FlatAppearance.BorderSize = 0;
            this.btnXoa.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(166, 53, 53);
            this.btnXoa.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(188, 60, 60);
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(214, 69, 69);
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Location = new System.Drawing.Point(236, 6);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(110, 38);
            this.btnXoa.TabIndex = 6;
            this.btnXoa.Text = "🗑  Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.FlatAppearance.BorderSize = 0;
            this.btnLamMoi.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(95, 104, 120);
            this.btnLamMoi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(107, 117, 135);
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(122, 134, 154);
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(354, 6);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(124, 38);
            this.btnLamMoi.TabIndex = 7;
            this.btnLamMoi.Text = "↺  Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtTimKiem.Location = new System.Drawing.Point(682, 9);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.PlaceholderText = "🔍  Tìm kiếm...";
            this.txtTimKiem.Size = new System.Drawing.Size(290, 32);
            this.txtTimKiem.TabIndex = 8;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            // 
            // lblSoDong
            // 
            this.lblSoDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSoDong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSoDong.ForeColor = System.Drawing.Color.FromArgb(107, 123, 115);
            this.lblSoDong.Location = new System.Drawing.Point(978, 12);
            this.lblSoDong.Name = "lblSoDong";
            this.lblSoDong.Size = new System.Drawing.Size(154, 26);
            this.lblSoDong.TabIndex = 9;
            this.lblSoDong.Text = "0 bản ghi";
            this.lblSoDong.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlKhoang1
            // 
            this.pnlKhoang1.BackColor = System.Drawing.Color.Transparent;
            this.pnlKhoang1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKhoang1.Name = "pnlKhoang1";
            this.pnlKhoang1.Size = new System.Drawing.Size(1132, 12);
            this.pnlKhoang1.TabIndex = 10;
            // 
            // pnlNhap
            // 
            this.pnlNhap.Controls.Add(this.lblThongTin);
            this.pnlNhap.Controls.Add(this.lblCheDo);
            this.pnlNhap.Controls.Add(this.lblPhimTat);
            this.pnlNhap.Controls.Add(this.lblBaiThuoc);
            this.pnlNhap.Controls.Add(this.cboBaiThuoc);
            this.pnlNhap.Controls.Add(this.lblCay);
            this.pnlNhap.Controls.Add(this.cboCay);
            this.pnlNhap.Controls.Add(this.lblBoPhan);
            this.pnlNhap.Controls.Add(this.cboBoPhan);
            this.pnlNhap.Controls.Add(this.lblKhoiLuong);
            this.pnlNhap.Controls.Add(this.numKhoiLuong);
            this.pnlNhap.Controls.Add(this.lblCachBaoChe);
            this.pnlNhap.Controls.Add(this.txtCachBaoChe);
            this.pnlNhap.BackColor = System.Drawing.Color.White;
            this.pnlNhap.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlNhap.Location = new System.Drawing.Point(24, 86);
            this.pnlNhap.Name = "pnlNhap";
            this.pnlNhap.Size = new System.Drawing.Size(1132, 174);
            this.pnlNhap.TabIndex = 11;
            // 
            // lblThongTin
            // 
            this.lblThongTin.AutoSize = true;
            this.lblThongTin.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblThongTin.ForeColor = System.Drawing.Color.FromArgb(45, 106, 79);
            this.lblThongTin.Location = new System.Drawing.Point(16, 10);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.TabIndex = 12;
            this.lblThongTin.Text = "THÔNG TIN CHI TIẾT";
            // 
            // lblCheDo
            // 
            this.lblCheDo.AutoSize = true;
            this.lblCheDo.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblCheDo.ForeColor = System.Drawing.Color.FromArgb(64, 145, 108);
            this.lblCheDo.Location = new System.Drawing.Point(190, 10);
            this.lblCheDo.Name = "lblCheDo";
            this.lblCheDo.TabIndex = 13;
            this.lblCheDo.Text = "＋ Đang nhập bản ghi mới";
            // 
            // lblPhimTat
            // 
            this.lblPhimTat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPhimTat.AutoSize = true;
            this.lblPhimTat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhimTat.ForeColor = System.Drawing.Color.FromArgb(107, 123, 115);
            this.lblPhimTat.Location = new System.Drawing.Point(690, 10);
            this.lblPhimTat.Name = "lblPhimTat";
            this.lblPhimTat.TabIndex = 14;
            this.lblPhimTat.Text = "Ctrl+S: Lưu   •   Ctrl+F: Tìm   •   Esc: Nhập mới   •   F5: Tải lại";
            // 
            // lblBaiThuoc
            // 
            this.lblBaiThuoc.AutoSize = true;
            this.lblBaiThuoc.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblBaiThuoc.ForeColor = System.Drawing.Color.FromArgb(45, 106, 79);
            this.lblBaiThuoc.Location = new System.Drawing.Point(16, 40);
            this.lblBaiThuoc.Name = "lblBaiThuoc";
            this.lblBaiThuoc.TabIndex = 15;
            this.lblBaiThuoc.Text = "Bài thuốc *";
            // 
            // cboBaiThuoc
            // 
            this.cboBaiThuoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBaiThuoc.FormattingEnabled = true;
            this.cboBaiThuoc.Location = new System.Drawing.Point(16, 62);
            this.cboBaiThuoc.Name = "cboBaiThuoc";
            this.cboBaiThuoc.Size = new System.Drawing.Size(540, 31);
            this.cboBaiThuoc.TabIndex = 16;
            // 
            // lblCay
            // 
            this.lblCay.AutoSize = true;
            this.lblCay.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblCay.ForeColor = System.Drawing.Color.FromArgb(45, 106, 79);
            this.lblCay.Location = new System.Drawing.Point(576, 40);
            this.lblCay.Name = "lblCay";
            this.lblCay.TabIndex = 17;
            this.lblCay.Text = "Cây dược liệu *";
            // 
            // cboCay
            // 
            this.cboCay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCay.FormattingEnabled = true;
            this.cboCay.Location = new System.Drawing.Point(576, 62);
            this.cboCay.Name = "cboCay";
            this.cboCay.Size = new System.Drawing.Size(260, 31);
            this.cboCay.TabIndex = 18;
            // 
            // lblBoPhan
            // 
            this.lblBoPhan.AutoSize = true;
            this.lblBoPhan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblBoPhan.ForeColor = System.Drawing.Color.FromArgb(45, 106, 79);
            this.lblBoPhan.Location = new System.Drawing.Point(856, 40);
            this.lblBoPhan.Name = "lblBoPhan";
            this.lblBoPhan.TabIndex = 19;
            this.lblBoPhan.Text = "Bộ phận dùng *";
            // 
            // cboBoPhan
            // 
            this.cboBoPhan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBoPhan.FormattingEnabled = true;
            this.cboBoPhan.Location = new System.Drawing.Point(856, 62);
            this.cboBoPhan.Name = "cboBoPhan";
            this.cboBoPhan.Size = new System.Drawing.Size(260, 31);
            this.cboBoPhan.TabIndex = 20;
            // 
            // lblKhoiLuong
            // 
            this.lblKhoiLuong.AutoSize = true;
            this.lblKhoiLuong.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblKhoiLuong.ForeColor = System.Drawing.Color.FromArgb(107, 123, 115);
            this.lblKhoiLuong.Location = new System.Drawing.Point(16, 104);
            this.lblKhoiLuong.Name = "lblKhoiLuong";
            this.lblKhoiLuong.TabIndex = 21;
            this.lblKhoiLuong.Text = "Khối lượng (g)";
            // 
            // numKhoiLuong
            // 
            this.numKhoiLuong.DecimalPlaces = 2;
            this.numKhoiLuong.Location = new System.Drawing.Point(16, 126);
            this.numKhoiLuong.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.numKhoiLuong.Name = "numKhoiLuong";
            this.numKhoiLuong.Size = new System.Drawing.Size(260, 30);
            this.numKhoiLuong.TabIndex = 22;
            this.numKhoiLuong.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numKhoiLuong.ThousandsSeparator = true;
            // 
            // lblCachBaoChe
            // 
            this.lblCachBaoChe.AutoSize = true;
            this.lblCachBaoChe.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblCachBaoChe.ForeColor = System.Drawing.Color.FromArgb(107, 123, 115);
            this.lblCachBaoChe.Location = new System.Drawing.Point(296, 104);
            this.lblCachBaoChe.Name = "lblCachBaoChe";
            this.lblCachBaoChe.TabIndex = 23;
            this.lblCachBaoChe.Text = "Cách bào chế";
            // 
            // txtCachBaoChe
            // 
            this.txtCachBaoChe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCachBaoChe.Location = new System.Drawing.Point(296, 126);
            this.txtCachBaoChe.Name = "txtCachBaoChe";
            this.txtCachBaoChe.Size = new System.Drawing.Size(820, 30);
            this.txtCachBaoChe.TabIndex = 24;
            // 
            // pnlTieuDe
            // 
            this.pnlTieuDe.Controls.Add(this.lblTenForm);
            this.pnlTieuDe.Controls.Add(this.lblGioiThieu);
            this.pnlTieuDe.BackColor = System.Drawing.Color.Transparent;
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Location = new System.Drawing.Point(24, 16);
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(1132, 70);
            this.pnlTieuDe.TabIndex = 25;
            // 
            // lblTenForm
            // 
            this.lblTenForm.AutoSize = true;
            this.lblTenForm.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblTenForm.ForeColor = System.Drawing.Color.FromArgb(31, 45, 39);
            this.lblTenForm.Location = new System.Drawing.Point(0, 2);
            this.lblTenForm.Name = "lblTenForm";
            this.lblTenForm.TabIndex = 26;
            this.lblTenForm.Text = "⚗  Thành phần bài thuốc";
            // 
            // lblGioiThieu
            // 
            this.lblGioiThieu.AutoSize = true;
            this.lblGioiThieu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGioiThieu.ForeColor = System.Drawing.Color.FromArgb(107, 123, 115);
            this.lblGioiThieu.Location = new System.Drawing.Point(2, 42);
            this.lblGioiThieu.Name = "lblGioiThieu";
            this.lblGioiThieu.TabIndex = 27;
            this.lblGioiThieu.Text = "Bài thuốc gồm những cây nào, dùng bộ phận gì, khối lượng và cách bào chế";
            // 
            // frmThanhPhan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 246, 244);
            this.ClientSize = new System.Drawing.Size(1180, 760);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "frmThanhPhan";
            this.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thành phần bài thuốc";
            this.Controls.Add(this.pnlLuoi);
            this.Controls.Add(this.pnlKhoang2);
            this.Controls.Add(this.pnlNut);
            this.Controls.Add(this.pnlKhoang1);
            this.Controls.Add(this.pnlNhap);
            this.Controls.Add(this.pnlTieuDe);
            this.Load += new System.EventHandler(this.frmThanhPhan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numKhoiLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThanhPhan)).EndInit();
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlTieuDe.PerformLayout();
            this.pnlNhap.ResumeLayout(false);
            this.pnlNhap.PerformLayout();
            this.pnlKhoang1.ResumeLayout(false);
            this.pnlKhoang1.PerformLayout();
            this.pnlNut.ResumeLayout(false);
            this.pnlNut.PerformLayout();
            this.pnlKhoang2.ResumeLayout(false);
            this.pnlKhoang2.PerformLayout();
            this.pnlLuoi.ResumeLayout(false);
            this.pnlLuoi.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlLuoi;
        private System.Windows.Forms.DataGridView dgvThanhPhan;
        private System.Windows.Forms.Panel pnlKhoang2;
        private System.Windows.Forms.Panel pnlNut;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblSoDong;
        private System.Windows.Forms.Panel pnlKhoang1;
        private System.Windows.Forms.Panel pnlNhap;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Label lblCheDo;
        private System.Windows.Forms.Label lblPhimTat;
        private System.Windows.Forms.Label lblBaiThuoc;
        private System.Windows.Forms.ComboBox cboBaiThuoc;
        private System.Windows.Forms.Label lblCay;
        private System.Windows.Forms.ComboBox cboCay;
        private System.Windows.Forms.Label lblBoPhan;
        private System.Windows.Forms.ComboBox cboBoPhan;
        private System.Windows.Forms.Label lblKhoiLuong;
        private System.Windows.Forms.NumericUpDown numKhoiLuong;
        private System.Windows.Forms.Label lblCachBaoChe;
        private System.Windows.Forms.TextBox txtCachBaoChe;
        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTenForm;
        private System.Windows.Forms.Label lblGioiThieu;
    }
}
