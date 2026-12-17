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
        private Form? formDangMo;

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
            if (currentEmployee != null)
            {
                tenHienThi = currentEmployee.HoTen;
            }

            string vaiTro = "Nhân viên";
            if (currentAccount.VaiTro == "Admin")
            {
                vaiTro = "Quản trị viên";
            }

            lblUserInfo.Text = "Xin chào: " + tenHienThi + " (" + vaiTro + ")";
            lblThongTinPhien.Text = "Tài khoản: " + currentAccount.TenDangNhap + " | Nhân viên: " + tenHienThi + " | Vai trò: " + vaiTro;

            // Phân quyền: chỉ Admin mới thấy nút Nhân viên
            if (currentAccount.VaiTro != "Admin")
            {
                btnNhanVien.Visible = false;
            }

            HienTrangChu();
        }

        // Hiện màn hình Trang chủ
        private void HienTrangChu()
        {
            if (formDangMo != null)
            {
                formDangMo.Close();
                formDangMo = null;
            }
            pnlHome.Visible = true;
            pnlHome.BringToFront();
        }

        // Nhúng Form con vào khung pnlContent ở giữa màn hình
        private void MoFormCon(Form formCon)
        {
            if (formDangMo != null)
            {
                formDangMo.Close();
            }

            pnlHome.Visible = false;
            formDangMo = formCon;

            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(formCon);
            formCon.BringToFront();
            formCon.Show();
        }

        private void btnTrangChu_Click(object? sender, EventArgs e)
        {
            HienTrangChu();
        }

        private void btnBanHang_Click(object? sender, EventArgs e)
        {
            FrmBanHang frm = new FrmBanHang();
            frm.MaNhanVien = currentAccount.MaNhanVien;
            if (currentEmployee != null)
            {
                frm.TenNhanVien = currentEmployee.HoTen;
            }
            MoFormCon(frm);
        }

        private void btnNhapHang_Click(object? sender, EventArgs e)
        {
            FrmNhapHang frm = new FrmNhapHang();
            frm.MaNhanVien = currentAccount.MaNhanVien;
            if (currentEmployee != null)
            {
                frm.TenNhanVien = currentEmployee.HoTen;
            }
            MoFormCon(frm);
        }

        private void btnKhachHang_Click(object? sender, EventArgs e)
        {
            MoFormCon(new FrmKhachHang());
        }

        private void btnSanPham_Click(object? sender, EventArgs e)
        {
            MoFormCon(new FrmSanPham());
        }

        private void btnDanhMuc_Click(object? sender, EventArgs e)
        {
            MoFormCon(new FrmDanhMuc());
        }

        private void btnNhaCungCap_Click(object? sender, EventArgs e)
        {
            MoFormCon(new FrmNhaCungCap());
        }

        private void btnNhanVien_Click(object? sender, EventArgs e)
        {
            MoFormCon(new FrmNhanVien(currentAccount.MaNhanVien));
        }

        private void btnDangXuat_Click(object? sender, EventArgs e)
        {
            DialogResult hoi = MessageBox.Show("Bạn có muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hoi == DialogResult.Yes)
            {
                IsLogout = true;
                Close();
            }
        }
    }
}
