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
            btnDanhMuc = new Button();
            btnNhaCungCap = new Button();
            btnSanPham = new Button();
            btnKhachHang = new Button();
            btnNhapHang = new Button();
            btnBanHang = new Button();
            btnTrangChu = new Button();
            pnlContent = new Panel();
            pnlHome = new Panel();
            lblThongTinPhien = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlHome.SuspendLayout();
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
            panel1.Name = "panel1";
            panel1.Size = new Size(1463, 60);
            panel1.TabIndex = 0;
            // 
            // btnDangXuat
            // 
            btnDangXuat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDangXuat.Location = new Point(919, 18);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(95, 32);
            btnDangXuat.TabIndex = 2;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = true;
            btnDangXuat.Click += button1_Click;
            // 
            // lblUserInfo
            // 
            lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUserInfo.AutoSize = true;
            lblUserInfo.ForeColor = Color.White;
            lblUserInfo.Location = new Point(800, 22);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(50, 20);
            lblUserInfo.TabIndex = 1;
            lblUserInfo.Text = "label2";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 15);
            label1.Name = "label1";
            label1.Size = new Size(315, 28);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ CỬA HÀNG MÁY TÍNH";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(240, 244, 248);
            panel2.Controls.Add(btnNhanVien);
            panel2.Controls.Add(btnDanhMuc);
            panel2.Controls.Add(btnNhaCungCap);
            panel2.Controls.Add(btnSanPham);
            panel2.Controls.Add(btnKhachHang);
            panel2.Controls.Add(btnNhapHang);
            panel2.Controls.Add(btnBanHang);
            panel2.Controls.Add(btnTrangChu);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 60);
            panel2.Name = "panel2";
            panel2.Size = new Size(200, 953);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // btnNhanVien
            // 
            btnNhanVien.FlatAppearance.BorderSize = 0;
            btnNhanVien.FlatStyle = FlatStyle.Flat;
            btnNhanVien.Location = new Point(12, 333);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(184, 42);
            btnNhanVien.TabIndex = 5;
            btnNhanVien.Text = "Nhân viên";
            btnNhanVien.TextAlign = ContentAlignment.MiddleLeft;
            btnNhanVien.UseVisualStyleBackColor = true;
            btnNhanVien.Click += this.button8_Click;
            // 
            // btnDanhMuc
            // 
            btnDanhMuc.FlatAppearance.BorderSize = 0;
            btnDanhMuc.FlatStyle = FlatStyle.Flat;
            btnDanhMuc.Location = new Point(12, 249);
            btnDanhMuc.Name = "btnDanhMuc";
            btnDanhMuc.Size = new Size(184, 42);
            btnDanhMuc.TabIndex = 2;
            btnDanhMuc.Text = "Danh mục";
            btnDanhMuc.TextAlign = ContentAlignment.MiddleLeft;
            btnDanhMuc.UseVisualStyleBackColor = true;
            btnDanhMuc.Click += this.button6_Click;
            // 
            // btnNhaCungCap
            // 
            btnNhaCungCap.FlatAppearance.BorderSize = 0;
            btnNhaCungCap.FlatStyle = FlatStyle.Flat;
            btnNhaCungCap.Location = new Point(12, 285);
            btnNhaCungCap.Name = "btnNhaCungCap";
            btnNhaCungCap.Size = new Size(184, 42);
            btnNhaCungCap.TabIndex = 3;
            btnNhaCungCap.Text = "Nhà cung cấp";
            btnNhaCungCap.TextAlign = ContentAlignment.MiddleLeft;
            btnNhaCungCap.UseVisualStyleBackColor = true;
            btnNhaCungCap.Click += this.button7_Click;
            // 
            // btnSanPham
            // 
            btnSanPham.FlatAppearance.BorderSize = 0;
            btnSanPham.FlatStyle = FlatStyle.Flat;
            btnSanPham.Location = new Point(12, 201);
            btnSanPham.Name = "btnSanPham";
            btnSanPham.Size = new Size(184, 42);
            btnSanPham.TabIndex = 4;
            btnSanPham.Text = "Sản phẩm";
            btnSanPham.TextAlign = ContentAlignment.MiddleLeft;
            btnSanPham.UseVisualStyleBackColor = true;
            btnSanPham.Click += this.button5_Click;
            // 
            // btnKhachHang
            // 
            btnKhachHang.FlatAppearance.BorderSize = 0;
            btnKhachHang.FlatStyle = FlatStyle.Flat;
            btnKhachHang.Location = new Point(12, 153);
            btnKhachHang.Name = "btnKhachHang";
            btnKhachHang.Size = new Size(184, 42);
            btnKhachHang.TabIndex = 3;
            btnKhachHang.Text = "Khách hàng";
            btnKhachHang.TextAlign = ContentAlignment.MiddleLeft;
            btnKhachHang.UseVisualStyleBackColor = true;
            btnKhachHang.Click += this.button4_Click;
            // 
            // btnNhapHang
            // 
            btnNhapHang.FlatAppearance.BorderSize = 0;
            btnNhapHang.FlatStyle = FlatStyle.Flat;
            btnNhapHang.Location = new Point(12, 99);
            btnNhapHang.Name = "btnNhapHang";
            btnNhapHang.Size = new Size(184, 42);
            btnNhapHang.TabIndex = 2;
            btnNhapHang.Text = "Nhập hàng";
            btnNhapHang.TextAlign = ContentAlignment.MiddleLeft;
            btnNhapHang.UseVisualStyleBackColor = true;
            btnNhapHang.Click += this.button3_Click;
            // 
            // btnBanHang
            // 
            btnBanHang.FlatAppearance.BorderSize = 0;
            btnBanHang.FlatStyle = FlatStyle.Flat;
            btnBanHang.Location = new Point(12, 51);
            btnBanHang.Name = "btnBanHang";
            btnBanHang.Size = new Size(184, 42);
            btnBanHang.TabIndex = 1;
            btnBanHang.Text = "Bán hàng";
            btnBanHang.TextAlign = ContentAlignment.MiddleLeft;
            btnBanHang.UseVisualStyleBackColor = true;
            btnBanHang.Click += this.button2_Click;
            // 
            // btnTrangChu
            // 
            btnTrangChu.FlatAppearance.BorderSize = 0;
            btnTrangChu.FlatStyle = FlatStyle.Flat;
            btnTrangChu.Location = new Point(12, 3);
            btnTrangChu.Name = "btnTrangChu";
            btnTrangChu.Size = new Size(184, 42);
            btnTrangChu.TabIndex = 0;
            btnTrangChu.Text = "Trang chủ";
            btnTrangChu.TextAlign = ContentAlignment.MiddleLeft;
            btnTrangChu.UseVisualStyleBackColor = true;
            btnTrangChu.Click += this.button1_Click_1;
            // 
            // pnlContent
            // 
            pnlContent.Controls.Add(pnlHome);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(200, 60);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1263, 953);
            pnlContent.TabIndex = 2;
            pnlContent.Paint += panel3_Paint;
            // 
            // pnlHome
            // 
            pnlHome.Controls.Add(lblThongTinPhien);
            pnlHome.Dock = DockStyle.Fill;
            pnlHome.Location = new Point(0, 0);
            pnlHome.Name = "pnlHome";
            pnlHome.Size = new Size(1263, 953);
            pnlHome.TabIndex = 0;
            pnlHome.Paint += pnlHome_Paint;
            // 
            // lblThongTinPhien
            // 
            lblThongTinPhien.AutoSize = true;
            lblThongTinPhien.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThongTinPhien.ForeColor = Color.FromArgb(31, 78, 121);
            lblThongTinPhien.Location = new Point(-466, 201);
            lblThongTinPhien.Name = "lblThongTinPhien";
            lblThongTinPhien.Size = new Size(2283, 342);
            lblThongTinPhien.TabIndex = 0;
            lblThongTinPhien.Text = resources.GetString("lblThongTinPhien.Text");
            lblThongTinPhien.TextAlign = ContentAlignment.MiddleCenter;
            lblThongTinPhien.Click += lblThongTinPhien_Click;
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
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlHome.ResumeLayout(false);
            pnlHome.PerformLayout();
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
        private Label lblThongTinPhien;
    }
}
