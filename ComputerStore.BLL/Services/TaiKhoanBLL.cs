using System;
using System.Security.Cryptography;
using System.Text;
using ComputerStore.DAL.Repositories;
using ComputerStore.DTO.Entities;

namespace ComputerStore.BLL.Services
{
    public class TaiKhoanBLL
    {
        private readonly TaiKhoanDAL taiKhoanDAL;
        private readonly NhanVienDAL nhanVienDAL;

        public TaiKhoanBLL()
        {
            taiKhoanDAL = new TaiKhoanDAL();
            nhanVienDAL = new NhanVienDAL();
        }

        // 1. BAM MAT KHAU BANG SHA-256 (KHOP VOI HAM SHA2(..., 256) TRONG MYSQL)
        public static string BamMatKhau(string plainPassword)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(plainPassword));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }

        // 2. DANG NHAP HE THONG
        public bool DangNhap(
            string tenDangNhap,
            string matKhau,
            out TaiKhoanDTO? taiKhoan,
            out NhanVienDTO? nhanVien,
            out string message)
        {
            taiKhoan = null;
            nhanVien = null;

            tenDangNhap = tenDangNhap?.Trim() ?? string.Empty;
            matKhau = matKhau ?? string.Empty;

            if (tenDangNhap.Length == 0)
            {
                message = "Vui lòng nhập tên đăng nhập.";
                return false;
            }

            if (matKhau.Length == 0)
            {
                message = "Vui lòng nhập mật khẩu.";
                return false;
            }

            TaiKhoanDTO? tk = taiKhoanDAL.LayTheoTenDangNhap(tenDangNhap);
            if (tk == null)
            {
                message = "Tên đăng nhập hoặc mật khẩu không đúng.";
                return false;
            }

            string hashedInput = BamMatKhau(matKhau);
            if (!string.Equals(tk.MatKhau, hashedInput, StringComparison.OrdinalIgnoreCase))
            {
                message = "Tên đăng nhập hoặc mật khẩu không đúng.";
                return false;
            }

            if (tk.TrangThai != 1)
            {
                message = "Tài khoản này đang bị khóa. Vui lòng liên hệ quản trị viên.";
                return false;
            }

            NhanVienDTO? nv = nhanVienDAL.LayTheoMa(tk.MaNhanVien);
            if (nv == null || nv.TrangThai != 1)
            {
                message = "Nhân viên của tài khoản này đã ngừng làm việc.";
                return false;
            }

            taiKhoan = tk;
            nhanVien = nv;
            message = "Đăng nhập thành công.";
            return true;
        }

        // 3. LAY TAI KHOAN THEO MA NHAN VIEN
        public TaiKhoanDTO? LayTheoMaNhanVien(int maNhanVien)
        {
            if (maNhanVien <= 0)
                return null;

            return taiKhoanDAL.LayTheoMaNhanVien(maNhanVien);
        }

        // 4. CAP MOI HOAC CAP NHAT TAI KHOAN CHO NHAN VIEN
        public bool LuuTaiKhoan(
            int maNhanVien,
            string tenDangNhap,
            string matKhau,
            string vaiTro,
            int trangThai,
            out string message)
        {
            if (maNhanVien <= 0)
            {
                message = "Vui lòng chọn nhân viên cần cấp/cập nhật tài khoản.";
                return false;
            }

            tenDangNhap = tenDangNhap?.Trim() ?? string.Empty;
            matKhau = matKhau ?? string.Empty;
            vaiTro = vaiTro?.Trim() ?? "NhanVien";

            if (tenDangNhap.Length < 3 || tenDangNhap.Length > 50)
            {
                message = "Tên đăng nhập phải từ 3 đến 50 ký tự.";
                return false;
            }

            if (tenDangNhap.Contains(' '))
            {
                message = "Tên đăng nhập không được chứa khoảng trắng.";
                return false;
            }

            if (vaiTro != "Admin" && vaiTro != "NhanVien")
            {
                message = "Vai trò chỉ được chọn Admin hoặc NhanVien.";
                return false;
            }

            if (trangThai != 0 && trangThai != 1)
            {
                message = "Trạng thái tài khoản không hợp lệ.";
                return false;
            }

            TaiKhoanDTO? existing = taiKhoanDAL.LayTheoMaNhanVien(maNhanVien);
            int currentAccountId = existing?.MaTaiKhoan ?? 0;

            if (taiKhoanDAL.KiemTraTrungTenDangNhap(tenDangNhap, currentAccountId))
            {
                message = "Tên đăng nhập đã được sử dụng bởi nhân viên khác.";
                return false;
            }

            if (existing == null)
            {
                if (string.IsNullOrWhiteSpace(matKhau) || matKhau.Length < 6)
                {
                    message = "Mật khẩu tạo mới phải có ít nhất 6 ký tự và không chỉ chứa khoảng trắng.";
                    return false;
                }

                TaiKhoanDTO newAccount = new TaiKhoanDTO
                {
                    MaNhanVien = maNhanVien,
                    TenDangNhap = tenDangNhap,
                    MatKhau = BamMatKhau(matKhau),
                    VaiTro = vaiTro,
                    TrangThai = trangThai
                };

                taiKhoanDAL.Them(newAccount);
                message = "Đã tạo tài khoản cho nhân viên.";
                return true;
            }

            bool updatePassword = matKhau.Length > 0;
            if (updatePassword && (string.IsNullOrWhiteSpace(matKhau) || matKhau.Length < 6))
            {
                message = "Mật khẩu mới phải có ít nhất 6 ký tự và không chỉ chứa khoảng trắng.";
                return false;
            }

            existing.TenDangNhap = tenDangNhap;
            existing.VaiTro = vaiTro;
            existing.TrangThai = trangThai;
            if (updatePassword)
            {
                existing.MatKhau = BamMatKhau(matKhau);
            }

            taiKhoanDAL.CapNhat(existing, updatePassword);
            message = "Đã cập nhật tài khoản thành công.";
            return true;
        }
    }
}
