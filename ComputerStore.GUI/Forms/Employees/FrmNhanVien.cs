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
            cboTrangThai.Items.Add("Đang làm việc");
            cboTrangThai.Items.Add("Đã nghỉ việc");

            cboVaiTro.Items.Clear();
            cboVaiTro.Items.Add("NhanVien");
            cboVaiTro.Items.Add("Admin");

            cboTrangThaiTK.Items.Clear();
            cboTrangThaiTK.Items.Add("Hoạt động");
            cboTrangThaiTK.Items.Add("Bị khóa");

            TaiDanhSach("");
            XoaTrangONhap();
        }

        // Tải danh sách nhân viên lên bảng DataGridView
        private void TaiDanhSach(string tuKhoa)
        {
            try
            {
                dgvNhanVien.DataSource = nhanVienBLL.TimKiem(tuKhoa);
                dgvNhanVien.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        // Lấy dữ liệu từ các ô nhập trên Form tạo thành 1 NhanVienDTO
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

        // Xóa trắng các ô nhập để sẵn sàng thêm mới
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

        // Khi click chọn 1 dòng nhân viên trên bảng -> đổ thông tin lên các ô nhập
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

            // Tải tài khoản của nhân viên đó sang khung bên phải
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

        // Hiển thị cột TrangThai dạng chữ dễ đọc (1 -> Đang làm, 0 -> Đã nghỉ)
        private void dgvNhanVien_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvNhanVien.Columns[e.ColumnIndex].Name == "TrangThai" && e.Value != null)
            {
                if (Convert.ToInt32(e.Value) == 1) e.Value = "Đang làm";
                else e.Value = "Đã nghỉ";
                e.FormattingApplied = true;
            }
        }

        // Nút Thêm nhân viên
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
                MessageBox.Show("Không thể thêm (có thể bị trùng SĐT/Email): " + ex.Message);
            }
        }

        // Nút Sửa nhân viên
        private void btnSua_Click(object? sender, EventArgs e)
        {
            try
            {
                NhanVienDTO nv = DocDuLieuNhap();

                if (maNhanVienDangNhap > 0 && nv.MaNhanVien == maNhanVienDangNhap && nv.TrangThai == 0)
                {
                    MessageBox.Show("Không thể tự chuyển sang 'Đã nghỉ việc' cho tài khoản đang đăng nhập!");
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
                MessageBox.Show("Không thể sửa (có thể bị trùng SĐT/Email): " + ex.Message);
            }
        }

        // Nút Xóa nhân viên
        private void btnXoa_Click(object? sender, EventArgs e)
        {
            int ma = 0;
            int.TryParse(txtMa.Text, out ma);
            if (ma <= 0) return;

            if (maNhanVienDangNhap > 0 && ma == maNhanVienDangNhap)
            {
                MessageBox.Show("Không thể tự xóa nhân viên đang đăng nhập!");
                return;
            }

            DialogResult hoi = MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo);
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
                MessageBox.Show("Không thể xóa vì nhân viên này đã có tài khoản hoặc hóa đơn liên quan!");
            }
        }

        // Nút Lưu tài khoản (cấp mới hoặc cập nhật tài khoản cho nhân viên đang chọn)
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
                    MessageBox.Show("Không thể tự khóa hoặc tự hạ quyền Admin đang đăng nhập!");
                    return;
                }

                bool ok = taiKhoanBLL.LuuTaiKhoan(ma, txtTenDangNhap.Text, txtMatKhau.Text, vaiTro, trangThai, out string thongBao);
                MessageBox.Show(thongBao);

                if (ok) txtMatKhau.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể lưu tài khoản (có thể trùng tên đăng nhập): " + ex.Message);
            }
        }

        // Nút Làm mới
        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            txtTimKiem.Clear();
            TaiDanhSach("");
            XoaTrangONhap();
        }

        // Nút Tìm kiếm
        private void btnTimKiem_Click(object? sender, EventArgs e)
        {
            TaiDanhSach(txtTimKiem.Text);
            XoaTrangONhap();
        }

        // Nhấn Enter trong ô tìm kiếm
        private void txtTimKiem_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnTimKiem_Click(sender, e);
            }
        }
    }
}
