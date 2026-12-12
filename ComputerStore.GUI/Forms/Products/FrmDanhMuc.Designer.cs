namespace ComputerStore.GUI.Forms.Products
{
    partial class FrmDanhMuc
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
            grpTimKiem = new GroupBox();
            btnTaiLai = new Button();
            btnTimKiem = new Button();
            txtSearch = new TextBox();
            lblTimKiem = new Label();
            lblMaDM = new Label();
            txtId = new TextBox();
            lblTenDM = new Label();
            txtName = new TextBox();
            lblMoTa = new Label();
            txtDescription = new TextBox();
            grpThongTin = new GroupBox();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            grid = new DataGridView();
            pnlThongKe = new Panel();
            btnDong = new Button();
            lblDangChon = new Label();
            lblDangChonText = new Label();
            lblTongSP = new Label();
            lblTongDMText = new Label();
            grpTimKiem.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            pnlThongKe.SuspendLayout();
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
            grpTimKiem.Size = new Size(1237, 66);
            grpTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpTimKiem.TabIndex = 0;
            grpTimKiem.TabStop = false;
            grpTimKiem.Text = "Tìm kiếm danh mục";
            // 
            // btnTaiLai
            // 
            btnTaiLai.Location = new Point(603, 20);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new Size(94, 29);
            btnTaiLai.TabIndex = 3;
            btnTaiLai.Text = "Tải lại";
            btnTaiLai.UseVisualStyleBackColor = true;
            btnTaiLai.Click += BtnTaiLai_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(469, 20);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(94, 29);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "Tìm kiếm ";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += BtnTimKiem_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(98, 20);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(303, 27);
            txtSearch.TabIndex = 1;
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
            // lblMaDM
            // 
            lblMaDM.AutoSize = true;
            lblMaDM.Location = new Point(22, 23);
            lblMaDM.Name = "lblMaDM";
            lblMaDM.Size = new Size(102, 20);
            lblMaDM.TabIndex = 0;
            lblMaDM.Text = "Mã danh mục:";
            // 
            // txtId
            // 
            txtId.Location = new Point(135, 20);
            txtId.MaxLength = 10;
            txtId.Name = "txtId";
            txtId.Size = new Size(372, 27);
            txtId.TabIndex = 1;
            // 
            // lblTenDM
            // 
            lblTenDM.AutoSize = true;
            lblTenDM.Location = new Point(527, 23);
            lblTenDM.Name = "lblTenDM";
            lblTenDM.Size = new Size(108, 20);
            lblTenDM.TabIndex = 2;
            lblTenDM.Text = "Tên danh mục :";
            // 
            // txtName
            // 
            txtName.Location = new Point(641, 23);
            txtName.Name = "txtName";
            txtName.Size = new Size(574, 27);
            txtName.TabIndex = 9;
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.Location = new Point(22, 67);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(55, 20);
            lblMoTa.TabIndex = 12;
            lblMoTa.Text = "Mô tả :";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(135, 67);
            txtDescription.MaxLength = 255;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(585, 27);
            txtDescription.TabIndex = 13;
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(txtDescription);
            grpThongTin.Controls.Add(lblMoTa);
            grpThongTin.Controls.Add(txtName);
            grpThongTin.Controls.Add(lblTenDM);
            grpThongTin.Controls.Add(txtId);
            grpThongTin.Controls.Add(lblMaDM);
            grpThongTin.Location = new Point(12, 84);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(1237, 112);
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.TabIndex = 8;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin danh mục";
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(1121, 67);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 29);
            btnLamMoi.TabIndex = 17;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += BtnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(1002, 67);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 16;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += Delete_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(885, 67);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 15;
            btnSua.Text = "Sửa ";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += Update_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(758, 67);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 14;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += Add_Click;
            // 
            // dataGridView1
            // 
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            grid.Location = new Point(12, 202);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersWidth = 51;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(1237, 417);
            grid.TabIndex = 9;
            grid.SelectionChanged += Grid_SelectionChanged;
            // 
            // pnlThongKe
            // 
            pnlThongKe.Controls.Add(btnDong);
            pnlThongKe.Controls.Add(lblDangChon);
            pnlThongKe.Controls.Add(lblDangChonText);
            pnlThongKe.Controls.Add(lblTongSP);
            pnlThongKe.Controls.Add(lblTongDMText);
            pnlThongKe.Location = new Point(12, 636);
            pnlThongKe.Name = "pnlThongKe";
            pnlThongKe.Size = new Size(1237, 49);
            pnlThongKe.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlThongKe.TabIndex = 10;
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
            // lblDangChon
            // 
            lblDangChon.AutoSize = true;
            lblDangChon.ForeColor = Color.DimGray;
            lblDangChon.Location = new Point(341, 14);
            lblDangChon.Name = "lblDangChon";
            lblDangChon.Size = new Size(15, 20);
            lblDangChon.TabIndex = 4;
            lblDangChon.Text = "-";
            // 
            // lblDangChonText
            // 
            lblDangChonText.AutoSize = true;
            lblDangChonText.Location = new Point(251, 14);
            lblDangChonText.Name = "lblDangChonText";
            lblDangChonText.Size = new Size(84, 20);
            lblDangChonText.TabIndex = 3;
            lblDangChonText.Text = "Đang chọn:";
            // 
            // lblTongSP
            // 
            lblTongSP.AutoSize = true;
            lblTongSP.Font = new Font("Segoe UI", 9F);
            lblTongSP.ForeColor = SystemColors.MenuHighlight;
            lblTongSP.Location = new Point(126, 14);
            lblTongSP.Name = "lblTongSP";
            lblTongSP.Size = new Size(86, 20);
            lblTongSP.TabIndex = 1;
            lblTongSP.Text = "0 danh mục";
            // 
            // lblTongDMText
            // 
            lblTongDMText.AutoSize = true;
            lblTongDMText.Location = new Point(6, 14);
            lblTongDMText.Name = "lblTongDMText";
            lblTongDMText.Size = new Size(115, 20);
            lblTongDMText.TabIndex = 0;
            lblTongDMText.Text = "Tổng danh mục:";
            // 
            // FrmDanhMuc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1261, 699);
            Controls.Add(pnlThongKe);
            Controls.Add(grid);
            Controls.Add(grpThongTin);
            Controls.Add(grpTimKiem);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmDanhMuc";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý danh mục";
            Load += FrmDanhMuc_Load;
            grpTimKiem.ResumeLayout(false);
            grpTimKiem.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            pnlThongKe.ResumeLayout(false);
            pnlThongKe.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpTimKiem;
        private Button btnTaiLai;
        private Button btnTimKiem;
        private TextBox txtSearch;
        private Label lblTimKiem;
        private Label lblMaDM;
        private TextBox txtId;
        private Label lblTenDM;
        private TextBox txtName;
        private Label lblMoTa;
        private TextBox txtDescription;
        private GroupBox grpThongTin;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private DataGridView grid;
        private Panel pnlThongKe;
        private Button btnDong;
        private Label lblDangChon;
        private Label lblDangChonText;
        private Label lblTongSP;
        private Label lblTongDMText;
    }
}
