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
                thongBao = "Họ tên nhân viên không được để trống.";
                return false;
            }

            nhanVienDAL.Them(nv);
            thongBao = "Thêm nhân viên thành công.";
            return true;
        }

        public bool CapNhat(NhanVienDTO nv, out string thongBao)
        {
            ChuanHoa(nv);

            if (nv.MaNhanVien <= 0)
            {
                thongBao = "Vui lòng chọn nhân viên cần sửa.";
                return false;
            }

            if (nv.HoTen == "")
            {
                thongBao = "Họ tên nhân viên không được để trống.";
                return false;
            }

            nhanVienDAL.CapNhat(nv);
            thongBao = "Cập nhật nhân viên thành công.";
            return true;
        }

        public bool Xoa(int maNhanVien, out string thongBao)
        {
            if (maNhanVien <= 0)
            {
                thongBao = "Vui lòng chọn nhân viên cần xóa.";
                return false;
            }

            nhanVienDAL.Xoa(maNhanVien);
            thongBao = "Xóa nhân viên thành công.";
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
