namespace ComputerStore.GUI.Forms.Main
{
    partial class FrmMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            panel1 = new Panel();
            btnDangXuat = new Button();
            lblUserInfo = new Label();
            label1 = new Label();
            panel2 = new Panel();
            btnNhanVien = new Button();
            btnNhaCungCap = new Button();
            btnDanhMuc = new Button();
            btnSanPham = new Button();
            btnKhachHang = new Button();
            btnNhapHang = new Button();
            btnBanHang = new Button();
            btnTrangChu = new Button();
            pnlContent = new Panel();
            pnlHome = new Panel();
            grpHuongDan = new GroupBox();
            lblHuongDan = new Label();
            lblThongTinPhien = new Label();
            lblChaoMung = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlHome.SuspendLayout();
            grpHuongDan.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(31, 78, 121);
            panel1.Controls.Add(btnDangXuat);
            panel1.Controls.Add(lblUserInfo);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1463, 80);
            panel1.TabIndex = 0;
            // 
            // btnDangXuat
            // 
            btnDangXuat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDangXuat.Location = new Point(1331, 19);
            btnDangXuat.Margin = new Padding(3, 4, 3, 4);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(109, 43);
            btnDangXuat.TabIndex = 2;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = true;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // lblUserInfo
            // 
            lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUserInfo.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserInfo.ForeColor = Color.White;
            lblUserInfo.Location = new Point(783, 24);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(531, 32);
            lblUserInfo.TabIndex = 1;
            lblUserInfo.Text = "Xin chào:";
            lblUserInfo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(18, 23);
            label1.Name = "label1";
            label1.Size = new Size(334, 30);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ CỬA HÀNG MÁY TÍNH";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(240, 244, 248);
            panel2.Controls.Add(btnNhanVien);
            panel2.Controls.Add(btnNhaCungCap);
            panel2.Controls.Add(btnDanhMuc);
            panel2.Controls.Add(btnSanPham);
            panel2.Controls.Add(btnKhachHang);
            panel2.Controls.Add(btnNhapHang);
            panel2.Controls.Add(btnBanHang);
            panel2.Controls.Add(btnTrangChu);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 80);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(229, 933);
            panel2.TabIndex = 1;
            // 
            // btnNhanVien
            // 
            btnNhanVien.FlatAppearance.BorderSize = 0;
            btnNhanVien.FlatStyle = FlatStyle.Flat;
            btnNhanVien.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNhanVien.Location = new Point(9, 464);
            btnNhanVien.Margin = new Padding(3, 4, 3, 4);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Padding = new Padding(11, 0, 0, 0);
            btnNhanVien.Size = new Size(210, 56);
            btnNhanVien.TabIndex = 7;
            btnNhanVien.Text = "Nhân viên";
            btnNhanVien.TextAlign = ContentAlignment.MiddleLeft;
            btnNhanVien.UseVisualStyleBackColor = true;
            btnNhanVien.Click += btnNhanVien_Click;
            // 
            // btnNhaCungCap
            // 
            btnNhaCungCap.FlatAppearance.BorderSize = 0;
            btnNhaCungCap.FlatStyle = FlatStyle.Flat;
            btnNhaCungCap.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNhaCungCap.Location = new Point(9, 400);
            btnNhaCungCap.Margin = new Padding(3, 4, 3, 4);
            btnNhaCungCap.Name = "btnNhaCungCap";
            btnNhaCungCap.Padding = new Padding(11, 0, 0, 0);
            btnNhaCungCap.Size = new Size(210, 56);
            btnNhaCungCap.TabIndex = 6;
            btnNhaCungCap.Text = "Nhà cung cấp";
            btnNhaCungCap.TextAlign = ContentAlignment.MiddleLeft;
            btnNhaCungCap.UseVisualStyleBackColor = true;
            btnNhaCungCap.Click += btnNhaCungCap_Click;
            // 
            // btnDanhMuc
            // 
            btnDanhMuc.FlatAppearance.BorderSize = 0;
            btnDanhMuc.FlatStyle = FlatStyle.Flat;
            btnDanhMuc.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDanhMuc.Location = new Point(9, 336);
            btnDanhMuc.Margin = new Padding(3, 4, 3, 4);
            btnDanhMuc.Name = "btnDanhMuc";
            btnDanhMuc.Padding = new Padding(11, 0, 0, 0);
            btnDanhMuc.Size = new Size(210, 56);
            btnDanhMuc.TabIndex = 5;
            btnDanhMuc.Text = "Danh mục";
            btnDanhMuc.TextAlign = ContentAlignment.MiddleLeft;
            btnDanhMuc.UseVisualStyleBackColor = true;
            btnDanhMuc.Click += btnDanhMuc_Click;
            // 
            // btnSanPham
            // 
            btnSanPham.FlatAppearance.BorderSize = 0;
            btnSanPham.FlatStyle = FlatStyle.Flat;
            btnSanPham.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSanPham.Location = new Point(9, 272);
            btnSanPham.Margin = new Padding(3, 4, 3, 4);
            btnSanPham.Name = "btnSanPham";
            btnSanPham.Padding = new Padding(11, 0, 0, 0);
            btnSanPham.Size = new Size(210, 56);
            btnSanPham.TabIndex = 4;
            btnSanPham.Text = "Sản phẩm";
            btnSanPham.TextAlign = ContentAlignment.MiddleLeft;
            btnSanPham.UseVisualStyleBackColor = true;
            btnSanPham.Click += btnSanPham_Click;
            // 
            // btnKhachHang
            // 
            btnKhachHang.FlatAppearance.BorderSize = 0;
            btnKhachHang.FlatStyle = FlatStyle.Flat;
            btnKhachHang.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnKhachHang.Location = new Point(9, 208);
            btnKhachHang.Margin = new Padding(3, 4, 3, 4);
            btnKhachHang.Name = "btnKhachHang";
            btnKhachHang.Padding = new Padding(11, 0, 0, 0);
            btnKhachHang.Size = new Size(210, 56);
            btnKhachHang.TabIndex = 3;
            btnKhachHang.Text = "Khách hàng";
            btnKhachHang.TextAlign = ContentAlignment.MiddleLeft;
            btnKhachHang.UseVisualStyleBackColor = true;
            btnKhachHang.Click += btnKhachHang_Click;
            // 
            // btnNhapHang
            // 
            btnNhapHang.FlatAppearance.BorderSize = 0;
            btnNhapHang.FlatStyle = FlatStyle.Flat;
            btnNhapHang.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNhapHang.Location = new Point(9, 144);
            btnNhapHang.Margin = new Padding(3, 4, 3, 4);
            btnNhapHang.Name = "btnNhapHang";
            btnNhapHang.Padding = new Padding(11, 0, 0, 0);
            btnNhapHang.Size = new Size(210, 56);
            btnNhapHang.TabIndex = 2;
            btnNhapHang.Text = "Nhập hàng";
            btnNhapHang.TextAlign = ContentAlignment.MiddleLeft;
            btnNhapHang.UseVisualStyleBackColor = true;
            btnNhapHang.Click += btnNhapHang_Click;
            // 
            // btnBanHang
            // 
            btnBanHang.FlatAppearance.BorderSize = 0;
            btnBanHang.FlatStyle = FlatStyle.Flat;
            btnBanHang.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBanHang.Location = new Point(9, 80);
            btnBanHang.Margin = new Padding(3, 4, 3, 4);
            btnBanHang.Name = "btnBanHang";
            btnBanHang.Padding = new Padding(11, 0, 0, 0);
            btnBanHang.Size = new Size(210, 56);
            btnBanHang.TabIndex = 1;
            btnBanHang.Text = "Bán hàng";
            btnBanHang.TextAlign = ContentAlignment.MiddleLeft;
            btnBanHang.UseVisualStyleBackColor = true;
            btnBanHang.Click += btnBanHang_Click;
            // 
            // btnTrangChu
            // 
            btnTrangChu.FlatAppearance.BorderSize = 0;
            btnTrangChu.FlatStyle = FlatStyle.Flat;
            btnTrangChu.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTrangChu.Location = new Point(9, 16);
            btnTrangChu.Margin = new Padding(3, 4, 3, 4);
            btnTrangChu.Name = "btnTrangChu";
            btnTrangChu.Padding = new Padding(11, 0, 0, 0);
            btnTrangChu.Size = new Size(210, 56);
            btnTrangChu.TabIndex = 0;
            btnTrangChu.Text = "Trang chủ";
            btnTrangChu.TextAlign = ContentAlignment.MiddleLeft;
            btnTrangChu.UseVisualStyleBackColor = true;
            btnTrangChu.Click += btnTrangChu_Click;
            // 
            // pnlContent
            // 
            pnlContent.Controls.Add(pnlHome);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(229, 80);
            pnlContent.Margin = new Padding(3, 4, 3, 4);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1234, 933);
            pnlContent.TabIndex = 2;
            // 
            // pnlHome
            // 
            pnlHome.BackColor = Color.White;
            pnlHome.Controls.Add(grpHuongDan);
            pnlHome.Controls.Add(lblThongTinPhien);
            pnlHome.Controls.Add(lblChaoMung);
            pnlHome.Dock = DockStyle.Fill;
            pnlHome.Location = new Point(0, 0);
            pnlHome.Margin = new Padding(3, 4, 3, 4);
            pnlHome.Name = "pnlHome";
            pnlHome.Size = new Size(1234, 933);
            pnlHome.TabIndex = 0;
            // 
            // grpHuongDan
            // 
            grpHuongDan.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpHuongDan.Controls.Add(lblHuongDan);
            grpHuongDan.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpHuongDan.Location = new Point(39, 149);
            grpHuongDan.Margin = new Padding(3, 4, 3, 4);
            grpHuongDan.Name = "grpHuongDan";
            grpHuongDan.Padding = new Padding(3, 4, 3, 4);
            grpHuongDan.Size = new Size(1154, 427);
            grpHuongDan.TabIndex = 2;
            grpHuongDan.TabStop = false;
            grpHuongDan.Text = "Hướng dẫn sử dụng phần mềm";
            // 
            // lblHuongDan
            // 
            lblHuongDan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblHuongDan.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHuongDan.ForeColor = Color.FromArgb(30, 41, 59);
            lblHuongDan.Location = new Point(6, 48);
            lblHuongDan.Name = "lblHuongDan";
            lblHuongDan.Size = new Size(1113, 360);
            lblHuongDan.TabIndex = 0;
            lblHuongDan.Text = resources.GetString("lblHuongDan.Text");
            lblHuongDan.Click += lblHuongDan_Click;
            // 
            // lblThongTinPhien
            // 
            lblThongTinPhien.AutoSize = true;
            lblThongTinPhien.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblThongTinPhien.ForeColor = Color.FromArgb(71, 85, 105);
            lblThongTinPhien.Location = new Point(39, 97);
            lblThongTinPhien.Name = "lblThongTinPhien";
            lblThongTinPhien.Size = new Size(220, 23);
            lblThongTinPhien.TabIndex = 1;
            lblThongTinPhien.Text = "Thông tin phiên đăng nhập";
            // 
            // lblChaoMung
            // 
            lblChaoMung.AutoSize = true;
            lblChaoMung.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChaoMung.ForeColor = Color.FromArgb(31, 78, 121);
            lblChaoMung.Location = new Point(39, 47);
            lblChaoMung.Name = "lblChaoMung";
            lblChaoMung.Size = new Size(570, 37);
            lblChaoMung.TabIndex = 0;
            lblChaoMung.Text = "HỆ THỐNG QUẢN LÝ CỬA HÀNG MÁY TÍNH";
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1463, 1013);
            Controls.Add(pnlContent);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1168, 838);
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý cửa hàng máy tính";
            Load += FrmMain_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlHome.ResumeLayout(false);
            pnlHome.PerformLayout();
            grpHuongDan.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label lblUserInfo;
        private Button btnDangXuat;
        private Panel panel2;
        private Button btnNhanVien;
        private Button btnDanhMuc;
        private Button btnNhaCungCap;
        private Button btnSanPham;
        private Button btnKhachHang;
        private Button btnNhapHang;
        private Button btnBanHang;
        private Button btnTrangChu;
        private Panel pnlContent;
        private Panel pnlHome;
        private Label lblChaoMung;
        private Label lblThongTinPhien;
        private GroupBox grpHuongDan;
        private Label lblHuongDan;
    }
}
