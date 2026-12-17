using System;
using MySql.Data.MySqlClient;

namespace ComputerStore.DAL.Database
{
    public static class DbConnection
    {
        // Lấy chuỗi kết nối từ biến môi trường Windows (không ghi mật khẩu cứng vào code)
        private static string LayChuoiKetNoi()
        {
            string? user = Environment.GetEnvironmentVariable("COMPUTERSTORE_DB_USER");
            string? password = Environment.GetEnvironmentVariable("COMPUTERSTORE_DB_PASSWORD");

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(password))
            {
                throw new Exception("Chưa cài đặt biến môi trường COMPUTERSTORE_DB_USER và COMPUTERSTORE_DB_PASSWORD.");
            }

            return "Server=localhost;Port=3306;Database=ComputerStore;Uid=" + user + ";Pwd=" + password + ";CharSet=utf8mb4;";
        }

        // Tạo kết nối MySQL mới để các lớp DAL dùng
        public static MySqlConnection GetConnection()
        {
            string chuoiKetNoi = LayChuoiKetNoi();
            return new MySqlConnection(chuoiKetNoi);
        }

        // Kiểm tra kết nối MySQL khi mới mở phần mềm
        public static bool KiemTraKetNoi(out string thongBao)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    thongBao = "Kết nối MySQL thành công!";
                    return true;
                }
            }
            catch (Exception ex)
            {
                thongBao = "Kết nối MySQL thất bại: " + ex.Message;
                return false;
            }
        }
    }
}
