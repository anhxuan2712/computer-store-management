namespace ComputerStore.GUI.Forms.Transactions
{
    partial class FrmNhapHang
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            grpPhieu = new GroupBox();
            lblNhaCungCap = new Label();
            cboNhaCungCap = new ComboBox();
            lblGhiChu = new Label();
            txtGhiChu = new TextBox();
            lblNhanVien = new Label();
            txtNhanVien = new TextBox();
            lblNgayLap = new Label();
            txtNgayLap = new TextBox();
            grpSanPham = new GroupBox();
            lblSanPham = new Label();
            cboSanPham = new ComboBox();
            lblTonKho = new Label();
            lblSoLuong = new Label();
            numSoLuong = new NumericUpDown();
            lblDonGia = new Label();
            numDonGia = new NumericUpDown();
            btnThemSP = new Button();
            btnXoaSP = new Button();
            dgvChiTiet = new DataGridView();
            lblTongTienText = new Label();
            lblTongTien = new Label();
            btnXacNhan = new Button();
            btnHuy = new Button();
            grpPhieu.SuspendLayout();
            grpSanPham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDonGia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            SuspendLayout();
            // 
            // grpPhieu
            // 
            grpPhieu.Controls.Add(lblNhaCungCap);
            grpPhieu.Controls.Add(cboNhaCungCap);
            grpPhieu.Controls.Add(lblGhiChu);
            grpPhieu.Controls.Add(txtGhiChu);
            grpPhieu.Controls.Add(lblNhanVien);
            grpPhieu.Controls.Add(txtNhanVien);
            grpPhieu.Controls.Add(lblNgayLap);
            grpPhieu.Controls.Add(txtNgayLap);
            grpPhieu.Location = new Point(14, 16);
            grpPhieu.Margin = new Padding(3, 4, 3, 4);
            grpPhieu.Name = "grpPhieu";
            grpPhieu.Padding = new Padding(3, 4, 3, 4);
            grpPhieu.Size = new Size(983, 133);
            grpPhieu.TabIndex = 0;
            grpPhieu.TabStop = false;
            grpPhieu.Text = "Thông tin phiếu nhập";
            // 
            // lblNhaCungCap
            // 
            lblNhaCungCap.AutoSize = true;
            lblNhaCungCap.Location = new Point(17, 39);
            lblNhaCungCap.Name = "lblNhaCungCap";
            lblNhaCungCap.Size = new Size(103, 20);
            lblNhaCungCap.TabIndex = 0;
            lblNhaCungCap.Text = "Nhà cung cấp:";
            // 
            // cboNhaCungCap
            // 
            cboNhaCungCap.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhaCungCap.Location = new Point(126, 35);
            cboNhaCungCap.Margin = new Padding(3, 4, 3, 4);
            cboNhaCungCap.Name = "cboNhaCungCap";
            cboNhaCungCap.Size = new Size(365, 28);
            cboNhaCungCap.TabIndex = 1;
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Location = new Point(511, 39);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(61, 20);
            lblGhiChu.TabIndex = 2;
            lblGhiChu.Text = "Ghi chú:";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(589, 35);
            txtGhiChu.Margin = new Padding(3, 4, 3, 4);
            txtGhiChu.MaxLength = 255;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(371, 27);
            txtGhiChu.TabIndex = 2;
            // 
            // lblNhanVien
            // 
            lblNhanVien.AutoSize = true;
            lblNhanVien.Location = new Point(17, 87);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Size = new Size(78, 20);
            lblNhanVien.TabIndex = 3;
            lblNhanVien.Text = "Nhân viên:";
            // 
            // txtNhanVien
            // 
            txtNhanVien.Location = new Point(126, 83);
            txtNhanVien.Margin = new Padding(3, 4, 3, 4);
            txtNhanVien.Name = "txtNhanVien";
            txtNhanVien.ReadOnly = true;
            txtNhanVien.Size = new Size(365, 27);
            txtNhanVien.TabIndex = 4;
            txtNhanVien.TabStop = false;
            // 
            // lblNgayLap
            // 
            lblNgayLap.AutoSize = true;
            lblNgayLap.Location = new Point(511, 87);
            lblNgayLap.Name = "lblNgayLap";
            lblNgayLap.Size = new Size(72, 20);
            lblNgayLap.TabIndex = 5;
            lblNgayLap.Text = "Ngày lập:";
            // 
            // txtNgayLap
            // 
            txtNgayLap.Location = new Point(589, 83);
            txtNgayLap.Margin = new Padding(3, 4, 3, 4);
            txtNgayLap.Name = "txtNgayLap";
            txtNgayLap.ReadOnly = true;
            txtNgayLap.Size = new Size(371, 27);
            txtNgayLap.TabIndex = 6;
            txtNgayLap.TabStop = false;
            // 
            // grpSanPham
            // 
            grpSanPham.Controls.Add(lblSanPham);
            grpSanPham.Controls.Add(cboSanPham);
            grpSanPham.Controls.Add(lblTonKho);
            grpSanPham.Controls.Add(lblSoLuong);
            grpSanPham.Controls.Add(numSoLuong);
            grpSanPham.Controls.Add(lblDonGia);
            grpSanPham.Controls.Add(numDonGia);
            grpSanPham.Controls.Add(btnThemSP);
            grpSanPham.Controls.Add(btnXoaSP);
            grpSanPham.Location = new Point(14, 160);
            grpSanPham.Margin = new Padding(3, 4, 3, 4);
            grpSanPham.Name = "grpSanPham";
            grpSanPham.Padding = new Padding(3, 4, 3, 4);
            grpSanPham.Size = new Size(983, 133);
            grpSanPham.TabIndex = 3;
            grpSanPham.TabStop = false;
            grpSanPham.Text = "Thêm sản phẩm vào phiếu";
            // 
            // lblSanPham
            // 
            lblSanPham.AutoSize = true;
            lblSanPham.Location = new Point(17, 39);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Size = new Size(78, 20);
            lblSanPham.TabIndex = 0;
            lblSanPham.Text = "Sản phẩm:";
            // 
            // cboSanPham
            // 
            cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSanPham.Location = new Point(126, 35);
            cboSanPham.Margin = new Padding(3, 4, 3, 4);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(479, 28);
            cboSanPham.TabIndex = 4;
            cboSanPham.SelectedIndexChanged += cboSanPham_SelectedIndexChanged;
            // 
            // lblTonKho
            // 
            lblTonKho.AutoSize = true;
            lblTonKho.ForeColor = Color.Black;
            lblTonKho.Location = new Point(623, 39);
            lblTonKho.Name = "lblTonKho";
            lblTonKho.Size = new Size(75, 20);
            lblTonKho.TabIndex = 5;
            lblTonKho.Text = "Tồn kho: -";
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Location = new Point(17, 87);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(72, 20);
            lblSoLuong.TabIndex = 6;
            lblSoLuong.Text = "Số lượng:";
            // 
            // numSoLuong
            // 
            numSoLuong.Location = new Point(126, 83);
            numSoLuong.Margin = new Padding(3, 4, 3, 4);
            numSoLuong.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(114, 27);
            numSoLuong.TabIndex = 5;
            numSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.Location = new Point(263, 87);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(102, 20);
            lblDonGia.TabIndex = 7;
            lblDonGia.Text = "Đơn giá nhập:";
            // 
            // numDonGia
            // 
            numDonGia.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            numDonGia.Location = new Point(366, 83);
            numDonGia.Margin = new Padding(3, 4, 3, 4);
            numDonGia.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numDonGia.Name = "numDonGia";
            numDonGia.Size = new Size(171, 27);
            numDonGia.TabIndex = 6;
            numDonGia.ThousandsSeparator = true;
            // 
            // btnThemSP
            // 
            btnThemSP.Location = new Point(623, 77);
            btnThemSP.Margin = new Padding(3, 4, 3, 4);
            btnThemSP.Name = "btnThemSP";
            btnThemSP.Size = new Size(160, 40);
            btnThemSP.TabIndex = 7;
            btnThemSP.Text = "Thêm phiếu";
            btnThemSP.UseVisualStyleBackColor = true;
            btnThemSP.Click += btnThemSP_Click;
            // 
            // btnXoaSP
            // 
            btnXoaSP.Location = new Point(794, 77);
            btnXoaSP.Margin = new Padding(3, 4, 3, 4);
            btnXoaSP.Name = "btnXoaSP";
            btnXoaSP.Size = new Size(166, 40);
            btnXoaSP.TabIndex = 8;
            btnXoaSP.Text = "Xóa phiếu";
            btnXoaSP.UseVisualStyleBackColor = true;
            btnXoaSP.Click += btnXoaSP_Click;
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.ColumnHeadersHeight = 29;
            dgvChiTiet.Location = new Point(14, 307);
            dgvChiTiet.Margin = new Padding(3, 4, 3, 4);
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.RowHeadersWidth = 51;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new Size(983, 362);
            dgvChiTiet.TabIndex = 9;
            // 
            // lblTongTienText
            // 
            lblTongTienText.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTongTienText.AutoSize = true;
            lblTongTienText.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTongTienText.Location = new Point(6, 697);
            lblTongTienText.Name = "lblTongTienText";
            lblTongTienText.Size = new Size(103, 25);
            lblTongTienText.TabIndex = 10;
            lblTongTienText.Text = "Tổng tiền:";
            // 
            // lblTongTien
            // 
            lblTongTien.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.Firebrick;
            lblTongTien.Location = new Point(115, 697);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(40, 25);
            lblTongTien.TabIndex = 11;
            lblTongTien.Text = "0 đ";
            // 
            // btnXacNhan
            // 
            btnXacNhan.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnXacNhan.Location = new Point(691, 687);
            btnXacNhan.Margin = new Padding(3, 4, 3, 4);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(160, 48);
            btnXacNhan.TabIndex = 10;
            btnXacNhan.Text = "Xác nhận nhập";
            btnXacNhan.UseVisualStyleBackColor = true;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // btnHuy
            // 
            btnHuy.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnHuy.Location = new Point(871, 687);
            btnHuy.Margin = new Padding(3, 4, 3, 4);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(126, 48);
            btnHuy.TabIndex = 11;
            btnHuy.Text = "Hủy nhập";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // FrmNhapHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1010, 748);
            Controls.Add(grpPhieu);
            Controls.Add(grpSanPham);
            Controls.Add(dgvChiTiet);
            Controls.Add(lblTongTienText);
            Controls.Add(lblTongTien);
            Controls.Add(btnXacNhan);
            Controls.Add(btnHuy);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1026, 784);
            Name = "FrmNhapHang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lập phiếu nhập hàng";
            Load += FrmNhapHang_Load;
            grpPhieu.ResumeLayout(false);
            grpPhieu.PerformLayout();
            grpSanPham.ResumeLayout(false);
            grpSanPham.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDonGia).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpPhieu;
        private Label lblNhaCungCap;
        private ComboBox cboNhaCungCap;
        private Label lblGhiChu;
        private TextBox txtGhiChu;
        private Label lblNhanVien;
        private TextBox txtNhanVien;
        private Label lblNgayLap;
        private TextBox txtNgayLap;
        private GroupBox grpSanPham;
        private Label lblSanPham;
        private ComboBox cboSanPham;
        private Label lblTonKho;
        private Label lblSoLuong;
        private NumericUpDown numSoLuong;
        private Label lblDonGia;
        private NumericUpDown numDonGia;
        private Button btnThemSP;
        private Button btnXoaSP;
        private DataGridView dgvChiTiet;
        private Label lblTongTienText;
        private Label lblTongTien;
        private Button btnXacNhan;
        private Button btnHuy;
    }
}
