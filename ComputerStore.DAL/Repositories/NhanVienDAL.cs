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

        // 1. LAY DANH SACH NHAN VIEN
        public List<NhanVienDTO> LayTatCa() =>
            TruyVanDanhSach(SelectSql + " ORDER BY MaNhanVien;");

        // 2. TIM KIEM NHAN VIEN THEO MA, HO TEN, SDT HOAC EMAIL
        public List<NhanVienDTO> TimKiem(string keyword)
        {
            const string sql = SelectSql + @"
                WHERE CAST(MaNhanVien AS CHAR) = @Ma OR HoTen LIKE @Key OR SoDienThoai LIKE @Key OR Email LIKE @Key
                ORDER BY MaNhanVien;";

            return TruyVanDanhSach(sql,
                new MySqlParameter("@Ma", keyword),
                new MySqlParameter("@Key", "%" + keyword + "%"));
        }

        // 3. TIM NHAN VIEN THEO MA
        public NhanVienDTO? LayTheoMa(int id)
        {
            var list = TruyVanDanhSach(SelectSql + " WHERE MaNhanVien = @Id;", new MySqlParameter("@Id", id));
            return list.Count > 0 ? list[0] : null;
        }

        // 4. THEM NHAN VIEN
        public bool Them(NhanVienDTO nv)
        {
            const string sql = @"
                INSERT INTO NhanVien (HoTen, GioiTinh, NgaySinh, SoDienThoai, Email, DiaChi, NgayVaoLam, TrangThai)
                VALUES (@HoTen, @GioiTinh, @NgaySinh, @SoDienThoai, @Email, @DiaChi, @NgayVaoLam, @TrangThai);";

            using var conn = DbConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            ThemThamSo(cmd, nv);

            bool ok = cmd.ExecuteNonQuery() > 0;
            if (ok) nv.MaNhanVien = (int)cmd.LastInsertedId;
            return ok;
        }

        // 5. CAP NHAT NHAN VIEN
        public bool CapNhat(NhanVienDTO nv)
        {
            const string sql = @"
                UPDATE NhanVien
                SET HoTen = @HoTen, GioiTinh = @GioiTinh, NgaySinh = @NgaySinh, SoDienThoai = @SoDienThoai,
                    Email = @Email, DiaChi = @DiaChi, NgayVaoLam = @NgayVaoLam, TrangThai = @TrangThai
                WHERE MaNhanVien = @MaNhanVien;";

            using var conn = DbConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            ThemThamSo(cmd, nv);
            cmd.Parameters.AddWithValue("@MaNhanVien", nv.MaNhanVien);

            return cmd.ExecuteNonQuery() > 0;
        }

        // 6. XOA NHAN VIEN
        public bool Xoa(int id)
        {
            using var conn = DbConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM NhanVien WHERE MaNhanVien = @Id;", conn);
            cmd.Parameters.AddWithValue("@Id", id);

            return cmd.ExecuteNonQuery() > 0;
        }

        // 7. KIEM TRA TRUNG SDT / EMAIL / DU LIEU LIEN QUAN
        public bool KiemTraTrungSoDienThoai(string soDienThoai, int excludeMaNhanVien = 0) =>
            KiemTraTonTai("SELECT COUNT(*) FROM NhanVien WHERE SoDienThoai = @Val AND MaNhanVien <> @Id;",
                new MySqlParameter("@Val", soDienThoai), new MySqlParameter("@Id", excludeMaNhanVien));

        public bool KiemTraTrungEmail(string email, int excludeMaNhanVien = 0) =>
            KiemTraTonTai("SELECT COUNT(*) FROM NhanVien WHERE Email = @Val AND MaNhanVien <> @Id;",
                new MySqlParameter("@Val", email), new MySqlParameter("@Id", excludeMaNhanVien));

        public bool CoDuLieuLienQuan(int maNhanVien) =>
            KiemTraTonTai(@"
                SELECT (SELECT COUNT(*) FROM TaiKhoan WHERE MaNhanVien = @Id)
                     + (SELECT COUNT(*) FROM PhieuNhap WHERE MaNhanVien = @Id)
                     + (SELECT COUNT(*) FROM HoaDon WHERE MaNhanVien = @Id);",
                new MySqlParameter("@Id", maNhanVien));

        // CAC HAM PHU DUNG CHUNG TRONG CLASS
        private static bool KiemTraTonTai(string sql, params MySqlParameter[] parameters)
        {
            using var conn = DbConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddRange(parameters);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        private static List<NhanVienDTO> TruyVanDanhSach(string sql, params MySqlParameter[] parameters)
        {
            var list = new List<NhanVienDTO>();
            using var conn = DbConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddRange(parameters);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new NhanVienDTO
                {
                    MaNhanVien = reader.GetInt32("MaNhanVien"),
                    HoTen = reader.GetString("HoTen"),
                    GioiTinh = reader.IsDBNull(reader.GetOrdinal("GioiTinh")) ? null : reader.GetString("GioiTinh"),
                    NgaySinh = reader.IsDBNull(reader.GetOrdinal("NgaySinh")) ? null : reader.GetDateTime("NgaySinh"),
                    SoDienThoai = reader.IsDBNull(reader.GetOrdinal("SoDienThoai")) ? null : reader.GetString("SoDienThoai"),
                    Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString("Email"),
                    DiaChi = reader.IsDBNull(reader.GetOrdinal("DiaChi")) ? null : reader.GetString("DiaChi"),
                    NgayVaoLam = reader.IsDBNull(reader.GetOrdinal("NgayVaoLam")) ? null : reader.GetDateTime("NgayVaoLam"),
                    TrangThai = reader.GetInt32("TrangThai"),
                    NgayTao = reader.GetDateTime("NgayTao")
                });
            }
            return list;
        }

        private static void ThemThamSo(MySqlCommand cmd, NhanVienDTO nv)
        {
            cmd.Parameters.AddWithValue("@HoTen", nv.HoTen);
            cmd.Parameters.AddWithValue("@GioiTinh", (object?)nv.GioiTinh ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@NgaySinh", (object?)nv.NgaySinh ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@SoDienThoai", (object?)nv.SoDienThoai ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", (object?)nv.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DiaChi", (object?)nv.DiaChi ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@NgayVaoLam", (object?)nv.NgayVaoLam ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TrangThai", nv.TrangThai);
        }
    }
}
