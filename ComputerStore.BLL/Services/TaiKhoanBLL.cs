using System;
using System.Security.Cryptography;
using System.Text;
using ComputerStore.DAL.Repositories;
using ComputerStore.DTO.Entities;

namespace ComputerStore.BLL.Services
{
    public class TaiKhoanBLL
    {
        private readonly TaiKhoanDAL taiKhoanDAL = new TaiKhoanDAL();
        private readonly NhanVienDAL nhanVienDAL = new NhanVienDAL();

        // 1. Băm mật khẩu sang SHA-256 (khớp với hàm SHA2('123456', 256) trong MySQL)
        public static string BamMatKhau(string matKhau)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(matKhau));
            return Convert.ToHexString(bytes).ToLower();
        }

        // 2. Đăng nhập: thành công trả về TaiKhoanDTO, thất bại trả về null kèm thông báo
        public TaiKhoanDTO? DangNhap(string tenDangNhap, string matKhau, out string thongBao)
        {
            tenDangNhap = tenDangNhap.Trim();

            if (tenDangNhap == "" || matKhau == "")
            {
                thongBao = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return null;
            }

            TaiKhoanDTO? tk = taiKhoanDAL.LayTheoTenDangNhap(tenDangNhap);
            if (tk == null)
            {
                thongBao = "Tên đăng nhập hoặc mật khẩu không đúng.";
                return null;
            }

            string matKhauDaBam = BamMatKhau(matKhau);
            if (tk.MatKhau.ToLower() != matKhauDaBam)
            {
                thongBao = "Tên đăng nhập hoặc mật khẩu không đúng.";
                return null;
            }

            if (tk.TrangThai != 1)
            {
                thongBao = "Tài khoản này đang bị khóa.";
                return null;
            }

            // Kiểm tra nhân viên còn làm việc không (nếu đã nghỉ việc thì chặn đăng nhập)
            NhanVienDTO? nv = nhanVienDAL.LayTheoMa(tk.MaNhanVien);
            if (nv == null || nv.TrangThai != 1)
            {
                thongBao = "Nhân viên của tài khoản này đã nghỉ việc.";
                return null;
            }

            thongBao = "Đăng nhập thành công!";
            return tk;
        }

        // 3. Lấy tài khoản của 1 nhân viên
        public TaiKhoanDTO? LayTheoMaNhanVien(int maNhanVien)
        {
            return taiKhoanDAL.LayTheoMaNhanVien(maNhanVien);
        }

        // 4. Cấp mới hoặc cập nhật tài khoản cho nhân viên
        public bool LuuTaiKhoan(int maNhanVien, string tenDangNhap, string matKhau, string vaiTro, int trangThai, out string thongBao)
        {
            tenDangNhap = tenDangNhap.Trim();

            if (tenDangNhap == "")
            {
                thongBao = "Tên đăng nhập không được để trống.";
                return false;
            }

            TaiKhoanDTO? taiKhoanCu = taiKhoanDAL.LayTheoMaNhanVien(maNhanVien);

            // Trường hợp 1: Nhân viên chưa có tài khoản -> Thêm mới
            if (taiKhoanCu == null)
            {
                if (matKhau.Length < 6)
                {
                    thongBao = "Mật khẩu phải có ít nhất 6 ký tự.";
                    return false;
                }

                TaiKhoanDTO tkMoi = new TaiKhoanDTO();
                tkMoi.MaNhanVien = maNhanVien;
                tkMoi.TenDangNhap = tenDangNhap;
                tkMoi.MatKhau = BamMatKhau(matKhau);
                tkMoi.VaiTro = vaiTro;
                tkMoi.TrangThai = trangThai;

                taiKhoanDAL.Them(tkMoi);
                thongBao = "Đã tạo tài khoản thành công.";
                return true;
            }

            // Trường hợp 2: Nhân viên đã có tài khoản -> Cập nhật
            bool coDoiMatKhau = false;
            if (matKhau != "")
            {
                if (matKhau.Length < 6)
                {
                    thongBao = "Mật khẩu mới phải có ít nhất 6 ký tự.";
                    return false;
                }
                coDoiMatKhau = true;
                taiKhoanCu.MatKhau = BamMatKhau(matKhau);
            }

            taiKhoanCu.TenDangNhap = tenDangNhap;
            taiKhoanCu.VaiTro = vaiTro;
            taiKhoanCu.TrangThai = trangThai;

            taiKhoanDAL.CapNhat(taiKhoanCu, coDoiMatKhau);
            thongBao = "Đã cập nhật tài khoản thành công.";
            return true;
        }
    }
}
