namespace QuanLyDuocLieu
{
    partial class frmVuTrong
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
            this.dgvVuTrong = new System.Windows.Forms.DataGridView();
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
            this.lblMaVuTrong = new System.Windows.Forms.Label();
            this.txtMaVuTrong = new System.Windows.Forms.TextBox();
            this.lblCay = new System.Windows.Forms.Label();
            this.cboCay = new System.Windows.Forms.ComboBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.cboDiaChi = new System.Windows.Forms.ComboBox();
            this.lblNgayTrong = new System.Windows.Forms.Label();
            this.dtpNgayTrong = new System.Windows.Forms.DateTimePicker();
            this.lblNgayThuHoach = new System.Windows.Forms.Label();
            this.dtpNgayThuHoach = new System.Windows.Forms.DateTimePicker();
            this.lblQuyMo = new System.Windows.Forms.Label();
            this.cboQuyMo = new System.Windows.Forms.ComboBox();
            this.lblDienTich = new System.Windows.Forms.Label();
            this.numDienTich = new System.Windows.Forms.NumericUpDown();
            this.lblChiPhi = new System.Windows.Forms.Label();
            this.numChiPhi = new System.Windows.Forms.NumericUpDown();
            this.lblDoanhThu = new System.Windows.Forms.Label();
            this.numDoanhThu = new System.Windows.Forms.NumericUpDown();
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.lblTenForm = new System.Windows.Forms.Label();
            this.lblGioiThieu = new System.Windows.Forms.Label();
            this.pnlLuoi.SuspendLayout();
            this.pnlKhoang2.SuspendLayout();
            this.pnlNut.SuspendLayout();
            this.pnlKhoang1.SuspendLayout();
            this.pnlNhap.SuspendLayout();
            this.pnlTieuDe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVuTrong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDienTich)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numChiPhi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDoanhThu)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlLuoi
            // 
            this.pnlLuoi.Controls.Add(this.dgvVuTrong);
            this.pnlLuoi.BackColor = System.Drawing.Color.White;
            this.pnlLuoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLuoi.Location = new System.Drawing.Point(24, 300);
            this.pnlLuoi.Name = "pnlLuoi";
            this.pnlLuoi.Padding = new System.Windows.Forms.Padding(1, 1, 1, 1);
            this.pnlLuoi.Size = new System.Drawing.Size(1132, 424);
            this.pnlLuoi.TabIndex = 0;
            // 
            // dgvVuTrong
            // 
            this.dgvVuTrong.AllowUserToAddRows = false;
            this.dgvVuTrong.AllowUserToDeleteRows = false;
            this.dgvVuTrong.AllowUserToResizeRows = false;
            this.dgvVuTrong.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVuTrong.BackgroundColor = System.Drawing.Color.White;
            this.dgvVuTrong.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvVuTrong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvVuTrong.Location = new System.Drawing.Point(1, 1);
            this.dgvVuTrong.MultiSelect = false;
            this.dgvVuTrong.Name = "dgvVuTrong";
            this.dgvVuTrong.ReadOnly = true;
            this.dgvVuTrong.RowHeadersVisible = false;
            this.dgvVuTrong.RowHeadersWidth = 51;
            this.dgvVuTrong.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVuTrong.Size = new System.Drawing.Size(600, 300);
            this.dgvVuTrong.TabIndex = 1;
            this.dgvVuTrong.SelectionChanged += new System.EventHandler(this.dgvVuTrong_SelectionChanged);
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
            this.pnlNhap.Controls.Add(this.lblMaVuTrong);
            this.pnlNhap.Controls.Add(this.txtMaVuTrong);
            this.pnlNhap.Controls.Add(this.lblCay);
            this.pnlNhap.Controls.Add(this.cboCay);
            this.pnlNhap.Controls.Add(this.lblDiaChi);
            this.pnlNhap.Controls.Add(this.cboDiaChi);
            this.pnlNhap.Controls.Add(this.lblNgayTrong);
            this.pnlNhap.Controls.Add(this.dtpNgayTrong);
            this.pnlNhap.Controls.Add(this.lblNgayThuHoach);
            this.pnlNhap.Controls.Add(this.dtpNgayThuHoach);
            this.pnlNhap.Controls.Add(this.lblQuyMo);
            this.pnlNhap.Controls.Add(this.cboQuyMo);
            this.pnlNhap.Controls.Add(this.lblDienTich);
            this.pnlNhap.Controls.Add(this.numDienTich);
            this.pnlNhap.Controls.Add(this.lblChiPhi);
            this.pnlNhap.Controls.Add(this.numChiPhi);
            this.pnlNhap.Controls.Add(this.lblDoanhThu);
            this.pnlNhap.Controls.Add(this.numDoanhThu);
            this.pnlNhap.BackColor = System.Drawing.Color.White;
            this.pnlNhap.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlNhap.Location = new System.Drawing.Point(24, 86);
            this.pnlNhap.Name = "pnlNhap";
            this.pnlNhap.Size = new System.Drawing.Size(1132, 238);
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
            // lblMaVuTrong
            // 
            this.lblMaVuTrong.AutoSize = true;
            this.lblMaVuTrong.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblMaVuTrong.ForeColor = System.Drawing.Color.FromArgb(45, 106, 79);
            this.lblMaVuTrong.Location = new System.Drawing.Point(16, 40);
            this.lblMaVuTrong.Name = "lblMaVuTrong";
            this.lblMaVuTrong.TabIndex = 15;
            this.lblMaVuTrong.Text = "Mã vụ trồng *";
            // 
            // txtMaVuTrong
            // 
            this.txtMaVuTrong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaVuTrong.Location = new System.Drawing.Point(16, 62);
            this.txtMaVuTrong.Name = "txtMaVuTrong";
            this.txtMaVuTrong.Size = new System.Drawing.Size(260, 30);
            this.txtMaVuTrong.TabIndex = 16;
            // 
            // lblCay
            // 
            this.lblCay.AutoSize = true;
            this.lblCay.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblCay.ForeColor = System.Drawing.Color.FromArgb(45, 106, 79);
            this.lblCay.Location = new System.Drawing.Point(296, 40);
            this.lblCay.Name = "lblCay";
            this.lblCay.TabIndex = 17;
            this.lblCay.Text = "Cây dược liệu *";
            // 
            // cboCay
            // 
            this.cboCay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCay.FormattingEnabled = true;
            this.cboCay.Location = new System.Drawing.Point(296, 62);
            this.cboCay.Name = "cboCay";
            this.cboCay.Size = new System.Drawing.Size(260, 31);
            this.cboCay.TabIndex = 18;
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblDiaChi.ForeColor = System.Drawing.Color.FromArgb(45, 106, 79);
            this.lblDiaChi.Location = new System.Drawing.Point(576, 40);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.TabIndex = 19;
            this.lblDiaChi.Text = "Địa chỉ trồng *";
            // 
            // cboDiaChi
            // 
            this.cboDiaChi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDiaChi.FormattingEnabled = true;
            this.cboDiaChi.Location = new System.Drawing.Point(576, 62);
            this.cboDiaChi.Name = "cboDiaChi";
            this.cboDiaChi.Size = new System.Drawing.Size(540, 31);
            this.cboDiaChi.TabIndex = 20;
            // 
            // lblNgayTrong
            // 
            this.lblNgayTrong.AutoSize = true;
            this.lblNgayTrong.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNgayTrong.ForeColor = System.Drawing.Color.FromArgb(107, 123, 115);
            this.lblNgayTrong.Location = new System.Drawing.Point(16, 104);
            this.lblNgayTrong.Name = "lblNgayTrong";
            this.lblNgayTrong.TabIndex = 21;
            this.lblNgayTrong.Text = "Ngày trồng";
            // 
            // dtpNgayTrong
            // 
            this.dtpNgayTrong.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayTrong.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayTrong.Location = new System.Drawing.Point(16, 126);
            this.dtpNgayTrong.Name = "dtpNgayTrong";
            this.dtpNgayTrong.Size = new System.Drawing.Size(260, 30);
            this.dtpNgayTrong.TabIndex = 22;
            // 
            // lblNgayThuHoach
            // 
            this.lblNgayThuHoach.AutoSize = true;
            this.lblNgayThuHoach.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNgayThuHoach.ForeColor = System.Drawing.Color.FromArgb(107, 123, 115);
            this.lblNgayThuHoach.Location = new System.Drawing.Point(296, 104);
            this.lblNgayThuHoach.Name = "lblNgayThuHoach";
            this.lblNgayThuHoach.TabIndex = 23;
            this.lblNgayThuHoach.Text = "Ngày thu hoạch (bỏ tick nếu chưa)";
            // 
            // dtpNgayThuHoach
            // 
            this.dtpNgayThuHoach.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayThuHoach.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayThuHoach.Location = new System.Drawing.Point(296, 126);
            this.dtpNgayThuHoach.Name = "dtpNgayThuHoach";
            this.dtpNgayThuHoach.ShowCheckBox = true;
            this.dtpNgayThuHoach.Size = new System.Drawing.Size(260, 30);
            this.dtpNgayThuHoach.TabIndex = 24;
            // 
            // lblQuyMo
            // 
            this.lblQuyMo.AutoSize = true;
            this.lblQuyMo.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblQuyMo.ForeColor = System.Drawing.Color.FromArgb(107, 123, 115);
            this.lblQuyMo.Location = new System.Drawing.Point(576, 104);
            this.lblQuyMo.Name = "lblQuyMo";
            this.lblQuyMo.TabIndex = 25;
            this.lblQuyMo.Text = "Quy mô";
            // 
            // cboQuyMo
            // 
            this.cboQuyMo.Items.AddRange(new object[] {
            "Hộ gia đình",
            "Hợp tác xã",
            "Trang trại",
            "Doanh nghiệp"});
            this.cboQuyMo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cboQuyMo.FormattingEnabled = true;
            this.cboQuyMo.Location = new System.Drawing.Point(576, 126);
            this.cboQuyMo.Name = "cboQuyMo";
            this.cboQuyMo.Size = new System.Drawing.Size(260, 31);
            this.cboQuyMo.TabIndex = 26;
            // 
            // lblDienTich
            // 
            this.lblDienTich.AutoSize = true;
            this.lblDienTich.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblDienTich.ForeColor = System.Drawing.Color.FromArgb(107, 123, 115);
            this.lblDienTich.Location = new System.Drawing.Point(856, 104);
            this.lblDienTich.Name = "lblDienTich";
            this.lblDienTich.TabIndex = 27;
            this.lblDienTich.Text = "Diện tích (m²)";
            // 
            // numDienTich
            // 
            this.numDienTich.DecimalPlaces = 2;
            this.numDienTich.Location = new System.Drawing.Point(856, 126);
            this.numDienTich.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.numDienTich.Name = "numDienTich";
            this.numDienTich.Size = new System.Drawing.Size(260, 30);
            this.numDienTich.TabIndex = 28;
            this.numDienTich.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numDienTich.ThousandsSeparator = true;
            // 
            // lblChiPhi
            // 
            this.lblChiPhi.AutoSize = true;
            this.lblChiPhi.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblChiPhi.ForeColor = System.Drawing.Color.FromArgb(107, 123, 115);
            this.lblChiPhi.Location = new System.Drawing.Point(16, 168);
            this.lblChiPhi.Name = "lblChiPhi";
            this.lblChiPhi.TabIndex = 29;
            this.lblChiPhi.Text = "Chi phí (đ)";
            // 
            // numChiPhi
            // 
            this.numChiPhi.Increment = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numChiPhi.Location = new System.Drawing.Point(16, 190);
            this.numChiPhi.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.numChiPhi.Name = "numChiPhi";
            this.numChiPhi.Size = new System.Drawing.Size(260, 30);
            this.numChiPhi.TabIndex = 30;
            this.numChiPhi.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numChiPhi.ThousandsSeparator = true;
            // 
            // lblDoanhThu
            // 
            this.lblDoanhThu.AutoSize = true;
            this.lblDoanhThu.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblDoanhThu.ForeColor = System.Drawing.Color.FromArgb(107, 123, 115);
            this.lblDoanhThu.Location = new System.Drawing.Point(296, 168);
            this.lblDoanhThu.Name = "lblDoanhThu";
            this.lblDoanhThu.TabIndex = 31;
            this.lblDoanhThu.Text = "Doanh thu (đ)";
            // 
            // numDoanhThu
            // 
            this.numDoanhThu.Increment = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numDoanhThu.Location = new System.Drawing.Point(296, 190);
            this.numDoanhThu.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.numDoanhThu.Name = "numDoanhThu";
            this.numDoanhThu.Size = new System.Drawing.Size(260, 30);
            this.numDoanhThu.TabIndex = 32;
            this.numDoanhThu.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numDoanhThu.ThousandsSeparator = true;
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
            this.pnlTieuDe.TabIndex = 33;
            // 
            // lblTenForm
            // 
            this.lblTenForm.AutoSize = true;
            this.lblTenForm.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblTenForm.ForeColor = System.Drawing.Color.FromArgb(31, 45, 39);
            this.lblTenForm.Location = new System.Drawing.Point(0, 2);
            this.lblTenForm.Name = "lblTenForm";
            this.lblTenForm.TabIndex = 34;
            this.lblTenForm.Text = "🚜  Vụ trồng";
            // 
            // lblGioiThieu
            // 
            this.lblGioiThieu.AutoSize = true;
            this.lblGioiThieu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGioiThieu.ForeColor = System.Drawing.Color.FromArgb(107, 123, 115);
            this.lblGioiThieu.Location = new System.Drawing.Point(2, 42);
            this.lblGioiThieu.Name = "lblGioiThieu";
            this.lblGioiThieu.TabIndex = 35;
            this.lblGioiThieu.Text = "Quy mô, diện tích, chi phí, doanh thu của từng vụ trồng";
            // 
            // frmVuTrong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 246, 244);
            this.ClientSize = new System.Drawing.Size(1180, 760);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "frmVuTrong";
            this.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vụ trồng";
            this.Controls.Add(this.pnlLuoi);
            this.Controls.Add(this.pnlKhoang2);
            this.Controls.Add(this.pnlNut);
            this.Controls.Add(this.pnlKhoang1);
            this.Controls.Add(this.pnlNhap);
            this.Controls.Add(this.pnlTieuDe);
            this.Load += new System.EventHandler(this.frmVuTrong_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numDoanhThu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numChiPhi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDienTich)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVuTrong)).EndInit();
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
        private System.Windows.Forms.DataGridView dgvVuTrong;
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
        private System.Windows.Forms.Label lblMaVuTrong;
        private System.Windows.Forms.TextBox txtMaVuTrong;
        private System.Windows.Forms.Label lblCay;
        private System.Windows.Forms.ComboBox cboCay;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.ComboBox cboDiaChi;
        private System.Windows.Forms.Label lblNgayTrong;
        private System.Windows.Forms.DateTimePicker dtpNgayTrong;
        private System.Windows.Forms.Label lblNgayThuHoach;
        private System.Windows.Forms.DateTimePicker dtpNgayThuHoach;
        private System.Windows.Forms.Label lblQuyMo;
        private System.Windows.Forms.ComboBox cboQuyMo;
        private System.Windows.Forms.Label lblDienTich;
        private System.Windows.Forms.NumericUpDown numDienTich;
        private System.Windows.Forms.Label lblChiPhi;
        private System.Windows.Forms.NumericUpDown numChiPhi;
        private System.Windows.Forms.Label lblDoanhThu;
        private System.Windows.Forms.NumericUpDown numDoanhThu;
        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTenForm;
        private System.Windows.Forms.Label lblGioiThieu;
    }
}
