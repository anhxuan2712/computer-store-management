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

            string vaiTro = "NhÃ¢n viÃªn";
            if (currentAccount.VaiTro == "Admin")
            {
                vaiTro = "Quáº£n trá»‹ viÃªn";
            }

            lblUserInfo.Text = "Xin chÃ o: " + tenHienThi + " (" + vaiTro + ")";
            lblThongTinPhien.Text = "TÃ i khoáº£n: " + currentAccount.TenDangNhap + " | NhÃ¢n viÃªn: " + tenHienThi + " | Vai trÃ²: " + vaiTro;

            if (currentAccount.VaiTro != "Admin")
            {
                btnNhanVien.Visible = false;
            }

            HienTrangChu();
        }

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
            DialogResult hoi = MessageBox.Show("Báº¡n cÃ³ muá»‘n Ä‘Äƒng xuáº¥t?", "XÃ¡c nháº­n", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hoi == DialogResult.Yes)
            {
                IsLogout = true;
                Close();
            }
        }
    }
}
