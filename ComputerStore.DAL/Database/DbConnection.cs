using System;
using MySql.Data.MySqlClient;

namespace ComputerStore.DAL.Database
{
    public static class DbConnection
    {
        private static string LayChuoiKetNoi()
        {
            string? user = Environment.GetEnvironmentVariable("COMPUTERSTORE_DB_USER");
            string? password = Environment.GetEnvironmentVariable("COMPUTERSTORE_DB_PASSWORD");

            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "Chưa cấu hình biến môi trường MySQL (COMPUTERSTORE_DB_USER, COMPUTERSTORE_DB_PASSWORD).");
            }

            var builder = new MySqlConnectionStringBuilder
            {
                Server = "localhost",
                Port = 3306,
                Database = "ComputerStore",
                UserID = user,
                Password = password,
                CharacterSet = "utf8mb4"
            };
            return builder.ConnectionString;
        }

        public static MySqlConnection GetConnection()
        {
            string chuoiKetNoi = LayChuoiKetNoi();
            return new MySqlConnection(chuoiKetNoi);
        }

        public static bool KiemTraKetNoi(out string message)
        {
            try
            {
                using var connection = GetConnection();
                connection.Open();
                message = "Kết nối MySQL thành công!";
                return true;
            }
            catch (Exception ex)
            {
                message = "Kết nối MySQL thất bại: " + ex.Message;
                return false;
            }
        }
    }
}
