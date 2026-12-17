using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using ComputerStore.DAL.Database;
using ComputerStore.DTO.Entities;

namespace ComputerStore.DAL.Repositories
{
    public class KhachHangDAL
    {
        private const string SelectColumns = @"
            SELECT
                MaKhachHang,
                HoTen,
                SoDienThoai,
                Email,
                DiaChi,
                NgayTao
            FROM KhachHang";

        // 1. Lay danh sach khach hang
        public List<KhachHangDTO> GetAll()
        {
            string query = SelectColumns + " ORDER BY MaKhachHang;";

            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    return ReadList(command);
                }
            }
        }

        // 2. Tim kiem khach hang theo tu khoa (MaKhachHang, HoTen, SoDienThoai)
        public List<KhachHangDTO> Search(string keyword)
        {
            string query = SelectColumns + @"
                WHERE CAST(MaKhachHang AS CHAR) = @MaKhachHang
                   OR HoTen LIKE @TuKhoa
                   OR SoDienThoai LIKE @TuKhoa
                ORDER BY MaKhachHang;";

            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MaKhachHang", keyword);
                    command.Parameters.AddWithValue("@TuKhoa", "%" + keyword + "%");

                    return ReadList(command);
                }
            }
        }

        // 3. Them khach hang moi va tra ve MaKhachHang moi tao
        public int Insert(KhachHangDTO khachHang)
        {
            string query = @"
                INSERT INTO KhachHang (HoTen, SoDienThoai, Email, DiaChi)
                VALUES (@HoTen, @SoDienThoai, @Email, @DiaChi);";

            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    AddKhachHangParameters(command, khachHang);
                    command.ExecuteNonQuery();

                    return (int)command.LastInsertedId;
                }
            }
        }

        // 4. update thong tin khach hang
        public bool Update(KhachHangDTO khachHang)
        {
            string query = @"
                UPDATE KhachHang
                SET
                    HoTen = @HoTen,
                    SoDienThoai = @SoDienThoai,
                    Email = @Email,
                    DiaChi = @DiaChi
                WHERE MaKhachHang = @MaKhachHang;";

            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    AddKhachHangParameters(command, khachHang);
                    command.Parameters.AddWithValue("@MaKhachHang", khachHang.MaKhachHang);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // 5. Xoa khach hang 
        public bool Delete(int maKhachHang)
        {
            string query = "DELETE FROM KhachHang WHERE MaKhachHang = @MaKhachHang;";

            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MaKhachHang", maKhachHang);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // 6. Kiem tra sdt xem da ton tai hay chua
        public bool ExistsPhone(string soDienThoai, int maKhachHangBoQua)
        {
            string query = @"
                SELECT COUNT(*) FROM KhachHang
                WHERE SoDienThoai = @SoDienThoai
                  AND MaKhachHang <> @MaKhachHang;";

            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SoDienThoai", soDienThoai);
                    command.Parameters.AddWithValue("@MaKhachHang", maKhachHangBoQua);

                    return Convert.ToInt32(command.ExecuteScalar()) > 0;
                }
            }
        }

        // 7. Kiem tra xem khach hang co hoa don hay khong
        public bool HasHoaDon(int maKhachHang)
        {
            string query = "SELECT COUNT(*) FROM HoaDon WHERE MaKhachHang = @MaKhachHang;";

            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MaKhachHang", maKhachHang);

                    return Convert.ToInt32(command.ExecuteScalar()) > 0;
                }
            }
        }

        // 8. Ham them cac tham so cho MySqlCommand tu KhachHangDTO
        private void AddKhachHangParameters(MySqlCommand command, KhachHangDTO khachHang)
        {
            command.Parameters.AddWithValue("@HoTen", khachHang.HoTen);
            command.Parameters.AddWithValue("@SoDienThoai", (object?)khachHang.SoDienThoai ?? DBNull.Value);
            command.Parameters.AddWithValue("@Email", (object?)khachHang.Email ?? DBNull.Value);
            command.Parameters.AddWithValue("@DiaChi", (object?)khachHang.DiaChi ?? DBNull.Value);
        }

        // 9. Ham chuyen du lieu MYSQL sang DTO
        private List<KhachHangDTO> ReadList(MySqlCommand command)
        {
            List<KhachHangDTO> danhSach = new List<KhachHangDTO>();

            using (MySqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    danhSach.Add(new KhachHangDTO
                    {
                        MaKhachHang = reader.GetInt32("MaKhachHang"),
                        HoTen = reader.GetString("HoTen"),
                        SoDienThoai = reader.IsDBNull(reader.GetOrdinal("SoDienThoai"))
                            ? null! : reader.GetString("SoDienThoai"),
                        Email = reader.IsDBNull(reader.GetOrdinal("Email"))
                            ? null! : reader.GetString("Email"),
                        DiaChi = reader.IsDBNull(reader.GetOrdinal("DiaChi"))
                            ? null! : reader.GetString("DiaChi"),
                        NgayTao = reader.GetDateTime("NgayTao")
                    });
                }
            }

            return danhSach;
        }
    }
}
