# BTLTNC1.5 – ADO.NET với SQL Server và xử lý ngoại lệ giữa các tầng

**Đề bài:**
- Đổi hai lớp DataAccess của Lớp học và Sinh viên sang làm việc với cơ sở dữ liệu bằng **ADO.NET**.
- Các phương thức ở tầng Business và DataAccess phải **ném ngoại lệ**; tầng View bắt và **xử lý ngoại lệ**.

## Cấu trúc

| Tầng | File | Nhiệm vụ |
|---|---|---|
| CSDL | `Database/QLSV.sql` | Tạo database `QLSV`, bảng `LopHoc`, `SinhVien` và dữ liệu mẫu |
| DataAccess | `Data/DataHelper.cs` | Mở kết nối, chạy câu lệnh có tham số, trả về `DataTable`; bọc `SqlException` thành `DataAccessException` |
| DataAccess | `Data/DataAccessException.cs` | Ngoại lệ của tầng DataAccess |
| DataAccess | `Data/DAL/LopHocDAL.cs` | `SELECT` / `INSERT` / `UPDATE` / `DELETE` bảng LopHoc |
| DataAccess | `Data/DAL/SinhVienDAL.cs` | Lấy tất cả, theo mã, theo lớp, tìm kiếm, thêm, sửa, xóa bảng SinhVien |
| Entity | `Data/Entity/LopHoc.cs`, `SinhVien.cs` | `SinhVien.IsInValid()` dùng DataAnnotations, trả về `List<ValidationResult>` |
| Business | `BUL/BusinessException.cs` | Ngoại lệ nghiệp vụ, kèm danh sách lỗi theo từng trường |
| Business | `BUL/LopHocBUL.cs`, `SinhVienBUL.cs` | Kiểm tra nghiệp vụ, ném `BusinessException`; lỗi CSDL được ném tiếp lên View |
| View | `FormSinhVien.cs` | Hàm `ThucHien()` bắt ngoại lệ: lỗi nghiệp vụ → `ErrorProvider`, lỗi CSDL → hộp thoại báo lỗi |

## Luồng ngoại lệ
```
SQL Server ──SqlException──▶ DataHelper ──DataAccessException──▶ DAL ──▶ BUL ──▶ View: MessageBox "Lỗi cơ sở dữ liệu"
                                          BUL kiểm tra sai ──BusinessException──▶ View: ErrorProvider vào đúng ô
```

## Những lỗi trong code mẫu đã sửa
- **Chống SQL Injection:** mọi câu lệnh đều dùng `SqlParameter` thay vì ghép chuỗi `'{sv.MaSV}'`.
- **Câu `UPDATE` bị sai cú pháp** (`Update SinhVien where ... set ...`, thiếu dấu `'`): đã viết lại thành `UPDATE ... SET ... WHERE MaSV = @MaSV`.
- **`GetSinhVienById` và `DeleteSinhVien`** trước đây tìm trong `List` rỗng: nay truy vấn và xóa thật trong CSDL.
- **Kết nối:** mỗi lần dùng mở một `SqlConnection` trong khối `using`, nên không còn `SqlDataReader` bị bỏ ngỏ làm treo kết nối.
- **`catch { throw new Exception(ex.Message) }`** làm mất loại lỗi gốc: nay ném `DataAccessException` có thông báo dễ hiểu và giữ lỗi gốc ở `InnerException`.
- Bỏ các `using MySql...` không dùng tới. `NgaySinh` đổi sang kiểu `DateTime` thay vì `string`.

## Chạy
1. Mở `Database/QLSV.sql` trong SQL Server Management Studio rồi chạy (F5).
2. Sửa `Server=...` trong `Data/DataHelper.cs` cho đúng máy của bạn (VD: `LAPTOP-XXX\SQLEXPRESS` hoặc `(localdb)\MSSQLLocalDB`).
3. Mở `QuanLySinhVien.csproj` bằng Visual Studio 2022. Gói NuGet `Microsoft.Data.SqlClient` được tải tự động. Nhấn F5.
