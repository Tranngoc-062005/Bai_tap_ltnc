# BTLTNC1.3 – Quản lý sinh viên theo mô hình 3 lớp (Entity – DAL – BUL)

**Đề bài:** Gộp và hoàn thiện các lớp `SinhVienBUL`, `LopBus`, `SinhVienDAL1`, `LopDAL` thành chương trình quản lý sinh viên theo mô hình 3 lớp.

## Cấu trúc

| Tầng | File | Nội dung |
|---|---|---|
| Entity | `Data/Entity/LopHoc.cs` | Lớp học: mã lớp, tên lớp |
| Entity | `Data/Entity/SinhVien.cs` | Sinh viên + `IsInValid()` trả về danh sách lỗi |
| DAL | `Data/DAL/LopDAL.cs` | Đọc / thêm lớp học |
| DAL | `Data/DAL/SinhVienDAL.cs` | Đọc / thêm / sửa / xóa sinh viên |
| BUL | `BUL/LopBUL.cs` | Nghiệp vụ lớp học |
| BUL | `BUL/SinhVienBUL.cs` | Kiểm tra hợp lệ, trùng mã, lớp tồn tại; thêm / sửa / xóa / tìm kiếm |
| — | `Program.cs` | Chạy thử các chức năng của BUL |

## Những chỗ đã sửa so với code gốc
- Bổ sung 2 lớp thực thể còn thiếu là `SinhVien` và `LopHoc`.
- `SinhVienDAL1` đang để trống: viết thành `SinhVienDAL` đầy đủ (lấy tất cả, lấy theo mã, theo lớp, thêm, sửa, xóa).
- `LopDAL` thiếu `GetAllLopHoc()` mà `LopBus` lại gọi tới: đã thêm hàm này, cùng `GetLopHocById()`.
- Đổi tên `LopBus` thành `LopBUL` cho thống nhất với `SinhVienBUL`, và thêm `using ...Data.Entity` còn thiếu.
- Danh sách trong DAL để `static`, để các đối tượng DAL tạo ra ở nhiều nơi cùng dùng chung một dữ liệu.
- `SinhVienBUL` báo lỗi cụ thể (liệt kê từng lỗi) thay vì chỉ ghi "Sinh viên không hợp lệ", và kiểm tra thêm lớp có tồn tại hay không. Bổ sung sửa, xóa, tìm kiếm.

## Chạy
`dotnet run`, hoặc mở `QuanLySinhVien.csproj` bằng Visual Studio rồi nhấn F5.
