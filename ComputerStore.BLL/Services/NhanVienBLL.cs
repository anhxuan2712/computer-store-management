using System.Collections.Generic;
using ComputerStore.DAL.Repositories;
using ComputerStore.DTO.Entities;

namespace ComputerStore.BLL.Services
{
    public class NhanVienBLL
    {
        private readonly NhanVienDAL nhanVienDAL = new NhanVienDAL();

        public List<NhanVienDTO> LayTatCa()
        {
            return nhanVienDAL.LayTatCa();
        }

        public List<NhanVienDTO> TimKiem(string tuKhoa)
        {
            tuKhoa = tuKhoa.Trim();
            if (tuKhoa == "")
            {
                return nhanVienDAL.LayTatCa();
            }
            return nhanVienDAL.TimKiem(tuKhoa);
        }

        public NhanVienDTO? LayTheoMa(int maNhanVien)
        {
            return nhanVienDAL.LayTheoMa(maNhanVien);
        }

        public bool Them(NhanVienDTO nv, out string thongBao)
        {
            ChuanHoa(nv);

            if (nv.HoTen == "")
            {
                thongBao = "Há» tÃªn nhÃ¢n viÃªn khÃ´ng Ä‘Æ°á»£c Ä‘á»ƒ trá»‘ng.";
                return false;
            }

            nhanVienDAL.Them(nv);
            thongBao = "ThÃªm nhÃ¢n viÃªn thÃ nh cÃ´ng.";
            return true;
        }

        public bool CapNhat(NhanVienDTO nv, out string thongBao)
        {
            ChuanHoa(nv);

            if (nv.MaNhanVien <= 0)
            {
                thongBao = "Vui lÃ²ng chá»n nhÃ¢n viÃªn cáº§n sá»­a.";
                return false;
            }

            if (nv.HoTen == "")
            {
                thongBao = "Há» tÃªn nhÃ¢n viÃªn khÃ´ng Ä‘Æ°á»£c Ä‘á»ƒ trá»‘ng.";
                return false;
            }

            nhanVienDAL.CapNhat(nv);
            thongBao = "Cáº­p nháº­t nhÃ¢n viÃªn thÃ nh cÃ´ng.";
            return true;
        }

        public bool Xoa(int maNhanVien, out string thongBao)
        {
            if (maNhanVien <= 0)
            {
                thongBao = "Vui lÃ²ng chá»n nhÃ¢n viÃªn cáº§n xÃ³a.";
                return false;
            }

            nhanVienDAL.Xoa(maNhanVien);
            thongBao = "XÃ³a nhÃ¢n viÃªn thÃ nh cÃ´ng.";
            return true;
        }

        private void ChuanHoa(NhanVienDTO nv)
        {
            nv.HoTen = nv.HoTen.Trim();
            if (string.IsNullOrWhiteSpace(nv.SoDienThoai)) nv.SoDienThoai = null;
            else nv.SoDienThoai = nv.SoDienThoai.Trim();

            if (string.IsNullOrWhiteSpace(nv.Email)) nv.Email = null;
            else nv.Email = nv.Email.Trim();

            if (string.IsNullOrWhiteSpace(nv.DiaChi)) nv.DiaChi = null;
            else nv.DiaChi = nv.DiaChi.Trim();
        }
    }
}
