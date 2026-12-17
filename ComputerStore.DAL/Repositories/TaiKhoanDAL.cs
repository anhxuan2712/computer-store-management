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

        // 1. TÌM TÀI KHOẢN THEO TÊN ĐĂNG NHẬP (dùng khi đăng nhập)
        public TaiKhoanDTO? LayTheoTenDangNhap(string tenDangNhap)
        {
            string sql = SelectSql + " WHERE TenDangNhap = @GiaTri LIMIT 1;";
            return LayMotBanGhi(sql, tenDangNhap);
        }

        // 2. TÌM TÀI KHOẢN THEO MÃ NHÂN VIÊN (dùng trên FrmNhanVien)
        public TaiKhoanDTO? LayTheoMaNhanVien(int maNhanVien)
        {
            string sql = SelectSql + " WHERE MaNhanVien = @GiaTri LIMIT 1;";
            return LayMotBanGhi(sql, maNhanVien);
        }

        // 3. KIỂM TRA TRÙNG TÊN ĐĂNG NHẬP (bỏ qua chính tài khoản đang sửa)
        public bool KiemTraTrungTenDangNhap(string tenDangNhap, int maTaiKhoanBoQua = 0)
        {
            string sql = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap AND MaTaiKhoan <> @MaTaiKhoan;";

            using MySqlConnection conn = DbConnection.GetConnection();
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
            cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoanBoQua);

            int soLuongTrung = Convert.ToInt32(cmd.ExecuteScalar());
            return soLuongTrung > 0;
        }

        // 4. THÊM TÀI KHOẢN MỚI
        public bool Them(TaiKhoanDTO tk)
        {
            string sql = @"
                INSERT INTO TaiKhoan (MaNhanVien, TenDangNhap, MatKhau, VaiTro, TrangThai)
                VALUES (@MaNhanVien, @TenDangNhap, @MatKhau, @VaiTro, @TrangThai);";

            using MySqlConnection conn = DbConnection.GetConnection();
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaNhanVien", tk.MaNhanVien);
            cmd.Parameters.AddWithValue("@TenDangNhap", tk.TenDangNhap);
            cmd.Parameters.AddWithValue("@MatKhau", tk.MatKhau);
            cmd.Parameters.AddWithValue("@VaiTro", tk.VaiTro);
            cmd.Parameters.AddWithValue("@TrangThai", tk.TrangThai);

            int soDongAnhHuong = cmd.ExecuteNonQuery();
            return soDongAnhHuong > 0;
        }

        // 5. CẬP NHẬT TÀI KHOẢN (coDoiMatKhau = true thì đổi luôn mật khẩu, false thì giữ mật khẩu cũ)
        public bool CapNhat(TaiKhoanDTO tk, bool coDoiMatKhau)
        {
            string sql;
            if (coDoiMatKhau)
            {
                sql = "UPDATE TaiKhoan SET TenDangNhap = @TenDangNhap, MatKhau = @MatKhau, VaiTro = @VaiTro, TrangThai = @TrangThai WHERE MaTaiKhoan = @MaTaiKhoan;";
            }
            else
            {
                sql = "UPDATE TaiKhoan SET TenDangNhap = @TenDangNhap, VaiTro = @VaiTro, TrangThai = @TrangThai WHERE MaTaiKhoan = @MaTaiKhoan;";
            }

            using MySqlConnection conn = DbConnection.GetConnection();
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TenDangNhap", tk.TenDangNhap);
            cmd.Parameters.AddWithValue("@VaiTro", tk.VaiTro);
            cmd.Parameters.AddWithValue("@TrangThai", tk.TrangThai);
            cmd.Parameters.AddWithValue("@MaTaiKhoan", tk.MaTaiKhoan);

            if (coDoiMatKhau)
            {
                cmd.Parameters.AddWithValue("@MatKhau", tk.MatKhau);
            }

            int soDongAnhHuong = cmd.ExecuteNonQuery();
            return soDongAnhHuong > 0;
        }

        // HÀM PHỤ: CHẠY CÂU SELECT LẤY 1 TÀI KHOẢN VÀ ĐỔ VÀO DTO
        private static TaiKhoanDTO? LayMotBanGhi(string sql, object giaTriCanTim)
        {
            using MySqlConnection conn = DbConnection.GetConnection();
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@GiaTri", giaTriCanTim);

            using MySqlDataReader reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            TaiKhoanDTO tk = new TaiKhoanDTO();
            tk.MaTaiKhoan = reader.GetInt32("MaTaiKhoan");
            tk.MaNhanVien = reader.GetInt32("MaNhanVien");
            tk.TenDangNhap = reader.GetString("TenDangNhap");
            tk.MatKhau = reader.GetString("MatKhau");
            tk.VaiTro = reader.GetString("VaiTro");
            tk.TrangThai = reader.GetInt32("TrangThai");
            tk.NgayTao = reader.GetDateTime("NgayTao");

            return tk;
        }
    }
}
