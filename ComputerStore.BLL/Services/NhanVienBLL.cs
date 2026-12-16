using System;
using System.Collections.Generic;
using ComputerStore.DAL.Repositories;
using ComputerStore.DTO.Entities;

namespace ComputerStore.BLL.Services
{
    public class NhanVienBLL
    {
        private readonly NhanVienDAL nhanVienDAL;

        public NhanVienBLL()
        {
            nhanVienDAL = new NhanVienDAL();
        }

        // 1. LAY DANH SACH NHAN VIEN
        public List<NhanVienDTO> LayTatCa()
        {
            return nhanVienDAL.LayTatCa();
        }

        // 2. TIM KIEM NHAN VIEN
        public List<NhanVienDTO> TimKiem(string keyword)
        {
            keyword = keyword == null ? string.Empty : keyword.Trim();
            if (keyword.Length == 0)
            {
                return nhanVienDAL.LayTatCa();
            }

            return nhanVienDAL.TimKiem(keyword);
        }

        // 3. TIM NHAN VIEN THEO MA
        public NhanVienDTO? LayTheoMa(int id)
        {
            if (id <= 0)
                return null;

            return nhanVienDAL.LayTheoMa(id);
        }

        // 4. THEM NHAN VIEN
        public bool Them(NhanVienDTO nhanVien, out string message)
        {
            if (!KiemTraHopLe(nhanVien, out message))
                return false;

            if (!nhanVienDAL.Them(nhanVien))
            {
                message = "Không thể thêm nhân viên.";
                return false;
            }

            message = $"Đã thêm nhân viên mã {nhanVien.MaNhanVien}.";
            return true;
        }

        // 5. CAP NHAT NHAN VIEN
        public bool CapNhat(NhanVienDTO nhanVien, out string message)
        {
            if (nhanVien == null || nhanVien.MaNhanVien <= 0)
            {
                message = "Vui lòng chọn nhân viên cần sửa.";
                return false;
            }

            if (!KiemTraHopLe(nhanVien, out message))
                return false;

            if (!nhanVienDAL.CapNhat(nhanVien))
            {
                message = "Không tìm thấy nhân viên để cập nhật.";
                return false;
            }

            message = "Cập nhật nhân viên thành công.";
            return true;
        }

        // 6. XOA NHAN VIEN
        public bool Xoa(int id, out string message)
        {
            if (id <= 0)
            {
                message = "Vui lòng chọn nhân viên cần xóa.";
                return false;
            }

            if (nhanVienDAL.CoDuLieuLienQuan(id))
            {
                message = "Nhân viên đã có tài khoản hoặc chứng từ liên quan, không thể xóa. Hãy chuyển trạng thái sang 'Đã nghỉ việc'.";
                return false;
            }

            if (!nhanVienDAL.Xoa(id))
            {
                message = "Không tìm thấy nhân viên để xóa.";
                return false;
            }

            message = "Đã xóa nhân viên.";
            return true;
        }

        // 7. KIEM TRA DU LIEU NHAN VIEN
        private bool KiemTraHopLe(NhanVienDTO nhanVien, out string message)
        {
            if (nhanVien == null)
            {
                message = "Thông tin nhân viên không hợp lệ.";
                return false;
            }

            // Chuẩn hóa dữ liệu: xóa khoảng trắng thừa, chuỗi rỗng đổi thành null cho các cột không bắt buộc
            nhanVien.HoTen = nhanVien.HoTen == null ? string.Empty : nhanVien.HoTen.Trim();
            nhanVien.GioiTinh = string.IsNullOrWhiteSpace(nhanVien.GioiTinh) ? "Khac" : nhanVien.GioiTinh.Trim();
            nhanVien.SoDienThoai = string.IsNullOrWhiteSpace(nhanVien.SoDienThoai) ? null : nhanVien.SoDienThoai.Trim();
            nhanVien.Email = string.IsNullOrWhiteSpace(nhanVien.Email) ? null : nhanVien.Email.Trim();
            nhanVien.DiaChi = string.IsNullOrWhiteSpace(nhanVien.DiaChi) ? null : nhanVien.DiaChi.Trim();

            if (nhanVien.HoTen.Length == 0)
            {
                message = "Họ tên nhân viên không được để trống.";
                return false;
            }

            if (nhanVien.HoTen.Length > 100)
            {
                message = "Họ tên nhân viên không được vượt quá 100 ký tự.";
                return false;
            }

            if (nhanVien.GioiTinh != "Nam" && nhanVien.GioiTinh != "Nu" && nhanVien.GioiTinh != "Khac")
            {
                message = "Giới tính chỉ được chọn Nam, Nu hoặc Khac.";
                return false;
            }

            if (nhanVien.NgaySinh.HasValue && nhanVien.NgaySinh.Value.Date > DateTime.Today)
            {
                message = "Ngày sinh không được lớn hơn ngày hiện tại.";
                return false;
            }

            if (nhanVien.SoDienThoai != null)
            {
                if (!KiemTraSoDienThoaiHopLe(nhanVien.SoDienThoai))
                {
                    message = "Số điện thoại phải bắt đầu bằng 0 và gồm 10-11 chữ số.";
                    return false;
                }

                if (nhanVienDAL.KiemTraTrungSoDienThoai(nhanVien.SoDienThoai, nhanVien.MaNhanVien))
                {
                    message = "Số điện thoại này đã thuộc về nhân viên khác.";
                    return false;
                }
            }

            if (nhanVien.Email != null)
            {
                if (nhanVien.Email.Length > 100)
                {
                    message = "Email không được vượt quá 100 ký tự.";
                    return false;
                }

                if (!KiemTraEmailHopLe(nhanVien.Email))
                {
                    message = "Email không đúng định dạng.";
                    return false;
                }

                if (nhanVienDAL.KiemTraTrungEmail(nhanVien.Email, nhanVien.MaNhanVien))
                {
                    message = "Email này đã thuộc về nhân viên khác.";
                    return false;
                }
            }

            if (nhanVien.DiaChi != null && nhanVien.DiaChi.Length > 255)
            {
                message = "Địa chỉ không được vượt quá 255 ký tự.";
                return false;
            }

            if (nhanVien.TrangThai != 0 && nhanVien.TrangThai != 1)
            {
                message = "Trạng thái chỉ được nhận 0 (Đã nghỉ) hoặc 1 (Đang làm).";
                return false;
            }

            message = string.Empty;
            return true;
        }

        // Kiểm tra SĐT Việt Nam: bắt đầu bằng '0', dài 10-11 ký tự và toàn bộ là chữ số
        private bool KiemTraSoDienThoaiHopLe(string sdt)
        {
            if (sdt.Length < 10 || sdt.Length > 11)
                return false;

            if (sdt[0] != '0')
                return false;

            foreach (char c in sdt)
            {
                if (!char.IsDigit(c))
                    return false;
            }

            return true;
        }

        // Kiểm tra Email cơ bản: không có khoảng trắng, có 1 dấu '@' và có dấu '.' phía sau '@'
        private bool KiemTraEmailHopLe(string email)
        {
            if (email.Contains(' '))
                return false;

            int atIndex = email.IndexOf('@');
            int lastAtIndex = email.LastIndexOf('@');
            if (atIndex <= 0 || atIndex != lastAtIndex)
                return false;

            int dotIndex = email.IndexOf('.', atIndex + 1);
            if (dotIndex <= atIndex + 1 || dotIndex >= email.Length - 1)
                return false;

            return true;
        }
    }
}
