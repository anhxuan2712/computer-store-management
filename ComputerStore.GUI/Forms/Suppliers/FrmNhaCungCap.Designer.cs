namespace ComputerStore.GUI.Forms.Suppliers
{
    partial class FrmNhaCungCap
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            grpTimKiem = new GroupBox();
            lblTimKiem = new Label();
            txtSearch = new TextBox();
            btnTimKiem = new Button();
            btnTaiLai = new Button();
            grpThongTin = new GroupBox();
            lblTenNhaCungCap = new Label();
            txtName = new TextBox();
            lblSoDienThoai = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblDiaChi = new Label();
            txtAddress = new TextBox();
            lblTrangThai = new Label();
            cboStatus = new ComboBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            grid = new DataGridView();
            grpTimKiem.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();
            // 
            // grpTimKiem
            // 
            grpTimKiem.Controls.Add(btnTaiLai);
            grpTimKiem.Controls.Add(btnTimKiem);
            grpTimKiem.Controls.Add(txtSearch);
            grpTimKiem.Controls.Add(lblTimKiem);
            grpTimKiem.Location = new Point(12, 12);
            grpTimKiem.Name = "grpTimKiem";
            grpTimKiem.Size = new Size(1076, 66);
            grpTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpTimKiem.TabIndex = 0;
            grpTimKiem.TabStop = false;
            grpTimKiem.Text = "Tìm kiếm nhà cung cấp";
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(19, 23);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(73, 20);
            lblTimKiem.TabIndex = 0;
            lblTimKiem.Text = "Tìm kiếm:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(98, 20);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(430, 27);
            txtSearch.TabIndex = 1;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(544, 19);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(105, 29);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += BtnTimKiem_Click;
            // 
            // btnTaiLai
            // 
            btnTaiLai.Location = new Point(665, 19);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new Size(94, 29);
            btnTaiLai.TabIndex = 3;
            btnTaiLai.Text = "Tải lại";
            btnTaiLai.UseVisualStyleBackColor = true;
            btnTaiLai.Click += BtnTaiLai_Click;
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(cboStatus);
            grpThongTin.Controls.Add(lblTrangThai);
            grpThongTin.Controls.Add(txtAddress);
            grpThongTin.Controls.Add(lblDiaChi);
            grpThongTin.Controls.Add(txtEmail);
            grpThongTin.Controls.Add(lblEmail);
            grpThongTin.Controls.Add(txtPhone);
            grpThongTin.Controls.Add(lblSoDienThoai);
            grpThongTin.Controls.Add(txtName);
            grpThongTin.Controls.Add(lblTenNhaCungCap);
            grpThongTin.Location = new Point(12, 84);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(1076, 190);
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.TabIndex = 1;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin nhà cung cấp";
            // 
            // lblTenNhaCungCap
            // 
            lblTenNhaCungCap.AutoSize = true;
            lblTenNhaCungCap.Location = new Point(19, 32);
            lblTenNhaCungCap.Name = "lblTenNhaCungCap";
            lblTenNhaCungCap.Size = new Size(127, 20);
            lblTenNhaCungCap.TabIndex = 0;
            lblTenNhaCungCap.Text = "Tên nhà cung cấp *";
            // 
            // txtName
            // 
            txtName.Location = new Point(155, 28);
            txtName.MaxLength = 150;
            txtName.Name = "txtName";
            txtName.Size = new Size(340, 27);
            txtName.TabIndex = 1;
            // 
            // lblSoDienThoai
            // 
            lblSoDienThoai.AutoSize = true;
            lblSoDienThoai.Location = new Point(520, 32);
            lblSoDienThoai.Name = "lblSoDienThoai";
            lblSoDienThoai.Size = new Size(93, 20);
            lblSoDienThoai.TabIndex = 2;
            lblSoDienThoai.Text = "Số điện thoại";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(620, 28);
            txtPhone.MaxLength = 15;
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(190, 27);
            txtPhone.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(19, 76);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(46, 20);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(155, 72);
            txtEmail.MaxLength = 100;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(340, 27);
            txtEmail.TabIndex = 5;
            // 
            // lblDiaChi
            // 
            lblDiaChi.AutoSize = true;
            lblDiaChi.Location = new Point(520, 76);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Size = new Size(49, 20);
            lblDiaChi.TabIndex = 6;
            lblDiaChi.Text = "Địa chỉ";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(620, 72);
            txtAddress.MaxLength = 255;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(425, 27);
            txtAddress.TabIndex = 7;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(19, 120);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(70, 20);
            lblTrangThai.TabIndex = 8;
            lblTrangThai.Text = "Trạng thái";
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.FormattingEnabled = true;
            cboStatus.Items.AddRange(new object[] { "Hoạt động", "Ngừng hoạt động" });
            cboStatus.Location = new Point(155, 116);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(190, 28);
            cboStatus.TabIndex = 9;
            cboStatus.SelectedIndex = 0;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(520, 116);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(105, 32);
            btnThem.TabIndex = 10;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += Add_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(640, 116);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(105, 32);
            btnSua.TabIndex = 11;
            btnSua.Text = "Cập nhật";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += Update_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(760, 116);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(95, 32);
            btnXoa.TabIndex = 12;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += Delete_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(870, 116);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(105, 32);
            btnLamMoi.TabIndex = 13;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += BtnLamMoi_Click;
            // 
            // grid
            // 
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.Location = new Point(12, 282);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersWidth = 51;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(1076, 360);
            grid.TabIndex = 2;
            grid.SelectionChanged += Grid_SelectionChanged;
            // 
            // FrmNhaCungCap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 660);
            Controls.Add(grid);
            Controls.Add(grpThongTin);
            Controls.Add(grpTimKiem);
            MinimumSize = new Size(900, 600);
            Name = "FrmNhaCungCap";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý nhà cung cấp";
            Load += FrmNhaCungCap_Load;
            grpTimKiem.ResumeLayout(false);
            grpTimKiem.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
        }

        private GroupBox grpTimKiem;
        private Label lblTimKiem;
        private TextBox txtSearch;
        private Button btnTimKiem;
        private Button btnTaiLai;
        private GroupBox grpThongTin;
        private Label lblTenNhaCungCap;
        private TextBox txtName;
        private Label lblSoDienThoai;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblDiaChi;
        private TextBox txtAddress;
        private Label lblTrangThai;
        private ComboBox cboStatus;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private DataGridView grid;
    }
}
