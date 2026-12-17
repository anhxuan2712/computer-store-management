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

        public static string BamMatKhau(string matKhau)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(matKhau));
            return Convert.ToHexString(bytes).ToLower();
        }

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

            NhanVienDTO? nv = nhanVienDAL.LayTheoMa(tk.MaNhanVien);
            if (nv == null || nv.TrangThai != 1)
            {
                thongBao = "Nhân viên của tài khoản này đã nghỉ việc.";
                return null;
            }

            thongBao = "Đăng nhập thành công!";
            return tk;
        }

        public TaiKhoanDTO? LayTheoMaNhanVien(int maNhanVien)
        {
            return taiKhoanDAL.LayTheoMaNhanVien(maNhanVien);
        }

        public bool LuuTaiKhoan(int maNhanVien, string tenDangNhap, string matKhau, string vaiTro, int trangThai, out string thongBao)
        {
            tenDangNhap = tenDangNhap.Trim();

            if (tenDangNhap == "")
            {
                thongBao = "Tên đăng nhập không được để trống.";
                return false;
            }

            TaiKhoanDTO? taiKhoanCu = taiKhoanDAL.LayTheoMaNhanVien(maNhanVien);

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
