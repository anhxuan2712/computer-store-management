# Bản Test Case Trọng tâm — Computer Store Management (12 TC)

Tài liệu rút gọn **12 Test Case quan trọng nhất** (mỗi thành viên 4 TC), tập trung đúng các luồng cốt lõi và các điểm giảng viên hay kiểm tra khi bảo vệ.

> **Chuẩn bị:** Chạy `ComputerStore.sql` + `SampleData.sql`, đặt biến môi trường `COMPUTERSTORE_DB_USER` / `COMPUTERSTORE_DB_PASSWORD`, chọn `ComputerStore.GUI` làm Startup Project.
> **Tài khoản mẫu:** `admin` / `123456` (Admin) · `nhanvien` / `123456` (NhanVien).

---

## 1. Thành viên 1 — Nguyễn Anh Xuân (Hệ thống & Nhân viên)

| Mã TC | Chức năng | Thao tác test | Kết quả mong đợi | Đạt |
| :-: | :--- | :--- | :--- | :-: |
| **TC01** | Đăng nhập sai / bị khóa | Nhập sai mật khẩu (`admin` / `sai123`) hoặc đăng nhập bằng tài khoản bị khóa / nhân viên *Đã nghỉ việc*. | Báo lỗi tiếng Việt rõ ràng, không cho vào hệ thống. | ☐ |
| **TC02** | Phân quyền & Đăng xuất | Đăng nhập `nhanvien` → kiểm tra menu → bấm **Đăng xuất** → đăng nhập lại bằng `admin`. | `nhanvien` **ẩn nút Nhân viên**; Đăng xuất quay về `FrmLogin` sạch; `admin` thấy đủ 7 menu. | ☐ |
| **TC03** | CRUD Nhân viên & Chặn xóa FK | Thêm NV mới → sửa địa chỉ (giữ nguyên SĐT cũ) → thử **Xóa** nhân viên đã có tài khoản/hóa đơn. | Thêm/sửa thành công (không báo trùng SĐT chính mình); xóa NV đã có dữ liệu liên quan bị chặn. | ☐ |
| **TC04** | Tài khoản & Chống tự khóa Admin | Cấp tài khoản cho NV mới → thử đổi vai trò (để trống ô MK) → chọn chính `admin` thử tự khóa / tự hạ quyền. | Cấp TK thành công (SHA-256), bỏ trống MK giữ nguyên MK cũ; thao tác tự khóa/hạ quyền Admin bị chặn. | ☐ |

---

## 2. Thành viên 2 — Nguyễn Phúc Vượng (Danh mục, NCC & Sản phẩm)

| Mã TC | Chức năng | Thao tác test | Kết quả mong đợi | Đạt |
| :-: | :--- | :--- | :--- | :-: |
| **TC05** | Danh mục (`FrmDanhMuc`) | Thêm `DM07` → sửa mô tả → tìm kiếm → thử xóa `DM01` (đã có SP) và xóa `DM07` (chưa có SP). | Thêm/sửa/tìm hoạt động đúng; `DM01` bị chặn xóa, `DM07` xóa thành công. | ☐ |
| **TC06** | Nhà cung cấp (`FrmNhaCungCap`) | Thêm NCC mới → sửa trạng thái → thử xóa NCC đã có phiếu nhập. | Thêm/sửa thành công; NCC đã có phiếu nhập bị chặn xóa. | ☐ |
| **TC07** | Sản phẩm — Validate & CRUD (`FrmSanPham`) | Thử nhập giá là chữ hoặc số âm → nhập đúng thêm SP mới → sửa giá bán → tìm kiếm theo tên/danh mục. | Chặn giá sai định dạng/âm; thêm/sửa/tìm hiển thị đúng, cập nhật tổng SP & tồn kho. | ☐ |
| **TC08** | Sản phẩm — Chặn xóa FK & Nút Đóng | Thử xóa SP đã có trong phiếu nhập/hóa đơn → bấm nút **Đóng** trên `FrmSanPham`. | SP đã giao dịch bị chặn xóa; bấm **Đóng** tự quay về Trang chủ `FrmMain` (không bị trắng màn hình). | ☐ |

---

## 3. Thành viên 3 — Nguyễn Minh Trí (Khách hàng, Nhập & Bán hàng)

| Mã TC | Chức năng | Thao tác test | Kết quả mong đợi | Đạt |
| :-: | :--- | :--- | :--- | :-: |
| **TC09** | Khách hàng (`FrmKhachHang`) | Thêm KH mới (test trùng SĐT) → sửa (giữ SĐT cũ) → tìm kiếm → thử xóa KH đã có hóa đơn. | Chặn trùng SĐT và chặn xóa KH đã có hóa đơn; thêm/sửa/tìm hoạt động đúng. | ☐ |
| **TC10** | Nhập hàng (+ Tồn kho) | Chọn NCC, thêm 1 SP (ví dụ SL `5`, đang tồn `50`) → bấm **Xác nhận nhập**. | Lưu `PhieuNhap` & `ChiTietPhieuNhap`, tồn kho SP trong DB tăng từ **`50` → `55`**. | ☐ |
| **TC11** | Bán hàng — Chặn tồn & tiền | Chọn SP mua vượt tồn kho → bị chặn. Thêm SP hợp lệ, nhập tiền khách đưa nhỏ hơn tổng tiền → bấm **Thanh toán**. | Chặn bán vượt tồn kho; báo *"Còn thiếu..."* và không cho thanh toán khi thiếu tiền. | ☐ |
| **TC12** | Bán hàng — Thanh toán (− Tồn kho) | Chọn `-- Khách lẻ --` (hoặc KH có sẵn), mua SL `2`, nhập đủ tiền → bấm **Thanh toán**. | Lưu `HoaDon` (`MaKhachHang = NULL` nếu khách lẻ) & `ChiTietHoaDon`, báo đúng tiền thối, tồn kho giảm **`55` → `53`**. | ☐ |
