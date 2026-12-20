# BTLTNC1.4 – Tách layer cho ứng dụng Quản lý sinh viên

**Đề bài (Bài 2):** Tách bài quản lý sinh viên thành các tầng:
- **DataAccess:** mỗi thực thể có 1 lớp DAL làm việc với nguồn dữ liệu (DataList): thêm, sửa, xóa, lấy về.
- **Business:** mỗi thực thể / use case có 1 lớp BUL xử lý nghiệp vụ.
- **Presentation:** form chỉ giữ phần xử lý giao diện.
  - Lấy danh sách lớp hiển thị lên ComboBox; chọn lớp nào thì hiện sinh viên của lớp đó (tìm kiếm trên giao diện và tìm kiếm phía dữ liệu).
  - Nhập mã SV vào ô mã: mã tồn tại thì hiện thông tin sinh viên, không tồn tại thì xóa trống.
  - Khi thêm / sửa, kiểm tra thông tin; trường nào sai thì báo lỗi bằng `ErrorProvider`.

## Cấu trúc

| Tầng | File | Nhiệm vụ |
|---|---|---|
| Entity | `Data/Entity/LopHoc.cs` | Lớp học |
| Entity | `Data/Entity/SinhVien.cs` | Sinh viên; `Validate()` trả về lỗi theo từng trường |
| DataAccess | `Data/DAL/LopDAL.cs` | Lấy / thêm lớp từ DataList |
| DataAccess | `Data/DAL/SinhVienDAL.cs` | Lấy / thêm / sửa / xóa sinh viên trong DataList |
| Business | `BUL/LopBUL.cs` | Nghiệp vụ lớp học |
| Business | `BUL/SinhVienBUL.cs` | Kiểm tra hợp lệ, trùng mã, lớp tồn tại; thêm / sửa / xóa / tìm kiếm |
| Presentation | `FormSinhVien.cs` | Giao diện; chỉ gọi BUL, không gọi DAL |
| — | `Program.cs`, `QuanLySinhVien.csproj` | Khởi chạy, project .NET 8 WinForms |

## Cách làm từng yêu cầu
- **ComboBox lớp:** `LopBUL.GetAllLopHoc()` nạp vào ComboBox *Lớp* (có thêm mục "Tất cả lớp"). Chọn lớp thì gọi `SinhVienBUL.GetSinhVienByLop()` và hiển thị lên bảng.
- **Hai kiểu tìm kiếm:**
  - *Trên giao diện:* gõ vào ô *Từ khóa* hoặc đổi *Điểm từ* thì lọc ngay trên danh sách đã nạp, không gọi xuống dữ liệu (`LocTrenGiaoDien`).
  - *Phía dữ liệu:* bấm *Tìm kiếm* thì gửi điều kiện xuống `SinhVienBUL.SearchSinhVien()` → DAL (`TimKiemPhiaDuLieu`).
- **Tra mã SV:** sự kiện `TextChanged` của ô *Mã sinh viên* gọi `SinhVienBUL.GetSinhVienById()`. Có thì điền thông tin vào các ô, không có thì xóa trống các ô còn lại.
- **ErrorProvider:** `SinhVien.Validate()` trả về từ điển *tên trường → lỗi*. Form gắn từng lỗi vào đúng điều khiển (mã, họ tên, ngày sinh, email, điện thoại, điểm, lớp). Sửa lại trường nào thì lỗi của trường đó tự mất. Thêm mà mã đã tồn tại, hoặc sửa/xóa mà mã không tồn tại, cũng báo ngay ở ô mã.

## Chạy
Mở `QuanLySinhVien.csproj` bằng Visual Studio 2022 rồi nhấn F5 (cần .NET 8).
