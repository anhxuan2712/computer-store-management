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
        private readonly int currentMaNhanVien;

        public FrmNhanVien() : this(0)
        {
        }

        public FrmNhanVien(int currentMaNhanVien)
        {
            this.currentMaNhanVien = currentMaNhanVien;
            InitializeComponent();
        }

        private void FrmNhanVien_Load(object? sender, EventArgs e)
        {
            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nu", "Khac" });

            cboTrangThai.Items.Clear();
            cboTrangThai.Items.AddRange(new object[] { "Đang làm việc", "Đã nghỉ việc" });

            cboVaiTro.Items.Clear();
            cboVaiTro.Items.AddRange(new object[] { "NhanVien", "Admin" });

            cboTrangThaiTK.Items.Clear();
            cboTrangThaiTK.Items.AddRange(new object[] { "Hoạt động", "Bị khóa" });

            TaiDanhSach();
            XoaTrangONhap();
        }

        private void TaiDanhSach(string keyword = "")
        {
            try
            {
                dgvNhanVien.DataSource = nhanVienBLL.TimKiem(keyword);

                CauHinhCot("MaNhanVien", "Mã NV");
                CauHinhCot("HoTen", "Họ tên");
                CauHinhCot("GioiTinh", "Giới tính");
                CauHinhCot("NgaySinh", "Ngày sinh", "dd/MM/yyyy");
                CauHinhCot("SoDienThoai", "Số điện thoại");
                CauHinhCot("Email", "Email");
                CauHinhCot("DiaChi", "Địa chỉ");
                CauHinhCot("NgayVaoLam", "Ngày vào làm", "dd/MM/yyyy");
                CauHinhCot("TrangThai", "Trạng thái");
                CauHinhCot("NgayTao", "Ngày tạo", "dd/MM/yyyy HH:mm");

                dgvNhanVien.ClearSelection();
            }
            catch (Exception ex)
            {
                HienLoi("Không tải được danh sách nhân viên: " + ex.Message);
            }
        }

        private void CauHinhCot(string tenCot, string tieuDe, string? dinhDang = null)
        {
            DataGridViewColumn? col = dgvNhanVien.Columns[tenCot];
            if (col == null)
                return;

            col.HeaderText = tieuDe;
            if (dinhDang != null)
                col.DefaultCellStyle.Format = dinhDang;
        }

        private void GanNgay(DateTimePicker dtp, DateTime? ngay)
        {
            if (ngay.HasValue)
            {
                dtp.Value = ngay.Value;
                dtp.Checked = true;
            }
            else
            {
                dtp.Checked = false;
            }
        }

        private NhanVienDTO DocDuLieuNhap()
        {
            int.TryParse(txtMa.Text, out int maNhanVien);

            return new NhanVienDTO
            {
                MaNhanVien = maNhanVien,
                HoTen = txtHoTen.Text,
                GioiTinh = cboGioiTinh.SelectedItem?.ToString() ?? "Khac",
                NgaySinh = dtpNgaySinh.Checked ? dtpNgaySinh.Value.Date : null,
                SoDienThoai = txtSdt.Text,
                Email = txtEmail.Text,
                DiaChi = txtDiaChi.Text,
                NgayVaoLam = dtpNgayVaoLam.Checked ? dtpNgayVaoLam.Value.Date : null,
                TrangThai = cboTrangThai.SelectedIndex == 1 ? 0 : 1
            };
        }

        private void XoaTrangONhap()
        {
            txtMa.Clear();
            txtHoTen.Clear();
            cboGioiTinh.SelectedIndex = 0;
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            dtpNgaySinh.Checked = false;
            txtSdt.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();
            dtpNgayVaoLam.Value = DateTime.Today;
            dtpNgayVaoLam.Checked = true;
            cboTrangThai.SelectedIndex = 0;

            XoaTrangOTaiKhoan();
            grpTaiKhoan.Enabled = false;

            dgvNhanVien.ClearSelection();
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            txtHoTen.Focus();
        }

        private void XoaTrangOTaiKhoan()
        {
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboVaiTro.SelectedIndex = 0;
            cboTrangThaiTK.SelectedIndex = 0;
        }

        private void TaiTaiKhoanNhanVien(int maNhanVien)
        {
            XoaTrangOTaiKhoan();
            grpTaiKhoan.Enabled = true;

            try
            {
                TaiKhoanDTO? tk = taiKhoanBLL.LayTheoMaNhanVien(maNhanVien);
                if (tk != null)
                {
                    txtTenDangNhap.Text = tk.TenDangNhap;
                    cboVaiTro.SelectedItem = tk.VaiTro;
                    cboTrangThaiTK.SelectedIndex = tk.TrangThai == 1 ? 0 : 1;
                }
            }
            catch (Exception ex)
            {
                HienLoi("Không tải được tài khoản nhân viên: " + ex.Message);
            }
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
            cboGioiTinh.SelectedItem = string.IsNullOrEmpty(nv.GioiTinh) ? "Khac" : nv.GioiTinh;
            GanNgay(dtpNgaySinh, nv.NgaySinh);
            txtSdt.Text = nv.SoDienThoai ?? string.Empty;
            txtEmail.Text = nv.Email ?? string.Empty;
            txtDiaChi.Text = nv.DiaChi ?? string.Empty;
            GanNgay(dtpNgayVaoLam, nv.NgayVaoLam);
            cboTrangThai.SelectedIndex = nv.TrangThai == 1 ? 0 : 1;

            TaiTaiKhoanNhanVien(nv.MaNhanVien);

            btnThem.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        private void dgvNhanVien_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvNhanVien.Columns[e.ColumnIndex].Name == "TrangThai" && e.Value != null)
            {
                int trangThai = Convert.ToInt32(e.Value);
                e.Value = trangThai == 1 ? "Đang làm" : "Đã nghỉ";
                e.FormattingApplied = true;
            }
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            try
            {
                NhanVienDTO nv = DocDuLieuNhap();
                nv.MaNhanVien = 0;

                bool ok = nhanVienBLL.Them(nv, out string message);
                XuLyKetQua(ok, message);
            }
            catch (Exception ex)
            {
                HienLoi("Lỗi thêm nhân viên: " + ex.Message);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            try
            {
                NhanVienDTO nv = DocDuLieuNhap();

                // Chặn Admin tự chuyển chính mình sang "Đã nghỉ việc"
                if (currentMaNhanVien > 0 && nv.MaNhanVien == currentMaNhanVien && nv.TrangThai == 0)
                {
                    HienCanhBao("Không thể chuyển trạng thái 'Đã nghỉ việc' cho tài khoản đang đăng nhập.");
                    return;
                }

                bool ok = nhanVienBLL.CapNhat(nv, out string message);
                XuLyKetQua(ok, message);
            }
            catch (Exception ex)
            {
                HienLoi("Lỗi cập nhật nhân viên: " + ex.Message);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMa.Text, out int maNhanVien) || maNhanVien <= 0)
                return;

            if (currentMaNhanVien > 0 && maNhanVien == currentMaNhanVien)
            {
                HienCanhBao("Không thể xóa nhân viên đang đăng nhập.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Xóa nhân viên {maNhanVien} - {txtHoTen.Text}?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                bool ok = nhanVienBLL.Xoa(maNhanVien, out string message);
                XuLyKetQua(ok, message);
            }
            catch (Exception ex)
            {
                HienLoi("Lỗi xóa nhân viên: " + ex.Message);
            }
        }

        private void btnLuuTaiKhoan_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMa.Text, out int maNhanVien) || maNhanVien <= 0)
            {
                HienCanhBao("Vui lòng chọn nhân viên cần cấp/cập nhật tài khoản.");
                return;
            }

            try
            {
                string vaiTro = cboVaiTro.SelectedItem?.ToString() ?? "NhanVien";
                int trangThai = cboTrangThaiTK.SelectedIndex == 0 ? 1 : 0;

                // Chặn Admin tự khóa hoặc tự hạ quyền tài khoản đang đăng nhập
                if (currentMaNhanVien > 0 && maNhanVien == currentMaNhanVien)
                {
                    if (trangThai == 0)
                    {
                        HienCanhBao("Không thể tự khóa tài khoản đang đăng nhập.");
                        return;
                    }
                    if (vaiTro != "Admin")
                    {
                        HienCanhBao("Không thể tự hạ quyền tài khoản Quản trị viên đang đăng nhập.");
                        return;
                    }
                }

                bool ok = taiKhoanBLL.LuuTaiKhoan(
                    maNhanVien,
                    txtTenDangNhap.Text,
                    txtMatKhau.Text,
                    vaiTro,
                    trangThai,
                    out string message);

                if (!ok)
                {
                    HienCanhBao(message);
                    return;
                }

                MessageBox.Show(message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMatKhau.Clear();
            }
            catch (Exception ex)
            {
                HienLoi("Lỗi lưu tài khoản: " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            txtTimKiem.Clear();
            TaiDanhSach();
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
                e.SuppressKeyPress = true;
                btnTimKiem_Click(sender, e);
            }
        }

        private void XuLyKetQua(bool ok, string message)
        {
            if (!ok)
            {
                HienCanhBao(message);
                return;
            }

            MessageBox.Show(message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            TaiDanhSach(txtTimKiem.Text);
            XoaTrangONhap();
        }

        private void HienCanhBao(string message)
        {
            MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void HienLoi(string message)
        {
            MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
