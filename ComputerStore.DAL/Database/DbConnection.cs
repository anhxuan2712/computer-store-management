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

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(password))
            {
                throw new Exception("ChÆ°a cÃ i Ä‘áº·t biáº¿n mÃ´i trÆ°á»ng COMPUTERSTORE_DB_USER vÃ  COMPUTERSTORE_DB_PASSWORD.");
            }

            return "Server=localhost;Port=3306;Database=ComputerStore;Uid=" + user + ";Pwd=" + password + ";CharSet=utf8mb4;";
        }

        public static MySqlConnection GetConnection()
        {
            string chuoiKetNoi = LayChuoiKetNoi();
            return new MySqlConnection(chuoiKetNoi);
        }

        public static bool KiemTraKetNoi(out string thongBao)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    thongBao = "Káº¿t ná»‘i MySQL thÃ nh cÃ´ng!";
                    return true;
                }
            }
            catch (Exception ex)
            {
                thongBao = "Káº¿t ná»‘i MySQL tháº¥t báº¡i: " + ex.Message;
                return false;
            }
        }
    }
}
