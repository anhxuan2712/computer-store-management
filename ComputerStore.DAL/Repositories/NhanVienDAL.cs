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

        // 1. Lấy tất cả nhân viên
        public List<NhanVienDTO> LayTatCa()
        {
            string sql = SelectSql + " ORDER BY MaNhanVien;";
            using (MySqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    return DocDanhSach(cmd);
                }
            }
        }

        // 2. Tìm kiếm nhân viên theo tên hoặc số điện thoại
        public List<NhanVienDTO> TimKiem(string tuKhoa)
        {
            string sql = SelectSql + " WHERE HoTen LIKE @TuKhoa OR SoDienThoai LIKE @TuKhoa ORDER BY MaNhanVien;";
            using (MySqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");
                    return DocDanhSach(cmd);
                }
            }
        }

        // 3. Lấy 1 nhân viên theo mã
        public NhanVienDTO? LayTheoMa(int maNhanVien)
        {
            string sql = SelectSql + " WHERE MaNhanVien = @MaNhanVien LIMIT 1;";
            using (MySqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                    List<NhanVienDTO> danhSach = DocDanhSach(cmd);
                    if (danhSach.Count > 0)
                    {
                        return danhSach[0];
                    }
                    return null;
                }
            }
        }

        // 4. Thêm nhân viên mới
        public bool Them(NhanVienDTO nv)
        {
            string sql = "INSERT INTO NhanVien (HoTen, GioiTinh, NgaySinh, SoDienThoai, Email, DiaChi, NgayVaoLam, TrangThai) " +
                         "VALUES (@HoTen, @GioiTinh, @NgaySinh, @SoDienThoai, @Email, @DiaChi, @NgayVaoLam, @TrangThai);";

            using (MySqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    ThemThamSo(cmd, nv);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // 5. Cập nhật nhân viên
        public bool CapNhat(NhanVienDTO nv)
        {
            string sql = "UPDATE NhanVien SET HoTen = @HoTen, GioiTinh = @GioiTinh, NgaySinh = @NgaySinh, " +
                         "SoDienThoai = @SoDienThoai, Email = @Email, DiaChi = @DiaChi, NgayVaoLam = @NgayVaoLam, " +
                         "TrangThai = @TrangThai WHERE MaNhanVien = @MaNhanVien;";

            using (MySqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    ThemThamSo(cmd, nv);
                    cmd.Parameters.AddWithValue("@MaNhanVien", nv.MaNhanVien);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // 6. Xóa nhân viên
        public bool Xoa(int maNhanVien)
        {
            string sql = "DELETE FROM NhanVien WHERE MaNhanVien = @MaNhanVien;";
            using (MySqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // Hàm phụ: đọc danh sách nhân viên từ kết quả SQL
        private List<NhanVienDTO> DocDanhSach(MySqlCommand cmd)
        {
            List<NhanVienDTO> danhSach = new List<NhanVienDTO>();
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    NhanVienDTO nv = new NhanVienDTO();
                    nv.MaNhanVien = reader.GetInt32("MaNhanVien");
                    nv.HoTen = reader.GetString("HoTen");
                    nv.GioiTinh = DocChuoi(reader, "GioiTinh");
                    nv.NgaySinh = DocNgay(reader, "NgaySinh");
                    nv.SoDienThoai = DocChuoi(reader, "SoDienThoai");
                    nv.Email = DocChuoi(reader, "Email");
                    nv.DiaChi = DocChuoi(reader, "DiaChi");
                    nv.NgayVaoLam = DocNgay(reader, "NgayVaoLam");
                    nv.TrangThai = reader.GetInt32("TrangThai");
                    nv.NgayTao = reader.GetDateTime("NgayTao");
                    danhSach.Add(nv);
                }
            }
            return danhSach;
        }

        private string? DocChuoi(MySqlDataReader reader, string tenCot)
        {
            int viTri = reader.GetOrdinal(tenCot);
            if (reader.IsDBNull(viTri)) return null;
            return reader.GetString(viTri);
        }

        private DateTime? DocNgay(MySqlDataReader reader, string tenCot)
        {
            int viTri = reader.GetOrdinal(tenCot);
            if (reader.IsDBNull(viTri)) return null;
            return reader.GetDateTime(viTri);
        }

        private void ThemThamSo(MySqlCommand cmd, NhanVienDTO nv)
        {
            cmd.Parameters.AddWithValue("@HoTen", nv.HoTen);
            cmd.Parameters.AddWithValue("@GioiTinh", nv.GioiTinh == null ? DBNull.Value : nv.GioiTinh);
            cmd.Parameters.AddWithValue("@NgaySinh", nv.NgaySinh == null ? DBNull.Value : nv.NgaySinh);
            cmd.Parameters.AddWithValue("@SoDienThoai", nv.SoDienThoai == null ? DBNull.Value : nv.SoDienThoai);
            cmd.Parameters.AddWithValue("@Email", nv.Email == null ? DBNull.Value : nv.Email);
            cmd.Parameters.AddWithValue("@DiaChi", nv.DiaChi == null ? DBNull.Value : nv.DiaChi);
            cmd.Parameters.AddWithValue("@NgayVaoLam", nv.NgayVaoLam == null ? DBNull.Value : nv.NgayVaoLam);
            cmd.Parameters.AddWithValue("@TrangThai", nv.TrangThai);
        }
    }
}
