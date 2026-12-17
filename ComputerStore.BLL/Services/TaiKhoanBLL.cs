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
                thongBao = "Vui lÃ²ng nháº­p Ä‘áº§y Ä‘á»§ tÃªn Ä‘Äƒng nháº­p vÃ  máº­t kháº©u.";
                return null;
            }

            TaiKhoanDTO? tk = taiKhoanDAL.LayTheoTenDangNhap(tenDangNhap);
            if (tk == null)
            {
                thongBao = "TÃªn Ä‘Äƒng nháº­p hoáº·c máº­t kháº©u khÃ´ng Ä‘Ãºng.";
                return null;
            }

            string matKhauDaBam = BamMatKhau(matKhau);
            if (tk.MatKhau.ToLower() != matKhauDaBam)
            {
                thongBao = "TÃªn Ä‘Äƒng nháº­p hoáº·c máº­t kháº©u khÃ´ng Ä‘Ãºng.";
                return null;
            }

            if (tk.TrangThai != 1)
            {
                thongBao = "TÃ i khoáº£n nÃ y Ä‘ang bá»‹ khÃ³a.";
                return null;
            }

            NhanVienDTO? nv = nhanVienDAL.LayTheoMa(tk.MaNhanVien);
            if (nv == null || nv.TrangThai != 1)
            {
                thongBao = "NhÃ¢n viÃªn cá»§a tÃ i khoáº£n nÃ y Ä‘Ã£ nghá»‰ viá»‡c.";
                return null;
            }

            thongBao = "ÄÄƒng nháº­p thÃ nh cÃ´ng!";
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
                thongBao = "TÃªn Ä‘Äƒng nháº­p khÃ´ng Ä‘Æ°á»£c Ä‘á»ƒ trá»‘ng.";
                return false;
            }

            TaiKhoanDTO? taiKhoanCu = taiKhoanDAL.LayTheoMaNhanVien(maNhanVien);

            if (taiKhoanCu == null)
            {
                if (matKhau.Length < 6)
                {
                    thongBao = "Máº­t kháº©u pháº£i cÃ³ Ã­t nháº¥t 6 kÃ½ tá»±.";
                    return false;
                }

                TaiKhoanDTO tkMoi = new TaiKhoanDTO();
                tkMoi.MaNhanVien = maNhanVien;
                tkMoi.TenDangNhap = tenDangNhap;
                tkMoi.MatKhau = BamMatKhau(matKhau);
                tkMoi.VaiTro = vaiTro;
                tkMoi.TrangThai = trangThai;

                taiKhoanDAL.Them(tkMoi);
                thongBao = "ÄÃ£ táº¡o tÃ i khoáº£n thÃ nh cÃ´ng.";
                return true;
            }

            bool coDoiMatKhau = false;
            if (matKhau != "")
            {
                if (matKhau.Length < 6)
                {
                    thongBao = "Máº­t kháº©u má»›i pháº£i cÃ³ Ã­t nháº¥t 6 kÃ½ tá»±.";
                    return false;
                }
                coDoiMatKhau = true;
                taiKhoanCu.MatKhau = BamMatKhau(matKhau);
            }

            taiKhoanCu.TenDangNhap = tenDangNhap;
            taiKhoanCu.VaiTro = vaiTro;
            taiKhoanCu.TrangThai = trangThai;

            taiKhoanDAL.CapNhat(taiKhoanCu, coDoiMatKhau);
            thongBao = "ÄÃ£ cáº­p nháº­t tÃ i khoáº£n thÃ nh cÃ´ng.";
            return true;
        }
    }
}
