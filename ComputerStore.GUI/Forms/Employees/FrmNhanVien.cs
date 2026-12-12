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

            LoadData();
            ClearInputs();
        }

        private void LoadData(string keyword = "")
        {
            try
            {
                dgvNhanVien.DataSource = nhanVienBLL.Search(keyword);

                SetHeader("MaNhanVien", "Mã NV");
                SetHeader("HoTen", "Họ tên");
                SetHeader("GioiTinh", "Giới tính");
                SetHeader("NgaySinh", "Ngày sinh");
                SetHeader("SoDienThoai", "Số điện thoại");
                SetHeader("Email", "Email");
                SetHeader("DiaChi", "Địa chỉ");
                SetHeader("NgayVaoLam", "Ngày vào làm");
                SetHeader("TrangThai", "Trạng thái");
                SetHeader("NgayTao", "Ngày tạo");

                SetColumnFormat("NgaySinh", "dd/MM/yyyy");
                SetColumnFormat("NgayVaoLam", "dd/MM/yyyy");
                SetColumnFormat("NgayTao", "dd/MM/yyyy HH:mm");

                dgvNhanVien.ClearSelection();
            }
            catch (Exception ex)
            {
                ShowError("Không tải được danh sách nhân viên: " + ex.Message);
            }
        }

        private void SetHeader(string columnName, string headerText)
        {
            DataGridViewColumn? col = dgvNhanVien.Columns[columnName];
            if (col != null)
            {
                col.HeaderText = headerText;
            }
        }

        private void SetColumnFormat(string columnName, string format)
        {
            DataGridViewColumn? col = dgvNhanVien.Columns[columnName];
            if (col != null)
            {
                col.DefaultCellStyle.Format = format;
            }
        }

        private NhanVienDTO ReadInputs()
        {
            int maNhanVien = 0;
            int.TryParse(txtMa.Text, out maNhanVien);

            NhanVienDTO nv = new NhanVienDTO();
            nv.MaNhanVien = maNhanVien;
            nv.HoTen = txtHoTen.Text;
            nv.GioiTinh = cboGioiTinh.SelectedItem != null ? cboGioiTinh.SelectedItem.ToString() : "Khac";
            nv.NgaySinh = dtpNgaySinh.Checked ? dtpNgaySinh.Value.Date : null;
            nv.SoDienThoai = txtSdt.Text;
            nv.Email = txtEmail.Text;
            nv.DiaChi = txtDiaChi.Text;
            nv.NgayVaoLam = dtpNgayVaoLam.Checked ? dtpNgayVaoLam.Value.Date : null;
            nv.TrangThai = cboTrangThai.SelectedIndex == 1 ? 0 : 1;

            return nv;
        }

        private void ClearInputs()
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

            ClearAccountInputs();
            grpTaiKhoan.Enabled = false;

            dgvNhanVien.ClearSelection();
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            txtHoTen.Focus();
        }

        private void ClearAccountInputs()
        {
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboVaiTro.SelectedIndex = 0;
            cboTrangThaiTK.SelectedIndex = 0;
        }

        private void LoadAccountForEmployee(int maNhanVien)
        {
            ClearAccountInputs();
            grpTaiKhoan.Enabled = true;

            try
            {
                TaiKhoanDTO? tk = taiKhoanBLL.GetByMaNhanVien(maNhanVien);
                if (tk != null)
                {
                    txtTenDangNhap.Text = tk.TenDangNhap;
                    cboVaiTro.SelectedItem = tk.VaiTro;
                    cboTrangThaiTK.SelectedIndex = tk.TrangThai == 1 ? 0 : 1;
                }
            }
            catch (Exception ex)
            {
                ShowError("Không tải được tài khoản nhân viên: " + ex.Message);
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

            if (nv.NgaySinh.HasValue)
            {
                dtpNgaySinh.Value = nv.NgaySinh.Value;
                dtpNgaySinh.Checked = true;
            }
            else
            {
                dtpNgaySinh.Checked = false;
            }

            txtSdt.Text = nv.SoDienThoai ?? string.Empty;
            txtEmail.Text = nv.Email ?? string.Empty;
            txtDiaChi.Text = nv.DiaChi ?? string.Empty;

            if (nv.NgayVaoLam.HasValue)
            {
                dtpNgayVaoLam.Value = nv.NgayVaoLam.Value;
                dtpNgayVaoLam.Checked = true;
            }
            else
            {
                dtpNgayVaoLam.Checked = false;
            }

            cboTrangThai.SelectedIndex = nv.TrangThai == 1 ? 0 : 1;

            LoadAccountForEmployee(nv.MaNhanVien);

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
                NhanVienDTO nv = ReadInputs();
                nv.MaNhanVien = 0;

                bool ok = nhanVienBLL.Insert(nv, out string message);
                if (!ok)
                {
                    MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData(txtTimKiem.Text);
                ClearInputs();
            }
            catch (Exception ex)
            {
                ShowError("Lỗi thêm nhân viên: " + ex.Message);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            try
            {
                NhanVienDTO nv = ReadInputs();

                // Chặn Admin tự chuyển chính mình sang "Đã nghỉ việc"
                if (currentMaNhanVien > 0 && nv.MaNhanVien == currentMaNhanVien && nv.TrangThai == 0)
                {
                    MessageBox.Show("Không thể chuyển trạng thái 'Đã nghỉ việc' cho tài khoản đang đăng nhập.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool ok = nhanVienBLL.Update(nv, out string message);
                if (!ok)
                {
                    MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData(txtTimKiem.Text);
                ClearInputs();
            }
            catch (Exception ex)
            {
                ShowError("Lỗi cập nhật nhân viên: " + ex.Message);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMa.Text, out int maNhanVien) || maNhanVien <= 0)
                return;

            if (currentMaNhanVien > 0 && maNhanVien == currentMaNhanVien)
            {
                MessageBox.Show("Không thể xóa nhân viên đang đăng nhập.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                bool ok = nhanVienBLL.Delete(maNhanVien, out string message);
                if (!ok)
                {
                    MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData(txtTimKiem.Text);
                ClearInputs();
            }
            catch (Exception ex)
            {
                ShowError("Lỗi xóa nhân viên: " + ex.Message);
            }
        }

        private void btnLuuTaiKhoan_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMa.Text, out int maNhanVien) || maNhanVien <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần cấp/cập nhật tài khoản.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string vaiTro = cboVaiTro.SelectedItem != null ? cboVaiTro.SelectedItem.ToString()! : "NhanVien";
                int trangThai = cboTrangThaiTK.SelectedIndex == 0 ? 1 : 0;

                // Chặn Admin tự khóa hoặc tự hạ quyền tài khoản đang đăng nhập
                if (currentMaNhanVien > 0 && maNhanVien == currentMaNhanVien)
                {
                    if (trangThai == 0)
                    {
                        MessageBox.Show("Không thể tự khóa tài khoản đang đăng nhập.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (vaiTro != "Admin")
                    {
                        MessageBox.Show("Không thể tự hạ quyền tài khoản Quản trị viên đang đăng nhập.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                bool ok = taiKhoanBLL.SaveAccount(
                    maNhanVien,
                    txtTenDangNhap.Text,
                    txtMatKhau.Text,
                    vaiTro,
                    trangThai,
                    out string message);

                if (!ok)
                {
                    MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMatKhau.Clear();
            }
            catch (Exception ex)
            {
                ShowError("Lỗi lưu tài khoản: " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LoadData();
            ClearInputs();
        }

        private void btnTimKiem_Click(object? sender, EventArgs e)
        {
            LoadData(txtTimKiem.Text);
            ClearInputs();
        }

        private void txtTimKiem_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnTimKiem_Click(sender, e);
            }
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
