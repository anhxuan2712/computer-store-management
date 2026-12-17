using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using ComputerStore.DAL.Database;
using ComputerStore.DTO.Entities;

namespace ComputerStore.DAL.Repositories
{
    public class NhanVienDAL
    {
        private const string SelectSql =
            "SELECT MaNhanVien, HoTen, GioiTinh, NgaySinh, SoDienThoai, Email, DiaChi, NgayVaoLam, TrangThai, NgayTao FROM NhanVien";

        // 1. LẤY TẤT CẢ NHÂN VIÊN
        public List<NhanVienDTO> LayTatCa()
        {
            string sql = SelectSql + " ORDER BY MaNhanVien;";

            using MySqlConnection conn = DbConnection.GetConnection();
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            return DocDanhSach(cmd);
        }

        // 2. TÌM KIẾM NHÂN VIÊN THEO MÃ, HỌ TÊN, SĐT HOẶC EMAIL
        public List<NhanVienDTO> TimKiem(string tuKhoa)
        {
            string sql = SelectSql + @"
                WHERE CAST(MaNhanVien AS CHAR) = @Ma
                   OR HoTen LIKE @TuKhoa
                   OR SoDienThoai LIKE @TuKhoa
                   OR Email LIKE @TuKhoa
                ORDER BY MaNhanVien;";

            using MySqlConnection conn = DbConnection.GetConnection();
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Ma", tuKhoa);
            cmd.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");

            return DocDanhSach(cmd);
        }

        // 3. TÌM 1 NHÂN VIÊN THEO MÃ
        public NhanVienDTO? LayTheoMa(int maNhanVien)
        {
            string sql = SelectSql + " WHERE MaNhanVien = @MaNhanVien LIMIT 1;";

            using MySqlConnection conn = DbConnection.GetConnection();
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);

            List<NhanVienDTO> danhSach = DocDanhSach(cmd);
            if (danhSach.Count > 0)
            {
                return danhSach[0];
            }
            return null;
        }

        // 4. THÊM NHÂN VIÊN MỚI
        public bool Them(NhanVienDTO nv)
        {
            string sql = @"
                INSERT INTO NhanVien (HoTen, GioiTinh, NgaySinh, SoDienThoai, Email, DiaChi, NgayVaoLam, TrangThai)
                VALUES (@HoTen, @GioiTinh, @NgaySinh, @SoDienThoai, @Email, @DiaChi, @NgayVaoLam, @TrangThai);";

            using MySqlConnection conn = DbConnection.GetConnection();
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            ThemThamSo(cmd, nv);

            int soDongAnhHuong = cmd.ExecuteNonQuery();
            if (soDongAnhHuong > 0)
            {
                // Lấy mã tự tăng MySQL vừa sinh gán lại cho đối tượng nv
                nv.MaNhanVien = (int)cmd.LastInsertedId;
                return true;
            }
            return false;
        }

        // 5. CẬP NHẬT THÔNG TIN NHÂN VIÊN
        public bool CapNhat(NhanVienDTO nv)
        {
            string sql = @"
                UPDATE NhanVien
                SET HoTen = @HoTen,
                    GioiTinh = @GioiTinh,
                    NgaySinh = @NgaySinh,
                    SoDienThoai = @SoDienThoai,
                    Email = @Email,
                    DiaChi = @DiaChi,
                    NgayVaoLam = @NgayVaoLam,
                    TrangThai = @TrangThai
                WHERE MaNhanVien = @MaNhanVien;";

            using MySqlConnection conn = DbConnection.GetConnection();
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            ThemThamSo(cmd, nv);
            cmd.Parameters.AddWithValue("@MaNhanVien", nv.MaNhanVien);

            int soDongAnhHuong = cmd.ExecuteNonQuery();
            return soDongAnhHuong > 0;
        }

        // 6. XÓA NHÂN VIÊN
        public bool Xoa(int maNhanVien)
        {
            string sql = "DELETE FROM NhanVien WHERE MaNhanVien = @MaNhanVien;";

            using MySqlConnection conn = DbConnection.GetConnection();
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);

            int soDongAnhHuong = cmd.ExecuteNonQuery();
            return soDongAnhHuong > 0;
        }

        // 7. KIỂM TRA TRÙNG SỐ ĐIỆN THOẠI (bỏ qua chính nhân viên đang sửa)
        public bool KiemTraTrungSoDienThoai(string soDienThoai, int maNhanVienBoQua = 0)
        {
            string sql = "SELECT COUNT(*) FROM NhanVien WHERE SoDienThoai = @SoDienThoai AND MaNhanVien <> @MaNhanVien;";

            using MySqlConnection conn = DbConnection.GetConnection();
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@SoDienThoai", soDienThoai);
            cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVienBoQua);

            int soLuongTrung = Convert.ToInt32(cmd.ExecuteScalar());
            return soLuongTrung > 0;
        }

        // 8. KIỂM TRA TRÙNG EMAIL (bỏ qua chính nhân viên đang sửa)
        public bool KiemTraTrungEmail(string email, int maNhanVienBoQua = 0)
        {
            string sql = "SELECT COUNT(*) FROM NhanVien WHERE Email = @Email AND MaNhanVien <> @MaNhanVien;";

            using MySqlConnection conn = DbConnection.GetConnection();
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVienBoQua);

            int soLuongTrung = Convert.ToInt32(cmd.ExecuteScalar());
            return soLuongTrung > 0;
        }

        // 9. KIỂM TRA NHÂN VIÊN ĐÃ CÓ TÀI KHOẢN / PHIẾU NHẬP / HÓA ĐƠN CHƯA
        public bool CoDuLieuLienQuan(int maNhanVien)
        {
            string sql = @"
                SELECT (SELECT COUNT(*) FROM TaiKhoan WHERE MaNhanVien = @MaNhanVien)
                     + (SELECT COUNT(*) FROM PhieuNhap WHERE MaNhanVien = @MaNhanVien)
                     + (SELECT COUNT(*) FROM HoaDon WHERE MaNhanVien = @MaNhanVien);";

            using MySqlConnection conn = DbConnection.GetConnection();
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);

            int tongBanGhiLienQuan = Convert.ToInt32(cmd.ExecuteScalar());
            return tongBanGhiLienQuan > 0;
        }

        // HÀM PHỤ 1: ĐỌC TỪNG DÒNG TỪ MYSQL VÀ ĐỔ VÀO DANH SÁCH DTO
        private static List<NhanVienDTO> DocDanhSach(MySqlCommand cmd)
        {
            List<NhanVienDTO> danhSach = new List<NhanVienDTO>();

            using MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                NhanVienDTO nv = new NhanVienDTO();
                nv.MaNhanVien = reader.GetInt32("MaNhanVien");
                nv.HoTen = reader.GetString("HoTen");
                nv.GioiTinh = DocChuoiCoTheNull(reader, "GioiTinh");
                nv.NgaySinh = DocNgayCoTheNull(reader, "NgaySinh");
                nv.SoDienThoai = DocChuoiCoTheNull(reader, "SoDienThoai");
                nv.Email = DocChuoiCoTheNull(reader, "Email");
                nv.DiaChi = DocChuoiCoTheNull(reader, "DiaChi");
                nv.NgayVaoLam = DocNgayCoTheNull(reader, "NgayVaoLam");
                nv.TrangThai = reader.GetInt32("TrangThai");
                nv.NgayTao = reader.GetDateTime("NgayTao");

                danhSach.Add(nv);
            }

            return danhSach;
        }

        // HÀM PHỤ 2: ĐỌC CỘT CHUỖI / NGÀY CÓ THỂ NULL (tránh lỗi khi cột trống trong MySQL)
        private static string? DocChuoiCoTheNull(MySqlDataReader reader, string tenCot)
        {
            int viTriCot = reader.GetOrdinal(tenCot);
            if (reader.IsDBNull(viTriCot))
            {
                return null;
            }
            return reader.GetString(viTriCot);
        }

        private static DateTime? DocNgayCoTheNull(MySqlDataReader reader, string tenCot)
        {
            int viTriCot = reader.GetOrdinal(tenCot);
            if (reader.IsDBNull(viTriCot))
            {
                return null;
            }
            return reader.GetDateTime(viTriCot);
        }

        // HÀM PHỤ 3: NẠP THAM SỐ CHUNG CHO CÂU INSERT VÀ UPDATE
        private static void ThemThamSo(MySqlCommand cmd, NhanVienDTO nv)
        {
            cmd.Parameters.AddWithValue("@HoTen", nv.HoTen);
            cmd.Parameters.AddWithValue("@GioiTinh", ChuyenSangGiaTriDb(nv.GioiTinh));
            cmd.Parameters.AddWithValue("@NgaySinh", ChuyenSangGiaTriDb(nv.NgaySinh));
            cmd.Parameters.AddWithValue("@SoDienThoai", ChuyenSangGiaTriDb(nv.SoDienThoai));
            cmd.Parameters.AddWithValue("@Email", ChuyenSangGiaTriDb(nv.Email));
            cmd.Parameters.AddWithValue("@DiaChi", ChuyenSangGiaTriDb(nv.DiaChi));
            cmd.Parameters.AddWithValue("@NgayVaoLam", ChuyenSangGiaTriDb(nv.NgayVaoLam));
            cmd.Parameters.AddWithValue("@TrangThai", nv.TrangThai);
        }

        // Nếu giá trị C# là null thì đổi thành DBNull.Value để lưu NULL xuống MySQL
        private static object ChuyenSangGiaTriDb(object? giaTri)
        {
            if (giaTri == null)
            {
                return DBNull.Value;
            }
            return giaTri;
        }
    }
}
