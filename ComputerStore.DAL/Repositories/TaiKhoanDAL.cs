using MySql.Data.MySqlClient;
using ComputerStore.DAL.Database;
using ComputerStore.DTO.Entities;

namespace ComputerStore.DAL.Repositories
{
    public class TaiKhoanDAL
    {
        private const string SelectSql =
            "SELECT MaTaiKhoan, MaNhanVien, TenDangNhap, MatKhau, VaiTro, TrangThai, NgayTao FROM TaiKhoan";

        // 1. Tìm tài khoản theo tên đăng nhập (dùng lúc đăng nhập)
        public TaiKhoanDTO? LayTheoTenDangNhap(string tenDangNhap)
        {
            string sql = SelectSql + " WHERE TenDangNhap = @GiaTri LIMIT 1;";
            return LayMotBanGhi(sql, tenDangNhap);
        }

        // 2. Tìm tài khoản theo mã nhân viên (dùng trên màn hình nhân viên)
        public TaiKhoanDTO? LayTheoMaNhanVien(int maNhanVien)
        {
            string sql = SelectSql + " WHERE MaNhanVien = @GiaTri LIMIT 1;";
            return LayMotBanGhi(sql, maNhanVien);
        }

        // 3. Thêm tài khoản mới
        public bool Them(TaiKhoanDTO tk)
        {
            string sql = "INSERT INTO TaiKhoan (MaNhanVien, TenDangNhap, MatKhau, VaiTro, TrangThai) " +
                         "VALUES (@MaNhanVien, @TenDangNhap, @MatKhau, @VaiTro, @TrangThai);";

            using (MySqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaNhanVien", tk.MaNhanVien);
                    cmd.Parameters.AddWithValue("@TenDangNhap", tk.TenDangNhap);
                    cmd.Parameters.AddWithValue("@MatKhau", tk.MatKhau);
                    cmd.Parameters.AddWithValue("@VaiTro", tk.VaiTro);
                    cmd.Parameters.AddWithValue("@TrangThai", tk.TrangThai);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // 4. Cập nhật tài khoản (coDoiMatKhau = true thì đổi mật khẩu, false thì giữ mật khẩu cũ)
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

            using (MySqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TenDangNhap", tk.TenDangNhap);
                    cmd.Parameters.AddWithValue("@VaiTro", tk.VaiTro);
                    cmd.Parameters.AddWithValue("@TrangThai", tk.TrangThai);
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", tk.MaTaiKhoan);

                    if (coDoiMatKhau)
                    {
                        cmd.Parameters.AddWithValue("@MatKhau", tk.MatKhau);
                    }

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // Hàm phụ: lấy 1 dòng tài khoản từ MySQL rồi chuyển sang TaiKhoanDTO
        private TaiKhoanDTO? LayMotBanGhi(string sql, object giaTri)
        {
            using (MySqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@GiaTri", giaTri);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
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
        }
    }
}
