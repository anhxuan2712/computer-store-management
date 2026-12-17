using System;
using System.Windows.Forms;
using ComputerStore.BLL.Services;
using ComputerStore.DTO.Entities;

namespace ComputerStore.GUI.Forms.Employees
{
    public partial class FrmNhanVien : Form
    {
        private readonly NhanVienBLL nhanVienBLL = new NhanVienBLL();
        private readonly TaiKhoanBLL taiKhoanBLL = new TaiKhoanBLL();
        private readonly int maNhanVienDangNhap;

        public FrmNhanVien()
        {
            InitializeComponent();
        }

        public FrmNhanVien(int maDangNhap)
        {
            maNhanVienDangNhap = maDangNhap;
            InitializeComponent();
        }

        private void FrmNhanVien_Load(object? sender, EventArgs e)
        {
            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.Add("Nam");
            cboGioiTinh.Items.Add("Nu");
            cboGioiTinh.Items.Add("Khac");

            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Äang lÃ m viá»‡c");
            cboTrangThai.Items.Add("ÄÃ£ nghá»‰ viá»‡c");

            cboVaiTro.Items.Clear();
            cboVaiTro.Items.Add("NhanVien");
            cboVaiTro.Items.Add("Admin");

            cboTrangThaiTK.Items.Clear();
            cboTrangThaiTK.Items.Add("Hoáº¡t Ä‘á»™ng");
            cboTrangThaiTK.Items.Add("Bá»‹ khÃ³a");

            TaiDanhSach("");
            XoaTrangONhap();
        }

        private void TaiDanhSach(string tuKhoa)
        {
            try
            {
                dgvNhanVien.DataSource = nhanVienBLL.TimKiem(tuKhoa);
                dgvNhanVien.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lá»—i táº£i dá»¯ liá»‡u: " + ex.Message);
            }
        }

        private NhanVienDTO DocDuLieuNhap()
        {
            int ma = 0;
            int.TryParse(txtMa.Text, out ma);

            NhanVienDTO nv = new NhanVienDTO();
            nv.MaNhanVien = ma;
            nv.HoTen = txtHoTen.Text;
            nv.GioiTinh = cboGioiTinh.Text;
            nv.SoDienThoai = txtSdt.Text;
            nv.Email = txtEmail.Text;
            nv.DiaChi = txtDiaChi.Text;

            if (dtpNgaySinh.Checked) nv.NgaySinh = dtpNgaySinh.Value.Date;
            else nv.NgaySinh = null;

            if (dtpNgayVaoLam.Checked) nv.NgayVaoLam = dtpNgayVaoLam.Value.Date;
            else nv.NgayVaoLam = null;

            if (cboTrangThai.SelectedIndex == 1) nv.TrangThai = 0;
            else nv.TrangThai = 1;

            return nv;
        }

        private void XoaTrangONhap()
        {
            txtMa.Clear();
            txtHoTen.Clear();
            txtSdt.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();
            cboGioiTinh.SelectedIndex = 0;
            cboTrangThai.SelectedIndex = 0;
            dtpNgaySinh.Checked = false;
            dtpNgayVaoLam.Value = DateTime.Today;
            dtpNgayVaoLam.Checked = true;

            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboVaiTro.SelectedIndex = 0;
            cboTrangThaiTK.SelectedIndex = 0;
            grpTaiKhoan.Enabled = false;

            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            dgvNhanVien.ClearSelection();
        }

        private void dgvNhanVien_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null || !dgvNhanVien.CurrentRow.Selected)
                return;

            NhanVienDTO? nv = dgvNhanVien.CurrentRow.DataBoundItem as NhanVienDTO;
            if (nv == null)
                return;

            txtMa.Text = nv.MaNhanVien.ToString();
            txtHoTen.Text = nv.HoTen;
            cboGioiTinh.Text = nv.GioiTinh == null ? "Khac" : nv.GioiTinh;
            txtSdt.Text = nv.SoDienThoai == null ? "" : nv.SoDienThoai;
            txtEmail.Text = nv.Email == null ? "" : nv.Email;
            txtDiaChi.Text = nv.DiaChi == null ? "" : nv.DiaChi;

            if (nv.NgaySinh != null)
            {
                dtpNgaySinh.Value = nv.NgaySinh.Value;
                dtpNgaySinh.Checked = true;
            }
            else dtpNgaySinh.Checked = false;

            if (nv.NgayVaoLam != null)
            {
                dtpNgayVaoLam.Value = nv.NgayVaoLam.Value;
                dtpNgayVaoLam.Checked = true;
            }
            else dtpNgayVaoLam.Checked = false;

            cboTrangThai.SelectedIndex = nv.TrangThai == 1 ? 0 : 1;

            grpTaiKhoan.Enabled = true;
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboVaiTro.SelectedIndex = 0;
            cboTrangThaiTK.SelectedIndex = 0;

            TaiKhoanDTO? tk = taiKhoanBLL.LayTheoMaNhanVien(nv.MaNhanVien);
            if (tk != null)
            {
                txtTenDangNhap.Text = tk.TenDangNhap;
                cboVaiTro.Text = tk.VaiTro;
                cboTrangThaiTK.SelectedIndex = tk.TrangThai == 1 ? 0 : 1;
            }

            btnThem.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        private void dgvNhanVien_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvNhanVien.Columns[e.ColumnIndex].Name == "TrangThai" && e.Value != null)
            {
                if (Convert.ToInt32(e.Value) == 1) e.Value = "Äang lÃ m";
                else e.Value = "ÄÃ£ nghá»‰";
                e.FormattingApplied = true;
            }
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            try
            {
                NhanVienDTO nv = DocDuLieuNhap();
                bool ok = nhanVienBLL.Them(nv, out string thongBao);
                MessageBox.Show(thongBao);

                if (ok)
                {
                    TaiDanhSach(txtTimKiem.Text);
                    XoaTrangONhap();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("KhÃ´ng thá»ƒ thÃªm (cÃ³ thá»ƒ bá»‹ trÃ¹ng SÄT/Email): " + ex.Message);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            try
            {
                NhanVienDTO nv = DocDuLieuNhap();

                if (maNhanVienDangNhap > 0 && nv.MaNhanVien == maNhanVienDangNhap && nv.TrangThai == 0)
                {
                    MessageBox.Show("KhÃ´ng thá»ƒ tá»± chuyá»ƒn sang 'ÄÃ£ nghá»‰ viá»‡c' cho tÃ i khoáº£n Ä‘ang Ä‘Äƒng nháº­p!");
                    return;
                }

                bool ok = nhanVienBLL.CapNhat(nv, out string thongBao);
                MessageBox.Show(thongBao);

                if (ok)
                {
                    TaiDanhSach(txtTimKiem.Text);
                    XoaTrangONhap();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("KhÃ´ng thá»ƒ sá»­a (cÃ³ thá»ƒ bá»‹ trÃ¹ng SÄT/Email): " + ex.Message);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            int ma = 0;
            int.TryParse(txtMa.Text, out ma);
            if (ma <= 0) return;

            if (maNhanVienDangNhap > 0 && ma == maNhanVienDangNhap)
            {
                MessageBox.Show("KhÃ´ng thá»ƒ tá»± xÃ³a nhÃ¢n viÃªn Ä‘ang Ä‘Äƒng nháº­p!");
                return;
            }

            DialogResult hoi = MessageBox.Show("Báº¡n cÃ³ cháº¯c muá»‘n xÃ³a nhÃ¢n viÃªn nÃ y?", "XÃ¡c nháº­n", MessageBoxButtons.YesNo);
            if (hoi != DialogResult.Yes) return;

            try
            {
                bool ok = nhanVienBLL.Xoa(ma, out string thongBao);
                MessageBox.Show(thongBao);

                if (ok)
                {
                    TaiDanhSach(txtTimKiem.Text);
                    XoaTrangONhap();
                }
            }
            catch
            {
                MessageBox.Show("KhÃ´ng thá»ƒ xÃ³a vÃ¬ nhÃ¢n viÃªn nÃ y Ä‘Ã£ cÃ³ tÃ i khoáº£n hoáº·c hÃ³a Ä‘Æ¡n liÃªn quan!");
            }
        }

        private void btnLuuTaiKhoan_Click(object? sender, EventArgs e)
        {
            int ma = 0;
            int.TryParse(txtMa.Text, out ma);
            if (ma <= 0) return;

            try
            {
                string vaiTro = cboVaiTro.Text;
                int trangThai = cboTrangThaiTK.SelectedIndex == 0 ? 1 : 0;

                if (maNhanVienDangNhap > 0 && ma == maNhanVienDangNhap && (trangThai == 0 || vaiTro != "Admin"))
                {
                    MessageBox.Show("KhÃ´ng thá»ƒ tá»± khÃ³a hoáº·c tá»± háº¡ quyá»n Admin Ä‘ang Ä‘Äƒng nháº­p!");
                    return;
                }

                bool ok = taiKhoanBLL.LuuTaiKhoan(ma, txtTenDangNhap.Text, txtMatKhau.Text, vaiTro, trangThai, out string thongBao);
                MessageBox.Show(thongBao);

                if (ok) txtMatKhau.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("KhÃ´ng thá»ƒ lÆ°u tÃ i khoáº£n (cÃ³ thá»ƒ trÃ¹ng tÃªn Ä‘Äƒng nháº­p): " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            txtTimKiem.Clear();
            TaiDanhSach("");
            XoaTrangONhap();
        }

        private void btnTimKiem_Click(object? sender, EventArgs e)
        {
            TaiDanhSach(txtTimKiem.Text);
            XoaTrangONhap();
        }

        private void txtTimKiem_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnTimKiem_Click(sender, e);
            }
        }
    }
}
