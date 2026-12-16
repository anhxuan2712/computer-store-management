using System;
using System.Drawing;
using System.Windows.Forms;
using ComputerStore.DTO.Entities;
using ComputerStore.GUI.Forms.Customers;
using ComputerStore.GUI.Forms.Employees;
using ComputerStore.GUI.Forms.Products;
using ComputerStore.GUI.Forms.Suppliers;
using ComputerStore.GUI.Forms.Transactions;

namespace ComputerStore.GUI.Forms.Main
{
    public partial class FrmMain : Form
    {
        private readonly TaiKhoanDTO currentAccount;
        private readonly NhanVienDTO? currentEmployee;
        private readonly Font menuFontRegular = new Font("Segoe UI", 10F, FontStyle.Regular);
        private readonly Font menuFontBold = new Font("Segoe UI", 10F, FontStyle.Bold);

        private Form? activeForm;
        private Button? activeButton;

        public bool IsLogout { get; private set; }

        public FrmMain(TaiKhoanDTO account, NhanVienDTO? employee = null)
        {
            currentAccount = account;
            currentEmployee = employee;
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
        }

        private void FrmMain_Load(object? sender, EventArgs e)
        {
            string tenHienThi = currentAccount.TenDangNhap;
            if (currentEmployee != null && !string.IsNullOrWhiteSpace(currentEmployee.HoTen))
            {
                tenHienThi = currentEmployee.HoTen;
            }

            string vaiTroText = currentAccount.VaiTro == "Admin" ? "Quản trị viên" : "Nhân viên";

            lblUserInfo.Text = $"Xin chào: {tenHienThi} ({vaiTroText})";
            lblThongTinPhien.Text =
                $"Tài khoản: {currentAccount.TenDangNhap}   |   " +
                $"Nhân viên: {tenHienThi}   |   " +
                $"Vai trò: {vaiTroText}";

            // Phân quyền: chỉ Admin mới được quản lý nhân viên và tài khoản
            bool isAdmin = string.Equals(currentAccount.VaiTro, "Admin", StringComparison.OrdinalIgnoreCase);
            btnNhanVien.Visible = isAdmin;

            HienTrangChu();
        }

        private void HienTrangChu()
        {
            DongFormDangMo();
            pnlHome.Visible = true;
            pnlHome.BringToFront();
            ToMauNutDangChon(btnTrangChu);
            Text = "Quản lý cửa hàng máy tính - Trang chủ";
        }

        private void MoFormCon(Form childForm, Button senderButton, string title)
        {
            DongFormDangMo();
            pnlHome.Visible = false;

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.MinimumSize = Size.Empty;
            childForm.Dock = DockStyle.Fill;
            childForm.FormClosed += FormCon_DaDong;

            pnlContent.Controls.Add(childForm);
            childForm.BringToFront();
            childForm.Show();

            ToMauNutDangChon(senderButton);
            Text = $"Quản lý cửa hàng máy tính - {title}";
        }

        // Nếu Form con tự đóng (ví dụ bấm nút Đóng trên FrmSanPham/FrmDanhMuc) thì tự quay về Trang chủ
        private void FormCon_DaDong(object? sender, FormClosedEventArgs e)
        {
            if (activeForm == sender && !IsDisposed)
            {
                activeForm = null;
                HienTrangChu();
            }
        }

        private void DongFormDangMo()
        {
            if (activeForm != null)
            {
                Form closingForm = activeForm;
                activeForm = null;
                closingForm.FormClosed -= FormCon_DaDong;
                closingForm.Close();
                closingForm.Dispose();
            }
        }

        private void ToMauNutDangChon(Button btn)
        {
            if (activeButton != null)
            {
                activeButton.BackColor = Color.FromArgb(240, 244, 248);
                activeButton.ForeColor = Color.FromArgb(30, 41, 59);
                activeButton.Font = menuFontRegular;
            }

            activeButton = btn;
            activeButton.BackColor = Color.FromArgb(31, 78, 121);
            activeButton.ForeColor = Color.White;
            activeButton.Font = menuFontBold;
        }

        private void btnTrangChu_Click(object? sender, EventArgs e)
        {
            HienTrangChu();
        }

        private void btnBanHang_Click(object? sender, EventArgs e)
        {
            FrmBanHang frm = new FrmBanHang();
            frm.MaNhanVien = currentAccount.MaNhanVien;
            frm.TenNhanVien = currentEmployee != null ? currentEmployee.HoTen : null;
            MoFormCon(frm, btnBanHang, "Bán hàng");
        }

        private void btnNhapHang_Click(object? sender, EventArgs e)
        {
            FrmNhapHang frm = new FrmNhapHang();
            frm.MaNhanVien = currentAccount.MaNhanVien;
            frm.TenNhanVien = currentEmployee != null ? currentEmployee.HoTen : null;
            MoFormCon(frm, btnNhapHang, "Nhập hàng");
        }

        private void btnKhachHang_Click(object? sender, EventArgs e)
        {
            MoFormCon(new FrmKhachHang(), btnKhachHang, "Quản lý khách hàng");
        }

        private void btnSanPham_Click(object? sender, EventArgs e)
        {
            MoFormCon(new FrmSanPham(), btnSanPham, "Quản lý sản phẩm");
        }

        private void btnDanhMuc_Click(object? sender, EventArgs e)
        {
            MoFormCon(new FrmDanhMuc(), btnDanhMuc, "Quản lý danh mục");
        }

        private void btnNhaCungCap_Click(object? sender, EventArgs e)
        {
            MoFormCon(new FrmNhaCungCap(), btnNhaCungCap, "Quản lý nhà cung cấp");
        }

        private void btnNhanVien_Click(object? sender, EventArgs e)
        {
            FrmNhanVien frm = new FrmNhanVien(currentAccount.MaNhanVien);
            MoFormCon(frm, btnNhanVien, "Quản lý nhân viên");
        }

        private void btnDangXuat_Click(object? sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "Bạn có muốn đăng xuất khỏi hệ thống?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            IsLogout = true;
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            DongFormDangMo();
            menuFontRegular.Dispose();
            menuFontBold.Dispose();
            base.OnFormClosed(e);
        }
    }
}
