# BTLTNC1.2 – Windows Forms Quản lý sinh viên theo lớp

**Đề bài:** Xây dựng ứng dụng Windows Forms quản lý sinh viên, quan hệ **SchoolClass 1 — n Student**: thêm, sửa, xóa, tìm kiếm, lọc theo lớp.

## Cấu trúc

| File | Nội dung |
|---|---|
| `Models/SchoolClass.cs` | Lớp thực thể Lớp học: mã lớp, tên lớp, danh sách `Students` (phía 1) |
| `Models/Student.cs` | Lớp thực thể Sinh viên: mã SV, họ tên, ngày sinh, giới tính, email, điện thoại, điểm, trạng thái, `ClassId` + tham chiếu `SchoolClass` (phía n) |
| `Services/StudentService.cs` | Nghiệp vụ: lưu danh sách, thêm / sửa / xóa, tìm kiếm, kiểm tra dữ liệu, dữ liệu mẫu |
| `MainForm.cs` | Giao diện chính và xử lý sự kiện |
| `Program.cs` | Điểm khởi chạy |
| `QuanLySinhVien.csproj` | Project .NET 8 Windows Forms |

## Chức năng
- **Thêm:** nhập thông tin, bấm *Thêm*. Mã SV không được trùng.
- **Sửa / Xóa:** chọn một dòng trong bảng, thông tin hiện lên form, sửa rồi bấm *Sửa*, hoặc bấm *Xóa* (có hỏi xác nhận). Đổi lớp thì sinh viên được chuyển sang danh sách của lớp mới.
- **Làm mới:** xóa trắng form để nhập sinh viên mới.
- **Tìm kiếm:** theo từ khóa (mã, họ tên, email, điện thoại), lọc theo lớp và điểm tối thiểu. *Hiển thị tất cả* để bỏ lọc.
- **Kiểm tra dữ liệu:** mã SV dạng `SV` + 6 số, các trường `*` bắt buộc, email đúng định dạng, điện thoại 10 số bắt đầu bằng 0, điểm 0–10, sinh viên từ 15 tuổi.

## Chạy
- **Visual Studio 2022:** mở `QuanLySinhVien.csproj` rồi nhấn F5.
- **Dòng lệnh:** `dotnet run` (cần .NET 8 SDK, chạy trên Windows).
