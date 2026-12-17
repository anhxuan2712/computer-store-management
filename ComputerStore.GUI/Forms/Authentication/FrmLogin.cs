using System;
using System.Windows.Forms;
using ComputerStore.BLL.Services;
using ComputerStore.DTO.Entities;

namespace ComputerStore.GUI.Forms.Authentication
{
    public partial class FrmLogin : Form
    {
        private readonly TaiKhoanBLL taiKhoanBLL = new TaiKhoanBLL();
        private readonly NhanVienBLL nhanVienBLL = new NhanVienBLL();

        public TaiKhoanDTO? LoggedInAccount { get; private set; }
        public NhanVienDTO? LoggedInEmployee { get; private set; }

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object? sender, EventArgs e)
        {
            txtTenDangNhap.Focus();
        }

        private void chkHienMatKhau_CheckedChanged(object? sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        private void btnDangNhap_Click(object? sender, EventArgs e)
        {
            try
            {
                TaiKhoanDTO? tk = taiKhoanBLL.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text, out string thongBao);
                if (tk == null)
                {
                    MessageBox.Show(thongBao, "ÄÄƒng nháº­p tháº¥t báº¡i", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                    return;
                }

                LoggedInAccount = tk;
                LoggedInEmployee = nhanVienBLL.LayTheoMa(tk.MaNhanVien);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lá»—i káº¿t ná»‘i: " + ex.Message, "Lá»—i", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
