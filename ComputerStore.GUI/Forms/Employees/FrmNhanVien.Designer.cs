namespace ComputerStore.GUI.Forms.Employees
{
    partial class FrmNhanVien
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpThongTin = new GroupBox();
            lblMa = new Label();
            txtMa = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblGioiTinh = new Label();
            cboGioiTinh = new ComboBox();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblSdt = new Label();
            txtSdt = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblNgayVaoLam = new Label();
            dtpNgayVaoLam = new DateTimePicker();
            lblTrangThai = new Label();
            cboTrangThai = new ComboBox();
            lblDiaChi = new Label();
            txtDiaChi = new TextBox();
            grpTaiKhoan = new GroupBox();
            lblTenDangNhap = new Label();
            txtTenDangNhap = new TextBox();
            lblMatKhau = new Label();
            txtMatKhau = new TextBox();
            lblVaiTro = new Label();
            cboVaiTro = new ComboBox();
            lblTrangThaiTK = new Label();
            cboTrangThaiTK = new ComboBox();
            btnLuuTaiKhoan = new Button();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            dgvNhanVien = new DataGridView();
            grpThongTin.SuspendLayout();
            grpTaiKhoan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            SuspendLayout();
            // 
            // grpThongTin
            // 
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.Controls.Add(lblMa);
            grpThongTin.Controls.Add(txtMa);
            grpThongTin.Controls.Add(lblHoTen);
            grpThongTin.Controls.Add(txtHoTen);
            grpThongTin.Controls.Add(lblGioiTinh);
            grpThongTin.Controls.Add(cboGioiTinh);
            grpThongTin.Controls.Add(lblNgaySinh);
            grpThongTin.Controls.Add(dtpNgaySinh);
            grpThongTin.Controls.Add(lblSdt);
            grpThongTin.Controls.Add(txtSdt);
            grpThongTin.Controls.Add(lblEmail);
            grpThongTin.Controls.Add(txtEmail);
            grpThongTin.Controls.Add(lblNgayVaoLam);
            grpThongTin.Controls.Add(dtpNgayVaoLam);
            grpThongTin.Controls.Add(lblTrangThai);
            grpThongTin.Controls.Add(cboTrangThai);
            grpThongTin.Controls.Add(lblDiaChi);
            grpThongTin.Controls.Add(txtDiaChi);
            grpThongTin.Location = new Point(14, 16);
            grpThongTin.Margin = new Padding(3, 4, 3, 4);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Padding = new Padding(3, 4, 3, 4);
            grpThongTin.Size = new Size(731, 267);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin nhân viên";
            // 
            // lblMa
            // 
            lblMa.AutoSize = true;
            lblMa.Location = new Point(16, 39);
            lblMa.Name = "lblMa";
            lblMa.Size = new Size(57, 20);
            lblMa.TabIndex = 0;
            lblMa.Text = "Mã NV:";
            lblMa.Click += lblMa_Click;
            // 
            // txtMa
            // 
            txtMa.Location = new Point(123, 35);
            txtMa.Margin = new Padding(3, 4, 3, 4);
            txtMa.Name = "txtMa";
            txtMa.PlaceholderText = "Tự động";
            txtMa.ReadOnly = true;
            txtMa.Size = new Size(171, 27);
            txtMa.TabIndex = 1;
            txtMa.TabStop = false;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(318, 39);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(57, 20);
            lblHoTen.TabIndex = 2;
            lblHoTen.Text = "Họ tên:";
            // 
            // txtHoTen
            // 
            txtHoTen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtHoTen.Location = new Point(406, 35);
            txtHoTen.Margin = new Padding(3, 4, 3, 4);
            txtHoTen.MaxLength = 100;
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(307, 27);
            txtHoTen.TabIndex = 1;
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Location = new Point(16, 83);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(68, 20);
            lblGioiTinh.TabIndex = 3;
            lblGioiTinh.Text = "Giới tính:";
            // 
            // cboGioiTinh
            // 
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGioiTinh.Location = new Point(123, 79);
            cboGioiTinh.Margin = new Padding(3, 4, 3, 4);
            cboGioiTinh.Name = "cboGioiTinh";
            cboGioiTinh.Size = new Size(171, 28);
            cboGioiTinh.TabIndex = 2;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(318, 83);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(77, 20);
            lblNgaySinh.TabIndex = 4;
            lblNgaySinh.Text = "Ngày sinh:";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(406, 79);
            dtpNgaySinh.Margin = new Padding(3, 4, 3, 4);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.ShowCheckBox = true;
            dtpNgaySinh.Size = new Size(307, 27);
            dtpNgaySinh.TabIndex = 3;
            // 
            // lblSdt
            // 
            lblSdt.AutoSize = true;
            lblSdt.Location = new Point(16, 127);
            lblSdt.Name = "lblSdt";
            lblSdt.Size = new Size(100, 20);
            lblSdt.TabIndex = 5;
            lblSdt.Text = "Số điện thoại:";
            // 
            // txtSdt
            // 
            txtSdt.Location = new Point(123, 123);
            txtSdt.Margin = new Padding(3, 4, 3, 4);
            txtSdt.MaxLength = 15;
            txtSdt.Name = "txtSdt";
            txtSdt.Size = new Size(171, 27);
            txtSdt.TabIndex = 4;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(318, 127);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.Location = new Point(406, 123);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.MaxLength = 100;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(307, 27);
            txtEmail.TabIndex = 5;
            // 
            // lblNgayVaoLam
            // 
            lblNgayVaoLam.AutoSize = true;
            lblNgayVaoLam.Location = new Point(16, 171);
            lblNgayVaoLam.Name = "lblNgayVaoLam";
            lblNgayVaoLam.Size = new Size(104, 20);
            lblNgayVaoLam.TabIndex = 7;
            lblNgayVaoLam.Text = "Ngày vào làm:";
            // 
            // dtpNgayVaoLam
            // 
            dtpNgayVaoLam.Format = DateTimePickerFormat.Short;
            dtpNgayVaoLam.Location = new Point(123, 167);
            dtpNgayVaoLam.Margin = new Padding(3, 4, 3, 4);
            dtpNgayVaoLam.Name = "dtpNgayVaoLam";
            dtpNgayVaoLam.ShowCheckBox = true;
            dtpNgayVaoLam.Size = new Size(171, 27);
            dtpNgayVaoLam.TabIndex = 6;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(318, 171);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(78, 20);
            lblTrangThai.TabIndex = 8;
            lblTrangThai.Text = "Trạng thái:";
            // 
            // cboTrangThai
            // 
            cboTrangThai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Location = new Point(406, 167);
            cboTrangThai.Margin = new Padding(3, 4, 3, 4);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(307, 28);
            cboTrangThai.TabIndex = 7;
            // 
            // lblDiaChi
            // 
            lblDiaChi.AutoSize = true;
            lblDiaChi.Location = new Point(16, 214);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Size = new Size(58, 20);
            lblDiaChi.TabIndex = 9;
            lblDiaChi.Text = "Địa chỉ:";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDiaChi.Location = new Point(123, 211);
            txtDiaChi.Margin = new Padding(3, 4, 3, 4);
            txtDiaChi.MaxLength = 255;
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(589, 27);
            txtDiaChi.TabIndex = 8;
            // 
            // grpTaiKhoan
            // 
            grpTaiKhoan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpTaiKhoan.Controls.Add(lblTenDangNhap);
            grpTaiKhoan.Controls.Add(txtTenDangNhap);
            grpTaiKhoan.Controls.Add(lblMatKhau);
            grpTaiKhoan.Controls.Add(txtMatKhau);
            grpTaiKhoan.Controls.Add(lblVaiTro);
            grpTaiKhoan.Controls.Add(cboVaiTro);
            grpTaiKhoan.Controls.Add(lblTrangThaiTK);
            grpTaiKhoan.Controls.Add(cboTrangThaiTK);
            grpTaiKhoan.Controls.Add(btnLuuTaiKhoan);
            grpTaiKhoan.Location = new Point(759, 16);
            grpTaiKhoan.Margin = new Padding(3, 4, 3, 4);
            grpTaiKhoan.Name = "grpTaiKhoan";
            grpTaiKhoan.Padding = new Padding(3, 4, 3, 4);
            grpTaiKhoan.Size = new Size(393, 267);
            grpTaiKhoan.TabIndex = 1;
            grpTaiKhoan.TabStop = false;
            grpTaiKhoan.Text = "Tài khoản đăng nhập";
            // 
            // lblTenDangNhap
            // 
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Location = new Point(16, 39);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Size = new Size(110, 20);
            lblTenDangNhap.TabIndex = 0;
            lblTenDangNhap.Text = "Tên đăng nhập:";
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Location = new Point(128, 35);
            txtTenDangNhap.Margin = new Padding(3, 4, 3, 4);
            txtTenDangNhap.MaxLength = 50;
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(246, 27);
            txtTenDangNhap.TabIndex = 0;
            // 
            // lblMatKhau
            // 
            lblMatKhau.AutoSize = true;
            lblMatKhau.Location = new Point(16, 83);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(73, 20);
            lblMatKhau.TabIndex = 1;
            lblMatKhau.Text = "Mật khẩu:";
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(128, 79);
            txtMatKhau.Margin = new Padding(3, 4, 3, 4);
            txtMatKhau.MaxLength = 100;
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PlaceholderText = "Để trống nếu giữ MK cũ";
            txtMatKhau.Size = new Size(246, 27);
            txtMatKhau.TabIndex = 1;
            txtMatKhau.UseSystemPasswordChar = true;
            // 
            // lblVaiTro
            // 
            lblVaiTro.AutoSize = true;
            lblVaiTro.Location = new Point(16, 127);
            lblVaiTro.Name = "lblVaiTro";
            lblVaiTro.Size = new Size(55, 20);
            lblVaiTro.TabIndex = 2;
            lblVaiTro.Text = "Vai trò:";
            // 
            // cboVaiTro
            // 
            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVaiTro.Location = new Point(128, 123);
            cboVaiTro.Margin = new Padding(3, 4, 3, 4);
            cboVaiTro.Name = "cboVaiTro";
            cboVaiTro.Size = new Size(246, 28);
            cboVaiTro.TabIndex = 2;
            // 
            // lblTrangThaiTK
            // 
            lblTrangThaiTK.AutoSize = true;
            lblTrangThaiTK.Location = new Point(16, 171);
            lblTrangThaiTK.Name = "lblTrangThaiTK";
            lblTrangThaiTK.Size = new Size(99, 20);
            lblTrangThaiTK.TabIndex = 3;
            lblTrangThaiTK.Text = "Trạng thái TK:";
            // 
            // cboTrangThaiTK
            // 
            cboTrangThaiTK.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThaiTK.Location = new Point(128, 167);
            cboTrangThaiTK.Margin = new Padding(3, 4, 3, 4);
            cboTrangThaiTK.Name = "cboTrangThaiTK";
            cboTrangThaiTK.Size = new Size(246, 28);
            cboTrangThaiTK.TabIndex = 3;
            // 
            // btnLuuTaiKhoan
            // 
            btnLuuTaiKhoan.Location = new Point(128, 209);
            btnLuuTaiKhoan.Margin = new Padding(3, 4, 3, 4);
            btnLuuTaiKhoan.Name = "btnLuuTaiKhoan";
            btnLuuTaiKhoan.Size = new Size(247, 40);
            btnLuuTaiKhoan.TabIndex = 4;
            btnLuuTaiKhoan.Text = "Lưu tài khoản";
            btnLuuTaiKhoan.UseVisualStyleBackColor = true;
            btnLuuTaiKhoan.Click += btnLuuTaiKhoan_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(14, 296);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(103, 40);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(123, 296);
            btnSua.Margin = new Padding(3, 4, 3, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(103, 40);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(233, 296);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(103, 40);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(354, 296);
            btnLamMoi.Margin = new Padding(3, 4, 3, 4);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(103, 40);
            btnLamMoi.TabIndex = 5;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // lblTimKiem
            // 
            lblTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(672, 304);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(73, 20);
            lblTimKiem.TabIndex = 6;
            lblTimKiem.Text = "Tìm kiếm:";
            lblTimKiem.Click += lblTimKiem_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTimKiem.Location = new Point(754, 301);
            txtTimKiem.Margin = new Padding(3, 4, 3, 4);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Mã, họ tên, SĐT hoặc email";
            txtTimKiem.Size = new Size(292, 27);
            txtTimKiem.TabIndex = 6;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTimKiem.Location = new Point(1056, 294);
            btnTimKiem.Margin = new Padding(3, 4, 3, 4);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(98, 40);
            btnTimKiem.TabIndex = 7;
            btnTimKiem.Text = "Tìm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // dgvNhanVien
            // 
            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.AllowUserToDeleteRows = false;
            dgvNhanVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanVien.ColumnHeadersHeight = 29;
            dgvNhanVien.Location = new Point(-26, 344);
            dgvNhanVien.Margin = new Padding(3, 4, 3, 4);
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.RowHeadersVisible = false;
            dgvNhanVien.RowHeadersWidth = 51;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.Size = new Size(1143, 461);
            dgvNhanVien.TabIndex = 8;
            dgvNhanVien.CellFormatting += dgvNhanVien_CellFormatting;
            dgvNhanVien.SelectionChanged += dgvNhanVien_SelectionChanged;
            // 
            // FrmNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1166, 827);
            Controls.Add(grpThongTin);
            Controls.Add(grpTaiKhoan);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnLamMoi);
            Controls.Add(lblTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTimKiem);
            Controls.Add(dgvNhanVien);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1072, 731);
            Name = "FrmNhanVien";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý nhân viên";
            Load += FrmNhanVien_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            grpTaiKhoan.ResumeLayout(false);
            grpTaiKhoan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpThongTin;
        private Label lblMa;
        private TextBox txtMa;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblGioiTinh;
        private ComboBox cboGioiTinh;
        private Label lblNgaySinh;
        private DateTimePicker dtpNgaySinh;
        private Label lblSdt;
        private TextBox txtSdt;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblNgayVaoLam;
        private DateTimePicker dtpNgayVaoLam;
        private Label lblTrangThai;
        private ComboBox cboTrangThai;
        private Label lblDiaChi;
        private TextBox txtDiaChi;
        private GroupBox grpTaiKhoan;
        private Label lblTenDangNhap;
        private TextBox txtTenDangNhap;
        private Label lblMatKhau;
        private TextBox txtMatKhau;
        private Label lblVaiTro;
        private ComboBox cboVaiTro;
        private Label lblTrangThaiTK;
        private ComboBox cboTrangThaiTK;
        private Button btnLuuTaiKhoan;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private DataGridView dgvNhanVien;
    }
}
