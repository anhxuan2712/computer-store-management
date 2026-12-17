using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using ComputerStore.DAL.Database;
using ComputerStore.DTO.Entities;

namespace ComputerStore.DAL.Repositories
{
    public class BanHangDAL
    {
        // 1. Danh sach khach hang de chon tren combobox
        public DataTable GetKhachHang()
        {
            return Query(@"
                SELECT
                    MaKhachHang,
                    CONCAT(HoTen, IFNULL(CONCAT(' - ', SoDienThoai), '')) AS HienThi
                FROM KhachHang
                ORDER BY HoTen;");
        }

        // 2. Danh sach san pham dang kinh doanh
        public DataTable GetSanPham()
        {
            return Query(@"
                SELECT
                    MaSanPham,
                    TenSanPham,
                    GiaBan,
                    SoLuongTon,
                    CONCAT(MaSanPham, ' - ', TenSanPham) AS HienThi
                FROM SanPham
                WHERE TrangThai = 1
                ORDER BY TenSanPham;");
        }

        // 3. Láy so luong ton hien tai cua san pham
        public int GetSoLuongTon(int maSanPham)
        {
            string query = "SELECT SoLuongTon FROM SanPham WHERE MaSanPham = @MaSanPham;";

            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MaSanPham", maSanPham);

                    object? result = command.ExecuteScalar();
                    return result == null ? 0 : Convert.ToInt32(result);
                }
            }
        }

        // 4. Danh sach hoa don
        public DataTable GetDanhSachHoaDon()
        {
            return Query(@"
                SELECT
                    hd.MaHoaDon,
                    hd.NgayLap,
                    IFNULL(kh.HoTen, 'Khách lẻ') AS KhachHang,
                    nv.HoTen AS NhanVien,
                    hd.TongTien,
                    hd.TrangThai
                FROM HoaDon hd
                LEFT JOIN KhachHang kh ON kh.MaKhachHang = hd.MaKhachHang
                JOIN NhanVien nv ON nv.MaNhanVien = hd.MaNhanVien
                ORDER BY hd.NgayLap DESC;");
        }

        // 5. Luu hoa don, chi tiet hoa don va tru ton kho trong 1 transaction
        public int Insert(HoaDonDTO hoaDon, List<ChiTietHoaDonDTO> chiTiet)
        {
            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string insertHoaDon = @"
                            INSERT INTO HoaDon
                                (MaKhachHang, MaNhanVien, NgayLap, TongTien, TrangThai, GhiChu)
                            VALUES
                                (@MaKhachHang, @MaNhanVien, @NgayLap, @TongTien, @TrangThai, @GhiChu);";

                        using (MySqlCommand command = new MySqlCommand(insertHoaDon, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@MaKhachHang", (object?)hoaDon.MaKhachHang ?? DBNull.Value);
                            command.Parameters.AddWithValue("@MaNhanVien", hoaDon.MaNhanVien);
                            command.Parameters.AddWithValue("@NgayLap", hoaDon.NgayLap);
                            command.Parameters.AddWithValue("@TongTien", hoaDon.TongTien);
                            command.Parameters.AddWithValue("@TrangThai", hoaDon.TrangThai);
                            command.Parameters.AddWithValue("@GhiChu", (object?)hoaDon.GhiChu ?? DBNull.Value);
                            command.ExecuteNonQuery();

                            hoaDon.MaHoaDon = (int)command.LastInsertedId;
                        }

                        foreach (ChiTietHoaDonDTO ct in chiTiet)
                        {
                            ct.MaHoaDon = hoaDon.MaHoaDon;

                            // Tru ton kho 
                            
                            string updateTonKho = @"
                                UPDATE SanPham
                                SET SoLuongTon = SoLuongTon - @SoLuong
                                WHERE MaSanPham = @MaSanPham
                                  AND SoLuongTon >= @SoLuong;";

                            using (MySqlCommand command = new MySqlCommand(updateTonKho, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                                command.Parameters.AddWithValue("@MaSanPham", ct.MaSanPham);

                                if (command.ExecuteNonQuery() == 0)
                                {
                                    throw new InvalidOperationException(
                                        $"Sản phẩm có mã {ct.MaSanPham} không đủ tồn kho.");
                                }
                            }

                            // ThanhTien la generated column nen khong insert.
                            string insertChiTiet = @"
                                INSERT INTO ChiTietHoaDon (MaHoaDon, MaSanPham, SoLuong, DonGiaBan)
                                VALUES (@MaHoaDon, @MaSanPham, @SoLuong, @DonGiaBan);";

                            using (MySqlCommand command = new MySqlCommand(insertChiTiet, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@MaHoaDon", ct.MaHoaDon);
                                command.Parameters.AddWithValue("@MaSanPham", ct.MaSanPham);
                                command.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                                command.Parameters.AddWithValue("@DonGiaBan", ct.DonGiaBan);
                                command.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return hoaDon.MaHoaDon;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // 6. Ham chay cau lenh seclect va tra ve DataTable
        private DataTable Query(string query, params MySqlParameter[] parameters)
        {
            using (MySqlConnection connection = DbConnection.GetConnection())
            using (MySqlCommand command = new MySqlCommand(query, connection))
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
            {
                command.Parameters.AddRange(parameters);

                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}
