# BTLTNC1.6 – Entity Framework Core Code First

**Đề bài:** Xây dựng tầng DataAccess cho ứng dụng quản lý thư viện bằng Entity Framework Core theo phương pháp **Code First**, tạo migration `InitialLibraryDB` cho `QLTVDBContext` và sinh cơ sở dữ liệu.

## Cấu trúc `QLTV.DataAccess`

| File | Nội dung |
|---|---|
| `Entities/*.cs` | Mỗi thực thể một lớp: Category, Book, BookCopy, Reader, Librarian, BorrowTicket, ImportReceipt (+ enum tình trạng) |
| `QLTVDBContext.cs` | `DbContext` với 7 `DbSet`, cấu hình quan hệ (`DeleteBehavior.Restrict`) và dữ liệu mẫu (`HasData`) |
| `DesignTimeDbContextFactory.cs` | Giúp lệnh `dotnet ef` tạo được `QLTVDBContext` lúc thiết kế |
| `Repositories/` | `IRepository<T>`, `IUnitOfWork` và bản cài đặt bằng EF Core |

Dữ liệu mẫu có sẵn sau khi tạo CSDL: tài khoản thủ thư `admin` / `123456`, 3 loại sách, 4 đầu sách, 3 độc giả.

## Tạo migration và cơ sở dữ liệu
1. Sửa `DefaultConnectionString` trong `QLTVDBContext.cs` cho đúng SQL Server trên máy (VD: `LAPTOP-XXX\SQLEXPRESS`).
2. Mở terminal tại thư mục `QLTV.DataAccess` rồi chạy:
   ```
   dotnet tool install --global dotnet-ef --version 8.0.11
   dotnet ef migrations add InitialLibraryDB --context QLTVDBContext
   dotnet ef database update --context QLTVDBContext
   ```
   Lệnh thứ hai sinh thư mục `Migrations/` (file `..._InitialLibraryDB.cs` và `QLTVDBContextModelSnapshot.cs`). Lệnh thứ ba tạo database `QLTV` với 7 bảng và dữ liệu mẫu.

> Lệnh đúng của dotnet CLI là `dotnet ef database update`. `Update-Database` là lệnh trong Package Manager Console của Visual Studio (dùng cùng `Add-Migration InitialLibraryDB -Context QLTVDBContext`).

Bài BTLTNC1.7 dùng lại tầng này để xây dựng ứng dụng thư viện đầy đủ (Business + WinForms + Dependency Injection).
