using System.Collections.Generic;
using ComputerStore.DAL.Repositories;
using ComputerStore.DTO.Entities;

namespace ComputerStore.BLL.Services
{
    public class NhanVienBLL
    {
        private readonly NhanVienDAL nhanVienDAL = new NhanVienDAL();

        // 1. Lấy tất cả nhân viên
        public List<NhanVienDTO> LayTatCa()
        {
            return nhanVienDAL.LayTatCa();
        }

        // 2. Tìm kiếm nhân viên (nếu ô tìm kiếm trống thì lấy tất cả)
        public List<NhanVienDTO> TimKiem(string tuKhoa)
        {
            tuKhoa = tuKhoa.Trim();
            if (tuKhoa == "")
            {
                return nhanVienDAL.LayTatCa();
            }
            return nhanVienDAL.TimKiem(tuKhoa);
        }

        // 3. Lấy 1 nhân viên theo mã
        public NhanVienDTO? LayTheoMa(int maNhanVien)
        {
            return nhanVienDAL.LayTheoMa(maNhanVien);
        }

        // 4. Thêm nhân viên mới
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

        // 5. Cập nhật nhân viên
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

        // 6. Xóa nhân viên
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

        // Xóa khoảng trắng thừa; ô SĐT/Email/Địa chỉ để trống thì đổi thành null để không lỗi UNIQUE trong MySQL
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
