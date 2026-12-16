using System;
using MySql.Data.MySqlClient;
using ComputerStore.DAL.Database;
using ComputerStore.DTO.Entities;

namespace ComputerStore.DAL.Repositories
{
    public class TaiKhoanDAL
    {
        private const string SelectSql =
            "SELECT MaTaiKhoan, MaNhanVien, TenDangNhap, MatKhau, VaiTro, TrangThai, NgayTao FROM TaiKhoan";

        // 1. TIM TAI KHOAN THEO TEN DANG NHAP
        public TaiKhoanDTO? LayTheoTenDangNhap(string tenDangNhap) =>
            LayMotBanGhi(SelectSql + " WHERE TenDangNhap = @Val LIMIT 1;", tenDangNhap);

        // 2. TIM TAI KHOAN THEO MA NHAN VIEN
        public TaiKhoanDTO? LayTheoMaNhanVien(int maNhanVien) =>
            LayMotBanGhi(SelectSql + " WHERE MaNhanVien = @Val LIMIT 1;", maNhanVien);

        // 3. KIEM TRA TRUNG TEN DANG NHAP
        public bool KiemTraTrungTenDangNhap(string tenDangNhap, int excludeMaTaiKhoan = 0)
        {
            const string sql = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap AND MaTaiKhoan <> @MaTaiKhoan;";

            using var conn = DbConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
            cmd.Parameters.AddWithValue("@MaTaiKhoan", excludeMaTaiKhoan);

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        // 4. THEM TAI KHOAN MOI
        public bool Them(TaiKhoanDTO tk)
        {
            const string sql = @"
                INSERT INTO TaiKhoan (MaNhanVien, TenDangNhap, MatKhau, VaiTro, TrangThai)
                VALUES (@MaNhanVien, @TenDangNhap, @MatKhau, @VaiTro, @TrangThai);";

            using var conn = DbConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaNhanVien", tk.MaNhanVien);
            cmd.Parameters.AddWithValue("@TenDangNhap", tk.TenDangNhap);
            cmd.Parameters.AddWithValue("@MatKhau", tk.MatKhau);
            cmd.Parameters.AddWithValue("@VaiTro", tk.VaiTro);
            cmd.Parameters.AddWithValue("@TrangThai", tk.TrangThai);

            return cmd.ExecuteNonQuery() > 0;
        }

        // 5. CAP NHAT TAI KHOAN (CO HOAC KHONG DOI MAT KHAU)
        public bool CapNhat(TaiKhoanDTO tk, bool updatePassword)
        {
            string sql = updatePassword
                ? "UPDATE TaiKhoan SET TenDangNhap = @TenDangNhap, MatKhau = @MatKhau, VaiTro = @VaiTro, TrangThai = @TrangThai WHERE MaTaiKhoan = @MaTaiKhoan;"
                : "UPDATE TaiKhoan SET TenDangNhap = @TenDangNhap, VaiTro = @VaiTro, TrangThai = @TrangThai WHERE MaTaiKhoan = @MaTaiKhoan;";

            using var conn = DbConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TenDangNhap", tk.TenDangNhap);
            cmd.Parameters.AddWithValue("@VaiTro", tk.VaiTro);
            cmd.Parameters.AddWithValue("@TrangThai", tk.TrangThai);
            cmd.Parameters.AddWithValue("@MaTaiKhoan", tk.MaTaiKhoan);
            if (updatePassword)
                cmd.Parameters.AddWithValue("@MatKhau", tk.MatKhau);

            return cmd.ExecuteNonQuery() > 0;
        }

        // HAM PHU: TIM 1 TAI KHOAN VA CHUYEN SANG DTO
        private static TaiKhoanDTO? LayMotBanGhi(string sql, object value)
        {
            using var conn = DbConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Val", value);
            using var reader = cmd.ExecuteReader();

            if (!reader.Read()) return null;

            return new TaiKhoanDTO
            {
                MaTaiKhoan = reader.GetInt32("MaTaiKhoan"),
                MaNhanVien = reader.GetInt32("MaNhanVien"),
                TenDangNhap = reader.GetString("TenDangNhap"),
                MatKhau = reader.GetString("MatKhau"),
                VaiTro = reader.GetString("VaiTro"),
                TrangThai = reader.GetInt32("TrangThai"),
                NgayTao = reader.GetDateTime("NgayTao")
            };
        }
    }
}
