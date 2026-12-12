namespace ComputerStore.GUI.Forms.Products
{
    partial class FrmSanPham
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
            components = new System.ComponentModel.Container();
            contextMenuStrip1 = new ContextMenuStrip(components);
            txtSearch = new TextBox();
            btnTimKiem = new Button();
            label1 = new Label();
            grpTimKiem = new GroupBox();
            label2 = new Label();
            lblTimKiem = new Label();
            btnTaiLai = new Button();
            grpThongTin = new GroupBox();
            lblTenSP = new Label();
            txtName = new TextBox();
            lblDanhMuc = new Label();
            cboCategory = new ComboBox();
            lblDonVi = new Label();
            txtUnit = new TextBox();
            lblGiaNhap = new Label();
            lblGiaBan = new Label();
            lblTrangThai = new Label();
            txtImportPrice = new TextBox();
            txtSalePrice = new TextBox();
            cboStatus = new ComboBox();
            lblMoTa = new Label();
            txtDescription = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            grid = new DataGridView();
            pnlThongKe = new Panel();
            lblTongSPText = new Label();
            lblTongSP = new Label();
            lblTongTonText = new Label();
            lblDangChonText = new Label();
            lblDangChon = new Label();
            lblTongTon = new Label();
            btnDong = new Button();
            grpTimKiem.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            pnlThongKe.SuspendLayout();
            SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(105, 20);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(465, 27);
            txtSearch.TabIndex = 1;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(576, 19);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(94, 29);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "Tìm kiếm ";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += BtnTimKiem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 23);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 3;
            // 
            // grpTimKiem
            // 
            grpTimKiem.Controls.Add(btnTaiLai);
            grpTimKiem.Controls.Add(lblTimKiem);
            grpTimKiem.Controls.Add(label1);
            grpTimKiem.Controls.Add(btnTimKiem);
            grpTimKiem.Controls.Add(txtSearch);
            grpTimKiem.Location = new Point(12, 12);
            grpTimKiem.Name = "grpTimKiem";
            grpTimKiem.Size = new Size(1256, 66);
            grpTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpTimKiem.TabIndex = 4;
            grpTimKiem.TabStop = false;
            grpTimKiem.Text = "Tìm kiếm sản phẩm ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(383, 148);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 5;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(22, 23);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(77, 20);
            lblTimKiem.TabIndex = 6;
            lblTimKiem.Text = "Tìm kiếm :";
            // 
            // btnTaiLai
            // 
            btnTaiLai.Location = new Point(676, 20);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new Size(94, 29);
            btnTaiLai.TabIndex = 6;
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
            grpThongTin.Controls.Add(txtDescription);
            grpThongTin.Controls.Add(lblMoTa);
            grpThongTin.Controls.Add(cboStatus);
            grpThongTin.Controls.Add(txtSalePrice);
            grpThongTin.Controls.Add(txtImportPrice);
            grpThongTin.Controls.Add(lblTrangThai);
            grpThongTin.Controls.Add(lblGiaBan);
            grpThongTin.Controls.Add(lblGiaNhap);
            grpThongTin.Controls.Add(txtUnit);
            grpThongTin.Controls.Add(lblDonVi);
            grpThongTin.Controls.Add(cboCategory);
            grpThongTin.Controls.Add(lblDanhMuc);
            grpThongTin.Controls.Add(txtName);
            grpThongTin.Controls.Add(lblTenSP);
            grpThongTin.Location = new Point(12, 84);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(1256, 158);
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.TabIndex = 6;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin sản phẩm ";
            // 
            // lblTenSP
            // 
            lblTenSP.AutoSize = true;
            lblTenSP.Location = new Point(22, 23);
            lblTenSP.Name = "lblTenSP";
            lblTenSP.Size = new Size(107, 20);
            lblTenSP.TabIndex = 0;
            lblTenSP.Text = "Tên sản phẩm :";
            // 
            // txtName
            // 
            txtName.Location = new Point(135, 20);
            txtName.MaxLength = 150;
            txtName.Name = "txtName";
            txtName.Size = new Size(372, 27);
            txtName.TabIndex = 1;
            // 
            // lblDanhMuc
            // 
            lblDanhMuc.AutoSize = true;
            lblDanhMuc.Location = new Point(527, 23);
            lblDanhMuc.Name = "lblDanhMuc";
            lblDanhMuc.Size = new Size(83, 20);
            lblDanhMuc.TabIndex = 2;
            lblDanhMuc.Text = "Danh mục :";
            // 
            // cboCategory
            // 
            cboCategory.FormattingEnabled = true;
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Location = new Point(616, 20);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(265, 28);
            cboCategory.TabIndex = 3;
            // 
            // lblDonVi
            // 
            lblDonVi.AutoSize = true;
            lblDonVi.Location = new Point(887, 23);
            lblDonVi.Name = "lblDonVi";
            lblDonVi.Size = new Size(88, 20);
            lblDonVi.TabIndex = 4;
            lblDonVi.Text = "Đơn vị tính :";
            // 
            // txtUnit
            // 
            txtUnit.Location = new Point(981, 16);
            txtUnit.MaxLength = 30;
            txtUnit.Name = "txtUnit";
            txtUnit.Size = new Size(269, 27);
            txtUnit.TabIndex = 5;
            // 
            // lblGiaNhap
            // 
            lblGiaNhap.AutoSize = true;
            lblGiaNhap.Location = new Point(22, 69);
            lblGiaNhap.Name = "lblGiaNhap";
            lblGiaNhap.Size = new Size(71, 20);
            lblGiaNhap.TabIndex = 6;
            lblGiaNhap.Text = "Giá nhập:";
            // 
            // lblGiaBan
            // 
            lblGiaBan.AutoSize = true;
            lblGiaBan.Location = new Point(371, 69);
            lblGiaBan.Name = "lblGiaBan";
            lblGiaBan.Size = new Size(67, 20);
            lblGiaBan.TabIndex = 7;
            lblGiaBan.Text = "Giá bán :";
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(620, 73);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(82, 20);
            lblTrangThai.TabIndex = 8;
            lblTrangThai.Text = "Trạng thái :";
            // 
            // txtImportPrice
            // 
            txtImportPrice.Location = new Point(135, 66);
            txtImportPrice.Name = "txtImportPrice";
            txtImportPrice.Size = new Size(196, 27);
            txtImportPrice.TabIndex = 9;
            // 
            // txtSalePrice
            // 
            txtSalePrice.Location = new Point(444, 67);
            txtSalePrice.Name = "txtSalePrice";
            txtSalePrice.Size = new Size(125, 27);
            txtSalePrice.TabIndex = 10;
            // 
            // cboStatus
            // 
            cboStatus.FormattingEnabled = true;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Location = new Point(708, 69);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(227, 28);
            cboStatus.TabIndex = 11;
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.Location = new Point(22, 119);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(55, 20);
            lblMoTa.TabIndex = 12;
            lblMoTa.Text = "Mô tả :";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(135, 116);
            txtDescription.MaxLength = 255;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(372, 27);
            txtDescription.TabIndex = 13;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(576, 115);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 14;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += Add_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(708, 114);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 15;
            btnSua.Text = "Sửa ";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += Update_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(841, 114);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 16;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += Delete_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(981, 115);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 29);
            btnLamMoi.TabIndex = 17;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += BtnLamMoi_Click;
            // 
            // grid
            // 
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.Location = new Point(6, 248);
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersWidth = 51;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(1256, 374);
            grid.TabIndex = 7;
            grid.SelectionChanged += Grid_SelectionChanged;
            // 
            // pnlThongKe
            // 
            pnlThongKe.Controls.Add(btnDong);
            pnlThongKe.Controls.Add(lblTongTon);
            pnlThongKe.Controls.Add(lblDangChon);
            pnlThongKe.Controls.Add(lblDangChonText);
            pnlThongKe.Controls.Add(lblTongTonText);
            pnlThongKe.Controls.Add(lblTongSP);
            pnlThongKe.Controls.Add(lblTongSPText);
            pnlThongKe.Location = new Point(6, 628);
            pnlThongKe.Name = "pnlThongKe";
            pnlThongKe.Size = new Size(1256, 49);
            pnlThongKe.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlThongKe.TabIndex = 8;
            // 
            // lblTongSPText
            // 
            lblTongSPText.AutoSize = true;
            lblTongSPText.Location = new Point(6, 14);
            lblTongSPText.Name = "lblTongSPText";
            lblTongSPText.Size = new Size(114, 20);
            lblTongSPText.TabIndex = 0;
            lblTongSPText.Text = "Tổng sản phảm:";
            // 
            // lblTongSP
            // 
            lblTongSP.AutoSize = true;
            lblTongSP.Font = new Font("Segoe UI", 9F);
            lblTongSP.ForeColor = SystemColors.MenuHighlight;
            lblTongSP.Location = new Point(126, 14);
            lblTongSP.Name = "lblTongSP";
            lblTongSP.Size = new Size(37, 20);
            lblTongSP.TabIndex = 1;
            lblTongSP.Text = "0 sản phẩm";
            // 
            // lblTongTonText
            // 
            lblTongTonText.AutoSize = true;
            lblTongTonText.Location = new Point(216, 14);
            lblTongTonText.Name = "lblTongTonText";
            lblTongTonText.Size = new Size(109, 20);
            lblTongTonText.TabIndex = 2;
            lblTongTonText.Text = "Tổng tồn kho:";
            // 
            // lblDangChonText
            // 
            lblDangChonText.AutoSize = true;
            lblDangChonText.Location = new Point(387, 14);
            lblDangChonText.Name = "lblDangChonText";
            lblDangChonText.Size = new Size(84, 20);
            lblDangChonText.TabIndex = 3;
            lblDangChonText.Text = "Đang chọn:";
            // 
            // lblDangChon
            // 
            lblDangChon.AutoSize = true;
            lblDangChon.ForeColor = Color.DimGray;
            lblDangChon.Location = new Point(477, 14);
            lblDangChon.Name = "lblDangChon";
            lblDangChon.Size = new Size(15, 20);
            lblDangChon.TabIndex = 4;
            lblDangChon.Text = "-";
            // 
            // lblTongTon
            // 
            lblTongTon.AutoSize = true;
            lblTongTon.ForeColor = SystemColors.MenuHighlight;
            lblTongTon.Location = new Point(331, 14);
            lblTongTon.Name = "lblTongTon";
            lblTongTon.Size = new Size(17, 20);
            lblTongTon.TabIndex = 5;
            lblTongTon.Text = "0";
            // 
            // btnDong
            // 
            btnDong.Location = new Point(1118, 10);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(94, 29);
            btnDong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDong.TabIndex = 6;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = true;
            btnDong.Click += btnDong_Click;
            // 
            // FrmSanPham
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 703);
            Controls.Add(pnlThongKe);
            Controls.Add(grid);
            Controls.Add(grpThongTin);
            Controls.Add(label2);
            Controls.Add(grpTimKiem);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmSanPham";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý sản phẩm";
            Load += FrmSanPham_Load;
            grpTimKiem.ResumeLayout(false);
            grpTimKiem.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            pnlThongKe.ResumeLayout(false);
            pnlThongKe.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ContextMenuStrip contextMenuStrip1;
        private TextBox txtSearch;
        private Button btnTimKiem;
        private Label label1;
        private GroupBox grpTimKiem;
        private Label label2;
        private Label lblTimKiem;
        private Button btnTaiLai;
        private GroupBox grpThongTin;
        private Label lblTenSP;
        private TextBox txtName;
        private Label lblDanhMuc;
        private ComboBox cboCategory;
        private TextBox txtUnit;
        private Label lblDonVi;
        private ComboBox cboStatus;
        private TextBox txtSalePrice;
        private TextBox txtImportPrice;
        private Label lblTrangThai;
        private Label lblGiaBan;
        private Label lblGiaNhap;
        private Button btnSua;
        private Button btnThem;
        private TextBox txtDescription;
        private Label lblMoTa;
        private Button btnLamMoi;
        private Button btnXoa;
        private DataGridView grid;
        private Panel pnlThongKe;
        private Button btnDong;
        private Label lblTongTon;
        private Label lblDangChon;
        private Label lblDangChonText;
        private Label lblTongTonText;
        private Label lblTongSP;
        private Label lblTongSPText;
    }
}
