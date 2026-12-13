# Cẩm nang Giải phẫu Từng File & Từng Dòng Code từ A → Z (Thành viên 1 — Nguyễn Anh Xuân)

Tài liệu này tổng hợp **100% toàn bộ các file thuộc phần việc của Thành viên 1** theo đúng **bản code cuối cùng đã tối giản** trên nhánh `main`.
Mỗi file được giải thích chi tiết theo đúng 3 ý: **File đó làm gì → Từng hàm & từng dòng chạy ra sao → Tại sao phải viết vậy (không có thì bị lỗi gì)**.

---

## MỤC LỤC 13 FILE CẦN NẮM (Học từ DƯỚI LÊN TRÊN: DB → DTO → DAL → BLL → GUI)

| STT | File | Tầng | Độ quan trọng |
| :-: | :--- | :---: | :---: |
| 1 | [Database/ComputerStore.sql](../Database/ComputerStore.sql) & [SampleData.sql](../Database/SampleData.sql) | Database | ★★★ |
| 2 | [NhanVienDTO.cs](../ComputerStore.DTO/Entities/NhanVienDTO.cs) | DTO | ★★ |
| 3 | [TaiKhoanDTO.cs](../ComputerStore.DTO/Entities/TaiKhoanDTO.cs) | DTO | ★★ |
| 4 | [DbConnection.cs](../ComputerStore.DAL/Database/DbConnection.cs) | DAL | ★★★ |
| 5 | [DatabaseService.cs](../ComputerStore.BLL/Services/DatabaseService.cs) | BLL | ★ |
| 6 | [TaiKhoanDAL.cs](../ComputerStore.DAL/Repositories/TaiKhoanDAL.cs) | DAL | ★★★ |
| 7 | [NhanVienDAL.cs](../ComputerStore.DAL/Repositories/NhanVienDAL.cs) | DAL | ★★★ |
| 8 | [TaiKhoanBLL.cs](../ComputerStore.BLL/Services/TaiKhoanBLL.cs) | BLL | ★★★ |
| 9 | [NhanVienBLL.cs](../ComputerStore.BLL/Services/NhanVienBLL.cs) | BLL | ★★★ |
| 10 | [Program.cs](../ComputerStore.GUI/Program.cs) | GUI | ★★★ |
| 11 | [FrmLogin.cs](../ComputerStore.GUI/Forms/Authentication/FrmLogin.cs) | GUI | ★★★ |
| 12 | [FrmMain.cs](../ComputerStore.GUI/Forms/Main/FrmMain.cs) | GUI | ★★★ |
| 13 | [FrmNhanVien.cs](../ComputerStore.GUI/Forms/Employees/FrmNhanVien.cs) | GUI | ★★★ |

*(Không cần học thuộc `*.Designer.cs` và `*.resx` vì đó là code do Visual Studio tự sinh khi kéo thả).*

---

## FILE 1: `Database/ComputerStore.sql` & `Database/SampleData.sql`

### 1.1. Hai bảng của TV1 ([ComputerStore.sql#L8-L55](../Database/ComputerStore.sql#L8-L55))
- **Dòng 8–10 (`CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci`):** Cho phép lưu tiếng Việt có dấu đầy đủ và so sánh chuỗi không phân biệt hoa thường (`ci`). Không có thì tiếng Việt dễ biến thành dấu `?`.
- **Bảng `NhanVien` (dòng 18–32):**
  - `MaNhanVien INT AUTO_INCREMENT PRIMARY KEY`: Khóa chính tự tăng (1, 2, 3...).
  - `HoTen VARCHAR(100) NOT NULL`: Bắt buộc nhập (không được `NULL`).
  - `GioiTinh ENUM('Nam', 'Nu', 'Khac') DEFAULT 'Khac'`: Chỉ nhận đúng 3 giá trị này.
  - `SoDienThoai VARCHAR(15) UNIQUE`, `Email VARCHAR(100) UNIQUE`: Được phép bỏ trống (`NULL`), nhưng nếu đã nhập thì không được trùng giữa 2 nhân viên.
  - `TrangThai TINYINT NOT NULL DEFAULT 1` + `CHECK (TrangThai IN (0, 1))`: `1` = Đang làm việc, `0` = Đã nghỉ việc.
- **Bảng `TaiKhoan` (dòng 38–55):**
  - `MaNhanVien INT NOT NULL UNIQUE` + `FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien)`:
    - Khóa ngoại gắn thêm `UNIQUE` tạo thành **quan hệ 1–1** (chính xác là **1 nhân viên có 0 hoặc 1 tài khoản**, và **1 tài khoản chỉ thuộc đúng 1 nhân viên**).
    - *Tại sao tách 2 bảng?* Vì bảo vệ/thủ kho cần lưu hồ sơ `NhanVien` nhưng không cần đăng nhập; đồng thời tách riêng mật khẩu nhạy cảm khỏi hồ sơ nhân sự.
  - `ON UPDATE CASCADE`: Đổi mã ở bảng cha thì bảng con tự đổi theo.
  - `ON DELETE RESTRICT`: **Cấm xóa** nhân viên nếu đã có tài khoản/hóa đơn/phiếu nhập (tránh làm mất lịch sử bán hàng).

### 1.2. Dữ liệu tài khoản mẫu ([SampleData.sql#L94-L110](../Database/SampleData.sql#L94-L110))
```sql
INSERT INTO TaiKhoan (MaNhanVien, TenDangNhap, MatKhau, VaiTro, TrangThai)
SELECT MaNhanVien, 'admin', SHA2('123456', 256), 'Admin', 1
FROM NhanVien WHERE SoDienThoai = '0912345678'
ON DUPLICATE KEY UPDATE MatKhau = VALUES(MatKhau), VaiTro = VALUES(VaiTro), TrangThai = VALUES(TrangThai);
```
- **`SHA2('123456', 256)`:** Hàm băm 1 chiều SHA-256, biến `'123456'` thành chuỗi 64 ký tự hex (`8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92`). Không thể dịch ngược lại thành `'123456'`. Không băm thì ai mở MySQL cũng đọc trộm được mật khẩu Admin.
- **`SELECT MaNhanVien ... WHERE SoDienThoai = ...`:** Tìm đúng mã của Nguyễn Văn An thay vì gõ cứng số `1` (tránh sai mã khi chạy lại script).
- **`ON DUPLICATE KEY UPDATE`:** Chạy lại `SampleData.sql` nhiều lần không bị lỗi trùng khóa `UNIQUE`.

---

## FILE 2 & 3: `NhanVienDTO.cs` & `TaiKhoanDTO.cs`

Files: [NhanVienDTO.cs](../ComputerStore.DTO/Entities/NhanVienDTO.cs) · [TaiKhoanDTO.cs](../ComputerStore.DTO/Entities/TaiKhoanDTO.cs)

- **Vai trò:** Là "cái hộp dữ liệu" (Data Transfer Object) đóng gói thông tin truyền qua lại giữa `GUI ↔ BLL ↔ DAL`. Mỗi thuộc tính khớp **1–1** với đúng 1 cột trong bảng MySQL.
- **Chi tiết dấu `?` (Nullable):**
  - `HoTen` (`string`, không có `?`) vì trong SQL là `NOT NULL`.
  - `NgaySinh` (`DateTime?`), `SoDienThoai` (`string?`), `Email` (`string?`), `DiaChi` (`string?`), `NgayVaoLam` (`DateTime?`) **có dấu `?`** vì trong SQL các cột này cho phép `NULL`. Không có `?` thì C# không biểu diễn được "chưa nhập ngày sinh" (sẽ tự biến thành `01/01/0001`).

---

## FILE 4: `DbConnection.cs` (Tầng DAL — Kết nối MySQL dùng chung)

File: [DbConnection.cs](../ComputerStore.DAL/Database/DbConnection.cs)

| Dòng | Đoạn code | Giải thích chi tiết |
| :--- | :--- | :--- |
| **8** | `private static string? connectionString;` | Biến lưu nhớ (cache) chuỗi kết nối sau lần đầu lắp ghép, tránh đọc lại biến môi trường ở mỗi câu SQL. |
| **15–23** | `Environment.GetEnvironmentVariable("COMPUTERSTORE_DB_USER")` / `"COMPUTERSTORE_DB_PASSWORD"` | Đọc tài khoản/mật khẩu MySQL từ biến môi trường Windows (`setx`). **Không gõ cứng mật khẩu trong code** để không lộ lên GitHub và 3 máy trong nhóm dùng mật khẩu khác nhau không bị xung đột Git. Nếu chưa cài thì ném `InvalidOperationException` báo rõ. |
| **25–27** | `host ?? "localhost"`, `database ?? "ComputerStore"`, `port = 3306` | Cho phép đổi host/port/tên DB qua biến môi trường nếu cần, mặc định chạy máy cục bộ `localhost:3306`. |
| **29–37** | `new MySqlConnectionStringBuilder { ..., CharacterSet = "utf8mb4" }` | Lắp chuỗi kết nối an toàn (kể cả khi mật khẩu có dấu `;`) và ép dùng `utf8mb4` để không lỗi tiếng Việt. |
| **43–46** | `GetConnection()` | Trả về đối tượng `new MySqlConnection(...)` mới cho 8 lớp `*DAL` sử dụng. |
| **48–64** | `TestConnection(out string message)` | Mở thử kết nối trong khối `using` (tự đóng ngay sau khi thử). Thành công trả `true`, lỗi trả `false` kèm `ex.Message`. |

---

## FILE 5: `DatabaseService.cs` (Tầng BLL — Cầu nối kiểm tra DB)

File: [DatabaseService.cs](../ComputerStore.BLL/Services/DatabaseService.cs) *(13 dòng)*

- Chỉ có 1 hàm `TestConnection(out string message)` gọi sang `DbConnection.TestConnection(out message)`.
- **Tại sao cần file này?** Vì theo kiến trúc 4 tầng, project `ComputerStore.GUI` (chứa `Program.cs`) **chỉ tham chiếu `BLL` và `DTO`, KHÔNG tham chiếu `DAL`**. Nhờ `DatabaseService` đứng ở BLL làm cầu nối, `Program.cs` kiểm tra được kết nối MySQL mà vẫn giữ đúng quy tắc kiến trúc.

---

## FILE 6: `TaiKhoanDAL.cs` (Tầng DAL — Truy vấn bảng `TaiKhoan`)

File: [TaiKhoanDAL.cs](../ComputerStore.DAL/Repositories/TaiKhoanDAL.cs)

### 2 nguyên tắc xuyên suốt trong file này (và `NhanVienDAL.cs`):
1. **`using (MySqlConnection ...)` / `using (MySqlCommand ...)` / `using (MySqlDataReader ...)`:** Đảm bảo đóng kết nối và giải phóng bộ nhớ tự động ngay cả khi xảy ra lỗi giữa chừng (tránh treo kết nối gây lỗi `Too many connections`).
2. **Parameterized Query (`command.Parameters.AddWithValue("@...", value)`):** Chống **SQL Injection** (ngăn kẻ xấu gõ `admin' -- ` để bỏ qua kiểm tra mật khẩu) và tránh lỗi cú pháp khi dữ liệu có dấu nháy đơn `'`.

### Từng hàm trong file:
1. **`GetByUsername(string tenDangNhap)` (dòng 21–44):**
   - Chạy `SELECT ... FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap LIMIT 1;`.
   - Dùng `ExecuteReader()`. Nếu `reader.Read()` có dòng → gọi `MapTaiKhoan(reader)` trả về `TaiKhoanDTO`; không thấy trả `null`.
2. **`GetByMaNhanVien(int maNhanVien)` (dòng 47–70):**
   - Tương tự, tìm theo `MaNhanVien = @MaNhanVien` để `FrmNhanVien` nạp tài khoản của nhân viên đang được chọn.
3. **`ExistsUsername(string tenDangNhap, int excludeMaTaiKhoan = 0)` (dòng 73–93):**
   - Chạy `SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap AND MaTaiKhoan <> @MaTaiKhoan;`.
   - Dùng `ExecuteScalar()` (lấy đúng 1 ô số đếm).
   - *Tại sao có `AND MaTaiKhoan <> @MaTaiKhoan`?* Khi **tạo mới** truyền `0` (kiểm tra toàn bảng). Khi **sửa** truyền mã tài khoản hiện tại để không tự báo trùng với tên đăng nhập cũ của chính nhân viên đó.
4. **`Insert(TaiKhoanDTO taiKhoan)` (dòng 96–117):**
   - Chạy `INSERT INTO TaiKhoan (...) VALUES (...)` bằng `ExecuteNonQuery() > 0` (mật khẩu lúc này đã được BLL băm SHA-256).
5. **`Update(TaiKhoanDTO taiKhoan, bool updatePassword)` (dòng 120–156):**
   - Dùng toán tử điều kiện chọn 1 trong 2 câu `UPDATE`:
     - Nếu `updatePassword == true`: cập nhật cả `MatKhau = @MatKhau`.
     - Nếu `updatePassword == false`: **bỏ qua cột `MatKhau`** → giúp Admin đổi vai trò hoặc khóa tài khoản mà giữ nguyên mật khẩu cũ của nhân viên.
6. **`MapTaiKhoan(MySqlDataReader reader)` (dòng 159–171):**
   - Đọc 7 cột từ `reader` đổ vào 7 property của `TaiKhoanDTO`.

---

## FILE 7: `NhanVienDAL.cs` (Tầng DAL — Truy vấn bảng `NhanVien`)

File: [NhanVienDAL.cs](../ComputerStore.DAL/Repositories/NhanVienDAL.cs)

| Hàm | Dòng | Giải thích chi tiết |
| :--- | :--- | :--- |
| **`GetAll()`** | 26–39 | Lấy toàn bộ nhân viên sắp xếp `ORDER BY MaNhanVien`, gọi `ReadList(command)`. |
| **`Search(keyword)`** | 42–62 | Tìm khớp chính xác theo mã (`CAST(MaNhanVien AS CHAR) = @MaNhanVien`) hoặc khớp chứa chuỗi (`LIKE '%keyword%'`) ở `HoTen`, `SoDienThoai`, `Email`. |
| **`GetById(id)`** | 65–88 | Lấy 1 nhân viên theo `MaNhanVien` (dùng trong `TaiKhoanBLL.Login` để kiểm tra nhân viên còn làm việc không). |
| **`Insert(nhanVien)`** | 91–132 | Thêm nhân viên mới. Dòng 127: `nhanVien.MaNhanVien = (int)command.LastInsertedId;` lấy ngược lại mã tự tăng MySQL vừa sinh để hiển thị *"Đã thêm nhân viên mã X"*. |
| **`Update(nhanVien)`** | 135–162 | Cập nhật 8 cột thông tin theo `WHERE MaNhanVien = @MaNhanVien`. |
| **`Delete(id)`** | 165–180 | Xóa dòng theo `MaNhanVien` (chỉ được BLL gọi sau khi kiểm tra không có ràng buộc khóa ngoại). |
| **`ExistsPhone` / `ExistsEmail`** | 183–224 | Đếm số dòng trùng SĐT/Email với `AND MaNhanVien <> @MaNhanVien` để loại trừ chính người đang sửa. |
| **`HasRelatedRecords(maNV)`** | 227–246 | Cộng 3 câu `SELECT COUNT(*)` ở `TaiKhoan`, `PhieuNhap`, `HoaDon`. Nếu `> 0` tức là nhân viên đã có lịch sử → BLL chặn xóa cứng. |
| **`ReadList(command)`** | 249–262 | Chạy `ExecuteReader()`, lặp `while (reader.Read())` gọi `MapNhanVien(reader)` thêm vào `List<NhanVienDTO>`. |
| **`MapNhanVien` + `GetNullableString` + `GetNullableDate`** | 265–293 | Chuyển dòng dữ liệu MySQL thành `NhanVienDTO`. Hai hàm phụ kiểm tra `reader.IsDBNull(index)` trước khi đọc → nếu cột trong DB là `NULL` thì trả về `null` (tránh lỗi `SqlNullValueException`). |
| **`AddNhanVienParameters`** | 296–306 | Nạp 8 tham số cho `Insert`/`Update`. Dùng `(object?)nhanVien.Email ?? DBNull.Value` để chuyển `null` của C# thành `NULL` của MySQL. |

---

## FILE 8: `TaiKhoanBLL.cs` (Tầng BLL — Xác thực & Quản lý Tài khoản)

File: [TaiKhoanBLL.cs](../ComputerStore.BLL/Services/TaiKhoanBLL.cs)

1. **`HashPassword(string plainPassword)` (dòng 21–25):**
   ```csharp
   byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(plainPassword));
   return Convert.ToHexString(bytes).ToLowerInvariant();
   ```
   - Chuyển chuỗi UTF-8 → mảng byte → băm SHA-256 (32 byte) → chuỗi 64 ký tự hex chữ thường (`.ToLowerInvariant()` để khớp với hàm `SHA2(..., 256)` của MySQL).
2. **`Login(tenDangNhap, matKhau, out taiKhoan, out nhanVien, out message)` (dòng 28–84):**
   - **Bước 1 (dòng 38–51):** `Trim()` tên đăng nhập *(KHÔNG `Trim()` mật khẩu vì dấu cách có thể nằm trong mật khẩu)*, chặn rỗng.
   - **Bước 2 (dòng 53–58):** Gọi `taiKhoanDAL.GetByUsername(tenDangNhap)`. Không thấy báo chung *"Tên đăng nhập hoặc mật khẩu không đúng"* (tránh lộ tài khoản tồn tại).
   - **Bước 3 (dòng 60–65):** Băm mật khẩu người dùng nhập và so sánh không phân biệt hoa thường (`OrdinalIgnoreCase`) với `tk.MatKhau` trong DB.
   - **Bước 4 (dòng 67–71):** Kiểm tra `tk.TrangThai != 1` → chặn tài khoản đang bị khóa.
   - **Bước 5 (dòng 73–78):** Gọi `nhanVienDAL.GetById(tk.MaNhanVien)` kiểm tra `nv == null || nv.TrangThai != 1` → chặn nhân viên đã nghỉ việc (kể cả khi Admin quên khóa tài khoản).
   - **Bước 6 (dòng 80–83):** Gán `out taiKhoan`, `out nhanVien` và trả `true`.
3. **`GetByMaNhanVien(int maNhanVien)` (dòng 87–93):** Nếu `maNhanVien <= 0` trả `null`, ngược lại gọi DAL.
4. **`SaveAccount(maNV, tenDN, matKhau, vaiTro, trangThai, out message)` (dòng 96–187):**
   - Kiểm tra tên đăng nhập dài 3–50 ký tự, không chứa khoảng trắng, `vaiTro` thuộc `Admin`/`NhanVien`, `trangThai` là `0`/`1`, không trùng username (`ExistsUsername`).
   - Kiểm tra nhân viên đã có tài khoản chưa (`existing = taiKhoanDAL.GetByMaNhanVien(maNhanVien)`):
     - **Chưa có (`existing == null`):** Bắt buộc mật khẩu không chỉ gồm dấu cách và dài ≥ 6 ký tự → băm SHA-256 → gọi `taiKhoanDAL.Insert(...)`.
     - **Đã có (`existing != null`):** Nếu ô mật khẩu để trống (`matKhau.Length == 0`) → `updatePassword = false` (giữ MK cũ). Nếu có nhập → kiểm tra không toàn dấu cách và ≥ 6 ký tự → băm mới → gọi `taiKhoanDAL.Update(existing, true)`.

---

## FILE 9: `NhanVienBLL.cs` (Tầng BLL — Kiểm tra & Nghiệp vụ Nhân viên)

File: [NhanVienBLL.cs](../ComputerStore.BLL/Services/NhanVienBLL.cs)

- **Dùng mẫu `bool Method(..., out string message)`:** Tầng BLL không gọi `MessageBox` (vì BLL là thư viện thuần `net10.0`, không phụ thuộc WinForms) mà trả về `true/false` kèm thông báo tiếng Việt cho Form hiển thị.
- **`GetAll()` / `Search(keyword)` / `GetById(id)` (dòng 19–43):** Nếu `keyword` rỗng thì `Search` tự gọi `GetAll()`.
- **`Insert` / `Update` (dòng 46–82):** Gọi `Validate(...)` trước, hợp lệ mới gọi xuống `NhanVienDAL`.
- **`Delete(id, out message)` (dòng 85–107):**
  - Gọi `nhanVienDAL.HasRelatedRecords(id)`. Nếu có tài khoản/phiếu nhập/hóa đơn → **chặn xóa** và khuyên chuyển trạng thái *"Đã nghỉ việc"* (**Soft Delete** để bảo toàn lịch sử chứng từ).
- **`Validate(nhanVien, out message)` (dòng 110–199):**
  - Chuẩn hóa đầu vào: chuỗi rỗng ở `SoDienThoai`, `Email`, `DiaChi` được đổi thành `null` *(rất quan trọng: nhiều dòng `NULL` không vi phạm `UNIQUE` của MySQL, nhưng 2 dòng chuỗi rỗng `""` sẽ bị báo lỗi trùng `UNIQUE`!)*.
  - Kiểm tra bắt buộc `HoTen` (≤ 100 ký tự), `GioiTinh`, `NgaySinh <= DateTime.Today`, `TrangThai` (0 hoặc 1).
  - Nếu có nhập SĐT → gọi `IsValidPhone` + `nhanVienDAL.ExistsPhone`.
  - Nếu có nhập Email → gọi `IsValidEmail` + `nhanVienDAL.ExistsEmail`.
- **`IsValidPhone(string sdt)` (dòng 202–217):** Kiểm tra độ dài 10–11, ký tự đầu `sdt[0] == '0'`, và vòng lặp `foreach` kiểm tra mọi ký tự đều là chữ số (`char.IsDigit(c)`).
- **`IsValidEmail(string email)` (dòng 220–234):** Kiểm tra không chứa dấu cách, có đúng 1 dấu `@` (`IndexOf == LastIndexOf` và `> 0`), và có dấu `.` nằm sau `@` (không đứng sát `@` và không đứng cuối chuỗi).

---

## FILE 10: `Program.cs` (Điểm khởi chạy & Vòng đời ứng dụng)

File: [Program.cs](../ComputerStore.GUI/Program.cs) *(42 dòng)*

| Dòng | Code | Giải thích chi tiết |
| :--- | :--- | :--- |
| **14** | `ApplicationConfiguration.Initialize();` | Khởi tạo cấu hình chuẩn WinForms .NET 10 (DPI, font mặc định...). |
| **16–26** | `databaseService.TestConnection(out string message)` | Kiểm tra kết nối MySQL ngay lúc mở app. Nếu lỗi → hiện `MessageBox` báo rõ rồi `return` thoát sớm. |
| **28–39** | `while (true)` | **Vòng lặp quản lý Đăng nhập ↔ Màn hình chính ↔ Đăng xuất:** |
| **30–32** | `using var frmLogin = new FrmLogin(); if (frmLogin.ShowDialog() != DialogResult.OK ... ) break;` | Mở `FrmLogin` dạng hộp thoại. Nếu bấm *Thoát* hoặc dấu *X* → `break` tắt sạch app. |
| **34–35** | `using var frmMain = new FrmMain(frmLogin.LoggedInAccount, frmLogin.LoggedInEmployee); Application.Run(frmMain);` | Đăng nhập đúng → giải phóng `FrmLogin`, truyền thông tin phiên vào `FrmMain` và chạy cửa sổ chính. |
| **37–38** | `if (!frmMain.IsLogout) break;` | Nếu đóng `FrmMain` bằng dấu **X** (`IsLogout == false`) → `break` thoát hẳn (không bị chạy ngầm như kiểu `this.Hide()`). Nếu bấm nút **Đăng xuất** (`IsLogout == true`) → vòng lặp quay lên dòng 30 mở lại `FrmLogin` mới tinh! |

---

## FILE 11: `FrmLogin.cs` (Form Đăng nhập)

File: [FrmLogin.cs](../ComputerStore.GUI/Forms/Authentication/FrmLogin.cs) *(65 dòng)*

- **Dòng 8–11:** Khai báo `taiKhoanBLL` và 2 thuộc tính public `LoggedInAccount`, `LoggedInEmployee` (`private set` để chỉ `FrmLogin` tự gán, bên ngoài `Program.cs` chỉ đọc).
- **`FrmLogin_Load` (dòng 18–21):** Đặt con trỏ chuột nháy sẵn vào `txtTenDangNhap.Focus()`.
- **`chkHienMatKhau_CheckedChanged` (dòng 23–26):** `txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;` — tích thì hiện chữ, bỏ tích thì che dấu chấm tròn.
- **`btnDangNhap_Click` (dòng 28–57):**
  - Gọi `taiKhoanBLL.Login(...)`.
  - Nếu sai → hiện `MessageBox` cảnh báo, xóa ô mật khẩu (`txtMatKhau.Clear()`) và focus lại để gõ nhanh.
  - Nếu đúng → lưu `LoggedInAccount`, `LoggedInEmployee`, đặt `DialogResult = DialogResult.OK` rồi `Close()` trả quyền về `Program.cs`.
  - Bọc `try / catch` để nếu mất kết nối MySQL giữa chừng thì hiện thông báo lỗi thay vì văng app.
- **`btnThoat_Click` (dòng 59–63):** Đặt `DialogResult = DialogResult.Cancel` và `Close()`.

---

## FILE 12: `FrmMain.cs` (Màn hình chính, Phân quyền & Nhúng Form con)

File: [FrmMain.cs](../ComputerStore.GUI/Forms/Main/FrmMain.cs)

- **Dòng 15–18:** Giữ phiên đăng nhập (`currentAccount`, `currentEmployee`) và tạo sẵn 2 biến `menuFontRegular`, `menuFontBold` để tái sử dụng (giải phóng sạch trong `OnFormClosed`).
- **`FrmMain_Load` (dòng 32–54):**
  - Lấy tên hiển thị (ưu tiên `currentEmployee.HoTen`, nếu không có lấy `TenDangNhap`) và vai trò (*Quản trị viên* / *Nhân viên*) gán vào `lblUserInfo` và `lblThongTinPhien`.
  - **Phân quyền (dòng 50–51):** `bool isAdmin = string.Equals(currentAccount.VaiTro, "Admin", StringComparison.OrdinalIgnoreCase); btnNhanVien.Visible = isAdmin;` — tài khoản `NhanVien` sẽ bị ẩn nút **Nhân viên**.
  - Gọi `ShowHome()` hiển thị Trang chủ mặc định.
- **`OpenChildForm(childForm, senderButton, title)` (dòng 65–83):**
  - Đóng Form con cũ (`CloseActiveForm()`), ẩn `pnlHome`.
  - `childForm.TopLevel = false;` *(bắt buộc để nhúng được `Form` vào trong `Panel`)*.
  - `childForm.FormBorderStyle = FormBorderStyle.None;` *(bỏ viền & nút X riêng của Form con)*.
  - `childForm.Dock = DockStyle.Fill;` *(tự giãn khít vùng `pnlContent`)*.
  - Gắn `childForm.FormClosed += ChildForm_FormClosed;` → nếu Form con tự đóng (ví dụ bấm nút *Đóng* trên Form của Vượng) thì tự gọi `ShowHome()` quay về Trang chủ thay vì để màn hình trắng.
- **`CloseActiveForm()` (dòng 95–105):** Gỡ sự kiện `FormClosed`, gọi `Close()` và `Dispose()` Form con cũ để không rò rỉ RAM.
- **`HighlightButton(Button btn)` (dòng 107–120):** Trả nút cũ về nền xám nhạt chữ thường, tô nút vừa bấm nền xanh navy `(31, 78, 121)` chữ trắng in đậm.
- **Các nút menu (dòng 122–177):**
  - `btnBanHang_Click` và `btnNhapHang_Click`: truyền sẵn `MaNhanVien` và `TenNhanVien` sang Form của Trí để hóa đơn/phiếu nhập ghi đúng nhân viên đang đăng nhập.
  - `btnNhanVien_Click`: truyền `currentAccount.MaNhanVien` vào `new FrmNhanVien(currentAccount.MaNhanVien)` để chặn Admin tự khóa chính mình.
- **`btnDangXuat_Click` (dòng 179–192):** Hỏi xác nhận Yes/No → đặt `IsLogout = true` → `Close()`.

---

## FILE 13: `FrmNhanVien.cs` (Quản lý Nhân viên & Tài khoản)

File: [FrmNhanVien.cs](../ComputerStore.GUI/Forms/Employees/FrmNhanVien.cs)

- **Hai constructor (dòng 14–22):** `FrmNhanVien()` gọi `: this(0)` để Visual Studio Designer mở được bình thường; `FrmNhanVien(int currentMaNhanVien)` nhận mã nhân viên đang đăng nhập từ `FrmMain`.
- **`FrmNhanVien_Load` (dòng 24–45):** Nạp item cho 4 `ComboBox` (`cboGioiTinh`, `cboTrangThai`, `cboVaiTro`, `cboTrangThaiTK`), rồi gọi `LoadData()` và `ClearInputs()`.
- **`LoadData(keyword)` + `SetHeader` + `SetColumnFormat` (dòng 47–94):** Gọi `nhanVienBLL.Search(keyword)` gán vào `dgvNhanVien.DataSource`, đổi tiêu đề 10 cột sang tiếng Việt và định dạng ngày `dd/MM/yyyy`.
- **`ReadInputs()` (dòng 96–113):** Đọc dữ liệu từ các ô nhập đóng gói thành `NhanVienDTO`. Chú ý `dtpNgaySinh.Checked ? dtpNgaySinh.Value.Date : null` (bỏ dấu tích ở `DateTimePicker` nghĩa là không có ngày sinh → truyền `null`).
- **`ClearInputs()` (dòng 115–137):** Xóa trắng các ô nhập, tắt `grpTaiKhoan.Enabled = false` (chưa chọn nhân viên thì chưa cho lưu tài khoản), bật nút `Thêm`, tắt nút `Sửa` và `Xóa`.
- **`dgvNhanVien_SelectionChanged` (dòng 167–207):** Khi click 1 dòng trên lưới → kiểm tra `CurrentRow.Selected`, lấy `NhanVienDTO` từ `DataBoundItem`, đổ lên các ô nhập, gọi `LoadAccountForEmployee(nv.MaNhanVien)` nạp tài khoản tương ứng và bật `grpTaiKhoan`, nút `Sửa`, `Xóa` (tắt nút `Thêm`).
- **`dgvNhanVien_CellFormatting` (dòng 209–217):** Đổi số `1`/`0` của cột `TrangThai` thành chữ `"Đang làm"` / `"Đã nghỉ"` trên màn hình mà không làm thay đổi dữ liệu gốc.
- **4 nút thao tác chính:**
  - **`btnThem_Click` (dòng 219–241):** Gọi `nhanVienBLL.Insert`, hiện thông báo, tải lại lưới.
  - **`btnSua_Click` (dòng 243–271):** Chặn Admin tự chuyển chính mình sang *"Đã nghỉ việc"*, sau đó gọi `nhanVienBLL.Update`.
  - **`btnXoa_Click` (dòng 273–311):** Chặn Admin tự xóa chính mình, hỏi xác nhận Yes/No rồi gọi `nhanVienBLL.Delete`.
  - **`btnLuuTaiKhoan_Click` (dòng 313–367):** Chặn Admin tự khóa (`trangThai == 0`) hoặc tự hạ quyền (`vaiTro != "Admin"`) tài khoản đang đăng nhập, rồi gọi `taiKhoanBLL.SaveAccount` và xóa trắng ô mật khẩu sau khi lưu thành công.
- **`txtTimKiem_KeyDown` (dòng 383–390):** Nhấn phím `Enter` trong ô tìm kiếm sẽ tìm luôn và đặt `e.SuppressKeyPress = true` để tắt tiếng kêu "tính toong" của Windows.

---

## 10 CÂU HỎI VẤN ĐÁP HAY GẶP NHẤT (Học nhanh trong 5 phút)

1. **Tại sao tách 4 project `GUI`, `BLL`, `DAL`, `DTO`?**
   → Tách rõ trách nhiệm (Form không viết SQL, BLL lo kiểm tra nghiệp vụ, DAL lo MySQL, DTO truyền dữ liệu), giúp 3 thành viên làm song song ít xung đột code và dễ bảo trì.
2. **Tại sao `NhanVien` và `TaiKhoan` quan hệ 1–1 mà không gộp chung 1 bảng?**
   → Nhờ `MaNhanVien UNIQUE` trên bảng `TaiKhoan` để 1 nhân viên có tối đa 1 tài khoản (dễ truy vết hóa đơn). Tách bảng vì không phải nhân viên nào cũng cần tài khoản đăng nhập và để tách riêng dữ liệu mật khẩu nhạy cảm.
3. **Mật khẩu lưu kiểu gì? Không dịch ngược được thì kiểm tra đăng nhập thế nào?**
   → Băm 1 chiều bằng **SHA-256** (`SHA2(..., 256)` trong MySQL khớp với `SHA256.HashData` trong C#). Khi đăng nhập, hệ thống băm mật khẩu người dùng vừa gõ rồi so sánh 2 chuỗi đã băm với nhau.
4. **Tại sao không thấy mật khẩu MySQL trong code?**
   → Đọc từ biến môi trường Windows (`COMPUTERSTORE_DB_USER`, `COMPUTERSTORE_DB_PASSWORD`) trong `DbConnection.cs` để bảo mật khi đẩy lên GitHub và mỗi máy trong nhóm dùng mật khẩu riêng không xung đột.
5. **Chống SQL Injection ở đâu?**
   → Toàn bộ câu SQL trong `TaiKhoanDAL` và `NhanVienDAL` đều dùng **Parameterized Query** (`command.Parameters.AddWithValue("@...", ...)`), tuyệt đối không cộng chuỗi trực tiếp từ `TextBox`.
6. **Tại sao khi sửa nhân viên giữ nguyên SĐT/Email cũ không bị báo trùng?**
   → Trong `ExistsPhone` / `ExistsEmail` có điều kiện `AND MaNhanVien <> @MaNhanVien` để loại trừ chính nhân viên đang sửa.
7. **Tại sao phải đổi chuỗi rỗng `""` thành `null` ở `Email`/`SoDienThoai` trước khi lưu?**
   → Vì 2 cột đó có `UNIQUE`. MySQL cho phép nhiều dòng `NULL`, nhưng 2 dòng cùng là `""` sẽ bị báo lỗi trùng `UNIQUE`.
8. **Nếu xóa nhân viên đã từng bán hàng thì sao?**
   → `NhanVienBLL.Delete` gọi `HasRelatedRecords` đếm ở 3 bảng `TaiKhoan`, `PhieuNhap`, `HoaDon`. Nếu có, hệ thống chặn xóa để giữ lịch sử chứng từ và hướng dẫn đổi sang *"Đã nghỉ việc"* (lúc đó `TaiKhoanBLL.Login` cũng tự chặn đăng nhập).
9. **Phân quyền `Admin` / `NhanVien` và chống tự khóa Admin nằm ở đâu?**
   → Trong `FrmMain_Load` ẩn nút `btnNhanVien` nếu `VaiTro != "Admin"`. Đồng thời `FrmMain` truyền `currentAccount.MaNhanVien` sang `FrmNhanVien` để chặn Admin tự xóa, tự nghỉ việc, tự khóa hoặc tự hạ quyền chính mình.
10. **Tại sao `Program.cs` dùng vòng lặp `while (true)` thay vì `this.Hide()` trên `FrmLogin`?**
    → Để khi bấm **Đăng xuất** (`IsLogout = true`) thì giải phóng `FrmMain` và mở lại `FrmLogin` sạch sẽ; còn khi bấm dấu **X** (`IsLogout = false`) thì thoát hẳn process, không bị chạy ngầm trong Task Manager.
