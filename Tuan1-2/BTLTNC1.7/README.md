# BTLTNC1.7 – Ứng dụng quản lý thư viện trường Đại học Việt Nhật

Mã nguồn nằm trong thư mục `QLTV/` (solution `QLTV.sln`, 3 project).

## Kiến trúc 3 lớp + Dependency Injection

| Project | Nội dung |
|---|---|
| `QLTV.DataAccess` | Thực thể (Category, Book, BookCopy, Reader, Librarian, BorrowTicket, ImportReceipt), `QLTVDBContext` (EF Core Code First), `IRepository<T>`, `IUnitOfWork` và bản cài đặt bằng EF |
| `QLTV.Business` | AuthService, CategoryService, BookService, ImportService, ReaderService, BorrowService, ReportService |
| `QLTV.WinForms` | Form đăng nhập, form chính với các tab: Mượn / trả, Độc giả, Đầu sách, Phiếu nhập, Loại sách, Thống kê |

`Program.ConfigureServices` đăng ký mọi thành phần vào `ServiceCollection`; mỗi lớp nhận phụ thuộc qua constructor.

## Quy tắc nghiệp vụ chính
- Mỗi độc giả mượn tối đa **3 cuốn** cùng lúc, mỗi lần mượn tối đa **14 ngày**.
- Chỉ xóa đầu sách khi chưa nhập cuốn nào; chỉ xóa độc giả chưa từng mượn; chỉ xóa loại chưa có đầu sách.
- Phiếu nhập tự tạo bản sao `B001-001`, `B001-002`...; sửa / xóa phiếu chỉ khi các cuốn của phiếu chưa bị mượn.
- Thủ thư phải đăng nhập (mặc định `admin` / `123456`, mật khẩu lưu dạng băm SHA-256).

## Cách chạy
1. Mở `QLTV/QLTV.sln` bằng Visual Studio 2022 (.NET 8). Sửa `DefaultConnectionString` trong `QLTV.DataAccess/QLTVDBContext.cs` cho đúng SQL Server trên máy.
2. Tại thư mục `QLTV/` (chứa `QLTV.sln`), tạo migration và cơ sở dữ liệu:
   ```
   dotnet tool install --global dotnet-ef --version 8.0.11
   dotnet ef migrations add InitialLibraryDB --context QLTVDBContext --project QLTV.DataAccess --startup-project QLTV.WinForms
   dotnet ef database update --context QLTVDBContext --project QLTV.DataAccess --startup-project QLTV.WinForms
   ```
   Hoặc trong Package Manager Console (Default project: QLTV.DataAccess): `Add-Migration InitialLibraryDB -Context QLTVDBContext` rồi `Update-Database`.
3. Chọn `QLTV.WinForms` làm Startup Project, nhấn F5.

> Lưu ý: lệnh đúng của dotnet CLI là `dotnet ef database update`. `Update-Database` là lệnh của Package Manager Console.
